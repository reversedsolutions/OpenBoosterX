using System;
using System.IO;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class StartupApprovedServiceHelper
{
	private static readonly byte[] _buffer = new byte[12]
	{
		2, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};

	public static bool ReadRegistryValue(BoosterX.UI.FileMode fileMode, string text, string text2)
	{
		if (string.IsNullOrEmpty(text2))
		{
			return false;
		}
		try
		{
			if (TryGetValue(fileMode, text, out var hive, out var text3))
			{
				using (RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default))
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(text3);
					return Validate(registryKey2?.GetValue(text2));
				}
			}
			return false;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StartupApprovedService] Failed to read StartupApproved state for " + text2, exception);
			return false;
		}
	}

	public static void WriteRegistryValue(BoosterX.UI.FileMode fileMode, string text, string text2)
	{
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentException("StartupApproved value name is empty.", "name");
		}
		if (!TryGetValue(fileMode, text, out var hive, out var text3))
		{
			return;
		}
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default);
		using RegistryKey registryKey2 = registryKey.CreateSubKey(text3);
		if (registryKey2 == null)
		{
			throw new InvalidOperationException($"Failed to open StartupApproved key: {hive}\\{text3}");
		}
		registryKey2.SetValue(text2, _buffer, RegistryValueKind.Binary);
	}

	private static bool Validate(object value)
	{
		if (value is byte[] array && array.Length != 0)
		{
			return array[0] == 3;
		}
		return false;
	}

	private static bool TryGetValue(BoosterX.UI.FileMode fileMode, string text, out RegistryHive hive, out string text3)
	{
		hive = RegistryHive.CurrentUser;
		text3 = null;
		return fileMode switch
		{
			BoosterX.UI.FileMode.Registry => TryGetValueString(text, out hive, out text3), 
			BoosterX.UI.FileMode.File => TryGetValue2(text, out hive, out text3), 
			_ => false, 
		};
	}

	private static bool TryGetValueString(string value, out RegistryHive hive, out string text2)
	{
		hive = RegistryHive.CurrentUser;
		text2 = null;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		string text3 = FormatText(value);
		if (text3.StartsWith("HKEY_LOCAL_MACHINE\\", StringComparison.OrdinalIgnoreCase))
		{
			hive = RegistryHive.LocalMachine;
			text3 = text3.Substring(19);
		}
		else
		{
			if (!text3.StartsWith("HKEY_CURRENT_USER\\", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			hive = RegistryHive.CurrentUser;
			text3 = text3.Substring(18);
		}
		if (string.Equals(text3, "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", StringComparison.OrdinalIgnoreCase))
		{
			text2 = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";
			return true;
		}
		if (string.Equals(text3, "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Run", StringComparison.OrdinalIgnoreCase))
		{
			text2 = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run32";
			return true;
		}
		return false;
	}

	private static bool TryGetValue2(string value, out RegistryHive hive, out string text2)
	{
		hive = RegistryHive.CurrentUser;
		text2 = null;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		string value2 = FormatTextString(FormatText(value));
		string text3 = FormatTextString(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup));
		string text4 = FormatTextString(GetText());
		if (Matches(value2, text3))
		{
			hive = RegistryHive.LocalMachine;
			text2 = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder";
			return true;
		}
		if (Matches(value2, text4))
		{
			hive = RegistryHive.CurrentUser;
			text2 = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\StartupFolder";
			return true;
		}
		return false;
	}

	private static string GetText()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
		if (!string.IsNullOrEmpty(folderPath))
		{
			return folderPath;
		}
		return Path.Combine(DisabledDevicesService.Text3, "Microsoft\\Windows\\Start Menu\\Programs\\Startup");
	}

	private static string FormatText(string value)
	{
		if (value != null && value.EndsWith("\\AutorunsDisabled", StringComparison.OrdinalIgnoreCase))
		{
			return value.Substring(0, value.Length - 17);
		}
		return value;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		return Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
	}

	private static bool Matches(string value, string text)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
		{
			return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
