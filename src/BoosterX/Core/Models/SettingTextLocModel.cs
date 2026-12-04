using BoosterX.UI;

namespace BoosterX.Core;

public sealed class SettingTextLocModel
{
	private uint _uInt32;

	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private string _text5;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	public string SettingTextLoc => LocalizationService.GetString(GetText());

	public string SettingTextDescLoc => LocalizationService.GetString(GetText() + "Desc");

	public object Value { get; set; }

	public NotAssigedMode State { get; set; }

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetUInt32(uint value)
	{
		_uInt32 = value;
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

	public override string ToString()
	{
		return $"{State}; 0x{GetUInt32():X8}; {GetText()}; {GetText2()}; {GetText3()};";
	}

	public string GetText6()
	{
		return $"(ID: {GetUInt32()}) {GetText()} = {GetText2()}";
	}
}
