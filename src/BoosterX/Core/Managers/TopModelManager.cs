using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal sealed class TopModelManager
{
	private readonly TopModel _topModel;

	private readonly TitleModelEntry _titleModelEntry;

	public TopModelManager(TopModel topModel, TitleModelEntry titleModelEntry)
	{
		ValidationUtils.ArgumentNotNull(topModel, "writer");
		_topModel = topModel;
		_titleModelEntry = titleModelEntry;
	}

	private void ApplyTitleModel5(TitleModel5 titleModel5)
	{
		if (titleModel5.Id != null && _titleModelEntry.ResolveTitleModel5(titleModel5.Id) != null)
		{
			_topModel.RunAction10();
			_topModel.RemoveEntry("$ref");
			_topModel.ApplyDateTime(titleModel5.Id);
			_topModel.RunAction11();
		}
		else
		{
			AddEntry(titleModel5);
		}
	}

	public void AddEntry(TitleModel5 titleModel5)
	{
		ValidationUtils.ArgumentNotNull(titleModel5, "schema");
		if (!_titleModelEntry.GetList().Contains(titleModel5))
		{
			_titleModelEntry.GetList().Add(titleModel5);
		}
		_topModel.RunAction10();
		ApplyTopModel(_topModel, "id", titleModel5.Id);
		ApplyTopModel(_topModel, "title", titleModel5.Title);
		ApplyTopModel(_topModel, "description", titleModel5.Description);
		ApplyTopModel(_topModel, "required", titleModel5.GetNullable());
		ApplyTopModel(_topModel, "readonly", titleModel5.GetNullable2());
		ApplyTopModel(_topModel, "hidden", titleModel5.GetNullable3());
		ApplyTopModel(_topModel, "transient", titleModel5.GetNullable4());
		if (titleModel5.Type.HasValue)
		{
			RunAction("type", _topModel, titleModel5.Type.GetValueOrDefault());
		}
		if (!titleModel5.GetFlag4())
		{
			_topModel.RemoveEntry("additionalProperties");
			_topModel.ApplyDateTime(titleModel5.GetFlag4());
		}
		else if (titleModel5.GetTitleModel52() != null)
		{
			_topModel.RemoveEntry("additionalProperties");
			ApplyTitleModel5(titleModel5.GetTitleModel52());
		}
		if (!titleModel5.GetFlag2())
		{
			_topModel.RemoveEntry("additionalItems");
			_topModel.ApplyDateTime(titleModel5.GetFlag2());
		}
		else if (titleModel5.GetTitleModel5() != null)
		{
			_topModel.RemoveEntry("additionalItems");
			ApplyTitleModel5(titleModel5.GetTitleModel5());
		}
		CleanupResources(_topModel, "properties", titleModel5.GetDictionary());
		CleanupResources(_topModel, "patternProperties", titleModel5.GetDictionary2());
		CleanupResourcesTitleModel5(titleModel5);
		ApplyTopModel(_topModel, "minimum", titleModel5.Minimum);
		ApplyTopModel(_topModel, "maximum", titleModel5.Maximum);
		ApplyTopModel(_topModel, "exclusiveMinimum", titleModel5.GetNullable8());
		ApplyTopModel(_topModel, "exclusiveMaximum", titleModel5.GetNullable9());
		ApplyTopModel(_topModel, "minLength", titleModel5.GetNullable5());
		ApplyTopModel(_topModel, "maxLength", titleModel5.GetNullable6());
		ApplyTopModel(_topModel, "minItems", titleModel5.GetNullable10());
		ApplyTopModel(_topModel, "maxItems", titleModel5.GetNullable11());
		ApplyTopModel(_topModel, "divisibleBy", titleModel5.GetNullable7());
		ApplyTopModel(_topModel, "format", titleModel5.GetText3());
		ApplyTopModel(_topModel, "pattern", titleModel5.GetText());
		if (titleModel5.GetList() != null)
		{
			_topModel.RemoveEntry("enum");
			_topModel.RunAction5();
			foreach (ParentModel item in titleModel5.GetList())
			{
				item.ApplyTopModel2(_topModel);
			}
			_topModel.RunAction6();
		}
		if (titleModel5.GetParentModel() != null)
		{
			_topModel.RemoveEntry("default");
			titleModel5.GetParentModel().ApplyTopModel2(_topModel);
		}
		if (titleModel5.GetNullable12().HasValue)
		{
			RunAction("disallow", _topModel, titleModel5.GetNullable12().GetValueOrDefault());
		}
		if (titleModel5.GetList2() != null && titleModel5.GetList2().Count > 0)
		{
			_topModel.RemoveEntry("extends");
			if (titleModel5.GetList2().Count == 1)
			{
				ApplyTitleModel5(titleModel5.GetList2()[0]);
			}
			else
			{
				_topModel.RunAction5();
				foreach (TitleModel5 item2 in titleModel5.GetList2())
				{
					ApplyTitleModel5(item2);
				}
				_topModel.RunAction6();
			}
		}
		_topModel.RunAction11();
	}

	private void CleanupResources(TopModel topModel, string text, IDictionary<string, TitleModel5> map)
	{
		if (map == null)
		{
			return;
		}
		topModel.RemoveEntry(text);
		topModel.RunAction10();
		foreach (KeyValuePair<string, TitleModel5> item in map)
		{
			topModel.RemoveEntry(item.Key);
			ApplyTitleModel5(item.Value);
		}
		topModel.RunAction11();
	}

	private void CleanupResourcesTitleModel5(TitleModel5 titleModel5)
	{
		if (titleModel5.Items == null && !titleModel5.GetFlag())
		{
			return;
		}
		_topModel.RemoveEntry("items");
		if (!titleModel5.GetFlag())
		{
			if (titleModel5.Items != null && titleModel5.Items.Count > 0)
			{
				ApplyTitleModel5(titleModel5.Items[0]);
				return;
			}
			_topModel.RunAction10();
			_topModel.RunAction11();
			return;
		}
		_topModel.RunAction5();
		if (titleModel5.Items != null)
		{
			foreach (TitleModel5 item in titleModel5.Items)
			{
				ApplyTitleModel5(item);
			}
		}
		_topModel.RunAction6();
	}

	private void RunAction(string value, TopModel topModel, JsonSchemaType jsonSchemaType)
	{
		if (Enum.IsDefined(typeof(JsonSchemaType), jsonSchemaType))
		{
			topModel.RemoveEntry(value);
			topModel.ApplyDateTime(TitleModelManager.FormatTextJsonSchemaType(jsonSchemaType));
			return;
		}
		IEnumerator<JsonSchemaType> enumerator = EnumUtils.Compute(jsonSchemaType).Where((JsonSchemaType jsonSchemaType3) => jsonSchemaType3 != JsonSchemaType.None).GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		topModel.RemoveEntry(value);
		JsonSchemaType current = enumerator.Current;
		if (enumerator.MoveNext())
		{
			topModel.RunAction5();
			topModel.ApplyDateTime(TitleModelManager.FormatTextJsonSchemaType(current));
			do
			{
				topModel.ApplyDateTime(TitleModelManager.FormatTextJsonSchemaType(enumerator.Current));
			}
			while (enumerator.MoveNext());
			topModel.RunAction6();
		}
		else
		{
			topModel.ApplyDateTime(TitleModelManager.FormatTextJsonSchemaType(current));
		}
	}

	private void ApplyTopModel(TopModel topModel, string text, object obj2)
	{
		if (obj2 != null)
		{
			topModel.RemoveEntry(text);
			topModel.ApplyDateTime(obj2);
		}
	}
}
