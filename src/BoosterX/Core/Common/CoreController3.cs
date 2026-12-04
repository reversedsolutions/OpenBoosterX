namespace BoosterX.Core;

public sealed class CoreController3
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly string[] __string;

	private readonly string _text4;

	public CoreController3(string value, string text, string text2, string[] values, string text4)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
		__string = values;
		_text4 = text4;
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

	public string[] GetString()
	{
		return __string;
	}

	public string GetText4()
	{
		return _text4;
	}
}
