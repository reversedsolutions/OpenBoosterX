using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal sealed class TitleModelManager
{
	private readonly IList<TitleModel5> _list;

	private readonly TitleModelEntry _titleModelEntry;

	private readonly IDictionary<string, TitleModel5> _cache;

	private TitleModel5 _titleModel52;

	private JObject _jObject;

	public TitleModelManager(TitleModelEntry titleModelEntry)
	{
		_list = new List<TitleModel5>();
		_cache = new Dictionary<string, TitleModel5>();
		_titleModelEntry = titleModelEntry;
	}

	private void AddEntry(TitleModel5 titleModel5)
	{
		_titleModel52 = titleModel5;
		_list.Add(titleModel5);
		_titleModelEntry.GetList().Add(titleModel5);
		_cache.Add(titleModel5.GetText4(), titleModel5);
	}

	private TitleModel5 GetTitleModel5()
	{
		TitleModel5 titleModel = _titleModel52;
		_list.RemoveAt(_list.Count - 1);
		_titleModel52 = _list.LastOrDefault();
		return titleModel;
	}

	private TitleModel5 GetTitleModel52()
	{
		return _titleModel52;
	}

	internal TitleModel5 ResolveTitleModel5(JsonTextReader jsonTextReader)
	{
		ParentModel parentModel = ParentModel.Create4(jsonTextReader);
		_jObject = parentModel as JObject;
		TitleModel5 titleModel = ResolveTitleModel5ParentModel(parentModel);
		ResolveTitleModel52(titleModel);
		return titleModel;
	}

	private string FormatText(string value)
	{
		return StringUtils.FormatText8(StringUtils.FormatText8(Uri.UnescapeDataString(value), "~1", "/"), "~0", "~");
	}

	private TitleModel5 ResolveTitleModel52(TitleModel5 titleModel5)
	{
		if (titleModel5.GetText6() != null)
		{
			string text = titleModel5.GetText6();
			bool flag;
			if (flag = text.StartsWith("#", StringComparison.Ordinal))
			{
				text = FormatText(text);
			}
			TitleModel5 titleModel6 = _titleModelEntry.ResolveTitleModel5(text);
			if (titleModel6 == null)
			{
				if (flag)
				{
					string[] array = titleModel5.GetText6().TrimStart('#').Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
					ParentModel parentModel = _jObject;
					string[] array2 = array;
					foreach (string value in array2)
					{
						string text2 = FormatText(value);
						if (parentModel.Type == BoosterX.UI.ObjectMode.Object)
						{
							parentModel = parentModel[text2];
						}
						else if (parentModel.Type == BoosterX.UI.ObjectMode.Array || parentModel.Type == BoosterX.UI.ObjectMode.Constructor)
						{
							parentModel = ((!int.TryParse(text2, out var result) || result < 0 || result >= parentModel.Count()) ? null : parentModel[result]);
						}
						if (parentModel == null)
						{
							break;
						}
					}
					if (parentModel != null)
					{
						titleModel6 = ResolveTitleModel5ParentModel(parentModel);
					}
				}
				if (titleModel6 == null)
				{
					throw new BoosterXException3("Could not resolve schema reference '{0}'.".FormatText(CultureInfo.InvariantCulture, titleModel5.GetText6()));
				}
			}
			titleModel5 = titleModel6;
		}
		if (titleModel5.GetFlag5())
		{
			return titleModel5;
		}
		titleModel5.SetFlag4(enabled: true);
		if (titleModel5.GetList2() != null)
		{
			for (int j = 0; j < titleModel5.GetList2().Count; j++)
			{
				titleModel5.GetList2()[j] = ResolveTitleModel52(titleModel5.GetList2()[j]);
			}
		}
		if (titleModel5.Items != null)
		{
			for (int k = 0; k < titleModel5.Items.Count; k++)
			{
				titleModel5.Items[k] = ResolveTitleModel52(titleModel5.Items[k]);
			}
		}
		if (titleModel5.GetTitleModel5() != null)
		{
			titleModel5.SetTitleModel5(ResolveTitleModel52(titleModel5.GetTitleModel5()));
		}
		if (titleModel5.GetDictionary2() != null)
		{
			foreach (KeyValuePair<string, TitleModel5> item in titleModel5.GetDictionary2().ToList())
			{
				titleModel5.GetDictionary2()[item.Key] = ResolveTitleModel52(item.Value);
			}
		}
		if (titleModel5.GetDictionary() != null)
		{
			foreach (KeyValuePair<string, TitleModel5> item2 in titleModel5.GetDictionary().ToList())
			{
				titleModel5.GetDictionary()[item2.Key] = ResolveTitleModel52(item2.Value);
			}
		}
		if (titleModel5.GetTitleModel52() != null)
		{
			titleModel5.SetTitleModel52(ResolveTitleModel52(titleModel5.GetTitleModel52()));
		}
		return titleModel5;
	}

	private TitleModel5 ResolveTitleModel5ParentModel(ParentModel parentModel)
	{
		if (!(parentModel is JObject jObject))
		{
			throw BoosterXException3.Create(parentModel, parentModel.Path, "Expected object while parsing schema object, got {0}.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		}
		if (jObject.TryGetValue("$ref", out var parentModel2))
		{
			TitleModel5 titleModel = new TitleModel5();
			titleModel.SetText4((string)parentModel2);
			return titleModel;
		}
		string path = parentModel.Path;
		path = StringUtils.FormatText8(path, ".", "/");
		path = StringUtils.FormatText8(path, "[", "/");
		path = StringUtils.FormatText8(path, "]", string.Empty);
		if (!StringUtils.Validate(path))
		{
			path = "/" + path;
		}
		path = "#" + path;
		if (_cache.TryGetValue(path, out var value))
		{
			return value;
		}
		TitleModel5 titleModel2 = new TitleModel5();
		titleModel2.SetText3(path);
		AddEntry(titleModel2);
		CleanupResources(jObject);
		return GetTitleModel5();
	}

	private void CleanupResources(JObject jObject)
	{
		foreach (KeyValuePair<string, ParentModel> item in jObject)
		{
			switch (item.Key)
			{
			case "id":
				GetTitleModel52().Id = (string)item.Value;
				break;
			case "type":
				GetTitleModel52().Type = ResolveJsonSchemaType(item.Value);
				break;
			case "enum":
				AddEntry2(item.Value);
				break;
			case "title":
				GetTitleModel52().Title = (string)item.Value;
				break;
			case "items":
				AddEntry3(item.Value);
				break;
			case "hidden":
				GetTitleModel52().SetNullable2((bool)item.Value);
				break;
			case "format":
				GetTitleModel52().SetText2((string)item.Value);
				break;
			case "extends":
				AddEntryParentModel(item.Value);
				break;
			case "default":
				GetTitleModel52().SetParentModel(item.Value.GetParentModel5());
				break;
			case "pattern":
				GetTitleModel52().SetText((string)item.Value);
				break;
			case "maximum":
				GetTitleModel52().Maximum = (double)item.Value;
				break;
			case "minimum":
				GetTitleModel52().Minimum = (double)item.Value;
				break;
			case "minItems":
				GetTitleModel52().SetNullable7((int)item.Value);
				break;
			case "readonly":
				GetTitleModel52().SetNullableBoolean((bool)item.Value);
				break;
			case "maxItems":
				GetTitleModel52().SetNullable8((int)item.Value);
				break;
			case "disallow":
				GetTitleModel52().SetNullableJsonSchemaType(ResolveJsonSchemaType(item.Value));
				break;
			case "requires":
				GetTitleModel52().SetTextString((string)item.Value);
				break;
			case "required":
				GetTitleModel52().SetNullable((bool)item.Value);
				break;
			case "minLength":
				GetTitleModel52().SetNullableInt32((int)item.Value);
				break;
			case "maxLength":
				GetTitleModel52().SetNullable4((int)item.Value);
				break;
			case "properties":
				GetTitleModel52().SetDictionary(ResolveDictionary(item.Value));
				break;
			case "uniqueItems":
				GetTitleModel52().SetFlag2((bool)item.Value);
				break;
			case "divisibleBy":
				GetTitleModel52().SetNullableDouble((double)item.Value);
				break;
			case "description":
				GetTitleModel52().Description = (string)item.Value;
				break;
			case "additionalItems":
				ApplyParentModel2(item.Value);
				break;
			case "exclusiveMinimum":
				GetTitleModel52().SetNullable5((bool)item.Value);
				break;
			case "exclusiveMaximum":
				GetTitleModel52().SetNullable6((bool)item.Value);
				break;
			case "patternProperties":
				GetTitleModel52().SetDictionary2(ResolveDictionary(item.Value));
				break;
			case "additionalProperties":
				ApplyParentModel(item.Value);
				break;
			}
		}
	}

	private void AddEntryParentModel(ParentModel parentModel)
	{
		IList<TitleModel5> list = new List<TitleModel5>();
		if (parentModel.Type == BoosterX.UI.ObjectMode.Array)
		{
			foreach (ParentModel item in (IEnumerable<ParentModel>)parentModel)
			{
				list.Add(ResolveTitleModel5ParentModel(item));
			}
		}
		else
		{
			TitleModel5 titleModel = ResolveTitleModel5ParentModel(parentModel);
			if (titleModel != null)
			{
				list.Add(titleModel);
			}
		}
		if (list.Count > 0)
		{
			GetTitleModel52().SetListTitleModel5(list);
		}
	}

	private void AddEntry2(ParentModel parentModel)
	{
		if (parentModel.Type != BoosterX.UI.ObjectMode.Array)
		{
			throw BoosterXException3.Create(parentModel, parentModel.Path, "Expected Array token while parsing enum values, got {0}.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		}
		GetTitleModel52().SetList(new List<ParentModel>());
		foreach (ParentModel item in (IEnumerable<ParentModel>)parentModel)
		{
			GetTitleModel52().GetList().Add(item.GetParentModel5());
		}
	}

	private void ApplyParentModel(ParentModel parentModel)
	{
		if (parentModel.Type == BoosterX.UI.ObjectMode.Boolean)
		{
			GetTitleModel52().SetFlag3((bool)parentModel);
		}
		else
		{
			GetTitleModel52().SetTitleModel52(ResolveTitleModel5ParentModel(parentModel));
		}
	}

	private void ApplyParentModel2(ParentModel parentModel)
	{
		if (parentModel.Type == BoosterX.UI.ObjectMode.Boolean)
		{
			GetTitleModel52().SetFlagBoolean((bool)parentModel);
		}
		else
		{
			GetTitleModel52().SetTitleModel5(ResolveTitleModel5ParentModel(parentModel));
		}
	}

	private IDictionary<string, TitleModel5> ResolveDictionary(ParentModel parentModel)
	{
		IDictionary<string, TitleModel5> dictionary = new Dictionary<string, TitleModel5>();
		if (parentModel.Type != BoosterX.UI.ObjectMode.Object)
		{
			throw BoosterXException3.Create(parentModel, parentModel.Path, "Expected Object token while parsing schema properties, got {0}.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		}
		foreach (NameModel4 item in (IEnumerable<ParentModel>)parentModel)
		{
			if (!dictionary.ContainsKey(item.Name))
			{
				dictionary.Add(item.Name, ResolveTitleModel5ParentModel(item.Value));
				continue;
			}
			throw new BoosterXException3("Property {0} has already been defined in schema.".FormatText(CultureInfo.InvariantCulture, item.Name));
		}
		return dictionary;
	}

	private void AddEntry3(ParentModel parentModel)
	{
		GetTitleModel52().Items = new List<TitleModel5>();
		switch (parentModel.Type)
		{
		default:
			throw BoosterXException3.Create(parentModel, parentModel.Path, "Expected array or JSON schema object, got {0}.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		case BoosterX.UI.ObjectMode.Array:
			GetTitleModel52().SetFlag(enabled: true);
			{
				foreach (ParentModel item in (IEnumerable<ParentModel>)parentModel)
				{
					GetTitleModel52().Items.Add(ResolveTitleModel5ParentModel(item));
				}
				break;
			}
		case BoosterX.UI.ObjectMode.Object:
			GetTitleModel52().Items.Add(ResolveTitleModel5ParentModel(parentModel));
			GetTitleModel52().SetFlag(enabled: false);
			break;
		}
	}

	private JsonSchemaType? ResolveJsonSchemaType(ParentModel parentModel)
	{
		switch (parentModel.Type)
		{
		default:
			throw BoosterXException3.Create(parentModel, parentModel.Path, "Expected array or JSON schema type string token, got {0}.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
		case BoosterX.UI.ObjectMode.String:
			return CreateJsonSchemaType((string)parentModel);
		case BoosterX.UI.ObjectMode.Array:
		{
			JsonSchemaType? jsonSchemaType = JsonSchemaType.None;
			{
				foreach (ParentModel item in (IEnumerable<ParentModel>)parentModel)
				{
					if (item.Type == BoosterX.UI.ObjectMode.String)
					{
						jsonSchemaType |= CreateJsonSchemaType((string)item);
						continue;
					}
					throw BoosterXException3.Create(item, item.Path, "Expected JSON schema type string token, got {0}.".FormatText(CultureInfo.InvariantCulture, parentModel.Type));
				}
				return jsonSchemaType;
			}
		}
		}
	}

	internal static JsonSchemaType CreateJsonSchemaType(string value)
	{
		if (!CoreUtility11.Cache.TryGetValue(value, out var value2))
		{
			throw new BoosterXException3("Invalid JSON schema type: {0}".FormatText(CultureInfo.InvariantCulture, value));
		}
		return value2;
	}

	internal static string FormatTextJsonSchemaType(JsonSchemaType jsonSchemaType)
	{
		return CoreUtility11.Cache.Single((KeyValuePair<string, JsonSchemaType> keyValuePair2) => keyValuePair2.Value == jsonSchemaType).Key;
	}
}
