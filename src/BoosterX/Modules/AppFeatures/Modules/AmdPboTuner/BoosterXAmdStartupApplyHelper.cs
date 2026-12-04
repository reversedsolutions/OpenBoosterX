using System;
using BoosterX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class BoosterXAmdStartupApplyHelper
{
	internal static RegisteredModeManager ResolveRegisteredModeManager(IAmdStartup amdStartup, AmdStartupSnapshot amdStartupSnapshot, VersionModelHandler versionModelHandler, string text3)
	{
		using IDisposable disposable = versionModelHandler?.EnsureDirectory();
		if (disposable == null)
		{
			RegisteredModeManager registeredModeManager = new RegisteredModeManager();
			registeredModeManager.SetRegisteredMode(RegisteredMode.Failed);
			registeredModeManager.SetText("AmdPboProductStartupApplyAlreadyInProgress");
			return registeredModeManager;
		}
		string reasonKey = (string.IsNullOrWhiteSpace(text3) ? "AmdPboProductStartupEmergencyDisabled" : text3);
		RegisteredModeManager registeredModeManager2;
		if (amdStartup != null)
		{
			registeredModeManager2 = amdStartup.ResolveRegisteredModeManager3("BoosterXAmdStartupApply");
			if (registeredModeManager2 != null)
			{
				goto IL_0076;
			}
		}
		registeredModeManager2 = new RegisteredModeManager();
		registeredModeManager2.SetRegisteredMode(RegisteredMode.NotRegistered);
		registeredModeManager2.SetTextString("BoosterXAmdStartupApply");
		registeredModeManager2.SetText("AmdPboProductStartupRegistrarUnbound");
		goto IL_0076;
		IL_0076:
		RegisteredModeManager registeredModeManager3 = registeredModeManager2;
		bool flag = false;
		try
		{
			amdStartupSnapshot?.DeletePath();
		}
		catch (Exception)
		{
			flag = true;
		}
		try
		{
			VersionModel10 versionModel;
			if (versionModelHandler != null)
			{
				versionModel = versionModelHandler.GetVersionModel10();
				if (versionModel != null)
				{
					goto IL_00a0;
				}
			}
			versionModel = new VersionModel10();
			goto IL_00a0;
			IL_00a0:
			VersionModel10 versionModel2 = versionModel;
			if (versionModel2.ClaimedUtc.HasValue && string.IsNullOrWhiteSpace(versionModel2.ConsumedBootIdentity))
			{
				versionModel2.ConsumedBootIdentity = versionModel2.BootIdentity;
			}
			versionModel2.Registered = false;
			versionModel2.EmergencyDisabled = true;
			versionModel2.CircuitOpen = true;
			versionModel2.Status = InProgressMode.Disabled;
			versionModel2.ReasonKey = reasonKey;
			versionModel2.FinishedUtc = DateTime.UtcNow;
			versionModelHandler?.ApplyVersionModel10(versionModel2);
		}
		catch (Exception)
		{
			flag = true;
		}
		RegisteredModeManager registeredModeManager4;
		if (!flag)
		{
			registeredModeManager4 = registeredModeManager3;
		}
		else
		{
			registeredModeManager4 = new RegisteredModeManager();
			registeredModeManager4.SetRegisteredMode(RegisteredMode.Failed);
			registeredModeManager4.SetTextString("BoosterXAmdStartupApply");
			registeredModeManager4.SetText("AmdPboProductStartupJournalUnreadable");
		}
		return registeredModeManager4;
	}
}
