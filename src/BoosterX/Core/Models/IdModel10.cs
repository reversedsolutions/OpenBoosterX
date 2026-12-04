using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal sealed class IdModel10
{
	private PptMode _pptMode;

	private AmdPboControl _amdPboControl;

	private Am4V2Mode _am4V2Mode;

	private CSummitCPUMode _cSummitCPUMode;

	private int? _nullable;

	private int? _nullable2;

	private int? _nullable3;

	private int? _nullable4;

	private uint? _nullable5;

	private string _text;

	private bool _flag;

	private bool _flag2;

	private string _text2;

	private string _text3;

	private string _text4;

	private int _number = 1;

	private uint? _nullable6;

	private string _text5;

	private string _text6;

	private string _text7;

	private bool _flag3;

	private bool _flag4 = true;

	public string Id { get; set; }

	public PptMode GetPptMode()
	{
		return _pptMode;
	}

	public void SetPptMode(PptMode pptMode)
	{
		_pptMode = pptMode;
	}

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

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

	public uint? GetNullable5()
	{
		return _nullable5;
	}

	public void SetUInt32(uint? value)
	{
		_nullable5 = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public uint? GetNullable6()
	{
		return _nullable6;
	}

	public void SetUInt322(uint? value)
	{
		_nullable6 = value;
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

	internal bool Validate()
	{
		return GetText4() == "owner-reviewed-20260917-v1";
	}

	internal bool IsValidCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		if (cpuNameModel != null && cpuNameModel.GetCSummitCPUMode2() == GetCSummitCPUMode() && (!GetNullable().HasValue || cpuNameModel.GetNullable() == GetNullable()) && (!GetNullable2().HasValue || cpuNameModel.GetNullable2() == GetNullable2()) && (!GetNullable4().HasValue || cpuNameModel.GetNullable4() == GetNullable4()))
		{
			if (GetNullable5().HasValue)
			{
				return cpuNameModel.GetUInt32Manager()?.GetNullable6() == GetNullable5();
			}
			return true;
		}
		return false;
	}

	internal bool IsValidCpuNameModel2(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		if (Validate() && GetNumber() == 1 && GetFlag3() && IsValidCpuNameModel(cpuNameModel) && AmdPmTableOffsetsHelper.IsValidIdModel10(this) && cpuNameModel.GetNullable3() == GetNullable3() && GetNullable3().GetValueOrDefault() == 2 && GetNullable().GetValueOrDefault() == 25 && GetNullable2().GetValueOrDefault() == 97)
		{
			int? nullable = GetNullable4();
			if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && GetNullable5() == 72614912 && cpuNameModel.GetFlag5() && AmdPmTableOffsetsHelper.Matches(cpuNameModel.CpuName))
			{
				string text = GetText7();
				if (text != null && text.Length == 64 && AmdPboControlHandler._amdPboControlHandler.TryGetValuePptMode(GetPptMode(), out var amdPboControl) && amdPboControl == GetAmdPboControl() && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueMatisseMode(cpuNameModel.GetMatisseMode(), GetAmdPboControl(), out var stateModel) && stateModel.GetRsmuMode() == RsmuMode.Rsmu && stateModel.GetNullable() == GetNullable6())
				{
					if (GetText5() != null)
					{
						if (input1 != null && input1.GetFlag())
						{
							return AmdPmTableOffsetsHelper.FormatText(input1) == GetText5();
						}
						return false;
					}
					return true;
				}
			}
		}
		return false;
	}
}
