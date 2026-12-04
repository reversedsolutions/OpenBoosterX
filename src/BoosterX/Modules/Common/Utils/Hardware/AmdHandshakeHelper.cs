using System;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class AmdHandshakeHelper
{
	internal static UInt32Manager3 ResolveUInt32Manager3(UInt32Manager3 uInt32Manager3, CSummitCPUMode cSummitCPUMode)
	{
		UInt32Manager3 uInt32Manager4 = uInt32Manager3 ?? new UInt32Manager3();
		uint? uInt = null;
		uint? uInt2 = null;
		uint? uInt3 = null;
		BoosterX.Core.UInt32Manager uInt32Manager5 = uInt32Manager4.GetUInt32Manager();
		RyzenSmu ryzenSmu = null;
		try
		{
			ryzenSmu = new RyzenSmu();
			if (TryGetValueCSummitCPUMode(cSummitCPUMode, out var ryzenSmuCommandRequest))
			{
				RyzenSmuCommandResult ryzenSmuCommandResult = ryzenSmu.ExecuteCommand(ryzenSmuCommandRequest);
				if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Success && ryzenSmuCommandResult.OutputArguments.Count > 0)
				{
					uInt = ryzenSmuCommandResult.OutputArguments[0];
				}
			}
			try
			{
				ryzenSmu.ResolvePmTable(out var version, out var _);
				if (version != 0)
				{
					uInt2 = version;
					if (CryptoHelper6.TryGetValueCSummitCPUMode(cSummitCPUMode, version, out var versionModel) && CryptoHelper6.IsValidUInt32(version, cSummitCPUMode))
					{
						uInt3 = versionModel.GetUInt32();
					}
				}
			}
			catch (Exception ex)
			{
				AppLogger.Debug("[AmdHandshake] PM metadata unavailable: " + ex.GetType().Name);
			}
		}
		catch (Exception ex2)
		{
			AppLogger.Debug("[AmdHandshake] Read-only probe step failed: " + ex2.GetType().Name);
		}
		finally
		{
			ryzenSmu?.Close();
		}
		bool value;
		uint count;
		uint? uInt4 = ((value = AmdPboRuntimeService.TryGetValue(cSummitCPUMode, out count)) ? new uint?(count) : null);
		bool value2;
		float amount;
		float? single = ((value2 = TryGetValue(cSummitCPUMode, out amount)) ? new float?(amount) : null);
		if (uInt32Manager5 == null)
		{
			try
			{
				uInt32Manager5 = new UInt32ManagerHandler().GetUInt32Manager();
			}
			catch (Exception ex3)
			{
				AppLogger.Debug("[AmdHandshake] AOD metadata probe failed: " + ex3.GetType().Name);
			}
		}
		UInt32Manager3 uInt32Manager6 = new UInt32Manager3();
		uInt32Manager6.SetInt32(uInt32Manager4.GetNullable());
		uInt32Manager6.SetInt322(uInt32Manager4.GetNullable2());
		uInt32Manager6.SetInt323(uInt32Manager4.GetNullable3());
		uInt32Manager6.SetInt324(uInt32Manager4.GetNullable4());
		uInt32Manager6.SetUInt32(uInt32Manager4.GetNullable5());
		uInt32Manager6.SetInt64(uInt32Manager4.GetNullable6());
		uInt32Manager6.SetUInt322(uInt);
		uInt32Manager6.SetUInt323(uInt2);
		uInt32Manager6.SetUInt324(uInt3);
		uInt32Manager6.SetUInt32Manager(uInt32Manager5);
		uInt32Manager6.SetInt325(uInt32Manager4.GetNullable10());
		uInt32Manager6.SetInt326(uInt32Manager4.GetNullable11());
		uInt32Manager6.SetBoolean(uInt32Manager4.GetNullable12());
		uInt32Manager6.SetBoolean2(value);
		uInt32Manager6.SetUInt325(uInt4);
		uInt32Manager6.SetBoolean3(value2);
		uInt32Manager6.SetSingle(single);
		return uInt32Manager6;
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
			AppLogger.Debug("[AmdHandshake] Scalar getter probe failed: " + ex.GetType().Name);
			return false;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	internal static bool TryGetValueCSummitCPUMode(CSummitCPUMode cSummitCPUMode, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		RyzenSmuCommandRequest ryzenSmuCommandRequest2;
		switch (cSummitCPUMode)
		{
		default:
			ryzenSmuCommandRequest2 = null;
			break;
		case CSummitCPUMode.CMatisseCPU:
		case CSummitCPUMode.CCatslePeakCPU:
		case CSummitCPUMode.CVermeerCPU:
		case CSummitCPUMode.CRaphaelCPU:
		case CSummitCPUMode.CStormPeakCPU:
			ryzenSmuCommandRequest2 = new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, 111u);
			break;
		case CSummitCPUMode.CGraniteCPU:
			ryzenSmuCommandRequest2 = new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, 111u, default(uint));
			break;
		case CSummitCPUMode.CRenoirCPU:
		case CSummitCPUMode.CCezanneCPU:
		case CSummitCPUMode.CRembrandtCPU:
		case CSummitCPUMode.CPhoenixCPU:
		case CSummitCPUMode.CStrixCPU:
			ryzenSmuCommandRequest2 = new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, 130u);
			break;
		}
		ryzenSmuCommandRequest = ryzenSmuCommandRequest2;
		return ryzenSmuCommandRequest != null;
	}
}
