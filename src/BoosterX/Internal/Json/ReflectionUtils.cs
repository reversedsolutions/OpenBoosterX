using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal static class ReflectionUtils
{
	public static readonly Type[] TypeArray;

	static ReflectionUtils()
	{
		TypeArray = Type.EmptyTypes;
	}

	public static bool IsValidPropertyInfo(this PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic: true);
		if (getMethod != null && getMethod.IsVirtual)
		{
			return true;
		}
		getMethod = propertyInfo.GetSetMethod(nonPublic: true);
		if (getMethod != null && getMethod.IsVirtual)
		{
			return true;
		}
		return false;
	}

	public static MethodInfo ResolveMethodInfo(this PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "propertyInfo");
		MethodInfo getMethod = propertyInfo.GetGetMethod(nonPublic: true);
		if (getMethod != null)
		{
			return getMethod.GetBaseDefinition();
		}
		return propertyInfo.GetSetMethod(nonPublic: true)?.GetBaseDefinition();
	}

	public static bool IsValidPropertyInfo2(PropertyInfo propertyInfo)
	{
		MethodInfo getMethod = propertyInfo.GetGetMethod();
		if (getMethod != null && getMethod.IsPublic)
		{
			return true;
		}
		MethodInfo setMethod = propertyInfo.GetSetMethod();
		if (setMethod != null && setMethod.IsPublic)
		{
			return true;
		}
		return false;
	}

	public static Type ResolveType(object value)
	{
		return value?.GetType();
	}

	public static string FormatText(Type type, JsonSerializerKind6 jsonSerializerKind6, ITypeProvider typeProvider)
	{
		string text = FormatTextType(type, typeProvider);
		return jsonSerializerKind6 switch
		{
			(JsonSerializerKind6)1 => text, 
			(JsonSerializerKind6)0 => BuildText(text), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static string FormatTextType(Type type, ITypeProvider typeProvider)
	{
		if (typeProvider != null)
		{
			typeProvider.BindToName(type, out var text, out var text2);
			return text2 + ((text == null) ? string.Empty : (", " + text));
		}
		return type.AssemblyQualifiedName;
	}

	private static string BuildText(string value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (char c in value)
		{
			switch (c)
			{
			default:
				flag3 = false;
				if (!flag2)
				{
					stringBuilder.Append(c);
				}
				break;
			case ']':
				flag = false;
				flag2 = false;
				flag3 = false;
				stringBuilder.Append(c);
				break;
			case '[':
				flag = false;
				flag2 = false;
				flag3 = true;
				stringBuilder.Append(c);
				break;
			case ',':
				if (flag3)
				{
					stringBuilder.Append(c);
				}
				else if (!flag)
				{
					flag = true;
					stringBuilder.Append(c);
				}
				else
				{
					flag2 = true;
				}
				break;
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsValidType(Type type, bool flag)
	{
		ValidationUtils.ArgumentNotNull(type, "t");
		if (type.IsValidType10())
		{
			return true;
		}
		return ResolveConstructorInfoType(type, flag) != null;
	}

	public static ConstructorInfo ResolveConstructorInfo(Type type)
	{
		return ResolveConstructorInfoType(type, flag: false);
	}

	public static ConstructorInfo ResolveConstructorInfoType(Type type, bool flag)
	{
		BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
		if (flag)
		{
			bindingFlags |= BindingFlags.NonPublic;
		}
		return type.GetConstructors(bindingFlags).SingleOrDefault((ConstructorInfo constructorInf5) => !ByteHelper.CreateBoolean2(constructorInf5.GetParameters()));
	}

	public static bool IsValidType2(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "t");
		if (type.IsValidType10())
		{
			return IsValidType3(type);
		}
		return true;
	}

	public static bool IsValidType3(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "t");
		if (type.IsValidType3())
		{
			return type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static Type ResolveType2(Type type)
	{
		if (!IsValidType3(type))
		{
			return type;
		}
		return Nullable.GetUnderlyingType(type);
	}

	public static Type ResolveType3(Type type)
	{
		if (type.IsByRef && type.HasElementType)
		{
			return type.GetElementType();
		}
		return type;
	}

	public static bool IsValidType4(Type type, Type type2)
	{
		if (!type.IsValidType3())
		{
			return false;
		}
		return type.GetGenericTypeDefinition() == type2;
	}

	public static bool IsValidType5(Type type, Type type2)
	{
		Type type3;
		return TryGetValue(type, type2, out type3);
	}

	public static bool TryGetValue(Type type, Type type2, out Type type3)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		ValidationUtils.ArgumentNotNull(type2, "genericInterfaceDefinition");
		if (type2.IsValidType2() && type2.IsValidType4())
		{
			if (type.IsValidType2() && type.IsValidType3())
			{
				Type genericTypeDefinition = type.GetGenericTypeDefinition();
				if (type2 == genericTypeDefinition)
				{
					type3 = type;
					return true;
				}
			}
			Type[] interfaces = type.GetInterfaces();
			int num = 0;
			Type type4;
			while (true)
			{
				if (num < interfaces.Length)
				{
					type4 = interfaces[num];
					if (type4.IsValidType3())
					{
						Type genericTypeDefinition2 = type4.GetGenericTypeDefinition();
						if (type2 == genericTypeDefinition2)
						{
							break;
						}
					}
					num++;
					continue;
				}
				type3 = null;
				return false;
			}
			type3 = type4;
			return true;
		}
		throw new ArgumentNullException("'{0}' is not a generic interface definition.".FormatText(CultureInfo.InvariantCulture, type2));
	}

	public static bool IsValidType6(Type type, Type type2)
	{
		Type type3;
		return TryGetValueType(type, type2, out type3);
	}

	public static bool TryGetValueType(Type type, Type type2, out Type type3)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		ValidationUtils.ArgumentNotNull(type2, "genericClassDefinition");
		if (!type2.IsValidType6() || !type2.IsValidType4())
		{
			throw new ArgumentNullException("'{0}' is not a generic class definition.".FormatText(CultureInfo.InvariantCulture, type2));
		}
		return TryGetValue2(type, type2, out type3);
	}

	private static bool TryGetValue2(Type type, Type type2, out Type type3)
	{
		Type type4 = type;
		do
		{
			if (!type4.IsValidType3() || !(type2 == type4.GetGenericTypeDefinition()))
			{
				type4 = type4.ResolveType();
				continue;
			}
			type3 = type4;
			return true;
		}
		while (type4 != null);
		type3 = null;
		return false;
	}

	public static Type ResolveType4(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		if (type.IsArray)
		{
			return type.GetElementType();
		}
		if (TryGetValue(type, typeof(IEnumerable<>), out var type2))
		{
			if (type2.IsValidType4())
			{
				throw new Exception("Type {0} is not a collection.".FormatText(CultureInfo.InvariantCulture, type));
			}
			return type2.GetGenericArguments()[0];
		}
		if (!typeof(IEnumerable).IsAssignableFrom(type))
		{
			throw new Exception("Type {0} is not a collection.".FormatText(CultureInfo.InvariantCulture, type));
		}
		return null;
	}

	public static void TryResolve(Type type, out Type type2, out Type type3)
	{
		ValidationUtils.ArgumentNotNull(type, "dictionaryType");
		if (TryGetValue(type, typeof(IDictionary<, >), out var type4))
		{
			if (type4.IsValidType4())
			{
				throw new Exception("Type {0} is not a dictionary.".FormatText(CultureInfo.InvariantCulture, type));
			}
			Type[] genericArguments = type4.GetGenericArguments();
			type2 = genericArguments[0];
			type3 = genericArguments[1];
		}
		else
		{
			if (!typeof(IDictionary).IsAssignableFrom(type))
			{
				throw new Exception("Type {0} is not a dictionary.".FormatText(CultureInfo.InvariantCulture, type));
			}
			type2 = null;
			type3 = null;
		}
	}

	public static Type ResolveTypeMemberInfo(MemberInfo memberInfo)
	{
		ValidationUtils.ArgumentNotNull(memberInfo, "member");
		return memberInfo.ResolveMemberTypes() switch
		{
			MemberTypes.Field => ((FieldInfo)memberInfo).FieldType, 
			MemberTypes.Event => ((EventInfo)memberInfo).EventHandlerType, 
			MemberTypes.Property => ((PropertyInfo)memberInfo).PropertyType, 
			MemberTypes.Method => ((MethodInfo)memberInfo).ReturnType, 
			_ => throw new ArgumentException("MemberInfo must be of type FieldInfo, PropertyInfo, EventInfo or MethodInfo", "memberInfo"), 
		};
	}

	public static bool Matches(Type type)
	{
		if (!type.IsValidType10())
		{
			return false;
		}
		Attribute[] array = ResolveAttribute(type, null, flag2: false);
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				if (string.Equals(array[num].GetType().FullName, "System.Runtime.CompilerServices.IsByRefLikeAttribute", StringComparison.Ordinal))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public static bool IsValidPropertyInfo3(PropertyInfo propertyInfo)
	{
		ValidationUtils.ArgumentNotNull(propertyInfo, "property");
		return propertyInfo.GetIndexParameters().Length != 0;
	}

	public static object Compute(MemberInfo memberInfo, object target)
	{
		ValidationUtils.ArgumentNotNull(memberInfo, "member");
		ValidationUtils.ArgumentNotNull(target, "target");
		switch (memberInfo.ResolveMemberTypes())
		{
		default:
			throw new ArgumentException("MemberInfo '{0}' is not of type FieldInfo or PropertyInfo".FormatText(CultureInfo.InvariantCulture, memberInfo.Name), "memberInfo");
		case MemberTypes.Property:
			try
			{
				return ((PropertyInfo)memberInfo).GetValue(target, null);
			}
			catch (TargetParameterCountException innerException)
			{
				throw new ArgumentException("MemberInfo '{0}' has index parameters".FormatText(CultureInfo.InvariantCulture, memberInfo.Name), innerException);
			}
		case MemberTypes.Field:
			return ((FieldInfo)memberInfo).GetValue(target);
		}
	}

	public static void ApplyMemberInfo(MemberInfo memberInfo, object target, object obj2)
	{
		ValidationUtils.ArgumentNotNull(memberInfo, "member");
		ValidationUtils.ArgumentNotNull(target, "target");
		switch (memberInfo.ResolveMemberTypes())
		{
		default:
			throw new ArgumentException("MemberInfo '{0}' must be of type FieldInfo or PropertyInfo".FormatText(CultureInfo.InvariantCulture, memberInfo.Name), "memberInfo");
		case MemberTypes.Property:
			((PropertyInfo)memberInfo).SetValue(target, obj2, null);
			break;
		case MemberTypes.Field:
			((FieldInfo)memberInfo).SetValue(target, obj2);
			break;
		}
	}

	public static bool IsValidMemberInfo(MemberInfo memberInfo, bool flag)
	{
		switch (memberInfo.ResolveMemberTypes())
		{
		default:
			return false;
		case MemberTypes.Property:
		{
			PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
			if (!propertyInfo.CanRead)
			{
				return false;
			}
			if (flag)
			{
				return true;
			}
			return propertyInfo.GetGetMethod(flag) != null;
		}
		case MemberTypes.Field:
		{
			FieldInfo fieldInfo = (FieldInfo)memberInfo;
			if (flag)
			{
				return true;
			}
			if (fieldInfo.IsPublic)
			{
				return true;
			}
			return false;
		}
		}
	}

	public static bool IsValidMemberInfo2(MemberInfo memberInfo, bool flag, bool flag2)
	{
		switch (memberInfo.ResolveMemberTypes())
		{
		default:
			return false;
		case MemberTypes.Property:
		{
			PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
			if (!propertyInfo.CanWrite)
			{
				return false;
			}
			if (flag)
			{
				return true;
			}
			return propertyInfo.GetSetMethod(flag) != null;
		}
		case MemberTypes.Field:
		{
			FieldInfo fieldInfo = (FieldInfo)memberInfo;
			if (fieldInfo.IsLiteral)
			{
				return false;
			}
			if (fieldInfo.IsInitOnly && !flag2)
			{
				return false;
			}
			if (flag)
			{
				return true;
			}
			if (fieldInfo.IsPublic)
			{
				return true;
			}
			return false;
		}
		}
	}

	public static List<MemberInfo> ResolveMemberInfo(Type type, BindingFlags bindingFlags)
	{
		List<MemberInfo> list = new List<MemberInfo>();
		list.AddRange(CreateFieldInfo(type, bindingFlags));
		list.AddRange(ResolvePropertyInfo(type, bindingFlags));
		List<MemberInfo> list2 = new List<MemberInfo>(list.Count);
		foreach (IGrouping<string, MemberInfo> item in list.GroupBy((MemberInfo memberInfo6) => memberInfo6.Name))
		{
			if (item.Count() == 1)
			{
				list2.Add(item.First());
				continue;
			}
			List<MemberInfo> list3 = new List<MemberInfo>();
			foreach (MemberInfo memberInfo7 in item)
			{
				if (list3.Count == 0)
				{
					list3.Add(memberInfo7);
				}
				else if ((!IsValidMemberInfo3(memberInfo7, bindingFlags) || memberInfo7.Name == "Item") && !list3.Any((MemberInfo memberInfo2) => memberInfo2.DeclaringType == memberInfo7.DeclaringType))
				{
					list3.Add(memberInfo7);
				}
			}
			list2.AddRange(list3);
		}
		return list2;
	}

	private static bool IsValidMemberInfo3(MemberInfo memberInfo, BindingFlags bindingFlags)
	{
		if (memberInfo.ResolveMemberTypes() != MemberTypes.Property)
		{
			return false;
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
		if (!propertyInfo.IsValidPropertyInfo())
		{
			return false;
		}
		Type declaringType = propertyInfo.DeclaringType;
		if (!declaringType.IsValidType3())
		{
			return false;
		}
		Type genericTypeDefinition = declaringType.GetGenericTypeDefinition();
		if (genericTypeDefinition == null)
		{
			return false;
		}
		MemberInfo[] member = genericTypeDefinition.GetMember(propertyInfo.Name, bindingFlags);
		if (member.Length == 0)
		{
			return false;
		}
		if (!ResolveTypeMemberInfo(member[0]).IsGenericParameter)
		{
			return false;
		}
		return true;
	}

	public static T Compute2<T>(object value) where T : Attribute
	{
		return Compute3<T>(value, flag: true);
	}

	public static T Compute3<T>(object value, bool flag) where T : Attribute
	{
		T[] array = Compute4<T>(value, flag);
		if (array == null)
		{
			return null;
		}
		return ByteHelper.Compute2(array);
	}

	public static T[] Compute4<T>(object value, bool flag) where T : Attribute
	{
		Attribute[] array = ResolveAttribute(value, typeof(T), flag);
		if (array is T[] result)
		{
			return result;
		}
		return array.Cast<T>().ToArray();
	}

	public static Attribute[] ResolveAttribute(object value, Type type, bool flag2)
	{
		ValidationUtils.ArgumentNotNull(value, "attributeProvider");
		if (!(value is Type type2))
		{
			if (!(value is Assembly element))
			{
				if (!(value is MemberInfo element2))
				{
					if (!(value is Module element3))
					{
						if (!(value is ParameterInfo element4))
						{
							ICustomAttributeProvider customAttributeProvider = (ICustomAttributeProvider)value;
							return (Attribute[])((type != null) ? customAttributeProvider.GetCustomAttributes(type, flag2) : customAttributeProvider.GetCustomAttributes(flag2));
						}
						if (!(type != null))
						{
							return Attribute.GetCustomAttributes(element4, flag2);
						}
						return Attribute.GetCustomAttributes(element4, type, flag2);
					}
					if (!(type != null))
					{
						return Attribute.GetCustomAttributes(element3, flag2);
					}
					return Attribute.GetCustomAttributes(element3, type, flag2);
				}
				if (!(type != null))
				{
					return Attribute.GetCustomAttributes(element2, flag2);
				}
				return Attribute.GetCustomAttributes(element2, type, flag2);
			}
			if (!(type != null))
			{
				return Attribute.GetCustomAttributes(element);
			}
			return Attribute.GetCustomAttributes(element, type);
		}
		return ((type != null) ? type2.GetCustomAttributes(type, flag2) : type2.GetCustomAttributes(flag2)).Cast<Attribute>().ToArray();
	}

	public static BoosterX.Core.CoreRecord<string, string> ResolveCoreRecord(string value)
	{
		int? num = ResolveInt32(value);
		string item;
		string item2;
		if (num.HasValue)
		{
			item = value.IsWhitespaceString(0, num.GetValueOrDefault());
			item2 = value.IsWhitespaceString(num.GetValueOrDefault() + 1, value.Length - num.GetValueOrDefault() - 1);
		}
		else
		{
			item = value;
			item2 = null;
		}
		return new BoosterX.Core.CoreRecord<string, string>(item2, item);
	}

	private static int? ResolveInt32(string value)
	{
		int num = 0;
		for (int i = 0; i < value.Length; i++)
		{
			switch (value[i])
			{
			case ']':
				num--;
				break;
			case '[':
				num++;
				break;
			case ',':
				if (num == 0)
				{
					return i;
				}
				break;
			}
		}
		return null;
	}

	public static MemberInfo ResolveMemberInfoType(Type type, MemberInfo memberInfo)
	{
		if (memberInfo.ResolveMemberTypes() == MemberTypes.Property)
		{
			PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
			Type[] types = propertyInfo.GetIndexParameters().Select((ParameterInfo parameterInfo7) => parameterInfo7.ParameterType).ToArray();
			return type.GetProperty(propertyInfo.Name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, propertyInfo.PropertyType, types, null);
		}
		return type.GetMember(memberInfo.Name, memberInfo.ResolveMemberTypes(), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).SingleOrDefault();
	}

	public static IEnumerable<FieldInfo> CreateFieldInfo(Type type, BindingFlags bindingFlags)
	{
		ValidationUtils.ArgumentNotNull(type, "targetType");
		List<MemberInfo> list = new List<MemberInfo>(type.GetFields(bindingFlags));
		ApplyMemberInfo2(list, type, bindingFlags);
		return list.Cast<FieldInfo>();
	}

	private static void ApplyMemberInfo2(IList<MemberInfo> items, Type type, BindingFlags bindingFlags)
	{
		Type type2 = type;
		if ((bindingFlags & BindingFlags.NonPublic) == 0)
		{
			return;
		}
		BindingFlags bindingAttr = bindingFlags.ResolveBindingFlags(BindingFlags.Public);
		while ((type2 = type2.ResolveType()) != null)
		{
			IEnumerable<FieldInfo> items2 = type2.GetFields(bindingAttr).Where((FieldInfo fieldInfo8) => fieldInfo8.IsPrivate);
			items.AddEntry(items2);
		}
	}

	public static IEnumerable<PropertyInfo> ResolvePropertyInfo(Type type, BindingFlags bindingFlags)
	{
		ValidationUtils.ArgumentNotNull(type, "targetType");
		List<PropertyInfo> list = new List<PropertyInfo>(type.GetProperties(bindingFlags));
		if (type.IsValidType2())
		{
			Type[] interfaces = type.GetInterfaces();
			foreach (Type type2 in interfaces)
			{
				list.AddRange(type2.GetProperties(bindingFlags));
			}
		}
		AddEntry(list, type, bindingFlags);
		for (int j = 0; j < list.Count; j++)
		{
			PropertyInfo propertyInfo = list[j];
			if (propertyInfo.DeclaringType != type)
			{
				PropertyInfo value = (PropertyInfo)ResolveMemberInfoType(propertyInfo.DeclaringType, propertyInfo);
				list[j] = value;
			}
		}
		return list;
	}

	public static BindingFlags ResolveBindingFlags(this BindingFlags bindingFlags, BindingFlags bindingFlags2)
	{
		if ((bindingFlags & bindingFlags2) != bindingFlags2)
		{
			return bindingFlags;
		}
		return bindingFlags ^ bindingFlags2;
	}

	private static void AddEntry(IList<PropertyInfo> items, Type type, BindingFlags bindingFlags)
	{
		Type type2 = type;
		while ((type2 = type2.ResolveType()) != null)
		{
			PropertyInfo[] properties = type2.GetProperties(bindingFlags);
			foreach (PropertyInfo propertyInfo17 in properties)
			{
				PropertyInfo propertyInfo16 = propertyInfo17;
				if (!propertyInfo16.IsValidPropertyInfo())
				{
					if (!IsValidPropertyInfo2(propertyInfo16))
					{
						int num = items.CalculateValue((PropertyInfo propertyInfo12) => propertyInfo12.Name == propertyInfo16.Name);
						if (num == -1)
						{
							items.Add(propertyInfo16);
						}
						else if (!IsValidPropertyInfo2(items[num]))
						{
							items[num] = propertyInfo16;
						}
					}
					else if (items.CalculateValue((PropertyInfo propertyInfo13) => propertyInfo13.Name == propertyInfo16.Name && propertyInfo13.DeclaringType == propertyInfo16.DeclaringType) == -1)
					{
						items.Add(propertyInfo16);
					}
					continue;
				}
				MethodInfo methodInfo = propertyInfo16.ResolveMethodInfo();
				Type declaringType;
				if ((object)methodInfo != null)
				{
					declaringType = methodInfo.DeclaringType;
					if ((object)declaringType != null)
					{
						goto IL_00f9;
					}
				}
				declaringType = propertyInfo16.DeclaringType;
				goto IL_00f9;
				IL_00f9:
				Type targetType = declaringType;
				if (items.CalculateValue(delegate(PropertyInfo propertyInfo15)
				{
					if (!(propertyInfo15.Name == propertyInfo16.Name) || !propertyInfo15.IsValidPropertyInfo())
					{
						return false;
					}
					MethodInfo methodInfo2 = propertyInfo15.ResolveMethodInfo();
					Type declaringType2;
					if ((object)methodInfo2 != null)
					{
						declaringType2 = methodInfo2.DeclaringType;
						if ((object)declaringType2 != null)
						{
							goto IL_0041;
						}
					}
					declaringType2 = propertyInfo15.DeclaringType;
					goto IL_0041;
					IL_0041:
					return declaringType2.IsAssignableFrom(targetType);
				}) == -1)
				{
					items.Add(propertyInfo16);
				}
			}
		}
	}

	public static bool IsValidType7(Type type, Type type2, string text2)
	{
		return type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Any((MethodInfo methodInfo10) => methodInfo10.Name == text2 && methodInfo10.DeclaringType != type2 && methodInfo10.GetBaseDefinition().DeclaringType == type2);
	}

	public static object ComputeType(Type type)
	{
		if (!type.IsValidType10())
		{
			return null;
		}
		switch (JToken.ResolveEmptyMode(type))
		{
		case EmptyMode.BigInteger:
			return default(BigInteger);
		case EmptyMode.Boolean:
			return false;
		case EmptyMode.Char:
		case EmptyMode.SByte:
		case EmptyMode.Int16:
		case EmptyMode.UInt16:
		case EmptyMode.Int32:
		case EmptyMode.Byte:
		case EmptyMode.UInt32:
			return 0;
		case EmptyMode.Int64:
		case EmptyMode.UInt64:
			return 0L;
		case EmptyMode.Single:
			return 0f;
		case EmptyMode.Double:
			return 0.0;
		case EmptyMode.DateTime:
			return default(DateTime);
		case EmptyMode.DateTimeOffset:
			return default(DateTimeOffset);
		case EmptyMode.Decimal:
			return 0m;
		default:
			if (IsValidType2(type))
			{
				return null;
			}
			return Activator.CreateInstance(type);
		case EmptyMode.Guid:
			return default(Guid);
		}
	}
}
