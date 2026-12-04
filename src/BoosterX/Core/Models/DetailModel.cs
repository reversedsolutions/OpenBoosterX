namespace BoosterX.Core;

internal sealed class DetailModel
{
	private string _text = string.Empty;

	private PboModeMode _pboModeMode;

	private string _text2 = string.Empty;

	public string Detail { get; set; } = string.Empty;


	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public PboModeMode GetPboModeMode()
	{
		return _pboModeMode;
	}

	public void SetPboModeMode(PboModeMode pboModeMode)
	{
		_pboModeMode = pboModeMode;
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
