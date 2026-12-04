namespace BoosterX.Core;

internal sealed class CustomAbsolutePathManager22 : AbsolutePathManager2
{
	private string _text2;

	public string GetText2()
	{
		return _text2;
	}

	public void SetText(string value)
	{
		_text2 = value;
	}

	protected internal override string GetText()
	{
		return GetText2() ?? base.GetText();
	}
}
