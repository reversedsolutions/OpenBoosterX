namespace BoosterX.Core;

internal sealed class CoreController31
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	internal CoreController31(string value, string text, string text2)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal string GetKernel()
	{
		return GetText() + "@" + GetText2() + "/" + GetText3();
	}
}
