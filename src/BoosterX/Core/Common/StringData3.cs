namespace BoosterX.Core;

internal readonly struct StringData3
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	public StringData3(string value, string text, string text2)
	{
		_text = value ?? string.Empty;
		_text2 = text ?? string.Empty;
		_text3 = text2 ?? string.Empty;
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}

	public string GetText3()
	{
		return _text3;
	}

	public static StringData3 GetInstance()
	{
		return new StringData3(string.Empty, string.Empty, string.Empty);
	}
}
