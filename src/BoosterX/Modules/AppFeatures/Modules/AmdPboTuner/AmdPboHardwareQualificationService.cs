using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboHardwareQualificationService
{
	private readonly MarkerService _markerService;

	private readonly Func<string> _factory;

	private readonly Func<CpuNameModel, CancellationToken, Task<SourceModel7>> _selector;

	private readonly Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> _factory3;

	private readonly Func<string> _factory4;

	private readonly bool _isEnabled;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly Func<SourceModel7, bool> _factory5;

	internal AmdPboHardwareQualificationService()
		: this(new MarkerService(), (CpuNameModel cpuNameModel5, CancellationToken cancellationTo5P1) => new AmdPboPmLayoutService().ResolveSourceModel7AsyncCpuNameModel(cpuNameModel5, cancellationTo5P1, null, null), AmdPboControlQualificationHelper.ResolveRyzenSmuCommandResult, AmdPboRecoveryHelper.QueryWmi, Validate(), ExceptionHandler._exceptionHandler, AmdPboControlQualificationHelper.Matches, () => FirmwareIntentServiceHelper.ResolveCoreController36(AmdPboRecoveryHelper.QueryWmi(), null).GetText())
	{
	}

	internal AmdPboHardwareQualificationService(MarkerService markerService, Func<CpuNameModel, CancellationToken, Task<SourceModel7>> selector, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector2, Func<string> selector3, bool flag4, ExceptionHandler exceptionHandler, Func<SourceModel7, bool> selector4, Func<string> selector5 = null)
	{
		_factory = selector5;
		_markerService = markerService;
		_selector = selector;
		_factory3 = selector2;
		_factory4 = selector3;
		_isEnabled = flag4;
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		_factory5 = selector4 ?? throw new ArgumentNullException("validateTelemetryIdentity");
	}

	internal static bool Validate()
	{
		return false;
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> ResolveReasonModel2Async(CpuNameModel cpuNameModel, bool flag, Func<CpuNameModel4, bool> selector, CancellationToken cancellationToken)
	{
		using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken))
		{
			return await ResolveReasonModel2AsyncCpuNameModel(cpuNameModel, flag, selector, cancellationToken);
		}
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> ResolveReasonModel2AsyncCpuNameModel(CpuNameModel cpuNameModel, bool flag, Func<CpuNameModel4, bool> selector, CancellationToken cancellationToken)
	{
		string text = _factory?.Invoke();
		if (text != null)
		{
			return CreateReasonModel2(text, null);
		}
		bool flag2;
		try
		{
			flag2 = _markerService.GetVersionModel2() != null;
		}
		catch (Exception ex)
		{
			return CreateReasonModel2("JournalUnreadable:" + ex.GetType().Name, null);
		}
		string text2 = CpuNameModelHelper2.FormatTextCpuNameModel(cpuNameModel, flag, _isEnabled, flag2);
		if (text2 != null)
		{
			return CreateReasonModel2(text2, null);
		}
		_exceptionHandler.RunAction($"[AmdPboHardwareQualification] preflight cpu={cpuNameModel.CpuName}; family=0x{cpuNameModel.GetNullable():X}; model=0x{cpuNameModel.GetNullable2():X}; " + $"stepping={cpuNameModel.GetNullable3()}; package={cpuNameModel.GetNullable4()}; codename={cpuNameModel.GetMatisseMode()}; group={cpuNameModel.GetAm4V2Mode()}; " + $"smu=0x{cpuNameModel.GetUInt32Manager().GetNullable6():X8}; gate=passed.");
		SourceModel7 sourceModel;
		try
		{
			sourceModel = await _selector(cpuNameModel, cancellationToken);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			throw;
		}
		catch (Exception ex3)
		{
			_exceptionHandler.RunActionString("[AmdPboHardwareQualification] prewrite telemetry failed; command_attempted=false; reboot_required=false. " + ex3.Message, null);
			return CreateReasonModel2("Prewrite PM telemetry failed. PBO command was not sent; reboot is not required.", null);
		}
		float? num = sourceModel?.GetMinimumModelManager4()?.GetMinimumModel32()?.Maximum;
		uint count;
		bool flag3 = CpuNameModelHelper2.TryGetValue(num, out count);
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj = new string[9]
		{
			"[AmdPboHardwareQualification] baseline pmtv=",
			(sourceModel == null) ? "-" : $"0x{sourceModel.GetUInt32():X8}",
			"; candidate=index3/0x0C; dynamic=",
			null,
			null,
			null,
			null,
			null,
			null
		};
		object obj2;
		if (sourceModel != null)
		{
			obj2 = sourceModel.GetObservedExpectedDynamicsMode().ToString();
			if (obj2 != null)
			{
				goto IL_0312;
			}
		}
		obj2 = "missing";
		goto IL_0312;
		IL_0312:
		obj[3] = (string)obj2;
		obj[4] = "; observed_peak_w=";
		obj[5] = SetObservedPeakW(num);
		obj[6] = "; proposed_w=";
		obj[7] = (flag3 ? count.ToString() : "-");
		obj[8] = ".";
		exceptionHandler.RunAction(string.Concat(obj));
		if (sourceModel != null && sourceModel.GetUInt32() == 5505284 && sourceModel.GetObservedExpectedDynamicsMode() == ObservedExpectedDynamicsMode.ObservedExpectedDynamics && sourceModel.GetFlag() && string.Equals(sourceModel.Source, "HardwareRuntime", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(sourceModel.GetText()) && sourceModel.GetUInt64() != 0L && flag3)
		{
			if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValue9(cpuNameModel.GetMatisseMode(), count, out var ryzenSmuCommandRequest) && ryzenSmuCommandRequest.Mailbox == RyzenSmuMailbox.Rsmu && ryzenSmuCommandRequest.CommandId == 86 && ryzenSmuCommandRequest.Arguments.Count == 1 && ryzenSmuCommandRequest.Arguments[0] == count * 1000)
			{
				CpuNameModel4 cpuNameModel2 = new CpuNameModel4();
				cpuNameModel2.CpuName = cpuNameModel.CpuName;
				cpuNameModel2.SetAm4V2Mode(cpuNameModel.GetAm4V2Mode());
				cpuNameModel2.SetAmount(num.Value);
				cpuNameModel2.SetNumber(count);
				CpuNameModel4 arg = cpuNameModel2;
				if (selector == null || !selector(arg))
				{
					return CreateReasonModel2("Final user confirmation was declined.", sourceModel);
				}
				if (!_factory5(sourceModel))
				{
					return CreateReasonModel2("The current boot or PM table identity changed after live telemetry validation.", sourceModel);
				}
				VersionModel2 versionModel = new VersionModel2
				{
					TransactionId = (sourceModel.GetText() ?? Guid.NewGuid().ToString("N")),
					BootIdentity = _factory4(),
					CpuName = cpuNameModel.CpuName,
					Family = cpuNameModel.GetNullable().Value,
					Model = cpuNameModel.GetNullable2().Value,
					Stepping = cpuNameModel.GetNullable3().Value,
					PackageType = cpuNameModel.GetNullable4().Value,
					CodeName = cpuNameModel.GetMatisseMode(),
					ProtocolGroup = cpuNameModel.GetAm4V2Mode(),
					SmuVersion = cpuNameModel.GetUInt32Manager().GetNullable6().Value,
					PmTableVersion = sourceModel.GetUInt32(),
					ObservedBaselinePeakPptWatts = num.Value,
					RequestedPptWatts = count,
					Control = AmdPboControl.Ppt,
					Mailbox = RsmuMode.Rsmu,
					CommandId = ryzenSmuCommandRequest.CommandId,
					EncodedMilliwatts = ryzenSmuCommandRequest.Arguments[0],
					TimestampUtc = DateTime.UtcNow,
					Phase = "Applying",
					CommandAttempted = true,
					RebootRequired = true,
					Result = "Pending"
				};
				_markerService.EnsureDirectory(versionModel);
				RyzenSmuCommandResult ryzenSmuCommandResult;
				try
				{
					ryzenSmuCommandResult = _factory3(ryzenSmuCommandRequest);
				}
				catch (Exception exception)
				{
					_exceptionHandler.RunActionString("[AmdPboHardwareQualification] write transport threw after attempt marker", exception);
					return ResolveReasonModel2(versionModel, sourceModel, null, null, BlockedMode2.TransportAmbiguous, flag5: false, "The transport outcome is ambiguous; reboot is required.");
				}
				if (ryzenSmuCommandResult == null || !ryzenSmuCommandResult.Success)
				{
					BlockedMode2 blockedMode = ((ryzenSmuCommandResult == null || ryzenSmuCommandResult.Status != RyzenSmuCommandStatus.SmuResponseFailure || !ryzenSmuCommandResult.SmuStatus.HasValue) ? BlockedMode2.TransportAmbiguous : BlockedMode2.CommandRejected);
					return ResolveReasonModel2(versionModel, sourceModel, null, ryzenSmuCommandResult, blockedMode, flag5: false, (blockedMode == BlockedMode2.CommandRejected) ? "The SMU explicitly rejected the command; reboot is required before another test." : "The transport outcome is ambiguous; reboot is required.");
				}
				versionModel.Phase = "Applied";
				versionModel.Result = "CommandAccepted";
				_markerService.EnsureDirectory(versionModel);
				SourceModel7 sourceModel2 = null;
				try
				{
					sourceModel2 = await _selector(cpuNameModel, cancellationToken);
				}
				catch (Exception exception2)
				{
					_exceptionHandler.RunActionString("[AmdPboHardwareQualification] postwrite telemetry failed", exception2);
				}
				float? num2 = sourceModel2?.GetMinimumModelManager4()?.GetMinimumModel32()?.Maximum;
				bool flag4 = CpuNameModelHelper2.IsValidSingle(num.Value, num2, count);
				_exceptionHandler.RunAction("[AmdPboHardwareQualification] postwrite candidate=index3/0x0C; observed_peak_w=" + SetObservedPeakW(num2) + "; " + string.Format("requested_w={0}; effect={1}.", count, flag4 ? "observed" : "unclear"));
				return ResolveReasonModel2(versionModel, sourceModel, sourceModel2, ryzenSmuCommandResult, flag4 ? BlockedMode2.AcceptedAndEffectObserved : BlockedMode2.AcceptedButEffectUnclear, flag4, flag4 ? "Command accepted; expected PPT cap behavior was observed." : "Command accepted; behavioral effect was unclear.");
			}
			return CreateReasonModel2("The generic AM5_V1 PPT mapping did not pass the qualification assertion.", sourceModel);
		}
		object obj3;
		if (sourceModel != null)
		{
			obj3 = sourceModel.GetText3();
			if (obj3 != null)
			{
				goto IL_093d;
			}
		}
		obj3 = "Baseline CPU PPT was insufficient to prove live telemetry and a safe reduction.";
		goto IL_093d;
		IL_093d:
		return CreateReasonModel2((string)obj3, sourceModel);
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 ResolveReasonModel2(VersionModel2 versionModel2, SourceModel7 sourceModel7, SourceModel7 sourceModel72, RyzenSmuCommandResult ryzenSmuCommandResult, BlockedMode2 blockedMode2, bool flag5, string text6)
	{
		versionModel2.Phase = "CompletedRebootRequired";
		versionModel2.Result = blockedMode2.ToString();
		versionModel2.RebootRequired = true;
		_markerService.EnsureDirectory(versionModel2);
		_markerService.EnsureDirectory2(new
		{
			TransactionId = versionModel2.TransactionId,
			TimestampUtc = versionModel2.TimestampUtc,
			BootIdentity = versionModel2.BootIdentity,
			CpuName = versionModel2.CpuName,
			CodeName = versionModel2.CodeName,
			ProtocolGroup = versionModel2.ProtocolGroup,
			Family = versionModel2.Family,
			Model = versionModel2.Model,
			Stepping = versionModel2.Stepping,
			PackageType = versionModel2.PackageType,
			SmuVersion = versionModel2.SmuVersion,
			PmTableVersion = versionModel2.PmTableVersion,
			ObservedBaselinePeakPptWatts = versionModel2.ObservedBaselinePeakPptWatts,
			RequestedPptWatts = versionModel2.RequestedPptWatts,
			Control = versionModel2.Control,
			Mailbox = versionModel2.Mailbox,
			CommandId = versionModel2.CommandId,
			EncodedMilliwatts = versionModel2.EncodedMilliwatts,
			TransportStatus = ryzenSmuCommandResult?.Status.ToString(),
			NativeStatus = ryzenSmuCommandResult?.NativeStatus,
			ReturnedSize = ryzenSmuCommandResult?.ReturnedSize,
			SmuStatus = ryzenSmuCommandResult?.SmuStatus?.ToString(),
			BehavioralVerification = flag5,
			Phase = versionModel2.Phase,
			Result = versionModel2.Result,
			BeforePeakPptWatts = sourceModel7?.GetMinimumModelManager4()?.GetMinimumModel32()?.Maximum,
			AfterPeakPptWatts = sourceModel72?.GetMinimumModelManager4()?.GetMinimumModel32()?.Maximum,
			RebootRequired = versionModel2.RebootRequired
		});
		if ((uint)(blockedMode2 - 3) <= 1u)
		{
			_exceptionHandler.RunAction($"[AmdPboHardwareQualification] postwrite skipped; classification={blockedMode2}; " + "no verification write; no restore write.");
		}
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj = new string[8]
		{
			$"[AmdPboHardwareQualification] result classification={blockedMode2}; requested_w={versionModel2.RequestedPptWatts}; ",
			"before_peak_w=",
			SetObservedPeakW(sourceModel7?.GetMinimumModelManager4()?.GetMinimumModel32()?.Maximum),
			"; after_peak_w=",
			SetObservedPeakW(sourceModel72?.GetMinimumModelManager4()?.GetMinimumModel32()?.Maximum),
			"; transport=",
			null,
			null
		};
		object obj2;
		if (ryzenSmuCommandResult != null)
		{
			obj2 = ryzenSmuCommandResult.Status.ToString();
			if (obj2 != null)
			{
				goto IL_02e1;
			}
		}
		obj2 = "-";
		goto IL_02e1;
		IL_02e1:
		obj[6] = (string)obj2;
		obj[7] = "; reboot_required=true.";
		exceptionHandler.RunAction(string.Concat(obj));
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel2();
		reasonModel.Status = blockedMode2;
		reasonModel.Reason = text6;
		reasonModel.SetUInt32(versionModel2.RequestedPptWatts);
		reasonModel.SetFlag(ryzenSmuCommandResult?.Success ?? false);
		reasonModel.SetFlagBoolean(enabled: true);
		reasonModel.SetFlag2(flag5);
		reasonModel.SetFlag3(enabled: true);
		reasonModel.Before = sourceModel7;
		reasonModel.After = sourceModel72;
		reasonModel.SetRyzenSmuCommandStatus(ryzenSmuCommandResult?.Status);
		reasonModel.SetInt32(ryzenSmuCommandResult?.NativeStatus);
		reasonModel.SetNumber(ryzenSmuCommandResult?.ReturnedSize ?? 0);
		reasonModel.SetRyzenSmuResponseStatus(ryzenSmuCommandResult?.SmuStatus);
		return reasonModel;
	}

	private static BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 CreateReasonModel2(string value, SourceModel7 sourceModel7)
	{
		return new BoosterX.Modules.Common.Utils.Hardware.ReasonModel2
		{
			Status = BlockedMode2.Blocked,
			Reason = value,
			Before = sourceModel7
		};
	}

	private static string SetObservedPeakW(float? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F2", CultureInfo.InvariantCulture);
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		obj = "-";
		goto IL_0030;
		IL_0030:
		return (string)obj;
	}
}
