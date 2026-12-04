using System;
using System.Collections.Generic;
using System.Reflection;

namespace BoosterX.Core;

internal static class DelegateExtensions
{
	public static MethodInfo ResolveMethodInfo(this Delegate _delegate)
	{
		return _delegate.Method;
	}

	public static MemberTypes ResolveMemberTypes(this MemberInfo memberInfo)
	{
		return memberInfo.MemberType;
	}

	public static bool IsValidType(this Type type)
	{
		return type.ContainsGenericParameters;
	}

	public static bool IsValidType2(this Type type)
	{
		return type.IsInterface;
	}

	public static bool IsValidType3(this Type type)
	{
		return type.IsGenericType;
	}

	public static bool IsValidType4(this Type type)
	{
		return type.IsGenericTypeDefinition;
	}

	public static Type ResolveType(this Type type)
	{
		return type.BaseType;
	}

	public static Assembly ResolveAssembly(this Type type)
	{
		return type.Assembly;
	}

	public static bool IsValidType5(this Type type)
	{
		return type.IsEnum;
	}

	public static bool IsValidType6(this Type type)
	{
		return type.IsClass;
	}

	public static bool IsValidType7(this Type type)
	{
		return type.IsSealed;
	}

	public static bool IsValidType8(this Type type)
	{
		return type.IsAbstract;
	}

	public static bool IsValidType9(this Type type)
	{
		return type.IsVisible;
	}

	public static bool IsValidType10(this Type type)
	{
		return type.IsValueType;
	}

	public static bool IsValidType11(this Type type)
	{
		return type.IsPrimitive;
	}

	public static bool TryGetValue(this Type type, string text, out Type type2)
	{
		if (type.TryGetValueType(text, out type2))
		{
			return true;
		}
		Type[] interfaces = type.GetInterfaces();
		int num = 0;
		while (true)
		{
			if (num < interfaces.Length)
			{
				if (string.Equals(interfaces[num].Name, text, StringComparison.Ordinal))
				{
					break;
				}
				num++;
				continue;
			}
			type2 = null;
			return false;
		}
		type2 = type;
		return true;
	}

	public static bool TryGetValueType(this Type type, string text, out Type type2)
	{
		Type type3 = type;
		while (true)
		{
			if (type3 != null)
			{
				if (string.Equals(type3.FullName, text, StringComparison.Ordinal))
				{
					break;
				}
				type3 = type3.ResolveType();
				continue;
			}
			type2 = null;
			return false;
		}
		type2 = type3;
		return true;
	}

	public static bool IsValidType12(this Type type, string text)
	{
		Type type2;
		return type.TryGetValueType(text, out type2);
	}

	public static bool IsValidType13(this Type type, Type type2)
	{
		Type type3 = type;
		while (type3 != null)
		{
			foreach (Type item in (IEnumerable<Type>)type3.GetInterfaces())
			{
				if (item == type2 || (item != null && item.IsValidType13(type2)))
				{
					return true;
				}
			}
			type3 = type3.ResolveType();
		}
		return false;
	}
}
