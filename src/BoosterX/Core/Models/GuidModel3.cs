using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class GuidModel3
{
	private PboModeMode _pboModeMode;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private long? _nullable;

	private string _text4 = string.Empty;

	private ScewinCurrentSelectionMode _scewinCurrentSelectionMode;

	private ModerateMode _moderateMode;

	private string _text5 = string.Empty;

	private bool _flag;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	private string _text6 = string.Empty;

	private DisabledMode2 _disabledMode2;

	private ZeroMode _zeroMode;

	private string _text7 = string.Empty;

	private string _text8 = string.Empty;

	private string _text9 = string.Empty;

	public MissingMode State { get; set; }

	public string Guid { get; set; } = string.Empty;


	public string Width { get; set; } = string.Empty;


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

	public long? GetNullable()
	{
		return _nullable;
	}

	public void SetInt64(long? value)
	{
		_nullable = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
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

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public string GetText6()
	{
		return _text6;
	}

	public void SetText5(string value)
	{
		_text6 = value;
	}

	public DisabledMode2 GetDisabledMode2()
	{
		return _disabledMode2;
	}

	public void SetDisabledMode2(DisabledMode2 disabledMode2)
	{
		_disabledMode2 = disabledMode2;
	}

	public ZeroMode GetZeroMode()
	{
		return _zeroMode;
	}

	public void SetZeroMode(ZeroMode zeroMode)
	{
		_zeroMode = zeroMode;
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

	public string GetText9()
	{
		return _text9;
	}

	public void SetText8(string value)
	{
		_text9 = value;
	}

	internal bool Validate()
	{
		MissingMode state = State;
		bool flag = (((uint)(state - 3) <= 4u || (uint)(state - 10) <= 2u) ? true : false);
		bool result;
		if (result = flag)
		{
			ScewinCurrentSelectionMode scewinCurrentSelectionMode = GetScewinCurrentSelectionMode();
			bool flag2 = ((scewinCurrentSelectionMode == ScewinCurrentSelectionMode.ScewinCurrentSelection || (uint)(scewinCurrentSelectionMode - 5) <= 1u) ? true : false);
			result = flag2;
		}
		return result;
	}
}
