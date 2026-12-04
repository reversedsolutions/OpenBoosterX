namespace BoosterX.Core;

public sealed class ErrorMessageModel
{
	private bool _flag;

	private SettingsModel4 _settingsModel4;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private int? _nullable;

	private NotSupportedVendorMode _notSupportedVendorMode;

	public string ErrorMessage { get; set; } = string.Empty;


	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public SettingsModel4 GetSettingsModel4()
	{
		return _settingsModel4;
	}

	public void SetSettingsModel4(SettingsModel4 settingsModel4)
	{
		_settingsModel4 = settingsModel4;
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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public NotSupportedVendorMode GetNotSupportedVendorMode()
	{
		return _notSupportedVendorMode;
	}

	public void SetNotSupportedVendorMode(NotSupportedVendorMode notSupportedVendorMode)
	{
		_notSupportedVendorMode = notSupportedVendorMode;
	}
}
