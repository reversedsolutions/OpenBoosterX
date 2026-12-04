using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Core;

internal sealed class AmdCoFirstWriteService
{
	private readonly IMarker _marker;

	private readonly Func<string> _factory;

	private readonly Func<CommandModel4, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> _selector;

	private readonly Func<string> _factory3;

	private readonly Func<DateTime> _factory4;

	private readonly Func<CpuNameModel3, UnknownFirmwareOrRuntimeStateModeManager> _factory5;

	private readonly Func<CpuNameModel3, CancellationToken, Task<UnknownFirmwareOrRuntimeStateModeManager>> _factory6;

	private readonly Func<string, CancellationToken, Task<string>> _factory7;

	private readonly ExceptionHandler _exceptionHandler = ExceptionHandler._exceptionHandler2;

	private readonly Func<CpuIdentityModel> _factory8;

	private CpuIdentityModel _cpuIdentityModel;

	private CpuIdentityModel _cpuIdentityModel2;

	private CpuIdentityModel _cpuIdentityModel3;

	private MatchedMode? _matchedMode;

	private DateTime _timestamp;

	private readonly Action<CoreModel, BoosterX.Modules.Common.Utils.Hardware.ReasonModel5> _callback;

	private string _text = "unknown";

	private bool _isEnabled;

	internal AmdCoFirstWriteService()
	{
		_marker = new MarkerService2();
		_selector = null;
		_factory3 = AmdPboRecoveryHelper.QueryWmi;
		_factory4 = () => DateTime.UtcNow;
		_factory5 = null;
	}

