using System;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ParameterizedConstructorHandler : MemberInfoHandler
{
	private static readonly ParameterizedConstructorHandler __value = new ParameterizedConstructorHandler();

	internal static MemberInfoHandler GetMemberInfoHandler()
	{
		return __value;
	}

	public override BoosterX.Core.ParameterizedConstructor<object> ResolveParameterizedConstructor(MethodBase methodBase)
	{
		ValidationUtils.ArgumentNotNull(methodBase, "method");
		ConstructorInfo constructorInfo = methodBase as ConstructorInfo;
		if ((object)constructorInfo != null)
		{
			return (object[] args5) => constructorInfo.Invoke(args5);
		}
		return (object[] args6) => methodBase.Invoke(null, args6);
	}

	public override BoosterX.Core.MethodInvoker<T, object> ResolveMethodInvoker<T>(MethodBase methodBase)
	{
		ValidationUtils.ArgumentNotNull(methodBase, "method");
		ConstructorInfo constructorInfo = methodBase as ConstructorInfo;
		if ((object)constructorInfo != null)
		{
			return (T item10, object[] args10P1) => constructorInfo.Invoke(args10P1);
		}
		return (T item11, object[] args11P1) => methodBase.Invoke(item11, args11P1);
	}

	public override Func<T> Compute<T>(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		if (type.IsValidType10())
		{
			return () => (T)Activator.CreateInstance(type);
		}
		ConstructorInfo constructorInfo = ReflectionUtils.ResolveConstructorInfoType(type, flag: true);
		if (constructorInfo == null)
		{
			throw new InvalidOperationException("Unable to find default constructor for " + type.FullName);
		}
		return () => (T)constructorInfo.Invoke(null);
	}

	public override Func<T, object> Compute2<T>(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		return (T item8) => propertyInfo.GetValue(item8, null);
	}

	public override Func<T, object> Compute2<T>(FieldInfo fieldInfo)
	{
		ValidationUtils.ArgumentNotNull(fieldInfo, "fieldInfo");
		return (T item15) => fieldInfo.GetValue(item15);
	}

	public override Action<T, object> Compute3<T>(FieldInfo fieldInfo)
	{
		ValidationUtils.ArgumentNotNull(fieldInfo, "fieldInfo");
		return delegate(T item13, object target13P1)
		{
			fieldInfo.SetValue(item13, target13P1);
		};
	}

	public override Action<T, object> Compute3<T>(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		return delegate(T item17, object target17P1)
		{
			propertyInfo.SetValue(item17, target17P1, null);
		};
	}
}
