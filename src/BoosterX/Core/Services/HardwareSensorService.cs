using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Core;

internal sealed class HardwareSensorService
{
	private HardwareSensorService()
	{
	}

	internal static HardwareSensorService Create(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		if (cpuNameModel != null && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97 && cpuNameModel.GetNullable3().GetValueOrDefault() == 2)
		{
			int? nullable = cpuNameModel.GetNullable4();
			if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael && cpuNameModel.GetAm4V2Mode() == Am4V2Mode.Am5V1 && cpuNameModel.GetNullable5().GetValueOrDefault() == 4)
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
				if (uInt32Manager != null && uInt32Manager.GetNullable3().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable4().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable6().GetValueOrDefault() == 72614912)
				{
					return new HardwareSensorService();
				}
			}
		}
		return null;
	}

	internal Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3> ResolveReasonModel3Async(CommandModel4 commandModel4, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, CancellationToken cancellationToken)
	{
		if (commandModel4 != null && cpuNameModel != null && IsValidCpuNameModel(cpuNameModel, commandModel4))
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
				{
					Status = BlockedMode4.Blocked,
					Reason = "CanceledBeforeDispatch",
					HardwareCommandAttempted = false
				});
			}
			if (!AmdRuntimeHelper.IsValidCpuNameModel(cpuNameModel))
			{
				return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
				{
					Status = BlockedMode4.Blocked,
					Reason = "LiveIdentityMismatch",
					HardwareCommandAttempted = false
				});
			}
			try
			{
				RyzenSmuCommandResult ryzenSmuCommandResult = AmdPboControlQualificationHelper.ResolveRyzenSmuCommandResultRyzenSmuCommandRequest(new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, 7u, commandModel4.GetReadOnlyList()[0]));
				if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Success)
				{
					return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
					{
						Status = BlockedMode4.Accepted,
						Reason = "TransportAndSmuAccepted",
						HardwareCommandAttempted = true,
						TransportStatus = ryzenSmuCommandResult.Status,
						SmuStatus = ryzenSmuCommandResult.SmuStatus,
						NativeStatus = ryzenSmuCommandResult.NativeStatus,
						ReturnedSize = ryzenSmuCommandResult.ReturnedSize
					});
				}
				BlockedMode4 status = ((ryzenSmuCommandResult == null || ryzenSmuCommandResult.Status != RyzenSmuCommandStatus.SmuResponseFailure || !ryzenSmuCommandResult.SmuStatus.HasValue) ? BlockedMode4.TransportAmbiguous : BlockedMode4.CommandRejected);
				return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
				{
					Status = status,
					Reason = status.ToString(),
					HardwareCommandAttempted = true,
					TransportStatus = ryzenSmuCommandResult?.Status,
					SmuStatus = ryzenSmuCommandResult?.SmuStatus,
					NativeStatus = ryzenSmuCommandResult?.NativeStatus,
					ReturnedSize = (ryzenSmuCommandResult?.ReturnedSize ?? 0),
					Failure = ryzenSmuCommandResult?.Exception?.GetType().Name
				});
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
				{
					Status = BlockedMode4.TransportAmbiguous,
					Reason = "CancellationDuringDispatch",
					HardwareCommandAttempted = true
				});
			}
			catch (Exception ex2)
			{
				return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
				{
					Status = BlockedMode4.TransportAmbiguous,
					Reason = "WriterException:" + ex2.GetType().Name,
					HardwareCommandAttempted = true
				});
			}
		}
		return Task.FromResult(new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
		{
			Status = BlockedMode4.Blocked,
			Reason = "AllCoreWriterAuthorizationScopeMismatch",
			HardwareCommandAttempted = false
		});
	}

	private static bool IsValidCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, CommandModel4 commandModel4)
	{
		if (cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97 && cpuNameModel.GetNullable3().GetValueOrDefault() == 2)
		{
			int? nullable = cpuNameModel.GetNullable4();
			if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael && cpuNameModel.GetAm4V2Mode() == Am4V2Mode.Am5V1)
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
				if (uInt32Manager != null && uInt32Manager.GetNullable6().GetValueOrDefault() == 72614912)
				{
					Zen3ModeManager zen3ModeManager = commandModel4.GetZen3ModeManager();
					if (zen3ModeManager != null && zen3ModeManager.GetZen3Mode() == Zen3Mode.Zen4 && commandModel4.GetMarginKind() == (MarginKind)0 && commandModel4.GetMp1Mode() == Mp1Mode.Rsmu && commandModel4.Command == 7 && commandModel4.GetUInt32() == 0 && commandModel4.GetNumber() == 1)
					{
						IReadOnlyList<uint> readOnlyList = commandModel4.GetReadOnlyList();
						if (readOnlyList == null)
						{
							return false;
						}
						return readOnlyList.Count == 1;
					}
				}
			}
		}
		return false;
	}
}
