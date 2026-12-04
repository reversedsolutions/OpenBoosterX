using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class MethodBaseHandler : MemberInfoHandler
{
	private sealed class SubEntry
	{
		public Expression Expression;

		public ParameterExpression ParameterExpression;

		public bool IsEnabled;

		public SubEntry(Expression expression, ParameterExpression parameterExpression, bool flag2)
		{
			Expression = expression;
			ParameterExpression = parameterExpression;
			IsEnabled = flag2;
		}
	}

	private static readonly MethodBaseHandler _methodBaseHandler = new MethodBaseHandler();

	internal static MemberInfoHandler GetMemberInfoHandler()
	{
		return _methodBaseHandler;
	}

	public override BoosterX.Core.ParameterizedConstructor<object> ResolveParameterizedConstructor(MethodBase methodBase)
	{
		ValidationUtils.ArgumentNotNull(methodBase, "method");
		Type typeFromHandle = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object[]), "args");
		Expression body = ResolveExpression(methodBase, typeFromHandle, null, parameterExpression);
		return (BoosterX.Core.ParameterizedConstructor<object>)Expression.Lambda(typeof(BoosterX.Core.ParameterizedConstructor<object>), body, parameterExpression).Compile();
	}

	public override BoosterX.Core.MethodInvoker<T, object> ResolveMethodInvoker<T>(MethodBase methodBase)
	{
		ValidationUtils.ArgumentNotNull(methodBase, "method");
		Type typeFromHandle = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "target");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object[]), "args");
		Expression body = ResolveExpression(methodBase, typeFromHandle, parameterExpression, parameterExpression2);
		return (BoosterX.Core.MethodInvoker<T, object>)Expression.Lambda(typeof(BoosterX.Core.MethodInvoker<T, object>), body, parameterExpression, parameterExpression2).Compile();
	}

	private Expression ResolveExpression(MethodBase methodBase, Type type, ParameterExpression parameterExpression, ParameterExpression parameterExpression2)
	{
		ParameterInfo[] parameters = methodBase.GetParameters();
		Expression[] array;
		IList<SubEntry> list;
		if (parameters.Length == 0)
		{
			array = CollectionHelper.GetValue<Expression>();
			list = CollectionHelper.GetValue<SubEntry>();
		}
		else
		{
			array = new Expression[parameters.Length];
			list = new List<SubEntry>();
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				Type type2 = parameterInfo.ParameterType;
				bool flag = false;
				if (type2.IsByRef)
				{
					type2 = type2.GetElementType();
					flag = true;
				}
				Expression index = Expression.Constant(i);
				Expression expression = Expression.ArrayIndex(parameterExpression2, index);
				Expression expression2 = ResolveExpression2(expression, type2, !flag);
				if (flag)
				{
					ParameterExpression parameterExpression3 = Expression.Variable(type2);
					list.Add(new SubEntry(expression2, parameterExpression3, parameterInfo.IsOut));
					expression2 = parameterExpression3;
				}
				array[i] = expression2;
			}
		}
		Expression expression3 = (methodBase.IsConstructor ? ((Expression)Expression.New((ConstructorInfo)methodBase, array)) : ((Expression)((!methodBase.IsStatic) ? Expression.Call(ResolveExpression2(parameterExpression, methodBase.DeclaringType, flag2: false), (MethodInfo)methodBase, array) : Expression.Call((MethodInfo)methodBase, array))));
		expression3 = ((!(methodBase is MethodInfo methodInfo)) ? ResolveExpression2(expression3, type, flag2: false) : ((!(methodInfo.ReturnType != typeof(void))) ? Expression.Block(expression3, Expression.Constant(null)) : ResolveExpression2(expression3, type, flag2: false)));
		if (list.Count > 0)
		{
			IList<ParameterExpression> list2 = new List<ParameterExpression>();
			IList<Expression> list3 = new List<Expression>();
			foreach (SubEntry item in list)
			{
				if (!item.IsEnabled)
				{
					list3.Add(Expression.Assign(item.ParameterExpression, item.Expression));
				}
				list2.Add(item.ParameterExpression);
			}
			list3.Add(expression3);
			expression3 = Expression.Block(list2, list3);
		}
		return expression3;
	}

	public override Func<T> Compute<T>(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		if (type.IsValidType8())
		{
			return () => (T)Activator.CreateInstance(type);
		}
		try
		{
			Type typeFromHandle = typeof(T);
			Expression expression = Expression.New(type);
			expression = ResolveExpression2(expression, typeFromHandle, flag2: false);
			return (Func<T>)Expression.Lambda(typeof(Func<T>), expression).Compile();
		}
		catch
		{
			return () => (T)Activator.CreateInstance(type);
		}
	}

	public override Func<T, object> Compute2<T>(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		Type typeFromHandle = typeof(T);
		Type typeFromHandle2 = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "instance");
		MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic: true);
		if (getMethod == null)
		{
			throw new ArgumentException("Property does not have a getter.");
		}
		Expression expression = ((!getMethod.IsStatic) ? Expression.MakeMemberAccess(ResolveExpression2(parameterExpression, propertyInfo.DeclaringType, flag2: false), propertyInfo) : Expression.MakeMemberAccess(null, propertyInfo));
		expression = ResolveExpression2(expression, typeFromHandle2, flag2: false);
		return (Func<T, object>)Expression.Lambda(typeof(Func<T, object>), expression, parameterExpression).Compile();
	}

	public override Func<T, object> Compute2<T>(FieldInfo fieldInfo)
	{
		ValidationUtils.ArgumentNotNull(fieldInfo, "fieldInfo");
		ParameterExpression parameterExpression = Expression.Parameter(typeof(T), "source");
		Expression expression = ((!fieldInfo.IsStatic) ? Expression.Field(ResolveExpression2(parameterExpression, fieldInfo.DeclaringType, flag2: false), fieldInfo) : Expression.Field(null, fieldInfo));
		expression = ResolveExpression2(expression, typeof(object), flag2: false);
		return Expression.Lambda<Func<T, object>>(expression, new ParameterExpression[1] { parameterExpression }).Compile();
	}

	public override Action<T, object> Compute3<T>(FieldInfo fieldInfo)
	{
		ValidationUtils.ArgumentNotNull(fieldInfo, "fieldInfo");
		if (!fieldInfo.DeclaringType.IsValidType10() && !fieldInfo.IsInitOnly)
		{
			ParameterExpression parameterExpression = Expression.Parameter(typeof(T), "source");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object), "value");
			Expression expression = ((!fieldInfo.IsStatic) ? Expression.Field(ResolveExpression2(parameterExpression, fieldInfo.DeclaringType, flag2: false), fieldInfo) : Expression.Field(null, fieldInfo));
			Expression right = ResolveExpression2(parameterExpression2, expression.Type, flag2: false);
			BinaryExpression body = Expression.Assign(expression, right);
			return (Action<T, object>)Expression.Lambda(typeof(Action<T, object>), body, parameterExpression, parameterExpression2).Compile();
		}
		return ParameterizedConstructorHandler.GetMemberInfoHandler().Compute3<T>(fieldInfo);
	}

	public override Action<T, object> Compute3<T>(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		if (propertyInfo.DeclaringType.IsValidType10())
		{
			return ParameterizedConstructorHandler.GetMemberInfoHandler().Compute3<T>(propertyInfo);
		}
		Type typeFromHandle = typeof(T);
		Type typeFromHandle2 = typeof(object);
		ParameterExpression parameterExpression = Expression.Parameter(typeFromHandle, "instance");
		ParameterExpression parameterExpression2 = Expression.Parameter(typeFromHandle2, "value");
		Expression expression = ResolveExpression2(parameterExpression2, propertyInfo.PropertyType, flag2: false);
		MethodInfo setMethod = propertyInfo.GetSetMethod(nonPublic: true);
		if (setMethod == null)
		{
			throw new ArgumentException("Property does not have a setter.");
		}
		return (Action<T, object>)Expression.Lambda(body: (!setMethod.IsStatic) ? Expression.Call(ResolveExpression2(parameterExpression, propertyInfo.DeclaringType, flag2: false), setMethod, expression) : Expression.Call(setMethod, expression), delegateType: typeof(Action<T, object>), parameters: new ParameterExpression[2] { parameterExpression, parameterExpression2 }).Compile();
	}

	private Expression ResolveExpression2(Expression expression, Type type, bool flag2)
	{
		Type type2 = expression.Type;
		if (!(type2 == type) && (type2.IsValidType10() || !type.IsAssignableFrom(type2)))
		{
			if (type.IsValidType10())
			{
				Expression expression2 = Expression.Unbox(expression, type);
				if (flag2 && type.IsValidType11())
				{
					MethodInfo method = typeof(Convert).GetMethod("To" + type.Name, new Type[1] { typeof(object) });
					if (method != null)
					{
						expression2 = Expression.Condition(Expression.TypeIs(expression, type), expression2, Expression.Call(method, expression));
					}
				}
				return Expression.Condition(Expression.Equal(expression, Expression.Constant(null, typeof(object))), Expression.Default(type), expression2);
			}
			return Expression.Convert(expression, type);
		}
		return expression;
	}
}
