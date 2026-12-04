using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCoSessionService
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly CoRuntimeSessionService _coRuntimeSessionService;

	private readonly Func<string> _factory;

	private readonly Func<string> _factory2;

	private readonly Func<CommandModel4, CancellationToken, Task<bool>> _factory3;

	private Func<CpuIdentityModel> _selector;

	private Func<CommandModel4, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> _factory5;

	private Func<string, string> _factory6;

	private Func<bool> _factory7;

	private CpuNameModel _cpuNameModel;

	private NormalizedCoreIndexModelManager __value;

	private PolicyIdModel _policyIdModel;

	private SessionIdModel _sessionIdModel;

	private IReadOnlyDictionary<string, int> _readOnlyDictionary;

	private Func<CpuIdentityModel> _factory8;

	private DateTime _dateTime;

	private readonly Dictionary<string, int> _cache = new Dictionary<string, int>();

	private int _count;

	internal AmdCoSessionService(CoRuntimeSessionService coRuntimeSessionService = null, Func<string> selector = null, Func<CommandModel4, CancellationToken, Task<bool>> selector2 = null, Func<string> selector3 = null)
	{
		_coRuntimeSessionService = coRuntimeSessionService ?? new CoRuntimeSessionService();
		_factory = selector ?? new Func<string>(AmdCpuStabilityHelper.QueryWmi);
		_factory3 = selector2;
		_factory2 = selector3;
	}

	internal bool Validate()
	{
		return _sessionIdModel?.Active ?? false;
	}

	internal string GetText()
	{
		return _sessionIdModel?.SessionId?.ToString();
	}

	internal string GetText2()
	{
		return _policyIdModel?.Purpose;
	}

	internal TimeSpan GetTimeSpan()
	{
		return _policyIdModel?.MaximumDuration ?? TimeSpan.Zero;
	}

	internal SessionIdModel GetSessionIdModel()
	{
		return _sessionIdModel;
	}

	internal static void ApplyCoRuntimeSessionService(CoRuntimeSessionService coRuntimeSessionService, Func<string> selector)
	{
		if (coRuntimeSessionService == null)
		{
			coRuntimeSessionService = new CoRuntimeSessionService();
		}
		try
		{
			BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel = coRuntimeSessionService.ReadFile();
			if (!reasonModel.Validate())
			{
				AppLogger.Info("[AmdCoSession] recovery=Unreadable; journal_preserved=true; parameter_writes=0");
				return;
			}
			SessionIdModel sessionIdModel = reasonModel.Value;
			if (sessionIdModel == null || !sessionIdModel.SessionId.HasValue)
			{
				return;
			}
			string text = (selector ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi))();
			if (!AmdPboRecoveryHelper.Matches(text))
			{
				return;
			}
			if (text != sessionIdModel.BootIdentity)
			{
				coRuntimeSessionService.RunAction(new
				{
					Phase = "RecoveredByReboot",
					Original = sessionIdModel,
					NewBoot = text,
					ParameterWrites = 0,
					AppliedVectorUnknown = true
				});
				AppLogger.Info($"[AmdCoSession] recovery=RecoveredByReboot; session={sessionIdModel.SessionId}; original_boot={sessionIdModel.BootIdentity}; boot={text}; original_writes={sessionIdModel.ParameterWrites}; parameter_writes=0; applied_vector=unknown");
				return;
			}
			if (sessionIdModel.Active && !sessionIdModel.RebootRequired && !sessionIdModel.PendingTransactionId.HasValue && sessionIdModel.ParameterWrites == 0 && sessionIdModel.VerifiedChanges == 0 && !sessionIdModel.AutoCoSessionId.HasValue && !sessionIdModel.LastAppliedUtc.HasValue && string.IsNullOrWhiteSpace(sessionIdModel.StopReason))
			{
				Dictionary<string, int> verifiedValues = sessionIdModel.VerifiedValues;
				if (verifiedValues != null && verifiedValues.Count > 0 && sessionIdModel.AcceptedValues?.Count == sessionIdModel.VerifiedValues.Count && sessionIdModel.VerifiedValues.All((KeyValuePair<string, int> keyValuePair55) => sessionIdModel.AcceptedValues.TryGetValue(keyValuePair55.Key, out var value) && value == keyValuePair55.Value))
				{
					coRuntimeSessionService.RunAction(new
					{
						Phase = "RecoveredUnstartedSession",
						Original = sessionIdModel,
						ParameterWrites = 0
					});
					AppLogger.Info($"[AmdCoSession] recovery=RecoveredUnstartedSession; session={sessionIdModel.SessionId}; parameter_writes=0; hardware_writes=0");
					return;
				}
			}
			if (sessionIdModel.Active || sessionIdModel.PendingTransactionId.HasValue)
			{
				sessionIdModel.Active = false;
				sessionIdModel.RebootRequired = true;
				sessionIdModel.StopReason = "ProcessRestartRequiresReboot";
				coRuntimeSessionService.ApplySessionIdModel(sessionIdModel);
				AppLogger.Info($"[AmdCoSession] recovery=RebootRequired; session={sessionIdModel.SessionId}; parameter_writes=0; original_vector_preserved=true");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCoSession] Recovery failed; original journal preserved; parameter_writes=0", exception);
		}
	}

	internal void ApplyCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, Func<CpuIdentityModel> selector, Func<CommandModel4, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel3>> selector2, Func<string, string> selector3, Func<bool> selector4)
	{
		if (Validate())
		{
			throw new InvalidOperationException("ActiveCoSessionCannotBeRebound");
		}
		_cpuNameModel = cpuNameModel;
		__value = input1;
		_selector = selector;
		_factory5 = selector2;
		_factory6 = selector3;
		_factory7 = selector4;
	}

	internal string FormatText(string value)
	{
		if (_selector != null && _factory5 != null && _factory6 != null && _factory7 != null)
		{
			if (_factory7())
			{
				return "AmdCoRebootBeforeNextCheck";
			}
			string text = _factory6(value);
			if (text != null)
			{
				return text;
			}
			BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel = _coRuntimeSessionService.ReadFile();
			if (!reasonModel.Validate())
			{
				return "AmdCoSessionJournalUnavailable";
			}
			if (Validate())
			{
				SessionIdModel value2 = reasonModel.Value;
				if (value2 != null && value2.Active && reasonModel.Value.SessionId != _sessionIdModel.SessionId)
				{
					return "AmdCoSessionRecoveryRequired";
				}
			}
			SessionIdModel value3 = reasonModel.Value;
			if (value3 != null && value3.BootIdentity == _factory() && (value3.PendingTransactionId.HasValue || value3.RebootRequired || (value3.Active && !Validate())))
			{
				return "AmdCoSessionRecoveryRequired";
			}
			string text2 = _factory2?.Invoke();
			if (text2 == "AmdPboProductStartupCurveOptimizerPending" && value == "AutoCO" && Validate() && _sessionIdModel.SessionId.HasValue)
			{
				Guid? guid = reasonModel.Value?.SessionId;
				Guid? sessionId = _sessionIdModel.SessionId;
				if (guid.HasValue == sessionId.HasValue && (!guid.HasValue || guid.GetValueOrDefault() == sessionId.GetValueOrDefault()) && reasonModel.Value?.BootIdentity == _sessionIdModel.BootIdentity)
				{
					SessionIdModel value4 = reasonModel.Value;
					if (value4 != null && value4.Active && !reasonModel.Value.RebootRequired && !reasonModel.Value.PendingTransactionId.HasValue)
					{
						return null;
					}
				}
			}
			if (text2 == "AmdPboProductStartupAutoCoResumeRequired" && Validate() && value == "AutoCO")
			{
				VerifiedComputationFailuModel verifiedComputationFailuModel = new SessionService().GetVerifiedComputationFailuModel();
				BootIdentityModel2 bootIdentityModel = new BootIdentityModel2
				{
					BootIdentity = _sessionIdModel.BootIdentity,
					CpuKey = _sessionIdModel.CpuKey,
					Source = BoosterX.UI.UnavailableMode.RuntimeSessionStore,
					Values = new Dictionary<string, int>(_sessionIdModel.VerifiedValues ?? new Dictionary<string, int>())
				};
				Guid? sessionId = verifiedComputationFailuModel?.SessionId;
				Guid? guid = _sessionIdModel.AutoCoSessionId;
				if (sessionId.HasValue == guid.HasValue && (!sessionId.HasValue || sessionId.GetValueOrDefault() == guid.GetValueOrDefault()) && verifiedComputationFailuModel.CpuKey == _sessionIdModel.CpuKey && !verifiedComputationFailuModel.RebootRequired && (verifiedComputationFailuModel.BootIdentity == _sessionIdModel.BootIdentity || AmdAutoCoRecoveryHelper.IsValidVerifiedComputationFailuModel2(verifiedComputationFailuModel, bootIdentityModel)))
				{
					return null;
				}
			}
			return text2;
		}
		return "AmdCoSessionBackendUnavailable";
	}

	internal string FormatTextPolicyIdModel(PolicyIdModel policyIdModel, Func<CpuIdentityModel, bool> selector)
	{
		return FormatText5(policyIdModel, selector, flag2: false, null);
	}

	internal string FormatText2(PolicyIdModel policyIdModel)
	{
		return FormatText5(policyIdModel, null, flag2: true, null);
	}

	internal string FormatText3(PolicyIdModel policyIdModel, VerifiedComputationFailuModel input1)
	{
		return FormatText5(policyIdModel, null, flag2: true, input1);
	}

	private string FormatText4(PolicyIdModel policyIdModel)
	{
		if (policyIdModel?.Purpose != "AutoCO")
		{
			return "AmdCoSessionScopeInvalid";
		}
		string text = AmdCoSessionService2.FormatTextCpuNameModel(_cpuNameModel, __value);
		if (text != null && !(policyIdModel.ReviewedEvidenceId != text))
		{
			return null;
		}
		return "AmdAutoPlatformUnqualified";
	}

	private string FormatText5(PolicyIdModel policyIdModel, Func<CpuIdentityModel, bool> selector, bool flag2, VerifiedComputationFailuModel input3)
	{
		if (Validate())
		{
			return "AmdCoSessionAlreadyOpen";
		}
		if (flag2)
		{
			string text = FormatText4(policyIdModel);
			if (text != null)
			{
				return text;
			}
		}
		string text2 = FormatText(policyIdModel?.Purpose);
		if (text2 != null && !ValidateString(text2, policyIdModel, input3))
		{
			return text2;
		}
		MinimumModel2 range = AmdPboProductBlockBusyHelper.ResolveControlModel2CpuNameModel(_cpuNameModel, AmdPboControl.CurveOptimizerPerCore, null, null, flag4: false, null).Range;
		bool flag3;
		if (!(flag3 = policyIdModel == null || policyIdModel.Activation != (ActivationKind)1 || string.IsNullOrWhiteSpace(policyIdModel.ReviewedEvidenceId) || policyIdModel.AllowsAllCoreOpcode || policyIdModel.AllowedCores.Count == 0 || policyIdModel.AllowedCores.Distinct().Count() != policyIdModel.AllowedCores.Count || policyIdModel.AllowedCores.Any((int value33) => !__value.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore53) => normalizedCore53.NormalizedCoreIndex == value33)) || range == null || !range.ContainsItem(policyIdModel.MinimumMargin) || !range.ContainsItem(policyIdModel.MaximumMargin) || policyIdModel.MinimumMargin > policyIdModel.MaximumMargin))
		{
			int maximumSessionAttempts = policyIdModel.MaximumSessionAttempts;
			bool flag4 = ((maximumSessionAttempts < 1 || maximumSessionAttempts > 512) ? true : false);
			flag3 = flag4;
		}
		bool flag5;
		if (!(flag5 = flag3))
		{
			int maximumSessionAttempts = policyIdModel.MaximumAttemptsPerCore;
			bool flag4 = ((maximumSessionAttempts < 1 || maximumSessionAttempts > 128) ? true : false);
			flag5 = flag4;
		}
		if (!flag5 && !(policyIdModel.MaximumDuration <= TimeSpan.Zero) && !(policyIdModel.MaximumDuration > ((policyIdModel.Purpose == "AutoCO") ? AlgorithmVersionModel._duration : TimeSpan.FromHours(4.0))))
		{
			using (IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCoSession", null))
			{
				if (disposable == null)
				{
					return "AnotherAmdOperationIsRunning";
				}
				string text3 = _factory();
				if (!AmdPboRecoveryHelper.Matches(text3))
				{
					return "BootIdentityUnavailable";
				}
				CpuIdentityModel cpuIdentityModel = _selector();
				text2 = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, _cpuNameModel, __value, text3, DateTime.UtcNow);
				if (text2 != null)
				{
					return text2;
				}
				IReadOnlyList<ControlModelManager> readOnlyList = MixedCoVectorHelper.ResolveControlModelManager(_cpuNameModel, __value, BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel));
				if (readOnlyList.Count != __value.GetReadOnlyList().Count || readOnlyList.Any((ControlModelManager controlModelMa21) => !controlModelMa21.GetFlag() || !controlModelMa21.GetFlag2()))
				{
					return "AmdPboProductBlockRangeUnknown";
				}
				VerifiedComputationFailuModel verifiedComputationFailuModel = input3;
				Dictionary<string, int> dictionary;
				if (verifiedComputationFailuModel != null)
				{
					BootIdentityModel2 preSessionAppliedVector = verifiedComputationFailuModel.PreSessionAppliedVector;
					if (preSessionAppliedVector != null)
					{
						dictionary = preSessionAppliedVector.Values;
						if (dictionary != null)
						{
							goto IL_02ba;
						}
					}
				}
				dictionary = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel);
				goto IL_02ba;
				IL_02ba:
				Dictionary<string, int> dictionary2 = dictionary;
				if (input3 != null)
				{
					IReadOnlyList<ControlModelManager> readOnlyList2 = MixedCoVectorHelper.ResolveControlModelManager(_cpuNameModel, __value, dictionary2);
					if (readOnlyList2.Count != __value.GetReadOnlyList().Count || readOnlyList2.Any((ControlModelManager controlModelMa22) => !controlModelMa22.GetFlag() || !controlModelMa22.GetFlag2()))
					{
						return "AmdPboProductBlockRangeUnknown";
					}
				}
				if (input3 != null)
				{
					BootIdentityModel2 bootIdentityModel = new BootIdentityModel2
					{
						BootIdentity = text3,
						CpuKey = BoosterX.Core.CpuNameModelHelper2.FormatText(_cpuNameModel),
						Source = BoosterX.UI.UnavailableMode.D5Readback,
						Values = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel)
					};
					VerifiedComputationFailuModel input4 = input3;
					CpuNameModel cpuNameModel = _cpuNameModel;
					NormalizedCoreIndexModelManager _value = __value;
					VersionModelManager2 versionModelManager = new VersionModelManager2();
					versionModelManager.SetFlag(enabled: true);
					versionModelManager.SetText(text3);
					versionModelManager.SetVersionModel15(VersionModel15.GetInstance());
					versionModelManager.SetBootIdentityModel2(bootIdentityModel);
					versionModelManager.SetFlag2(enabled: true);
					versionModelManager.SetCSummitCPUModeManager(AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(_cpuNameModel, __value, null).First((CSummitCPUModeManager cSummitCPUMode23) => cSummitCPUMode23.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore));
					versionModelManager.SetAmdAutoCoOption(input3.SearchTier);
					CanResumeModel canResumeModel = AmdAutoCoRecoveryHelper.ResolveCanResumeModelVerifiedComputationFailuModel(input4, cpuNameModel, _value, versionModelManager);
					if (!canResumeModel.CanResume)
					{
						string text4 = HighBoostHelper.ResolveAmdAutoCoOptionManager(input3.SearchTier, 0, null, null, null, input3.Configuration, flag6: false, LegacyMode.Legacy, 0).GetText();
						int num;
						if (!(input3.BootIdentity == text3))
						{
							num = (AmdAutoCoRecoveryHelper.IsValidVerifiedComputationFailuModel(input3, __value) ? 1 : 0);
						}
						else
						{
							Dictionary<int, StagesModel> baselineByCore = input3.BaselineByCore;
							num = ((baselineByCore != null && baselineByCore.Count > 0 && input3.BaselineByCore.All((KeyValuePair<int, StagesModel> keyValuePair34) => __value.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore46) => normalizedCore46.NormalizedCoreIndex == keyValuePair34.Key) && AutoCoClockStretchHelper.ResolveNoRegressionDetectedMode(keyValuePair34.Value, keyValuePair34.Value, null) == NoRegressionDetectedMode.NoRegressionDetected)) ? 1 : 0);
						}
						bool flag6 = (byte)num != 0;
						bool flag7 = input3.ExpectedAppliedVector != null && input3.ExpectedAppliedVector.Keys.All((string value35) => __value.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore40) => value35 == BootIdentityModel2.FormatTextInt32(normalizedCore40.CcdIndex, normalizedCore40.CoreIndexWithinCcd)));
						List<ValidationTierModel> value36;
						bool flag8 = input3.QualifiedBackoff != null && input3.QualifiedBackoff.All((KeyValuePair<string, int> keyValuePair36) => input3.QualifiedEvidence != null && input3.QualifiedEvidence.TryGetValue(keyValuePair36.Key, out value36) && value36.Any(delegate(ValidationTierModel validationTier18)
						{
							if (validationTier18.Classification == BoosterX.Core.PassedMode.Passed)
							{
								PassedMode2? stabilityStatus = validationTier18.StabilityStatus;
								if (((stabilityStatus.GetValueOrDefault() == PassedMode2.Passed) & stabilityStatus.HasValue) && validationTier18.PerformanceComparison == NoRegressionDetectedMode.NoRegressionDetected && validationTier18.Tier == input3.SearchTier && validationTier18.Candidate <= keyValuePair36.Value && validationTier18.Applied?.TargetCoreMargin == validationTier18.Candidate && validationTier18.CapturedUtc <= DateTime.UtcNow && validationTier18.CapturedUtc != default(DateTime) && !validationTier18.Synthetic)
								{
									BootIdentityModel applied = validationTier18.Applied;
									if (applied != null && !applied.PendingTransaction && validationTier18.Applied.TargetCoreApplied && validationTier18.Applied.VectorSource == BoosterX.UI.UnavailableMode.RuntimeSessionStore && !string.IsNullOrWhiteSpace(validationTier18.Applied.VectorFingerprint) && validationTier18.Applied.BootIdentity == input3.BootIdentity && validationTier18.Applied.CpuKey == input3.CpuKey)
									{
										return validationTier18.Applied.WorkloadSignature == input3.WorkloadSignature;
									}
								}
							}
							return false;
						}));
						AppLogger.Warn("[AmdCoSession] phase=ResumeAdmissionBlocked; reason=" + canResumeModel.GetText() + "; " + $"autoco_session={input3.SessionId}; boot={text3}; " + string.Format("policy_match={0}; ", input3.SessionPolicyVersion == "autoco-session-1") + string.Format("algorithm_match={0}; ", input3.AlgorithmVersion == "AdaptiveVectorDescent-2") + $"workload_match={input3.WorkloadSignature == text4}; baseline_evidence={flag6}; " + $"expected_keys={flag7}; qualified_evidence={flag8}; " + "d5=" + BootIdentityModel2.FormatText(bootIdentityModel.Values) + "; parameter_writes=0");
						return canResumeModel.GetText();
					}
				}
				if (!flag2 && (selector == null || !selector(cpuIdentityModel)))
				{
					return "FinalConfirmationDeclined";
				}
				if (flag2)
				{
					string text5 = FormatText4(policyIdModel);
					if (text5 != null)
					{
						return text5;
					}
				}
				text2 = FormatText(policyIdModel.Purpose);
				if (text2 != null && !ValidateString(text2, policyIdModel, input3))
				{
					return text2;
				}
				CpuIdentityModel cpuIdentityModel2 = _selector();
				text2 = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel2, _cpuNameModel, __value, text3, DateTime.UtcNow);
				if (text2 == null && !(text3 != _factory()) && BoosterX.Core.CpuNameModelHelper.IsValidCpuIdentityModel(cpuIdentityModel, cpuIdentityModel2))
				{
					Guid guid = Guid.NewGuid();
					if (CoreController24.GetInstance().ValidateString(guid.ToString()))
					{
						try
						{
							ResolveSessionIdModel(BoosterX.Core.CpuNameModelHelper2.FormatText(_cpuNameModel));
							_sessionIdModel = new SessionIdModel
							{
								SessionId = guid,
								Active = true,
								BootIdentity = text3,
								CpuKey = BoosterX.Core.CpuNameModelHelper2.FormatText(_cpuNameModel),
								ExactCpuIdentity = cpuIdentityModel2.CpuIdentity,
								TopologyIdentity = cpuIdentityModel2.TopologyIdentity,
								VerifiedValues = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel2),
								AcceptedValues = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel2),
								AutoCoSessionId = input3?.SessionId
							};
							_readOnlyDictionary = new Dictionary<string, int>(dictionary2);
							_policyIdModel = policyIdModel;
							_dateTime = DateTime.UtcNow + policyIdModel.MaximumDuration;
							_cache.Clear();
							_coRuntimeSessionService.ApplySessionIdModel(_sessionIdModel);
							_coRuntimeSessionService.EnsureDirectory(new
							{
								Phase = "SessionConsent",
								id = guid,
								boot = text3,
								Policy = policyIdModel,
								Before = cpuIdentityModel2
							});
							AppLogger.Info(string.Format("[AmdCoSession] phase=Open; session={0}; boot={1}; mode={2}; cpu={3}; topology={4}; reviewed_evidence={5}; cores={6}; range={7}..{8}; command_budget={9}; expires={10:O}; parameter_writes=0; vector={11}", guid, text3, policyIdModel.Purpose, cpuIdentityModel2.CpuIdentity, cpuIdentityModel2.TopologyIdentity, policyIdModel.ReviewedEvidenceId, string.Join(",", policyIdModel.AllowedCores), policyIdModel.MinimumMargin, policyIdModel.MaximumMargin, policyIdModel.MaximumSessionAttempts, _dateTime, BootIdentityModel2.FormatText(_sessionIdModel.VerifiedValues)));
							return null;
						}
						catch
						{
							if (_sessionIdModel != null)
							{
								_sessionIdModel.Active = false;
							}
							CoreController24.GetInstance().RunAction();
							throw;
						}
					}
					return "AnotherAmdOperationIsRunning";
				}
				return text2 ?? "D5ChangedAfterConsentPrepareAgain";
			}
		}
		return "AmdCoSessionScopeInvalid";
	}

	private static bool ValidateString(string value, PolicyIdModel policyIdModel, VerifiedComputationFailuModel input2)
	{
		bool flag;
		if (flag = value == "AmdPboProductStartupAutoCoResumeRequired" && policyIdModel?.Purpose == "AutoCO" && input2 != null && input2.ResumeRequired && !input2.Active && !input2.RebootRequired)
		{
			RestoreStatus restoreStatus = input2.RestoreStatus;
			bool flag2 = ((restoreStatus == (RestoreStatus)1 || restoreStatus == (RestoreStatus)3) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return input2.IsSchemaSupported;
		}
		return false;
	}

	internal DateTime GetDateTime()
	{
		return _dateTime;
	}

	internal bool Validate2()
	{
		if (Validate() && _factory() == _sessionIdModel.BootIdentity && DateTime.UtcNow < _dateTime && !_sessionIdModel.RebootRequired)
		{
			return !_sessionIdModel.PendingTransactionId.HasValue;
		}
		return false;
	}

	internal BootIdentityModel2 GetBootIdentityModel2()
	{
		if (_sessionIdModel != null)
		{
			return new BootIdentityModel2
			{
				BootIdentity = _sessionIdModel.BootIdentity,
				CpuKey = _sessionIdModel.CpuKey,
				PendingTransaction = (_sessionIdModel.PendingTransactionId.HasValue || _sessionIdModel.RebootRequired),
				Values = new Dictionary<string, int>(_sessionIdModel.VerifiedValues),
				Source = BoosterX.UI.UnavailableMode.RuntimeSessionStore
			};
		}
		return new BootIdentityModel2();
	}

	internal string FormatTextBoolean(bool enabled)
	{
		if (!Validate())
		{
			return "AmdCoSessionNotOpen";
		}
		if (!_sessionIdModel.RebootRequired && !_sessionIdModel.PendingTransactionId.HasValue)
		{
			if (!(_factory() != _sessionIdModel.BootIdentity) && !_factory7())
			{
				CpuIdentityModel cpuIdentityModel = _selector();
				string text = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, _cpuNameModel, __value, _sessionIdModel.BootIdentity, DateTime.UtcNow);
				if (text != null)
				{
					return FormatTextString(text);
				}
				if (BootIdentityModel2.FormatText(BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel)) != BootIdentityModel2.FormatText(_sessionIdModel.VerifiedValues))
				{
					return FormatTextString("ExternalCoVectorDrift");
				}
				if (!enabled && DateTime.UtcNow >= _dateTime)
				{
					return "CoSessionExpired";
				}
				return null;
			}
			return FormatTextString("CoSessionIdentityExpiredOrLatched");
		}
		return "AmdCoSessionRecoveryRequired";
	}

	private string FormatTextString(string value)
	{
		_sessionIdModel.RebootRequired = true;
		_sessionIdModel.StopReason = value;
		_coRuntimeSessionService.ApplySessionIdModel(_sessionIdModel);
		AppLogger.Info($"[AmdCoSession] phase=Stop; session={GetText()}; reason={value}; parameter_writes={_sessionIdModel.ParameterWrites}; reboot_required=true");
		return value;
	}

	internal void RunAction(string value)
	{
		if (_sessionIdModel != null)
		{
			FormatTextString(value);
		}
	}

	internal void RunActionString(string value)
	{
		if (_sessionIdModel != null && _sessionIdModel.Active)
		{
			if (Volatile.Read(ref _count) != 0)
			{
				throw new InvalidOperationException("CoSessionStepStillRunning");
			}
			try
			{
				_sessionIdModel.Active = false;
				_sessionIdModel.StopReason = value;
				_coRuntimeSessionService.ApplySessionIdModel(_sessionIdModel);
				_coRuntimeSessionService.EnsureDirectory(new
				{
					Phase = "SessionClosed",
					State = _sessionIdModel
				});
				AppLogger.Info($"[AmdCoSession] phase=Close; session={GetText()}; reason={value}; parameter_writes={_sessionIdModel.ParameterWrites}; reboot_required={_sessionIdModel.RebootRequired}; vector={BootIdentityModel2.FormatText(_sessionIdModel.VerifiedValues)}");
			}
			finally
			{
				CoreController24.GetInstance().RunAction();
			}
		}
	}

	internal Task<GuidManager> ResolveGuidManagerAsync(IReadOnlyList<ControlModel> items, CancellationToken cancellationToken, bool flag2)
	{
		return ResolveGuidManagerAsyncControlModel(items, cancellationToken, flag2, flag3: false);
	}

	internal async Task<GuidManager> CancelOperationAsync(IReadOnlyList<ControlModel> items, CancellationToken cancellationToken, bool flag2)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(30.0));
		return await ResolveGuidManagerAsyncControlModel(items, cancellationTokenSource.Token, flag2, flag3: true);
	}

	private async Task<GuidManager> ResolveGuidManagerAsyncControlModel(IReadOnlyList<ControlModel> items, CancellationToken cancellationToken, bool flag2, bool flag3)
	{
		Guid guid = Guid.NewGuid();
		if (items != null && items.Count != 0 && !items.Any((ControlModel controlModel24) => controlModel24 == null))
		{
			if (flag3 && (_policyIdModel?.Purpose != "AutoCO" || _readOnlyDictionary == null || items.Count != _readOnlyDictionary.Count || items.Select(FormatTextControlModel).Distinct(StringComparer.Ordinal).Count() != items.Count || items.Any((ControlModel controlModel5) => !_readOnlyDictionary.TryGetValue(FormatTextControlModel(controlModel5), out var value4) || controlModel5.Margin != value4)))
			{
				return ResolveGuidManager(guid, Array.Empty<ControlModelManager>(), "CoSessionRestoreVectorMismatch");
			}
			CSummitCPUModeManager cSummitCPUModeManager = ((_policyIdModel?.Purpose == "AutoCO") ? AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(_cpuNameModel, __value, null).First((CSummitCPUModeManager cSummitCPUMode25) => cSummitCPUMode25.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore) : null);
			ControlModelManager[] array = items.Select(delegate(ControlModel controlModel6)
			{
				if (cSummitCPUModeManager == null)
				{
					CpuNameModel cpuNameModel = _cpuNameModel;
					NormalizedCoreIndexModelManager _value = __value;
					int valueOrDefault = controlModel6.NormalizedCoreIndex.GetValueOrDefault(-1);
					CoreController41 coreController = new CoreController41();
					coreController.SetNumber(controlModel6.Margin);
					return CapabilityUnavailableHelper.ResolveCoreModel(cpuNameModel, _value, valueOrDefault, coreController).Command;
				}
				return MixedCoVectorHelper.ResolveControlModelManagerControlModel(controlModel6, cSummitCPUModeManager);
			}).ToArray();
			if (array.Any((ControlModelManager controlModelMa7) => controlModelMa7 == null || !controlModelMa7.GetFlag() || (cSummitCPUModeManager != null && !controlModelMa7.GetFlag2())))
			{
				return ResolveGuidManager(guid, Array.Empty<ControlModelManager>(), "CoRequestOutsideConsentScope");
			}
			if (Validate() && !_sessionIdModel.RebootRequired && !_sessionIdModel.PendingTransactionId.HasValue)
			{
				if (Interlocked.CompareExchange(ref _count, 1, 0) != 0)
				{
					return ResolveGuidManager(guid, array, "AnotherCoStepIsRunning");
				}
				IDisposable disposable = null;
				List<BoosterX.Core.StatusModel2> list = new List<BoosterX.Core.StatusModel2>();
				bool flag4 = false;
				bool flag5 = false;
				try
				{
					if (!flag2)
					{
						disposable = AmdOperationHelper.RunSynchronized("AmdActionCoSession", GetText());
						if (disposable == null)
						{
							return ResolveGuidManager(guid, array, "AnotherAmdOperationIsRunning");
						}
					}
					else if (_policyIdModel.Purpose != "AutoCO" || AmdOperationHelper.GetText() != "AmdActionAutoCoSession")
					{
						return ResolveGuidManager(guid, array, "CoSessionCoordinatorOwnershipRequired");
					}
					if (flag2)
					{
						_sessionIdModel.AutoCoSessionId = AmdOperationHelper._asyncLocal.Value;
					}
					string text = FormatText(_policyIdModel.Purpose);
					PolicyIdModelManager policyIdModelManager = CoSessionCommandInvalidHelper.ResolvePolicyIdModelManager(flag3 ? PolicyIdModel.CreateString(_policyIdModel.ReviewedEvidenceId, _readOnlyDictionary.Count, _policyIdModel.MaximumAttemptsPerCore, flag3: true, flag4: false) : _policyIdModel, array, CoreController24.GetInstance());
					if (text != null || !policyIdModelManager.Validate())
					{
						return ResolveGuidManager(guid, array, text ?? policyIdModelManager.GetText());
					}
					if (items.Any((ControlModel controlModel8) => controlModel8.Control != (MarginKind)1 || (!flag3 && !_policyIdModel.AllowedCores.Contains(controlModel8.NormalizedCoreIndex.GetValueOrDefault(-1))) || ((controlModel8.Margin < _policyIdModel.MinimumMargin || controlModel8.Margin > _policyIdModel.MaximumMargin) && (!(_policyIdModel.Purpose == "AutoCO") || _readOnlyDictionary == null || !_readOnlyDictionary.TryGetValue(FormatTextControlModel(controlModel8), out var value3) || controlModel8.Margin != value3)) || !__value.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore42) => normalizedCore42.NormalizedCoreIndex == controlModel8.NormalizedCoreIndex && normalizedCore42.CcdIndex == controlModel8.CcdIndex && normalizedCore42.CoreIndexWithinCcd == controlModel8.CoreWithinCcd && normalizedCore42.SmuCoreSelector == controlModel8.SmuCoreSelector)))
					{
						return ResolveGuidManager(guid, array, "CoRequestOutsideConsentScope");
					}
					int num = ((!flag3 && _policyIdModel.Purpose == "AutoCO") ? _policyIdModel.AllowedCores.Count : 0);
					int count = ((num > 0) ? 1 : 0);
					ControlModelManager[] array2 = array.Where((ControlModelManager controlModelMa9) => _sessionIdModel.VerifiedValues[FormatTextControlModel(controlModelMa9.GetControlModel())] != controlModelMa9.GetControlModel().Margin).ToArray();
					if (_sessionIdModel.ParameterWrites + array2.Length > _policyIdModel.MaximumSessionAttempts - num || array2.Any((ControlModelManager controlModelMa11) => (_cache.TryGetValue(FormatTextControlModel(controlModelMa11.GetControlModel()), out var value2) ? value2 : 0) >= _policyIdModel.MaximumAttemptsPerCore - count))
					{
						return ResolveGuidManager(guid, array, "CoSessionAttemptBudgetExhausted");
					}
					ControlModelManager[] array3 = array;
					foreach (ControlModelManager controlModelManager in array3)
					{
						CpuIdentityModel cpuIdentityModel;
						CpuIdentityModel cpuIdentityModel2;
						MatchedMode matchedMode;
						object[] obj;
						object obj2;
						AmdCoSessionService amdCoSessionService;
						object obj3;
						if (!cancellationToken.IsCancellationRequested)
						{
							text = FormatTextBoolean(flag3);
							if (text == null)
							{
								string key = FormatTextControlModel(controlModelManager.GetControlModel());
								if (_sessionIdModel.VerifiedValues[key] == controlModelManager.GetControlModel().Margin)
								{
									list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Accepted, "AlreadyObservedNoWrite"));
									continue;
								}
								int value;
								int num2 = (_cache.TryGetValue(key, out value) ? value : 0);
								if (_sessionIdModel.ParameterWrites < _policyIdModel.MaximumSessionAttempts && num2 < _policyIdModel.MaximumAttemptsPerCore)
								{
									cpuIdentityModel = _selector();
									text = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, _cpuNameModel, __value, _sessionIdModel.BootIdentity, DateTime.UtcNow);
									if (text == null && !(BootIdentityModel2.FormatText(BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel)) != BootIdentityModel2.FormatText(_sessionIdModel.VerifiedValues)))
									{
										cancellationToken.ThrowIfCancellationRequested();
										_sessionIdModel.PendingTransactionId = guid;
										_coRuntimeSessionService.ApplySessionIdModel(_sessionIdModel);
										_coRuntimeSessionService.EnsureDirectory(new
										{
											Phase = "Intent",
											transaction = guid,
											Session = GetText(),
											Before = cpuIdentityModel,
											Request = controlModelManager.GetControlModel()
										});
										cancellationToken.ThrowIfCancellationRequested();
										DateTime utcNow = DateTime.UtcNow;
										text = BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, _cpuNameModel, __value, _factory(), utcNow);
										if (text == null)
										{
											flag4 = true;
											_sessionIdModel.ParameterWrites++;
											_cache[key] = num2 + 1;
											AppLogger.Info($"[AmdCoSession] phase=Dispatch; session={GetText()}; transaction={guid}; opcode=0x{controlModelManager.GetCommandModel4().Command:X2}; selector={controlModelManager.GetControlModel().SmuCoreSelector}; absolute={controlModelManager.GetControlModel().Margin}; parameter_writes={_sessionIdModel.ParameterWrites}");
											BoosterX.Modules.Common.Utils.Hardware.ReasonModel3 reasonModel = await _factory5(controlModelManager.GetCommandModel4(), cancellationToken);
											if (reasonModel != null && reasonModel.Status == BlockedMode4.Accepted)
											{
												cpuIdentityModel2 = _selector();
												matchedMode = BoosterX.Core.CpuNameModelHelper.ResolveMatchedMode(cpuIdentityModel, cpuIdentityModel2, _cpuNameModel, __value, _sessionIdModel.BootIdentity, controlModelManager.GetControlModel().NormalizedCoreIndex.Value, controlModelManager.GetControlModel().Margin, utcNow);
												_coRuntimeSessionService.EnsureDirectory(new
												{
													Phase = "After",
													transaction = guid,
													Outcome = reasonModel,
													Before = cpuIdentityModel,
													After = cpuIdentityModel2,
													Comparison = matchedMode.ToString()
												});
												obj = new object[7]
												{
													GetText(),
													matchedMode,
													reasonModel.TransportStatus,
													null,
													null,
													null,
													null
												};
												RyzenSmuResponseStatus? smuStatus = reasonModel.SmuStatus;
												if (smuStatus.HasValue)
												{
													obj2 = smuStatus.GetValueOrDefault().ToString();
													if (obj2 != null)
													{
														goto IL_065c;
													}
												}
												obj2 = "unknown";
												goto IL_065c;
											}
											amdCoSessionService = this;
											if (reasonModel != null)
											{
												obj3 = reasonModel.Reason;
												if (obj3 != null)
												{
													goto IL_0b65;
												}
											}
											obj3 = "CoDispatchUnknown";
											goto IL_0b65;
										}
										throw new InvalidOperationException(text);
									}
									list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Blocked, FormatTextString(text ?? "ExternalCoVectorDrift")));
									break;
								}
								list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Blocked, "CoSessionAttemptBudgetExhausted"));
								break;
							}
							list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Blocked, text));
							break;
						}
						list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.NotAttempted, "CancelledBeforeDispatch"));
						break;
						IL_0b65:
						list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Failed, amdCoSessionService.FormatTextString((string)obj3)));
						break;
						IL_065c:
						obj[3] = obj2;
						obj[4] = _sessionIdModel.ParameterWrites;
						obj[5] = JsonConvert.SerializeObject2(cpuIdentityModel);
						obj[6] = JsonConvert.SerializeObject2(cpuIdentityModel2);
						AppLogger.Info(string.Format("[AmdCoSession] phase=After; session={0}; comparison={1}; transport={2}; smu_status={3}; parameter_writes={4}; before={5}; after={6}", obj));
						if (matchedMode == MatchedMode.Matched)
						{
							_sessionIdModel.VerifiedValues = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel2);
							_sessionIdModel.AcceptedValues = new Dictionary<string, int>(_sessionIdModel.VerifiedValues);
							_sessionIdModel.LastAppliedUtc = DateTime.UtcNow;
							_sessionIdModel.PendingTransactionId = null;
							_sessionIdModel.VerifiedChanges++;
							_coRuntimeSessionService.ApplySessionIdModel(_sessionIdModel);
							list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Accepted, "D5Matched"));
							continue;
						}
						list.Add(CreateStatusModel2(controlModelManager, BoosterX.UI.BlockedMode.Failed, FormatTextString("D5" + matchedMode)));
						break;
					}
				}
				catch (Exception ex)
				{
					bool flag6 = ((ex is IOException || ex is UnauthorizedAccessException) ? true : false);
					flag5 = flag6;
					if (_sessionIdModel.PendingTransactionId.HasValue || flag4)
					{
						_sessionIdModel.RebootRequired = true;
						_sessionIdModel.PendingTransactionId = guid;
						bool flag7 = false;
						ApplySessionIdModel(_sessionIdModel, ref flag7);
						flag5 = flag5 || flag7;
					}
					if (list.Count < array.Length)
					{
						list.Add(CreateStatusModel2(array[list.Count], flag4 ? BoosterX.UI.BlockedMode.Failed : BoosterX.UI.BlockedMode.Blocked, ex.GetType().Name));
					}
					AppLogger.WarnString($"[AmdCoSession] Step stopped; session={GetText()}; possible_dispatch={flag4}; parameter_writes={_sessionIdModel.ParameterWrites}", ex);
				}
				finally
				{
					disposable?.Dispose();
					Interlocked.Exchange(ref _count, 0);
				}
				foreach (ControlModelManager item in array.Skip(list.Count))
				{
					list.Add(CreateStatusModel2(item, BoosterX.UI.BlockedMode.NotAttempted, null));
				}
				GuidManager guidManager = new GuidManager();
				guidManager.SetGuid(guid);
				guidManager.SetStatusModel2(list);
				guidManager.SetFlag(flag4);
				guidManager.SetFlagBoolean(flag5);
				return guidManager;
			}
			return ResolveGuidManager(guid, array, "AmdCoSessionRecoveryRequired");
		}
		return ResolveGuidManager(guid, Array.Empty<ControlModelManager>(), "CoRequestMissing");
	}

	internal SessionIdModel ResolveSessionIdModel(string value)
	{
		SessionIdModel sessionIdModel = _coRuntimeSessionService.GetSessionIdModel();
		if (sessionIdModel == null)
		{
			return null;
		}
		string text = _factory();
		if (AmdPboRecoveryHelper.Matches(text) && !string.IsNullOrWhiteSpace(sessionIdModel.BootIdentity))
		{
			bool flag = string.Equals(sessionIdModel.BootIdentity, text, StringComparison.Ordinal);
			bool flag2 = string.Equals(sessionIdModel.CpuKey, value, StringComparison.Ordinal);
			if (flag && flag2)
			{
				return sessionIdModel;
			}
			try
			{
				_coRuntimeSessionService.RunAction(new
				{
					RecoveredTimestampUtc = DateTime.UtcNow,
					Classification = (flag ? "PlatformIdentityMismatch" : "InvalidatedByNewBoot"),
					PreviousBootIdentity = sessionIdModel.BootIdentity,
					CurrentBootIdentity = text,
					CpuKey = sessionIdModel.CpuKey,
					PendingTransactionId = sessionIdModel.PendingTransactionId,
					AcceptedValues = sessionIdModel.AcceptedValues,
					FirmwareValuesUnknown = true,
					CurveOptimizerZeroAssumed = false,
					GuessedWrites = 0,
					StartupWrites = 0
				});
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				ExceptionHandler._exceptionHandler.RunActionString("[AmdCoRuntime] journal invalidation archive failed; original journal preserved", ex);
			}
			return null;
		}
		return null;
	}

	internal async Task<GuidManager> RunSynchronizedAsync(string value, IReadOnlyList<ControlModelManager> items, CancellationToken cancellationToken)
	{
		Guid guid = Guid.NewGuid();
		if (items == null || items.Count == 0 || items.Any((ControlModelManager controlModelMa26) => !controlModelMa26.GetFlag() || !controlModelMa26.GetFlag2()) || _factory3 == null)
		{
			GuidManager guidManager = new GuidManager();
			guidManager.SetGuid(guid);
			guidManager.SetStatusModel2((items ?? Array.Empty<ControlModelManager>()).Select(delegate(ControlModelManager controlModelMa27)
			{
				BoosterX.Core.StatusModel2 statusModel = new BoosterX.Core.StatusModel2();
				statusModel.SetControlModel(controlModelMa27.GetControlModel());
				statusModel.Status = BoosterX.UI.BlockedMode.Blocked;
				statusModel.SetText(controlModelMa27.GetText() ?? "CO hardware executor is not bound");
				return statusModel;
			}).ToArray());
			return guidManager;
		}
		using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken))
		{
			await _semaphore.WaitAsync(cancellationToken);
			try
			{
				string text = _factory2?.Invoke();
				if (text != null)
				{
					return ResolveGuidManager(guid, items, text);
				}
				string text2 = _factory();
				if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text2, "unknown", StringComparison.OrdinalIgnoreCase))
				{
					SessionIdModel sessionIdModel;
					try
					{
						sessionIdModel = _coRuntimeSessionService.GetSessionIdModel();
					}
					catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
					{
						return ResolveGuidManager(guid, items, "JournalUnreadable");
					}
					if (sessionIdModel != null && sessionIdModel.PendingTransactionId.HasValue)
					{
						return ResolveGuidManager(guid, items, "PendingTransactionRequiresRecovery");
					}
					SessionIdModel sessionIdModel2 = ResolveSessionIdModel(value) ?? new SessionIdModel
					{
						BootIdentity = text2,
						CpuKey = value
					};
					sessionIdModel2.PendingTransactionId = guid;
					try
					{
						_coRuntimeSessionService.ApplySessionIdModel(sessionIdModel2);
					}
					catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
					{
						return ResolveGuidManager(guid, items, "JournalWriteFailedBeforeDispatch:" + ex2.GetType().Name);
					}
					List<BoosterX.Core.StatusModel2> list = new List<BoosterX.Core.StatusModel2>();
					bool flag = false;
					bool flag2 = false;
					foreach (ControlModelManager item in items)
					{
						if (!flag)
						{
							bool flag3;
							try
							{
								cancellationToken.ThrowIfCancellationRequested();
								flag3 = await _factory3(item.GetCommandModel4(), cancellationToken);
							}
							catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
							{
								ApplySessionIdModel(sessionIdModel2, ref flag2);
								list.Add(CreateStatusModel2(item, BoosterX.UI.BlockedMode.Failed, "CancelledAfterPossibleDispatch"));
								flag = true;
								continue;
							}
							catch (Exception ex4)
							{
								list.Add(CreateStatusModel2(item, BoosterX.UI.BlockedMode.Failed, ex4.GetType().Name));
								flag = true;
								continue;
							}
							if (!flag3)
							{
								list.Add(CreateStatusModel2(item, BoosterX.UI.BlockedMode.Failed, "CommandRejectedOrAmbiguous"));
								flag = true;
								continue;
							}
							list.Add(CreateStatusModel2(item, BoosterX.UI.BlockedMode.Accepted, null));
							if (item.GetControlModel().Control == (MarginKind)0)
							{
								sessionIdModel2.AcceptedValues.Clear();
							}
							else
							{
								sessionIdModel2.AcceptedValues.Remove("all");
							}
							sessionIdModel2.AcceptedValues[FormatTextControlModel(item.GetControlModel())] = item.GetControlModel().Margin;
							CpuIdentityModel cpuIdentityModel = _factory8?.Invoke();
							if (cpuIdentityModel != null)
							{
								sessionIdModel2.ExactCpuIdentity = cpuIdentityModel.CpuIdentity;
								sessionIdModel2.TopologyIdentity = cpuIdentityModel.TopologyIdentity;
								sessionIdModel2.VerifiedValues = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel);
								sessionIdModel2.AcceptedValues = new Dictionary<string, int>(sessionIdModel2.VerifiedValues);
							}
							sessionIdModel2.LastAppliedUtc = DateTime.UtcNow;
							ApplySessionIdModel(sessionIdModel2, ref flag2);
						}
						else
						{
							list.Add(CreateStatusModel2(item, BoosterX.UI.BlockedMode.NotAttempted, null));
						}
					}
					if (!flag)
					{
						sessionIdModel2.PendingTransactionId = null;
					}
					ApplySessionIdModel(sessionIdModel2, ref flag2);
					GuidManager guidManager2 = new GuidManager();
					guidManager2.SetGuid(guid);
					guidManager2.SetStatusModel2(list);
					guidManager2.SetFlag(enabled: true);
					guidManager2.SetFlagBoolean(flag2);
					return guidManager2;
				}
				return ResolveGuidManager(guid, items, "Boot identity unavailable");
			}
			finally
			{
				_semaphore.Release();
			}
		}
	}

	private static string FormatTextControlModel(ControlModel controlModel)
	{
		if (controlModel.Control != 0)
		{
			return $"{controlModel.CcdIndex}:{controlModel.CoreWithinCcd}";
		}
		return "all";
	}

	internal static Task<GuidManager> ResolveGuidManagerAsyncCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, IReadOnlyDictionary<string, int> map, CancellationToken cancellationToken)
	{
		AmdCoD5ReadOnlyService amdCoD5ReadOnlyService = new AmdCoD5ReadOnlyService();
		return ResolveGuidManagerAsync2(cpuNameModel, input1, map, cancellationToken, null, AmdCpuStabilityHelper.QueryWmi, () => AmdRuntimeHelper.IsValidCpuNameModel(cpuNameModel) && BoosterX.Core.CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(BoosterX.Core.AmdTopologyHelper.GetNormalizedCoreIndexModelManager()) == BoosterX.Core.CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(input1), () => amdCoD5ReadOnlyService.ResolveCpuIdentityModel4(cpuNameModel, input1, null), null, delegate
		{
			CoreController36 coreController = FirmwareIntentServiceHelper.ResolveCoreController36(AmdCpuStabilityHelper.QueryWmi(), FirmwareIntentService.Create());
			return (!coreController.Validate()) ? null : coreController.GetText();
		}, () => CoreUtility10.IsValidIMarker(new MarkerService2()) || CoreUtility10.IsValidIMarker(MarkerHelper.CreateMarkerService2()));
	}

	internal static Task<GuidManager> ResolveGuidManagerAsync2(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, IReadOnlyDictionary<string, int> map, CancellationToken cancellationToken, CoRuntimeSessionService coRuntimeSessionService, Func<string> selector, Func<bool> selector2, Func<CpuIdentityModel> selector3, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector4, Func<string> selector5, Func<bool> selector6)
	{
		IReadOnlyList<ControlModelManager> list = MixedCoVectorHelper.ResolveControlModelManager(cpuNameModel, input1, map);
		string text = selector();
		CpuIdentityModel cpuIdentityModel = null;
		return new AmdCoSessionService(coRuntimeSessionService, selector, async delegate(CommandModel4 commandModel413, CancellationToken cancellationTo13P1)
		{
			cancellationTo13P1.ThrowIfCancellationRequested();
			if (!selector2() || selector() != text)
			{
				return false;
			}
			CpuIdentityModel cpuIdentityModel2 = selector3();
			if (BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel2, cpuNameModel, input1, text, DateTime.UtcNow) != null)
			{
				return false;
			}
			Dictionary<string, int> cache = BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel2);
			ControlModelManager controlModelManager = list.Single((ControlModelManager controlModelMa50) => controlModelMa50.GetCommandModel4() == commandModel413);
			if (controlModelManager.GetControlModel().Control == (MarginKind)0)
			{
				string[] array = cache.Keys.ToArray();
				foreach (string key in array)
				{
					cache[key] = controlModelManager.GetControlModel().Margin;
				}
			}
			else
			{
				cache[FormatTextControlModel(controlModelManager.GetControlModel())] = controlModelManager.GetControlModel().Margin;
			}
			BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService hardwareSensorService = BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService.Create(BoosterX.Modules.Common.Utils.Hardware.DateTimeManager.CreateCpuNameModel(cpuNameModel, input1, controlModelManager.GetControlModel().Control), selector4, selector6);
			if (hardwareSensorService == null)
			{
				return false;
			}
			cancellationTo13P1.ThrowIfCancellationRequested();
			DateTime utcNow = DateTime.UtcNow;
			if ((await hardwareSensorService.ResolveReasonModel3Async(commandModel413, cpuNameModel, cancellationTo13P1)).Status != BlockedMode4.Accepted)
			{
				return false;
			}
			CpuIdentityModel cpuIdentityModel3 = selector3();
			int num;
			if (BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel3, cpuNameModel, input1, text, DateTime.UtcNow) == null && cpuIdentityModel3.StartedUtc >= utcNow)
			{
				num = (BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel3).All((KeyValuePair<string, int> keyValuePair51) => cache[keyValuePair51.Key] == keyValuePair51.Value) ? 1 : 0);
				if (num != 0)
				{
					cpuIdentityModel = cpuIdentityModel3;
				}
			}
			else
			{
				num = 0;
			}
			return (byte)num != 0;
		}, selector5)
		{
			_factory8 = () => cpuIdentityModel
		}.RunSynchronizedAsync(BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel), list, cancellationToken);
	}

	private void ApplySessionIdModel(SessionIdModel sessionIdModel, ref bool flag)
	{
		try
		{
			_coRuntimeSessionService.ApplySessionIdModel(sessionIdModel);
		}
		catch (BoosterXException2)
		{
			flag = true;
		}
		catch (IOException)
		{
			flag = true;
		}
		catch (UnauthorizedAccessException)
		{
			flag = true;
		}
	}

	private static BoosterX.Core.StatusModel2 CreateStatusModel2(ControlModelManager controlModelManager, BoosterX.UI.BlockedMode blockedMode, string text2)
	{
		BoosterX.Core.StatusModel2 statusModel = new BoosterX.Core.StatusModel2();
		statusModel.SetControlModel(controlModelManager.GetControlModel());
		statusModel.Status = blockedMode;
		statusModel.SetText(text2);
		return statusModel;
	}

	private static GuidManager ResolveGuidManager(Guid id, IEnumerable<ControlModelManager> items, string text2)
	{
		GuidManager guidManager = new GuidManager();
		guidManager.SetGuid(id);
		guidManager.SetStatusModel2(items.Select((ControlModelManager controlModelMa44) => CreateStatusModel2(controlModelMa44, BoosterX.UI.BlockedMode.Blocked, text2)).ToArray());
		return guidManager;
	}
}
