namespace BoosterX.Core;

internal sealed class UnknownFirmwareOrRuntimeStateModeManager
{
	private bool _flag;

	private UnknownFirmwareOrRuntimeStateMode _unknownFirmwareOrRuntimeStateMode;

	private string _text;

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public UnknownFirmwareOrRuntimeStateMode GetUnknownFirmwareOrRuntimeStateMode()
	{
		return _unknownFirmwareOrRuntimeStateMode;
	}

	public void SetUnknownFirmwareOrRuntimeStateMode(UnknownFirmwareOrRuntimeStateMode input)
	{
		_unknownFirmwareOrRuntimeStateMode = input;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	internal bool Validate()
	{
		if (GetFlag())
		{
			return GetUnknownFirmwareOrRuntimeStateMode() == UnknownFirmwareOrRuntimeStateMode.ReviewedRuntimeVerifier;
		}
		return false;
	}
}
