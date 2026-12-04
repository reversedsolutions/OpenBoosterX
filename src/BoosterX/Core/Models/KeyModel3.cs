using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class KeyModel3
{
	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private Dictionary<string, string> _dictionary = new Dictionary<string, string>();

	private string _text4 = string.Empty;

	private string _text5 = string.Empty;

	private bool _flag = true;

	private long? _nullable;

	private long? _nullable2;

	private long? _nullable3;

	public string Key { get; set; } = string.Empty;


	public string DisplayName { get; set; } = string.Empty;


	public EnumMode Type { get; set; }

	public long? Step { get; set; }

	public string GetText()
	{
		return Key;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetText(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetTextString(string value)
	{
		_text3 = value;
	}

	public Dictionary<string, string> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(Dictionary<string, string> map)
	{
		_dictionary = map;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText2(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText3(string value)
	{
		_text5 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public long? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(long? value)
	{
		_nullable = value;
	}

	public long? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableInt64(long? value)
	{
		_nullable2 = value;
	}

	public long? GetNullable3()
	{
		return _nullable3;
	}

	public void SetNullable2(long? value)
	{
		_nullable3 = value;
	}
}
