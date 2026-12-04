using System;
using System.Management;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal static class CpuPerformanceStackHelper5
{
	private readonly struct Entry
	{
		private readonly int _number;

		private readonly int _number2;

		private readonly int _number3;

		private readonly byte __byte;

		public Entry(int value, int count, int count2, byte byteValue3)
		{
			_number = value;
			_number2 = count;
			_number3 = count2;
			__byte = byteValue3;
		}

		public int GetNumber()
		{
			return _number;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public int GetNumber3()
		{
			return _number3;
		}

		public byte GetByte()
		{
			return __byte;
		}
	}

	public static DisplayVersionModel ReadRegistryValue()
	{
		string text = null;
		string text2 = null;
		string displayVersion = null;
		string text3 = null;
		bool? boolean = null;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", writable: false);
			text = ReadRegistryValueRegistryKey(registryKey, "ProductName");
			text2 = ReadRegistryValueRegistryKey(registryKey, "EditionID");
			displayVersion = ReadRegistryValueRegistryKey(registryKey, "DisplayVersion") ?? ReadRegistryValueRegistryKey(registryKey, "ReleaseId");
			Entry entry = GetEntry();
			text3 = ReadRegistryValue2(registryKey, entry);
			text = FormatText(text, text2, entry);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Windows platform registry query failed", exception);
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT PCSystemType, PCSystemTypeEx FROM Win32_ComputerSystem");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					using (managementObject)
					{
						int num = CalculateValue(managementObject["PCSystemTypeEx"]);
						if (num == 0)
						{
							num = CalculateValue(managementObject["PCSystemType"]);
						}
						if (num > 0)
						{
							boolean = num == 2;
						}
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Windows platform WMI query failed", exception2);
		}
		DisplayVersionModel displayVersionModel = new DisplayVersionModel();
		displayVersionModel.SetText(text);
		displayVersionModel.SetTextString(text2);
		displayVersionModel.DisplayVersion = displayVersion;
		displayVersionModel.SetText2(text3);
		displayVersionModel.SetBoolean(boolean);
		displayVersionModel.SetBoolean2(SystemManagerHelper9.TryGetValueBoolean(out var enabled) ? new bool?(enabled) : null);
		return displayVersionModel;
	}

	private static string ReadRegistryValueRegistryKey(RegistryKey registryKey, string text)
	{
		return registryKey?.GetValue(text)?.ToString()?.Trim();
	}

	private static string ReadRegistryValue2(RegistryKey registryKey, Entry entry)
	{
		string text = ((entry.GetNumber3() > 0) ? entry.GetNumber3().ToString() : (ReadRegistryValueRegistryKey(registryKey, "CurrentBuildNumber") ?? ReadRegistryValueRegistryKey(registryKey, "CurrentBuild")));
		string text2 = registryKey?.GetValue("UBR")?.ToString();
		if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text))
		{
			return text + "." + text2;
		}
		return text;
	}

	private static string FormatText(string value, string text, Entry entry)
	{
		if (entry.GetNumber() == 10 && entry.GetNumber3() >= 22000 && entry.GetByte() == 1)
		{
			if (!string.IsNullOrWhiteSpace(value) && value.StartsWith("Windows 10", StringComparison.OrdinalIgnoreCase))
			{
				return "Windows 11" + value.Substring(10);
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				return "Windows 11 " + text;
			}
			return "Windows 11";
		}
		return value;
	}

	private static Entry GetEntry()
	{
		BoosterXWin32.OsVersionInfoEx osVersionInfoEx = default(BoosterXWin32.OsVersionInfoEx);
		osVersionInfoEx.Size = Marshal.SizeOf<BoosterXWin32.OsVersionInfoEx>();
		BoosterXWin32.OsVersionInfoEx versionInfo = osVersionInfoEx;
		if (BoosterXWin32.RtlGetVersion(ref versionInfo) != 0)
		{
			return default(Entry);
		}
		return new Entry(versionInfo.Major, versionInfo.Minor, versionInfo.Build, versionInfo.ProductType);
	}

	private static int CalculateValue(object value)
	{
		try
		{
			return (value != null) ? Convert.ToInt32(value) : 0;
		}
		catch (Exception)
		{
			return 0;
		}
	}
}
