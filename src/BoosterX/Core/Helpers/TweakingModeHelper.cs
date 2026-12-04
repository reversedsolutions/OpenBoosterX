using System;
using System.Linq;
using BoosterX.Domain.Tweaks;

namespace BoosterX.Core;

internal static class TweakingModeHelper
{
	internal static bool IsValidStableIdModelManager(StableIdModelManager stableIdModelManager)
	{
		return IsValidStableIdModelManager2(stableIdModelManager, TweakingModeControllerService.GetInstance().GetTweakingMode());
	}

	internal static bool IsValidStableIdModelManager2(StableIdModelManager stableIdModelManager, TweakingMode tweakingMode)
	{
		if (IsValidStableIdModelManager7(stableIdModelManager))
		{
			return tweakingMode == TweakingMode.Expert;
		}
		return true;
	}

	internal static bool IsValidKindModel(KindModel kindModel)
	{
		if (!ContainsItem(kindModel?.Name, "mpdefendercoreservice") && !ContainsItem(kindModel?.Name, "msmpeng") && !ContainsItem(kindModel?.Name, "nissrv") && !ContainsItem(kindModel?.Path, "microsoftwindowsdefender"))
		{
			return ContainsItem(kindModel?.Path, "windowsdefenderplatform");
		}
		return true;
	}

	internal static bool IsValidStableIdModelManager3(StableIdModelManager stableIdModelManager)
	{
		if (!IsValidStableIdModelManager8(stableIdModelManager, "microsoftwindowsclientwebexperience"))
		{
			return IsValidStableIdModelManager8(stableIdModelManager, "windowswebexperiencepack");
		}
		return true;
	}

	internal static bool IsValidStableIdModelManager4(StableIdModelManager stableIdModelManager)
	{
		if (!IsValidStableIdModelManager8(stableIdModelManager, "microsoftwidgetsplatformruntime"))
		{
			return IsValidStableIdModelManager8(stableIdModelManager, "widgetsplatformruntime");
		}
		return true;
	}

	internal static bool IsValidStableIdModelManager5(StableIdModelManager stableIdModelManager)
	{
		if (!IsValidStableIdModelManager8(stableIdModelManager, "msedgewebview2") && !IsValidStableIdModelManager8(stableIdModelManager, "microsoftedgewebview2"))
		{
			return IsValidStableIdModelManager8(stableIdModelManager, "edgewebviewapplication");
		}
		return true;
	}

	internal static bool IsValidStableIdModelManager6(StableIdModelManager stableIdModelManager)
	{
		if (!IsValidStableIdModelManager3(stableIdModelManager) && !IsValidStableIdModelManager4(stableIdModelManager))
		{
			return stableIdModelManager?.GetList().Any((KindModel kindModel3) => ContainsItem(kindModel3?.Name, "widgetservice") || ContainsItem(kindModel3?.Name, "windowswidget") || string.Equals(FormatText(kindModel3?.Name), "widgets", StringComparison.Ordinal)) ?? false;
		}
		return true;
	}

	private static bool IsValidStableIdModelManager7(StableIdModelManager stableIdModelManager)
	{
		if (!IsValidStableIdModelManager8(stableIdModelManager, "microsoftonedrive"))
		{
			return IsValidStableIdModelManager8(stableIdModelManager, "onedrive");
		}
		return true;
	}

	private static bool IsValidStableIdModelManager8(StableIdModelManager stableIdModelManager, string text)
	{
		if (stableIdModelManager?.GetStableIdModel() == null)
		{
			return false;
		}
		if (!ContainsItem(stableIdModelManager.GetStableIdModel().StableId, text) && !ContainsItem(stableIdModelManager.GetStableIdModel().DisplayName, text) && !ContainsItem(stableIdModelManager.GetStableIdModel().PackageName, text))
		{
			return ContainsItem(stableIdModelManager.GetStableIdModel().InstallLocation, text);
		}
		return true;
	}

	private static bool ContainsItem(string value, string text)
	{
		return FormatText(value).Contains(text);
	}

	private static string FormatText(string value)
	{
		return new string((value ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}
}
