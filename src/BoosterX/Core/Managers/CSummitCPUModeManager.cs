using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class CSummitCPUModeManager
{
	private CSummitCPUMode? _cSummitCPUMode;

	private SourceModel5 _sourceModel5;

	private AmdPboControl _amdPboControl;

	private PptMode _pptMode;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private bool _flag6;

	private bool _flag7;

	private bool _flag8;

	private bool _flag9;

	private bool _flag10;

	private bool _flag11;

	private string _text;

	private string _text2;

	private RsmuMode _rsmuMode;

	private uint? _nullable2;

	private string _text3;

	private string _text4;

	private StateKind _stateKind;

	private string _text5;

	public CSummitCPUMode? GetNullable()
	{
		return _cSummitCPUMode;
	}

	public void SetCSummitCPUMode(CSummitCPUMode? cSummitCPUMode)
	{
		_cSummitCPUMode = cSummitCPUMode;
	}

	public SourceModel5 GetSourceModel5()
	{
		return _sourceModel5;
	}

	public void SetSourceModel5(SourceModel5 sourceModel5)
	{
		_sourceModel5 = sourceModel5;
	}

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public PptMode GetPptMode()
	{
		return _pptMode;
	}

	public void SetPptMode(PptMode pptMode)
	{
		_pptMode = pptMode;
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

	public bool GetFlag9()
	{
		return _flag9;
	}

	public void SetFlag8(bool enabled)
	{
		_flag9 = enabled;
	}

	public bool GetFlag10()
	{
		return _flag10;
	}

	public void SetFlag9(bool enabled)
	{
		_flag10 = enabled;
	}

	public bool GetFlag11()
	{
		return _flag11;
	}

	public void SetFlag10(bool enabled)
	{
		_flag11 = enabled;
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

	public RsmuMode GetRsmuMode()
	{
		return _rsmuMode;
	}

	public void SetRsmuMode(RsmuMode rsmuMode)
	{
		_rsmuMode = rsmuMode;
	}

	public uint? GetNullable2()
	{
		return _nullable2;
	}

	public void SetUInt32(uint? value)
	{
		_nullable2 = value;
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

	public StateKind GetStateKind()
	{
		return _stateKind;
	}

	public void SetStateKind(StateKind stateKind)
	{
		_stateKind = stateKind;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	internal string GetText6()
	{
		return $"protocol={GetFlag()}; source={GetFlag11()}; telemetry={GetFlag5()}; " + $"hardware={GetFlag2()}; representative={GetFlag3()}; " + $"transfer={GetFlag4()}; product={GetFlag6()}";
	}
}
