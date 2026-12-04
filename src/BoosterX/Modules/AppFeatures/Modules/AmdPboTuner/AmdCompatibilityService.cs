using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCompatibilityService
{
	public CpuNameModel ResolveCpuNameModel(CancellationToken cancellationToken)
	{
		ManufacturerModel manufacturerModel = CpuPerformanceStackHelper2.ReadRegistryValue();
		cancellationToken.ThrowIfCancellationRequested();
		ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
		cancellationToken.ThrowIfCancellationRequested();
		bool num = string.Equals(errorModel.GetText(), "AuthenticAMD", StringComparison.Ordinal);
		ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(errorModel.GetNullable(), errorModel.GetNullable2(), errorModel.GetNullable4());
		BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = (num ? AmdPboTunerHelper.ResolveUInt32Manager(reasonModel.GetFlag2() ? reasonModel.GetCSummitCPUMode() : CSummitCPUMode.Unknown) : new BoosterX.Modules.Common.Utils.Hardware.UInt32Manager());
		cancellationToken.ThrowIfCancellationRequested();
		CpuNameModel cpuNameModel = ResolveCpuNameModelManufacturerModel(manufacturerModel, errorModel, uInt32Manager);
		cancellationToken.ThrowIfCancellationRequested();
		string[] obj = new string[21]
		{
			"[AmdPboTuner] vendor=",
			cpuNameModel.GetText() ?? "-",
			"; family=",
			FormatText(cpuNameModel.GetNullable()),
			"; model=",
			FormatText(cpuNameModel.GetNullable2()),
			"; stepping=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		int? nullable = cpuNameModel.GetNullable3();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_00fc;
			}
		}
		obj2 = "-";
		goto IL_00fc;
		IL_00fc:
		obj[7] = (string)obj2;
		obj[8] = "; ";
		obj[9] = $"package_type={FormatText(cpuNameModel.GetNullable4())}; codename={cpuNameModel.GetMatisseMode()}; class={cpuNameModel.GetCSummitCPUMode()}; ";
		obj[10] = $"protocol={cpuNameModel.GetRsmuG1Mode()}; protocol_group={cpuNameModel.GetAm4V2Mode()}; x3d={cpuNameModel.GetFlag5()}; ";
		obj[11] = $"pawnio={uInt32Manager.GetNullable()}; smu_module={uInt32Manager.GetNullable2()}; ";
		obj[12] = $"module_cpu_supported={uInt32Manager.GetNullable4()}; module_codename={FormatTextInt64(uInt32Manager.GetNullable5())}; ";
		obj[13] = "probe=";
		RyzenSmuProbeStatus? nullable2 = uInt32Manager.GetNullable7();
		object obj3;
		if (nullable2.HasValue)
		{
			obj3 = nullable2.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_01ea;
			}
		}
		obj3 = "Skipped";
		goto IL_01ea;
		IL_01ea:
		obj[14] = (string)obj3;
		obj[15] = "; native_status=";
		nullable = uInt32Manager.GetNullable8();
		object obj4;
		if (nullable.HasValue)
		{
			obj4 = nullable.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_0224;
			}
		}
		obj4 = "-";
		goto IL_0224;
		IL_0224:
		obj[16] = (string)obj4;
		obj[17] = "; smu_version=";
		obj[18] = FormatTextUInt32(uInt32Manager.GetNullable6());
		obj[19] = "; ";
		obj[20] = $"catalog_version={cpuNameModel.GetNumber()}; catalog={cpuNameModel.State}; reason={cpuNameModel.GetText2()}.";
		AppLogger.Info(string.Concat(obj));
		ApplyCpuNameModel(cpuNameModel);
		return cpuNameModel;
	}

	internal static CpuNameModel ResolveCpuNameModelManufacturerModel(ManufacturerModel manufacturerModel, ErrorModel2 errorModel2, BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager)
	{
		bool flag = string.Equals(errorModel2.GetText(), "AuthenticAMD", StringComparison.Ordinal);
		CSummitCPUModeManager4 cSummitCPUModeManager = CSummitCPUModeManager4Helper.ResolveCSummitCPUModeManager4(errorModel2.GetNullable(), errorModel2.GetNullable2(), errorModel2.GetNullable4(), null);
		CSummitCPUMode cSummitCPUMode = cSummitCPUModeManager?.GetCSummitCPUMode() ?? CSummitCPUMode.Unknown;
		MatisseMode matisseMode = cSummitCPUModeManager?.GetMatisseMode() ?? MatisseMode.Unknown;
		Am4V2Mode am4V2Mode = cSummitCPUModeManager?.GetAm4V2Mode() ?? Am4V2Mode.Unknown;
		IReadOnlyList<StateModel7> readOnlyList = BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.ResolveStateModel7CSummitCPUMode(cSummitCPUMode);
		bool flag2;
		bool flag3 = (flag2 = readOnlyList.Any((StateModel7 stateModel73) => stateModel73.State == (State15)0)) && uInt32Manager.GetNullable().GetValueOrDefault() && uInt32Manager.GetNullable2().GetValueOrDefault() && uInt32Manager.GetNullable3().GetValueOrDefault();
		NotAmdMode notAmdMode;
		string textString;
		if (!flag)
		{
			notAmdMode = NotAmdMode.NotAmd;
			textString = "AmdPboReasonNotAmd";
		}
		else if (cSummitCPUMode == CSummitCPUMode.Unknown)
		{
			notAmdMode = NotAmdMode.DetectedNotValidated;
			textString = "AmdPboReasonUnknownCpu";
		}
		else if (!cSummitCPUModeManager.GetFlag())
		{
			notAmdMode = NotAmdMode.DetectedNotValidated;
			textString = "AmdPboReasonPlatformNotSupported";
		}
		else if (!flag2)
		{
			notAmdMode = NotAmdMode.DetectedNotValidated;
			textString = "AmdPboReasonNotValidated";
		}
		else if (!uInt32Manager.GetNullable().GetValueOrDefault())
		{
			notAmdMode = NotAmdMode.PawnIoUnavailable;
			textString = "AmdPboReasonPawnIoUnavailable";
		}
		else if (!uInt32Manager.GetNullable2().GetValueOrDefault())
		{
			notAmdMode = NotAmdMode.SmuModuleUnavailable;
			textString = "AmdPboReasonModuleUnavailable";
		}
		else if (!uInt32Manager.GetNullable3().GetValueOrDefault())
		{
			notAmdMode = NotAmdMode.SmuProbeFailed;
			textString = "AmdPboReasonProbeFailed";
		}
		else if (flag3)
		{
			notAmdMode = NotAmdMode.ReadyForValidatedRuntimeTuning;
			textString = "AmdPboReasonReady";
		}
		else
		{
			notAmdMode = NotAmdMode.DetectedNotValidated;
			textString = "AmdPboReasonNotValidated";
		}
		ReasonModel14 reasonModel = ResolveReasonModel14Boolean(flag, cSummitCPUModeManager, errorModel2, uInt32Manager, matisseMode);
		if (notAmdMode == NotAmdMode.ReadyForValidatedRuntimeTuning && !reasonModel.Validate())
		{
			notAmdMode = NotAmdMode.HandshakeFailedClosed;
			textString = reasonModel.GetText() ?? "AmdPboReasonHandshakeFailed";
		}
		CpuNameModel cpuNameModel = new CpuNameModel();
		cpuNameModel.SetNumber(7);
		cpuNameModel.CpuName = manufacturerModel?.Name;
		cpuNameModel.SetText(errorModel2.GetText());
		cpuNameModel.SetInt32(errorModel2.GetNullable());
		cpuNameModel.SetInt322(errorModel2.GetNullable2());
		cpuNameModel.SetInt323(errorModel2.GetNullable3());
		cpuNameModel.SetInt324(errorModel2.GetNullable4());
		cpuNameModel.SetFlag(flag);
		cpuNameModel.SetFlagBoolean(cSummitCPUMode != CSummitCPUMode.Unknown);
		cpuNameModel.SetFlag2(flag2);
		cpuNameModel.SetFlag3(flag3 && reasonModel.Validate());
		cpuNameModel.SetFlag4(manufacturerModel != null && manufacturerModel.Name?.IndexOf("X3D", StringComparison.OrdinalIgnoreCase) >= 0);
		cpuNameModel.SetCSummitCPUMode(cSummitCPUMode);
		cpuNameModel.SetRsmuG1Mode(cSummitCPUModeManager?.GetRsmuG1Mode() ?? RsmuG1Mode.Unknown);
		cpuNameModel.SetFlag5(cSummitCPUModeManager?.Validate() ?? false);
		cpuNameModel.SetFlag6(cSummitCPUModeManager?.GetFlag() ?? false);
		cpuNameModel.SetMatisseMode(matisseMode);
		cpuNameModel.SetAm4V2Mode(am4V2Mode);
		cpuNameModel.SetInt325(cSummitCPUModeManager?.GetNumber());
		cpuNameModel.State = notAmdMode;
		cpuNameModel.SetTextString(textString);
		cpuNameModel.SetUInt32Manager(uInt32Manager);
		cpuNameModel.SetStateModel7(readOnlyList);
		cpuNameModel.SetReasonModel14(reasonModel);
		cpuNameModel.SetUInt32Manager2(uInt32Manager?.GetUInt32Manager());
		return cpuNameModel;
	}

	internal static ReasonModel14 ResolveReasonModel14(CpuNameModel cpuNameModel)
	{
		if (cpuNameModel == null)
		{
			return ReasonModel14.Create("AmdPboHandshakeSmuUnavailable", MatisseMode.Unknown);
		}
		bool flag = cpuNameModel.GetFlag();
		CSummitCPUModeManager4 cSummitCPUModeManager = CSummitCPUModeManager4Helper.ResolveCSummitCPUModeManager4(cpuNameModel.GetNullable(), cpuNameModel.GetNullable2(), cpuNameModel.GetNullable4(), null);
		ErrorModel2 errorModel = new ErrorModel2();
		errorModel.SetText(cpuNameModel.GetText());
		errorModel.SetInt32(cpuNameModel.GetNullable());
		errorModel.SetInt322(cpuNameModel.GetNullable2());
		errorModel.SetInt323(cpuNameModel.GetNullable3());
		errorModel.SetInt324(cpuNameModel.GetNullable4());
		return ResolveReasonModel14Boolean(flag, cSummitCPUModeManager, errorModel, cpuNameModel.GetUInt32Manager(), cpuNameModel.GetMatisseMode());
	}

	private static ReasonModel14 ResolveReasonModel14Boolean(bool enabled, CSummitCPUModeManager4 cSummitCPUModeManager4, ErrorModel2 errorModel2, BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager, MatisseMode matisseMode)
	{
		if (!enabled)
		{
			return ReasonModel14.Create("AmdPboReasonNotAmd", matisseMode);
		}
		UInt32Manager3 uInt32Manager2 = new UInt32Manager3();
		uInt32Manager2.SetInt32(errorModel2.GetNullable());
		uInt32Manager2.SetInt322(errorModel2.GetNullable2());
		uInt32Manager2.SetInt323(errorModel2.GetNullable3());
		uInt32Manager2.SetInt324(errorModel2.GetNullable4());
		uInt32Manager2.SetUInt32(uInt32Manager?.GetNullable6());
		uInt32Manager2.SetInt64(uInt32Manager?.GetNullable5());
		uInt32Manager2.SetUInt322(uInt32Manager?.GetNullable9());
		uInt32Manager2.SetUInt323(uInt32Manager?.GetNullable10());
		uInt32Manager2.SetUInt324(uInt32Manager?.GetNullable11());
		uInt32Manager2.SetBoolean2(uInt32Manager?.GetNullable12());
		uInt32Manager2.SetUInt325(uInt32Manager?.GetNullable13());
		uInt32Manager2.SetBoolean3(uInt32Manager?.GetNullable14());
		uInt32Manager2.SetSingle(uInt32Manager?.GetNullable15());
		uInt32Manager2.SetUInt32Manager(uInt32Manager?.GetUInt32Manager());
		UInt32Manager3 uInt32Manager3 = uInt32Manager2;
		try
		{
			return new ClassResolutionService().ResolveReasonModel14(uInt32Manager3, null);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCompatibility] read-only handshake evaluation failed", exception);
			return ReasonModel14.Create("AmdPboHandshakeSmuUnavailable", cSummitCPUModeManager4?.GetMatisseMode() ?? matisseMode);
		}
	}

	internal static MatisseMode ResolveMatisseMode(int? value, int? count, int? count2)
	{
		return CSummitCPUModeManager4Helper.ResolveCSummitCPUModeManager4(value, count, count2, null).GetMatisseMode();
	}

	private static void ApplyCpuNameModel(CpuNameModel cpuNameModel)
	{
		if (!cpuNameModel.GetFlag())
		{
			return;
		}
		string[] obj = new string[9]
		{
			"[AmdCompatibility] ",
			string.Format("cpu={0}; class={1}; protocol={2}; ", cpuNameModel.CpuName ?? "-", cpuNameModel.GetCSummitCPUMode(), cpuNameModel.GetRsmuG1Mode()),
			string.Format("smu=0x{0:X8}; mailbox=Rsmu; db_version={1}; ", cpuNameModel.GetUInt32Manager()?.GetNullable6(), "1.3.0"),
			null,
			null,
			null,
			null,
			null,
			null
		};
		object arg = cpuNameModel.GetReasonModel14()?.Status;
		ReasonModel14 reasonModel = cpuNameModel.GetReasonModel14();
		obj[3] = string.Format("handshake={0}; result={1}; ", arg, (reasonModel != null && reasonModel.Validate()) ? "matched" : "closed");
		obj[4] = "reason=";
		ReasonModel14 reasonModel2 = cpuNameModel.GetReasonModel14();
		object obj2;
		if (reasonModel2 != null)
		{
			obj2 = reasonModel2.GetText();
			if (obj2 != null)
			{
				goto IL_00f2;
			}
		}
		obj2 = "-";
		goto IL_00f2;
		IL_0118:
		object obj3;
		obj[7] = (string)obj3;
		obj[8] = ";";
		AppLogger.Info(string.Concat(obj));
		uint? num = cpuNameModel.GetReasonModel14()?.GetNullable2();
		if (num.HasValue)
		{
			uint valueOrDefault = num.GetValueOrDefault();
			AppLogger.Info("[AmdCapability] firmware_capability=" + StateModelHelper.SetFirmwareCapability(valueOrDefault));
		}
		num = cpuNameModel.GetReasonModel14()?.GetNullable3();
		if (num.HasValue)
		{
			uint valueOrDefault2 = num.GetValueOrDefault();
			AppLogger.Info($"[AmdPmTable] version=0x{valueOrDefault2:X8}; size=0x{cpuNameModel.GetReasonModel14().GetNullable4():X}; " + $"schema_known={cpuNameModel.GetReasonModel14().GetFlag3()}; proven_for_class={cpuNameModel.GetReasonModel14().GetFlag4()};");
		}
		return;
		IL_00f2:
		obj[5] = (string)obj2;
		obj[6] = "; detail=";
		ReasonModel14 reasonModel3 = cpuNameModel.GetReasonModel14();
		if (reasonModel3 != null)
		{
			obj3 = reasonModel3.Reason;
			if (obj3 != null)
			{
				goto IL_0118;
			}
		}
		obj3 = "-";
		goto IL_0118;
	}

	private static string FormatText(int? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X}";
	}

	private static string FormatTextInt64(long? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X}";
	}

	private static string FormatTextUInt32(uint? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X8}";
	}
}
