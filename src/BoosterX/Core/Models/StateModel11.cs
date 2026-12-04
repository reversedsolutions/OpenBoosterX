using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StateModel11
{
	private PboModeMode _pboModeMode = PboModeMode.CoAllCoreMargin;

	private string _text = string.Empty;

	private ZeroMode _zeroMode;

	private int? _nullable;

	private int? _nullable2;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private ScewinCurrentSelectionMode _scewinCurrentSelectionMode;

	private ModerateMode _moderateMode;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	private string _text4 = string.Empty;

	private MissingMode _missingMode;

	private MissingMode _missingMode2;

	private string _text5 = string.Empty;

	private string _text6 = string.Empty;

	private string _text7 = string.Empty;

	private string _text8 = string.Empty;

	public MissingMode State { get; set; }

	public PboModeMode GetPboModeMode()
	{
		return _pboModeMode;
	}

	public void SetPboModeMode(PboModeMode pboModeMode)
	{
		_pboModeMode = pboModeMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public ZeroMode GetZeroMode()
	{
		return _zeroMode;
	}

	public void SetZeroMode(ZeroMode zeroMode)
	{
		_zeroMode = zeroMode;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt322(int? value)
	{
		_nullable2 = value;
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

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public MissingMode GetMissingMode()
	{
		return _missingMode;
	}

	public void SetMissingMode(MissingMode missingMode)
	{
		_missingMode = missingMode;
	}

	public MissingMode GetMissingMode2()
	{
		return _missingMode2;
	}

	public void SetMissingMode2(MissingMode missingMode)
	{
		_missingMode2 = missingMode;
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
}
