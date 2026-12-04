namespace BoosterX.Core;

internal sealed class CoreItem13
{
	private readonly string _text;

	private readonly string _text2;

	internal CoreItem13(string value, string text)
	{
		_text = value;
		_text2 = text;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}
}
