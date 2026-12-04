using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCoAllCoreQualificationService
{
	private readonly IMarker _marker;

	private readonly Func<CommandModel4, CpuNameModel, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> _selector;

	private readonly Func<string> _factory2;

	private readonly Func<DateTime> _factory3;

	private readonly Func<CpuNameModel, NormalizedCoreIndexModelManager, CpuIdentityModel> _factory4;

	private readonly Func<string> _factory5;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly Action<CommandModel, BoosterX.Modules.Common.Utils.Hardware.ReasonModel> _callback;

	private CpuIdentityModel _cpuIdentityModel;

	private CpuIdentityModel _cpuIdentityModel2;

	private CpuIdentityModel _cpuIdentityModel3;

	private MatchedMode? _matchedMode;

	private DateTime _timestamp;

	private string _text = "unknown";

	private bool _isEnabled;

	internal AmdCoAllCoreQualificationService(IMarker marker = null, Func<CommandModel4, CpuNameModel, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> selector = null, Func<string> selector2 = null, Func<DateTime> selector3 = null, Func<CpuNameModel, NormalizedCoreIndexModelManager, CpuIdentityModel> selector4 = null, Func<string> selector5 = null, ExceptionHandler exceptionHandler = null, Action<CommandModel, BoosterX.Modules.Common.Utils.Hardware.ReasonModel> callback = null)
	{
		bool flag = marker == null && selector == null && selector4 == null;
		_marker = marker ?? MarkerHelper.CreateMarkerService2();
		_selector = selector;
		_factory2 = selector2 ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi);
		_factory3 = selector3 ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		_factory4 = selector4 ?? new Func<CpuNameModel, NormalizedCoreIndexModelManager, CpuIdentityModel>(CreateCpuIdentityModel);
		_factory5 = selector5 ?? (flag ? new Func<string>(GetText2) : null);
		_exceptionHandler = exceptionHandler ?? (flag ? ExceptionHandler._exceptionHandler : ExceptionHandler._exceptionHandler2);
		_callback = callback;
	}

	internal async Task<CommandModel> ResolveCommandModelAsync(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, CoreController32 coreController32, CancellationToken cancellationToken)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCoAllCoreQualification", null);
			CpuIdentityModel cpuIdentityModel;
			if (disposable == null)
			{
				cpuIdentityModel = new CpuIdentityModel
				{
					Failure = "AnotherAmdOperationIsRunning"
				};
			}
			else
			{
				using (disposable)
				{
					cpuIdentityModel = ResolveCpuIdentityModel(cpuNameModel, input1);
				}
			}
			return AmdAllCoreQualificationHelper.ResolveCommandModel(cpuNameModel, input1, cpuIdentityModel, _factory3(), coreController32);
		}
		catch (OperationCanceledException)
		{
			return AmdAllCoreQualificationHelper.ResolveCommandModel(cpuNameModel, input1, new CpuIdentityModel
			{
				Failure = "PreparationCanceled"
			}, _factory3(), coreController32);
		}
		catch (Exception ex2)
		{
			return AmdAllCoreQualificationHelper.ResolveCommandModel(cpuNameModel, input1, new CpuIdentityModel
			{
				Failure = "D5AcquisitionFailed:" + ex2.GetType().Name
			}, _factory3(), coreController32);
		}
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel> ResolveReasonModelAsync(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, bool flag2, Func<CpuNameModel2, bool> selector, CancellationToken cancellationToken, CoreController32 coreController32)
	{
		return await ResolveReasonModelAsyncCommandModel(await ResolveCommandModelAsync(cpuNameModel, input1, coreController32, cancellationToken).ConfigureAwait(continueOnCapturedContext: false), flag2, selector, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel> ResolveReasonModelAsyncCommandModel(CommandModel commandModel, bool flag, Func<CpuNameModel2, bool> selector, CancellationToken cancellationToken)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel;
		try
		{
			reasonModel = await ResolveReasonModelAsync2(commandModel, flag, selector, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel2 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel();
			reasonModel2.SetGuid(commandModel?.GetGuid());
			reasonModel2.Status = (_isEnabled ? BlockedMode2.TransportAmbiguous : BlockedMode2.Blocked);
			reasonModel2.Reason = ((ex is OperationCanceledException) ? "Cancelled" : "Failed") + ":" + ex.GetType().Name;
			reasonModel2.SetFlag(_isEnabled);
			reasonModel2.SetFlag2(_isEnabled);
			reasonModel2.SetFlag5(_isEnabled);
			reasonModel2.SetFlag3(!_isEnabled && ex is OperationCanceledException);
			reasonModel = reasonModel2;
		}
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj = new string[19]
		{
			$"[AmdPboQualification] control=CurveOptimizerAllCore; session={commandModel?.GetGuid()}; transaction={commandModel?.GetGuid()}; ",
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
			null,
			null,
			null,
			null,
			null
		};
		object obj2;
		if (commandModel != null)
		{
			CpuNameModel cpuNameModel = commandModel.GetCpuNameModel();
			if (cpuNameModel != null)
			{
				obj2 = cpuNameModel.CpuName;
				if (obj2 != null)
				{
					goto IL_01db;
				}
			}
		}
		obj2 = "-";
		goto IL_01db;
		IL_033f:
		object obj3;
		obj[12] = (string)obj3;
		obj[13] = "; smu_status=";
		RyzenSmuResponseStatus? nullable = reasonModel.GetNullable7();
		object obj4;
		if (nullable.HasValue)
		{
			obj4 = nullable.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_037f;
			}
		}
		obj4 = "-";
		goto IL_037f;
		IL_02bb:
		object obj5;
		obj[4] = (string)obj5;
		obj[5] = "; before=";
		obj[6] = FormatTextCpuIdentityModel(reasonModel.GetCpuIdentityModel());
		obj[7] = "; after=";
		obj[8] = FormatTextCpuIdentityModel(reasonModel.GetCpuIdentityModel2());
		obj[9] = "; final=";
		obj[10] = FormatTextCpuIdentityModel(reasonModel.GetCpuIdentityModel3());
		obj[11] = "; transport=";
		RyzenSmuCommandStatus? nullable2 = reasonModel.GetNullable6();
		if (nullable2.HasValue)
		{
			obj3 = nullable2.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_033f;
			}
		}
		obj3 = "-";
		goto IL_033f;
		IL_037f:
		obj[14] = (string)obj4;
		obj[15] = "; ";
		MatchedMode? nullable3 = reasonModel.GetNullable();
		object obj6;
		if (nullable3.HasValue)
		{
			obj6 = nullable3.GetValueOrDefault().ToString();
			if (obj6 != null)
			{
				goto IL_03c4;
			}
		}
		obj6 = "-";
		goto IL_03c4;
		IL_03c4:
		obj[16] = $"readback={obj6}; verification={reasonModel.GetFlag9()}; ";
		obj[17] = $"classification={reasonModel.Status}; parameter_writes={(reasonModel.GetFlag() ? 1 : 0)}; ";
		obj[18] = $"reboot_required={reasonModel.GetFlag3()}; reason={reasonModel.Reason}";
		exceptionHandler.RunAction(string.Concat(obj));
		try
		{
			_callback?.Invoke(commandModel, reasonModel);
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdCoAllCoreQualification] Result callback failed", exception);
		}
		return reasonModel;
		IL_01db:
		obj[1] = $"cpu={obj2}; smu=0x{(commandModel?.GetCpuNameModel()?.GetUInt32Manager()?.GetNullable6()).GetValueOrDefault():X8}; mailbox=Rsmu; ";
		obj[2] = string.Format("opcode=0x{0:X2}; encoded_args={1}; ", reasonModel.GetNullable4().GetValueOrDefault(), reasonModel.GetNullable5().HasValue ? $"0x{reasonModel.GetNullable5().Value:X8}" : "-");
		obj[3] = "requested=";
		int? nullable4 = reasonModel.GetNullable3();
		if (nullable4.HasValue)
		{
			obj5 = nullable4.GetValueOrDefault().ToString();
			if (obj5 != null)
			{
				goto IL_02bb;
			}
		}
		obj5 = "-";
		goto IL_02bb;
	}

	internal static async Task<string> FormatTextAsync(IMarker marker, Func<string> selector, ExceptionHandler exceptionHandler)
	{
		ExceptionHandler exceptionHandler2 = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		try
		{
			using (await AmdOperationHelper.RunSynchronizedAsync(CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false))
			{
				AmdCoAllCoreQualificationService amdCoAllCoreQualificationService = new AmdCoAllCoreQualificationService(marker ?? MarkerHelper.CreateMarkerService2(), null, selector, null, null, null, exceptionHandler2);
				string text = amdCoAllCoreQualificationService._factory2();
				if (!string.IsNullOrWhiteSpace(text) && !text.Equals("unknown", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = amdCoAllCoreQualificationService.FormatText(text);
					if (text2 != null)
					{
						exceptionHandler2.RunAction("[AmdCoAllCoreQualification] phase=Recovery; BootIdentity=" + text + "; result=" + text2 + "; hardware_writes=0");
					}
					return text2;
				}
				return "BootIdentityUnavailable";
			}
		}
		catch (Exception ex)
		{
			exceptionHandler2.RunActionString("[AmdCoAllCoreQualification] phase=Recovery; result=Failed; hardware_writes=0", ex);
			return "MarkerRecoveryFailed:" + ex.GetType().Name;
		}
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel> ResolveReasonModelAsync2(CommandModel commandModel, bool flag, Func<CpuNameModel2, bool> selector, CancellationToken cancellationToken)
	{
		if (commandModel == null)
		{
			return ResolveReasonModelCommandModel(null, "SessionMissing", flag2: false, null);
		}
		if (!commandModel.Validate3())
		{
			return ResolveReasonModelCommandModel(commandModel, "SessionAlreadyConsumed", flag2: false, null);
		}
		if (!flag)
		{
			return ResolveReasonModelCommandModel(commandModel, "ExplicitConsentRequired", flag2: false, null);
		}
		if (selector == null)
		{
			return ResolveReasonModelCommandModel(commandModel, "FinalConfirmationCallbackRequired", flag2: false, null);
		}
		if (!commandModel.Validate())
		{
			return ResolveReasonModelCommandModel(commandModel, commandModel.GetText() ?? "PlanNotReady", flag2: false, null);
		}
		if (_factory4 == null)
		{
			return ResolveReasonModelCommandModel(commandModel, "D5ReaderNotBound", flag2: false, null);
		}
		BoosterX.Core.HardwareSensorService hardwareSensorService = ((_selector == null) ? BoosterX.Core.HardwareSensorService.Create(commandModel.GetCpuNameModel()) : null);
		Func<CommandModel4, CpuNameModel, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> func = _selector ?? ((hardwareSensorService == null) ? null : new Func<CommandModel4, CpuNameModel, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>>(hardwareSensorService.ResolveReasonModel3Async));
		if (func == null)
		{
			return ResolveReasonModelCommandModel(commandModel, "AllCoreWriterNotBound", flag2: false, null);
		}
		IDisposable disposable;
		try
		{
			disposable = AmdOperationHelper.RunSynchronized("AmdActionCoAllCoreQualification", null);
		}
		catch (OperationCanceledException ex)
		{
			return ResolveReasonModelCommandModel(commandModel, "OperationCoordinatorUnavailable:" + ex.GetType().Name, flag2: false, null);
		}
		if (disposable != null)
		{
			using (disposable)
			{
				try
				{
					_text = _factory2();
				}
				catch (Exception ex2)
				{
					return ResolveReasonModelCommandModel(commandModel, "BootIdentityReadFailed:" + ex2.GetType().Name, flag2: false, null);
				}
				if (string.IsNullOrWhiteSpace(_text) || _text.Equals("unknown", StringComparison.OrdinalIgnoreCase))
				{
					return ResolveReasonModelCommandModel(commandModel, "BootIdentityUnavailable", flag2: false, null);
				}
				string text = FormatText(_text);
				if (text != null)
				{
					return ResolveReasonModelCommandModel(commandModel, text, flag2: false, null);
				}
				string text2 = _factory5?.Invoke();
				if (text2 != null)
				{
					return ResolveReasonModelCommandModel(commandModel, text2, flag2: false, null);
				}
				if (!AmdAllCoreQualificationHelper.IsValidCommandModel(commandModel))
				{
					return ResolveReasonModelCommandModel(commandModel, "ExactScopeRevalidationFailed", flag2: false, null);
				}
				CpuNameModel2 cpuNameModel = commandModel.GetCpuNameModel2();
				int num = 0;
				while (true)
				{
					cancellationToken.ThrowIfCancellationRequested();
					_cpuIdentityModel = ResolveCpuIdentityModel(commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager());
					string text3 = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(_cpuIdentityModel, commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager(), _text, _factory3());
					if (text3 != null)
					{
						return ResolveReasonModelCommandModel(commandModel, text3, flag2: false, _cpuIdentityModel);
					}
					if (!BoosterX.Core.CpuNameModelHelper.IsValidCpuIdentityModel(commandModel.Baseline, _cpuIdentityModel))
					{
						return ResolveReasonModelCommandModel(commandModel, "D5BaselineDrift", flag2: false, _cpuIdentityModel);
					}
					cpuNameModel.SetCpuIdentityModel(_cpuIdentityModel);
					cpuNameModel.SetReadOnlyDictionary(BoosterX.Core.CpuNameModelHelper.ResolveDictionary(_cpuIdentityModel));
					if (!selector(cpuNameModel))
					{
						return ResolveReasonModelCommandModel(commandModel, "FinalConfirmationDeclined", flag2: false, _cpuIdentityModel);
					}
					if (_factory2() != _text)
					{
						return ResolveReasonModelCommandModel(commandModel, "BootIdentityChangedAfterConsent", flag2: false, _cpuIdentityModel);
					}
					CpuIdentityModel cpuIdentityModel = ResolveCpuIdentityModel(commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager());
					string text4 = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager(), _text, _factory3());
					if (text4 != null)
					{
						return ResolveReasonModelCommandModel(commandModel, text4, flag2: false, _cpuIdentityModel);
					}
					if (BoosterX.Core.CpuNameModelHelper.IsValidCpuIdentityModel(_cpuIdentityModel, cpuIdentityModel))
					{
						break;
					}
					if (num >= 1)
					{
						return ResolveReasonModelCommandModel(commandModel, "D5DriftDuringConsent", flag2: false, cpuIdentityModel);
					}
					_exceptionHandler.RunAction($"[AmdCoAllCoreQualification] SessionId={commandModel.GetGuid()}; phase=ConsentInvalidated; hardware_writes=0");
					num++;
				}
				VersionModel12 versionModel = ResolveVersionModel12(commandModel, _text, cpuNameModel);
				try
				{
					_marker.EnsureDirectory(versionModel);
				}
				catch (Exception ex3)
				{
					return ResolveReasonModelCommandModel(commandModel, "MarkerWriteFailedBeforeCommand:" + ex3.GetType().Name, flag2: false, _cpuIdentityModel);
				}
				if (cancellationToken.IsCancellationRequested)
				{
					IsValidVersionModel12(versionModel, "CancelledBeforeDispatch", "CancelledBeforeDispatch", flag3: false, flag4: false);
					return ResolveReasonModel(commandModel, cpuNameModel);
				}
				versionModel.Phase = "DispatchReady";
				versionModel.CommandAttempted = true;
				versionModel.RebootRequired = true;
				try
				{
					_marker.EnsureDirectory(versionModel);
				}
				catch (Exception ex4)
				{
					return ResolveReasonModelCommandModel(commandModel, "MarkerCommitFailedBeforeDispatch:" + ex4.GetType().Name, flag2: true, _cpuIdentityModel);
				}
				_isEnabled = true;
				string text5 = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(_cpuIdentityModel, commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager(), _factory2(), _factory3());
				if (text5 != null)
				{
					IsValidVersionModel12(versionModel, "CancelledBeforeDispatch", text5, flag3: false, flag4: false);
					return ResolveReasonModelCommandModel(commandModel, text5, flag2: true, _cpuIdentityModel);
				}
				_timestamp = _factory3();
				BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel;
				try
				{
					reasonModel = (await func(commandModel.Command.GetCommandModel4(), commandModel.GetCpuNameModel(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) ?? new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
					{
						Status = BlockedMode4.TransportAmbiguous,
						Reason = "CoWriterReturnedNoOutcome",
						HardwareCommandAttempted = true
					};
				}
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
					{
						Status = BlockedMode4.TransportAmbiguous,
						Reason = "CancellationDuringDispatch",
						HardwareCommandAttempted = true
					};
				}
				catch (Exception ex6)
				{
					reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
					{
						Status = BlockedMode4.TransportAmbiguous,
						Reason = "WriterException:" + ex6.GetType().Name,
						HardwareCommandAttempted = true
					};
				}
				return await ResolveReasonModelAsync3(commandModel, versionModel, reasonModel, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return ResolveReasonModelCommandModel(commandModel, "AnotherAmdOperationIsRunning", flag2: false, null);
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel> ResolveReasonModelAsync3(CommandModel commandModel, VersionModel12 versionModel12, BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel3, CancellationToken cancellationToken)
	{
		await Task.CompletedTask.ConfigureAwait(continueOnCapturedContext: false);
		if (reasonModel3.Status == BlockedMode4.Blocked && !reasonModel3.HardwareCommandAttempted)
		{
			bool flag = IsValidVersionModel12(versionModel12, "BlockedBeforeDispatch", reasonModel3.Reason ?? "BlockedBeforeDispatch", flag3: false, flag4: false);
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel4 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel();
			reasonModel4.Status = BlockedMode2.Blocked;
			reasonModel4.Reason = reasonModel3.Reason ?? "BlockedBeforeDispatch";
			reasonModel4.SetGuid(commandModel.GetGuid());
			reasonModel4.SetInt32(commandModel.GetCommandModel6().GetNullable());
			reasonModel4.SetUInt32(versionModel12.CommandId);
			reasonModel4.SetUInt322(versionModel12.EncodedArgument);
			reasonModel4.SetCpuIdentityModel(_cpuIdentityModel);
			reasonModel4.SetFlag5(enabled: true);
			reasonModel4.SetFlag6(flag);
			return reasonModel4;
		}
		bool flagBoolean;
		MatchedMode? matchedMode;
		if (flagBoolean = reasonModel3.Status == BlockedMode4.Accepted)
		{
			_cpuIdentityModel2 = ResolveCpuIdentityModel(commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager());
			_matchedMode = MatchedModeHelper.ResolveMatchedMode(_cpuIdentityModel, _cpuIdentityModel2, commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager(), _text, commandModel.GetCommandModel6().GetNullable().Value, _timestamp, _factory3());
			matchedMode = _matchedMode;
			if ((matchedMode.GetValueOrDefault() == MatchedMode.Matched) & matchedMode.HasValue)
			{
				_cpuIdentityModel3 = ResolveCpuIdentityModel(commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager());
				_matchedMode = MatchedModeHelper.ResolveMatchedMode(_cpuIdentityModel, _cpuIdentityModel3, commandModel.GetCpuNameModel(), commandModel.GetNormalizedCoreIndexModelManager(), _text, commandModel.GetCommandModel6().GetNullable().Value, _timestamp, _factory3());
			}
		}
		BlockedMode2 blockedMode;
		switch (reasonModel3.Status)
		{
		case BlockedMode4.Blocked:
			blockedMode = BlockedMode2.Blocked;
			break;
		default:
			matchedMode = _matchedMode;
			blockedMode = (((matchedMode.GetValueOrDefault() == MatchedMode.Matched) & matchedMode.HasValue) ? BlockedMode2.AcceptedAndEffectObserved : BlockedMode2.AcceptedButEffectUnclear);
			break;
		case BlockedMode4.CommandRejected:
			blockedMode = BlockedMode2.CommandRejected;
			break;
		case BlockedMode4.TransportAmbiguous:
			blockedMode = BlockedMode2.TransportAmbiguous;
			break;
		}
		BlockedMode2 blockedMode2 = blockedMode;
		bool flag2 = IsValidVersionModel12(versionModel12, "CompletedRebootRequired", blockedMode2.ToString(), flag3: true, flag4: true);
		bool flag3 = IsValidCommandModel(commandModel, versionModel12, blockedMode2, reasonModel3);
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel5 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel();
		reasonModel5.SetCpuIdentityModel(_cpuIdentityModel);
		reasonModel5.SetCpuIdentityModel2(_cpuIdentityModel2);
		reasonModel5.SetCpuIdentityModel3(_cpuIdentityModel3);
		reasonModel5.SetMatchedMode(_matchedMode);
		reasonModel5.Status = blockedMode2;
		string text = reasonModel3.Reason;
		if (text == null)
		{
			ref MatchedMode? matchedMode2 = ref _matchedMode;
			if (matchedMode2.HasValue)
			{
				text = matchedMode2.GetValueOrDefault().ToString();
				if (text != null)
				{
					goto IL_03b9;
				}
			}
			text = blockedMode2.ToString();
		}
		goto IL_03b9;
		IL_03b9:
		reasonModel5.Reason = text;
		reasonModel5.SetGuid(commandModel.GetGuid());
		reasonModel5.SetInt32(commandModel.GetCommandModel6().GetNullable());
		reasonModel5.SetUInt32(versionModel12.CommandId);
		reasonModel5.SetUInt322(versionModel12.EncodedArgument);
		reasonModel5.SetFlag(enabled: true);
		reasonModel5.SetFlagBoolean(flagBoolean);
		reasonModel5.SetFlag2(enabled: true);
		reasonModel5.SetFlag4(reasonModel3.Reason == "CancellationDuringDispatch");
		reasonModel5.SetFlag5(enabled: true);
		reasonModel5.SetFlag6(flag2);
		reasonModel5.SetFlag7(flag3);
		matchedMode = _matchedMode;
		reasonModel5.SetFlag8((matchedMode.GetValueOrDefault() == MatchedMode.Matched) & matchedMode.HasValue);
		reasonModel5.SetRyzenSmuCommandStatus(reasonModel3.TransportStatus);
		reasonModel5.SetRyzenSmuResponseStatus(reasonModel3.SmuStatus);
		reasonModel5.SetInt322(reasonModel3.NativeStatus);
		reasonModel5.SetNumber(reasonModel3.ReturnedSize);
		return reasonModel5;
	}

	private CpuIdentityModel ResolveCpuIdentityModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		try
		{
			return _factory4(cpuNameModel, input1);
		}
		catch (Exception ex)
		{
			_exceptionHandler.RunActionString("[AmdCoAllCoreQualification] D5 acquisition failed; no retry", ex);
			return new CpuIdentityModel
			{
				Failure = ex.GetType().Name
			};
		}
	}

	private VersionModel12 ResolveVersionModel12(CommandModel commandModel, string text, CpuNameModel2 cpuNameModel2)
	{
		return new VersionModel12
		{
			SessionId = commandModel.GetGuid(),
			BootIdentity = text,
			CpuName = cpuNameModel2.CpuName,
			Family = cpuNameModel2.GetNumber(),
			Model = cpuNameModel2.GetNumber2(),
			Stepping = cpuNameModel2.GetNumber3(),
			PackageType = cpuNameModel2.GetNumber4(),
			CodeName = commandModel.GetCpuNameModel().GetMatisseMode(),
			ProtocolGroup = commandModel.GetCpuNameModel().GetAm4V2Mode(),
			SmuVersion = cpuNameModel2.GetUInt32(),
			NormalizedCoreIndex = -1,
			CcdIndex = -1,
			CoreIndexWithinCcd = -1,
			SmuCoreSelector = -1,
			SelectorEvidence = FullCcdContiguousMode.None,
			Control = (MarginKind)0,
			Mailbox = Mp1Mode.Rsmu,
			CommandId = cpuNameModel2.GetUInt322(),
			CandidateMargin = cpuNameModel2.GetNumber5(),
			EncodedArgument = cpuNameModel2.GetUInt323(),
			ConsentScope = cpuNameModel2.Scope,
			TimestampUtc = _factory3(),
			Phase = "IntentRecorded",
			CommandAttempted = false,
			RebootRequired = false,
			Result = "Pending",
			PreviousResult = GetText()
		};
	}

	private string FormatText(string value)
	{
		VersionModel12 versionModel;
		try
		{
			versionModel = _marker.GetVersionModel12();
		}
		catch (Exception ex)
		{
			return "MarkerUnreadable:" + ex.GetType().Name;
		}
		if (versionModel == null)
		{
			return null;
		}
		if (versionModel.Version != 1)
		{
			return "MarkerSchemaUnsupported";
		}
		if (versionModel.Control == (MarginKind)0 && versionModel.CommandId == 7 && versionModel.Mailbox == Mp1Mode.Rsmu && versionModel.NormalizedCoreIndex == -1)
		{
			if (!string.IsNullOrWhiteSpace(versionModel.BootIdentity) && !versionModel.BootIdentity.Equals("unknown", StringComparison.OrdinalIgnoreCase))
			{
				bool flag;
				if ((flag = string.Equals(versionModel.BootIdentity, value, StringComparison.Ordinal)) && versionModel.CommandAttempted && versionModel.RebootRequired)
				{
					_exceptionHandler.RunAction($"[AmdPboRecovery] control=CurveOptimizerAllCore; transaction={versionModel.SessionId}; result=InterruptedCurrentBoot; marker_preserved=true; smu_writes=0");
					return "RebootRequiredAfterPreviousAllCoreAttempt";
				}
				try
				{
					_marker.EnsureDirectory2(new
					{
						RecoveredTimestampUtc = _factory3(),
						SessionId = versionModel.SessionId,
						PreviousBootIdentity = versionModel.BootIdentity,
						CurrentBootIdentity = value,
						CommandId = versionModel.CommandId,
						CandidateMargin = versionModel.CandidateMargin,
						EncodedArgument = versionModel.EncodedArgument,
						PreviousPhase = versionModel.Phase,
						PreviousResult = versionModel.Result,
						CommandAttempted = versionModel.CommandAttempted,
						RebootRequired = versionModel.RebootRequired,
						Result = (flag ? "AbandonedBeforeDispatch" : "RecoveredByReboot"),
						FirmwareAuthorityRestored = !flag,
						FirmwareValuesUnknown = true,
						CurveOptimizerZeroAssumed = false,
						StartupWrites = 0,
						Control = (MarginKind)0,
						Scope = "AllCoreQualification"
					});
					_exceptionHandler.RunAction($"[AmdPboRecovery] control=CurveOptimizerAllCore; transaction={versionModel.SessionId}; evidence_flushed=True; marker_deleted=False; smu_writes=0");
					_marker.DeletePath();
					_exceptionHandler.RunAction(string.Format("[AmdPboRecovery] control=CurveOptimizerAllCore; transaction={0}; result={1}; old_boot={2}; current_boot={3}; evidence_flushed=True; marker_deleted=True; firmware_values=unknown; smu_writes=0", versionModel.SessionId, flag ? "AbandonedBeforeDispatch" : "RecoveredByReboot", versionModel.BootIdentity, value));
					return null;
				}
				catch (Exception ex2)
				{
					return "MarkerRecoveryFailed:" + ex2.GetType().Name;
				}
			}
			return "MarkerBootIdentityMissing";
		}
		return "ForeignQualificationMarker";
	}

	private string GetText()
	{
		try
		{
			VersionModel12 versionModel = _marker.GetVersionModel12();
			object obj;
			if (versionModel != null)
			{
				obj = versionModel.Result;
				if (obj != null)
				{
					goto IL_0021;
				}
			}
			obj = "None";
			goto IL_0021;
			IL_0021:
			return (string)obj;
		}
		catch (Exception)
		{
			return "Unknown";
		}
	}

	private bool IsValidVersionModel12(VersionModel12 versionModel12, string text, string text2, bool flag3, bool flag4)
	{
		versionModel12.Phase = text;
		versionModel12.Result = text2;
		versionModel12.CommandAttempted = flag3;
		versionModel12.RebootRequired = flag4;
		try
		{
			_marker.EnsureDirectory(versionModel12);
			return false;
		}
		catch (Exception)
		{
			return true;
		}
	}

	private bool IsValidCommandModel(CommandModel commandModel, VersionModel12 versionModel12, BlockedMode2 blockedMode2, BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel3)
	{
		try
		{
			_marker.EnsureDirectory2(new
			{
				SessionId = versionModel12.SessionId,
				BootIdentity = versionModel12.BootIdentity,
				CpuName = versionModel12.CpuName,
				CodeName = versionModel12.CodeName,
				ProtocolGroup = versionModel12.ProtocolGroup,
				SmuVersion = versionModel12.SmuVersion,
				Control = versionModel12.Control,
				CommandId = versionModel12.CommandId,
				Mailbox = versionModel12.Mailbox,
				CandidateMargin = versionModel12.CandidateMargin,
				EncodedArgument = versionModel12.EncodedArgument,
				ConsentScope = versionModel12.ConsentScope,
				Transport = reasonModel3.Status.ToString(),
				NativeStatus = reasonModel3.NativeStatus,
				SmuStatus = reasonModel3.SmuStatus?.ToString(),
				ReturnedSize = reasonModel3.ReturnedSize,
				D5Before = _cpuIdentityModel,
				D5After = _cpuIdentityModel2,
				D5AfterValidation = _cpuIdentityModel3,
				D5Comparison = _matchedMode?.ToString(),
				CommandAttempted = versionModel12.CommandAttempted,
				RebootRequired = versionModel12.RebootRequired,
				Status = blockedMode2.ToString(),
				PreviousResult = versionModel12.PreviousResult,
				Eligibility = "AllCoreQualificationOnly",
				SessionPolicy = commandModel.GetCoreController32()?.GetText()
			});
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel ResolveReasonModel(CommandModel commandModel, CpuNameModel2 cpuNameModel2)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel();
		reasonModel.Status = BlockedMode2.Blocked;
		reasonModel.Reason = "CanceledBeforeDispatch. No command was sent.";
		reasonModel.SetGuid(commandModel.GetGuid());
		reasonModel.SetInt32(cpuNameModel2.GetNumber5());
		reasonModel.SetUInt32(cpuNameModel2.GetUInt322());
		reasonModel.SetUInt322(cpuNameModel2.GetUInt323());
		reasonModel.SetCpuIdentityModel(_cpuIdentityModel);
		reasonModel.SetFlag3(enabled: true);
		return reasonModel;
	}

	private static string FormatTextCpuIdentityModel(CpuIdentityModel cpuIdentityModel)
	{
		if (cpuIdentityModel?.Cores != null)
		{
			return string.Join(",", cpuIdentityModel.Cores.OrderBy((PhysicalCoreIndexModel physicalCoreIn12) => physicalCoreIn12.PhysicalCoreIndex).Select(delegate(PhysicalCoreIndexModel physicalCoreIn13)
			{
				object arg = physicalCoreIn13.CcdHardwareId;
				object arg2 = physicalCoreIn13.CoreWithinCcd;
				short? signedInt16Interpretation = physicalCoreIn13.SignedInt16Interpretation;
				object obj;
				if (signedInt16Interpretation.HasValue)
				{
					obj = signedInt16Interpretation.GetValueOrDefault().ToString();
					if (obj != null)
					{
						goto IL_0048;
					}
				}
				obj = "?";
				goto IL_0048;
				IL_0048:
				return $"{arg}:{arg2}={obj}";
			}));
		}
		return "-";
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel ResolveReasonModelCommandModel(CommandModel commandModel, string text, bool flag2, CpuIdentityModel cpuIdentityModel)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel();
		reasonModel.Status = BlockedMode2.Blocked;
		reasonModel.Reason = text;
		reasonModel.SetGuid(commandModel?.GetGuid());
		reasonModel.SetInt32(commandModel?.GetCommandModel6()?.GetNullable());
		reasonModel.SetUInt32(commandModel?.Command?.GetCommandModel4()?.Command);
		reasonModel.SetUInt322((commandModel == null || !(commandModel.Command?.GetCommandModel4()?.GetReadOnlyList()?.Count > 0)) ? null : new uint?(commandModel.Command.GetCommandModel4().GetReadOnlyList()[0]));
		reasonModel.SetCpuIdentityModel(cpuIdentityModel ?? _cpuIdentityModel);
		reasonModel.SetFlag(enabled: false);
		reasonModel.SetFlag5(flag2);
		return reasonModel;
	}

	private CpuIdentityModel CreateCpuIdentityModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		return new AmdCoD5ReadOnlyService().ResolveCpuIdentityModel3(cpuNameModel, input1, _factory2);
	}

	private string GetText2()
	{
		return FirmwareIntentServiceHelper.ResolveCoreController36(_factory2(), null).GetText();
	}
}
