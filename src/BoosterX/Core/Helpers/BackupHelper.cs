using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal static class BackupHelper
{
	public static CoreItem9 GetCoreItem9()
	{
		string text = GetText();
		CoreItem9 coreItem = new CoreItem9();
		coreItem.SetFlag(!ReadRegistryValue("VSS") && !ReadRegistryValue("swprv") && ReadRegistryValueString(text) && QueryWmiString(text));
		return coreItem;
	}

	public static List<DescriptionModel2> QueryWmi()
	{
		List<DescriptionModel2> list = new List<DescriptionModel2>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("\\\\.\\root\\default", "SELECT SequenceNumber, Description, CreationTime, RestorePointType FROM SystemRestore");
		try
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					try
					{
						DescriptionModel2 descriptionModel = new DescriptionModel2();
						descriptionModel.SetUInt32(Convert.ToUInt32(item["SequenceNumber"]));
						object obj = item["Description"];
						string text;
						if (obj != null)
						{
							text = obj.ToString();
							if (text != null)
							{
								goto IL_0074;
							}
						}
						text = string.Empty;
						goto IL_0074;
						IL_0074:
						descriptionModel.Description = text;
						descriptionModel.DateCreated = ManagementDateTimeConverter.ToDateTime(item["CreationTime"]?.ToString());
						descriptionModel.RestorePointType = Convert.ToUInt32(item["RestorePointType"]);
						list.Add(descriptionModel);
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[BackUp] Failed to parse a Windows restore point", exception);
					}
				}
			}
			return list.OrderByDescending((DescriptionModel2 descriptionMod5) => descriptionMod5.DateCreated).ToList();
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	public static bool Enable()
	{
		try
		{
			WriteRegistryValue("VSS");
			WriteRegistryValue("swprv");
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Policies\\Microsoft\\Windows NT\\SystemRestore", writable: true))
			{
				registryKey?.DeleteValue("DisableSR", throwOnMissingValue: false);
				registryKey?.DeleteValue("DisableConfig", throwOnMissingValue: false);
			}
			string text = GetText();
			bool flag = QueryWmiString(text);
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\default");
			managementScope.Connect();
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("SystemRestore"), null);
			try
			{
				using ManagementBaseObject managementBaseObject = managementClass.GetMethodParameters("Enable");
				managementBaseObject["Drive"] = text + "\\";
				using ManagementBaseObject managementBaseObject2 = managementClass.InvokeMethod("Enable", managementBaseObject, null);
				object obj = managementBaseObject2?["ReturnValue"];
				if (obj is uint && (uint)obj == 0)
				{
					if (flag)
					{
						return true;
					}
					int num = 0;
					while (true)
					{
						if (num < 10)
						{
							if (QueryWmiString(text))
							{
								break;
							}
							Thread.Sleep(500);
							num++;
							continue;
						}
						return LaunchProcess(text, "5%");
					}
					return LaunchProcess(text, "5%");
				}
				AppLogger.Warn(string.Format("[BackUp] SystemRestore.Enable failed with code {0}", managementBaseObject2?["ReturnValue"]));
				return false;
			}
			finally
			{
				((IDisposable)managementClass).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to configure Windows System Restore", exception);
			return false;
		}
	}

	public static bool IsValidUInt32(uint value)
	{
		try
		{
			ManagementScope managementScope = new ManagementScope("\\\\.\\root\\default");
			managementScope.Connect();
			ManagementClass managementClass = new ManagementClass(managementScope, new ManagementPath("SystemRestore"), null);
			try
			{
				using ManagementBaseObject managementBaseObject = managementClass.GetMethodParameters("Restore");
				managementBaseObject["SequenceNumber"] = value;
				using ManagementBaseObject managementBaseObject2 = managementClass.InvokeMethod("Restore", managementBaseObject, null);
				return managementBaseObject2?["ReturnValue"] is uint num && num == 0;
			}
			finally
			{
				((IDisposable)managementClass).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error($"[BackUp] Failed to prepare Windows restore point {value}", exception);
			return false;
		}
	}

	public static bool IsValidUInt322(uint value)
	{
		try
		{
			uint num = PManagerX.RemoveRestorePoint(value);
			if (num != 0)
			{
				AppLogger.Warn($"[BackUp] SRRemoveRestorePoint({value}) failed with code {num}");
				return false;
			}
			DateTime dateTime = DateTime.UtcNow.AddSeconds(5.0);
			while (true)
			{
				if (DateTime.UtcNow < dateTime)
				{
					if (!QueryWmiUInt32(value))
					{
						break;
					}
					Thread.Sleep(250);
					continue;
				}
				AppLogger.Warn($"[BackUp] Windows restore point {value} still exists after deletion");
				return false;
			}
			AppLogger.Info($"[BackUp] Windows restore point {value} was deleted");
			return true;
		}
		catch (Exception exception)
		{
			AppLogger.Error($"[BackUp] Failed to delete Windows restore point {value}", exception);
			return false;
		}
	}

	public static string FormatText(uint value)
	{
		if (value <= 1)
		{
			switch (value)
			{
			case 1u:
				return LocalizationService.GetString("WindowsRestoreTypeApplicationUninstall");
			case 0u:
				return LocalizationService.GetString("WindowsRestoreTypeApplicationInstall");
			}
		}
		else
		{
			switch (value)
			{
			case 12u:
				return LocalizationService.GetString("WindowsRestoreTypeModifySettings");
			case 10u:
				return LocalizationService.GetString("WindowsRestoreTypeDriverInstall");
			}
		}
		return LocalizationService.GetString("WindowsRestoreTypeOther");
	}

	private static string GetText()
	{
		string pathRoot = Path.GetPathRoot(Environment.SystemDirectory);
		object obj;
		if (pathRoot != null)
		{
			obj = pathRoot.TrimEnd('\\');
			if (obj != null)
			{
				goto IL_002b;
			}
		}
		obj = "C:";
		goto IL_002b;
		IL_002b:
		return (string)obj;
	}

	private static bool QueryWmiUInt32(uint value)
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("\\\\.\\root\\default", $"SELECT SequenceNumber FROM SystemRestore WHERE SequenceNumber={value}");
		try
		{
			return managementObjectSearcher.Get().Count > 0;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static bool ReadRegistryValue(string value)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
		return registryKey == null || Convert.ToInt32(registryKey.GetValue("Start", 4)) == 4;
	}

	private static void WriteRegistryValue(string value)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value, writable: true);
		if (registryKey == null)
		{
			throw new InvalidOperationException("Service " + value + " was not found");
		}
		registryKey.SetValue("Start", 3, RegistryValueKind.DWord);
	}

	private static bool ReadRegistryValueString(string value)
	{
		string text = $"({char.ToUpperInvariant(value[0])}%3A)";
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\SPP\\Clients");
		try
		{
			if (registryKey == null)
			{
				return false;
			}
			return registryKey.GetValueNames().Any((string value11) => Validate(registryKey.GetValue(value11), text));
		}
		finally
		{
			if (registryKey != null)
			{
				((IDisposable)registryKey).Dispose();
			}
		}
	}

	private static bool Validate(object value, string text)
	{
		if (value is string text2)
		{
			return text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		if (value is string[] source)
		{
			return source.Any((string value9) => value9 != null && value9.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		return false;
	}

	private static bool QueryWmiString(string value)
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("\\\\.\\root\\cimv2", "SELECT DeviceID FROM Win32_Volume WHERE DriveLetter='" + value + "'");
		try
		{
			string text = managementObjectSearcher.Get().Cast<ManagementObject>().Select((ManagementObject managementObje6) => managementObje6["DeviceID"]?.ToString())
				.FirstOrDefault((string value7) => !string.IsNullOrEmpty(value7));
			if (!string.IsNullOrEmpty(text))
			{
				ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("\\\\.\\root\\cimv2", "SELECT Volume FROM Win32_ShadowStorage");
				try
				{
					return managementObjectSearcher2.Get().Cast<ManagementObject>().Any(delegate(ManagementObject managementObje2)
					{
						object obj = managementObje2["Volume"];
						return obj != null && obj.ToString().Replace("\\\\", "\\").IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
					});
				}
				finally
				{
					((IDisposable)managementObjectSearcher2).Dispose();
				}
			}
			return false;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static bool LaunchProcess(string value, string text)
	{
		using Process process = Process.Start(new ProcessStartInfo("vssadmin.exe", "resize shadowstorage /for=" + value + " /on=" + value + " /maxsize=" + text)
		{
			UseShellExecute = false,
			CreateNoWindow = true
		});
		if (process == null)
		{
			return false;
		}
		process.WaitForExit();
		if (process.ExitCode != 0)
		{
			AppLogger.Warn($"[BackUp] vssadmin failed with code {process.ExitCode}");
			return false;
		}
		return QueryWmiString(value);
	}
}
