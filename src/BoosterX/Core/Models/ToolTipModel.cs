using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class ToolTipModel
{
	private AmdPboControl _amdPboControl;

	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private string _text5;

	private string _text6;

	private string _text7;

	private string _text8;

	private double? _nullable;

	private string _text9;

	private string _text10;

	private string _text11;

	private int? _nullable2;

	private string _text12;

	private string _text13;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	public string Name { get; set; }

	public string Status { get; set; }

	public string ToolTip { get; set; }

	public bool IsEnabled { get; set; }

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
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

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetDouble(double? value)
	{
		_nullable = value;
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

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt32(int? value)
	{
		_nullable2 = value;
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
}
