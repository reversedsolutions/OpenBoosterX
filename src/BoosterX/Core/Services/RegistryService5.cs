using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class RegistryService5 : IRegistry4
{
	public void CleanupResources(string value, string text, string text2, string text3)
	{
		string text4 = FormatText(value);
		if (string.IsNullOrWhiteSpace(text4))
		{
			return;
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\" + text4 + "\\PerfOptions");
			WriteRegistryValue(registryKey, "CpuPriorityClass", text);
			WriteRegistryValue(registryKey, "IoPriority", text2);
			WriteRegistryValue(registryKey, "PagePriority", text3);
		}
		catch
		{
		}
	}

	void IRegistry4.CleanupResources(string value, string text, string text2, string text3)
	{

		this.CleanupResources(value, text, text2, text3);
	}

	public void ReadRegistryValue(string value)
	{
		string text = FormatText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			Registry.LocalMachine.DeleteSubKeyTree("SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\" + text + "\\PerfOptions", throwOnMissingSubKey: false);
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\" + text, writable: true);
			if (registryKey != null && registryKey.SubKeyCount == 0 && registryKey.ValueCount == 0)
			{
				Registry.LocalMachine.DeleteSubKey("SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\" + text, throwOnMissingSubKey: false);
			}
		}
		catch
		{
		}
	}

	void IRegistry4.ReadRegistryValue(string value)
	{

		this.ReadRegistryValue(value);
	}

	public StringData3 ReadRegistryValue2(string value)
	{
		string text = FormatText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return StringData3.GetInstance();
		}
		if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
		{
			return StringData3.GetInstance();
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\" + text + "\\PerfOptions");
			if (registryKey == null)
			{
				return StringData3.GetInstance();
			}
			string value2 = ReadRegistryValueRegistryKey(registryKey, "CpuPriorityClass");
			string text2 = ReadRegistryValueRegistryKey(registryKey, "IoPriority");
			string text3 = ReadRegistryValueRegistryKey(registryKey, "PagePriority");
			return new StringData3(value2, text2, text3);
		}
		catch
		{
			return StringData3.GetInstance();
		}
	}

	StringData3 IRegistry4.ReadRegistryValue2(string value)
	{

		return this.ReadRegistryValue2(value);
	}

	private static void WriteRegistryValue(RegistryKey registryKey, string text, string text2)
	{
		if (registryKey != null)
		{
			int result;
			if (string.IsNullOrWhiteSpace(text2))
			{
				registryKey.DeleteValue(text, throwOnMissingValue: false);
			}
			else if (int.TryParse(text2, out result))
			{
				registryKey.SetValue(text, result, RegistryValueKind.DWord);
			}
		}
	}

	private static string ReadRegistryValueRegistryKey(RegistryKey registryKey, string text)
	{
		string text2;
		if (registryKey != null)
		{
			object value = registryKey.GetValue(text);
			if (value != null)
			{
				text2 = value.ToString();
				if (text2 != null)
				{
					goto IL_0022;
				}
			}
		}
		text2 = string.Empty;
		goto IL_0022;
		IL_0022:
		return text2;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim().Trim('"');
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			value += ".exe";
		}
		return value;
	}
}
