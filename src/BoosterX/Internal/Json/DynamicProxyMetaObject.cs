using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal sealed class DynamicProxyMetaObject<T> : DynamicMetaObject
{
	private sealed class SubEntry : GetMemberBinder
	{
		internal SubEntry(InvokeMemberBinder invokeMemberBinder)
			: base(invokeMemberBinder.Name, invokeMemberBinder.IgnoreCase)
		{
		}

		public override DynamicMetaObject FallbackGetMember(DynamicMetaObject dynamicMetaObject, DynamicMetaObject dynamicMetaObject2)
		{
			throw new NotSupportedException();
		}
	}

	private delegate DynamicMetaObject DynamicMetaObjectHandler(DynamicMetaObject dynamicMetaObject);

	private readonly BoosterX.Core.BinaryOperationBinderHandler<T> __value;

	internal DynamicProxyMetaObject(Expression expression, T item2, BoosterX.Core.BinaryOperationBinderHandler<T> input2)
		: base(expression, BindingRestrictions.Empty, item2)
	{
		__value = input2;
	}

	private bool Validate(string value)
	{
		return ReflectionUtils.IsValidType7(__value.GetType(), typeof(BoosterX.Core.BinaryOperationBinderHandler<T>), value);
	}

	public override DynamicMetaObject BindGetMember(GetMemberBinder getMemberBinder)
	{
		if (!Validate("TryGetMember"))
		{
			return base.BindGetMember(getMemberBinder);
		}
		return ResolveDynamicMetaObject("TryGetMember", getMemberBinder, GetExpression(), (DynamicMetaObject dynamicMetaObj6) => getMemberBinder.FallbackGetMember(this, dynamicMetaObj6), null);
	}

	public override DynamicMetaObject BindSetMember(SetMemberBinder setMemberBinder, DynamicMetaObject dynamicMetaObject)
	{
		if (!Validate("TrySetMember"))
		{
			return base.BindSetMember(setMemberBinder, dynamicMetaObject);
		}
		return ResolveDynamicMetaObject2("TrySetMember", setMemberBinder, CreateExpression(new DynamicMetaObject[1] { dynamicMetaObject }), (DynamicMetaObject dynamicMetaObj26) => setMemberBinder.FallbackSetMember(this, dynamicMetaObject, dynamicMetaObj26));
	}

	public override DynamicMetaObject BindDeleteMember(DeleteMemberBinder deleteMemberBinder)
	{
		if (!Validate("TryDeleteMember"))
		{
			return base.BindDeleteMember(deleteMemberBinder);
		}
		return ResolveDynamicMetaObject3("TryDeleteMember", deleteMemberBinder, GetExpression(), (DynamicMetaObject dynamicMetaObj10) => deleteMemberBinder.FallbackDeleteMember(this, dynamicMetaObj10));
	}

	public override DynamicMetaObject BindConvert(ConvertBinder convertBinder)
	{
		if (!Validate("TryConvert"))
		{
			return base.BindConvert(convertBinder);
		}
		return ResolveDynamicMetaObject("TryConvert", convertBinder, GetExpression(), (DynamicMetaObject dynamicMetaObj20) => convertBinder.FallbackConvert(this, dynamicMetaObj20), null);
	}

	public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder invokeMemberBinder, DynamicMetaObject[] dynamicMetaObjectArray)
	{
		if (!Validate("TryInvokeMember"))
		{
			return base.BindInvokeMember(invokeMemberBinder, dynamicMetaObjectArray);
		}
		DynamicMetaObjectHandler dynamicMetaObjectHandler = (DynamicMetaObject dynamicMetaObj17) => invokeMemberBinder.FallbackInvokeMember(this, dynamicMetaObjectArray, dynamicMetaObj17);
		return ResolveDynamicMetaObjectString("TryInvokeMember", invokeMemberBinder, ResolveExpression(dynamicMetaObjectArray), ResolveDynamicMetaObjectString("TryGetMember", new SubEntry(invokeMemberBinder), GetExpression(), dynamicMetaObjectHandler(null), (DynamicMetaObject dynamicMetaObj18) => invokeMemberBinder.FallbackInvoke(dynamicMetaObj18, dynamicMetaObjectArray, null)), null);
	}

	public override DynamicMetaObject BindCreateInstance(CreateInstanceBinder createInstanceBinder, DynamicMetaObject[] dynamicMetaObjectArray)
	{
		if (!Validate("TryCreateInstance"))
		{
			return base.BindCreateInstance(createInstanceBinder, dynamicMetaObjectArray);
		}
		return ResolveDynamicMetaObject("TryCreateInstance", createInstanceBinder, ResolveExpression(dynamicMetaObjectArray), (DynamicMetaObject dynamicMetaObj12) => createInstanceBinder.FallbackCreateInstance(this, dynamicMetaObjectArray, dynamicMetaObj12), null);
	}

	public override DynamicMetaObject BindInvoke(InvokeBinder invokeBinder, DynamicMetaObject[] dynamicMetaObjectArray)
	{
		if (!Validate("TryInvoke"))
		{
			return base.BindInvoke(invokeBinder, dynamicMetaObjectArray);
		}
		return ResolveDynamicMetaObject("TryInvoke", invokeBinder, ResolveExpression(dynamicMetaObjectArray), (DynamicMetaObject dynamicMetaObj22) => invokeBinder.FallbackInvoke(this, dynamicMetaObjectArray, dynamicMetaObj22), null);
	}

	public override DynamicMetaObject BindBinaryOperation(BinaryOperationBinder binaryOperationBinder, DynamicMetaObject dynamicMetaObject)
	{
		if (!Validate("TryBinaryOperation"))
		{
			return base.BindBinaryOperation(binaryOperationBinder, dynamicMetaObject);
		}
		return ResolveDynamicMetaObject("TryBinaryOperation", binaryOperationBinder, CreateExpression(new DynamicMetaObject[1] { dynamicMetaObject }), (DynamicMetaObject dynamicMetaObj8) => binaryOperationBinder.FallbackBinaryOperation(this, dynamicMetaObject, dynamicMetaObj8), null);
	}

	public override DynamicMetaObject BindUnaryOperation(UnaryOperationBinder unaryOperationBinder)
	{
		if (!Validate("TryUnaryOperation"))
		{
			return base.BindUnaryOperation(unaryOperationBinder);
		}
		return ResolveDynamicMetaObject("TryUnaryOperation", unaryOperationBinder, GetExpression(), (DynamicMetaObject dynamicMetaObj28) => unaryOperationBinder.FallbackUnaryOperation(this, dynamicMetaObj28), null);
	}

	public override DynamicMetaObject BindGetIndex(GetIndexBinder getIndexBinder, DynamicMetaObject[] dynamicMetaObjectArray)
	{
		if (!Validate("TryGetIndex"))
		{
			return base.BindGetIndex(getIndexBinder, dynamicMetaObjectArray);
		}
		return ResolveDynamicMetaObject("TryGetIndex", getIndexBinder, ResolveExpression(dynamicMetaObjectArray), (DynamicMetaObject dynamicMetaObj24) => getIndexBinder.FallbackGetIndex(this, dynamicMetaObjectArray, dynamicMetaObj24), null);
	}

	public override DynamicMetaObject BindSetIndex(SetIndexBinder setIndexBinder, DynamicMetaObject[] dynamicMetaObjectArray, DynamicMetaObject dynamicMetaObject)
	{
		if (!Validate("TrySetIndex"))
		{
			return base.BindSetIndex(setIndexBinder, dynamicMetaObjectArray, dynamicMetaObject);
		}
		return ResolveDynamicMetaObject2("TrySetIndex", setIndexBinder, ResolveExpressionDynamicMetaObject(dynamicMetaObjectArray, dynamicMetaObject), (DynamicMetaObject dynamicMetaObj2) => setIndexBinder.FallbackSetIndex(this, dynamicMetaObjectArray, dynamicMetaObject, dynamicMetaObj2));
	}

	public override DynamicMetaObject BindDeleteIndex(DeleteIndexBinder deleteIndexBinder, DynamicMetaObject[] dynamicMetaObjectArray)
	{
		if (!Validate("TryDeleteIndex"))
		{
			return base.BindDeleteIndex(deleteIndexBinder, dynamicMetaObjectArray);
		}
		return ResolveDynamicMetaObject3("TryDeleteIndex", deleteIndexBinder, ResolveExpression(dynamicMetaObjectArray), (DynamicMetaObject dynamicMetaObj4) => deleteIndexBinder.FallbackDeleteIndex(this, dynamicMetaObjectArray, dynamicMetaObj4));
	}

	private static Expression[] GetExpression()
	{
		return CollectionHelper.GetValue<Expression>();
	}

	private static IEnumerable<Expression> CreateExpression(DynamicMetaObject[] dynamicMetaObjectArray)
	{
		return dynamicMetaObjectArray.Select(delegate(DynamicMetaObject dynamicMetaObj15)
		{
			Expression expression = dynamicMetaObj15.Expression;
			return (!expression.Type.IsValidType10()) ? expression : Expression.Convert(expression, typeof(object));
		});
	}

	private static Expression[] ResolveExpression(DynamicMetaObject[] dynamicMetaObjectArray)
	{
		return new NewArrayExpression[1] { Expression.NewArrayInit(typeof(object), CreateExpression(dynamicMetaObjectArray)) };
	}

	private static Expression[] ResolveExpressionDynamicMetaObject(DynamicMetaObject[] dynamicMetaObjectArray, DynamicMetaObject dynamicMetaObject)
	{
		Expression expression = dynamicMetaObject.Expression;
		return new Expression[2]
		{
			Expression.NewArrayInit(typeof(object), CreateExpression(dynamicMetaObjectArray)),
			expression.Type.IsValidType10() ? Expression.Convert(expression, typeof(object)) : expression
		};
	}

	private static ConstantExpression ResolveConstantExpression(DynamicMetaObjectBinder dynamicMetaObjectBinder)
	{
		Type type = dynamicMetaObjectBinder.GetType();
		while (!type.IsValidType9())
		{
			type = type.ResolveType();
		}
		return Expression.Constant(dynamicMetaObjectBinder, type);
	}

	private DynamicMetaObject ResolveDynamicMetaObject(string value, DynamicMetaObjectBinder dynamicMetaObjectBinder, IEnumerable<Expression> items, DynamicMetaObjectHandler dynamicMetaObjectHandler, DynamicMetaObjectHandler dynamicMetaObjectHandler2)
	{
		DynamicMetaObject dynamicMetaObject = dynamicMetaObjectHandler(null);
		return ResolveDynamicMetaObjectString(value, dynamicMetaObjectBinder, items, dynamicMetaObject, dynamicMetaObjectHandler2);
	}

	private DynamicMetaObject ResolveDynamicMetaObjectString(string value, DynamicMetaObjectBinder dynamicMetaObjectBinder, IEnumerable<Expression> items, DynamicMetaObject dynamicMetaObject, DynamicMetaObjectHandler dynamicMetaObjectHandler)
	{
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), null);
		IList<Expression> list = new List<Expression>();
		list.Add(Expression.Convert(base.Expression, typeof(T)));
		list.Add(ResolveConstantExpression(dynamicMetaObjectBinder));
		list.AddEntry(items);
		list.Add(parameterExpression);
		DynamicMetaObject dynamicMetaObject2 = new DynamicMetaObject(parameterExpression, BindingRestrictions.Empty);
		if (dynamicMetaObjectBinder.ReturnType != typeof(object))
		{
			dynamicMetaObject2 = new DynamicMetaObject(Expression.Convert(dynamicMetaObject2.Expression, dynamicMetaObjectBinder.ReturnType), dynamicMetaObject2.Restrictions);
		}
		if (dynamicMetaObjectHandler != null)
		{
			dynamicMetaObject2 = dynamicMetaObjectHandler(dynamicMetaObject2);
		}
		return new DynamicMetaObject(Expression.Block(new ParameterExpression[1] { parameterExpression }, Expression.Condition(Expression.Call(Expression.Constant(__value), typeof(BoosterX.Core.BinaryOperationBinderHandler<T>).GetMethod(value), list), dynamicMetaObject2.Expression, dynamicMetaObject.Expression, dynamicMetaObjectBinder.ReturnType)), GetBindingRestrictions().Merge(dynamicMetaObject2.Restrictions).Merge(dynamicMetaObject.Restrictions));
	}

	private DynamicMetaObject ResolveDynamicMetaObject2(string value, DynamicMetaObjectBinder dynamicMetaObjectBinder, IEnumerable<Expression> items, DynamicMetaObjectHandler dynamicMetaObjectHandler)
	{
		DynamicMetaObject dynamicMetaObject = dynamicMetaObjectHandler(null);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(object), null);
		IList<Expression> list = new List<Expression>();
		list.Add(Expression.Convert(base.Expression, typeof(T)));
		list.Add(ResolveConstantExpression(dynamicMetaObjectBinder));
		list.AddEntry(items);
		list[list.Count - 1] = Expression.Assign(parameterExpression, list[list.Count - 1]);
		return new DynamicMetaObject(Expression.Block(new ParameterExpression[1] { parameterExpression }, Expression.Condition(Expression.Call(Expression.Constant(__value), typeof(BoosterX.Core.BinaryOperationBinderHandler<T>).GetMethod(value), list), parameterExpression, dynamicMetaObject.Expression, typeof(object))), GetBindingRestrictions().Merge(dynamicMetaObject.Restrictions));
	}

	private DynamicMetaObject ResolveDynamicMetaObject3(string value, DynamicMetaObjectBinder dynamicMetaObjectBinder, Expression[] expressionArray, DynamicMetaObjectHandler dynamicMetaObjectHandler)
	{
		DynamicMetaObject dynamicMetaObject = dynamicMetaObjectHandler(null);
		IList<Expression> list = new List<Expression>();
		list.Add(Expression.Convert(base.Expression, typeof(T)));
		list.Add(ResolveConstantExpression(dynamicMetaObjectBinder));
		list.AddEntry(expressionArray);
		return new DynamicMetaObject(Expression.Condition(Expression.Call(Expression.Constant(__value), typeof(BoosterX.Core.BinaryOperationBinderHandler<T>).GetMethod(value), list), Expression.Empty(), dynamicMetaObject.Expression, typeof(void)), GetBindingRestrictions().Merge(dynamicMetaObject.Restrictions));
	}

	private BindingRestrictions GetBindingRestrictions()
	{
		if (base.Value == null && base.HasValue)
		{
			return BindingRestrictions.GetInstanceRestriction(base.Expression, null);
		}
		return BindingRestrictions.GetTypeRestriction(base.Expression, base.LimitType);
	}

	public override IEnumerable<string> GetDynamicMemberNames()
	{
		return __value.ResolveString((T)base.Value);
	}
}
