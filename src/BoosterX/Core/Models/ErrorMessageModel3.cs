namespace BoosterX.Core;

public sealed class ErrorMessageModel3
{
	private bool _flag;

	private int? _nullable;

	private bool? _nullable2;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	private string _text5 = string.Empty;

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

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableBoolean(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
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

	public NotSupportedVendorMode GetNotSupportedVendorMode()
	{
		return _notSupportedVendorMode;
	}

	public void SetNotSupportedVendorMode(NotSupportedVendorMode notSupportedVendorMode)
	{
		_notSupportedVendorMode = notSupportedVendorMode;
	}
}
