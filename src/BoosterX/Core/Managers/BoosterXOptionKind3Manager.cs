using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using BoosterX.Internal.Json;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal sealed class BoosterXOptionKind3Manager
{
	internal sealed class TypeItem
	{
		private readonly TitleModel5 _titleModel5;

		public Type Type { get; }

		public TypeItem(Type type, TitleModel5 titleModel5)
		{
			ValidationUtils.ArgumentNotNull(type, "type");
			ValidationUtils.ArgumentNotNull(titleModel5, "schema");
			Type = type;
			_titleModel5 = titleModel5;
		}

		public TitleModel5 GetTitleModel5()
		{
			return _titleModel5;
		}
	}

	private BoosterXOptionKind3 _boosterXOptionKind3;

	private IJsonContractProvider _jsonContractProvider;

	private TitleModelEntry _titleModelEntry;

	private readonly IList<TypeItem> _list = new List<TypeItem>();

	private TitleModel5 _titleModel5;

	public BoosterXOptionKind3 GetBoosterXOptionKind3()
	{
		return _boosterXOptionKind3;
	}

	public void SetBoosterXOptionKind3(BoosterXOptionKind3 boosterXOptionKind3)
	{
		_boosterXOptionKind3 = boosterXOptionKind3;
	}

	public IJsonContractProvider GetIJsonContractProvider()
	{
		if (_jsonContractProvider == null)
		{
			return ShouldSerializeService.GetIJsonContractProvider();
		}
		return _jsonContractProvider;
	}

	public void SetJsonContractProvider(IJsonContractProvider jsonContractProvider)
	{
		_jsonContractProvider = jsonContractProvider;
	}

	private TitleModel5 GetTitleModel5()
	{
		return _titleModel5;
	}

	private void AddEntry(TypeItem typeItem)
	{
		_titleModel5 = typeItem.GetTitleModel5();
		_list.Add(typeItem);
		_titleModelEntry.GetList().Add(typeItem.GetTitleModel5());
	}

	private TypeItem GetTypeItem()
	{
		TypeItem result = _list[_list.Count - 1];
		_list.RemoveAt(_list.Count - 1);
		TypeItem typeItem = _list.LastOrDefault();
		if (typeItem != null)
		{
			_titleModel5 = typeItem.GetTitleModel5();
			return result;
		}
		_titleModel5 = null;
		return result;
	}

	public TitleModel5 CreateTitleModel5(Type type)
	{
		return ResolveTitleModel5Type(type, new TitleModelEntry(), flag2: false);
	}

	public TitleModel5 ResolveTitleModel5(Type type, TitleModelEntry titleModelEntry)
	{
		return ResolveTitleModel5Type(type, titleModelEntry, flag2: false);
	}

	public TitleModel5 CreateTitleModel5Type(Type type, bool flag)
	{
		return ResolveTitleModel5Type(type, new TitleModelEntry(), flag);
	}

	public TitleModel5 ResolveTitleModel5Type(Type type, TitleModelEntry titleModelEntry, bool flag2)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		ValidationUtils.ArgumentNotNull(titleModelEntry, "resolver");
		_titleModelEntry = titleModelEntry;
		return ResolveTitleModel52(type, (!flag2) ? ((DefaultValueResult)2) : ((DefaultValueResult)0), flag2: false);
	}

	private string FormatText(Type type)
	{
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute<JsonContainerAttribute>(type);
		if (!StringUtils.Validate(jsonContainerAttribute?.Title))
		{
			return jsonContainerAttribute.Title;
		}
		return null;
	}

	private string FormatTextType(Type type)
	{
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute<JsonContainerAttribute>(type);
		if (!StringUtils.Validate(jsonContainerAttribute?.Description))
		{
			return jsonContainerAttribute.Description;
		}
		return ReflectionUtils.Compute2<DescriptionAttribute>(type)?.Description;
	}

	private string FormatText2(Type type, bool flag)
	{
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute<JsonContainerAttribute>(type);
		if (!StringUtils.Validate(jsonContainerAttribute?.Id))
		{
			return jsonContainerAttribute.Id;
		}
		if (flag)
		{
			return null;
		}
		return GetBoosterXOptionKind3() switch
		{
			(BoosterXOptionKind3)2 => type.AssemblyQualifiedName, 
			(BoosterXOptionKind3)1 => type.FullName, 
			_ => null, 
		};
	}

	private TitleModel5 ResolveTitleModel52(Type type, DefaultValueResult defaultValueResult, bool flag2)
	{
		ValidationUtils.ArgumentNotNull(type, "type");
		string value = FormatText2(type, flag: false);
		string text = FormatText2(type, flag: true);
		if (!StringUtils.Validate(value))
		{
			TitleModel5 titleModel = _titleModelEntry.ResolveTitleModel5(value);
			if (titleModel != null)
			{
				if (defaultValueResult != (DefaultValueResult)2 && !IsValidJsonSchemaType(titleModel.Type, JsonSchemaType.Null))
				{
					titleModel.Type |= JsonSchemaType.Null;
				}
				if (flag2 && !titleModel.GetNullable().GetValueOrDefault())
				{
					titleModel.SetNullable(true);
				}
				return titleModel;
			}
		}
		if (_list.Any((TypeItem typeItem2) => typeItem2.Type == type))
		{
			throw new BoosterXException3("Unresolved circular reference for type '{0}'. Explicitly define an Id for the type using a JsonObject/JsonArray attribute or automatically generate a type Id using the UndefinedSchemaIdHandling property.".FormatText(CultureInfo.InvariantCulture, type));
		}
		JsonContract jsonContract = GetIJsonContractProvider().ResolveJsonContract(type);
		JsonConverter3 obj = jsonContract.JsonConverter3 ?? jsonContract.JsonConverter32;
		AddEntry(new TypeItem(type, new TitleModel5()));
		if (text != null)
		{
			GetTitleModel5().Id = text;
		}
		if (flag2)
		{
			GetTitleModel5().SetNullable(true);
		}
		GetTitleModel5().Title = FormatText(type);
		GetTitleModel5().Description = FormatTextType(type);
		if (obj != null)
		{
			GetTitleModel5().Type = JsonSchemaType.Any;
		}
		else
		{
			switch (jsonContract._jsonContractKind2)
			{
			default:
				throw new BoosterXException3("Unexpected contract type: {0}".FormatText(CultureInfo.InvariantCulture, jsonContract));
			case (JsonContractKind2)1:
				GetTitleModel5().Type = ResolveJsonSchemaType(JsonSchemaType.Object, defaultValueResult);
				GetTitleModel5().Id = FormatText2(type, flag: false);
				AddEntryType(type, (TypeManager2)jsonContract);
				break;
			case (JsonContractKind2)2:
			{
				GetTitleModel5().Type = ResolveJsonSchemaType(JsonSchemaType.Array, defaultValueResult);
				GetTitleModel5().Id = FormatText2(type, flag: false);
				bool flag3 = JsonTypeReflector.Compute<CoreController4>(type)?.IsEnabled ?? true;
				Type type4 = ReflectionUtils.ResolveType4(type);
				if (type4 != null)
				{
					GetTitleModel5().Items = new List<TitleModel5>();
					GetTitleModel5().Items.Add(ResolveTitleModel52(type4, (!flag3) ? ((DefaultValueResult)2) : ((DefaultValueResult)0), flag2: false));
				}
				break;
			}
			case (JsonContractKind2)3:
				GetTitleModel5().Type = ResolveJsonSchemaType2(type, defaultValueResult);
				if (GetTitleModel5().Type.GetValueOrDefault() == JsonSchemaType.Integer && type.IsValidType5() && !type.IsDefined(typeof(FlagsAttribute), inherit: true))
				{
					GetTitleModel5().SetList(new List<ParentModel>());
					UInt64Entry uInt64Entry = EnumUtils.CreateUInt64Entry(type);
					for (int i = 0; i < uInt64Entry.Entries.Length; i++)
					{
						ulong value2 = uInt64Entry.UInt64Array[i];
						ParentModel item = ParentModel.Create2(Enum.ToObject(type, value2));
						GetTitleModel5().GetList().Add(item);
					}
				}
				break;
			case (JsonContractKind2)4:
			{
				JsonSchemaType value3 = ((!ReflectionUtils.IsValidType2(jsonContract.GetType())) ? JsonSchemaType.String : ResolveJsonSchemaType(JsonSchemaType.String, defaultValueResult));
				GetTitleModel5().Type = value3;
				break;
			}
			case (JsonContractKind2)5:
			{
				GetTitleModel5().Type = ResolveJsonSchemaType(JsonSchemaType.Object, defaultValueResult);
				ReflectionUtils.TryResolve(type, out var type2, out var type3);
				if (type2 != null && GetIJsonContractProvider().ResolveJsonContract(type2)._jsonContractKind2 == (JsonContractKind2)3)
				{
					GetTitleModel5().SetTitleModel52(ResolveTitleModel52(type3, (DefaultValueResult)0, flag2: false));
				}
				break;
			}
			case (JsonContractKind2)7:
				GetTitleModel5().Type = ResolveJsonSchemaType(JsonSchemaType.Object, defaultValueResult);
				GetTitleModel5().Id = FormatText2(type, flag: false);
				ApplyType(type, (CoreItem)jsonContract);
				break;
			case (JsonContractKind2)6:
			case (JsonContractKind2)8:
				GetTitleModel5().Type = JsonSchemaType.Any;
				break;
			}
		}
		return GetTypeItem().GetTitleModel5();
	}

	private JsonSchemaType ResolveJsonSchemaType(JsonSchemaType jsonSchemaType, DefaultValueResult defaultValueResult)
	{
		if (defaultValueResult != (DefaultValueResult)2)
		{
			return jsonSchemaType | JsonSchemaType.Null;
		}
		return jsonSchemaType;
	}

	private bool IsValidJsonSerializerKind7(JsonSerializerKind7 jsonSerializerKind7, JsonSerializerKind7 jsonSerializerKind72)
	{
		return (jsonSerializerKind7 & jsonSerializerKind72) == jsonSerializerKind72;
	}

	private void AddEntryType(Type type, TypeManager2 typeManager2)
	{
		GetTitleModel5().SetDictionary(new Dictionary<string, TitleModel5>());
		foreach (DefaultValueModel item in typeManager2.TypeKeyedCollection)
		{
			if (!item.GetFlag())
			{
				bool flag = item.GetNullable3().GetValueOrDefault() == (NullValueHandling)1 || IsValidJsonSerializerKind7(item.GetNullable4().GetValueOrDefault(), (JsonSerializerKind7)1) || item.Predicate != null || item.Predicate3 != null;
				TitleModel5 titleModel = ResolveTitleModel52(item.TargetType, item.GetDefaultValueResult(), !flag);
				if (item.DefaultValue != null)
				{
					titleModel.SetParentModel(ParentModel.Create2(item.DefaultValue));
				}
				GetTitleModel5().GetDictionary().Add(item.GetText(), titleModel);
			}
		}
		if (type.IsValidType7())
		{
			GetTitleModel5().SetFlag3(enabled: false);
		}
	}

	private void ApplyType(Type type, CoreItem coreItem)
	{
		GetTitleModel5().SetFlag3(enabled: true);
	}

	internal static bool IsValidJsonSchemaType(JsonSchemaType? jsonSchemaType, JsonSchemaType jsonSchemaType2)
	{
		if (!jsonSchemaType.HasValue)
		{
			return true;
		}
		if ((jsonSchemaType & jsonSchemaType2) == jsonSchemaType2)
		{
			return true;
		}
		if (jsonSchemaType2 == JsonSchemaType.Integer && (jsonSchemaType & JsonSchemaType.Float).GetValueOrDefault() == JsonSchemaType.Float)
		{
			return true;
		}
		return false;
	}

	private JsonSchemaType ResolveJsonSchemaType2(Type type, DefaultValueResult defaultValueResult)
	{
		JsonSchemaType jsonSchemaType = JsonSchemaType.None;
		if (defaultValueResult != (DefaultValueResult)2 && ReflectionUtils.IsValidType2(type))
		{
			jsonSchemaType = JsonSchemaType.Null;
			if (ReflectionUtils.IsValidType3(type))
			{
				type = Nullable.GetUnderlyingType(type);
			}
		}
		EmptyMode emptyMode = JToken.ResolveEmptyMode(type);
		switch (emptyMode)
		{
		case EmptyMode.Empty:
		case EmptyMode.Object:
			return jsonSchemaType | JsonSchemaType.String;
		case EmptyMode.Char:
			return jsonSchemaType | JsonSchemaType.String;
		case EmptyMode.Boolean:
			return jsonSchemaType | JsonSchemaType.Boolean;
		case EmptyMode.DateTime:
		case EmptyMode.DateTimeOffset:
			return jsonSchemaType | JsonSchemaType.String;
		case EmptyMode.Single:
		case EmptyMode.Double:
		case EmptyMode.Decimal:
			return jsonSchemaType | JsonSchemaType.Float;
		case EmptyMode.SByte:
		case EmptyMode.Int16:
		case EmptyMode.UInt16:
		case EmptyMode.Int32:
		case EmptyMode.Byte:
		case EmptyMode.UInt32:
		case EmptyMode.Int64:
		case EmptyMode.UInt64:
		case EmptyMode.BigInteger:
			return jsonSchemaType | JsonSchemaType.Integer;
		default:
			throw new BoosterXException3("Unexpected type code '{0}' for type '{1}'.".FormatTextString(CultureInfo.InvariantCulture, emptyMode, type));
		case EmptyMode.Guid:
		case EmptyMode.TimeSpan:
		case EmptyMode.Uri:
		case EmptyMode.String:
		case EmptyMode.Bytes:
			return jsonSchemaType | JsonSchemaType.String;
		case EmptyMode.DBNull:
			return jsonSchemaType | JsonSchemaType.Null;
		}
	}
}
