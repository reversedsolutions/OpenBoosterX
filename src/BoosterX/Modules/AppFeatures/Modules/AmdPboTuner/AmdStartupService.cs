using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdStartupService
{
	private readonly IAmdStartup _amdStartup;

	private readonly AmdStartupSnapshot _amdStartupSnapshot;

	private readonly VersionModelHandler _versionModelHandler;

	private readonly StartupProfileService _startupProfileService;

	private readonly FirmwareIntentService _firmwareIntentService;

	private readonly Func<string> _factory;

	private readonly Func<string> _factory2;

	private readonly ExceptionHandler _exceptionHandler;

	internal AmdStartupService(IAmdStartup amdStartup, AmdStartupSnapshot amdStartupSnapshot = null, VersionModelHandler versionModelHandler = null, StartupProfileService startupProfileService = null, FirmwareIntentService firmwareIntentService = null, Func<string> selector = null, Func<string> selector2 = null, ExceptionHandler exceptionHandler = null)
	{
		_amdStartup = amdStartup ?? throw new ArgumentNullException("registrar");
		_startupProfileService = startupProfileService ?? new StartupProfileService();
		_amdStartupSnapshot = amdStartupSnapshot ?? new AmdStartupSnapshot(_startupProfileService.GetText2());
		_versionModelHandler = versionModelHandler ?? new VersionModelHandler(_startupProfileService.GetText3());
		_firmwareIntentService = firmwareIntentService ?? FirmwareIntentService.Create();
		_factory = selector ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi);
		_factory2 = selector2 ?? new Func<string>(GetText2);
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
	}

	internal StateModel8 ResolveStateModel8(ExecutablePathModel2 executablePathModel2)
	{
		if (executablePathModel2 != null && executablePathModel2.GetFlag())
		{
			VersionModel17 versionModel = executablePathModel2.GetVersionModel17();
			if (versionModel != null && versionModel.ApplyAtStartupOptIn)
			{
				try
				{
					_startupProfileService.EnsureDirectory();
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					_exceptionHandler.RunActionString("[AmdStartup] storage protection unavailable", ex);
					return CreateStateModel8((AmdStartupOption)9, "AmdPboProductStartupRegistrationDenied");
				}
				try
				{
					using IDisposable disposable = _versionModelHandler.EnsureDirectory();
					if (disposable == null)
					{
						return CreateStateModel8((AmdStartupOption)4, "AmdPboProductStartupApplyAlreadyInProgress");
					}
					return ResolveStateModel8ExecutablePathModel2(executablePathModel2);
				}
				catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is BoosterXException3) ? 1 : 0) != 0)
				{
					_exceptionHandler.RunActionString("[AmdStartup] journal failure; registration suppressed", ex2);
					return CreateStateModel8((AmdStartupOption)4, "AmdPboProductStartupJournalUnreadable");
				}
			}
		}
		return CreateStateModel8((AmdStartupOption)0, "AmdPboProductStartupNotOptedIn");
	}

	private StateModel8 ResolveStateModel8ExecutablePathModel2(ExecutablePathModel2 executablePathModel2)
	{
		VersionModel17 versionModel = executablePathModel2?.GetVersionModel17();
		if (versionModel != null && executablePathModel2.GetFlag() && versionModel.ApplyAtStartupOptIn)
		{
			ReasonModel16 reasonModel = AmdProfileValidator.Check(versionModel, executablePathModel2.GetCpuNameModel(), executablePathModel2.GetNormalizedCoreIndexModelManager());
			CoreController36 coreController = FirmwareIntentServiceHelper.ResolveCoreController36(GetText(), _firmwareIntentService);
			ReasonModel12 reasonModel2 = AmdStartupGuardHelper.ResolveReasonModel12(versionModel, reasonModel, AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(executablePathModel2.GetCpuNameModel(), executablePathModel2.GetNormalizedCoreIndexModelManager(), null), coreController.Validate());
			switch (reasonModel2.State)
			{
			case DisabledMode.Disabled:
				return CreateStateModel8((AmdStartupOption)0, reasonModel2.Reason);
			case DisabledMode.ProfileIncompatible:
				return CreateStateModel8((AmdStartupOption)2, reasonModel2.Reason);
			case DisabledMode.RecoveryBlocked:
				return CreateStateModel8((AmdStartupOption)4, coreController.GetText() ?? reasonModel2.Reason);
			case DisabledMode.UnqualifiedControl:
				return CreateStateModel8((AmdStartupOption)3, reasonModel2.Reason);
			default:
			{
				VersionModel10 versionModel2 = GetVersionModel10();
				if (versionModel2 != null && versionModel2.EmergencyDisabled)
				{
					return CreateStateModel8((AmdStartupOption)6, versionModel2.ReasonKey ?? "AmdPboProductStartupEmergencyDisabled");
				}
				if ((versionModel2 != null && versionModel2.CircuitOpen) || (versionModel2 != null && versionModel2.ConsecutiveFailures >= 2))
				{
					return CreateStateModel8((AmdStartupOption)5, versionModel2.ReasonKey ?? "AmdPboProductStartupCircuitOpen");
				}
				string text = _factory2();
				ExecutablePathModelManager executablePathModelManager = CryptoHelper.ResolveExecutablePathModelManager(executablePathModel2.ExecutablePath ?? text, executablePathModel2.GetText(), _startupProfileService.GetText2(), text);
				if (!executablePathModelManager.GetFlag())
				{
					return CreateStateModel8(string.Equals(executablePathModelManager.GetText(), "AmdPboProductStartupExecutableChanged", StringComparison.Ordinal) ? ((AmdStartupOption)8) : ((AmdStartupOption)7), executablePathModelManager.GetText());
				}
				ExecutablePathModel3 executablePathModel3 = executablePathModelManager.GetExecutablePathModel3();
				RegisteredModeManager registeredModeManager = _amdStartup.ResolveRegisteredModeManager(executablePathModel3);
				if (registeredModeManager.GetRegisteredMode() == RegisteredMode.NotRegistered)
				{
					registeredModeManager = _amdStartup.ResolveRegisteredModeManager2(executablePathModel3);
				}
				if (registeredModeManager.Validate() && registeredModeManager.Validate2())
				{
					VersionModel20 versionModel3;
					try
					{
						versionModel3 = CryptoHelper2.ResolveVersionModel20(versionModel, flag: true);
						_amdStartupSnapshot.ApplyVersionModel20(versionModel3);
						_exceptionHandler.RunAction("[AmdProfile] operation=CreateStartupSnapshot; profile=" + versionModel3.ProfileName + "; controls=" + string.Join(",", versionModel3.Controls.Select((KeyValuePair<AmdPboControl, int> keyValuePair3) => keyValuePair3.Key.ToString() + "=" + keyValuePair3.Value)) + "; CO=" + string.Join(",", versionModel3.CurveOptimizer.Select((KeyValuePair<string, int> keyValuePair4) => keyValuePair4.Key + "=" + keyValuePair4.Value)) + "; result=Saved; tuning_writes=0");
					}
					catch (Exception exception)
					{
						_exceptionHandler.RunActionString("[AmdStartup] snapshot write failed; registration rolled back", exception);
						_amdStartup.ResolveRegisteredModeManager3(executablePathModel3.GetText());
						return CreateStateModel8((AmdStartupOption)10, "AmdPboProductStartupSnapshotWriteFailed");
					}
					VersionModel10 versionModel4 = versionModel2 ?? new VersionModel10();
					if (versionModel4.ClaimedUtc.HasValue && string.IsNullOrWhiteSpace(versionModel4.ConsumedBootIdentity))
					{
						versionModel4.ConsumedBootIdentity = versionModel4.BootIdentity;
					}
					versionModel4.Registered = true;
					versionModel4.EmergencyDisabled = false;
					versionModel4.CircuitOpen = false;
					versionModel4.ConsecutiveFailures = 0;
					versionModel4.BootIdentity = GetText();
					versionModel4.CpuKey = BoosterX.Core.CpuNameModelHelper2.FormatText(executablePathModel2.GetCpuNameModel());
					versionModel4.PlanHash = executablePathModel3.GetText5();
					versionModel4.SnapshotHash = CryptoHelper2.BuildText(versionModel3);
					versionModel4.Status = InProgressMode.None;
					versionModel4.ReasonKey = null;
					versionModel4.ClaimedUtc = null;
					versionModel4.FinishedUtc = null;
					versionModel4.LastApplyResult = null;
					versionModel4.HardwareCommandAttempted = false;
					ApplyVersionModel10(versionModel4);
					_exceptionHandler.RunAction($"[AmdStartup] phase=Register; profile={versionModel3.ProfileName}; plan_hash={executablePathModel3.GetText5()}; snapshot_hash={versionModel4.SnapshotHash}; boot={versionModel4.BootIdentity}; result={registeredModeManager.GetRegisteredMode()}; writes=0; hardware_writes=0");
					StateModel8 stateModel = new StateModel8();
					stateModel.State = (AmdStartupOption)11;
					stateModel.SetText(registeredModeManager.GetText());
					stateModel.SetExecutablePathModel3(executablePathModel3);
					stateModel.SetRegisteredMode(registeredModeManager.GetRegisteredMode());
					return stateModel;
				}
				return CreateStateModel8((registeredModeManager.GetRegisteredMode() == RegisteredMode.Denied) ? ((AmdStartupOption)9) : ((AmdStartupOption)10), registeredModeManager.GetText());
			}
			case DisabledMode.ImportedProfileUnreviewed:
				return CreateStateModel8((AmdStartupOption)1, reasonModel2.Reason);
			}
		}
		return CreateStateModel8((AmdStartupOption)0, "AmdPboProductStartupNotOptedIn");
	}

	internal StateModel8 GetStateModel8()
	{
		try
		{
			using IDisposable disposable = _versionModelHandler.EnsureDirectory();
			if (disposable == null)
			{
				return CreateStateModel8((AmdStartupOption)4, "AmdPboProductStartupApplyAlreadyInProgress");
			}
			return GetStateModel82();
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3) ? 1 : 0) != 0)
		{
			_exceptionHandler.RunActionString("[AmdStartup] journal failure; registration suppressed", ex);
			return CreateStateModel8((AmdStartupOption)4, "AmdPboProductStartupJournalUnreadable");
		}
	}

	private StateModel8 GetStateModel82()
	{
		VersionModel10 versionModel = GetVersionModel10() ?? new VersionModel10();
		if (versionModel.ClaimedUtc.HasValue && string.IsNullOrWhiteSpace(versionModel.ConsumedBootIdentity))
		{
			versionModel.ConsumedBootIdentity = versionModel.BootIdentity;
		}
		RegisteredModeManager registeredModeManager = _amdStartup.ResolveRegisteredModeManager3("BoosterXAmdStartupApply");
		RunAction();
		versionModel.Registered = false;
		versionModel.EmergencyDisabled = false;
		versionModel.CircuitOpen = false;
		versionModel.ConsecutiveFailures = 0;
		versionModel.Status = InProgressMode.Disabled;
		versionModel.ReasonKey = registeredModeManager.GetText() ?? "AmdPboProductStartupDisabled";
		versionModel.FinishedUtc = DateTime.UtcNow;
		versionModel.HardwareCommandAttempted = false;
		ApplyVersionModel10(versionModel);
		_exceptionHandler.RunAction($"[AmdStartup] disabled; registrar={registeredModeManager.GetRegisteredMode()}; hardware_writes=0");
		StateModel8 stateModel = new StateModel8();
		stateModel.State = ((!registeredModeManager.Validate()) ? ((AmdStartupOption)10) : ((AmdStartupOption)0));
		stateModel.SetText(registeredModeManager.GetText());
		stateModel.SetRegisteredMode(registeredModeManager.GetRegisteredMode());
		return stateModel;
	}

	internal StateModel8 ResolveStateModel8String(string value)
	{
		RegisteredModeManager registeredModeManager = BoosterXAmdStartupApplyHelper.ResolveRegisteredModeManager(_amdStartup, _amdStartupSnapshot, _versionModelHandler, value);
		_exceptionHandler.RunAction($"[AmdStartup] emergency disable; registrar={registeredModeManager.GetRegisteredMode()}; hardware_writes=0");
		StateModel8 stateModel = new StateModel8();
		stateModel.State = (registeredModeManager.Validate() ? ((AmdStartupOption)6) : ((AmdStartupOption)10));
		stateModel.SetText(registeredModeManager.GetText() ?? value);
		stateModel.SetRegisteredMode(registeredModeManager.GetRegisteredMode());
		return stateModel;
	}

	internal StateModel8 GetStateModel83()
	{
		try
		{
			using IDisposable disposable = _versionModelHandler.EnsureDirectory();
			if (disposable == null)
			{
				return CreateStateModel8((AmdStartupOption)4, "AmdPboProductStartupApplyAlreadyInProgress");
			}
			return GetStateModel84();
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3) ? 1 : 0) != 0)
		{
			_exceptionHandler.RunActionString("[AmdStartup] journal failure; registration suppressed", ex);
			return CreateStateModel8((AmdStartupOption)4, "AmdPboProductStartupJournalUnreadable");
		}
	}

	private StateModel8 GetStateModel84()
	{
		VersionModel10 versionModel = GetVersionModel10() ?? new VersionModel10();
		versionModel.EmergencyDisabled = false;
		versionModel.CircuitOpen = false;
		versionModel.ConsecutiveFailures = 0;
		versionModel.ReasonKey = null;
		InProgressMode status = versionModel.Status;
		if ((uint)(status - 8) <= 1u)
		{
			versionModel.Status = InProgressMode.None;
		}
		versionModel.FinishedUtc = DateTime.UtcNow;
		ApplyVersionModel10(versionModel);
		_exceptionHandler.RunAction("[AmdStartup] re-armed; registrar_untouched=True; hardware_writes=0");
		StateModel8 stateModel = new StateModel8();
		stateModel.State = (AmdStartupOption)12;
		stateModel.SetText("AmdPboProductStartupRearmed");
		return stateModel;
	}

	private VersionModel10 GetVersionModel10()
	{
		try
		{
			return _versionModelHandler.GetVersionModel10();
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] startup journal is unreadable", exception);
			throw;
		}
	}

	private void ApplyVersionModel10(VersionModel10 versionModel10)
	{
		try
		{
			_versionModelHandler.ApplyVersionModel10(versionModel10);
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] startup journal write failed", exception);
			throw;
		}
	}

	private void RunAction()
	{
		try
		{
			_amdStartupSnapshot.DeletePath();
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString("[AmdStartup] snapshot delete failed", exception);
		}
	}

	private string GetText()
	{
		try
		{
			return _factory();
		}
		catch (Exception)
		{
			return "unknown";
		}
	}

	private static string GetText2()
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

	private static StateModel8 CreateStateModel8(AmdStartupOption amdStartupOption, string text)
	{
		StateModel8 stateModel = new StateModel8();
		stateModel.State = amdStartupOption;
		stateModel.SetText(text);
		return stateModel;
	}
}
