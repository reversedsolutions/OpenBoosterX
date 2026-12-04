namespace BoosterX.Core;

internal sealed class CoreController27
{
	private readonly bool _flag;

	private readonly string _text;

	private readonly string _text2;

	private CoreController27(bool enabled, string text, string text2)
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

	internal static CoreController27 GetInstance()
	{
		return new CoreController27(enabled: true, null, null);
	}

	internal static CoreController27 Create(string value, string text)
	{
		return new CoreController27(enabled: false, value, text);
	}
}
