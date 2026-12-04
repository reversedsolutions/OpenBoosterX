using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal class ShouldSerializeService : IJsonContractProvider
{
	internal sealed class SubEntry<T, T1> : IEnumerable, IEnumerable<KeyValuePair<object, object>>
	{
		private readonly IEnumerable<KeyValuePair<T, T1>> _enumerable;

		public SubEntry(IEnumerable<KeyValuePair<T, T1>> items)
		{
			ValidationUtils.ArgumentNotNull(items, "e");
			_enumerable = items;
		}

		public IEnumerator<KeyValuePair<object, object>> GetEnumerator()
		{
			foreach (KeyValuePair<T, T1> item in _enumerable)
			{
				yield return new KeyValuePair<object, object>(item.Key, item.Value);
			}
		}

		IEnumerator<KeyValuePair<object, object>> IEnumerable<KeyValuePair<object, object>>.GetEnumerator()
		{

			return this.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	internal sealed class SubEntry2
	{
		public Func<object, object> Factory;

		public MemberInfo MemberInfo;
	}

	private static readonly IJsonContractProvider _jsonContractProvider = new ShouldSerializeService();

	private static readonly string[] _entries = new string[3] { "System.IO.DriveInfo", "System.IO.FileInfo", "System.IO.DirectoryInfo" };

	private static readonly JsonConverter3[] _jsonConverter3Array = new JsonConverter3[10]
	{
		new CreatorModelJsonConverter(),
		new CustomJsonConverter11(),
		new XmlService7(),
		new ToArrayService(),
		new CustomJsonConverter2(),
		new CustomJsonConverter9(),
		new ConcurrentDictionaryEntryJsonConverter(),
		new CustomJsonConverter7(),
		new CustomJsonConverter8(),
		new CustomJsonConverter6()
	};

	private readonly CustomCharHandler _customCharHandler = new CustomCharHandler();

	private readonly BoosterX.Core.ConcurrentDictionaryEntry<Type, JsonContract> _concurrentDictionaryEntry;

	private BindingFlags _bindingFlags;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	public CoreController18 CoreController18 { get; set; }

	public ShouldSerializeService()
	{
		SetFlag2(enabled: true);
		SetBindingFlags(BindingFlags.Instance | BindingFlags.Public);
		_concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<Type, JsonContract>(ResolveJsonContract2);
	}

	internal static IJsonContractProvider GetIJsonContractProvider()
	{
		return _jsonContractProvider;
	}

	public bool Validate()
	{
		return JsonTypeReflector.Validate3();
	}

	public BindingFlags GetBindingFlags()
	{
		return _bindingFlags;
	}

	public void SetBindingFlags(BindingFlags bindingFlags)
	{
		_bindingFlags = bindingFlags;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public virtual JsonContract ResolveJsonContract(Type type)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		return _concurrentDictionaryEntry.Compute(type);
	}

	JsonContract IJsonContractProvider.ResolveJsonContract(Type type)
	{

		return this.ResolveJsonContract(type);
	}

	private static bool IsValidMemberInfo(MemberInfo memberInfo)
	{
		if (memberInfo is PropertyInfo propertyInfo)
		{
			if (ReflectionUtils.IsValidPropertyInfo3(propertyInfo))
			{
				return false;
			}
			return !ReflectionUtils.Matches(propertyInfo.PropertyType);
		}
		if (memberInfo is FieldInfo fieldInfo)
		{
			return !ReflectionUtils.Matches(fieldInfo.FieldType);
		}
		return true;
	}

	protected virtual List<MemberInfo> ResolveMemberInfo(Type type)
	{
		bool flag = GetFlag3();
		MemberSerialization memberSerialization = JsonTypeReflector.ResolveMemberSerialization(type, flag);
		IEnumerable<MemberInfo> enumerable = ReflectionUtils.ResolveMemberInfo(type, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Where((MemberInfo memberInfo20) => !(memberInfo20 is PropertyInfo propertyInfo) || !ReflectionUtils.IsValidPropertyInfo3(propertyInfo));
		List<MemberInfo> list = new List<MemberInfo>();
		if (memberSerialization != (MemberSerialization)2)
		{
			DataContractAttribute dataContractAttribute = JsonTypeReflector.ResolveDataContractAttribute(type);
			List<MemberInfo> list2 = ReflectionUtils.ResolveMemberInfo(type, GetBindingFlags()).Where(IsValidMemberInfo).ToList();
			foreach (MemberInfo item in enumerable)
			{
				if (GetFlag() || !item.IsDefined(typeof(CompilerGeneratedAttribute), inherit: true))
				{
					if (list2.Contains(item))
					{
						list.Add(item);
					}
					else if (JsonTypeReflector.Compute3<JsonPropertyAttribute>(item) != null)
					{
						list.Add(item);
					}
					else if (JsonTypeReflector.Compute3<JsonRequiredAttribute>(item) != null)
					{
						list.Add(item);
					}
					else if (dataContractAttribute != null && JsonTypeReflector.Compute3<DataMemberAttribute>(item) != null)
					{
						list.Add(item);
					}
					else if (memberSerialization == (MemberSerialization)2 && item.ResolveMemberTypes() == MemberTypes.Field)
					{
						list.Add(item);
					}
				}
			}
			if (type.TryGetValueType("System.Data.Objects.DataClasses.EntityObject", out var _))
			{
				list = list.Where(IsValidMemberInfo2).ToList();
			}
			if (typeof(Exception).IsAssignableFrom(type))
			{
				list = list.Where((MemberInfo memberInfo21) => !string.Equals(memberInfo21.Name, "TargetSite", StringComparison.Ordinal)).ToList();
			}
		}
		else
		{
			foreach (MemberInfo item2 in enumerable)
			{
				if (item2 is FieldInfo fieldInfo && !fieldInfo.IsStatic)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	private bool IsValidMemberInfo2(MemberInfo memberInfo)
	{
		if (memberInfo is PropertyInfo propertyInfo && propertyInfo.PropertyType.IsValidType3() && propertyInfo.PropertyType.GetGenericTypeDefinition().FullName == "System.Data.Objects.DataClasses.EntityReference`1")
		{
			return false;
		}
		return true;
	}

	protected virtual TypeManager2 ResolveTypeManager2(Type type)
	{
		TypeManager2 typeManager = new TypeManager2(type);
		ApplyJsonContract(typeManager);
		bool flag = GetFlag3();
		typeManager.SetMemberSerialization(JsonTypeReflector.ResolveMemberSerialization(typeManager._targetType, flag));
		typeManager.TypeKeyedCollection.AddEntry(ResolveDefaultValueModel3(typeManager._targetType, typeManager.GetMemberSerialization()));
		Func<string, string> func = null;
		JsonObjectAttribute jsonObjectAttribute = JsonTypeReflector.Compute<JsonObjectAttribute>(typeManager._targetType);
		if (jsonObjectAttribute != null)
		{
			typeManager.SetNullableDefaultValueResult(jsonObjectAttribute._defaultValueResult);
			typeManager.SetNullableNullValueHandling(jsonObjectAttribute._nullValueHandling);
			typeManager.SetNullable(jsonObjectAttribute._jsonSerializerKind3);
			if (jsonObjectAttribute.TargetType2 != null)
			{
				CoreController18 coreController18 = JsonTypeReflector.ResolveCoreController18JsonContainerAttribute(jsonObjectAttribute);
				func = (string value17) => coreController18.FormatText4(value17);
			}
		}
		if (func == null)
		{
			func = FormatText2;
		}
		typeManager.String = func;
		if (typeManager._isEnabled5)
		{
			ConstructorInfo constructorInfo = ResolveConstructorInfo(typeManager._targetType);
			if (constructorInfo != null)
			{
				typeManager.ParameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructorInfo);
				typeManager.TypeKeyedCollection2.AddEntry(ResolveDefaultValueModel(constructorInfo, typeManager.TypeKeyedCollection));
			}
			else if (typeManager.GetMemberSerialization() == (MemberSerialization)2)
			{
				if (JsonTypeReflector.Validate4())
				{
					typeManager.Value = typeManager.Compute;
				}
			}
			else if (typeManager.Value != null && !typeManager.GetFlag())
			{
				if (typeManager._targetType.IsValidType10())
				{
					ConstructorInfo constructorInfo2 = ResolveConstructorInfoType(typeManager._targetType, typeManager.TypeKeyedCollection);
					if (constructorInfo2 != null)
					{
						typeManager.ParameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructorInfo2);
						typeManager.TypeKeyedCollection2.AddEntry(ResolveDefaultValueModel(constructorInfo2, typeManager.TypeKeyedCollection));
					}
				}
			}
			else
			{
				ConstructorInfo constructorInfo3 = ResolveConstructorInfo2(typeManager._targetType);
				if (constructorInfo3 != null)
				{
					typeManager.ParameterizedConstructor2 = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructorInfo3);
					typeManager.TypeKeyedCollection2.AddEntry(ResolveDefaultValueModel(constructorInfo3, typeManager.TypeKeyedCollection));
				}
			}
		}
		MemberInfo memberInfo = ResolveMemberInfoType(typeManager._targetType);
		if (memberInfo != null)
		{
			ApplyTypeManager2(typeManager, memberInfo);
		}
		if (Array.IndexOf(_entries, type.FullName) != -1)
		{
			typeManager.CreateStreamingContextEventHandler4().Add(RunAction);
		}
		return typeManager;
	}

	private static void RunAction(object value, StreamingContext streamingContext)
	{
		throw new PathModel3("Unable to serialize instance of '{0}'.".FormatText(CultureInfo.InvariantCulture, value.GetType()));
	}

	private MemberInfo ResolveMemberInfoType(Type type)
	{
		return ResolveType(type).SelectMany(delegate(Type type22)
		{
			List<MemberInfo> list = new List<MemberInfo>();
			list.AddEntry(type22.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			list.AddEntry(type22.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
			return list;
		}).LastOrDefault(delegate(MemberInfo memberInfo23)
		{
			MemberTypes memberTypes = memberInfo23.ResolveMemberTypes();
			if (memberTypes != MemberTypes.Property && memberTypes != MemberTypes.Field)
			{
				return false;
			}
			if (!memberInfo23.IsDefined(typeof(JsonExtensionDataAttribute), inherit: false))
			{
				return false;
			}
			if (!ReflectionUtils.IsValidMemberInfo(memberInfo23, flag: true))
			{
				throw new BoosterXException3("Invalid extension data attribute on '{0}'. Member '{1}' must have a getter.".FormatTextString(CultureInfo.InvariantCulture, FormatTextType(memberInfo23.DeclaringType), memberInfo23.Name));
			}
			if (ReflectionUtils.TryGetValue(ReflectionUtils.ResolveTypeMemberInfo(memberInfo23), typeof(IDictionary<, >), out var type23))
			{
				Type type24 = type23.GetGenericArguments()[0];
				Type type25 = type23.GetGenericArguments()[1];
				if (type24.IsAssignableFrom(typeof(string)) && type25.IsAssignableFrom(typeof(ParentModel)))
				{
					return true;
				}
			}
			throw new BoosterXException3("Invalid extension data attribute on '{0}'. Member '{1}' type must implement IDictionary<string, JToken>.".FormatTextString(CultureInfo.InvariantCulture, FormatTextType(memberInfo23.DeclaringType), memberInfo23.Name));
		});
	}

	private static void ApplyTypeManager2(TypeManager2 typeManager2, MemberInfo memberInfo)
	{
		SubEntry2 subEntry4 = new SubEntry2();
		subEntry4.MemberInfo = memberInfo;
		JsonExtensionDataAttribute jsonExtensionDataAttribute = ReflectionUtils.Compute2<JsonExtensionDataAttribute>(subEntry4.MemberInfo);
		if (jsonExtensionDataAttribute == null)
		{
			return;
		}
		Type type = ReflectionUtils.ResolveTypeMemberInfo(subEntry4.MemberInfo);
		ReflectionUtils.TryGetValue(type, typeof(IDictionary<, >), out var type2);
		Type type3 = type2.GetGenericArguments()[0];
		Type type4 = type2.GetGenericArguments()[1];
		Type type5 = ((!ReflectionUtils.IsValidType4(type, typeof(IDictionary<, >))) ? type : typeof(Dictionary<, >).MakeGenericType(type3, type4));
		subEntry4.Factory = JsonTypeReflector.GetMemberInfoHandler().ComputeMemberInfo<object>(subEntry4.MemberInfo);
		if (jsonExtensionDataAttribute.IsEnabled2)
		{
			SubEntry2 subEntry3 = subEntry4;
			Action<object, object> callback = (ReflectionUtils.IsValidMemberInfo2(subEntry3.MemberInfo, flag: true, flag2: false) ? JsonTypeReflector.GetMemberInfoHandler().Compute4<object>(subEntry3.MemberInfo) : null);
			Func<object> factory = JsonTypeReflector.GetMemberInfoHandler().Compute<object>(type5);
			MethodInfo methodInfo = type.GetProperty("Item", BindingFlags.Instance | BindingFlags.Public, null, type4, new Type[1] { type3 }, null)?.GetSetMethod();
			if (methodInfo == null)
			{
				methodInfo = type2.GetProperty("Item", BindingFlags.Instance | BindingFlags.Public, null, type4, new Type[1] { type3 }, null)?.GetSetMethod();
			}
			BoosterX.Core.MethodInvoker<object, object> methodInvoker = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(methodInfo);
			BoosterXCallback boosterXCallback = delegate(object value13, string text13P1, object obj213P2)
			{
				object obj2 = subEntry3.Factory(value13);
				if (obj2 == null)
				{
					if (callback == null)
					{
						throw new PathModel3("Cannot set value onto extension data member '{0}'. The extension data collection is null and it cannot be set.".FormatText(CultureInfo.InvariantCulture, subEntry3.MemberInfo.Name));
					}
					obj2 = factory();
					callback(value13, obj2);
				}
				methodInvoker(obj2, text13P1, obj213P2);
			};
			typeManager2.SetBoosterXCallback(boosterXCallback);
		}
		if (jsonExtensionDataAttribute.IsEnabled)
		{
			SubEntry2 subEntry2 = subEntry4;
			ConstructorInfo methodBase = typeof(SubEntry<, >).MakeGenericType(type3, type4).GetConstructors().First();
			BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(methodBase);
			KeyValueEnumeratorDelegate keyValueEnumeratorDelegate = delegate(object value11)
			{
				object obj = subEntry2.Factory(value11);
				return (obj == null) ? null : ((IEnumerable<KeyValuePair<object, object>>)parameterizedConstructor(obj));
			};
			typeManager2.SetKeyValueEnumeratorDelegate(keyValueEnumeratorDelegate);
		}
		typeManager2.ApplyType(type4);
	}

	private ConstructorInfo ResolveConstructorInfo(Type type)
	{
		IEnumerator<ConstructorInfo> enumerator = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Where((ConstructorInfo constructorInf24) => constructorInf24.IsDefined(typeof(JsonConstructorAttribute), inherit: true)).GetEnumerator();
		if (enumerator.MoveNext())
		{
			ConstructorInfo current = enumerator.Current;
			if (enumerator.MoveNext())
			{
				throw new BoosterXException3("Multiple constructors with the JsonConstructorAttribute.");
			}
			return current;
		}
		if (type == typeof(Version))
		{
			return type.GetConstructor(new Type[4]
			{
				typeof(int),
				typeof(int),
				typeof(int),
				typeof(int)
			});
		}
		return null;
	}

	private ConstructorInfo ResolveConstructorInfoType(Type type, TypeKeyedCollection typeKeyedCollection)
	{
		IEnumerator<ConstructorInfo> enumerator = ((IEnumerable<ConstructorInfo>)type.GetConstructors()).GetEnumerator();
		if (enumerator.MoveNext())
		{
			ConstructorInfo current = enumerator.Current;
			if (!enumerator.MoveNext())
			{
				ParameterInfo[] parameters = current.GetParameters();
				if (parameters.Length != 0)
				{
					ParameterInfo[] array = parameters;
					int num = 0;
					while (true)
					{
						if (num < array.Length)
						{
							ParameterInfo parameterInfo = array[num];
							DefaultValueModel defaultValueModel = ResolveDefaultValueModelTypeKeyedCollection(typeKeyedCollection, parameterInfo.Name, parameterInfo.ParameterType);
							if (defaultValueModel == null || defaultValueModel.GetFlag3())
							{
								break;
							}
							num++;
							continue;
						}
						return current;
					}
					return null;
				}
			}
		}
		return null;
	}

	private ConstructorInfo ResolveConstructorInfo2(Type type)
	{
		ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
		if (constructors.Length == 1)
		{
			return constructors[0];
		}
		return null;
	}

	protected virtual IList<DefaultValueModel> ResolveDefaultValueModel(ConstructorInfo constructorInfo, TypeKeyedCollection typeKeyedCollection)
	{
		ParameterInfo[] parameters = constructorInfo.GetParameters();
		TypeKeyedCollection typeKeyedCollection2 = new TypeKeyedCollection(constructorInfo.DeclaringType);
		ParameterInfo[] array = parameters;
		foreach (ParameterInfo parameterInfo in array)
		{
			if (parameterInfo.Name == null)
			{
				continue;
			}
			DefaultValueModel defaultValueModel = ResolveDefaultValueModelTypeKeyedCollection(typeKeyedCollection, parameterInfo.Name, parameterInfo.ParameterType);
			if (defaultValueModel != null || parameterInfo.Name != null)
			{
				DefaultValueModel defaultValueModel2 = ResolveDefaultValueModel2(defaultValueModel, parameterInfo);
				if (defaultValueModel2 != null)
				{
					typeKeyedCollection2.AddEntry(defaultValueModel2);
				}
			}
		}
		return typeKeyedCollection2;
	}

	private DefaultValueModel ResolveDefaultValueModelTypeKeyedCollection(TypeKeyedCollection typeKeyedCollection, string text, Type type)
	{
		if (text == null)
		{
			return null;
		}
		DefaultValueModel defaultValueModel = typeKeyedCollection.ResolveDefaultValueModel(text);
		if (defaultValueModel != null && !(defaultValueModel.TargetType != type))
		{
			return defaultValueModel;
		}
		return null;
	}

	protected virtual DefaultValueModel ResolveDefaultValueModel2(DefaultValueModel defaultValueModel, ParameterInfo parameterInfo)
	{
		DefaultValueModel defaultValueModel2 = new DefaultValueModel();
		defaultValueModel2.TargetType = parameterInfo.ParameterType;
		defaultValueModel2.SetAttributeProvider(new AttributeHandler(parameterInfo));
		TryResolveDefaultValueModel(defaultValueModel2, parameterInfo, parameterInfo.Name, parameterInfo.Member.DeclaringType, (MemberSerialization)0, out var _);
		defaultValueModel2.SetFlagBoolean(enabled: false);
		defaultValueModel2.SetFlag2(enabled: true);
		if (defaultValueModel != null)
		{
			defaultValueModel2.RunAction((defaultValueModel2.GetText() != parameterInfo.Name) ? defaultValueModel2.GetText() : defaultValueModel.GetText());
			defaultValueModel2.SetJsonConverter3(defaultValueModel2.GetJsonConverter3() ?? defaultValueModel.GetJsonConverter3());
			if (!defaultValueModel2._defaultValue && defaultValueModel._defaultValue)
			{
				defaultValueModel2.DefaultValue = defaultValueModel.DefaultValue;
			}
			defaultValueModel2._defaultValueResult = defaultValueModel2._defaultValueResult ?? defaultValueModel._defaultValueResult;
			defaultValueModel2.SetNullableBoolean(defaultValueModel2.GetNullable2() ?? defaultValueModel.GetNullable2());
			defaultValueModel2.SetNullableNullValueHandling(defaultValueModel2.GetNullable3() ?? defaultValueModel.GetNullable3());
			defaultValueModel2.SetNullableJsonSerializerKind7(defaultValueModel2.GetNullable4() ?? defaultValueModel.GetNullable4());
			defaultValueModel2.SetNullableJsonSerializerKind2(defaultValueModel2.GetNullable5() ?? defaultValueModel.GetNullable5());
			defaultValueModel2.SetNullableJsonSerializerKind(defaultValueModel2.GetNullable6() ?? defaultValueModel.GetNullable6());
			defaultValueModel2.SetNullableJsonSerializerKind8(defaultValueModel2.GetNullable7() ?? defaultValueModel.GetNullable7());
		}
		return defaultValueModel2;
	}

	protected virtual JsonConverter3 ResolveJsonConverter3(Type type)
	{
		return JsonTypeReflector.ResolveJsonConverter3(type);
	}

	private Func<object> Compute(Type type)
	{
		return JsonTypeReflector.GetMemberInfoHandler().Compute<object>(type);
	}

	private void ApplyJsonContract(JsonContract jsonContract)
	{
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute<JsonContainerAttribute>(jsonContract._targetType);
		if (jsonContainerAttribute != null)
		{
			jsonContract.SetNullable(jsonContainerAttribute._isEnabled);
		}
		else
		{
			DataContractAttribute dataContractAttribute = JsonTypeReflector.ResolveDataContractAttribute(jsonContract._targetType);
			if (dataContractAttribute != null && dataContractAttribute.IsReference)
			{
				jsonContract.SetNullable(true);
			}
		}
		jsonContract.JsonConverter3 = ResolveJsonConverter3(jsonContract._targetType);
		jsonContract.JsonConverter32 = JsonSerializer.ResolveJsonConverter32(_jsonConverter3Array, jsonContract._targetType);
		if (jsonContract._isEnabled5 && (ReflectionUtils.IsValidType(jsonContract._value, flag: true) || jsonContract._value.IsValidType10()))
		{
			jsonContract.Value = Compute(jsonContract._value);
			jsonContract.SetFlag(!jsonContract._value.IsValidType10() && ReflectionUtils.ResolveConstructorInfo(jsonContract._value) == null);
		}
		ApplyJsonContract2(jsonContract, jsonContract._targetType);
	}

	private void ApplyJsonContract2(JsonContract jsonContract, Type type)
	{
		TryResolve(type, out var items, out var items2, out var items3, out var items4, out var items5);
		if (items != null)
		{
			jsonContract.CreateStreamingContextEventHandler4().AddEntry(items);
		}
		if (items2 != null)
		{
			jsonContract.CreateStreamingContextEventHandler3().AddEntry(items2);
		}
		if (items3 != null)
		{
			jsonContract.CreateStreamingContextEventHandler2().AddEntry(items3);
		}
		if (items4 != null)
		{
			jsonContract.CreateStreamingContextEventHandler().AddEntry(items4);
		}
		if (items5 != null)
		{
			jsonContract.CreateSerializationErrorCallback().AddEntry(items5);
		}
	}

	private void TryResolve(Type type, out List<StreamingContextEventHandler> items, out List<StreamingContextEventHandler> items2, out List<StreamingContextEventHandler> items3, out List<StreamingContextEventHandler> items4, out List<SerializationErrorCallback> items5)
	{
		items = null;
		items2 = null;
		items3 = null;
		items4 = null;
		items5 = null;
		foreach (Type item in ResolveType(type))
		{
			MethodInfo methodInfo = null;
			MethodInfo methodInfo2 = null;
			MethodInfo methodInfo3 = null;
			MethodInfo methodInfo4 = null;
			MethodInfo methodInfo5 = null;
			bool flag = IsValidType3(item);
			bool flag2 = IsValidType2(item);
			MethodInfo[] methods = item.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (MethodInfo methodInfo6 in methods)
			{
				if (!methodInfo6.ContainsGenericParameters)
				{
					Type type2 = null;
					ParameterInfo[] parameters = methodInfo6.GetParameters();
					if (!flag && IsValidMethodInfo(methodInfo6, parameters, typeof(OnSerializingAttribute), methodInfo, ref type2))
					{
						items = items ?? new List<StreamingContextEventHandler>();
						items.Add(JsonContract.CreateStreamingContextEventHandlerMethodInfo(methodInfo6));
						methodInfo = methodInfo6;
					}
					if (IsValidMethodInfo(methodInfo6, parameters, typeof(OnSerializedAttribute), methodInfo2, ref type2))
					{
						items2 = items2 ?? new List<StreamingContextEventHandler>();
						items2.Add(JsonContract.CreateStreamingContextEventHandlerMethodInfo(methodInfo6));
						methodInfo2 = methodInfo6;
					}
					if (IsValidMethodInfo(methodInfo6, parameters, typeof(OnDeserializingAttribute), methodInfo3, ref type2))
					{
						items3 = items3 ?? new List<StreamingContextEventHandler>();
						items3.Add(JsonContract.CreateStreamingContextEventHandlerMethodInfo(methodInfo6));
						methodInfo3 = methodInfo6;
					}
					if (!flag2 && IsValidMethodInfo(methodInfo6, parameters, typeof(OnDeserializedAttribute), methodInfo4, ref type2))
					{
						items4 = items4 ?? new List<StreamingContextEventHandler>();
						items4.Add(JsonContract.CreateStreamingContextEventHandlerMethodInfo(methodInfo6));
						methodInfo4 = methodInfo6;
					}
					if (IsValidMethodInfo(methodInfo6, parameters, typeof(OnErrorAttribute), methodInfo5, ref type2))
					{
						items5 = items5 ?? new List<SerializationErrorCallback>();
						items5.Add(JsonContract.CreateSerializationErrorCallbackMethodInfo(methodInfo6));
						methodInfo5 = methodInfo6;
					}
				}
			}
		}
	}

	private static bool IsValidType(Type type)
	{
		if (type.IsValidType3())
		{
			switch (type.GetGenericTypeDefinition().FullName)
			{
			case "System.Collections.Concurrent.ConcurrentQueue`1":
			case "System.Collections.Concurrent.ConcurrentStack`1":
			case "System.Collections.Concurrent.ConcurrentBag`1":
			case "System.Collections.Concurrent.ConcurrentDictionary`2":
			case "System.Collections.ObjectModel.ObservableCollection`1":
				return true;
			}
		}
		return false;
	}

	private static bool IsValidType2(Type type)
	{
		if (IsValidType(type))
		{
			return true;
		}
		if (!(type.Name == "FSharpSet`1") && !(type.Name == "FSharpMap`2"))
		{
			return false;
		}
		return true;
	}

	private static bool IsValidType3(Type type)
	{
		if (IsValidType(type))
		{
			return true;
		}
		if (!(type.Name == "FSharpSet`1") && !(type.Name == "FSharpMap`2"))
		{
			return false;
		}
		return true;
	}

	private List<Type> ResolveType(Type type)
	{
		List<Type> list = new List<Type>();
		Type type2 = type;
		while (type2 != null && type2 != typeof(object))
		{
			list.Add(type2);
			type2 = type2.ResolveType();
		}
		list.Reverse();
		return list;
	}

	protected virtual TypeManager3 ResolveTypeManager3(Type type)
	{
		TypeManager3 typeManager = new TypeManager3(type);
		ApplyJsonContract(typeManager);
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute3<JsonContainerAttribute>(type);
		if (jsonContainerAttribute?.TargetType2 != null)
		{
			CoreController18 coreController18 = JsonTypeReflector.ResolveCoreController18JsonContainerAttribute(jsonContainerAttribute);
			typeManager.String = (string value27) => coreController18.FormatText4(value27);
		}
		else
		{
			typeManager.String = FormatText3;
		}
		ConstructorInfo constructorInfo = ResolveConstructorInfo(typeManager._targetType);
		if (constructorInfo != null)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			Type type2 = ((!(typeManager.GetType() != null) || !(typeManager.GetType2() != null)) ? typeof(IDictionary) : typeof(IEnumerable<>).MakeGenericType(typeof(KeyValuePair<, >).MakeGenericType(typeManager.GetType(), typeManager.GetType2())));
			if (parameters.Length == 0)
			{
				typeManager.SetFlag(enabled: false);
			}
			else
			{
				if (parameters.Length != 1 || !type2.IsAssignableFrom(parameters[0].ParameterType))
				{
					throw new BoosterXException3("Constructor for '{0}' must have no parameters or a single parameter that implements '{1}'.".FormatTextString(CultureInfo.InvariantCulture, ((JsonContract)typeManager).GetType(), type2));
				}
				typeManager.SetFlag(enabled: true);
			}
			typeManager.ParameterizedConstructor2 = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructorInfo);
		}
		return typeManager;
	}

	protected virtual TypeManager ResolveTypeManager(Type type)
	{
		TypeManager typeManager = new TypeManager(type);
		ApplyJsonContract(typeManager);
		ConstructorInfo constructorInfo = ResolveConstructorInfo(typeManager._targetType);
		if (constructorInfo != null)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			Type type2 = ((typeManager.GetType() != null) ? typeof(IEnumerable<>).MakeGenericType(typeManager.GetType()) : typeof(IEnumerable));
			if (parameters.Length == 0)
			{
				typeManager.SetFlagBoolean(enabled: false);
			}
			else
			{
				if (parameters.Length != 1 || !type2.IsAssignableFrom(parameters[0].ParameterType))
				{
					throw new BoosterXException3("Constructor for '{0}' must have no parameters or a single parameter that implements '{1}'.".FormatTextString(CultureInfo.InvariantCulture, ((JsonContract)typeManager).GetType(), type2));
				}
				typeManager.SetFlagBoolean(enabled: true);
			}
			typeManager.ParameterizedConstructor2 = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructorInfo);
		}
		return typeManager;
	}

	protected virtual EmptyModeJsonContract CreateEmptyModeJsonContract(Type type)
	{
		EmptyModeJsonContract emptyModeJsonContract = new EmptyModeJsonContract(type);
		ApplyJsonContract(emptyModeJsonContract);
		return emptyModeJsonContract;
	}

	protected virtual CustomJsonContract CreateCustomJsonContract(Type type)
	{
		CustomJsonContract customJsonContract = new CustomJsonContract(type);
		ApplyJsonContract(customJsonContract);
		return customJsonContract;
	}

	protected virtual CoreItem ResolveCoreItem(Type type)
	{
		CoreItem coreItem = new CoreItem(type);
		ApplyJsonContract(coreItem);
		if (coreItem._isEnabled5)
		{
			ConstructorInfo constructor = coreItem._targetType.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[2]
			{
				typeof(SerializationInfo),
				typeof(StreamingContext)
			}, null);
			if (constructor != null)
			{
				BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructor);
				coreItem.ParameterizedConstructor = parameterizedConstructor;
			}
		}
		return coreItem;
	}

	protected virtual TypeKeyedCollectionManager ResolveTypeKeyedCollectionManager(Type type)
	{
		TypeKeyedCollectionManager typeKeyedCollectionManager = new TypeKeyedCollectionManager(type);
		ApplyJsonContract(typeKeyedCollectionManager);
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute3<JsonContainerAttribute>(type);
		if (jsonContainerAttribute?.TargetType2 != null)
		{
			CoreController18 coreController18 = JsonTypeReflector.ResolveCoreController18JsonContainerAttribute(jsonContainerAttribute);
			typeKeyedCollectionManager.String = (string value29) => coreController18.FormatText4(value29);
		}
		else
		{
			typeKeyedCollectionManager.String = FormatText3;
		}
		typeKeyedCollectionManager.GetTypeKeyedCollection().AddEntry(ResolveDefaultValueModel3(type, (MemberSerialization)0));
		return typeKeyedCollectionManager;
	}

	protected virtual CoreItem14 CreateCoreItem14(Type type)
	{
		CoreItem14 coreItem = new CoreItem14(type);
		ApplyJsonContract(coreItem);
		return coreItem;
	}

	protected internal virtual JsonContract ResolveJsonContract2(Type type)
	{
		Type type2 = ReflectionUtils.ResolveType3(type);
		if (IsValidType4(type2))
		{
			return CreateEmptyModeJsonContract(type);
		}
		type2 = ReflectionUtils.ResolveType2(type2);
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute<JsonContainerAttribute>(type2);
		if (jsonContainerAttribute is JsonObjectAttribute)
		{
			return ResolveTypeManager2(type);
		}
		if (jsonContainerAttribute is CoreController4)
		{
			return ResolveTypeManager(type);
		}
		if (jsonContainerAttribute is CoreItem27)
		{
			return ResolveTypeManager3(type);
		}
		if (!(type2 == typeof(ParentModel)) && !type2.IsSubclassOf(typeof(ParentModel)))
		{
			if (CollectionHelper.IsValidType(type2))
			{
				return ResolveTypeManager3(type);
			}
			if (typeof(IEnumerable).IsAssignableFrom(type2))
			{
				return ResolveTypeManager(type);
			}
			if (IsValidType6(type2))
			{
				return CreateCoreItem14(type);
			}
			if (!GetFlag2() && typeof(ISerializable).IsAssignableFrom(type2) && JsonTypeReflector.Validate2(type2))
			{
				return ResolveCoreItem(type);
			}
			if (typeof(IDynamicMetaObjectProvider).IsAssignableFrom(type2))
			{
				return ResolveTypeKeyedCollectionManager(type);
			}
			if (IsValidType5(type2))
			{
				return CreateEmptyModeJsonContract(type2);
			}
			return ResolveTypeManager2(type);
		}
		return CreateCustomJsonContract(type);
	}

	internal static bool IsValidType4(Type type)
	{
		EmptyMode emptyMode = JToken.ResolveEmptyMode(type);
		if (emptyMode != 0)
		{
			return emptyMode != EmptyMode.Object;
		}
		return false;
	}

	internal static bool IsValidType5(Type type)
	{
		if (!typeof(IConvertible).IsAssignableFrom(type) && (!ReflectionUtils.IsValidType3(type) || !typeof(IConvertible).IsAssignableFrom(Nullable.GetUnderlyingType(type))))
		{
			return false;
		}
		return !typeof(ParentModel).IsAssignableFrom(type);
	}

	internal static bool IsValidType6(Type type)
	{
		if (JsonTypeReflector.TryGetValue(type, out var _))
		{
			return true;
		}
		if (!(type == typeof(Type)) && !type.IsSubclassOf(typeof(Type)))
		{
			return false;
		}
		return true;
	}

	private static bool IsValidMethodInfo(MethodInfo methodInfo, ParameterInfo[] parameterInfoArray, Type type, MethodInfo methodInfo2, ref Type type2)
	{
		if (!methodInfo.IsDefined(type, inherit: false))
		{
			return false;
		}
		if (methodInfo2 != null)
		{
			throw new BoosterXException3("Invalid attribute. Both '{0}' and '{1}' in type '{2}' have '{3}'.".FormatText3(CultureInfo.InvariantCulture, methodInfo, methodInfo2, FormatTextType(methodInfo.DeclaringType), type));
		}
		if (type2 != null)
		{
			throw new BoosterXException3("Invalid Callback. Method '{3}' in type '{2}' has both '{0}' and '{1}'.".FormatText3(CultureInfo.InvariantCulture, type2, type, FormatTextType(methodInfo.DeclaringType), methodInfo));
		}
		if (methodInfo.IsVirtual)
		{
			throw new BoosterXException3("Virtual Method '{0}' of type '{1}' cannot be marked with '{2}' attribute.".FormatText2(CultureInfo.InvariantCulture, methodInfo, FormatTextType(methodInfo.DeclaringType), type));
		}
		if (methodInfo.ReturnType != typeof(void))
		{
			throw new BoosterXException3("Serialization Callback '{1}' in type '{0}' must return void.".FormatTextString(CultureInfo.InvariantCulture, FormatTextType(methodInfo.DeclaringType), methodInfo));
		}
		if (type == typeof(OnErrorAttribute))
		{
			if (parameterInfoArray == null || parameterInfoArray.Length != 2 || parameterInfoArray[0].ParameterType != typeof(StreamingContext) || parameterInfoArray[1].ParameterType != typeof(ErrorModel))
			{
				throw new BoosterXException3("Serialization Error Callback '{1}' in type '{0}' must have two parameters of type '{2}' and '{3}'.".FormatText3(CultureInfo.InvariantCulture, FormatTextType(methodInfo.DeclaringType), methodInfo, typeof(StreamingContext), typeof(ErrorModel)));
			}
		}
		else if (parameterInfoArray == null || parameterInfoArray.Length != 1 || parameterInfoArray[0].ParameterType != typeof(StreamingContext))
		{
			throw new BoosterXException3("Serialization Callback '{1}' in type '{0}' must have a single parameter of type '{2}'.".FormatText2(CultureInfo.InvariantCulture, FormatTextType(methodInfo.DeclaringType), methodInfo, typeof(StreamingContext)));
		}
		type2 = type;
		return true;
	}

	internal static string FormatTextType(Type type)
	{
		if (!type.IsValidType4() && type.IsValidType())
		{
			return "{0}.{1}".FormatTextString(CultureInfo.InvariantCulture, type.Namespace, type.Name);
		}
		return type.FullName;
	}

	protected virtual IList<DefaultValueModel> ResolveDefaultValueModel3(Type type, MemberSerialization memberSerialization)
	{
		List<MemberInfo> obj = ResolveMemberInfo(type) ?? throw new PathModel3("Null collection of serializable members returned.");
		CustomCharHandler customCharHandler = GetCustomCharHandler();
		TypeKeyedCollection typeKeyedCollection = new TypeKeyedCollection(type);
		foreach (MemberInfo item in obj)
		{
			DefaultValueModel defaultValueModel = ResolveDefaultValueModel4(item, memberSerialization);
			if (defaultValueModel != null)
			{
				lock (customCharHandler)
				{
					defaultValueModel.RunAction(customCharHandler.FormatTextString(defaultValueModel.GetText()));
				}
				typeKeyedCollection.AddEntry(defaultValueModel);
			}
		}
		return typeKeyedCollection.OrderBy((DefaultValueModel defaultValueMo25) => defaultValueMo25.GetNullable().GetValueOrDefault(-1)).ToList();
	}

	internal virtual CustomCharHandler GetCustomCharHandler()
	{
		return _customCharHandler;
	}

	protected virtual IBoosterXService5 CreateIBoosterXService5(MemberInfo memberInfo)
	{
		if (Validate())
		{
			return new MemberInfoEntry(memberInfo);
		}
		return new MemberInfoEntry2(memberInfo);
	}

	protected virtual DefaultValueModel ResolveDefaultValueModel4(MemberInfo memberInfo, MemberSerialization memberSerialization)
	{
		DefaultValueModel defaultValueModel = new DefaultValueModel();
		defaultValueModel.TargetType = ReflectionUtils.ResolveTypeMemberInfo(memberInfo);
		defaultValueModel.SetType(memberInfo.DeclaringType);
		defaultValueModel.SetBoosterXService5(CreateIBoosterXService5(memberInfo));
		defaultValueModel.SetAttributeProvider(new AttributeHandler(memberInfo));
		TryResolveDefaultValueModel(defaultValueModel, memberInfo, memberInfo.Name, memberInfo.DeclaringType, memberSerialization, out var flag);
		if (memberSerialization != (MemberSerialization)2)
		{
			defaultValueModel.SetFlagBoolean(ReflectionUtils.IsValidMemberInfo(memberInfo, flag));
			defaultValueModel.SetFlag2(ReflectionUtils.IsValidMemberInfo2(memberInfo, flag, defaultValueModel.GetFlag4()));
		}
		else
		{
			defaultValueModel.SetFlagBoolean(enabled: true);
			defaultValueModel.SetFlag2(enabled: true);
		}
		if (!GetFlag5())
		{
			defaultValueModel.Predicate = ResolvePredicate(memberInfo);
		}
		if (!GetFlag4())
		{
			ApplyDefaultValueModel(defaultValueModel, memberInfo, flag);
		}
		return defaultValueModel;
	}

	private void TryResolveDefaultValueModel(DefaultValueModel defaultValueModel, object target, string text2, Type type, MemberSerialization memberSerialization, out bool flag5)
	{
		DataContractAttribute dataContractAttribute = JsonTypeReflector.ResolveDataContractAttribute(type);
		MemberInfo memberInfo = target as MemberInfo;
		DataMemberAttribute dataMemberAttribute = ((dataContractAttribute == null || !(memberInfo != null)) ? null : JsonTypeReflector.ResolveDataMemberAttribute(memberInfo));
		JsonPropertyAttribute jsonPropertyAttribute = JsonTypeReflector.Compute3<JsonPropertyAttribute>(target);
		JsonRequiredAttribute jsonRequiredAttribute = JsonTypeReflector.Compute3<JsonRequiredAttribute>(target);
		string value;
		bool flag6;
		if (jsonPropertyAttribute != null && jsonPropertyAttribute.PropertyName != null)
		{
			value = jsonPropertyAttribute.PropertyName;
			flag6 = true;
		}
		else if (dataMemberAttribute != null && dataMemberAttribute.Name != null)
		{
			value = dataMemberAttribute.Name;
			flag6 = true;
		}
		else
		{
			value = text2;
			flag6 = false;
		}
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute3<JsonContainerAttribute>(type);
		CoreController18 coreController = ((jsonPropertyAttribute?.TargetType2 != null) ? JsonTypeReflector.ResolveCoreController18(jsonPropertyAttribute.TargetType2, jsonPropertyAttribute.Value2) : ((!(jsonContainerAttribute?.TargetType2 != null)) ? CoreController18 : JsonTypeReflector.ResolveCoreController18JsonContainerAttribute(jsonContainerAttribute)));
		if (coreController != null)
		{
			defaultValueModel.RunAction(coreController.FormatText2(value, flag6));
		}
		else
		{
			defaultValueModel.RunAction(FormatText(value));
		}
		defaultValueModel.SetText(text2);
		bool flag7 = false;
		if (jsonPropertyAttribute != null)
		{
			defaultValueModel._defaultValueResult = jsonPropertyAttribute._defaultValueResult;
			defaultValueModel.SetNullable(jsonPropertyAttribute._count);
			defaultValueModel.SetNullableJsonSerializerKind7(jsonPropertyAttribute._jsonSerializerKind7);
			flag7 = true;
			defaultValueModel.SetNullableNullValueHandling(jsonPropertyAttribute._nullValueHandling);
			defaultValueModel.SetNullableJsonSerializerKind2(jsonPropertyAttribute._jsonSerializerKind2);
			defaultValueModel.SetNullableJsonSerializerKind(jsonPropertyAttribute._jsonSerializerKind);
			defaultValueModel.SetNullableJsonSerializerKind8(jsonPropertyAttribute._jsonSerializerKind8);
			defaultValueModel.SetNullableBoolean(jsonPropertyAttribute._isEnabled);
			defaultValueModel.SetNullable2(jsonPropertyAttribute._isEnabled2);
			defaultValueModel.SetJsonConverter32((jsonPropertyAttribute.TargetType != null) ? JsonTypeReflector.ResolveJsonConverter3Type(jsonPropertyAttribute.TargetType, jsonPropertyAttribute.Value) : null);
			defaultValueModel.SetNullable4(jsonPropertyAttribute._jsonSerializerKind22);
			defaultValueModel.SetNullable3(jsonPropertyAttribute._jsonSerializerKind82);
		}
		else
		{
			defaultValueModel.SetNullableNullValueHandling(null);
			defaultValueModel.SetNullableJsonSerializerKind2(null);
			defaultValueModel.SetNullableJsonSerializerKind(null);
			defaultValueModel.SetNullableJsonSerializerKind8(null);
			defaultValueModel.SetNullableBoolean(null);
			defaultValueModel.SetNullable2(null);
			defaultValueModel.SetJsonConverter32(null);
			defaultValueModel.SetNullable4(null);
			defaultValueModel.SetNullable3(null);
			if (dataMemberAttribute != null)
			{
				defaultValueModel._defaultValueResult = (dataMemberAttribute.IsRequired ? ((DefaultValueResult)1) : ((DefaultValueResult)0));
				defaultValueModel.SetNullable((dataMemberAttribute.Order != -1) ? new int?(dataMemberAttribute.Order) : null);
				defaultValueModel.SetNullableJsonSerializerKind7((!dataMemberAttribute.EmitDefaultValue) ? new JsonSerializerKind7?((JsonSerializerKind7)1) : null);
				flag7 = true;
			}
		}
		if (jsonRequiredAttribute != null)
		{
			defaultValueModel._defaultValueResult = (DefaultValueResult)2;
			flag7 = true;
		}
		defaultValueModel.SetFlag3(flag7);
		bool flag8 = JsonTypeReflector.Compute3<JsonIgnoreAttribute>(target) != null || JsonTypeReflector.Compute3<JsonExtensionDataAttribute>(target) != null || JsonTypeReflector.Validate(target);
		if (memberSerialization != (MemberSerialization)1)
		{
			bool flag9 = false;
			flag9 = JsonTypeReflector.Compute3<IgnoreDataMemberAttribute>(target) != null;
			defaultValueModel.SetFlag(flag8 || flag9);
		}
		else
		{
			defaultValueModel.SetFlag(flag8 || !flag7);
		}
		defaultValueModel.SetJsonConverter3(JsonTypeReflector.ResolveJsonConverter3(target));
		DefaultValueAttribute defaultValueAttribute = JsonTypeReflector.Compute3<DefaultValueAttribute>(target);
		if (defaultValueAttribute != null)
		{
			defaultValueModel.DefaultValue = defaultValueAttribute.Value;
		}
		flag5 = false;
		if ((GetBindingFlags() & BindingFlags.NonPublic) == BindingFlags.NonPublic)
		{
			flag5 = true;
		}
		if (flag7)
		{
			flag5 = true;
		}
		if (memberSerialization == (MemberSerialization)2)
		{
			flag5 = true;
		}
	}

	private Predicate<object> ResolvePredicate(MemberInfo memberInfo)
	{
		MethodInfo method = memberInfo.DeclaringType.GetMethod("ShouldSerialize" + memberInfo.Name, ReflectionUtils.TypeArray);
		if (!(method == null) && !(method.ReturnType != typeof(bool)))
		{
			BoosterX.Core.MethodInvoker<object, object> methodInvoker = JsonTypeReflector.GetMemberInfoHandler().ResolveMethodInvoker<object>(method);
			return (object value9) => (bool)methodInvoker(value9);
		}
		return null;
	}

	private void ApplyDefaultValueModel(DefaultValueModel defaultValueModel, MemberInfo memberInfo, bool flag2)
	{
		MemberInfo memberInfo2 = memberInfo.DeclaringType.GetProperty(memberInfo.Name + "Specified", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (memberInfo2 == null)
		{
			memberInfo2 = memberInfo.DeclaringType.GetField(memberInfo.Name + "Specified", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		if (!(memberInfo2 == null) && !(ReflectionUtils.ResolveTypeMemberInfo(memberInfo2) != typeof(bool)))
		{
			Func<object, object> factory = JsonTypeReflector.GetMemberInfoHandler().ComputeMemberInfo<object>(memberInfo2);
			defaultValueModel.Predicate3 = (object value15) => (bool)factory(value15);
			if (ReflectionUtils.IsValidMemberInfo2(memberInfo2, flag2, flag2: false))
			{
				defaultValueModel.Value = JsonTypeReflector.GetMemberInfoHandler().Compute4<object>(memberInfo2);
			}
		}
	}

	protected virtual string FormatText(string value)
	{
		if (CoreController18 != null)
		{
			return CoreController18.FormatText2(value, flag: false);
		}
		return value;
	}

	protected virtual string FormatText2(string value)
	{
		if (CoreController18 != null)
		{
			return CoreController18.FormatText3(value);
		}
		return value;
	}

	protected virtual string FormatText3(string value)
	{
		if (CoreController18 != null)
		{
			return CoreController18.FormatText4(value);
		}
		return FormatText(value);
	}

	public string FormatTextString(string value)
	{
		return FormatText(value);
	}
}
