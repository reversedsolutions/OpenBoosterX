using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdStartupService3
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly IAmdStartup _amdStartup;

	private readonly AmdStartupSnapshot _amdStartupSnapshot;

	private readonly VersionModelHandler _versionModelHandler;

	private readonly StartupProfileService _startupProfileService;

	private readonly FirmwareIntentService _firmwareIntentService;

	private readonly Func<CpuNameModel, IReadOnlyDictionary<AmdPboControl, int>, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4>> _selector;

	private readonly Func<string> _factory2;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly Func<CpuNameModel, NormalizedCoreIndexModelManager, IReadOnlyDictionary<string, int>, CancellationToken, Task<GuidManager>> _factory3;

	internal AmdStartupService3(IAmdStartup amdStartup = null, AmdStartupSnapshot amdStartupSnapshot = null, VersionModelHandler versionModelHandler = null, StartupProfileService startupProfileService = null, FirmwareIntentService firmwareIntentService = null, Func<CpuNameModel, IReadOnlyDictionary<AmdPboControl, int>, CancellationToken, Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4>> selector = null, Func<string> selector2 = null, ExceptionHandler exceptionHandler = null, Func<CpuNameModel, NormalizedCoreIndexModelManager, IReadOnlyDictionary<string, int>, CancellationToken, Task<GuidManager>> selector3 = null)
	{
		_amdStartup = amdStartup;
		_startupProfileService = startupProfileService ?? new StartupProfileService();
		_amdStartupSnapshot = amdStartupSnapshot ?? new AmdStartupSnapshot(_startupProfileService.GetText2());
		_versionModelHandler = versionModelHandler ?? new VersionModelHandler(_startupProfileService.GetText3());
		_firmwareIntentService = firmwareIntentService ?? FirmwareIntentService.Create();
		_selector = selector;
		_factory3 = selector3;
		_factory2 = selector2 ?? new Func<string>(GetText);
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
	}

	internal async Task<DisabledModeManager> RunSynchronizedAsync(ExecutablePathModel4 executablePathModel4, CancellationToken cancellationToken)
	{
		BoosterX.Core.DateTimeManager dateTimeManager = executablePathModel4?.GetDateTimeManager();
		if (dateTimeManager != null && dateTimeManager.Matches())
		{
			if (dateTimeManager.Validate())
			{
				return CreateDisabledModeManager(DisabledMode3.BootContinuityUnverified, "AmdPboProductStartupBootContinuityUnverified");
			}
			if (!string.Equals(_amdStartupSnapshot.GetText(), _startupProfileService.GetText2(), StringComparison.OrdinalIgnoreCase))
			{
				return CreateDisabledModeManager(DisabledMode3.PlanChanged, "AmdPboProductStartupSnapshotPathInvalid");
			}
			try
			{
				if (!_startupProfileService.Validate())
				{
					return CreateDisabledModeManager(DisabledMode3.Suppressed, "AmdPboProductStartupJournalUnreadable");
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				return CreateDisabledModeManager(DisabledMode3.Suppressed, "AmdPboProductStartupJournalUnreadable");
			}
			VersionModel10 versionModel;
			try
			{
				versionModel = _versionModelHandler.GetVersionModel10();
			}
			catch (Exception exception)
			{
				_exceptionHandler.RunActionString("[AmdStartup] startup journal is unreadable; apply suppressed", exception);
				return CreateDisabledModeManager(DisabledMode3.Suppressed, "AmdPboProductStartupJournalUnreadable");
			}
			if (versionModel != null && versionModel.EmergencyDisabled)
			{
				return CreateDisabledModeManager(DisabledMode3.EmergencyDisabled, versionModel.ReasonKey ?? "AmdPboProductStartupEmergencyDisabled");
			}
			if ((versionModel != null && versionModel.CircuitOpen) || (versionModel != null && versionModel.ConsecutiveFailures >= 2))
			{
				return CreateDisabledModeManager(DisabledMode3.CircuitOpen, versionModel.ReasonKey ?? "AmdPboProductStartupCircuitOpen");
			}
			VersionModelManager3 versionModelManager = _amdStartupSnapshot.ReadFile();
			if (!versionModelManager.GetFlag())
			{
				return CreateDisabledModeManager((!string.Equals(versionModelManager.GetText(), "AmdPboProductStartupNotOptedIn", StringComparison.Ordinal)) ? DisabledMode3.SnapshotInvalid : DisabledMode3.Disabled, versionModelManager.GetText());
			}
			VersionModel20 versionModel2 = versionModelManager.GetVersionModel20();
			string text = _factory2();
			ExecutablePathModelManager executablePathModelManager = CryptoHelper.ResolveExecutablePathModelManager(executablePathModel4.ExecutablePath ?? text, executablePathModel4.GetText(), _startupProfileService.GetText2(), text);
			if (!executablePathModelManager.GetFlag())
			{
				return CreateDisabledModeManager(DisabledMode3.PlanChanged, executablePathModelManager.GetText());
			}
			ExecutablePathModel3 executablePathModel5 = executablePathModelManager.GetExecutablePathModel3();
			if (versionModel != null)
			{
				if (!string.IsNullOrWhiteSpace(versionModel.PlanHash) && !string.Equals(versionModel.PlanHash, executablePathModel5.GetText5(), StringComparison.Ordinal))
				{
					return CreateDisabledModeManager(DisabledMode3.PlanChanged, "AmdPboProductStartupExecutableChanged");
				}
				if (!string.IsNullOrWhiteSpace(versionModel.SnapshotHash) && !string.Equals(versionModel.SnapshotHash, CryptoHelper2.BuildText(versionModel2), StringComparison.Ordinal))
				{
					return CreateDisabledModeManager(DisabledMode3.PlanChanged, "AmdPboProductStartupSnapshotChanged");
				}
			}
			await _semaphore.WaitAsync(cancellationToken);
			try
			{
				IDisposable disposable = _versionModelHandler.EnsureDirectory();
				if (disposable != null)
				{
					using (disposable)
					{
						versionModel = _versionModelHandler.GetVersionModel10();
						if (versionModel != null && versionModel.EmergencyDisabled)
						{
							return CreateDisabledModeManager(DisabledMode3.EmergencyDisabled, versionModel.ReasonKey);
						}
						if (versionModel != null && versionModel.CircuitOpen)
						{
							return CreateDisabledModeManager(DisabledMode3.CircuitOpen, versionModel.ReasonKey);
						}
						if (versionModel == null || !versionModel.Registered || !string.Equals(versionModel.PlanHash, executablePathModel5.GetText5(), StringComparison.Ordinal) || !string.Equals(versionModel.SnapshotHash, CryptoHelper2.BuildText(versionModel2), StringComparison.Ordinal))
						{
							return CreateDisabledModeManager(DisabledMode3.Suppressed, "AmdPboProductStartupSnapshotChanged");
						}
						VersionModelManager3 versionModelManager2 = _amdStartupSnapshot.ReadFile();
						if (!versionModelManager2.GetFlag() || !string.Equals(CryptoHelper2.BuildText(versionModelManager2.GetVersionModel20()), CryptoHelper2.BuildText(versionModel2), StringComparison.Ordinal))
						{
							return CreateDisabledModeManager(DisabledMode3.Suppressed, "AmdPboProductStartupSnapshotChanged");
						}
						if (string.Equals(versionModel?.ConsumedBootIdentity, dateTimeManager.GetText(), StringComparison.Ordinal))
						{
							return CreateDisabledModeManager(DisabledMode3.AlreadyHandledThisBoot, "AmdPboProductStartupAlreadyHandledThisBoot");
						}
						if (versionModel != null && string.Equals(versionModel.BootIdentity, dateTimeManager.GetText(), StringComparison.Ordinal) && IsValidInProgressMode(versionModel.Status))
						{
							return CreateDisabledModeManager((versionModel.Status == InProgressMode.InProgress) ? DisabledMode3.AlreadyInProgress : DisabledMode3.AlreadyHandledThisBoot, versionModel.ReasonKey ?? "AmdPboProductStartupAlreadyHandledThisBoot");
						}
						VersionModel10 versionModel3 = versionModel ?? new VersionModel10();
						versionModel3.BootIdentity = dateTimeManager.GetText();
						versionModel3.ConsumedBootIdentity = dateTimeManager.GetText();
						versionModel3.CpuKey = BoosterX.Core.CpuNameModelHelper2.FormatText(executablePathModel4.GetCpuNameModel());
						versionModel3.PlanHash = executablePathModel5.GetText5();
						versionModel3.SnapshotHash = CryptoHelper2.BuildText(versionModel2);
						versionModel3.Status = InProgressMode.InProgress;
						versionModel3.ReasonKey = null;
						versionModel3.ClaimedUtc = DateTime.UtcNow;
						versionModel3.FinishedUtc = null;
						versionModel3.LastApplyResult = null;
						versionModel3.HardwareCommandAttempted = false;
						_versionModelHandler.ApplyVersionModel10(versionModel3);
						CoreController36 coreController = FirmwareIntentServiceHelper.ResolveCoreController36(dateTimeManager.GetText(), _firmwareIntentService);
						if (coreController.Validate())
						{
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Suppressed, coreController.GetText(), flag4: false, flag5: false, flag6: false, null, flag8: false);
						}
						CoreController34 coreController2 = VersionModelHelper.ResolveCoreController34(versionModel2, executablePathModel4.GetCpuNameModel(), executablePathModel4.GetNormalizedCoreIndexModelManager());
						if (!coreController2.GetFlag())
						{
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Suppressed, coreController2.GetText(), flag4: false, flag5: false, flag6: false, null, flag8: false);
						}
						string text2;
						Dictionary<AmdPboControl, int> dictionary = TryResolve(versionModel2, executablePathModel4.GetCpuNameModel(), executablePathModel4.GetNormalizedCoreIndexModelManager(), out text2);
						if (text2 != null)
						{
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Suppressed, text2, flag4: false, flag5: false, flag6: false, null, flag8: false);
						}
						IReadOnlyList<ControlModelManager> readOnlyList = MixedCoVectorHelper.ResolveControlModelManager(executablePathModel4.GetCpuNameModel(), executablePathModel4.GetNormalizedCoreIndexModelManager(), versionModel2.CurveOptimizer);
						if (readOnlyList.Any((ControlModelManager controlModelMa5) => !controlModelMa5.GetFlag() || !controlModelMa5.GetFlag2()) || (readOnlyList.Count > 0 && !(versionModel2.QualifiedControls ?? Array.Empty<AmdPboControl>()).Contains(versionModel2.CurveOptimizer.ContainsKey("all") ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore)))
						{
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Suppressed, "AmdPboProductStartupUnqualifiedControl", flag4: false, flag5: false, flag6: false, null, flag8: false);
						}
						if ((dictionary.Count > 0 && _selector == null) || (readOnlyList.Count > 0 && _factory3 == null))
						{
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Failed, "AmdPboProductStartupApplyNotBound", flag4: false, flag5: false, flag6: false, null, flag8: false);
						}
						bool flag = false;
						BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel2;
						try
						{
							cancellationToken.ThrowIfCancellationRequested();
							if ((_versionModelHandler.GetVersionModel10()?.EmergencyDisabled ?? false) || !IsValidVersionModel20(versionModel2))
							{
								return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.EmergencyDisabled, "AmdPboProductStartupEmergencyDisabled", flag4: false, flag5: false, flag6: true, null, flag8: false);
							}
							flag = true;
							BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel = ((dictionary.Count > 0) ? (await _selector(executablePathModel4.GetCpuNameModel(), dictionary, cancellationToken)) : new BoosterX.Modules.Common.Utils.Hardware.ReasonModel4
							{
								Status = BlockedMode3.Applied
							});
							reasonModel2 = reasonModel;
							if (reasonModel2 != null && reasonModel2.Status == BlockedMode3.Applied && readOnlyList.Count > 0)
							{
								cancellationToken.ThrowIfCancellationRequested();
								if (!(_versionModelHandler.GetVersionModel10()?.EmergencyDisabled ?? false) && IsValidVersionModel20(versionModel2))
								{
									GuidManager guidManager = await _factory3(executablePathModel4.GetCpuNameModel(), executablePathModel4.GetNormalizedCoreIndexModelManager(), versionModel2.CurveOptimizer, cancellationToken);
									bool flag2 = reasonModel2.GetFlag() || (guidManager?.GetFlag() ?? false);
									if (guidManager != null && guidManager.Validate() && !guidManager.GetFlag2())
									{
										return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Applied, null, flag2, flag5: false, flag6: false, reasonModel2, flag8: true);
									}
									return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), flag2 ? DisabledMode3.Ambiguous : DisabledMode3.Suppressed, "AmdPboProductStartupTransportAmbiguous", flag2, flag2, flag2, reasonModel2, flag8: false);
								}
								return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.PartiallyApplied, "AmdPboProductStartupEmergencyDisabled", reasonModel2.GetFlag(), flag5: true, flag6: true, reasonModel2, flag8: false);
							}
						}
						catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
						{
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Failed, "AmdPboProductStartupApplyCancelled", flag, flag, flag, null, flag8: false);
						}
						catch (Exception exception2)
						{
							_exceptionHandler.RunActionString("[AmdStartup] startup apply threw; outcome recorded as failed", exception2);
							return ResolveDisabledModeManagerVersionModel10(null, dateTimeManager.GetText(), DisabledMode3.Failed, "AmdPboProductStartupApplyException", flag4: true, flag5: true, flag6: false, null, flag8: false);
						}
						return ResolveDisabledModeManager(dateTimeManager.GetText(), reasonModel2);
					}
				}
				return CreateDisabledModeManager(DisabledMode3.AlreadyInProgress, "AmdPboProductStartupApplyAlreadyInProgress");
			}
			catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				_exceptionHandler.RunActionString("[AmdStartup] claim/dispatch journal failed; durable evidence preserved", ex3);
				return CreateDisabledModeManager(DisabledMode3.Suppressed, "AmdPboProductStartupJournalUnreadable");
			}
			finally
			{
				_semaphore.Release();
			}
		}
		return CreateDisabledModeManager(DisabledMode3.BootIdentityUnavailable, "AmdPboProductStartupBootIdentityUnavailable");
	}

	internal RegisteredModeManager ResolveRegisteredModeManager(string value)
	{
		RegisteredModeManager registeredModeManager = BoosterXAmdStartupApplyHelper.ResolveRegisteredModeManager(_amdStartup, _amdStartupSnapshot, _versionModelHandler, value);
		_exceptionHandler.RunAction($"[AmdStartup] emergency disable; registrar={registeredModeManager.GetRegisteredMode()}; hardware_writes=0");
		return registeredModeManager;
	}

	private bool IsValidVersionModel20(VersionModel20 versionModel20)
	{
		VersionModelManager3 versionModelManager = _amdStartupSnapshot.ReadFile();
		if (versionModelManager.GetFlag())
		{
			return CryptoHelper2.BuildText(versionModelManager.GetVersionModel20()) == CryptoHelper2.BuildText(versionModel20);
		}
		return false;
	}

	private DisabledModeManager ResolveDisabledModeManager(string value, BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel4)
	{
		BlockedMode3 blockedMode = reasonModel4?.Status ?? BlockedMode3.NotAttempted;
		bool flag = reasonModel4?.GetFlag() ?? false;
		return blockedMode switch
		{
			BlockedMode3.Applied => ResolveDisabledModeManagerVersionModel10(null, value, DisabledMode3.Applied, null, flag, flag5: false, flag6: false, reasonModel4, flag8: true), 
			BlockedMode3.PartiallyApplied => ResolveDisabledModeManagerVersionModel10(null, value, DisabledMode3.PartiallyApplied, "AmdPboProductStartupPartialApply", flag4: true, flag5: true, flag6: false, reasonModel4, flag8: false), 
			BlockedMode3.CommandRejected => ResolveDisabledModeManagerVersionModel10(null, value, DisabledMode3.Rejected, "AmdPboProductStartupCommandRejected", flag4: true, flag5: true, flag6: false, reasonModel4, flag8: false), 
			BlockedMode3.TransportAmbiguous => ResolveDisabledModeManagerVersionModel10(null, value, DisabledMode3.Ambiguous, "AmdPboProductStartupTransportAmbiguous", flag4: true, flag5: true, flag6: true, reasonModel4, flag8: false), 
			_ => ResolveDisabledModeManagerVersionModel10(null, value, DisabledMode3.Suppressed, "AmdPboProductStartupRuntimeBlocked", flag, flag5: false, flag6: false, reasonModel4, flag8: false), 
		};
	}

	private DisabledModeManager ResolveDisabledModeManagerVersionModel10(VersionModel10 versionModel10, string text, DisabledMode3 disabledMode3, string text3, bool flag4, bool flag5, bool flag6, BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel4, bool flag8)
	{
		bool flag9 = flag6;
		int num = 0;
		try
		{
			VersionModel10 versionModel11 = _versionModelHandler.GetVersionModel10() ?? versionModel10 ?? new VersionModel10();
			versionModel11.BootIdentity = text;
			versionModel11.Status = ResolveInProgressMode(disabledMode3);
			versionModel11.ReasonKey = text3;
			versionModel11.FinishedUtc = DateTime.UtcNow;
			versionModel11.HardwareCommandAttempted |= flag4;
			versionModel11.LastApplyResult = reasonModel4?.Status.ToString();
			if (flag8)
			{
				versionModel11.ConsecutiveFailures = 0;
			}
			else if (flag5)
			{
				versionModel11.ConsecutiveFailures++;
			}
			versionModel11.CircuitOpen = versionModel11.CircuitOpen || flag6 || versionModel11.ConsecutiveFailures >= 2;
			flag9 = versionModel11.CircuitOpen;
			num = versionModel11.ConsecutiveFailures;
			_versionModelHandler.ApplyVersionModel10(versionModel11);
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] failed to persist the startup apply outcome", exception);
		}
		_exceptionHandler.RunAction(string.Format("[AmdStartup] startup_result={0}; reason={1}; attempted={2}; ", disabledMode3, text3 ?? "-", flag4) + string.Format("failures={0}; circuit_open={1}; hardware_writes={2}", num, flag9, flag4 ? "unknown" : "0"));
		DisabledModeManager disabledModeManager = new DisabledModeManager();
		disabledModeManager.SetDisabledMode3(disabledMode3);
		disabledModeManager.SetText(text3);
		disabledModeManager.SetFlag(flag4);
		disabledModeManager.SetFlagBoolean(flag9);
		disabledModeManager.SetFlag2(enabled: false);
		disabledModeManager.SetReasonModel4(reasonModel4);
		return disabledModeManager;
	}

	private static Dictionary<AmdPboControl, int> TryResolve(VersionModel20 versionModel20, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2, out string text3)
	{
		text3 = null;
		Dictionary<AmdPboControl, int> dictionary = new Dictionary<AmdPboControl, int>();
		if (versionModel20.Controls != null && versionModel20.CurveOptimizer != null && (versionModel20.Controls.Count != 0 || versionModel20.CurveOptimizer.Count != 0))
		{
			IReadOnlyList<CSummitCPUModeManager> source = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input2, null);
			uint count = cpuNameModel?.GetReasonModel14()?.GetNullable8() ?? (cpuNameModel?.GetUInt32Manager()?.GetNullable13()).GetValueOrDefault();
			{
				foreach (KeyValuePair<AmdPboControl, int> keyValuePair in versionModel20.Controls)
				{
					object obj;
					if ((versionModel20.QualifiedControls ?? Array.Empty<AmdPboControl>()).Contains(keyValuePair.Key))
					{
						CSummitCPUModeManager cSummitCPUModeManager = source.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode2) => cSummitCPUMode2.GetAmdPboControl() == keyValuePair.Key);
						if (cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag6())
						{
							if (BoosterX.Core.CpuNameModelHelper2.CreateBoolean(cpuNameModel, keyValuePair.Key, keyValuePair.Value, count))
							{
								if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCpuNameModel(cpuNameModel, keyValuePair.Key, keyValuePair.Value, count, out var _))
								{
									dictionary[keyValuePair.Key] = keyValuePair.Value;
									continue;
								}
								text3 = "AmdPboProductBlockEncodingFailed";
								return dictionary;
							}
							text3 = "AmdPboProductBlockValueOutOfRange";
							return dictionary;
						}
						if (cSummitCPUModeManager != null)
						{
							obj = cSummitCPUModeManager.GetText2();
							if (obj != null)
							{
								goto IL_01c4;
							}
						}
						obj = "AmdPboProductBlockRuntimeUnqualified";
						goto IL_01c4;
					}
					text3 = "AmdPboProductStartupUnqualifiedControl";
					return dictionary;
					IL_01c4:
					text3 = (string)obj;
					return dictionary;
				}
				return dictionary;
			}
		}
		text3 = "AmdPboProductProfileValueInvalid";
		return dictionary;
	}

	private static bool IsValidInProgressMode(InProgressMode inProgressMode)
	{
		if ((uint)(inProgressMode - 1) <= 7u)
		{
			return true;
		}
		return false;
	}

	private static InProgressMode ResolveInProgressMode(DisabledMode3 disabledMode3)
	{
		return disabledMode3 switch
		{
			DisabledMode3.Disabled => InProgressMode.Disabled, 
			DisabledMode3.EmergencyDisabled => InProgressMode.Disabled, 
			DisabledMode3.CircuitOpen => InProgressMode.CircuitOpen, 
			DisabledMode3.Suppressed => InProgressMode.Suppressed, 
			DisabledMode3.Applied => InProgressMode.Applied, 
			DisabledMode3.PartiallyApplied => InProgressMode.PartiallyApplied, 
			DisabledMode3.Rejected => InProgressMode.Rejected, 
			DisabledMode3.Ambiguous => InProgressMode.Ambiguous, 
			_ => InProgressMode.Failed, 
		};
	}

	private static string GetText()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			return process.MainModule?.FileName;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static DisabledModeManager CreateDisabledModeManager(DisabledMode3 disabledMode3, string text)
	{
		DisabledModeManager disabledModeManager = new DisabledModeManager();
		disabledModeManager.SetDisabledMode3(disabledMode3);
		disabledModeManager.SetText(text);
		return disabledModeManager;
	}
}
