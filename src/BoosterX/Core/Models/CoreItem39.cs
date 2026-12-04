namespace BoosterX.Core;

internal sealed class CoreItem39
{
	private readonly bool _flag;

	private readonly string _text;

	private readonly string _text2;

	internal CoreItem39(bool enabled, string text, string text2)
	{
		_flag = enabled;
		_text = text;
		_text2 = text2;
	}

	internal bool GetFlag()
	{
		return _flag;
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
