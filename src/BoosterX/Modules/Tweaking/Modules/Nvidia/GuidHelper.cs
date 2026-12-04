using System;
using System.Collections.Generic;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal static class GuidHelper
{
	private static readonly Dictionary<string, string> _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["WB25022503"] = "temp-folders",
		["WB0x80070005"] = "error-0x80070005",
		["WB0x80004002"] = "error-0x80004002",
		["WBWSL3"] = "wsl",
		["WBMSTSC"] = "remote-desktop",
		["WBWindows11DragAndDrop"] = "windows-11-drag-and-drop",
		["WBISOMounting"] = "iso-mounting",
		["WBInternetShortCut"] = "internet-shortcuts",
		["WBBluetoothHandsFree"] = "bluetooth-hands-free",
		["Vanguard requires CFG enabled (Valorant)"] = "vanguard-cfg",
		["WBPatchedWindowsLoaderEAC"] = "easy-anti-cheat-loader",
		["WBBlueStacks"] = "bluestacks",
		["WBAppxIncorrect"] = "appx",
		["WBDefenderFix"] = "defender-repair",
		["WBNightLightFix"] = "night-light",
		["WBNvidia3DAccessError"] = "nvidia-3d-access",
		["WBNightLightFix2"] = "night-light-reset",
		["WBMicrosoftStoreFullRepair"] = "microsoft-store-repair",
		["WBMicrosoftStoreInstall"] = "microsoft-store-install",
		["WBUpdatesFull"] = "windows-update",
		["WBDefender"] = "defender-restore",
		["WBWARP"] = "warp"
	};

	internal static string FormatText(string value)
	{
		string value2;
		return "builtin/" + (_cache.TryGetValue(value, out value2) ? value2 : value);
	}

	internal static string FormatTextGuid(Guid id, string text)
	{
		return $"tweak/{id:D}/{text}";
	}

	internal static string FormatTextString(string value)
	{
		return "catalog/" + value;
	}

	internal static string FormatText2(string value)
	{
		return "service/" + value;
	}
}
