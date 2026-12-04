using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ReasonModel14
{
	private string _text;

	private CSummitCPUMode _cSummitCPUMode;

	private RsmuG1Mode _rsmuG1Mode;

	private MatisseMode _matisseMode;

	private ReasonKind _reasonKind;

	private bool _flag;

	private bool _flag2;

	private uint? _nullable;

	private uint? _nullable2;

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StateModelHelper.SubEntry _subEntry;

	private uint? _nullable3;

	private uint? _nullable4;

	private bool _flag3;

	private bool _flag4;

	private string _text2;

	private int? _nullable5;

	private bool _flag5;

	private int? _nullable6;

	private int? _nullable7;

	private bool _flag6;

	private bool _flag7;

	private uint? _nullable8;

	private bool _flag8;

	private float? _nullable9;

	private string _text3 = "1.3.0";

	private string _text4 = "20260918_ryzen-master-contract-db/bundle_v1.3.0";

	private string _text5 = "boosterx-amd-protocol-registry-v1";

	private DateTime _dateTime = DateTime.UtcNow;

	private IReadOnlyList<StepModel> _items = Array.Empty<StepModel>();

	public NotEvaluatedMode Status { get; set; }

	public string Reason { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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

	public MatisseMode GetMatisseMode()
	{
		return _matisseMode;
	}

	public void SetMatisseMode(MatisseMode matisseMode)
	{
		_matisseMode = matisseMode;
	}

	public ReasonKind GetReasonKind()
	{
		return _reasonKind;
	}

	public void SetReasonKind(ReasonKind reasonKind)
	{
		_reasonKind = reasonKind;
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

	public BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StateModelHelper.SubEntry GetSubEntry()
	{
		return _subEntry;
	}

	public void SetSubEntry(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StateModelHelper.SubEntry subEntry)
	{
		_subEntry = subEntry;
	}

	public uint? GetNullable3()
	{
		return _nullable3;
	}

	public void SetUInt323(uint? value)
	{
		_nullable3 = value;
	}

	public uint? GetNullable4()
	{
		return _nullable4;
	}

	public void SetUInt324(uint? value)
	{
		_nullable4 = value;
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

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public int? GetNullable5()
	{
		return _nullable5;
	}

	public void SetInt32(int? value)
	{
		_nullable5 = value;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlag4(bool enabled)
	{
		_flag5 = enabled;
	}

	public int? GetNullable6()
	{
		return _nullable6;
	}

	public void SetInt322(int? value)
	{
		_nullable6 = value;
	}

	public int? GetNullable7()
	{
		return _nullable7;
	}

	public void SetInt323(int? value)
	{
		_nullable7 = value;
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

	public uint? GetNullable8()
	{
		return _nullable8;
	}

	public void SetUInt325(uint? value)
	{
		_nullable8 = value;
	}

	public bool GetFlag8()
	{
		return _flag8;
	}

	public void SetFlag7(bool enabled)
	{
		_flag8 = enabled;
	}

	public float? GetNullable9()
	{
		return _nullable9;
	}

	public void SetSingle(float? value)
	{
		_nullable9 = value;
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

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	public void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	public IReadOnlyList<StepModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetStepModel(IReadOnlyList<StepModel> items)
	{
		_items = items;
	}

	public bool Validate()
	{
		return Status == NotEvaluatedMode.Passed;
	}

	internal string GetText6()
	{
		string[] obj = new string[11]
		{
			string.Format("handshake={0}; reason={1}; cpu_class={2}; protocol={3}; ", Status, GetText() ?? "-", GetCSummitCPUMode(), GetRsmuG1Mode()),
			string.Format("platform_supported={0}; smu=0x{1:X8}; capability={2}; ", GetFlag2(), GetNullable(), GetNullable2().HasValue ? $"0x{GetNullable2().Value:X8}" : "-"),
			"pmtv=",
			GetNullable3().HasValue ? $"0x{GetNullable3().Value:X8}" : "-",
			"; pmtv_size=",
			GetNullable4().HasValue ? $"0x{GetNullable4().Value:X}" : "-",
			"; ",
			$"pmtv_schema_known={GetFlag3()}; pmtv_proven={GetFlag4()}; ",
			null,
			null,
			null
		};
		object[] obj2 = new object[4]
		{
			GetText2() ?? "-",
			GetFlag5(),
			null,
			null
		};
		int? nullable = GetNullable6();
		object obj3;
		if (nullable.HasValue)
		{
			obj3 = nullable.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_01b0;
			}
		}
		obj3 = "-";
		goto IL_01b0;
		IL_01de:
		object obj4;
		obj2[3] = obj4;
		obj[8] = string.Format("aod={0}; aod_ranges={1}; cores={2}; ccds={3}; ", obj2);
		obj[9] = $"topology_complete={GetFlag6()}; boost_ceiling_readable={GetFlag7()}; ";
		uint? nullable2 = GetNullable8();
		object obj5;
		if (nullable2.HasValue)
		{
			obj5 = nullable2.GetValueOrDefault().ToString();
			if (obj5 != null)
			{
				goto IL_023c;
			}
		}
		obj5 = "-";
		goto IL_023c;
		IL_023c:
		obj[10] = $"boost_ceiling_mhz={obj5}; scalar_readable={GetFlag8()}; db={GetText3()}";
		return string.Concat(obj);
		IL_01b0:
		obj2[2] = obj3;
		nullable = GetNullable7();
		if (nullable.HasValue)
		{
			obj4 = nullable.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_01de;
			}
		}
		obj4 = "-";
		goto IL_01de;
	}

	internal static ReasonModel14 Create(string value, MatisseMode matisseMode)
	{
		ReasonModel14 reasonModel = new ReasonModel14();
		reasonModel.Status = NotEvaluatedMode.NotEvaluated;
		reasonModel.SetText(value);
		reasonModel.SetMatisseMode(matisseMode);
		return reasonModel;
	}
}
