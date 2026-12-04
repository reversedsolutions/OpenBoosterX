using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class KindModel11
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	private SettingsOption _settingsOption;

	private string _text5 = string.Empty;

	private string _text6 = string.Empty;

	private string _text7 = string.Empty;

	private string _text8 = string.Empty;

	private string _text9 = string.Empty;

	private string _text10 = string.Empty;

	private string _text11 = string.Empty;

	private string _text12 = string.Empty;

	private string _text13 = string.Empty;

	private string _text14 = string.Empty;

	private string _text15 = string.Empty;

	private int _number;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private bool _flag6;

	private bool _flag7;

	private bool _flag8;

	private IsDisabledModel _isDisabledModel;

	private string _text16 = string.Empty;

	private List<IsDisabledModel> _items = new List<IsDisabledModel>();

	public ShellVerbMode Kind { get; set; }

	public string Title { get; set; } = string.Empty;


	public bool IsEnabled { get; set; } = true;


	public bool CanToggle { get; set; }

	public bool CanRestore { get; set; }

	public bool ShowsSubmenuIndicator { get; set; }

	public bool IsCommandBar { get; set; }

	public string ShortcutText { get; set; } = string.Empty;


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

	public SettingsOption GetSettingsOption()
	{
		return _settingsOption;
	}

	public void SetSettingsOption(SettingsOption settingsOption)
	{
		_settingsOption = settingsOption;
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

	public string GetText9()
	{
		return _text9;
	}

	public void SetText8(string value)
	{
		_text9 = value;
	}

	public string GetText10()
	{
		return _text10;
	}

	public void SetText9(string value)
	{
		_text10 = value;
	}

	public string GetText11()
	{
		return _text11;
	}

	public void SetText10(string value)
	{
		_text11 = value;
	}

	public string GetText12()
	{
		return _text12;
	}

	public void SetText11(string value)
	{
		_text12 = value;
	}

	public string GetText13()
	{
		return _text13;
	}

	public void SetText12(string value)
	{
		_text13 = value;
	}

	public string GetText14()
	{
		return _text14;
	}

	public void SetText13(string value)
	{
		_text14 = value;
	}

	public string GetText15()
	{
		return _text15;
	}

	public void SetText14(string value)
	{
		_text15 = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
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

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public bool GetFlag6()
	{
		return _flag6;
	}

	public void SetFlag5(bool enabled)
	{
		_flag6 = enabled;
	}

	public bool GetFlag7()
	{
		return _flag7;
	}

	public void SetFlag6(bool enabled)
	{
		_flag7 = enabled;
	}

	public bool GetFlag8()
	{
		return _flag8;
	}

	public void SetFlag7(bool enabled)
	{
		_flag8 = enabled;
	}

	public IsDisabledModel GetIsDisabledModel()
	{
		return _isDisabledModel;
	}

	public void SetIsDisabledModel(IsDisabledModel isDisabledModel)
	{
		_isDisabledModel = isDisabledModel;
	}

	public string GetText16()
	{
		return _text16;
	}

	public void SetText15(string value)
	{
		_text16 = value;
	}

	public List<IsDisabledModel> GetList()
	{
		return _items;
	}

	public void SetList(List<IsDisabledModel> items)
	{
		_items = items;
	}
}
