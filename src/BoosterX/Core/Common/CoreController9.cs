namespace BoosterX.Core;

internal sealed class CoreController9
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private bool _flag;

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal void SetTextString(string value)
	{
		_text2 = value;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
