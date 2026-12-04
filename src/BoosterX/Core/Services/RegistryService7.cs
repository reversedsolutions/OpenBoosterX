using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService7
{
	public ExePathModel ResolveExePathModel(string value)
	{
		RegistryHive hive = RegistryHive.CurrentUser;
		HashSet<string> hashSet = ReadRegistryValue(RegistryHive.CurrentUser, value);
		if (hashSet == null)
		{
			hashSet = ReadRegistryValue(RegistryHive.LocalMachine, value);
			if (hashSet != null)
			{
				hive = RegistryHive.LocalMachine;
			}
		}
		if (hashSet == null)
		{
			hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		}
		return new ExePathModel(value, hive, hashSet);
	}

	public void WriteRegistryValue(ExePathModel exePathModel)
	{
		if (exePathModel == null || string.IsNullOrWhiteSpace(exePathModel.ExePath))
		{
			return;
		}
		exePathModel.RunAction2();
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(exePathModel.GetRegistryHive(), RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.CreateSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\AppCompatFlags\\Layers", writable: true);
			registryKey2?.SetValue(exePathModel.ExePath, string.Join(" ", exePathModel.GetHashSet()), RegistryValueKind.String);
		}
		catch
		{
		}
	}

	private static HashSet<string> ReadRegistryValue(RegistryHive hive, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\AppCompatFlags\\Layers", writable: false);
			string text2 = registryKey2?.GetValue(text) as string;
			if (string.IsNullOrWhiteSpace(text2))
			{
				return null;
			}
			return text2.Split((char[])null, StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.OrdinalIgnoreCase);
		}
		catch
		{
			return null;
		}
	}
}
