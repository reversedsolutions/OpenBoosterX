using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class BackgroundProcessSafetyHelper
{
	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"smss", "csrss", "wininit", "services", "lsass", "winlogon", "svchost", "fontdrvhost", "dllhost", "dasHost",
		"conhost", "audiodg", "WUDFHost", "WmiPrvSE", "sihost", "RuntimeBroker", "dwm", "ctfmon", "vmms", "vmcompute",
		"explorer", "rundll32", "regsvr32", "taskhostw", "winspool", "spoolsv"
	};

	internal static bool ContainsItem(string value, string text)
	{
		string text2 = WindowsPathHelper.FormatText(value);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return true;
		}
		if (!WindowsPathHelper.Validate2(text2))
		{
			return TweakingModeHelper.IsValidKindModel(new KindModel
			{
				Path = text2
			});
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (string.Equals(Path.GetExtension(text2), ".exe", StringComparison.OrdinalIgnoreCase) && !__set.Contains(Path.GetFileNameWithoutExtension(text2)) && !WindowsPathHelper.Matches(text2, Path.Combine(folderPath, "System32", "drivers")) && !WindowsPathHelper.Matches(text2, Path.Combine(folderPath, "System32", "DriverStore")) && !WindowsPathHelper.Matches(text2, Path.Combine(folderPath, "SysWOW64", "drivers")) && !WindowsPathHelper.Matches(text2, Path.Combine(folderPath, "SysWOW64", "DriverStore")))
		{
			if (!string.IsNullOrWhiteSpace(text) && text.IndexOf("Microsoft", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return text.IndexOf("Windows", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return true;
		}
		return true;
	}

	internal static string FormatText(string value)
	{
		try
		{
			return FileVersionInfo.GetVersionInfo(value).CompanyName ?? string.Empty;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcessSafety] Cannot read executable identity: " + value, exception);
			return string.Empty;
		}
	}

	internal static bool Matches(KindModel kindModel)
	{
		if (kindModel != null && kindModel.Kind != ProcessMode.Driver && !TweakingModeHelper.IsValidKindModel(kindModel))
		{
			KeyModel4 keyModel = kindModel.GetKeyModel4();
			if (keyModel != null && keyModel.Type == BoosterX.UI.FileMode.Service && !string.IsNullOrEmpty(MatchPattern(keyModel.Name, keyModel.Runs)) && string.Equals(WindowsPathHelper.FormatText(keyModel.Runs), WindowsPathHelper.FormatText(kindModel.Path), StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return ContainsItem(kindModel.Path, kindModel.GetText());
		}
		return true;
	}

	internal static bool IsValidKeyModel4(KeyModel4 keyModel4)
	{
		if (keyModel4 == null)
		{
			return true;
		}
		if (keyModel4.Type == BoosterX.UI.FileMode.Service)
		{
			return !ReadRegistryValue(keyModel4.Name);
		}
		string value = WindowsPathHelper.FormatText(keyModel4.Runs);
		return ContainsItem(value, WindowsPathHelper.Validate2(value) ? FormatText(value) : null);
	}

	internal static bool IsValidStableIdModelManager(StableIdModelManager stableIdModelManager)
	{
		if (stableIdModelManager != null && !stableIdModelManager.GetList().Any(Matches))
		{
			return stableIdModelManager.GetList3().Any(IsValidKeyModel4);
		}
		return true;
	}

	internal static string MatchPattern(string value, string text)
	{
		if (!string.Equals(value, "Wallpaper Engine Service", StringComparison.OrdinalIgnoreCase))
		{
			return string.Empty;
		}
		Match match = Regex.Match(text ?? string.Empty, "^\\s*\"(?<host>[^\"]+)\"\\s+-p\\s+\"(?<target>[^\"]+)\"\\s*$", RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return string.Empty;
		}
		string a = WindowsPathHelper.FormatText(match.Groups["host"].Value);
		string text2 = WindowsPathHelper.FormatText(match.Groups["target"].Value);
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32");
		bool flag = string.Equals(a, Path.Combine(path, "wallpaperservice64.exe"), StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(a, Path.Combine(path, "wallpaperservice32.exe"), StringComparison.OrdinalIgnoreCase);
		if ((flag || flag2) && Path.IsPathRooted(text2) && !WindowsPathHelper.Validate2(text2) && string.Equals(Path.GetFileName(text2), flag ? "wallpaper64.exe" : "wallpaper32.exe", StringComparison.OrdinalIgnoreCase) && string.Equals(Path.GetFileName(Path.GetDirectoryName(text2)), "wallpaper_engine", StringComparison.OrdinalIgnoreCase))
		{
			return text2;
		}
		return string.Empty;
	}

	internal static bool ReadRegistryValue(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && !value.Any((char ch3) => !char.IsLetterOrDigit(ch3) && ch3 != ' ' && ch3 != '_' && ch3 != '-' && ch3 != '.'))
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
				string text = registryKey?.GetValue("ImagePath") as string;
				int value2 = ((registryKey?.GetValue("Type") is int num) ? num : 0);
				int count = ((registryKey?.GetValue("LaunchProtected") is int num2) ? num2 : 0);
				if (!Validate(value2, count))
				{
					return false;
				}
				string text2 = WindowsPathHelper.FormatText(text);
				if (!string.IsNullOrWhiteSpace(text2) && File.Exists(text2))
				{
					string text3 = MatchPattern(value, text);
					if (!string.IsNullOrEmpty(text3))
					{
						return File.Exists(text3);
					}
					return !ContainsItem(text2, WindowsPathHelper.Validate2(text2) ? FormatText(text2) : null);
				}
				return false;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[BackgroundProcessSafety] Cannot validate service: " + value, exception);
				return false;
			}
		}
		return false;
	}

	internal static bool Validate(int value, int count)
	{
		if ((value & 0x30) == 16 && (value & 0xF) == 0)
		{
			return count == 0;
		}
		return false;
	}

	internal static void RunAction(string value)
	{
		if (!ReadRegistryValue(value))
		{
			throw new InvalidOperationException("[BackgroundProcessSafety] Refusing to change a protected or unverifiable service: " + value);
		}
	}
}
