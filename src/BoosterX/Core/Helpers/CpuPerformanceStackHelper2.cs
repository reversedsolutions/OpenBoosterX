using System;
using System.Management;
using Microsoft.Win32;

namespace BoosterX.Core;

internal static class CpuPerformanceStackHelper2
{
	public static ManufacturerModel ReadRegistryValue()
	{
		string text = null;
		string text2 = null;
		int num = 0;
		int num2 = 0;
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT Name, Manufacturer, NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				foreach (ManagementObject item in managementObjectCollection)
				{
					using (item)
					{
						if (text == null)
						{
							text = item["Name"]?.ToString()?.Trim();
						}
						if (text2 == null)
						{
							text2 = item["Manufacturer"]?.ToString()?.Trim();
						}
						num += CalculateValue(item["NumberOfCores"]);
						num2 += CalculateValue(item["NumberOfLogicalProcessors"]);
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Win32_Processor query failed", exception);
		}
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", writable: false);
				if (text == null)
				{
					text = registryKey?.GetValue("ProcessorNameString")?.ToString()?.Trim();
				}
				if (text2 == null)
				{
					text2 = registryKey?.GetValue("VendorIdentifier")?.ToString()?.Trim();
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("[CpuPerformanceStack] CPU registry fallback failed", exception2);
			}
		}
		ManufacturerModel manufacturerModel = new ManufacturerModel();
		manufacturerModel.Name = (string.IsNullOrWhiteSpace(text) ? null : text);
		manufacturerModel.Manufacturer = (string.IsNullOrWhiteSpace(text2) ? null : text2);
		manufacturerModel.SetNumber(num);
		manufacturerModel.SetNumberInt32((num2 > 0) ? num2 : Environment.ProcessorCount);
		return manufacturerModel;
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
