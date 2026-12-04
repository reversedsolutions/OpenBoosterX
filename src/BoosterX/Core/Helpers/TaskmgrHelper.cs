using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class TaskmgrHelper
{
	internal static void RunAction(bool enabled)
	{
		if (enabled)
		{
			PowershellHelper.RunAction("RamCacheContextMenu", LocalizationService.GetString("RamCacheContextMenuCommand"), DisabledDevicesService.Text44, CoreUtility21.FormatText(GetCoreController20()), PowershellHelper.FormatText("Taskmgr.exe", 0), null, (PowershellOption)0, 20);
		}
		else
		{
			PowershellHelper.RunAction4("RamCacheContextMenu", DisabledDevicesService.Text44);
		}
	}

	internal static bool Validate()
	{
		return PowershellHelper.ValidateString("RamCacheContextMenu", LocalizationService.GetString("RamCacheContextMenuCommand"), DisabledDevicesService.Text44, CoreUtility21.FormatText(GetCoreController20()), PowershellHelper.FormatText("Taskmgr.exe", 0), null, (PowershellOption)0);
	}

	internal static void RunAction2()
	{
		PowershellHelper.RunAction3("RamCacheContextMenu", LocalizationService.GetString("RamCacheContextMenuCommand"), DisabledDevicesService.Text44, CoreUtility21.FormatText(GetCoreController20()), PowershellHelper.FormatText("Taskmgr.exe", 0), 20);
	}

	private static CoreController20 GetCoreController20()
	{
		CoreController20 coreController = new CoreController20();
		coreController.SetText(LocalizationService.GetString("RamCacheScriptTitle"));
		coreController.SetTextString(LocalizationService.GetString("RamCacheScriptStarting"));
		coreController.SetText2(LocalizationService.GetString("RamCacheScriptBefore"));
		coreController.SetText3(LocalizationService.GetString("RamCacheScriptAfter"));
		coreController.SetText4(LocalizationService.GetString("RamCacheScriptFreed"));
		coreController.SetText5(LocalizationService.GetString("RamCacheScriptFailed"));
		coreController.SetText6(LocalizationService.GetString("RamCacheScriptElevationError"));
		return coreController;
	}
}
