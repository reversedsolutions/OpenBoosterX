namespace BoosterX.Core;

public sealed class USModeManager
{
	private USMode _uSMode;

	private ivMode _ivMode;

	private string _text;

	private string _text2;

	private string _text3;

	public USModeManager(USMode uSMode, ivMode ivMode, bool flag2)
	{
		SetUSMode(uSMode);
		SetivMode(ivMode);
		SetText(uSMode.ToString());
		SetTextString(ivMode.ToString());
		if (flag2)
		{
			SetText2("market=" + GetText() + "&languages=" + GetText2() + "-" + GetText() + "," + GetText2() + ",neutral");
		}
		else
		{
			SetText2("market=" + GetText() + "&languages=" + GetText2() + "-" + GetText() + "," + GetText2());
		}
	}

	public USMode GetUSMode()
	{
		return _uSMode;
	}

	private void SetUSMode(USMode uSMode)
	{
		_uSMode = uSMode;
	}

	public ivMode GetivMode()
	{
		return _ivMode;
	}

	private void SetivMode(ivMode ivMode)
	{
		_ivMode = ivMode;
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	private void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	private void SetText2(string value)
	{
		_text3 = value;
	}
}
