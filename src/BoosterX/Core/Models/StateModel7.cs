using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StateModel7
{
	private Am4V2Mode _am4V2Mode;

	private CSummitCPUMode _cSummitCPUMode;

	private RsmuG1Mode _rsmuG1Mode;

	private PptMode _pptMode;

	private string _text;

	private AmdPboControl _amdPboControl;

	private RsmuMode _rsmuMode;

	private uint? _nullable;

	private RsmuMode _rsmuMode2;

	private uint? _nullable2;

	private uint? _nullable3;

	private HardwareSensorResult _hardwareSensorResult;

	private HardwareSensorOption _hardwareSensorOption;

	private string _text2;

	private MinimumModel _minimumModel;

	private DeclaredMode _declaredMode;

	private uint? _nullable4;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private string _text3;

	private bool _flag6;

	private bool _flag7;

	private bool _flag8;

	private bool _flag9;

	private HardwareSensorResult2 _hardwareSensorResult2;

	private string _text4;

	private string _text5;

	private string _text6;

	private string _text7;

	private StateKind _stateKind;

	private UInt32Manager2 _uInt32Manager2;

	private HardwareSensorOption2 _hardwareSensorOption2;

	private IReadOnlyList<CSummitCPUMode> _items = Array.Empty<CSummitCPUMode>();

	private IReadOnlyList<string> _readOnlyList2 = Array.Empty<string>();

	private IReadOnlyList<string> _readOnlyList3 = Array.Empty<string>();

	private string _text8;

	private bool _flag10;

	private bool _flag11;

	private string _text9;

	public State15 State { get; set; }

	public Am4V2Mode GetAm4V2Mode()
	{
		return _am4V2Mode;
	}

	public void SetAm4V2Mode(Am4V2Mode am4V2Mode)
	{
		_am4V2Mode = am4V2Mode;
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

	public PptMode GetPptMode()
	{
		return _pptMode;
	}

	public void SetPptMode(PptMode pptMode)
	{
		_pptMode = pptMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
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

	public RsmuMode GetRsmuMode2()
	{
		return _rsmuMode2;
	}

	public void SetRsmuMode2(RsmuMode rsmuMode)
	{
		_rsmuMode2 = rsmuMode;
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

	public HardwareSensorResult GetHardwareSensorResult()
	{
		return _hardwareSensorResult;
	}

	public void SetHardwareSensorResult(HardwareSensorResult hardwareSensorResult)
	{
		_hardwareSensorResult = hardwareSensorResult;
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

	public MinimumModel GetMinimumModel()
	{
		return _minimumModel;
	}

	public void SetMinimumModel(MinimumModel minimumModel)
	{
		_minimumModel = minimumModel;
	}

	public DeclaredMode GetDeclaredMode()
	{
		return _declaredMode;
	}

	public void SetDeclaredMode(DeclaredMode declaredMode)
	{
		_declaredMode = declaredMode;
	}

	public uint? GetNullable4()
	{
		return _nullable4;
	}

	public void SetUInt324(uint? value)
	{
		_nullable4 = value;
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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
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

	public HardwareSensorResult2 GetHardwareSensorResult2()
	{
		return _hardwareSensorResult2;
	}

	public void SetHardwareSensorResult2(HardwareSensorResult2 hardwareSensorResult2)
	{
		_hardwareSensorResult2 = hardwareSensorResult2;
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

	public IReadOnlyList<CSummitCPUMode> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCSummitCPUMode2(IReadOnlyList<CSummitCPUMode> items)
	{
		_items = items;
	}

	public IReadOnlyList<string> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_readOnlyList2 = items;
	}

	public IReadOnlyList<string> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetString2(IReadOnlyList<string> items)
	{
		_readOnlyList3 = items;
	}

	public string GetText8()
	{
		return _text8;
	}

	public void SetText7(string value)
	{
		_text8 = value;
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
		if (State == (State15)0 && GetFlag7())
		{
			return GetNullable().HasValue;
		}
		return false;
	}
}
