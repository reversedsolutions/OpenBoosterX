using System.Diagnostics;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal static class MsconfigHelper
{
	internal static void RunAction(bool enabled)
	{
		if (enabled)
		{
			RunAction2(GetText());
		}
		else
		{
			PowershellHelper.RunAction4("DualBootContextMenu", DisabledDevicesService.Text43);
		}
	}

	internal static bool Validate()
	{
		return PowershellHelper.Validate("DualBootContextMenu", "Dual Boot", GetText(), "-dualboot", PowershellHelper.FormatText("msconfig.exe", 0));
	}

	internal static void RunActionString(string value)
	{
		PowershellHelper.RunActionString("DualBootContextMenu", "Dual Boot", value, "-dualboot", PowershellHelper.FormatText("msconfig.exe", 0), DisabledDevicesService.Text43, 10);
	}

	private static void RunAction2(string value)
	{
		PowershellHelper.EnsureDirectory("DualBootContextMenu", "Dual Boot", value, "-dualboot", PowershellHelper.FormatText("msconfig.exe", 0), DisabledDevicesService.Text43, 10);
	}

	private static string GetText()
	{
		return Process.GetCurrentProcess().MainModule.FileName;
	}
}
