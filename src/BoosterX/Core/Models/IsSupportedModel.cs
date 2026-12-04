namespace BoosterX.Core;

public sealed class IsSupportedModel
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	private string _text5 = string.Empty;

	private string _text6 = string.Empty;

	private string _text7 = string.Empty;

	private string _text8 = string.Empty;

	private NotSupportedVendorMode _notSupportedVendorMode;

	public bool IsSupported { get; set; }

	public string Reason { get; set; } = string.Empty;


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

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	public string GetText6()
	{
		return _text6;
	}

	public void SetText5(string value)
	{
		_text6 = value;
	}

	public string GetText7()
	{
		return _text7;
	}

	public void SetText6(string value)
	{
		_text7 = value;
	}

	public string GetText8()
	{
		return _text8;
	}

	public void SetText7(string value)
	{
		_text8 = value;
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
