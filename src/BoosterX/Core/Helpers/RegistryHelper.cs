using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class RegistryHelper
{
	private static string FormatText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return "SOFTWARE\\BoosterX\\" + value;
		}
		return "SOFTWARE\\BoosterX";
	}

	public static string ReadRegistryValue(string value, string text)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(FormatText(value), writable: false);
			return registryKey?.GetValue(text)?.ToString();
		}
		catch
		{
			return null;
		}
	}

	public static void WriteRegistryValue(string value, string text, string text2)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(FormatText(value), writable: true);
			if (registryKey != null)
			{
				if (text2.IsNullOrEmptyOrLiteralNull())
				{
					registryKey.DeleteValue(text, throwOnMissingValue: false);
				}
				else
				{
					registryKey.SetValue(text, text2, RegistryValueKind.String);
				}
			}
		}
		catch
		{
		}
	}

	public static List<string> ReadRegistryValueString(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(FormatText(value), writable: false) ?? Registry.LocalMachine.CreateSubKey(FormatText(value), writable: true);
			return registryKey?.GetSubKeyNames().ToList();
		}
		catch
		{
			return null;
		}
	}
}
