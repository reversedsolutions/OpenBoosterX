using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.Serialization;
using BoosterX.Core;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

internal sealed class JsonTextReaderHandler : ErrorModelEntry
{
	internal sealed class SubEntry
	{
		public readonly string Name;

		public DefaultValueModel DefaultValueModel;

		public DefaultValueModel DefaultValueModel2;

		public Kind? Kind;

		public object State;

		public bool IsEnabled;

		public SubEntry(string value)
		{
			Name = value;
		}
	}

	internal enum Kind
	{

	}

	public JsonTextReaderHandler(JsonSerializer jsonSerializer)
		: base(jsonSerializer)
	{
	}

	public void ApplyJsonTextReader(JsonTextReader jsonTextReader, object target)
	{
		ValidationUtils.ArgumentNotNull(target, "target");
		Type type = target.GetType();
		JsonContract jsonContract = _jsonSerializer._jsonContractProvider.ResolveJsonContract(type);
		if (!jsonTextReader.Validate4())
		{
			throw PathModel3.Create(jsonTextReader, "No JSON content found.");
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
		{
			if (jsonContract._jsonContractKind2 == (JsonContractKind2)2)
			{
				TypeManager typeManager = (TypeManager)jsonContract;
				object list;
				if (!typeManager.GetFlag3())
				{
					list = (IList)target;
				}
				else
				{
					IList list2 = typeManager.ResolveIIsReadOnlyModel(target);
					list = list2;
				}
				Compute5((IList)list, jsonTextReader, typeManager, null, null);
				return;
			}
			throw PathModel3.Create(jsonTextReader, "Cannot populate JSON array onto type '{0}'.".FormatText(CultureInfo.InvariantCulture, type));
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.StartObject)
		{
			jsonTextReader.RunAction9();
			string text = null;
			if (_jsonSerializer.GetJsonSerializerKind5() != (JsonSerializerKind5)2 && jsonTextReader.GetJsonToken() == JsonToken.PropertyName && string.Equals(jsonTextReader.Value.ToString(), "$id", StringComparison.Ordinal))
			{
				jsonTextReader.RunAction9();
				text = jsonTextReader.Value?.ToString();
				jsonTextReader.RunAction9();
			}
			if (jsonContract._jsonContractKind2 == (JsonContractKind2)5)
			{
				TypeManager3 typeManager2 = (TypeManager3)jsonContract;
				object dictionary;
				if (!typeManager2.GetFlag())
				{
					dictionary = (IDictionary)target;
				}
				else
				{
					IDictionary dictionary2 = typeManager2.ResolveIKeysModel(target);
					dictionary = dictionary2;
				}
				ComputeDictionary((IDictionary)dictionary, jsonTextReader, typeManager2, null, text);
			}
			else
			{
				if (jsonContract._jsonContractKind2 != (JsonContractKind2)1)
				{
					throw PathModel3.Create(jsonTextReader, "Cannot populate JSON object onto type '{0}'.".FormatText(CultureInfo.InvariantCulture, type));
				}
				Compute9(target, jsonTextReader, (TypeManager2)jsonContract, null, text);
			}
			return;
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected initial token '{0}' when populating object. Expected JSON object or array.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
	}

	private JsonContract ResolveJsonContract(Type type)
	{
		if (type == null)
		{
			return null;
		}
		return ResolveJsonContractType(type);
	}

	private JsonContract ResolveJsonContractType(Type type)
	{
		return _jsonSerializer._jsonContractProvider.ResolveJsonContract(type);
	}

	public object Compute(JsonTextReader jsonTextReader, Type type, bool flag2)
	{
		if (jsonTextReader == null)
		{
			throw new ArgumentNullException("reader");
		}
		JsonContract jsonContract = ResolveJsonContract(type);
		try
		{
			JsonConverter3 jsonConverter = ResolveJsonConverter3(jsonContract, null, null, null);
			if (jsonTextReader.GetJsonToken() == JsonToken.None && !jsonTextReader.IsValidJsonContract(jsonContract, jsonConverter != null))
			{
				if (jsonContract != null && !jsonContract._isEnabled)
				{
					throw PathModel3.Create(jsonTextReader, "No JSON content found and type '{0}' is not nullable.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
				}
				return null;
			}
			object result = ((jsonConverter == null || !jsonConverter.CanExecute2()) ? ComputeJsonTextReader(jsonTextReader, type, jsonContract, null, null, null, null) : ComputeJsonConverter3(jsonConverter, jsonTextReader, type, null));
			if (flag2)
			{
				while (jsonTextReader.Validate())
				{
					if (jsonTextReader.GetJsonToken() != JsonToken.Comment)
					{
						throw PathModel3.Create(jsonTextReader, "Additional text found in JSON string after finishing deserializing object.");
					}
				}
			}
			return result;
		}
		catch (Exception exception)
		{
			if (!Validate(null, jsonContract, null, jsonTextReader as IPathModel, jsonTextReader.Path, exception))
			{
				RunAction();
				throw;
			}
			ApplyJsonTextReader8(jsonTextReader, flag: false, 0);
			return null;
		}
	}

	private JsonSerializerInternalJsonSerializer CreateJsonSerializerInternalJsonSerializer()
	{
		if (__value == null)
		{
			__value = new JsonSerializerInternalJsonSerializer(this);
		}
		return __value;
	}

	private ParentModel ResolveParentModel(JsonTextReader jsonTextReader, JsonContract jsonContract)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		if (jsonContract != null)
		{
			if (jsonContract.GetType() == typeof(CustomHasValuesModel))
			{
				return CustomHasValuesModel.Create(jsonTextReader);
			}
			if (jsonTextReader.GetJsonToken() == JsonToken.Null && !(jsonContract.GetType() == typeof(HasValuesModel)) && !(jsonContract.GetType() == typeof(ParentModel)))
			{
				return null;
			}
		}
		ParentModel parentModel;
		using (HasValuesModelTopModel hasValuesModelTopModel = new HasValuesModelTopModel())
		{
			hasValuesModelTopModel.ApplyJsonTextReader2(jsonTextReader);
			parentModel = hasValuesModelTopModel.GetParentModel2();
		}
		if (jsonContract != null && parentModel != null && !jsonContract.GetType().IsAssignableFrom(parentModel.GetType()))
		{
			throw PathModel3.Create(jsonTextReader, "Deserialized JSON type '{0}' is not compatible with expected type '{1}'.".FormatTextString(CultureInfo.InvariantCulture, parentModel.GetType().FullName, jsonContract.GetType().FullName));
		}
		return parentModel;
	}

	private ParentModel ResolveParentModelJsonTextReader(JsonTextReader jsonTextReader)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		HasValuesModelTopModel hasValuesModelTopModel = new HasValuesModelTopModel();
		try
		{
			hasValuesModelTopModel.RunAction10();
			while (true)
			{
				if (jsonTextReader.GetJsonToken() != JsonToken.PropertyName)
				{
					if (jsonTextReader.GetJsonToken() != JsonToken.Comment)
					{
						break;
					}
				}
				else
				{
					string text = (string)jsonTextReader.Value;
					if (!jsonTextReader.Validate3())
					{
						goto IL_006b;
					}
					if (!IsValidJsonTextReader2(jsonTextReader, text))
					{
						hasValuesModelTopModel.RemoveEntry(text);
						hasValuesModelTopModel.ApplyJsonTextReader(jsonTextReader, flag: true, flag2: true, flag3: false);
					}
				}
				if (jsonTextReader.Validate())
				{
					continue;
				}
				goto IL_006b;
				IL_006b:
				throw PathModel3.Create(jsonTextReader, "Unexpected end when deserializing object.");
			}
			hasValuesModelTopModel.RunAction11();
			return hasValuesModelTopModel.GetParentModel2();
		}
		finally
		{
			((IDisposable)hasValuesModelTopModel).Dispose();
		}
	}

	private object ComputeJsonTextReader(JsonTextReader jsonTextReader, Type type, JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, object obj6)
	{
		if (jsonContract != null && jsonContract._jsonContractKind2 == (JsonContractKind2)8)
		{
			return ResolveParentModel(jsonTextReader, jsonContract);
		}
		do
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.Comment:
				break;
			case JsonToken.StartObject:
				return Compute2(jsonTextReader, type, jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2, obj6);
			case JsonToken.StartArray:
				return Compute3(jsonTextReader, type, jsonContract, defaultValueModel, obj6, null);
			case JsonToken.StartConstructor:
			{
				string target = jsonTextReader.Value.ToString();
				return Compute4(jsonTextReader, target, CultureInfo.InvariantCulture, jsonContract, type);
			}
			case JsonToken.Raw:
				return new CustomHasValuesModel((string)jsonTextReader.Value);
			case JsonToken.String:
			{
				string text = (string)jsonTextReader.Value;
				if (type == typeof(byte[]))
				{
					return Convert.FromBase64String(text);
				}
				if (IsValidType(type, jsonContract, text))
				{
					return null;
				}
				return Compute4(jsonTextReader, text, CultureInfo.InvariantCulture, jsonContract, type);
			}
			case JsonToken.Null:
			case JsonToken.Undefined:
				if (type == typeof(DBNull))
				{
					return DBNull.Value;
				}
				return Compute4(jsonTextReader, jsonTextReader.Value, CultureInfo.InvariantCulture, jsonContract, type);
			default:
				throw PathModel3.Create(jsonTextReader, "Unexpected token while deserializing object: " + jsonTextReader.GetJsonToken());
			case JsonToken.Integer:
			case JsonToken.Float:
			case JsonToken.Boolean:
			case JsonToken.Date:
			case JsonToken.Bytes:
				return Compute4(jsonTextReader, jsonTextReader.Value, CultureInfo.InvariantCulture, jsonContract, type);
			}
		}
		while (jsonTextReader.Validate());
		throw PathModel3.Create(jsonTextReader, "Unexpected end when deserializing object.");
	}

	private static bool IsValidType(Type type, JsonContract jsonContract, string text2)
	{
		if (StringUtils.Validate(text2) && type != null && type != typeof(string) && type != typeof(object) && jsonContract != null)
		{
			return jsonContract._isEnabled;
		}
		return false;
	}

	internal string FormatText(JsonContract jsonContract)
	{
		switch (jsonContract._jsonContractKind2)
		{
		default:
			throw new ArgumentOutOfRangeException();
		case (JsonContractKind2)2:
			return "JSON array (e.g. [1,2,3])";
		case (JsonContractKind2)3:
			return "JSON primitive value (e.g. string, number, boolean, null)";
		case (JsonContractKind2)4:
			return "JSON string value";
		case (JsonContractKind2)1:
		case (JsonContractKind2)5:
		case (JsonContractKind2)6:
		case (JsonContractKind2)7:
			return "JSON object (e.g. {\"name\":\"value\"})";
		}
	}

	private JsonConverter3 ResolveJsonConverter3(JsonContract jsonContract, JsonConverter3 jsonConverter3, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel)
	{
		JsonConverter3 result = null;
		if (jsonConverter3 != null)
		{
			result = jsonConverter3;
		}
		else if (defaultValueModel?.GetJsonConverter33() != null)
		{
			result = defaultValueModel.GetJsonConverter33();
		}
		else if (jsonConverterJsonContract?.GetJsonConverter3() != null)
		{
			result = jsonConverterJsonContract.GetJsonConverter3();
		}
		else if (jsonContract != null)
		{
			if (jsonContract.JsonConverter3 != null)
			{
				result = jsonContract.JsonConverter3;
			}
			else
			{
				JsonConverter3 jsonConverter4 = _jsonSerializer.ResolveJsonConverter3(jsonContract.GetType());
				if (jsonConverter4 != null)
				{
					result = jsonConverter4;
				}
				else if (jsonContract.JsonConverter32 != null)
				{
					result = jsonContract.JsonConverter32;
				}
			}
		}
		return result;
	}

	private object Compute2(JsonTextReader jsonTextReader, Type type, JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, object obj6)
	{
		Type type2 = type;
		string text;
		if (_jsonSerializer.GetJsonSerializerKind5() == (JsonSerializerKind5)2)
		{
			jsonTextReader.RunAction9();
			text = null;
		}
		else if (_jsonSerializer.GetJsonSerializerKind5() == (JsonSerializerKind5)1)
		{
			PathModel4 pathModel = jsonTextReader as PathModel4;
			if (pathModel == null)
			{
				pathModel = (PathModel4)ParentModel.Create4(jsonTextReader).CreateJsonTextReader();
				pathModel.CultureInfo = jsonTextReader.CultureInfo;
				pathModel.SetText(jsonTextReader.GetText2());
				pathModel.ApplyJsonTextReaderKind3(jsonTextReader.GetJsonTextReaderKind3());
				pathModel.ApplyJsonTextReaderKind2(jsonTextReader.GetJsonTextReaderKind2());
				pathModel.ApplyJsonTextReaderKind(jsonTextReader.GetJsonTextReaderKind());
				pathModel.SetFlagBoolean(jsonTextReader.GetFlag2());
				pathModel.RunAction9();
				jsonTextReader = pathModel;
			}
			if (TryGetValue(pathModel, ref type2, ref jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2, obj6, out var obj7, out text))
			{
				return obj7;
			}
		}
		else
		{
			jsonTextReader.RunAction9();
			if (TryGetValueJsonTextReader(jsonTextReader, ref type2, ref jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2, obj6, out var obj8, out text))
			{
				return obj8;
			}
		}
		if (IsValidJsonContract(jsonContract))
		{
			return ResolveParentModelJsonTextReader(jsonTextReader);
		}
		switch (jsonContract._jsonContractKind2)
		{
		case (JsonContractKind2)1:
		{
			bool flag2 = false;
			TypeManager2 typeManager2 = (TypeManager2)jsonContract;
			object obj9 = ((obj6 == null || (!(type2 == type) && !type2.IsAssignableFrom(obj6.GetType()))) ? TryResolve2(jsonTextReader, typeManager2, defaultValueModel, defaultValueModel2, text, out flag2) : obj6);
			if (flag2)
			{
				return obj9;
			}
			return Compute9(obj9, jsonTextReader, typeManager2, defaultValueModel, text);
		}
		case (JsonContractKind2)3:
		{
			EmptyModeJsonContract jsonContract2 = (EmptyModeJsonContract)jsonContract;
			if (_jsonSerializer.GetJsonSerializerKind5() != (JsonSerializerKind5)2 && jsonTextReader.GetJsonToken() == JsonToken.PropertyName && string.Equals(jsonTextReader.Value.ToString(), "$value", StringComparison.Ordinal))
			{
				jsonTextReader.RunAction9();
				if (jsonTextReader.GetJsonToken() == JsonToken.StartObject)
				{
					throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing primitive value: " + jsonTextReader.GetJsonToken());
				}
				object result = ComputeJsonTextReader(jsonTextReader, type2, jsonContract2, defaultValueModel, null, null, obj6);
				jsonTextReader.RunAction9();
				return result;
			}
			goto default;
		}
		default:
		{
			string value = "Cannot deserialize the current JSON object (e.g. {{\"name\":\"value\"}}) into type '{0}' because the type requires a {1} to deserialize correctly." + Environment.NewLine + "To fix this error either change the JSON to a {1} or change the deserialized type so that it is a normal .NET type (e.g. not a primitive type like integer, not a collection type like an array or List<T>) that can be deserialized from a JSON object. JsonObjectAttribute can also be added to the type to force it to deserialize from a JSON object." + Environment.NewLine;
			value = value.FormatTextString(CultureInfo.InvariantCulture, type2, FormatText(jsonContract));
			throw PathModel3.Create(jsonTextReader, value);
		}
		case (JsonContractKind2)5:
		{
			TypeManager3 typeManager = (TypeManager3)jsonContract;
			if (obj6 == null)
			{
				bool flag;
				IDictionary dictionary = TryResolveJsonTextReader(jsonTextReader, typeManager, out flag);
				if (flag)
				{
					if (text != null)
					{
						throw PathModel3.Create(jsonTextReader, "Cannot preserve reference to readonly dictionary, or dictionary created from a non-default constructor: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
					}
					if (jsonContract.CreateStreamingContextEventHandler4().Count > 0)
					{
						throw PathModel3.Create(jsonTextReader, "Cannot call OnSerializing on readonly dictionary, or dictionary created from a non-default constructor: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
					}
					if (jsonContract.CreateSerializationErrorCallback().Count > 0)
					{
						throw PathModel3.Create(jsonTextReader, "Cannot call OnError on readonly list, or dictionary created from a non-default constructor: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
					}
					if (!typeManager.Validate())
					{
						throw PathModel3.Create(jsonTextReader, "Cannot deserialize readonly or fixed size dictionary: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
					}
				}
				ComputeDictionary(dictionary, jsonTextReader, typeManager, defaultValueModel, text);
				if (flag)
				{
					return (typeManager.ParameterizedConstructor2 ?? typeManager.ParameterizedConstructor)(dictionary);
				}
				if (dictionary is IKeysModel keysModel)
				{
					return keysModel.Value;
				}
				return dictionary;
			}
			object dictionary2;
			if (!typeManager.GetFlag() && obj6 is IDictionary)
			{
				dictionary2 = (IDictionary)obj6;
			}
			else
			{
				IDictionary dictionary3 = typeManager.ResolveIKeysModel(obj6);
				dictionary2 = dictionary3;
			}
			return ComputeDictionary((IDictionary)dictionary2, jsonTextReader, typeManager, defaultValueModel, text);
		}
		case (JsonContractKind2)6:
		{
			TypeKeyedCollectionManager typeKeyedCollectionManager = (TypeKeyedCollectionManager)jsonContract;
			return Compute7(jsonTextReader, typeKeyedCollectionManager, defaultValueModel, text);
		}
		case (JsonContractKind2)7:
		{
			CoreItem coreItem = (CoreItem)jsonContract;
			return Compute6(jsonTextReader, coreItem, defaultValueModel, text);
		}
		}
	}

	private bool TryGetValue(PathModel4 pathModel4, ref Type type, ref JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, object obj6, out object obj7, out string text8)
	{
		text8 = null;
		obj7 = null;
		if (pathModel4.GetJsonToken() == JsonToken.StartObject)
		{
			JObject jObject = (JObject)pathModel4.ParentModel;
			NameModel4 nameModel = jObject.ResolveNameModel4String("$ref", StringComparison.Ordinal);
			if (nameModel != null)
			{
				ParentModel value = nameModel.Value;
				if (value.Type != BoosterX.UI.ObjectMode.String && value.Type != BoosterX.UI.ObjectMode.Null)
				{
					throw PathModel3.CreateIPathModel(value, value.Path, "JSON reference {0} property must have a string or null value.".FormatText(CultureInfo.InvariantCulture, "$ref"), null);
				}
				string text9 = (string)(ParentModel)nameModel;
				if (text9 != null)
				{
					ParentModel parentModel = nameModel.Next ?? nameModel.Previous;
					if (parentModel != null)
					{
						throw PathModel3.CreateIPathModel(parentModel, parentModel.Path, "Additional content found in JSON reference object. A JSON reference object should only have a {0} property.".FormatText(CultureInfo.InvariantCulture, "$ref"), null);
					}
					obj7 = _jsonSerializer.CreateIBoosterXService9().Compute(this, text9);
					if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
					{
						_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(pathModel4, pathModel4.Path, "Resolved object reference '{0}' to {1}.".FormatTextString(CultureInfo.InvariantCulture, text9, obj7.GetType())), null);
					}
					pathModel4.RunAction5();
					return true;
				}
			}
			ParentModel parentModel2 = jObject["$type"];
			if (parentModel2 != null)
			{
				string text10 = (string)parentModel2;
				JsonTextReader jsonTextReader = parentModel2.CreateJsonTextReader();
				jsonTextReader.RunAction9();
				ApplyJsonTextReader2(jsonTextReader, ref type, ref jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2, text10);
				if (jObject["$value"] != null)
				{
					while (true)
					{
						pathModel4.RunAction9();
						if (pathModel4.GetJsonToken() != JsonToken.PropertyName || !((string)pathModel4.Value == "$value"))
						{
							pathModel4.RunAction9();
							pathModel4.RunAction5();
							continue;
						}
						break;
					}
					return false;
				}
			}
			ParentModel parentModel3 = jObject["$id"];
			if (parentModel3 != null)
			{
				text8 = (string)parentModel3;
			}
			ParentModel parentModel4 = jObject["$values"];
			if (parentModel4 != null)
			{
				JsonTextReader jsonTextReader2 = parentModel4.CreateJsonTextReader();
				jsonTextReader2.RunAction9();
				obj7 = Compute3(jsonTextReader2, type, jsonContract, defaultValueModel, obj6, text8);
				pathModel4.RunAction5();
				return true;
			}
		}
		pathModel4.RunAction9();
		return false;
	}

	private bool TryGetValueJsonTextReader(JsonTextReader jsonTextReader, ref Type type, ref JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, object obj6, out object obj7, out string text8)
	{
		text8 = null;
		obj7 = null;
		if (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
		{
			string text9 = jsonTextReader.Value.ToString();
			if (text9.Length > 0 && text9[0] == '$')
			{
				bool flag;
				do
				{
					text9 = jsonTextReader.Value.ToString();
					if (!string.Equals(text9, "$ref", StringComparison.Ordinal))
					{
						if (string.Equals(text9, "$type", StringComparison.Ordinal))
						{
							jsonTextReader.RunAction9();
							string text10 = jsonTextReader.Value.ToString();
							ApplyJsonTextReader2(jsonTextReader, ref type, ref jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2, text10);
							jsonTextReader.RunAction9();
							flag = true;
							continue;
						}
						if (string.Equals(text9, "$id", StringComparison.Ordinal))
						{
							jsonTextReader.RunAction9();
							text8 = jsonTextReader.Value?.ToString();
							jsonTextReader.RunAction9();
							flag = true;
							continue;
						}
						if (!string.Equals(text9, "$values", StringComparison.Ordinal))
						{
							flag = false;
							continue;
						}
						jsonTextReader.RunAction9();
						object obj8 = Compute3(jsonTextReader, type, jsonContract, defaultValueModel, obj6, text8);
						jsonTextReader.RunAction9();
						obj7 = obj8;
						return true;
					}
					jsonTextReader.RunAction9();
					if (jsonTextReader.GetJsonToken() == JsonToken.String || jsonTextReader.GetJsonToken() == JsonToken.Null)
					{
						string text11 = jsonTextReader.Value?.ToString();
						jsonTextReader.RunAction9();
						if (text11 == null)
						{
							flag = true;
							continue;
						}
						if (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
						{
							throw PathModel3.Create(jsonTextReader, "Additional content found in JSON reference object. A JSON reference object should only have a {0} property.".FormatText(CultureInfo.InvariantCulture, "$ref"));
						}
						obj7 = _jsonSerializer.CreateIBoosterXService9().Compute(this, text11);
						if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
						{
							_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Resolved object reference '{0}' to {1}.".FormatTextString(CultureInfo.InvariantCulture, text11, obj7.GetType())), null);
						}
						return true;
					}
					throw PathModel3.Create(jsonTextReader, "JSON reference {0} property must have a string or null value.".FormatText(CultureInfo.InvariantCulture, "$ref"));
				}
				while (flag && jsonTextReader.GetJsonToken() == JsonToken.PropertyName);
			}
		}
		return false;
	}

	private void ApplyJsonTextReader2(JsonTextReader jsonTextReader, ref Type type, ref JsonContract jsonContract, DefaultValueModel defaultValueModel, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, string text6)
	{
		if ((defaultValueModel?.GetNullable7() ?? jsonConverterJsonContract?.GetNullable4() ?? defaultValueModel2?.GetNullable9() ?? _jsonSerializer._jsonSerializerKind8) != 0)
		{
			BoosterX.Core.CoreRecord<string, string> coreRecord = ReflectionUtils.ResolveCoreRecord(text6);
			Type type2;
			try
			{
				type2 = _jsonSerializer._typeProvider.BindToType(coreRecord._value, coreRecord.T12);
			}
			catch (Exception exception)
			{
				throw PathModel3.CreateJsonTextReader(jsonTextReader, "Error resolving type specified in JSON '{0}'.".FormatText(CultureInfo.InvariantCulture, text6), exception);
			}
			if (type2 == null)
			{
				throw PathModel3.Create(jsonTextReader, "Type specified in JSON '{0}' was not resolved.".FormatText(CultureInfo.InvariantCulture, text6));
			}
			if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
			{
				_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Resolved type '{0}' to {1}.".FormatTextString(CultureInfo.InvariantCulture, text6, type2)), null);
			}
			if (type != null && type != typeof(IDynamicMetaObjectProvider) && !type.IsAssignableFrom(type2))
			{
				throw PathModel3.Create(jsonTextReader, "Type specified in JSON '{0}' is not compatible with '{1}'.".FormatTextString(CultureInfo.InvariantCulture, type2.AssemblyQualifiedName, type.AssemblyQualifiedName));
			}
			type = type2;
			jsonContract = ResolveJsonContractType(type2);
		}
	}

	private TypeManager ResolveTypeManager(JsonTextReader jsonTextReader, Type type, JsonContract jsonContract)
	{
		if (jsonContract == null)
		{
			throw PathModel3.Create(jsonTextReader, "Could not resolve type '{0}' to a JsonContract.".FormatText(CultureInfo.InvariantCulture, type));
		}
		TypeManager obj = jsonContract as TypeManager;
		if (obj == null)
		{
			string value = "Cannot deserialize the current JSON array (e.g. [1,2,3]) into type '{0}' because the type requires a {1} to deserialize correctly." + Environment.NewLine + "To fix this error either change the JSON to a {1} or change the deserialized type to an array or a type that implements a collection interface (e.g. ICollection, IList) like List<T> that can be deserialized from a JSON array. JsonArrayAttribute can also be added to the type to force it to deserialize from a JSON array." + Environment.NewLine;
			value = value.FormatTextString(CultureInfo.InvariantCulture, type, FormatText(jsonContract));
			throw PathModel3.Create(jsonTextReader, value);
		}
		return obj;
	}

	private object Compute3(JsonTextReader jsonTextReader, Type type, JsonContract jsonContract, DefaultValueModel defaultValueModel, object obj4, string text5)
	{
		if (IsValidJsonContract(jsonContract))
		{
			return ResolveParentModel(jsonTextReader, jsonContract);
		}
		TypeManager typeManager = ResolveTypeManager(jsonTextReader, type, jsonContract);
		if (obj4 == null)
		{
			bool flag;
			IList list = TryResolve(jsonTextReader, typeManager, out flag);
			if (flag)
			{
				if (text5 != null)
				{
					throw PathModel3.Create(jsonTextReader, "Cannot preserve reference to array or readonly list, or list created from a non-default constructor: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
				}
				if (jsonContract.CreateStreamingContextEventHandler4().Count > 0)
				{
					throw PathModel3.Create(jsonTextReader, "Cannot call OnSerializing on an array or readonly list, or list created from a non-default constructor: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
				}
				if (jsonContract.CreateSerializationErrorCallback().Count > 0)
				{
					throw PathModel3.Create(jsonTextReader, "Cannot call OnError on an array or readonly list, or list created from a non-default constructor: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
				}
				if (!typeManager.Validate() && !typeManager.GetFlag2())
				{
					throw PathModel3.Create(jsonTextReader, "Cannot deserialize readonly or fixed size list: {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType()));
				}
			}
			if (!typeManager.GetFlag())
			{
				Compute5(list, jsonTextReader, typeManager, defaultValueModel, text5);
			}
			else
			{
				ComputeList(list, jsonTextReader, typeManager, defaultValueModel, text5);
			}
			if (flag)
			{
				if (typeManager.GetFlag())
				{
					list = CollectionHelper.ResolveArray(list, typeManager.GetType(), jsonContract._value.GetArrayRank());
				}
				else
				{
					if (!typeManager.GetFlag2())
					{
						return (typeManager.ParameterizedConstructor2 ?? typeManager.ParameterizedConstructor)(list);
					}
					Array array = Array.CreateInstance(typeManager.GetType(), list.Count);
					list.CopyTo(array, 0);
					list = array;
				}
			}
			else if (list is IIsReadOnlyModel isReadOnlyModel)
			{
				return isReadOnlyModel.Value;
			}
			return list;
		}
		if (!typeManager.GetFlag4())
		{
			throw PathModel3.Create(jsonTextReader, "Cannot populate list type {0}.".FormatText(CultureInfo.InvariantCulture, jsonContract._value));
		}
		IList list3;
		if (!typeManager.GetFlag3() && obj4 is IList list2)
		{
			list3 = list2;
		}
		else
		{
			IList list4 = typeManager.ResolveIIsReadOnlyModel(obj4);
			list3 = list4;
		}
		return Compute5(list3, jsonTextReader, typeManager, defaultValueModel, text5);
	}

	private bool IsValidJsonContract(JsonContract jsonContract)
	{
		if (jsonContract != null && !(jsonContract.GetType() == typeof(object)) && jsonContract._jsonContractKind2 != (JsonContractKind2)8)
		{
			return jsonContract.GetType() == typeof(IDynamicMetaObjectProvider);
		}
		return true;
	}

	private object Compute4(JsonTextReader jsonTextReader, object target, CultureInfo formatProvider, JsonContract jsonContract, Type type)
	{
		if (type == null)
		{
			return target;
		}
		if (ReflectionUtils.ResolveType(target) != type)
		{
			if (target == null && jsonContract._isEnabled)
			{
				return null;
			}
			try
			{
				if (jsonContract._isEnabled2)
				{
					EmptyModeJsonContract emptyModeJsonContract = (EmptyModeJsonContract)jsonContract;
					DateTime timestamp;
					if (jsonContract._isEnabled3)
					{
						if (target is string text)
						{
							return EnumUtils.IsDigitsOnly(jsonContract._targetType, null, text, flag3: false);
						}
						if (JToken.Validate(emptyModeJsonContract.GetEmptyMode()))
						{
							return Enum.ToObject(jsonContract._targetType, target);
						}
					}
					else if (jsonContract._targetType == typeof(DateTime) && target is string value && DateTimeExtensions2.IsDigitsOnlyString(value, jsonTextReader.GetJsonTextReaderKind2(), jsonTextReader.GetText2(), jsonTextReader.CultureInfo, out timestamp))
					{
						return DateTimeExtensions2.ResolveDateTime(timestamp, jsonTextReader.GetJsonTextReaderKind2());
					}
					if (target is BigInteger bigInteger)
					{
						return JToken.ComputeBigInteger(bigInteger, jsonContract._targetType);
					}
					return Convert.ChangeType(target, jsonContract._targetType, formatProvider);
				}
				return JToken.Compute3(target, formatProvider, jsonContract._targetType);
			}
			catch (Exception exception)
			{
				throw PathModel3.CreateJsonTextReader(jsonTextReader, "Error converting value {0} to type '{1}'.".FormatTextString(CultureInfo.InvariantCulture, ArgumentOutOfRangeExceptionHelper.FormatText(target), type), exception);
			}
		}
		return target;
	}

	private bool IsValidDefaultValueModel(DefaultValueModel defaultValueModel, JsonConverter3 jsonConverter3, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, JsonTextReader jsonTextReader, object obj5)
	{
		if (TryGetValueDefaultValueModel(defaultValueModel, ref jsonConverter3, jsonConverterJsonContract, defaultValueModel2, jsonTextReader, obj5, out var flag, out var obj6, out var jsonContract, out var flag2, out var flag3))
		{
			if (flag3)
			{
				return true;
			}
			return false;
		}
		object obj7;
		if (jsonConverter3 != null && jsonConverter3.CanExecute2())
		{
			if (!flag2 && defaultValueModel.GetFlag2())
			{
				obj6 = defaultValueModel.GetBoosterXService5().Compute(obj5);
			}
			obj7 = ComputeJsonConverter3(jsonConverter3, jsonTextReader, defaultValueModel.TargetType, obj6);
		}
		else
		{
			obj7 = ComputeJsonTextReader(jsonTextReader, defaultValueModel.TargetType, jsonContract, defaultValueModel, jsonConverterJsonContract, defaultValueModel2, flag ? obj6 : null);
		}
		if ((!flag || obj7 != obj6) && IsValidDefaultValueModel2(defaultValueModel, jsonConverterJsonContract as TypeManager2, obj7))
		{
			defaultValueModel.GetBoosterXService5().RunAction(obj5, obj7);
			if (defaultValueModel.Value != null)
			{
				if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
				{
					_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "IsSpecified for property '{0}' on {1} set to true.".FormatTextString(CultureInfo.InvariantCulture, defaultValueModel.GetText(), defaultValueModel.GetType())), null);
				}
				defaultValueModel.Value(obj5, true);
			}
			return true;
		}
		return flag;
	}

	private bool TryGetValueDefaultValueModel(DefaultValueModel defaultValueModel, ref JsonConverter3 jsonConverter3, JsonConverterJsonContract jsonConverterJsonContract, DefaultValueModel defaultValueModel2, JsonTextReader jsonTextReader, object obj5, out bool flag6, out object obj7, out JsonContract jsonContract, out bool flag9, out bool flag10)
	{
		obj7 = null;
		flag6 = false;
		jsonContract = null;
		flag9 = false;
		flag10 = false;
		if (defaultValueModel.GetFlag())
		{
			return true;
		}
		JsonToken jsonToken = jsonTextReader.GetJsonToken();
		if (defaultValueModel.GetJsonContract() == null)
		{
			defaultValueModel.SetJsonContract(ResolveJsonContract(defaultValueModel.TargetType));
		}
		if (defaultValueModel.GetNullable6().GetValueOrDefault(_jsonSerializer._jsonSerializerKind) != (JsonSerializerKind)2 && (jsonToken == JsonToken.StartArray || jsonToken == JsonToken.StartObject || jsonConverter3 != null) && defaultValueModel.GetFlag2())
		{
			JsonContract jsonContract2 = defaultValueModel.GetJsonContract();
			if (jsonContract2 == null || jsonContract2._jsonContractKind2 != (JsonContractKind2)8)
			{
				obj7 = defaultValueModel.GetBoosterXService5().Compute(obj5);
				flag9 = true;
				if (obj7 != null)
				{
					jsonContract = ResolveJsonContractType(obj7.GetType());
					flag6 = !jsonContract._isEnabled4 && !jsonContract.GetType().IsValidType10();
				}
			}
		}
		if (!defaultValueModel.GetFlag3() && !flag6)
		{
			if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
			{
				_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Unable to deserialize value to non-writable property '{0}' on {1}.".FormatTextString(CultureInfo.InvariantCulture, defaultValueModel.GetText(), defaultValueModel.GetType())), null);
			}
			return true;
		}
		if (jsonToken == JsonToken.Null && ResolveNullValueHandling(jsonConverterJsonContract as TypeManager2, defaultValueModel) == (NullValueHandling)1)
		{
			flag10 = true;
			return true;
		}
		if (IsValidJsonSerializerKind7(defaultValueModel.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)1) && !IsValidJsonSerializerKind7(defaultValueModel.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)2) && JsonTokenHelper.IsValidJsonToken3(jsonToken) && ArgumentOutOfRangeExceptionHelper.Matches(jsonTextReader.Value, defaultValueModel.Compute()))
		{
			flag10 = true;
			return true;
		}
		if (obj7 == null)
		{
			jsonContract = defaultValueModel.GetJsonContract();
		}
		else
		{
			jsonContract = ResolveJsonContractType(obj7.GetType());
			if (jsonContract != defaultValueModel.GetJsonContract())
			{
				jsonConverter3 = ResolveJsonConverter3(jsonContract, defaultValueModel.GetJsonConverter3(), jsonConverterJsonContract, defaultValueModel2);
			}
		}
		return false;
	}

	private void ApplyJsonTextReader3(JsonTextReader jsonTextReader, string text, object obj2)
	{
		try
		{
			if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
			{
				_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Read object reference Id '{0}' for {1}.".FormatTextString(CultureInfo.InvariantCulture, text, obj2.GetType())), null);
			}
			_jsonSerializer.CreateIBoosterXService9().RunAction(this, text, obj2);
		}
		catch (Exception exception)
		{
			throw PathModel3.CreateJsonTextReader(jsonTextReader, "Error reading object reference '{0}'.".FormatText(CultureInfo.InvariantCulture, text), exception);
		}
	}

	private bool IsValidJsonSerializerKind7(JsonSerializerKind7 jsonSerializerKind7, JsonSerializerKind7 jsonSerializerKind72)
	{
		return (jsonSerializerKind7 & jsonSerializerKind72) == jsonSerializerKind72;
	}

	private bool IsValidDefaultValueModel2(DefaultValueModel defaultValueModel, TypeManager2 typeManager2, object obj2)
	{
		if (obj2 == null && ResolveNullValueHandling(typeManager2, defaultValueModel) == (NullValueHandling)1)
		{
			return false;
		}
		if (IsValidJsonSerializerKind7(defaultValueModel.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)1) && !IsValidJsonSerializerKind7(defaultValueModel.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)2) && ArgumentOutOfRangeExceptionHelper.Matches(obj2, defaultValueModel.Compute()))
		{
			return false;
		}
		if (!defaultValueModel.GetFlag3())
		{
			return false;
		}
		return true;
	}

	private IList TryResolve(JsonTextReader jsonTextReader, TypeManager typeManager, out bool flag2)
	{
		if (!typeManager.GetFlag4())
		{
			throw PathModel3.Create(jsonTextReader, "Cannot create and populate list type {0}.".FormatText(CultureInfo.InvariantCulture, typeManager._value));
		}
		if (typeManager.ParameterizedConstructor2 != null)
		{
			if (typeManager.GetFlag5())
			{
				flag2 = true;
				return typeManager.GetList();
			}
			object obj = typeManager.ParameterizedConstructor2();
			if (typeManager.GetFlag3())
			{
				obj = typeManager.ResolveIIsReadOnlyModel(obj);
			}
			flag2 = false;
			return (IList)obj;
		}
		if (typeManager._isEnabled4)
		{
			flag2 = true;
			IList list = typeManager.GetList();
			if (typeManager.GetFlag3())
			{
				list = typeManager.ResolveIIsReadOnlyModel(list);
			}
			return list;
		}
		if (typeManager.Value != null && (!((JsonContract)typeManager).GetFlag() || _jsonSerializer._jsonSerializerKind9 == (JsonSerializerKind9)1))
		{
			object obj2 = typeManager.Value();
			if (typeManager.GetFlag3())
			{
				obj2 = typeManager.ResolveIIsReadOnlyModel(obj2);
			}
			flag2 = false;
			return (IList)obj2;
		}
		if (!typeManager.Validate())
		{
			if (!typeManager._isEnabled5)
			{
				throw PathModel3.Create(jsonTextReader, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager).GetType()));
			}
			throw PathModel3.Create(jsonTextReader, "Unable to find a constructor to use for type {0}.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager).GetType()));
		}
		flag2 = true;
		return typeManager.GetList();
	}

	private IDictionary TryResolveJsonTextReader(JsonTextReader jsonTextReader, TypeManager3 typeManager3, out bool flag2)
	{
		if (typeManager3.ParameterizedConstructor2 != null)
		{
			if (typeManager3.GetFlag2())
			{
				flag2 = true;
				return typeManager3.GetDictionary();
			}
			flag2 = false;
			return (IDictionary)typeManager3.ParameterizedConstructor2();
		}
		if (typeManager3._isEnabled4)
		{
			flag2 = true;
			return typeManager3.GetDictionary();
		}
		if (typeManager3.Value != null && (!((JsonContract)typeManager3).GetFlag() || _jsonSerializer._jsonSerializerKind9 == (JsonSerializerKind9)1))
		{
			object obj = typeManager3.Value();
			if (typeManager3.GetFlag())
			{
				obj = typeManager3.ResolveIKeysModel(obj);
			}
			flag2 = false;
			return (IDictionary)obj;
		}
		if (!typeManager3.Validate())
		{
			if (!typeManager3._isEnabled5)
			{
				throw PathModel3.Create(jsonTextReader, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager3).GetType()));
			}
			throw PathModel3.Create(jsonTextReader, "Unable to find a default constructor to use for type {0}.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager3).GetType()));
		}
		flag2 = true;
		return typeManager3.GetDictionary();
	}

	private void ApplyJsonTextReader4(JsonTextReader jsonTextReader, JsonContract jsonContract, object obj2)
	{
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Started deserializing {0}".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType())), null);
		}
		jsonContract.CleanupResources3(obj2, _jsonSerializer._streamingContext);
	}

	private void ApplyJsonTextReader5(JsonTextReader jsonTextReader, JsonContract jsonContract, object obj2)
	{
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Finished deserializing {0}".FormatText(CultureInfo.InvariantCulture, jsonContract.GetType())), null);
		}
		jsonContract.CleanupResources4(obj2, _jsonSerializer._streamingContext);
	}

	private object ComputeDictionary(IDictionary dictionary, JsonTextReader jsonTextReader, TypeManager3 typeManager3, DefaultValueModel defaultValueModel, string text4)
	{
		object obj = ((dictionary is IKeysModel keysModel) ? keysModel.Value : dictionary);
		if (text4 != null)
		{
			ApplyJsonTextReader3(jsonTextReader, text4, obj);
		}
		ApplyJsonTextReader4(jsonTextReader, typeManager3, obj);
		int count = jsonTextReader.CalculateValue();
		if (typeManager3.GetJsonContract() == null)
		{
			typeManager3.SetJsonContract(ResolveJsonContract(typeManager3.GetType()));
		}
		if (((JsonConverterJsonContract)typeManager3).GetJsonContract() == null)
		{
			typeManager3.ApplyJsonContract(ResolveJsonContract(typeManager3.GetType2()));
		}
		JsonConverter3 jsonConverter = typeManager3.GetJsonConverter3() ?? ResolveJsonConverter3(((JsonConverterJsonContract)typeManager3).GetJsonContract(), null, typeManager3, defaultValueModel);
		EmptyMode emptyMode = ((typeManager3.GetJsonContract() is EmptyModeJsonContract emptyModeJsonContract) ? emptyModeJsonContract.GetEmptyMode() : EmptyMode.Empty);
		bool flag = false;
		do
		{
			JsonToken jsonToken = jsonTextReader.GetJsonToken();
			if (jsonToken == JsonToken.PropertyName)
			{
				object obj2 = jsonTextReader.Value;
				if (IsValidJsonTextReader2(jsonTextReader, obj2.ToString()))
				{
					continue;
				}
				try
				{
					try
					{
						switch (emptyMode)
						{
						default:
							obj2 = ((typeManager3.GetJsonContract() == null || !typeManager3.GetJsonContract()._isEnabled3) ? Compute4(jsonTextReader, obj2, CultureInfo.InvariantCulture, typeManager3.GetJsonContract(), typeManager3.GetType()) : EnumUtils.IsDigitsOnly(typeManager3.GetJsonContract()._targetType, (_jsonSerializer._jsonContractProvider as ShouldSerializeService)?.CoreController18, obj2.ToString(), flag3: false));
							break;
						case EmptyMode.DateTimeOffset:
						case EmptyMode.DateTimeOffsetNullable:
						{
							obj2 = (DateTimeExtensions2.IsDigitsOnly2(obj2.ToString(), jsonTextReader.GetText2(), jsonTextReader.CultureInfo, out var timestamp2) ? ((object)timestamp2) : Compute4(jsonTextReader, obj2, CultureInfo.InvariantCulture, typeManager3.GetJsonContract(), typeManager3.GetType()));
							break;
						}
						case EmptyMode.DateTime:
						case EmptyMode.DateTimeNullable:
						{
							obj2 = (DateTimeExtensions2.IsDigitsOnlyString(obj2.ToString(), jsonTextReader.GetJsonTextReaderKind2(), jsonTextReader.GetText2(), jsonTextReader.CultureInfo, out var timestamp) ? ((object)timestamp) : Compute4(jsonTextReader, obj2, CultureInfo.InvariantCulture, typeManager3.GetJsonContract(), typeManager3.GetType()));
							break;
						}
						}
					}
					catch (Exception exception)
					{
						throw PathModel3.CreateJsonTextReader(jsonTextReader, "Could not convert string '{0}' to dictionary key type '{1}'. Create a TypeConverter to convert from the string to the key type object.".FormatTextString(CultureInfo.InvariantCulture, jsonTextReader.Value, typeManager3.GetType()), exception);
					}
					if (!jsonTextReader.IsValidJsonContract(((JsonConverterJsonContract)typeManager3).GetJsonContract(), jsonConverter != null))
					{
						throw PathModel3.Create(jsonTextReader, "Unexpected end when deserializing object.");
					}
					object value = ((jsonConverter == null || !jsonConverter.CanExecute2()) ? ComputeJsonTextReader(jsonTextReader, typeManager3.GetType2(), ((JsonConverterJsonContract)typeManager3).GetJsonContract(), null, typeManager3, defaultValueModel, null) : ComputeJsonConverter3(jsonConverter, jsonTextReader, typeManager3.GetType2(), null));
					dictionary[obj2] = value;
				}
				catch (Exception exception2)
				{
					if (!Validate(obj, typeManager3, obj2, jsonTextReader as IPathModel, jsonTextReader.Path, exception2))
					{
						throw;
					}
					ApplyJsonTextReader8(jsonTextReader, flag: true, count);
				}
			}
			else if (jsonToken != JsonToken.Comment)
			{
				if (jsonToken != JsonToken.EndObject)
				{
					throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing object: " + jsonTextReader.GetJsonToken());
				}
				flag = true;
			}
		}
		while (!flag && jsonTextReader.Validate());
		if (!flag)
		{
			ApplyJsonTextReader6(jsonTextReader, typeManager3, obj, "Unexpected end when deserializing object.");
		}
		ApplyJsonTextReader5(jsonTextReader, typeManager3, obj);
		return obj;
	}

	private object ComputeList(IList list, JsonTextReader jsonTextReader, TypeManager typeManager, DefaultValueModel defaultValueModel, string text4)
	{
		int arrayRank = ((JsonContract)typeManager).GetType().GetArrayRank();
		if (text4 != null)
		{
			ApplyJsonTextReader3(jsonTextReader, text4, list);
		}
		ApplyJsonTextReader4(jsonTextReader, typeManager, list);
		JsonContract jsonContract = ResolveJsonContract(typeManager.GetType());
		JsonConverter3 jsonConverter = ResolveJsonConverter3(jsonContract, null, typeManager, defaultValueModel);
		int? num = null;
		Stack<IList> stack = new Stack<IList>();
		stack.Push(list);
		IList list2 = list;
		bool flag = false;
		do
		{
			int num2 = jsonTextReader.CalculateValue();
			if (stack.Count != arrayRank)
			{
				if (!jsonTextReader.Validate())
				{
					break;
				}
				switch (jsonTextReader.GetJsonToken())
				{
				case JsonToken.EndArray:
					stack.Pop();
					if (stack.Count > 0)
					{
						list2 = stack.Peek();
					}
					else
					{
						flag = true;
					}
					break;
				case JsonToken.StartArray:
				{
					IList list3 = new List<object>();
					list2.Add(list3);
					stack.Push(list3);
					list2 = list3;
					break;
				}
				case JsonToken.Comment:
					break;
				default:
					throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing multidimensional array: " + jsonTextReader.GetJsonToken());
				}
				continue;
			}
			try
			{
				if (jsonTextReader.IsValidJsonContract(jsonContract, jsonConverter != null))
				{
					switch (jsonTextReader.GetJsonToken())
					{
					case JsonToken.EndArray:
						stack.Pop();
						list2 = stack.Peek();
						num = null;
						break;
					default:
					{
						object value = ((jsonConverter == null || !jsonConverter.CanExecute2()) ? ComputeJsonTextReader(jsonTextReader, typeManager.GetType(), jsonContract, null, typeManager, defaultValueModel, null) : ComputeJsonConverter3(jsonConverter, jsonTextReader, typeManager.GetType(), null));
						list2.Add(value);
						break;
					}
					case JsonToken.Comment:
						break;
					}
					continue;
				}
			}
			catch (Exception exception)
			{
				ObjectModeData objectModeData = jsonTextReader.ResolveObjectModeData(num2);
				if (Validate(list, typeManager, objectModeData._count, jsonTextReader as IPathModel, jsonTextReader.Path, exception))
				{
					ApplyJsonTextReader8(jsonTextReader, flag: true, num2 + 1);
					if (num.HasValue && num == objectModeData._count)
					{
						throw PathModel3.CreateJsonTextReader(jsonTextReader, "Infinite loop detected from error handling.", exception);
					}
					num = objectModeData._count;
					continue;
				}
				throw;
			}
			break;
		}
		while (!flag);
		if (!flag)
		{
			ApplyJsonTextReader6(jsonTextReader, typeManager, list, "Unexpected end when deserializing array.");
		}
		ApplyJsonTextReader5(jsonTextReader, typeManager, list);
		return list;
	}

	private void ApplyJsonTextReader6(JsonTextReader jsonTextReader, JsonContract jsonContract, object obj2, string text3)
	{
		try
		{
			throw PathModel3.Create(jsonTextReader, text3);
		}
		catch (Exception exception)
		{
			if (!Validate(obj2, jsonContract, null, jsonTextReader as IPathModel, jsonTextReader.Path, exception))
			{
				throw;
			}
			ApplyJsonTextReader8(jsonTextReader, flag: false, 0);
		}
	}

	private object Compute5(IList list, JsonTextReader jsonTextReader, TypeManager typeManager, DefaultValueModel defaultValueModel, string text4)
	{
		object obj = ((list is IIsReadOnlyModel isReadOnlyModel) ? isReadOnlyModel.Value : list);
		if (text4 != null)
		{
			ApplyJsonTextReader3(jsonTextReader, text4, obj);
		}
		if (list.IsFixedSize)
		{
			jsonTextReader.RunAction5();
			return obj;
		}
		ApplyJsonTextReader4(jsonTextReader, typeManager, obj);
		int num = jsonTextReader.CalculateValue();
		if (typeManager.GetJsonContract() == null)
		{
			typeManager.ApplyJsonContract(ResolveJsonContract(typeManager.GetType()));
		}
		JsonConverter3 jsonConverter = ResolveJsonConverter3(typeManager.GetJsonContract(), null, typeManager, defaultValueModel);
		int? num2 = null;
		bool flag = false;
		do
		{
			try
			{
				if (jsonTextReader.IsValidJsonContract(typeManager.GetJsonContract(), jsonConverter != null))
				{
					switch (jsonTextReader.GetJsonToken())
					{
					case JsonToken.EndArray:
						flag = true;
						break;
					default:
					{
						object value = ((jsonConverter == null || !jsonConverter.CanExecute2()) ? ComputeJsonTextReader(jsonTextReader, typeManager.GetType(), typeManager.GetJsonContract(), null, typeManager, defaultValueModel, null) : ComputeJsonConverter3(jsonConverter, jsonTextReader, typeManager.GetType(), null));
						list.Add(value);
						break;
					}
					case JsonToken.Comment:
						break;
					}
					continue;
				}
			}
			catch (Exception exception)
			{
				ObjectModeData objectModeData = jsonTextReader.ResolveObjectModeData(num);
				if (Validate(obj, typeManager, objectModeData._count, jsonTextReader as IPathModel, jsonTextReader.Path, exception))
				{
					ApplyJsonTextReader8(jsonTextReader, flag: true, num + 1);
					if (num2.HasValue && num2 == objectModeData._count)
					{
						throw PathModel3.CreateJsonTextReader(jsonTextReader, "Infinite loop detected from error handling.", exception);
					}
					num2 = objectModeData._count;
					continue;
				}
				throw;
			}
			break;
		}
		while (!flag);
		if (!flag)
		{
			ApplyJsonTextReader6(jsonTextReader, typeManager, obj, "Unexpected end when deserializing array.");
		}
		ApplyJsonTextReader5(jsonTextReader, typeManager, obj);
		return obj;
	}

	private object Compute6(JsonTextReader jsonTextReader, CoreItem coreItem, DefaultValueModel defaultValueModel, string text3)
	{
		Type type = coreItem.GetType();
		if (!JsonTypeReflector.Validate4())
		{
			string value = "Type '{0}' implements ISerializable but cannot be deserialized using the ISerializable interface because the current application is not fully trusted and ISerializable can expose secure data." + Environment.NewLine + "To fix this error either change the environment to be fully trusted, change the application to not deserialize the type, add JsonObjectAttribute to the type or change the JsonSerializer setting ContractResolver to use a new DefaultContractResolver with IgnoreSerializableInterface set to true." + Environment.NewLine;
			value = value.FormatText(CultureInfo.InvariantCulture, type);
			throw PathModel3.Create(jsonTextReader, value);
		}
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Deserializing {0} using ISerializable constructor.".FormatText(CultureInfo.InvariantCulture, coreItem.GetType())), null);
		}
		SerializationInfo serializationInfo = new SerializationInfo(coreItem.GetType(), new CoreItemManager(this, coreItem, defaultValueModel));
		bool flag = false;
		string text4;
		while (true)
		{
			JsonToken jsonToken = jsonTextReader.GetJsonToken();
			if (jsonToken == JsonToken.PropertyName)
			{
				text4 = jsonTextReader.Value.ToString();
				if (!jsonTextReader.Validate())
				{
					break;
				}
				serializationInfo.AddValue(text4, ParentModel.Create4(jsonTextReader));
			}
			else if (jsonToken != JsonToken.Comment)
			{
				if (jsonToken != JsonToken.EndObject)
				{
					throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing object: " + jsonTextReader.GetJsonToken());
				}
				flag = true;
			}
			if (flag || !jsonTextReader.Validate())
			{
				if (!flag)
				{
					ApplyJsonTextReader6(jsonTextReader, coreItem, serializationInfo, "Unexpected end when deserializing object.");
				}
				if (!coreItem._isEnabled5)
				{
					throw PathModel3.Create(jsonTextReader, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".FormatText(CultureInfo.InvariantCulture, coreItem.GetType()));
				}
				if (coreItem.ParameterizedConstructor == null)
				{
					throw PathModel3.Create(jsonTextReader, "ISerializable type '{0}' does not have a valid constructor. To correctly implement ISerializable a constructor that takes SerializationInfo and StreamingContext parameters should be present.".FormatText(CultureInfo.InvariantCulture, type));
				}
				object obj = coreItem.ParameterizedConstructor(serializationInfo, _jsonSerializer._streamingContext);
				if (text3 != null)
				{
					ApplyJsonTextReader3(jsonTextReader, text3, obj);
				}
				ApplyJsonTextReader4(jsonTextReader, coreItem, obj);
				ApplyJsonTextReader5(jsonTextReader, coreItem, obj);
				return obj;
			}
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected end when setting {0}'s value.".FormatText(CultureInfo.InvariantCulture, text4));
	}

	internal object ComputeParentModel(ParentModel parentModel, Type type, CoreItem coreItem, DefaultValueModel defaultValueModel)
	{
		JsonContract jsonContract = ResolveJsonContract(type);
		JsonConverter3 jsonConverter = ResolveJsonConverter3(jsonContract, null, coreItem, defaultValueModel);
		JsonTextReader jsonTextReader = parentModel.CreateJsonTextReader();
		jsonTextReader.RunActionInt32(_jsonSerializer.GetInt32());
		jsonTextReader.RunAction9();
		if (jsonConverter != null && jsonConverter.CanExecute2())
		{
			return ComputeJsonConverter3(jsonConverter, jsonTextReader, type, null);
		}
		return ComputeJsonTextReader(jsonTextReader, type, jsonContract, null, coreItem, defaultValueModel, null);
	}

	private object Compute7(JsonTextReader jsonTextReader, TypeKeyedCollectionManager typeKeyedCollectionManager, DefaultValueModel defaultValueModel, string text3)
	{
		if (!typeKeyedCollectionManager._isEnabled5)
		{
			throw PathModel3.Create(jsonTextReader, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".FormatText(CultureInfo.InvariantCulture, typeKeyedCollectionManager.GetType()));
		}
		if (typeKeyedCollectionManager.Value != null && (!typeKeyedCollectionManager.GetFlag() || _jsonSerializer._jsonSerializerKind9 == (JsonSerializerKind9)1))
		{
			IDynamicMetaObjectProvider dynamicMetaObjectProvider = (IDynamicMetaObjectProvider)typeKeyedCollectionManager.Value();
			if (text3 != null)
			{
				ApplyJsonTextReader3(jsonTextReader, text3, dynamicMetaObjectProvider);
			}
			ApplyJsonTextReader4(jsonTextReader, typeKeyedCollectionManager, dynamicMetaObjectProvider);
			int count = jsonTextReader.CalculateValue();
			bool flag = false;
			do
			{
				JsonToken jsonToken = jsonTextReader.GetJsonToken();
				if (jsonToken == JsonToken.PropertyName)
				{
					string text4 = jsonTextReader.Value.ToString();
					try
					{
						if (!jsonTextReader.Validate())
						{
							throw PathModel3.Create(jsonTextReader, "Unexpected end when setting {0}'s value.".FormatText(CultureInfo.InvariantCulture, text4));
						}
						DefaultValueModel defaultValueModel2 = typeKeyedCollectionManager.GetTypeKeyedCollection().ResolveDefaultValueModel(text4);
						if (defaultValueModel2 != null && defaultValueModel2.GetFlag3() && !defaultValueModel2.GetFlag())
						{
							if (defaultValueModel2.GetJsonContract() == null)
							{
								defaultValueModel2.SetJsonContract(ResolveJsonContract(defaultValueModel2.TargetType));
							}
							JsonConverter3 jsonConverter = ResolveJsonConverter3(defaultValueModel2.GetJsonContract(), defaultValueModel2.GetJsonConverter3(), null, null);
							if (!IsValidDefaultValueModel(defaultValueModel2, jsonConverter, null, defaultValueModel, jsonTextReader, dynamicMetaObjectProvider))
							{
								jsonTextReader.RunAction5();
							}
						}
						else
						{
							Type type = (JsonTokenHelper.IsValidJsonToken3(jsonTextReader.GetJsonToken()) ? jsonTextReader.TargetType : typeof(IDynamicMetaObjectProvider));
							JsonContract jsonContract = ResolveJsonContract(type);
							JsonConverter3 jsonConverter2 = ResolveJsonConverter3(jsonContract, null, null, defaultValueModel);
							object obj = ((jsonConverter2 == null || !jsonConverter2.CanExecute2()) ? ComputeJsonTextReader(jsonTextReader, type, jsonContract, null, null, defaultValueModel, null) : ComputeJsonConverter3(jsonConverter2, jsonTextReader, type, null));
							typeKeyedCollectionManager.IsValidDynamicMetaObjectProvider(dynamicMetaObjectProvider, text4, obj);
						}
					}
					catch (Exception exception)
					{
						if (!Validate(dynamicMetaObjectProvider, typeKeyedCollectionManager, text4, jsonTextReader as IPathModel, jsonTextReader.Path, exception))
						{
							throw;
						}
						ApplyJsonTextReader8(jsonTextReader, flag: true, count);
					}
				}
				else
				{
					if (jsonToken != JsonToken.EndObject)
					{
						throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing object: " + jsonTextReader.GetJsonToken());
					}
					flag = true;
				}
			}
			while (!flag && jsonTextReader.Validate());
			if (!flag)
			{
				ApplyJsonTextReader6(jsonTextReader, typeKeyedCollectionManager, dynamicMetaObjectProvider, "Unexpected end when deserializing object.");
			}
			ApplyJsonTextReader5(jsonTextReader, typeKeyedCollectionManager, dynamicMetaObjectProvider);
			return dynamicMetaObjectProvider;
		}
		throw PathModel3.Create(jsonTextReader, "Unable to find a default constructor to use for type {0}.".FormatText(CultureInfo.InvariantCulture, typeKeyedCollectionManager.GetType()));
	}

	private object Compute8(JsonTextReader jsonTextReader, TypeManager2 typeManager2, DefaultValueModel defaultValueModel, BoosterX.Core.ParameterizedConstructor<object> parameterizedConstructor, string text4)
	{
		ValidationUtils.ArgumentNotNull(parameterizedConstructor, "creator");
		bool flag = typeManager2.Validate() || IsValidJsonSerializerKind7(_jsonSerializer._jsonSerializerKind7, (JsonSerializerKind7)2);
		Type type = ((JsonContract)typeManager2).GetType();
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			string obj = string.Join(", ", typeManager2.TypeKeyedCollection2.Select((DefaultValueModel defaultValueMo5) => defaultValueMo5.GetText()));
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Deserializing {0} using creator with parameters: {1}.".FormatTextString(CultureInfo.InvariantCulture, ((JsonContract)typeManager2).GetType(), obj)), null);
		}
		List<SubEntry> list = ResolveSubEntry(typeManager2, defaultValueModel, jsonTextReader, type);
		if (flag)
		{
			foreach (DefaultValueModel defaultValueModel2 in typeManager2.TypeKeyedCollection)
			{
				if (!defaultValueModel2.GetFlag() && list.All((SubEntry subEntry2) => subEntry2.DefaultValueModel != defaultValueModel2))
				{
					list.Add(new SubEntry(defaultValueModel2.GetText())
					{
						DefaultValueModel = defaultValueModel2,
						Kind = (Kind)0
					});
				}
			}
		}
		object[] array = new object[typeManager2.TypeKeyedCollection2.Count];
		foreach (SubEntry item in list)
		{
			if (flag && item.DefaultValueModel != null && !item.Kind.HasValue)
			{
				object state = item.State;
				Kind value = ((state == null) ? ((Kind)1) : ((!(state is string text5)) ? ((Kind)2) : (IsValidType(item.DefaultValueModel.TargetType, item.DefaultValueModel.GetJsonContract(), text5) ? ((Kind)1) : ((Kind)2))));
				item.Kind = value;
			}
			DefaultValueModel defaultValueModel3 = item.DefaultValueModel2;
			if (defaultValueModel3 == null && item.DefaultValueModel != null)
			{
				defaultValueModel3 = typeManager2.TypeKeyedCollection2.ResolveTSource((DefaultValueModel defaultValueMo6) => defaultValueMo6.GetText(), item.DefaultValueModel.GetText2());
			}
			if (defaultValueModel3 == null || defaultValueModel3.GetFlag())
			{
				continue;
			}
			if (flag)
			{
				Kind? kind = item.Kind;
				if (((kind.GetValueOrDefault() == (Kind)0) & kind.HasValue) || item.Kind.GetValueOrDefault() == (Kind)1)
				{
					if (defaultValueModel3.GetJsonContract() == null)
					{
						defaultValueModel3.SetJsonContract(ResolveJsonContract(defaultValueModel3.TargetType));
					}
					if (IsValidJsonSerializerKind7(defaultValueModel3.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)2))
					{
						item.State = Compute4(jsonTextReader, defaultValueModel3.Compute(), CultureInfo.InvariantCulture, defaultValueModel3.GetJsonContract(), defaultValueModel3.TargetType);
					}
				}
			}
			int num = typeManager2.TypeKeyedCollection2.IndexOf(defaultValueModel3);
			array[num] = item.State;
			item.IsEnabled = true;
		}
		object obj2 = parameterizedConstructor(array);
		if (text4 != null)
		{
			ApplyJsonTextReader3(jsonTextReader, text4, obj2);
		}
		ApplyJsonTextReader4(jsonTextReader, typeManager2, obj2);
		foreach (SubEntry item2 in list)
		{
			if (item2.IsEnabled || item2.DefaultValueModel == null || item2.DefaultValueModel.GetFlag())
			{
				continue;
			}
			Kind? kind = item2.Kind;
			if ((kind.GetValueOrDefault() == (Kind)0) & kind.HasValue)
			{
				continue;
			}
			DefaultValueModel defaultValueModel4 = item2.DefaultValueModel;
			object state2 = item2.State;
			if (IsValidDefaultValueModel2(defaultValueModel4, typeManager2, state2))
			{
				defaultValueModel4.GetBoosterXService5().RunAction(obj2, state2);
				item2.IsEnabled = true;
			}
			else
			{
				if (defaultValueModel4.GetFlag3() || state2 == null)
				{
					continue;
				}
				JsonContract jsonContract = _jsonSerializer._jsonContractProvider.ResolveJsonContract(defaultValueModel4.TargetType);
				if (jsonContract._jsonContractKind2 == (JsonContractKind2)2)
				{
					TypeManager typeManager3 = (TypeManager)jsonContract;
					if (typeManager3.GetFlag4() && !typeManager3._isEnabled4)
					{
						object obj3 = defaultValueModel4.GetBoosterXService5().Compute(obj2);
						if (obj3 != null)
						{
							typeManager3 = (TypeManager)ResolveJsonContractType(obj3.GetType());
							object obj4;
							if (!typeManager3.GetFlag3())
							{
								obj4 = (IList)obj3;
							}
							else
							{
								IList list2 = typeManager3.ResolveIIsReadOnlyModel(obj3);
								obj4 = list2;
							}
							IList list3 = (IList)obj4;
							if (!list3.IsFixedSize)
							{
								object obj5;
								if (!typeManager3.GetFlag3())
								{
									obj5 = (IList)state2;
								}
								else
								{
									IList list2 = typeManager3.ResolveIIsReadOnlyModel(state2);
									obj5 = list2;
								}
								foreach (object item3 in (IEnumerable)obj5)
								{
									list3.Add(item3);
								}
							}
						}
					}
				}
				else if (jsonContract._jsonContractKind2 == (JsonContractKind2)5)
				{
					TypeManager3 typeManager4 = (TypeManager3)jsonContract;
					if (!typeManager4._isEnabled4)
					{
						object obj6 = defaultValueModel4.GetBoosterXService5().Compute(obj2);
						if (obj6 != null)
						{
							object obj7;
							if (!typeManager4.GetFlag())
							{
								obj7 = (IDictionary)obj6;
							}
							else
							{
								IDictionary dictionary = typeManager4.ResolveIKeysModel(obj6);
								obj7 = dictionary;
							}
							IDictionary dictionary2 = (IDictionary)obj7;
							object obj8;
							if (!typeManager4.GetFlag())
							{
								obj8 = (IDictionary)state2;
							}
							else
							{
								IDictionary dictionary = typeManager4.ResolveIKeysModel(state2);
								obj8 = dictionary;
							}
							foreach (System.Collections.DictionaryEntry item4 in (IDictionary)obj8)
							{
								dictionary2[item4.Key] = item4.Value;
							}
						}
					}
				}
				item2.IsEnabled = true;
			}
		}
		if (typeManager2.GetBoosterXCallback() != null)
		{
			foreach (SubEntry item5 in list)
			{
				if (!item5.IsEnabled)
				{
					Kind? kind = item5.Kind;
					if (!((kind.GetValueOrDefault() == (Kind)0) & kind.HasValue))
					{
						typeManager2.GetBoosterXCallback()(obj2, item5.Name, item5.State);
					}
				}
			}
		}
		if (flag)
		{
			foreach (SubEntry item6 in list)
			{
				if (item6.DefaultValueModel != null)
				{
					RunAction(obj2, jsonTextReader, typeManager2, jsonTextReader.CalculateValue(), item6.DefaultValueModel, item6.Kind.GetValueOrDefault(), !item6.IsEnabled);
				}
			}
		}
		ApplyJsonTextReader5(jsonTextReader, typeManager2, obj2);
		return obj2;
	}

	private object ComputeJsonConverter3(JsonConverter3 jsonConverter3, JsonTextReader jsonTextReader, Type type, object obj3)
	{
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Started deserializing {0} with converter {1}.".FormatTextString(CultureInfo.InvariantCulture, type, jsonConverter3.GetType())), null);
		}
		object result = jsonConverter3.ReadJson(jsonTextReader, type, obj3, CreateJsonSerializerInternalJsonSerializer());
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Info)
		{
			_newtonsoft.CleanupResources(TraceLevel.Info, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Finished deserializing {0} with converter {1}.".FormatTextString(CultureInfo.InvariantCulture, type, jsonConverter3.GetType())), null);
		}
		return result;
	}

	private List<SubEntry> ResolveSubEntry(TypeManager2 typeManager2, DefaultValueModel defaultValueModel, JsonTextReader jsonTextReader, Type type)
	{
		List<SubEntry> list = new List<SubEntry>();
		bool flag = false;
		string text;
		while (true)
		{
			JsonToken jsonToken = jsonTextReader.GetJsonToken();
			if (jsonToken == JsonToken.PropertyName)
			{
				text = jsonTextReader.Value.ToString();
				SubEntry subEntry = new SubEntry(text)
				{
					DefaultValueModel2 = typeManager2.TypeKeyedCollection2.ResolveDefaultValueModel(text),
					DefaultValueModel = typeManager2.TypeKeyedCollection.ResolveDefaultValueModel(text)
				};
				list.Add(subEntry);
				DefaultValueModel defaultValueModel2 = subEntry.DefaultValueModel2 ?? subEntry.DefaultValueModel;
				if (defaultValueModel2 != null)
				{
					if (!defaultValueModel2.GetFlag())
					{
						if (defaultValueModel2.GetJsonContract() == null)
						{
							defaultValueModel2.SetJsonContract(ResolveJsonContract(defaultValueModel2.TargetType));
						}
						JsonConverter3 jsonConverter = ResolveJsonConverter3(defaultValueModel2.GetJsonContract(), defaultValueModel2.GetJsonConverter3(), typeManager2, defaultValueModel);
						if (jsonTextReader.IsValidJsonContract(defaultValueModel2.GetJsonContract(), jsonConverter != null))
						{
							if (jsonConverter != null && jsonConverter.CanExecute2())
							{
								subEntry.State = ComputeJsonConverter3(jsonConverter, jsonTextReader, defaultValueModel2.TargetType, null);
							}
							else
							{
								subEntry.State = ComputeJsonTextReader(jsonTextReader, defaultValueModel2.TargetType, defaultValueModel2.GetJsonContract(), defaultValueModel2, typeManager2, defaultValueModel, null);
							}
							goto IL_01ac;
						}
						throw PathModel3.Create(jsonTextReader, "Unexpected end when setting {0}'s value.".FormatText(CultureInfo.InvariantCulture, text));
					}
					if (!jsonTextReader.Validate())
					{
						throw PathModel3.Create(jsonTextReader, "Unexpected end when setting {0}'s value.".FormatText(CultureInfo.InvariantCulture, text));
					}
				}
				else
				{
					if (!jsonTextReader.Validate())
					{
						break;
					}
					if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
					{
						_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Could not find member '{0}' on {1}.".FormatTextString(CultureInfo.InvariantCulture, text, ((JsonContract)typeManager2).GetType())), null);
					}
					if ((typeManager2.GetNullable() ?? _jsonSerializer._jsonSerializerKind3) == (JsonSerializerKind3)1)
					{
						throw PathModel3.Create(jsonTextReader, "Could not find member '{0}' on object of type '{1}'".FormatTextString(CultureInfo.InvariantCulture, text, type.Name));
					}
				}
				if (typeManager2.GetBoosterXCallback() != null)
				{
					subEntry.State = ComputeTypeManager2(typeManager2, defaultValueModel, jsonTextReader);
				}
				else
				{
					jsonTextReader.RunAction5();
				}
			}
			else if (jsonToken != JsonToken.Comment)
			{
				if (jsonToken != JsonToken.EndObject)
				{
					throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing object: " + jsonTextReader.GetJsonToken());
				}
				flag = true;
			}
			goto IL_01ac;
			IL_01ac:
			if (flag || !jsonTextReader.Validate())
			{
				if (!flag)
				{
					ApplyJsonTextReader6(jsonTextReader, typeManager2, null, "Unexpected end when deserializing object.");
				}
				return list;
			}
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected end when setting {0}'s value.".FormatText(CultureInfo.InvariantCulture, text));
	}

	public object TryResolve2(JsonTextReader jsonTextReader, TypeManager2 typeManager2, DefaultValueModel defaultValueModel, DefaultValueModel defaultValueModel2, string text4, out bool flag5)
	{
		object obj = null;
		if (typeManager2.ParameterizedConstructor != null)
		{
			if (typeManager2.TypeKeyedCollection2.Count > 0)
			{
				flag5 = true;
				return Compute8(jsonTextReader, typeManager2, defaultValueModel, typeManager2.ParameterizedConstructor, text4);
			}
			obj = typeManager2.ParameterizedConstructor(CollectionHelper.GetValue<object>());
		}
		else if (typeManager2.Value != null && (!typeManager2.GetFlag() || _jsonSerializer._jsonSerializerKind9 == (JsonSerializerKind9)1 || typeManager2.ParameterizedConstructor2 == null))
		{
			obj = typeManager2.Value();
		}
		else if (typeManager2.ParameterizedConstructor2 != null)
		{
			flag5 = true;
			return Compute8(jsonTextReader, typeManager2, defaultValueModel, typeManager2.ParameterizedConstructor2, text4);
		}
		if (obj == null)
		{
			if (!typeManager2._isEnabled5)
			{
				throw PathModel3.Create(jsonTextReader, "Could not create an instance of type {0}. Type is an interface or abstract class and cannot be instantiated.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager2).GetType()));
			}
			throw PathModel3.Create(jsonTextReader, "Unable to find a constructor to use for type {0}. A class should either have a default constructor, one constructor with arguments or a constructor marked with the JsonConstructor attribute.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager2).GetType()));
		}
		flag5 = false;
		return obj;
	}

	private object Compute9(object value, JsonTextReader jsonTextReader, TypeManager2 typeManager2, DefaultValueModel defaultValueModel, string text4)
	{
		ApplyJsonTextReader4(jsonTextReader, typeManager2, value);
		Dictionary<DefaultValueModel, Kind> dictionary = ((typeManager2.Validate() || IsValidJsonSerializerKind7(_jsonSerializer._jsonSerializerKind7, (JsonSerializerKind7)2)) ? typeManager2.TypeKeyedCollection.ToDictionary((DefaultValueModel defaultValueMo7) => defaultValueMo7, (DefaultValueModel defaultValueMo8) => (Kind)0) : null);
		if (text4 != null)
		{
			ApplyJsonTextReader3(jsonTextReader, text4, value);
		}
		int num = jsonTextReader.CalculateValue();
		bool flag = false;
		do
		{
			JsonToken jsonToken = jsonTextReader.GetJsonToken();
			if (jsonToken == JsonToken.PropertyName)
			{
				string text5 = jsonTextReader.Value.ToString();
				if (IsValidJsonTextReader2(jsonTextReader, text5))
				{
					continue;
				}
				try
				{
					DefaultValueModel defaultValueModel2 = typeManager2.TypeKeyedCollection.ResolveDefaultValueModel(text5);
					if (defaultValueModel2 == null)
					{
						if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
						{
							_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(jsonTextReader as IPathModel, jsonTextReader.Path, "Could not find member '{0}' on {1}".FormatTextString(CultureInfo.InvariantCulture, text5, ((JsonContract)typeManager2).GetType())), null);
						}
						if ((typeManager2.GetNullable() ?? _jsonSerializer._jsonSerializerKind3) == (JsonSerializerKind3)1)
						{
							throw PathModel3.Create(jsonTextReader, "Could not find member '{0}' on object of type '{1}'".FormatTextString(CultureInfo.InvariantCulture, text5, ((JsonContract)typeManager2).GetType().Name));
						}
						if (jsonTextReader.Validate())
						{
							ApplyTypeManager2(typeManager2, defaultValueModel, jsonTextReader, text5, value);
						}
					}
					else if (!defaultValueModel2.GetFlag() && IsValidJsonTextReader(jsonTextReader, defaultValueModel2, value))
					{
						if (defaultValueModel2.GetJsonContract() == null)
						{
							defaultValueModel2.SetJsonContract(ResolveJsonContract(defaultValueModel2.TargetType));
						}
						JsonConverter3 jsonConverter = ResolveJsonConverter3(defaultValueModel2.GetJsonContract(), defaultValueModel2.GetJsonConverter3(), typeManager2, defaultValueModel);
						if (!jsonTextReader.IsValidJsonContract(defaultValueModel2.GetJsonContract(), jsonConverter != null))
						{
							throw PathModel3.Create(jsonTextReader, "Unexpected end when setting {0}'s value.".FormatText(CultureInfo.InvariantCulture, text5));
						}
						ApplyJsonTextReader7(jsonTextReader, defaultValueModel2, dictionary);
						if (!IsValidDefaultValueModel(defaultValueModel2, jsonConverter, typeManager2, defaultValueModel, jsonTextReader, value))
						{
							ApplyTypeManager2(typeManager2, defaultValueModel, jsonTextReader, text5, value);
						}
					}
					else if (jsonTextReader.Validate())
					{
						ApplyJsonTextReader7(jsonTextReader, defaultValueModel2, dictionary);
						ApplyTypeManager2(typeManager2, defaultValueModel, jsonTextReader, text5, value);
					}
				}
				catch (Exception exception)
				{
					if (!Validate(value, typeManager2, text5, jsonTextReader as IPathModel, jsonTextReader.Path, exception))
					{
						throw;
					}
					ApplyJsonTextReader8(jsonTextReader, flag: true, num);
				}
			}
			else if (jsonToken != JsonToken.Comment)
			{
				if (jsonToken != JsonToken.EndObject)
				{
					throw PathModel3.Create(jsonTextReader, "Unexpected token when deserializing object: " + jsonTextReader.GetJsonToken());
				}
				flag = true;
			}
		}
		while (!flag && jsonTextReader.Validate());
		if (!flag)
		{
			ApplyJsonTextReader6(jsonTextReader, typeManager2, value, "Unexpected end when deserializing object.");
		}
		if (dictionary != null)
		{
			foreach (KeyValuePair<DefaultValueModel, Kind> item in dictionary)
			{
				DefaultValueModel key = item.Key;
				Kind value2 = item.Value;
				RunAction(value, jsonTextReader, typeManager2, num, key, value2, flag6: true);
			}
		}
		ApplyJsonTextReader5(jsonTextReader, typeManager2, value);
		return value;
	}

	private bool IsValidJsonTextReader(JsonTextReader jsonTextReader, DefaultValueModel defaultValueModel, object obj2)
	{
		if (defaultValueModel.Predicate2 == null)
		{
			return true;
		}
		bool flag = defaultValueModel.Predicate2(obj2);
		if (_newtonsoft != null && _newtonsoft.GetTraceLevel() >= TraceLevel.Verbose)
		{
			_newtonsoft.CleanupResources(TraceLevel.Verbose, ObjectModeData.FormatTextIPathModel(null, jsonTextReader.Path, "ShouldDeserialize result for property '{0}' on {1}: {2}".FormatText2(CultureInfo.InvariantCulture, defaultValueModel.GetText(), defaultValueModel.GetType(), flag)), null);
		}
		return flag;
	}

	private bool IsValidJsonTextReader2(JsonTextReader jsonTextReader, string text)
	{
		if (_jsonSerializer.GetJsonSerializerKind5() == (JsonSerializerKind5)1)
		{
			switch (text)
			{
			case "$id":
			case "$ref":
			case "$type":
			case "$values":
				jsonTextReader.RunAction5();
				return true;
			}
		}
		return false;
	}

	private void ApplyTypeManager2(TypeManager2 typeManager2, DefaultValueModel defaultValueModel, JsonTextReader jsonTextReader, string text3, object obj4)
	{
		if (typeManager2.GetBoosterXCallback() != null)
		{
			try
			{
				object obj5 = ComputeTypeManager2(typeManager2, defaultValueModel, jsonTextReader);
				typeManager2.GetBoosterXCallback()(obj4, text3, obj5);
				return;
			}
			catch (Exception exception)
			{
				throw PathModel3.CreateJsonTextReader(jsonTextReader, "Error setting value in extension data for type '{0}'.".FormatText(CultureInfo.InvariantCulture, ((JsonContract)typeManager2).GetType()), exception);
			}
		}
		jsonTextReader.RunAction5();
	}

	private object ComputeTypeManager2(TypeManager2 typeManager2, DefaultValueModel defaultValueModel, JsonTextReader jsonTextReader)
	{
		if (typeManager2._isEnabled)
		{
			return ParentModel.Create4(jsonTextReader);
		}
		return ComputeJsonTextReader(jsonTextReader, null, null, null, typeManager2, defaultValueModel, null);
	}

	private void RunAction(object value, JsonTextReader jsonTextReader, TypeManager2 typeManager2, int count3, DefaultValueModel defaultValueModel, Kind kind, bool flag6)
	{
		if (kind != 0 && kind != (Kind)1)
		{
			return;
		}
		try
		{
			DefaultValueResult defaultValueResult = ((!defaultValueModel.GetFlag()) ? (defaultValueModel._defaultValueResult ?? typeManager2.GetNullable2().GetValueOrDefault()) : ((DefaultValueResult)0));
			switch (kind)
			{
			case (Kind)1:
				switch (defaultValueResult)
				{
				case (DefaultValueResult)2:
					throw PathModel3.Create(jsonTextReader, "Required property '{0}' expects a value but got null.".FormatText(CultureInfo.InvariantCulture, defaultValueModel.GetText()));
				case (DefaultValueResult)3:
					throw PathModel3.Create(jsonTextReader, "Required property '{0}' expects a non-null value.".FormatText(CultureInfo.InvariantCulture, defaultValueModel.GetText()));
				}
				break;
			case (Kind)0:
				if (defaultValueResult != (DefaultValueResult)1 && defaultValueResult != (DefaultValueResult)2)
				{
					if (flag6 && !defaultValueModel.GetFlag())
					{
						if (defaultValueModel.GetJsonContract() == null)
						{
							defaultValueModel.SetJsonContract(ResolveJsonContract(defaultValueModel.TargetType));
						}
						if (IsValidJsonSerializerKind7(defaultValueModel.GetNullable4().GetValueOrDefault(_jsonSerializer._jsonSerializerKind7), (JsonSerializerKind7)2) && defaultValueModel.GetFlag3())
						{
							defaultValueModel.GetBoosterXService5().RunAction(value, Compute4(jsonTextReader, defaultValueModel.Compute(), CultureInfo.InvariantCulture, defaultValueModel.GetJsonContract(), defaultValueModel.TargetType));
						}
					}
					break;
				}
				throw PathModel3.Create(jsonTextReader, "Required property '{0}' not found in JSON.".FormatText(CultureInfo.InvariantCulture, defaultValueModel.GetText()));
			}
		}
		catch (Exception exception)
		{
			if (!Validate(value, typeManager2, defaultValueModel.GetText(), jsonTextReader as IPathModel, jsonTextReader.Path, exception))
			{
				throw;
			}
			ApplyJsonTextReader8(jsonTextReader, flag: true, count3);
		}
	}

	private void ApplyJsonTextReader7(JsonTextReader jsonTextReader, DefaultValueModel defaultValueModel, Dictionary<DefaultValueModel, Kind> map)
	{
		if (defaultValueModel != null && map != null)
		{
			Kind value;
			switch (jsonTextReader.GetJsonToken())
			{
			default:
				value = (Kind)2;
				break;
			case JsonToken.Null:
			case JsonToken.Undefined:
				value = (Kind)1;
				break;
			case JsonToken.String:
				value = (IsValidType(defaultValueModel.TargetType, defaultValueModel.GetJsonContract(), (string)jsonTextReader.Value) ? ((Kind)1) : ((Kind)2));
				break;
			}
			map[defaultValueModel] = value;
		}
	}

	private void ApplyJsonTextReader8(JsonTextReader jsonTextReader, bool flag, int count2)
	{
		RunAction();
		if (flag)
		{
			jsonTextReader.RunAction5();
			while (jsonTextReader.CalculateValue() > count2 && jsonTextReader.Validate())
			{
			}
		}
	}
}
