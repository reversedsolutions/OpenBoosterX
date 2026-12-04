using System.Diagnostics;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class ProcessHelper
{
	internal static void RunAction(bool enabled)
	{
		if (enabled)
		{
			RunAction2(GetText());
		}
		else
		{
			PowershellHelper.RunAction4("PowerSchemeContextMenu", DisabledDevicesService.Text46);
		}
	}

	internal static bool Validate()
	{
		return PowershellHelper.Validate("PowerSchemeContextMenu", LocalizationService.GetString("PowerSchemeContextMenuCommand"), GetText(), "-powerscheme", PowershellHelper.FormatText("powercfg.cpl", 0));
	}

	internal static void RunActionString(string value)
	{
		PowershellHelper.RunActionString("PowerSchemeContextMenu", LocalizationService.GetString("PowerSchemeContextMenuCommand"), value, "-powerscheme", PowershellHelper.FormatText("powercfg.cpl", 0), DisabledDevicesService.Text46, 40);
	}

	private static void RunAction2(string value)
	{
		PowershellHelper.EnsureDirectory("PowerSchemeContextMenu", LocalizationService.GetString("PowerSchemeContextMenuCommand"), value, "-powerscheme", PowershellHelper.FormatText("powercfg.cpl", 0), DisabledDevicesService.Text46, 40);
	}

	private static string GetText()
	{
		return Process.GetCurrentProcess().MainModule.FileName;
	}
}
