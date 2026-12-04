namespace BoosterX.Core;

internal sealed class RegisteredModeManager
{
	private RegisteredMode _registeredMode;

	private string _text;

	private string _text2;

	public RegisteredMode GetRegisteredMode()
	{
		return _registeredMode;
	}

	public void SetRegisteredMode(RegisteredMode registeredMode)
	{
		_registeredMode = registeredMode;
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

	internal bool Validate()
	{
		RegisteredMode registeredMode = GetRegisteredMode();
		if ((uint)registeredMode <= 3u)
		{
			return true;
		}
		return false;
	}

	internal bool Validate2()
	{
		RegisteredMode registeredMode = GetRegisteredMode();
		if ((uint)registeredMode <= 1u)
		{
			return true;
		}
		return false;
	}
}
