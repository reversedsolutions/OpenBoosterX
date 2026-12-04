using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal static class JsonTypeReflector
{
	private static class SubEntry
	{
		internal static readonly BoosterX.Core.ConcurrentDictionaryEntry<Type, Type> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<Type, Type>(ResolveType2);
	}

	private static class SubEntry2
	{
		internal static readonly BoosterX.Core.ConcurrentDictionaryEntry<Type, Func<object[], object>> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<Type, Func<object[], object>>(ComputeType);
	}

	private static bool? _isEnabled;

	private static bool? _isEnabled2;

	private static CreatorModel _creatorModel;

	public static T Compute<T>(object value) where T : Attribute
	{
		return BoosterX.Core.CoreUtility6<T>.Compute(value);
	}

	public static bool TryGetValue(Type type, out TypeConverter typeConverter)
	{
		typeConverter = TypeDescriptor.GetConverter(type);
		if (typeConverter != null)
		{
			Type type2 = typeConverter.GetType();
			if (!string.Equals(type2.FullName, "System.ComponentModel.ComponentConverter", StringComparison.Ordinal) && !string.Equals(type2.FullName, "System.ComponentModel.ReferenceConverter", StringComparison.Ordinal) && !string.Equals(type2.FullName, "System.Windows.Forms.Design.DataSourceConverter", StringComparison.Ordinal) && type2 != typeof(TypeConverter))
			{
				return typeConverter.CanConvertTo(typeof(string));
			}
		}
		return false;
	}

	public static DataContractAttribute ResolveDataContractAttribute(Type type)
	{
		Type type2 = type;
		DataContractAttribute dataContractAttribute;
		while (true)
		{
			if (type2 != null)
			{
				dataContractAttribute = BoosterX.Core.CoreUtility6<DataContractAttribute>.Compute(type2);
				if (dataContractAttribute != null)
				{
					break;
				}
				type2 = type2.ResolveType();
				continue;
			}
			return null;
		}
		return dataContractAttribute;
	}

	public static DataMemberAttribute ResolveDataMemberAttribute(MemberInfo memberInfo)
	{
		if (memberInfo.ResolveMemberTypes() == MemberTypes.Field)
		{
			return BoosterX.Core.CoreUtility6<DataMemberAttribute>.Compute(memberInfo);
		}
		PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
		DataMemberAttribute dataMemberAttribute = BoosterX.Core.CoreUtility6<DataMemberAttribute>.Compute(propertyInfo);
		if (dataMemberAttribute == null && propertyInfo.IsValidPropertyInfo())
		{
			Type type = propertyInfo.DeclaringType;
			while (dataMemberAttribute == null && type != null)
			{
				PropertyInfo propertyInfo2 = (PropertyInfo)ReflectionUtils.ResolveMemberInfoType(type, propertyInfo);
				if (propertyInfo2 != null && propertyInfo2.IsValidPropertyInfo())
				{
					dataMemberAttribute = BoosterX.Core.CoreUtility6<DataMemberAttribute>.Compute(propertyInfo2);
				}
				type = type.ResolveType();
			}
		}
		return dataMemberAttribute;
	}

	public static MemberSerialization ResolveMemberSerialization(Type type, bool flag)
	{
		JsonObjectAttribute jsonObjectAttribute = Compute<JsonObjectAttribute>(type);
		if (jsonObjectAttribute != null)
		{
			return jsonObjectAttribute.MemberSerialization;
		}
		if (ResolveDataContractAttribute(type) != null)
		{
			return (MemberSerialization)1;
		}
		if (!flag && Validate2(type))
		{
			return (MemberSerialization)2;
		}
		return (MemberSerialization)0;
	}

	public static JsonConverter3 ResolveJsonConverter3(object value)
	{
		JsonConverterAttribute jsonConverterAttribute = Compute<JsonConverterAttribute>(value);
		if (jsonConverterAttribute != null)
		{
			Func<object[], object> func = SubEntry2._concurrentDictionaryEntry.Compute(jsonConverterAttribute.GetType());
			if (func != null)
			{
				return (JsonConverter3)func(jsonConverterAttribute.Value);
			}
		}
		return null;
	}

	public static JsonConverter3 ResolveJsonConverter3Type(Type type, object[] args)
	{
		return (JsonConverter3)SubEntry2._concurrentDictionaryEntry.Compute(type)(args);
	}

	public static CoreController18 ResolveCoreController18(Type type, object[] args)
	{
		return (CoreController18)SubEntry2._concurrentDictionaryEntry.Compute(type)(args);
	}

	public static CoreController18 ResolveCoreController18JsonContainerAttribute(JsonContainerAttribute jsonContainerAttribute)
	{
		if (jsonContainerAttribute.GetCoreController18() == null)
		{
			if (jsonContainerAttribute.TargetType2 == null)
			{
				return null;
			}
			jsonContainerAttribute.SetCoreController18(ResolveCoreController18(jsonContainerAttribute.TargetType2, jsonContainerAttribute.Value2));
		}
		return jsonContainerAttribute.GetCoreController18();
	}

	private static Func<object[], object> ComputeType(Type type)
	{
		Func<object> factory = (ReflectionUtils.IsValidType(type, flag: false) ? GetMemberInfoHandler().Compute<object>(type) : null);
		return delegate(object[] args2)
		{
			try
			{
				if (args2 != null)
				{
					Type[] types = args2.Select(delegate(object value5)
					{
						if (value5 == null)
						{
							throw new InvalidOperationException("Cannot pass a null parameter to the constructor.");
						}
						return value5.GetType();
					}).ToArray();
					ConstructorInfo constructor = type.GetConstructor(types);
					if (!(constructor != null))
					{
						throw new BoosterXException3("No matching parameterized constructor found for '{0}'.".FormatText(CultureInfo.InvariantCulture, type));
					}
					return GetMemberInfoHandler().ResolveParameterizedConstructor(constructor)(args2);
				}
				if (factory == null)
				{
					throw new BoosterXException3("No parameterless constructor defined for '{0}'.".FormatText(CultureInfo.InvariantCulture, type));
				}
				return factory();
			}
			catch (Exception exception)
			{
				throw new BoosterXException3("Error creating '{0}'.".FormatText(CultureInfo.InvariantCulture, type), exception);
			}
		};
	}

	private static Type ResolveType(Type type)
	{
		return SubEntry._concurrentDictionaryEntry.Compute(type);
	}

	private static Type ResolveType2(Type type)
	{
		Attribute[] array = ReflectionUtils.ResolveAttribute(type, null, flag2: true);
		int num = 0;
		Attribute attribute;
		Type type2;
		while (true)
		{
			if (num < array.Length)
			{
				attribute = array[num];
				type2 = attribute.GetType();
				if (string.Equals(type2.FullName, "System.ComponentModel.DataAnnotations.MetadataTypeAttribute", StringComparison.Ordinal))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		if (_creatorModel == null)
		{
			_creatorModel = CreatorModel.Create(type2, new string[1] { "MetadataClassType" });
		}
		return (Type)_creatorModel.Compute(attribute, "MetadataClassType");
	}

	private static T Compute2<T>(Type type) where T : Attribute
	{
		Type type2 = ResolveType(type);
		T val;
		if (type2 != null)
		{
			val = ReflectionUtils.Compute3<T>(type2, flag: true);
			if (val != null)
			{
				return val;
			}
		}
		val = ReflectionUtils.Compute3<T>(type, flag: true);
		if (val != null)
		{
			return val;
		}
		Type[] interfaces = type.GetInterfaces();
		int num = 0;
		while (true)
		{
			if (num < interfaces.Length)
			{
				val = ReflectionUtils.Compute3<T>(interfaces[num], flag: true);
				if (val != null)
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return val;
	}

	private static T ComputeMemberInfo<T>(MemberInfo memberInfo) where T : Attribute
	{
		Type type = ResolveType(memberInfo.DeclaringType);
		T val;
		if (type != null)
		{
			MemberInfo memberInfo2 = ReflectionUtils.ResolveMemberInfoType(type, memberInfo);
			if (memberInfo2 != null)
			{
				val = ReflectionUtils.Compute3<T>(memberInfo2, flag: true);
				if (val != null)
				{
					return val;
				}
			}
		}
		val = ReflectionUtils.Compute3<T>(memberInfo, flag: true);
		if (val != null)
		{
			return val;
		}
		if (memberInfo.DeclaringType != null)
		{
			Type[] interfaces = memberInfo.DeclaringType.GetInterfaces();
			for (int i = 0; i < interfaces.Length; i++)
			{
				MemberInfo memberInfo3 = ReflectionUtils.ResolveMemberInfoType(interfaces[i], memberInfo);
				if (memberInfo3 != null)
				{
					val = ReflectionUtils.Compute3<T>(memberInfo3, flag: true);
					if (val != null)
					{
						return val;
					}
				}
			}
		}
		return null;
	}

	public static bool Validate(object value)
	{
		return ReflectionUtils.Compute3<NonSerializedAttribute>(value, flag: false) != null;
	}

	public static bool Validate2(object value)
	{
		return ReflectionUtils.Compute3<SerializableAttribute>(value, flag: false) != null;
	}

	public static T Compute3<T>(object value) where T : Attribute
	{
		if (value is Type type)
		{
			return Compute2<T>(type);
		}
		if (value is MemberInfo memberInfo)
		{
			return ComputeMemberInfo<T>(memberInfo);
		}
		return ReflectionUtils.Compute3<T>(value, flag: true);
	}

	[SecuritySafeCritical]
	public static bool Validate3()
	{
		if (!_isEnabled.HasValue)
		{
			try
			{
				new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Demand();
				new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess).Demand();
				new SecurityPermission(SecurityPermissionFlag.SkipVerification).Demand();
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
				new SecurityPermission(PermissionState.Unrestricted).Demand();
				_isEnabled = true;
			}
			catch (Exception)
			{
				_isEnabled = false;
			}
		}
		return _isEnabled.GetValueOrDefault();
	}

	public static bool Validate4()
	{
		if (!_isEnabled2.HasValue)
		{
			AppDomain currentDomain = AppDomain.CurrentDomain;
			_isEnabled2 = currentDomain.IsHomogenous && currentDomain.IsFullyTrusted;
		}
		return _isEnabled2.GetValueOrDefault();
	}

	public static MemberInfoHandler GetMemberInfoHandler()
	{
		if (Validate3())
		{
			return DynamicMethodHandler.GetInstance();
		}
		return ParameterizedConstructorHandler.GetMemberInfoHandler();
	}
}
