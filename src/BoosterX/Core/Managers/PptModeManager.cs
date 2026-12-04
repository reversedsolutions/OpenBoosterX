namespace BoosterX.Core;

internal sealed class PptModeManager
{
	private string _text;

	private PptMode _pptMode;

	private CSummitCPUMode _cSummitCPUMode;

	private RsmuG1Mode _rsmuG1Mode;

	private RsmuMode _rsmuMode;

	private uint? _nullable;

	private uint? _nullable2;

	private uint? _nullable3;

	private HardwareSensorOption _hardwareSensorOption;

	private string _text2;

	private string _text3;

	private SourceModel5 _sourceModel5;

	private StateKind _stateKind;

	private UInt32Manager2 _uInt32Manager2;

	private HardwareSensorOption2 _hardwareSensorOption2;

	private CSummitCPUModeManager3 _cSummitCPUModeManager3;

	private bool _flag;

	private string _text4;

	private string _text5;

	private bool _flag2;

	private bool _flag3;

	private string _text6;

	private string _text7;

	private string _text8;

	private int? _nullable4;

	private int? _nullable5;

	private bool _flag4;

	private bool _flag5;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public PptMode GetPptMode()
	{
		return _pptMode;
	}

	public void SetPptMode(PptMode pptMode)
	{
		_pptMode = pptMode;
	}

	public CSummitCPUMode GetCSummitCPUMode()
	{
		return _cSummitCPUMode;
	}

	public void SetCSummitCPUMode(CSummitCPUMode cSummitCPUMode)
	{
		_cSummitCPUMode = cSummitCPUMode;
	}

	public RsmuG1Mode GetRsmuG1Mode()
	{
		return _rsmuG1Mode;
	}

	public void SetRsmuG1Mode(RsmuG1Mode rsmuG1Mode)
	{
		_rsmuG1Mode = rsmuG1Mode;
	}

	public RsmuMode GetRsmuMode()
	{
		return _rsmuMode;
	}

	public void SetRsmuMode(RsmuMode rsmuMode)
	{
		_rsmuMode = rsmuMode;
	}

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public uint? GetNullable2()
	{
		return _nullable2;
	}

	public void SetUInt322(uint? value)
	{
		_nullable2 = value;
	}

	public uint? GetNullable3()
	{
		return _nullable3;
	}

	public void SetUInt323(uint? value)
	{
		_nullable3 = value;
	}

	public HardwareSensorOption GetHardwareSensorOption()
	{
		return _hardwareSensorOption;
	}

	public void SetHardwareSensorOption(HardwareSensorOption hardwareSensorOption)
	{
		_hardwareSensorOption = hardwareSensorOption;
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

	public SourceModel5 GetSourceModel5()
	{
		return _sourceModel5;
	}

	public void SetSourceModel5(SourceModel5 sourceModel5)
	{
		_sourceModel5 = sourceModel5;
	}

	public StateKind GetStateKind()
	{
		return _stateKind;
	}

	public void SetStateKind(StateKind stateKind)
	{
		_stateKind = stateKind;
	}

	public UInt32Manager2 GetUInt32Manager2()
	{
		return _uInt32Manager2;
	}

	public void SetUInt32Manager2(UInt32Manager2 uInt32Manager2)
	{
		_uInt32Manager2 = uInt32Manager2;
	}

	public HardwareSensorOption2 GetHardwareSensorOption2()
	{
		return _hardwareSensorOption2;
	}

	public void SetHardwareSensorOption2(HardwareSensorOption2 hardwareSensorOption2)
	{
		_hardwareSensorOption2 = hardwareSensorOption2;
	}

	public CSummitCPUModeManager3 GetCSummitCPUModeManager3()
	{
		return _cSummitCPUModeManager3;
	}

	public void SetCSummitCPUModeManager3(CSummitCPUModeManager3 cSummitCPUModeManager3)
	{
		_cSummitCPUModeManager3 = cSummitCPUModeManager3;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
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

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt32(int? value)
	{
		_nullable4 = value;
	}

	public int? GetNullable5()
	{
		return _nullable5;
	}

	public void SetInt322(int? value)
	{
		_nullable5 = value;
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

	internal bool Validate()
	{
		return !GetNullable().HasValue;
	}

	internal string GetText9()
	{
		return $"{GetCSummitCPUMode()}:{GetPptMode()}";
	}
}
