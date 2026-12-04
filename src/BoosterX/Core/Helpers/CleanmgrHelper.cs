using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class CleanmgrHelper
{
	internal static void RunAction(bool enabled)
	{
		if (enabled)
		{
			PowershellHelper.RunAction("JunkCleanupContextMenu", LocalizationService.GetString("JunkCleanupContextMenuCommand"), DisabledDevicesService.Text45, CoreUtility5.FormatText(GetCoreController33()), PowershellHelper.FormatText("cleanmgr.exe", 0), null, (PowershellOption)0, 30);
		}
		else
		{
			PowershellHelper.RunAction4("JunkCleanupContextMenu", DisabledDevicesService.Text45);
		}
	}

	internal static bool Validate()
	{
		return PowershellHelper.ValidateString("JunkCleanupContextMenu", LocalizationService.GetString("JunkCleanupContextMenuCommand"), DisabledDevicesService.Text45, CoreUtility5.FormatText(GetCoreController33()), PowershellHelper.FormatText("cleanmgr.exe", 0), null, (PowershellOption)0);
	}

	internal static void RunAction2()
	{
		PowershellHelper.RunAction3("JunkCleanupContextMenu", LocalizationService.GetString("JunkCleanupContextMenuCommand"), DisabledDevicesService.Text45, CoreUtility5.FormatText(GetCoreController33()), PowershellHelper.FormatText("cleanmgr.exe", 0), 30);
	}

	private static CoreController33 GetCoreController33()
	{
		CoreController33 coreController = new CoreController33();
		coreController.SetText(LocalizationService.GetString("JunkCleanupScriptTitle"));
		coreController.SetTextString(LocalizationService.GetString("JunkCleanupScriptStarting"));
		coreController.SetText2(LocalizationService.GetString("JunkCleanupScriptCleaningPath"));
		coreController.SetText3(LocalizationService.GetString("JunkCleanupScriptUserTemp"));
		coreController.SetText4(LocalizationService.GetString("JunkCleanupScriptWindowsTemp"));
		coreController.SetText5(LocalizationService.GetString("JunkCleanupScriptSetupLogs"));
		coreController.SetText6(LocalizationService.GetString("JunkCleanupScriptActiveSetupTemp"));
		coreController.SetText7(LocalizationService.GetString("JunkCleanupScriptDownloadedProgramFiles"));
		coreController.SetText8(LocalizationService.GetString("JunkCleanupScriptFreed"));
		coreController.SetText9(LocalizationService.GetString("JunkCleanupScriptSkipped"));
		coreController.SetText10(LocalizationService.GetString("JunkCleanupScriptFailed"));
		coreController.SetText11(LocalizationService.GetString("JunkCleanupScriptElevationError"));
		return coreController;
	}
}
