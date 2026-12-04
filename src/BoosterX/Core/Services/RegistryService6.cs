using System;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService6 : IRegistry
{
	public string ReadRegistryValue(RegistryHive hive, RegistryView registryView, string text2, string text3)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
		using RegistryKey registryKey2 = registryKey.OpenSubKey(text2, writable: false);
		return registryKey2?.GetValue(text3, null, RegistryValueOptions.DoNotExpandEnvironmentNames) as string;
	}

	string IRegistry.ReadRegistryValue(RegistryHive hive, RegistryView registryView, string text2, string text3)
	{

		return this.ReadRegistryValue(hive, registryView, text2, text3);
	}

	public string[] ReadRegistryValue2(RegistryHive hive, RegistryView registryView, string text2)
	{
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, registryView);
		using RegistryKey registryKey2 = registryKey.OpenSubKey(text2, writable: false);
		string[] array;
		if (registryKey2 != null)
		{
			array = registryKey2.GetSubKeyNames();
			if (array != null)
			{
				goto IL_0026;
			}
		}
		array = Array.Empty<string>();
		goto IL_0026;
		IL_0026:
		return array;
	}

	string[] IRegistry.ReadRegistryValue2(RegistryHive hive, RegistryView registryView, string text2)
	{

		return this.ReadRegistryValue2(hive, registryView, text2);
	}
}
