using System;

namespace BoosterX.Core;

public class CustomBoosterXException5 : BoosterXException7
{
	private string _text;

	private int _number;

	private string _text2;

	public CustomBoosterXException5()
	{
	}

	public CustomBoosterXException5(string value)
		: base(value)
	{
	}

	public CustomBoosterXException5(string value, string text, int count2, string text3)
		: base(value)
	{
		SetText(text);
		SetNumber(count2);
		SetTextString(text3);
	}

	public CustomBoosterXException5(string value, int count, string text2)
		: base($"Endpoint: {value}. Status code: {count}. Response: {text2}")
	{
		SetText(value);
		SetNumber(count);
		SetTextString(text2);
	}

	public CustomBoosterXException5(string value, Exception exception)
		: base(value, exception)
	{
	}

	private string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	private int GetNumber()
	{
		return _number;
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	private string GetText2()
	{
		return _text2;
	}

	private void SetTextString(string value)
	{
		_text2 = value;
	}
}
