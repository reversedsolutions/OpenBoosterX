using System;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class HardwareSensorService
{
	private readonly DateTimeManager _dateTimeManager;

	private readonly Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> _selector;

	private readonly Func<bool> _factory2;

	private HardwareSensorService(DateTimeManager dateTimeManager, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector, Func<bool> selector2)
	{
		_dateTimeManager = dateTimeManager;
		_selector = selector;
		_factory2 = selector2;
	}

	internal static HardwareSensorService Create(DateTimeManager dateTimeManager, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector, Func<bool> selector2)
	{
		if (dateTimeManager != null)
		{
			return new HardwareSensorService(dateTimeManager, selector ?? new Func<RyzenSmuCommandRequest, RyzenSmuCommandResult>(dateTimeManager.ResolveRyzenSmuCommandResult), selector2 ?? ((Func<bool>)(() => CoreUtility10.IsValidIMarker(new MarkerService2()))));
		}
		return null;
	}

	internal Task<ReasonModel3> ResolveReasonModel3Async(CommandModel4 commandModel4, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, CancellationToken cancellationToken)
	{
		if (commandModel4 != null && cpuNameModel != null)
		{
			if (!_dateTimeManager.IsValidCpuNameModel(cpuNameModel, commandModel4))
			{
				return Task.FromResult(CreateReasonModel3("CoWriterAuthorizationScopeMismatch"));
			}
			if (commandModel4.GetNumber() == 1 && commandModel4.GetReadOnlyList().Count == 1)
			{
				bool flag;
				try
				{
					flag = _factory2();
				}
				catch (Exception)
				{
					flag = true;
				}
				if (flag)
				{
					return Task.FromResult(CreateReasonModel3("CoWriterRebootLatchActive"));
				}
				if (cancellationToken.IsCancellationRequested)
				{
					return Task.FromResult(CreateReasonModel3("CanceledBeforeDispatch"));
				}
				RyzenSmuCommandResult ryzenSmuCommandResult;
				try
				{
					ryzenSmuCommandResult = _selector(new RyzenSmuCommandRequest(CreateRyzenSmuMailbox(commandModel4.GetMp1Mode()), commandModel4.Command, commandModel4.GetReadOnlyList()[0]));
				}
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					return Task.FromResult(CreateReasonModel3String("CancellationDuringDispatch"));
				}
				catch (Exception ex3)
				{
					return Task.FromResult(CreateReasonModel3String("WriterException:" + ex3.GetType().Name));
				}
				if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Success)
				{
					return Task.FromResult(new ReasonModel3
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
				return Task.FromResult(new ReasonModel3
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
			return Task.FromResult(CreateReasonModel3("CoWriterArgumentCountRejected"));
		}
		return Task.FromResult(CreateReasonModel3("CoWriterEncodingOrCapabilityMissing"));
	}

	private static ReasonModel3 CreateReasonModel3(string value)
	{
		return new ReasonModel3
		{
			Status = BlockedMode4.Blocked,
			Reason = value,
			HardwareCommandAttempted = false
		};
	}

	private static ReasonModel3 CreateReasonModel3String(string value)
	{
		return new ReasonModel3
		{
			Status = BlockedMode4.TransportAmbiguous,
			Reason = value,
			HardwareCommandAttempted = true
		};
	}

	private static RyzenSmuMailbox CreateRyzenSmuMailbox(Mp1Mode mp1Mode)
	{
		return mp1Mode switch
		{
			Mp1Mode.Rsmu => RyzenSmuMailbox.Rsmu, 
			Mp1Mode.Mp1 => RyzenSmuMailbox.Mp1, 
			_ => throw new InvalidOperationException("No mailbox is selected for this control."), 
		};
	}
}
