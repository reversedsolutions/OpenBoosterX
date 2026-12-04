using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BoosterX.Internal.Json;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal sealed class TitleModel5
{
	private bool? _nullable;

	private bool? _nullable2;

	private bool? _nullable3;

	private bool? _nullable4;

	private string _text;

	private int? _nullable5;

	private int? _nullable6;

	private double? _nullable7;

	private bool? _nullable8;

	private bool? _nullable9;

	private int? _nullable10;

	private int? _nullable11;

	private bool _flag;

	private TitleModel5 _titleModel5;

	private bool _flag2;

	private bool _flag3;

	private IDictionary<string, TitleModel5> _dictionary;

	private TitleModel5 _titleModel52;

	private IDictionary<string, TitleModel5> _dictionary2;

	private bool _flag4;

	private string _text2;

	private IList<ParentModel> _items;

	private JsonSchemaType? _jsonSchemaType;

	private ParentModel _parentModel;

	private IList<TitleModel5> _list2;

	private string _text3;

	private string _text4;

	private readonly string _text5 = Guid.NewGuid().ToString("N");

	private string _text6;

	private bool _flag5;

	public string Id { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public JsonSchemaType? Type { get; set; }

	public double? Minimum { get; set; }

	public double? Maximum { get; set; }

	public IList<TitleModel5> Items { get; set; }

	public TitleModel5()
	{
		SetFlag3(enabled: true);
		SetFlagBoolean(enabled: true);
	}

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(bool? enabled)
	{
		_nullable = enabled;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableBoolean(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public bool? GetNullable3()
	{
		return _nullable3;
	}

	public void SetNullable2(bool? enabled)
	{
		_nullable3 = enabled;
	}

	public bool? GetNullable4()
	{
		return _nullable4;
	}

	public void SetNullable3(bool? enabled)
	{
		_nullable4 = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public int? GetNullable5()
	{
		return _nullable5;
	}

	public void SetNullableInt32(int? value)
	{
		_nullable5 = value;
	}

	public int? GetNullable6()
	{
		return _nullable6;
	}

	public void SetNullable4(int? value)
	{
		_nullable6 = value;
	}

	public double? GetNullable7()
	{
		return _nullable7;
	}

	public void SetNullableDouble(double? value)
	{
		_nullable7 = value;
	}

	public bool? GetNullable8()
	{
		return _nullable8;
	}

	public void SetNullable5(bool? enabled)
	{
		_nullable8 = enabled;
	}

	public bool? GetNullable9()
	{
		return _nullable9;
	}

	public void SetNullable6(bool? enabled)
	{
		_nullable9 = enabled;
	}

	public int? GetNullable10()
	{
		return _nullable10;
	}

	public void SetNullable7(int? value)
	{
		_nullable10 = value;
	}

	public int? GetNullable11()
	{
		return _nullable11;
	}

	public void SetNullable8(int? value)
	{
		_nullable11 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public TitleModel5 GetTitleModel5()
	{
		return _titleModel5;
	}

	public void SetTitleModel5(TitleModel5 titleModel5)
	{
		_titleModel5 = titleModel5;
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

	public IDictionary<string, TitleModel5> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(IDictionary<string, TitleModel5> map)
	{
		_dictionary = map;
	}

	public TitleModel5 GetTitleModel52()
	{
		return _titleModel52;
	}

	public void SetTitleModel52(TitleModel5 titleModel5)
	{
		_titleModel52 = titleModel5;
	}

	public IDictionary<string, TitleModel5> GetDictionary2()
	{
		return _dictionary2;
	}

	public void SetDictionary2(IDictionary<string, TitleModel5> map)
	{
		_dictionary2 = map;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public IList<ParentModel> GetList()
	{
		return _items;
	}

	public void SetList(IList<ParentModel> items)
	{
		_items = items;
	}

	public JsonSchemaType? GetNullable12()
	{
		return _jsonSchemaType;
	}

	public void SetNullableJsonSchemaType(JsonSchemaType? jsonSchemaType)
	{
		_jsonSchemaType = jsonSchemaType;
	}

	public ParentModel GetParentModel()
	{
		return _parentModel;
	}

	public void SetParentModel(ParentModel parentModel)
	{
		_parentModel = parentModel;
	}

	public IList<TitleModel5> GetList2()
	{
		return _list2;
	}

	public void SetListTitleModel5(IList<TitleModel5> items)
	{
		_list2 = items;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	internal string GetText4()
	{
		return _text4;
	}

	internal void SetText3(string value)
	{
		_text4 = value;
	}

	internal string GetText5()
	{
		return _text5;
	}

	internal string GetText6()
	{
		return _text6;
	}

	internal void SetText4(string value)
	{
		_text6 = value;
	}

	internal bool GetFlag5()
	{
		return _flag5;
	}

	internal void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public static TitleModel5 Create(JsonTextReader jsonTextReader)
	{
		return CreateJsonTextReader(jsonTextReader, new TitleModelEntry());
	}

	public static TitleModel5 CreateJsonTextReader(JsonTextReader jsonTextReader, TitleModelEntry titleModelEntry)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		ValidationUtils.ArgumentNotNull(titleModelEntry, "resolver");
		return new TitleModelManager(titleModelEntry).ResolveTitleModel5(jsonTextReader);
	}

	public static TitleModel5 CreateString(string value)
	{
		return Create2(value, new TitleModelEntry());
	}

	public static TitleModel5 Create2(string value, TitleModelEntry titleModelEntry)
	{
		ValidationUtils.ArgumentNotNull(value, "json");
		JsonTextReader jsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		try
		{
			return CreateJsonTextReader(jsonTextReader, titleModelEntry);
		}
		finally
		{
			((IDisposable)jsonTextReader).Dispose();
		}
	}

	public void ApplyTopModel(TopModel topModel)
	{
		ApplyTopModel2(topModel, new TitleModelEntry());
	}

	public void ApplyTopModel2(TopModel topModel, TitleModelEntry titleModelEntry)
	{
		ValidationUtils.ArgumentNotNull(topModel, "writer");
		ValidationUtils.ArgumentNotNull(titleModelEntry, "resolver");
		new TopModelManager(topModel, titleModelEntry).AddEntry(this);
	}

	public override string ToString()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
		textWriterTopModel.ApplyJsonSerializerResult3((JsonSerializerResult3)1);
		ApplyTopModel(textWriterTopModel);
		return stringWriter.ToString();
	}
}
