using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindModel
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private bool _flag;

	private int? _nullable;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	private long _number;

	private TimeSpan? _timeout;

	private ulong _uInt64;

	private int _number2;

	private KeyModel4 _keyModel4;

	public ProcessMode Kind { get; set; }

	public string Name { get; set; } = string.Empty;


	public string Path { get; set; } = string.Empty;


	public string Description { get; set; } = string.Empty;


	public int? ProcessId { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public long GetNumber()
	{
		return _number;
	}

	public void SetNumber(long value)
	{
		_number = value;
	}

	public TimeSpan? GetNullable2()
	{
		return _timeout;
	}

	public void SetNullableTimeSpan(TimeSpan? timeout)
	{
		_timeout = timeout;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetUInt64(ulong value)
	{
		_uInt64 = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public KeyModel4 GetKeyModel4()
	{
		return _keyModel4;
	}

	public void SetKeyModel4(KeyModel4 keyModel4)
	{
		_keyModel4 = keyModel4;
	}
}
