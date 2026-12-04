namespace BoosterX.Core;

public sealed class CoreController26
{
	private string _text;

	private string _text2;

	public CoreController26(string value)
	{
		SetText(value);
		SetTextString(value);
	}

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
}
