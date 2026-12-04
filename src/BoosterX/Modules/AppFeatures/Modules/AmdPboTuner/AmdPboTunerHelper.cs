using System;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboTunerHelper
{
	internal static BoosterX.Modules.Common.Utils.Hardware.UInt32Manager ResolveUInt32Manager(CSummitCPUMode cSummitCPUMode)
	{
		LibreHardwareService.Open();
		if (!LibreHardwareService.GetBoolean())
		{
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = new BoosterX.Modules.Common.Utils.Hardware.UInt32Manager();
			uInt32Manager.SetBoolean(false);
			return uInt32Manager;
		}
		RyzenSmu ryzenSmu = null;
		try
		{
			ryzenSmu = new RyzenSmu();
			RyzenSmuProbeResult ryzenSmuProbeResult = ryzenSmu.Probe();
			BoosterX.Core.UInt32Manager uInt32Manager2 = GetUInt32Manager();
			if (ryzenSmuProbeResult.Status != 0)
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager3 = new BoosterX.Modules.Common.Utils.Hardware.UInt32Manager();
				uInt32Manager3.SetBoolean(true);
				uInt32Manager3.SetBoolean2(ryzenSmuProbeResult.ModuleLoaded);
				uInt32Manager3.SetBoolean3(false);
				uInt32Manager3.SetBoolean4(ryzenSmuProbeResult.CpuSupportedByModule);
				uInt32Manager3.SetInt64(ryzenSmuProbeResult.CodeName);
				uInt32Manager3.SetUInt32(ryzenSmuProbeResult.SmuVersion);
				uInt32Manager3.SetRyzenSmuProbeStatus(ryzenSmuProbeResult.Status);
				uInt32Manager3.SetInt32(ryzenSmuProbeResult.NativeStatus);
				uInt32Manager3.SetUInt32Manager(uInt32Manager2);
				return uInt32Manager3;
			}
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager4 = new BoosterX.Modules.Common.Utils.Hardware.UInt32Manager();
			uInt32Manager4.SetBoolean(true);
			uInt32Manager4.SetBoolean2(ryzenSmuProbeResult.ModuleLoaded);
			uInt32Manager4.SetBoolean3(true);
			uInt32Manager4.SetBoolean4(ryzenSmuProbeResult.CpuSupportedByModule);
			uInt32Manager4.SetInt64(ryzenSmuProbeResult.CodeName);
			uInt32Manager4.SetUInt32(ryzenSmuProbeResult.SmuVersion);
			uInt32Manager4.SetRyzenSmuProbeStatus(ryzenSmuProbeResult.Status);
			uInt32Manager4.SetInt32(ryzenSmuProbeResult.NativeStatus);
			uInt32Manager4.SetUInt322(ResolveUInt32(cSummitCPUMode, (RyzenSmuCommandRequest ryzenSmuComman2) => ryzenSmu.ExecuteCommand(ryzenSmuComman2)));
			uInt32Manager4.SetUInt323(TryResolve(ryzenSmu, cSummitCPUMode, out var count));
			uInt32Manager4.SetUInt324(count);
			uInt32Manager4.SetBoolean5(AmdPboRuntimeService.TryGetValue(cSummitCPUMode, out var count2));
			uInt32Manager4.SetUInt325(count2);
			uInt32Manager4.SetBoolean6(TryGetValue(cSummitCPUMode, out var amount));
			uInt32Manager4.SetSingle(amount);
			uInt32Manager4.SetUInt32Manager(uInt32Manager2);
			return uInt32Manager4;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboTuner] Read-only RyzenSMU probe failed", exception);
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager5 = new BoosterX.Modules.Common.Utils.Hardware.UInt32Manager();
			uInt32Manager5.SetBoolean(true);
			uInt32Manager5.SetBoolean2(ryzenSmu?.IsModuleLoaded ?? false);
			uInt32Manager5.SetRyzenSmuProbeStatus(RyzenSmuProbeStatus.SmuVersionFailed);
			return uInt32Manager5;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	internal static uint? ResolveUInt32(CSummitCPUMode cSummitCPUMode, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector)
	{
		if (!AmdHandshakeHelper.TryGetValueCSummitCPUMode(cSummitCPUMode, out var ryzenSmuCommandRequest))
		{
			return null;
		}
		try
		{
			RyzenSmuCommandResult ryzenSmuCommandResult = selector(ryzenSmuCommandRequest);
			if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Success && ryzenSmuCommandResult.OutputArguments.Count > 0)
			{
				return ryzenSmuCommandResult.OutputArguments[0];
			}
			AppLogger.Warn($"[AmdCapability] class={cSummitCPUMode}; opcode=0x{ryzenSmuCommandRequest.CommandId:X}; " + $"status={ryzenSmuCommandResult?.Status}; reply_words={ryzenSmuCommandResult?.OutputArguments.Count ?? 0}; capability_reply=unavailable");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"[AmdCapability] class={cSummitCPUMode}; capability query 0x{ryzenSmuCommandRequest.CommandId:X} failed", exception);
		}
		return null;
	}

	private static uint? TryResolve(RyzenSmu ryzenSmu, CSummitCPUMode cSummitCPUMode, out uint? count2)
	{
		count2 = null;
		try
		{
			ryzenSmu.ResolvePmTable(out var version, out var _);
			if (version == 0)
			{
				return null;
			}
			if (CryptoHelper6.TryGetValueCSummitCPUMode(cSummitCPUMode, version, out var versionModel))
			{
				count2 = versionModel.GetUInt32();
			}
			return version;
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[AmdPboTuner] PM table resolution failed: " + ex.GetType().Name);
			return null;
		}
	}

	private static bool TryGetValue(CSummitCPUMode cSummitCPUMode, out float amount)
	{
		amount = 0f;
		if (!AmdPboRuntimeService.TryGetValueCSummitCPUMode(cSummitCPUMode, AmdPboControl.Scalar, 0u, out var ryzenSmuCommandRequest))
		{
			return false;
		}
		RyzenSmu ryzenSmu = null;
		try
		{
			ryzenSmu = new RyzenSmu();
			RyzenSmuCommandResult ryzenSmuCommandResult = ryzenSmu.ExecuteCommand(ryzenSmuCommandRequest);
			if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Success && ryzenSmuCommandResult.OutputArguments.Count != 0)
			{
				return UInt32Helper5.TryGetValueUInt32(ryzenSmuCommandResult.OutputArguments[0], out amount);
			}
			return false;
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[AmdPboTuner] Scalar getter probe failed: " + ex.GetType().Name);
			return false;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	private static BoosterX.Core.UInt32Manager GetUInt32Manager()
	{
		try
		{
			return new UInt32ManagerHandler().GetUInt32Manager();
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[AmdPboTuner] AOD metadata probe failed: " + ex.GetType().Name);
			return null;
		}
	}
}
