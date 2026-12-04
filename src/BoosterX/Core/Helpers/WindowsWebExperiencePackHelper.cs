using System;
using System.Linq;
using BoosterX.Domain.Tweaks;

namespace BoosterX.Core;

internal static class WindowsWebExperiencePackHelper
{
	private static readonly string[] _entries = new string[12]
	{
		"BoosterX.ShellExtension", "WindowsWebExperiencePack", "MicrosoftWindows.Client.WebExperience", "Microsoft.OneDrive", "OneDrive", "Microsoft.MicrosoftEdge", "MicrosoftEdge", "Microsoft.WidgetsPlatformRuntime", "MicrosoftCorporationII.WinAppRuntime", "Microsoft.WinAppRuntime",
		"Microsoft.WindowsAppRuntime", "WinAppRuntime"
	};

	private static readonly string[] _entries2 = new string[12]
	{
		"Microsoft.GamingApp", "Microsoft.XboxSpeechToTextOverlay", "Microsoft.Xbox", "Microsoft.Bing", "Microsoft.ScreenSketch", "Microsoft.YourPhone", "Microsoft.WindowsTerminal", "Microsoft.ZuneMusic", "Microsoft.StorePurchaseApp", "MicrosoftWindows.CrossDevice",
		"Microsoft.WindowsNotepad", "Microsoft.Windows.Photos"
	};

	internal static bool IsValidDisplayNameModel3(DisplayNameModel3 displayNameModel3, TweakingMode tweakingMode)
	{
		if (displayNameModel3 != null && !IsValidDisplayNameModel32(displayNameModel3))
		{
			if (tweakingMode == TweakingMode.Safe)
			{
				return !IsValidDisplayNameModel33(displayNameModel3);
			}
			return true;
		}
		return false;
	}

	private static bool IsValidDisplayNameModel32(DisplayNameModel3 displayNameModel3)
	{
		return Validate(displayNameModel3.Name, _entries);
	}

	private static bool IsValidDisplayNameModel33(DisplayNameModel3 displayNameModel3)
	{
		return Validate(displayNameModel3.Name, _entries2);
	}

	private static bool Validate(string value, string[] values)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return values.Any((string value2) => value.StartsWith(value2, StringComparison.OrdinalIgnoreCase));
	}
}
