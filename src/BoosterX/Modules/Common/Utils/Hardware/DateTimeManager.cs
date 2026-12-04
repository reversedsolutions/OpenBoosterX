using System;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class DateTimeManager
{
	private string _text;

	private DateTime _dateTime;

	private int _number;

	private int _number2;

	private int _number3;

	private uint _uInt32;

	private MatisseMode _matisseMode;

	private Am4V2Mode _am4V2Mode;

	private Zen3Mode _zen3Mode;

	private MarginKind _marginKind;

	private Mp1Mode _mp1Mode;

	private uint _uInt322;

	private CSummitCPUMode? _cSummitCPUMode;

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel _cpuNameModel;

	private DateTimeManager()
	{
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	private void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	public int GetNumber()
	{
		return _number;
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	private void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	private void SetNumber2(int value)
	{
		_number3 = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	private void SetNumberUInt32(uint value)
	{
		_uInt32 = value;
	}

	public MatisseMode GetMatisseMode()
	{
		return _matisseMode;
	}

	private void SetMatisseMode(MatisseMode matisseMode)
	{
		_matisseMode = matisseMode;
	}

	public Am4V2Mode GetAm4V2Mode()
	{
		return _am4V2Mode;
	}

	private void SetAm4V2Mode(Am4V2Mode am4V2Mode)
	{
		_am4V2Mode = am4V2Mode;
	}

	public Zen3Mode GetZen3Mode()
	{
		return _zen3Mode;
	}

	private void SetZen3Mode(Zen3Mode zen3Mode)
	{
		_zen3Mode = zen3Mode;
	}

	public MarginKind GetMarginKind()
	{
		return _marginKind;
	}

	private void SetMarginKind(MarginKind marginKind)
	{
		_marginKind = marginKind;
	}

	public Mp1Mode GetMp1Mode()
	{
		return _mp1Mode;
	}

	private void SetMp1Mode(Mp1Mode mp1Mode)
	{
		_mp1Mode = mp1Mode;
	}

	public uint GetUInt322()
	{
		return _uInt322;
	}

	private void SetNumber3(uint value)
	{
		_uInt322 = value;
	}

	public CSummitCPUMode? GetNullable()
	{
		return _cSummitCPUMode;
	}

	private void SetCSummitCPUMode(CSummitCPUMode? cSummitCPUMode)
	{
		_cSummitCPUMode = cSummitCPUMode;
	}

	private BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel GetCpuNameModel()
	{
		return _cpuNameModel;
	}

	private void SetCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		_cpuNameModel = cpuNameModel;
	}

	internal static DateTimeManager Create(string value, DateTime timestamp, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		if (!string.IsNullOrWhiteSpace(value) && !(timestamp == default(DateTime)) && cpuNameModel != null)
		{
			if (cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97)
			{
				int? nullable = cpuNameModel.GetNullable4();
				if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael && cpuNameModel.GetAm4V2Mode() == Am4V2Mode.Am5V1)
				{
					UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
					if (uInt32Manager != null && uInt32Manager.GetNullable6().GetValueOrDefault() == 72614912)
					{
						DateTimeManager dateTimeManager = new DateTimeManager();
						dateTimeManager.SetText(value);
						dateTimeManager.SetDateTime(timestamp);
						dateTimeManager.SetNumber(25);
						dateTimeManager.SetNumberInt32(97);
						dateTimeManager.SetNumber2(0);
						dateTimeManager.SetNumberUInt32(72614912u);
						dateTimeManager.SetMatisseMode(MatisseMode.Raphael);
						dateTimeManager.SetAm4V2Mode(Am4V2Mode.Am5V1);
						dateTimeManager.SetZen3Mode(Zen3Mode.Zen4);
						dateTimeManager.SetMarginKind((MarginKind)1);
						dateTimeManager.SetMp1Mode(Mp1Mode.Rsmu);
						dateTimeManager.SetNumber3(6u);
						return dateTimeManager;
					}
				}
			}
			return null;
		}
		return null;
	}

	internal bool IsValidCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, CommandModel4 commandModel4)
	{
		if (cpuNameModel != null && commandModel4?.GetZen3ModeManager() != null && cpuNameModel.GetNullable() == GetNumber() && cpuNameModel.GetNullable2() == GetNumber2() && cpuNameModel.GetNullable4() == GetNumber3() && cpuNameModel.GetMatisseMode() == GetMatisseMode() && cpuNameModel.GetAm4V2Mode() == GetAm4V2Mode() && cpuNameModel.GetUInt32Manager()?.GetNullable6() == GetUInt32() && commandModel4.GetZen3ModeManager().GetZen3Mode() == GetZen3Mode() && commandModel4.GetMarginKind() == GetMarginKind() && commandModel4.GetMp1Mode() == GetMp1Mode() && commandModel4.Command == GetUInt322())
		{
			if (GetNullable().HasValue)
			{
				if (cpuNameModel.GetCSummitCPUMode2() == GetNullable().Value)
				{
					if (commandModel4.GetNullable().HasValue)
					{
						return commandModel4.GetNullable() == GetNullable();
					}
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static DateTimeManager CreateCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, MarginKind marginKind)
	{
		AmdPboControl amdPboControl = ((marginKind == (MarginKind)0) ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore);
		CSummitCPUModeManager cSummitCPUModeManager = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input1, null).Single((CSummitCPUModeManager cSummitCPUMode2) => cSummitCPUMode2.GetAmdPboControl() == amdPboControl);
		if (cSummitCPUModeManager.GetFlag6() && cSummitCPUModeManager.GetFlag10() && cSummitCPUModeManager.GetNullable2().HasValue && cpuNameModel != null && cpuNameModel.GetNullable().HasValue && cpuNameModel.GetNullable2().HasValue && cpuNameModel.GetNullable4().HasValue)
		{
			UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
			if (uInt32Manager != null && uInt32Manager.GetNullable6().HasValue)
			{
				DateTimeManager dateTimeManager = new DateTimeManager();
				dateTimeManager.SetText(cSummitCPUModeManager.GetText3() ?? $"Protocol/{cpuNameModel.GetCSummitCPUMode2()}/{cSummitCPUModeManager.GetNullable2():X}");
				dateTimeManager.SetDateTime(DateTime.UtcNow);
				dateTimeManager.SetNumber(cpuNameModel.GetNullable().Value);
				dateTimeManager.SetNumberInt32(cpuNameModel.GetNullable2().Value);
				dateTimeManager.SetNumber2(cpuNameModel.GetNullable4().Value);
				dateTimeManager.SetNumberUInt32(cpuNameModel.GetUInt32Manager().GetNullable6().Value);
				dateTimeManager.SetMatisseMode(cpuNameModel.GetMatisseMode());
				dateTimeManager.SetAm4V2Mode(cpuNameModel.GetAm4V2Mode());
				dateTimeManager.SetZen3Mode(AmdSingleCoreQualificationHelper.ResolveZen3Mode(CSummitCPUModeManager4Helper.CalculateValue(cpuNameModel.GetCSummitCPUMode2())));
				dateTimeManager.SetCSummitCPUMode(cpuNameModel.GetCSummitCPUMode2());
				dateTimeManager.SetCpuNameModel(cpuNameModel);
				dateTimeManager.SetMarginKind(marginKind);
				dateTimeManager.SetMp1Mode(Mp1Mode.Rsmu);
				dateTimeManager.SetNumber3(cSummitCPUModeManager.GetNullable2().Value);
				return dateTimeManager;
			}
		}
		return null;
	}

	internal RyzenSmuCommandResult ResolveRyzenSmuCommandResult(RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		if (GetCpuNameModel() != null)
		{
			return BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.HardwareSensorHelper.ResolveRyzenSmuCommandResult(GetCpuNameModel(), ryzenSmuCommandRequest);
		}
		return AmdPboControlQualificationHelper.ResolveRyzenSmuCommandResultRyzenSmuCommandRequest(ryzenSmuCommandRequest);
	}
}
