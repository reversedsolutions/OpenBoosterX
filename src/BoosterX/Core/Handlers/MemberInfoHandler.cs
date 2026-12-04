using System;
using System.Globalization;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal abstract class MemberInfoHandler
{
	protected internal MemberInfoHandler()
	{
	}

	public Func<T, object> ComputeMemberInfo<T>(MemberInfo memberInfo)
	{
		if (memberInfo is PropertyInfo propertyInfo)
		{
			if (propertyInfo.PropertyType.IsByRef)
			{
				throw new InvalidOperationException("Could not create getter for {0}. ByRef return values are not supported.".FormatText(CultureInfo.InvariantCulture, propertyInfo));
			}
			return Compute2<T>(propertyInfo);
		}
		if (!(memberInfo is FieldInfo fieldInfo))
		{
			throw new Exception("Could not create getter for {0}.".FormatText(CultureInfo.InvariantCulture, memberInfo));
		}
		return Compute2<T>(fieldInfo);
	}

	public Action<T, object> Compute4<T>(MemberInfo memberInfo)
	{
		if (memberInfo is PropertyInfo propertyInfo)
		{
			return Compute3<T>(propertyInfo);
		}
		if (!(memberInfo is FieldInfo fieldInfo))
		{
			throw new Exception("Could not create setter for {0}.".FormatText(CultureInfo.InvariantCulture, memberInfo));
		}
		return Compute3<T>(fieldInfo);
	}

	public abstract BoosterX.Core.MethodInvoker<T, object> ResolveMethodInvoker<T>(MethodBase methodBase);

	public abstract BoosterX.Core.ParameterizedConstructor<object> ResolveParameterizedConstructor(MethodBase methodBase);

	public abstract Func<T> Compute<T>(Type type);

	public abstract Func<T, object> Compute2<T>(PropertyInfo propertyInfo);

	public abstract Func<T, object> Compute2<T>(FieldInfo fieldInfo);

	public abstract Action<T, object> Compute3<T>(FieldInfo fieldInfo);

	public abstract Action<T, object> Compute3<T>(PropertyInfo propertyInfo);
}
