using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class StableIdModelManagerHelper
{
	internal static string FormatText(string value)
	{
		return value + "Desc";
	}

	internal static IReadOnlyList<string> ResolveString(StableIdModelManager stableIdModelManager)
	{
		if (stableIdModelManager?.GetStableIdModel() == null)
		{
			return Array.Empty<string>();
		}
		List<string> items = new List<string>();
		ApplyCollection(items, stableIdModelManager.GetStableIdModel());
		foreach (StableIdModel item in stableIdModelManager.GetList4())
		{
			ApplyCollection(items, item);
		}
		foreach (KindModel item2 in stableIdModelManager.GetList())
		{
			AddEntry(items, item2?.Name);
			AddEntry(items, item2?.Description);
			AddEntry(items, item2?.Path);
			AddEntry(items, item2?.GetKeyModel4()?.Name);
			AddEntry(items, item2?.GetKeyModel4()?.Runs);
			AddEntry(items, item2?.GetKeyModel4()?.Path);
		}
		foreach (KeyModel4 item3 in stableIdModelManager.GetList3())
		{
			AddEntry(items, item3?.Name);
			AddEntry(items, item3?.Runs);
			AddEntry(items, item3?.Path);
		}
		List<string> list = ResolveString3(items).ToList();
		if (TweakingModeHelper.IsValidStableIdModelManager5(stableIdModelManager))
		{
			list.Add("BackgroundActivityWarningWebView2Runtime");
		}
		return list;
	}

	internal static IReadOnlyList<string> ResolveString2(string value, string text, string text2, string text3)
	{
		return ResolveString3(new string[4] { value, text, text2, text3 });
	}

	private static IReadOnlyList<string> ResolveString3(IEnumerable<string> items)
	{
		string[] source = items.Select(FormatTextString).Where((string value3) => value3.Length > 0).Distinct(StringComparer.Ordinal)
			.ToArray();
		List<string> list = new List<string>();
		if (source.Any(ContainsItem))
		{
			list.Add("BackgroundActivityWarningMicrosoftGamingServices");
		}
		if (source.Any(ContainsItemString))
		{
			list.Add("BackgroundActivityWarningWindowsExperiencePack");
		}
		if (source.Any((string value4) => value4.Contains("gameinputredistservice")))
		{
			list.Add("BackgroundActivityWarningGameInputRedistService");
		}
		if (source.Any((string value5) => value5.Contains("ipoverusbsvc")))
		{
			list.Add("BackgroundActivityWarningIpOverUsbSvc");
		}
		return list;
	}

	private static void ApplyCollection(ICollection<string> items, StableIdModel stableIdModel)
	{
		if (stableIdModel != null)
		{
			AddEntry(items, stableIdModel.StableId);
			AddEntry(items, stableIdModel.DisplayName);
			AddEntry(items, stableIdModel.InstallLocation);
			AddEntry(items, stableIdModel.DisplayIcon);
			AddEntry(items, stableIdModel.PackageName);
			AddEntry(items, stableIdModel.RegistryPath);
		}
	}

	private static void AddEntry(ICollection<string> items, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			items.Add(text);
		}
	}

	private static bool ContainsItem(string value)
	{
		if (!(value == "gamingservices") && !(value == "gamingservicesnet"))
		{
			return value.Contains("microsoftgamingservices");
		}
		return true;
	}

	private static bool ContainsItemString(string value)
	{
		if (!value.Contains("microsoftwindowsclientwebexperience"))
		{
			return value.Contains("windowswebexperiencepack");
		}
		return true;
	}

	private static string FormatTextString(string value)
	{
		return new string((value ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());
	}
}
