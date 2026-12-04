using System;
using System.Collections.Generic;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class CpuNameModel
{
	private int _number;

	private string _text;

	private int? _nullable;

	private int? _nullable2;

	private int? _nullable3;

	private int? _nullable4;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool _flag5;

	private CSummitCPUMode _cSummitCPUMode;

	private RsmuG1Mode _rsmuG1Mode;

	private bool _flag6;

	private bool _flag7;

	private MatisseMode _matisseMode;

	private Am4V2Mode _am4V2Mode;

	private int? _nullable5;

	private string _text2;

	private BoosterX.Modules.Common.Utils.Hardware.UInt32Manager _uInt32Manager = new BoosterX.Modules.Common.Utils.Hardware.UInt32Manager();

	private IReadOnlyList<StateModel7> _items = Array.Empty<StateModel7>();

	private ReasonModel14 _reasonModel14 = ReasonModel14.Create("AmdPboHandshakeNotEvaluated", MatisseMode.Unknown);

	private BoosterX.Core.UInt32Manager _uInt32Manager2;

	public string CpuName { get; set; }

	public NotAmdMode State { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt323(int? value)
	{
		_nullable3 = value;
	}

	public int? GetNullable4()
	{
		return _nullable4;
	}

	public void SetInt324(int? value)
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

	public MatisseMode GetMatisseMode()
	{
		return _matisseMode;
	}

	public void SetMatisseMode(MatisseMode matisseMode)
	{
		_matisseMode = matisseMode;
	}

	public Am4V2Mode GetAm4V2Mode()
	{
		return _am4V2Mode;
	}

	public void SetAm4V2Mode(Am4V2Mode am4V2Mode)
	{
		_am4V2Mode = am4V2Mode;
	}

	public int? GetNullable5()
	{
		return _nullable5;
	}

	public void SetInt325(int? value)
	{
		_nullable5 = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public BoosterX.Modules.Common.Utils.Hardware.UInt32Manager GetUInt32Manager()
	{
		return _uInt32Manager;
	}

	public void SetUInt32Manager(BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager)
	{
		_uInt32Manager = uInt32Manager;
	}

	public IReadOnlyList<StateModel7> GetReadOnlyList()
	{
		return _items;
	}

	public void SetStateModel7(IReadOnlyList<StateModel7> items)
	{
		_items = items;
	}

	public ReasonModel14 GetReasonModel14()
	{
		return _reasonModel14;
	}

	public void SetReasonModel14(ReasonModel14 reasonModel14)
	{
		_reasonModel14 = reasonModel14;
	}

	public BoosterX.Core.UInt32Manager GetUInt32Manager2()
	{
		return _uInt32Manager2;
	}

	public void SetUInt32Manager2(BoosterX.Core.UInt32Manager uInt32Manager)
	{
		_uInt32Manager2 = uInt32Manager;
	}

	internal CSummitCPUMode GetCSummitCPUMode2()
	{
		if (GetCSummitCPUMode() == CSummitCPUMode.Unknown)
		{
			return CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(GetMatisseMode());
		}
		return GetCSummitCPUMode();
	}

	internal string GetText3()
	{
		return string.Format("cpu={0}; class={1}; protocol={2}; platform_supported={3}; ", CpuName ?? "-", GetCSummitCPUMode(), GetRsmuG1Mode(), GetFlag7()) + string.Format("smu=0x{0:X8}; db={1}; snapshot={2}", GetUInt32Manager()?.GetNullable6(), "1.3.0", "20260918_ryzen-master-contract-db/bundle_v1.3.0");
	}
}
