namespace BoosterX.Core;

public sealed class CoreItem29
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	public CoreItem29(string value, string text, string text2)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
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
}
