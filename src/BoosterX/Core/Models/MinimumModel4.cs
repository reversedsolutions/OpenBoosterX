using System.Collections.Generic;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal sealed class MinimumModel4
{
	private bool _flag;

	private int? _nullable;

	private int? _nullable2;

	private double? _nullable3;

	private bool _flag2;

	private bool _flag3;

	private int? _nullable4;

	private int? _nullable5;

	private IList<string> _items;

	private IDictionary<string, MinimumModel4> _dictionary;

	private IDictionary<string, MinimumModel4> _dictionary2;

	private MinimumModel4 _minimumModel4;

	private MinimumModel4 _minimumModel42;

	private bool _flag4;

	private bool _flag5;

	private bool _flag6;

	private bool _flag7;

	private IList<ParentModel> _list2;

	private JsonSchemaType _jsonSchemaType;

	public JsonSchemaType Type { get; set; }

	public double? Minimum { get; set; }

	public double? Maximum { get; set; }

	public IList<MinimumModel4> Items { get; set; }

	public MinimumModel4()
	{
		Type = JsonSchemaType.Any;
		SetFlag4(enabled: true);
		SetFlag5(enabled: true);
		SetFlag(enabled: false);
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableInt32(int? value)
	{
		_nullable2 = value;
	}

	public double? GetNullable3()
	{
		return _nullable3;
	}

	public void SetNullableDouble(double? value)
	{
		_nullable3 = value;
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

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetNullable2(int? value)
	{
		_nullable4 = value;
	}

	public int? GetNullable5()
	{
		return _nullable5;
	}

	public void SetNullable3(int? value)
	{
		_nullable5 = value;
	}

	public IList<string> GetList()
	{
		return _items;
	}

	public void SetList(IList<string> items)
	{
		_items = items;
	}

	public IDictionary<string, MinimumModel4> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(IDictionary<string, MinimumModel4> map)
	{
		_dictionary = map;
	}

	public IDictionary<string, MinimumModel4> GetDictionary2()
	{
		return _dictionary2;
	}

	public void SetDictionary2(IDictionary<string, MinimumModel4> map)
	{
		_dictionary2 = map;
	}

	public MinimumModel4 GetMinimumModel4()
	{
		return _minimumModel4;
	}

	public void SetMinimumModel4(MinimumModel4 minimumModel4)
	{
		_minimumModel4 = minimumModel4;
	}

	public MinimumModel4 GetMinimumModel42()
	{
		return _minimumModel42;
	}

	public void SetMinimumModel42(MinimumModel4 minimumModel4)
	{
		_minimumModel42 = minimumModel4;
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

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void SetFlag5(bool enabled)
	{
		_flag6 = enabled;
	}

	public bool GetFlag7()
	{
		return _flag7;
	}

	public void SetFlag6(bool enabled)
	{
		_flag7 = enabled;
	}

	public IList<ParentModel> GetList2()
	{
		return _list2;
	}

	public void SetListParentModel(IList<ParentModel> items)
	{
		_list2 = items;
	}

	public JsonSchemaType GetJsonSchemaType()
	{
		return _jsonSchemaType;
	}

	public void SetJsonSchemaType(JsonSchemaType jsonSchemaType)
	{
		_jsonSchemaType = jsonSchemaType;
	}

	public static MinimumModel4 Create(IList<TitleModel5> items)
	{
		MinimumModel4 minimumModel = new MinimumModel4();
		foreach (TitleModel5 item in items)
		{
			ApplyMinimumModel4(minimumModel, item);
		}
		return minimumModel;
	}

	private static void ApplyMinimumModel4(MinimumModel4 minimumModel4, TitleModel5 titleModel5)
	{
		minimumModel4.SetFlag(minimumModel4.GetFlag() || titleModel5.GetNullable().GetValueOrDefault());
		minimumModel4.Type &= titleModel5.Type.GetValueOrDefault(JsonSchemaType.Any);
		minimumModel4.SetNullable(UInt64Helper2.ResolveInt322(minimumModel4.GetNullable(), titleModel5.GetNullable5()));
		minimumModel4.SetNullableInt32(UInt64Helper2.ResolveInt32(minimumModel4.GetNullable2(), titleModel5.GetNullable6()));
		minimumModel4.SetNullableDouble(UInt64Helper2.ResolveDouble(minimumModel4.GetNullable3(), titleModel5.GetNullable7()));
		minimumModel4.Minimum = UInt64Helper2.ResolveDouble(minimumModel4.Minimum, titleModel5.Minimum);
		minimumModel4.Maximum = UInt64Helper2.ResolveDouble(minimumModel4.Maximum, titleModel5.Maximum);
		minimumModel4.SetFlagBoolean(minimumModel4.GetFlag2() || titleModel5.GetNullable8().GetValueOrDefault());
		minimumModel4.SetFlag2(minimumModel4.GetFlag3() || titleModel5.GetNullable9().GetValueOrDefault());
		minimumModel4.SetNullable2(UInt64Helper2.ResolveInt322(minimumModel4.GetNullable4(), titleModel5.GetNullable10()));
		minimumModel4.SetNullable3(UInt64Helper2.ResolveInt32(minimumModel4.GetNullable5(), titleModel5.GetNullable11()));
		minimumModel4.SetFlag3(minimumModel4.GetFlag4() || titleModel5.GetFlag());
		minimumModel4.SetFlag4(minimumModel4.GetFlag5() && titleModel5.GetFlag4());
		minimumModel4.SetFlag5(minimumModel4.GetFlag6() && titleModel5.GetFlag2());
		minimumModel4.SetFlag6(minimumModel4.GetFlag7() || titleModel5.GetFlag3());
		if (titleModel5.GetList() != null)
		{
			if (minimumModel4.GetList2() == null)
			{
				minimumModel4.SetListParentModel(new List<ParentModel>());
			}
			minimumModel4.GetList2().Validate3(titleModel5.GetList(), ParentModel.CreateParentModelHandler8());
		}
		minimumModel4.SetJsonSchemaType(minimumModel4.GetJsonSchemaType() | titleModel5.GetNullable12().GetValueOrDefault());
		if (titleModel5.GetText() != null)
		{
			if (minimumModel4.GetList() == null)
			{
				minimumModel4.SetList(new List<string>());
			}
			minimumModel4.GetList().Validate(titleModel5.GetText());
		}
	}
}
