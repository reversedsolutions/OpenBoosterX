using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindModel8
{
	private string _text;

	private string _text2;

	private string _text3;

	private PboModeMode _pboModeMode;

	private string _text4 = string.Empty;

	private string _text5 = string.Empty;

	private string _text6 = string.Empty;

	private string _text7 = string.Empty;

	private string _text8 = string.Empty;

	private ScewinCurrentSelectionMode _scewinCurrentSelectionMode;

	private ModerateMode _moderateMode;

	public EnumMode2 Kind { get; set; }

	public string Guid { get; set; } = string.Empty;


	public string Width { get; set; } = string.Empty;


	public MissingMode State { get; set; }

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

	public PboModeMode GetPboModeMode()
	{
		return _pboModeMode;
	}

	public void SetPboModeMode(PboModeMode pboModeMode)
	{
		_pboModeMode = pboModeMode;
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

	public ScewinCurrentSelectionMode GetScewinCurrentSelectionMode()
	{
		return _scewinCurrentSelectionMode;
	}

	public void SetScewinCurrentSelectionMode(ScewinCurrentSelectionMode scewinCurrentSelectionMode)
	{
		_scewinCurrentSelectionMode = scewinCurrentSelectionMode;
	}

	public ModerateMode GetModerateMode()
	{
		return _moderateMode;
	}

	public void SetModerateMode(ModerateMode moderateMode)
	{
		_moderateMode = moderateMode;
	}
}