	internal AmdCoFirstWriteService(IMarker marker, Func<CommandModel4, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> selector, Func<string> selector2 = null, Func<DateTime> selector3 = null, Func<CpuNameModel3, UnknownFirmwareOrRuntimeStateModeManager> selector4 = null, Func<string> selector5 = null, Func<CpuNameModel3, CancellationToken, Task<UnknownFirmwareOrRuntimeStateModeManager>> selector6 = null, Func<string, CancellationToken, Task<string>> selector7 = null, ExceptionHandler exceptionHandler = null, Func<CpuIdentityModel> selector8 = null, Action<CoreModel, BoosterX.Modules.Common.Utils.Hardware.ReasonModel5> callback = null)
	{
		_factory = selector5;
		_marker = marker ?? throw new ArgumentNullException("markerStore");
		_selector = selector;
		_factory3 = selector2 ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi);
		_factory4 = selector3 ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		_factory5 = selector4;
		_factory6 = selector6;
		_factory7 = selector7;
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler2;
		_factory8 = selector8;
		_callback = callback;
	}

	private CpuIdentityModel GetCpuIdentityModel()
	{
		try
		{
			return _factory8();
		}
		catch (Exception ex)
		{
			_exceptionHandler.RunActionString("[AmdCoFirstWrite] D5 acquisition failed; no retry", ex);
			return new CpuIdentityModel
			{
				Failure = ex.GetType().Name
			};
		}
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel5> ResolveReasonModel5Async(CoreModel coreModel, bool flag, Func<CpuNameModel3, bool> selector, CancellationToken cancellationToken)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel;
		try
		{
			reasonModel = await ResolveReasonModel5AsyncCoreModel(coreModel, flag, selector, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel2 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel5();
			reasonModel2.SetGuid(coreModel?.GetGuid());
			reasonModel2.Status = (_isEnabled ? BlockedMode2.TransportAmbiguous : BlockedMode2.Blocked);
			reasonModel2.Reason = ((ex is OperationCanceledException) ? "Cancelled" : "Failed") + ":" + ex.GetType().Name;
			reasonModel2.SetFlag(_isEnabled);
			reasonModel2.SetFlag2(_isEnabled);
			reasonModel2.SetFlag5(_isEnabled);
			reasonModel2.SetFlag3(!_isEnabled && ex is OperationCanceledException);
			reasonModel = reasonModel2;
		}
		AmdCoFirstWriteService amdCoFirstWriteService = this;
		string[] obj = new string[9]
		{
			$"status={reasonModel.Status}; reason={reasonModel.Reason}; command_attempted={reasonModel.GetFlag()}; ",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		object arg = reasonModel.GetFlag2();
		RyzenSmuCommandStatus? nullable = reasonModel.GetNullable5();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_01c6;
			}
		}
		obj2 = "unknown";
		goto IL_01c6;
		IL_01c6:
		int? nullable2 = reasonModel.GetNullable7();
		object obj3;
		if (nullable2.HasValue)
		{
			obj3 = nullable2.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_01f3;
			}
		}
		obj3 = "unknown";
		goto IL_01f3;
		IL_01f3:
		obj[1] = $"transport_accepted={arg}; transport={obj2}; native={obj3}; ";
		obj[2] = "smu_status=";
		RyzenSmuResponseStatus? nullable3 = reasonModel.GetNullable6();
		object obj4;
		if (nullable3.HasValue)
		{
			obj4 = nullable3.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_0236;
			}
		}
		obj4 = "unknown";
		goto IL_0236;
		IL_0236:
		obj[3] = (string)obj4;
		obj[4] = "; returned_size=";
		obj[5] = (reasonModel.GetNullable5().HasValue ? reasonModel.GetUInt32().ToString() : "unknown");
		obj[6] = "; ";
		obj[7] = $"absolute_co_effect={reasonModel.GetFlag9()}; effect_provenance={reasonModel.GetText()}; reboot_required={reasonModel.GetFlag3()}; ";
		obj[8] = $"marker_saved={reasonModel.GetFlag6()}; marker_update_failed={reasonModel.GetFlag7()}; evidence_saved={reasonModel.GetFlag8()}";
		amdCoFirstWriteService.ApplyCoreModel(coreModel, "Result", string.Concat(obj));
		try
		{
			_callback?.Invoke(coreModel, reasonModel);
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdCoFirstWrite] Proof persistence failed; experimental admission remains closed", exception);
		}
		return reasonModel;
	}

	private void ApplyCoreModel(CoreModel coreModel, string text, string text2)
	{
		_exceptionHandler.RunAction($"[AmdCoFirstWrite] SessionId={coreModel?.GetGuid()}; BootIdentity={_text}; phase={text}; {text2}");
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel5> ResolveReasonModel5AsyncCoreModel(CoreModel coreModel, bool flag, Func<CpuNameModel3, bool> selector, CancellationToken cancellationToken)
	{
		if (coreModel == null)
		{
			return ResolveReasonModel5CoreModel(null, "SessionMissing", flag2: false);
		}
		if (!coreModel.Validate3())
		{
			return ResolveReasonModel5CoreModel(coreModel, "SessionAlreadyConsumed", flag2: false);
		}
		if (!flag)
		{
			return ResolveReasonModel5CoreModel(coreModel, "ExplicitConsentRequired", flag2: false);
		}
		if (selector == null)
		{
			return ResolveReasonModel5CoreModel(coreModel, "FinalConfirmationCallbackRequired", flag2: false);
		}
		if (!coreModel.Validate())
		{
			return ResolveReasonModel5CoreModel(coreModel, coreModel.GetText() ?? "PlanNotReady", flag2: false);
		}
		if (_selector == null)
		{
			return ResolveReasonModel5CoreModel(coreModel, "CoFirstWriteExecutorNotBound", flag2: false);
		}
		string text2;
		try
		{
			AmdCoFirstWriteService amdCoFirstWriteService = this;
			string text;
			text2 = (text = _factory3());
			amdCoFirstWriteService._text = text;
		}
		catch (Exception ex)
		{
			return ResolveReasonModel5CoreModel(coreModel, "BootIdentityReadFailed:" + ex.GetType().Name, flag2: false);
		}
		if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text2, "unknown", StringComparison.OrdinalIgnoreCase))
		{
			ApplyCoreModel(coreModel, "Preflight", $"cpu={coreModel.GetCpuNameModel().CpuName}; consent={flag}; command_attempted=false");
			CpuNameModel3 cpuNameModel = coreModel.GetCpuNameModel3();
			ApplyCoreModel(coreModel, "Prepared", $"cpu={cpuNameModel.CpuName}; family={cpuNameModel.GetNumber()}; model={cpuNameModel.GetNumber2()}; smu=0x{cpuNameModel.GetUInt32():X8}; " + $"ccd={cpuNameModel.GetNumber6()}; core={cpuNameModel.GetNumber7()}; selector={cpuNameModel.GetNumber8()}; " + $"absolute_margin={cpuNameModel.GetNumber9()}; opcode=0x{cpuNameModel.GetUInt322():X2}; arg=0x{cpuNameModel.GetUInt323():X8}");
			if (_factory8 == null && !selector(cpuNameModel))
			{
				return ResolveReasonModel5CoreModel(coreModel, "FinalConfirmationDeclined", flag2: false);
			}
			if (_factory8 == null)
			{
				ApplyCoreModel(coreModel, "Consent", "explicit=true; final_confirmation=true");
			}
			IDisposable disposable;
			try
			{
				cancellationToken.ThrowIfCancellationRequested();
				disposable = AmdOperationHelper.RunSynchronized("AmdActionCoQualification", null);
				if (disposable == null)
				{
					return ResolveReasonModel5CoreModel(coreModel, "AnotherAmdOperationIsRunning", flag2: false);
				}
			}
			catch (OperationCanceledException)
			{
				return cancellationToken.IsCancellationRequested ? ResolveReasonModel5(coreModel, text2, cpuNameModel) : ResolveReasonModel5CoreModel(coreModel, "OperationCoordinatorUnavailable", flag2: false);
			}
			using (disposable)
			{
				string text3 = FormatText(coreModel, text2);
				if (text3 != null)
				{
					return ResolveReasonModel5CoreModel(coreModel, text3, flag2: false);
				}
				string text4 = _factory?.Invoke();
				if (text4 != null)
				{
					return ResolveReasonModel5CoreModel(coreModel, text4, flag2: false);
				}
				if (!CapabilityUnavailableHelper.IsValidCoreModel(coreModel))
				{
					return ResolveReasonModel5CoreModel(coreModel, "ExactScopeRevalidationFailed", flag2: false);
				}
				if (cancellationToken.IsCancellationRequested)
				{
					return ResolveReasonModel5(coreModel, text2, cpuNameModel);
				}
				string text = ((_factory7 != null) ? (await _factory7(text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : null);
				string text5 = text;
				if (text5 != null)
				{
					return ResolveReasonModel5CoreModel(coreModel, text5, flag2: false);
				}
				cancellationToken.ThrowIfCancellationRequested();
				if (_factory8 != null)
				{
					_cpuIdentityModel = GetCpuIdentityModel();
					int num = 0;
					while (true)
					{
						string text6 = CpuNameModelHelper.FormatTextCpuIdentityModel(_cpuIdentityModel, coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), text2, _factory4());
						if (text6 == null)
						{
							if (_cpuIdentityModel.Cores.Single((PhysicalCoreIndexModel physicalCoreIn4) => physicalCoreIn4.PhysicalCoreIndex == coreModel.Core.NormalizedCoreIndex).SignedInt16Interpretation != cpuNameModel.GetNumber9())
							{
								cpuNameModel.SetCpuIdentityModel(_cpuIdentityModel);
								ApplyCoreModel(coreModel, "D5Before", JsonConvert.SerializeObject2(_cpuIdentityModel));
								if (selector(cpuNameModel))
								{
									cancellationToken.ThrowIfCancellationRequested();
									if (_factory3() != text2)
									{
										return ResolveReasonModel5CoreModel(coreModel, "BootIdentityChangedAfterConsent", flag2: false);
									}
									text = ((_factory7 != null) ? (await _factory7(text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) : null);
									string text7 = text;
									if (text7 == null)
									{
										CpuIdentityModel cpuIdentityModel = GetCpuIdentityModel();
										string text8 = CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), text2, _factory4());
										if (text8 == null)
										{
											bool num2 = CpuNameModelHelper.IsValidCpuIdentityModel(_cpuIdentityModel, cpuIdentityModel);
											_cpuIdentityModel = cpuIdentityModel;
											if (num2)
											{
												break;
											}
											ApplyCoreModel(coreModel, "ConsentInvalidated", "D5 changed; refreshed proposal; hardware_writes=0");
											if (num < 1)
											{
												num++;
												continue;
											}
											return ResolveReasonModel5CoreModel(coreModel, "D5DriftDuringConsent", flag2: false);
										}
										return ResolveReasonModel5CoreModel(coreModel, text8, flag2: false);
									}
									return ResolveReasonModel5CoreModel(coreModel, text7, flag2: false);
								}
								return ResolveReasonModel5CoreModel(coreModel, "FinalConfirmationDeclined", flag2: false);
							}
							return ResolveReasonModel5CoreModel(coreModel, "NoChangeDemonstrated", flag2: false);
						}
						return ResolveReasonModel5CoreModel(coreModel, text6, flag2: false);
					}
					ApplyCoreModel(coreModel, "Consent", "explicit=true; final_confirmation=true; planned_commands=1");
				}
				VersionModel12 versionModel = ResolveVersionModel12(coreModel, text2, cpuNameModel);
				try
				{
					_marker.EnsureDirectory(versionModel);
					ApplyCoreModel(coreModel, "MarkerSaved", "phase=" + versionModel.Phase + "; command_attempted=false; reboot_required=false");
				}
				catch (Exception ex3)
				{
					return ResolveReasonModel5CoreModel(coreModel, "MarkerWriteFailedBeforeCommand:" + ex3.GetType().Name, flag2: false);
				}
				if (cancellationToken.IsCancellationRequested)
				{
					IsValidVersionModel12(versionModel, "CancelledBeforeDispatch", "CancelledBeforeDispatch", flag3: false, flag4: false);
					return ResolveReasonModel5(coreModel, text2, cpuNameModel);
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
					return ResolveReasonModel5CoreModel(coreModel, "MarkerCommitFailedBeforeDispatch:" + ex4.GetType().Name, flag2: true);
				}
				if (_factory8 != null)
				{
					string text9 = CpuNameModelHelper.FormatTextCpuIdentityModel(_cpuIdentityModel, coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), _factory3(), _factory4());
					if (text9 != null)
					{
						IsValidVersionModel12(versionModel, "CancelledBeforeDispatch", text9, flag3: false, flag4: false);
						return ResolveReasonModel5CoreModel(coreModel, text9, flag2: true);
					}
				}
				_isEnabled = true;
				_timestamp = _factory4();
				ApplyCoreModel(coreModel, "Dispatch", $"opcode=0x{cpuNameModel.GetUInt322():X2}; arg=0x{cpuNameModel.GetUInt323():X8}; durable_intent=true; command_attempted=possible");
				BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel;
				try
				{
					reasonModel = (await _selector(coreModel.Command.GetCommandModel4(), coreModel.GetCpuNameModel(), cancellationToken)) ?? new BoosterX.Modules.Common.Utils.Hardware.ReasonModel3
					{
						Status = BlockedMode4.TransportAmbiguous,
						Reason = "CoWriterReturnedNoOutcome"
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
				return await ResolveReasonModel5Async2(coreModel, text2, versionModel, reasonModel, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		return ResolveReasonModel5CoreModel(coreModel, "BootIdentityUnavailable", flag2: false);
	}

	internal static async Task<string> FormatTextAsync(IMarker marker, Func<string> selector, ExceptionHandler exceptionHandler)
	{
		ExceptionHandler exceptionHandler2 = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		try
		{
			using (await AmdOperationHelper.RunSynchronizedAsync(CancellationToken.None))
			{
				AmdCoFirstWriteService amdCoFirstWriteService = new AmdCoFirstWriteService(marker ?? new MarkerService2(), null, selector, null, null, null, null, null, exceptionHandler2);
				string text = amdCoFirstWriteService._factory3();
				string text2 = ((string.IsNullOrWhiteSpace(text) || text.Equals("unknown", StringComparison.OrdinalIgnoreCase)) ? "BootIdentityUnavailable" : amdCoFirstWriteService.FormatText(null, text));
				if (text2 != null)
				{
					exceptionHandler2.RunAction("[AmdCoFirstWrite] phase=Recovery; BootIdentity=" + text + "; result=" + text2 + "; marker_preserved=true; hardware_writes=0");
				}
				return text2;
			}
		}
		catch (Exception ex)
		{
			exceptionHandler2.RunActionString("[AmdCoFirstWrite] phase=Recovery; result=Failed; marker_preserved=true; hardware_writes=0", ex);
			return "MarkerRecoveryFailed:" + ex.GetType().Name;
		}
	}

	private string FormatText(CoreModel coreModel, string text)
	{
		VersionModel12 versionModel;
		try
		{
			versionModel = _marker.GetVersionModel12();
		}
		catch (Exception ex)
		{
			return (!(ex is BoosterXException2 boosterXException) || boosterXException.GetCurrentMode() != CurrentMode.SchemaUnknown) ? ("MarkerUnreadable:" + ex.GetType().Name) : "MarkerSchemaUnsupported";
		}
		if (versionModel == null)
		{
			return null;
		}
		if (versionModel.Version != 1)
		{
			return "MarkerSchemaUnsupported";
		}
		if (!string.IsNullOrWhiteSpace(versionModel.BootIdentity) && !versionModel.BootIdentity.Equals("unknown", StringComparison.OrdinalIgnoreCase))
		{
			bool flag = string.Equals(versionModel.BootIdentity, text, StringComparison.Ordinal);
			_exceptionHandler.RunAction($"[AmdCoFirstWrite] SessionId={versionModel.SessionId}; BootIdentity={versionModel.BootIdentity}; phase=Recovery; " + "original_boot=" + versionModel.BootIdentity + "; new_boot=" + text + "; original_result=" + versionModel.Result + "; " + $"same_boot={flag}; marker_preserved=true; hardware_writes=0");
			if (flag && versionModel.CommandAttempted && versionModel.RebootRequired)
			{
				return "RebootRequiredAfterPreviousAttempt";
			}
			try
			{
				_marker.EnsureDirectory2(new
				{
					RecoveredTimestampUtc = _factory4(),
					SessionId = versionModel.SessionId,
					PreviousBootIdentity = versionModel.BootIdentity,
					CurrentBootIdentity = text,
					CommandId = versionModel.CommandId,
					CandidateMargin = versionModel.CandidateMargin,
					EncodedArgument = versionModel.EncodedArgument,
					PreviousPhase = versionModel.Phase,
					PreviousResult = versionModel.Result,
					CommandAttempted = versionModel.CommandAttempted,
					RebootRequired = versionModel.RebootRequired,
					Result = (flag ? "AbandonedBeforeDispatch" : "RecoveredByReboot"),
					StartupWrites = 0
				});
				if (!flag && _marker is MarkerService2)
				{
					AmdCoSessionService2.ApplyGuid(versionModel.SessionId, versionModel.BootIdentity, text);
				}
				_marker.DeletePath();
				_exceptionHandler.RunAction($"[AmdCoFirstWrite] SessionId={versionModel.SessionId}; BootIdentity={versionModel.BootIdentity}; phase=Recovery; " + "new_boot=" + text + "; original_result=" + versionModel.Result + "; result=" + (flag ? "AbandonedBeforeDispatch" : "RecoveredByReboot") + "; evidence_saved=true; original_evidence_preserved=true; marker_deleted=true; latch_released=true; hardware_writes=0");
			}
			catch (Exception ex2)
			{
				_exceptionHandler.RunActionString($"[AmdCoFirstWrite] SessionId={versionModel.SessionId}; BootIdentity={versionModel.BootIdentity}; phase=Recovery; new_boot={text}; result=Failed; latch_released=false; hardware_writes=0", ex2);
				return "MarkerRecoveryFailed:" + ex2.GetType().Name;
			}
			return null;
		}
		return "MarkerBootIdentityMissing";
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel5> ResolveReasonModel5Async2(CoreModel coreModel, string text, VersionModel12 versionModel12, BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel3, CancellationToken cancellationToken)
	{
		if (reasonModel3.Status == BlockedMode4.Blocked && !reasonModel3.HardwareCommandAttempted)
		{
			IsValidVersionModel12(versionModel12, "BlockedBeforeDispatch", reasonModel3.Reason ?? "BlockedBeforeDispatch", flag3: false, flag4: false);
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel4 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel5();
			reasonModel4.Status = BlockedMode2.Blocked;
			reasonModel4.Reason = reasonModel3.Reason ?? "BlockedBeforeDispatch";
			reasonModel4.SetGuid(coreModel.GetGuid());
			reasonModel4.SetInt32(coreModel.Command?.GetControlModel()?.Margin);
			reasonModel4.SetUInt32(versionModel12.EncodedArgument);
			reasonModel4.SetFlag(enabled: false);
			reasonModel4.SetFlag2(enabled: false);
			reasonModel4.SetFlag5(enabled: true);
			return reasonModel4;
		}
		bool flag = reasonModel3.Status == BlockedMode4.Accepted;
		bool flag2 = false;
		string text2 = UnknownFirmwareOrRuntimeStateMode.None.ToString();
		string text3 = null;
		if (flag && _factory8 != null)
		{
			_cpuIdentityModel2 = GetCpuIdentityModel();
			_matchedMode = CpuNameModelHelper.ResolveMatchedMode(_cpuIdentityModel, _cpuIdentityModel2, coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), text, coreModel.Core.NormalizedCoreIndex, coreModel.Command.GetControlModel().Margin, _timestamp);
			ApplyCoreModel(coreModel, "D5After", $"comparison={_matchedMode}; parameter_writes=1; {JsonConvert.SerializeObject2(_cpuIdentityModel2)}");
			MatchedMode? matchedMode = _matchedMode;
			if (!((matchedMode.GetValueOrDefault() == MatchedMode.Matched) & matchedMode.HasValue))
			{
				text3 = $"D5={_matchedMode}; ValidationNotRun";
			}
		}
		AmdCoFirstWriteService amdCoFirstWriteService;
		string[] obj;
		object obj2;
		if (flag)
		{
			if (_factory8 != null)
			{
				MatchedMode? matchedMode = _matchedMode;
				if (!((matchedMode.GetValueOrDefault() == MatchedMode.Matched) & matchedMode.HasValue))
				{
					goto IL_04f2;
				}
			}
			if (_factory5 != null || _factory6 != null)
			{
				amdCoFirstWriteService = this;
				obj = new string[9] { "transport=", null, null, null, null, null, null, null, null };
				RyzenSmuCommandStatus? transportStatus = reasonModel3.TransportStatus;
				if (transportStatus.HasValue)
				{
					obj2 = transportStatus.GetValueOrDefault().ToString();
					if (obj2 != null)
					{
						goto IL_02b8;
					}
				}
				obj2 = "unknown";
				goto IL_02b8;
			}
		}
		goto IL_04f2;
		IL_02f5:
		object obj3;
		obj[3] = (string)obj3;
		obj[4] = "; smu_status=";
		RyzenSmuResponseStatus? smuStatus = reasonModel3.SmuStatus;
		object obj4;
		if (smuStatus.HasValue)
		{
			obj4 = smuStatus.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_0338;
			}
		}
		obj4 = "unknown";
		goto IL_0338;
		IL_04f2:
		if (_factory8 != null)
		{
			MatchedMode? matchedMode = _matchedMode;
			if ((matchedMode.GetValueOrDefault() == MatchedMode.Matched) & matchedMode.HasValue)
			{
				_cpuIdentityModel3 = GetCpuIdentityModel();
				_matchedMode = CpuNameModelHelper.ResolveMatchedMode(_cpuIdentityModel, _cpuIdentityModel3, coreModel.GetCpuNameModel(), coreModel.GetNormalizedCoreIndexModelManager(), text, coreModel.Core.NormalizedCoreIndex, coreModel.Command.GetControlModel().Margin, _timestamp);
				ApplyCoreModel(coreModel, "D5AfterValidation", $"comparison={_matchedMode}; parameter_writes=1; {JsonConvert.SerializeObject2(_cpuIdentityModel3)}");
				text3 += $"; D5AfterValidation={_matchedMode}";
				flag2 = false;
			}
		}
		BlockedMode2 blockedMode = reasonModel3.Status switch
		{
			BlockedMode4.Blocked => BlockedMode2.TransportAmbiguous, 
			BlockedMode4.CommandRejected => BlockedMode2.CommandRejected, 
			BlockedMode4.TransportAmbiguous => BlockedMode2.TransportAmbiguous, 
			_ => flag2 ? BlockedMode2.AcceptedAndEffectObserved : BlockedMode2.AcceptedButEffectUnclear, 
		};
		bool flag3 = IsValidVersionModel12(versionModel12, "CompletedRebootRequired", blockedMode.ToString(), flag3: true, flag4: true);
		bool flag4 = IsValidCoreModel(coreModel, versionModel12, blockedMode, reasonModel3, flag2, text2, text3);
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel5 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel5();
		reasonModel5.SetCpuIdentityModel(_cpuIdentityModel);
		reasonModel5.SetCpuIdentityModel2(_cpuIdentityModel2);
		reasonModel5.SetCpuIdentityModel3(_cpuIdentityModel3);
		reasonModel5.SetMatchedMode(_matchedMode);
		reasonModel5.Status = blockedMode;
		reasonModel5.Reason = text3 ?? reasonModel3.Reason ?? blockedMode.ToString();
		reasonModel5.SetGuid(coreModel.GetGuid());
		reasonModel5.SetInt32(coreModel.Command?.GetControlModel()?.Margin);
		reasonModel5.SetUInt32(versionModel12.EncodedArgument);
		reasonModel5.SetFlag(enabled: true);
		reasonModel5.SetFlagBoolean(flag);
		reasonModel5.SetFlag2(enabled: true);
		reasonModel5.SetFlag4(reasonModel3.Reason == "CancellationDuringDispatch");
		reasonModel5.SetFlag5(enabled: true);
		reasonModel5.SetFlag6(flag3);
		reasonModel5.SetFlag7(flag4);
		reasonModel5.SetFlag8(flag2);
		reasonModel5.SetText(text2);
		reasonModel5.SetRyzenSmuCommandStatus(reasonModel3.TransportStatus);
		reasonModel5.SetRyzenSmuResponseStatus(reasonModel3.SmuStatus);
		reasonModel5.SetInt322(reasonModel3.NativeStatus);
		reasonModel5.SetNumber(reasonModel3.ReturnedSize);
		return reasonModel5;
		IL_0338:
		obj[5] = (string)obj4;
		obj[6] = "; returned_size=";
		obj[7] = (reasonModel3.TransportStatus.HasValue ? reasonModel3.ReturnedSize.ToString() : "unknown");
		obj[8] = "; transport_accepted=true";
		amdCoFirstWriteService.ApplyCoreModel(coreModel, "VerificationStart", string.Concat(obj));
		try
		{
			UnknownFirmwareOrRuntimeStateModeManager unknownFirmwareOrRuntimeStateModeManager = ((_factory6 == null) ? _factory5(coreModel.GetCpuNameModel3()) : (await _factory6(coreModel.GetCpuNameModel3(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
			text3 = unknownFirmwareOrRuntimeStateModeManager?.GetText();
			flag2 = unknownFirmwareOrRuntimeStateModeManager?.Validate() ?? false;
			text2 = (unknownFirmwareOrRuntimeStateModeManager?.GetUnknownFirmwareOrRuntimeStateMode() ?? UnknownFirmwareOrRuntimeStateMode.None).ToString();
		}
		catch (Exception ex)
		{
			flag2 = false;
			text2 = UnknownFirmwareOrRuntimeStateMode.RuntimeValidationOnly.ToString();
			text3 = "RuntimeValidation=" + ((ex is OperationCanceledException) ? "Cancelled" : "EvidenceInsufficient") + "; " + ex.GetType().Name + "; AbsoluteCoEffectUnverified";
		}
		ApplyCoreModel(coreModel, "VerificationResult", $"{text3}; absolute_co_effect={flag2}");
		goto IL_04f2;
		IL_02b8:
		obj[1] = (string)obj2;
		obj[2] = "; native=";
		int? nativeStatus = reasonModel3.NativeStatus;
		if (nativeStatus.HasValue)
		{
			obj3 = nativeStatus.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_02f5;
			}
		}
		obj3 = "unknown";
		goto IL_02f5;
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

	private bool IsValidCoreModel(CoreModel coreModel, VersionModel12 versionModel12, BlockedMode2 blockedMode2, BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel3, bool flag4, string text5, string text6)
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
				NormalizedCoreIndex = versionModel12.NormalizedCoreIndex,
				CcdIndex = versionModel12.CcdIndex,
				CoreIndexWithinCcd = versionModel12.CoreIndexWithinCcd,
				SmuCoreSelector = versionModel12.SmuCoreSelector,
				CommandId = versionModel12.CommandId,
				Mailbox = versionModel12.Mailbox,
				CandidateMargin = versionModel12.CandidateMargin,
				EncodedArgument = versionModel12.EncodedArgument,
				ConsentScope = versionModel12.ConsentScope,
				Transport = reasonModel3.Status.ToString(),
				NativeStatus = reasonModel3.NativeStatus,
				SmuStatus = reasonModel3.SmuStatus?.ToString(),
				ReturnedSize = reasonModel3.ReturnedSize,
				Effect = flag4,
				EffectProvenance = text5,
				VerificationEvidence = text6,
				D5Before = _cpuIdentityModel,
				D5After = _cpuIdentityModel2,
				D5AfterValidation = _cpuIdentityModel3,
				D5Comparison = _matchedMode?.ToString(),
				CommandAttempted = versionModel12.CommandAttempted,
				RebootRequired = versionModel12.RebootRequired,
				Status = blockedMode2.ToString(),
				PreviousResult = versionModel12.PreviousResult,
				Eligibility = "QualificationOnly"
			});
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private VersionModel12 ResolveVersionModel12(CoreModel coreModel, string text, CpuNameModel3 cpuNameModel3)
	{
		return new VersionModel12
		{
			SessionId = coreModel.GetGuid(),
			BootIdentity = text,
			CpuName = cpuNameModel3.CpuName,
			Family = cpuNameModel3.GetNumber(),
			Model = cpuNameModel3.GetNumber2(),
			Stepping = cpuNameModel3.GetNumber3(),
			PackageType = cpuNameModel3.GetNumber4(),
			CodeName = coreModel.GetCpuNameModel().GetMatisseMode(),
			ProtocolGroup = coreModel.GetCpuNameModel().GetAm4V2Mode(),
			SmuVersion = cpuNameModel3.GetUInt32(),
			NormalizedCoreIndex = cpuNameModel3.GetNumber5(),
			CcdIndex = cpuNameModel3.GetNumber6(),
			CoreIndexWithinCcd = cpuNameModel3.GetNumber7(),
			SmuCoreSelector = cpuNameModel3.GetNumber8(),
			SelectorEvidence = coreModel.Core.SelectorEvidence,
			Control = (MarginKind)1,
			Mailbox = Mp1Mode.Rsmu,
			CommandId = cpuNameModel3.GetUInt322(),
			CandidateMargin = cpuNameModel3.GetNumber9(),
			EncodedArgument = cpuNameModel3.GetUInt323(),
			ConsentScope = cpuNameModel3.Scope,
			TimestampUtc = _factory4(),
			Phase = "IntentRecorded",
			CommandAttempted = false,
			RebootRequired = false,
			Result = "Pending",
			PreviousResult = GetText()
		};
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

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 ResolveReasonModel5(CoreModel coreModel, string text, CpuNameModel3 cpuNameModel3)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel5();
		reasonModel.Status = BlockedMode2.Blocked;
		reasonModel.Reason = "CanceledBeforeDispatch. No command was sent.";
		reasonModel.SetGuid(coreModel.GetGuid());
		reasonModel.SetInt32(cpuNameModel3.GetNumber9());
		reasonModel.SetUInt32(cpuNameModel3.GetUInt323());
		reasonModel.SetFlag(enabled: false);
		reasonModel.SetFlag2(enabled: false);
		reasonModel.SetFlag3(enabled: true);
		return reasonModel;
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 ResolveReasonModel5CoreModel(CoreModel coreModel, string text, bool flag2)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel5();
		reasonModel.Status = BlockedMode2.Blocked;
		reasonModel.Reason = text;
		reasonModel.SetCpuIdentityModel(_cpuIdentityModel);
		reasonModel.SetMatchedMode((text == "NoChangeDemonstrated") ? new MatchedMode?(MatchedMode.NoChangeDemonstrated) : _matchedMode);
		reasonModel.SetGuid(coreModel?.GetGuid());
		reasonModel.SetInt32(coreModel?.Command?.GetControlModel()?.Margin);
		reasonModel.SetUInt32((coreModel == null || !(coreModel.Command?.GetCommandModel4()?.GetReadOnlyList()?.Count > 0)) ? null : new uint?(coreModel.Command.GetCommandModel4().GetReadOnlyList()[0]));
		reasonModel.SetFlag(enabled: false);
		reasonModel.SetFlag2(enabled: false);
		reasonModel.SetFlag5(flag2);
		return reasonModel;
	}
}
