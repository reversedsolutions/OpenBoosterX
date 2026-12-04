using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal static class RegistryHelper
{
	public static void WriteRegistryValue(IEnumerable<string> items)
	{
		string[] array;
		if (items != null)
		{
			array = items.Where((string value3) => !string.IsNullOrWhiteSpace(value3)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
			if (array != null)
			{
				goto IL_0043;
			}
		}
		array = Array.Empty<string>();
		goto IL_0043;
		IL_0043:
		string[] value4 = array;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\BoosterX\\ProcessX\\Watchdog", writable: true);
			registryKey?.SetValue("Processes", value4, RegistryValueKind.MultiString);
		}
		catch
		{
		}
	}

	public static string[] ReadRegistryValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\BoosterX\\ProcessX\\Watchdog", writable: false);
			return (registryKey?.GetValue("Processes") as string[]) ?? Array.Empty<string>();
		}
		catch
		{
			return Array.Empty<string>();
		}
	}

	public static void DeleteRegistryEntry()
	{
		try
		{
			Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\BoosterX\\ProcessX\\Watchdog", throwOnMissingSubKey: false);
		}
		catch
		{
		}
	}
}
