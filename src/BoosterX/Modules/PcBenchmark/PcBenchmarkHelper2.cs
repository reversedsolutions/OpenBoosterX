using System;
using System.Globalization;
using System.Management;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.Hardware.Cpu;
using Microsoft.Win32;

namespace BoosterX.Modules.PcBenchmark;

internal static class PcBenchmarkHelper2
{
	internal static CoreController38 GetCoreController38()
	{
		try
		{
			(Vendor, int, int, int, string) valueTuple = HardwareSensorService2.GetValueTuple();
			CoreController38 coreController = new CoreController38();
			coreController.SetText(valueTuple.Item1.ToString());
			coreController.SetNumber(valueTuple.Item2);
			coreController.SetNumberInt32(valueTuple.Item3);
			coreController.SetNumber2(valueTuple.Item4);
			return coreController;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] CPUID enrichment is unavailable; CPU grouping remains unresolved.", exception);
			return null;
		}
	}

	internal static CoreController25 QueryWmi()
	{
		CoreController25 coreController2;
		try
		{
			int num = 0;
			int num2 = 0;
			uint num3 = 0u;
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT SMBIOSMemoryType, ConfiguredClockSpeed FROM Win32_PhysicalMemory");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				foreach (ManagementObject item in managementObjectCollection)
				{
					using (item)
					{
						num++;
						num2 = Math.Max(num2, Convert.ToInt32(item["SMBIOSMemoryType"] ?? ((object)0), CultureInfo.InvariantCulture));
						num3 = Math.Max(num3, Convert.ToUInt32(item["ConfiguredClockSpeed"] ?? ((object)0), CultureInfo.InvariantCulture));
					}
				}
				CoreController25 coreController;
				if (num == 0)
				{
					coreController = null;
				}
				else
				{
					coreController2 = new CoreController25();
					coreController2.SetNumber(num);
					CoreController25 coreController3 = coreController2;
					string text;
					switch (num2)
					{
					case 34:
					case 35:
						text = "DDR5";
						break;
					case 20:
						text = "DDR";
						break;
					case 21:
						text = "DDR2";
						break;
					case 24:
						text = "DDR3";
						break;
					default:
						text = null;
						break;
					case 26:
						text = "DDR4";
						break;
					}
					coreController3.SetText(text);
					coreController2.SetTextString(FormatText(num3));
					coreController = coreController2;
				}
				coreController2 = coreController;
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Safe memory enrichment is unavailable.", exception);
			coreController2 = null;
		}
		return coreController2;
	}

	internal static ProductModel2 ReadRegistryValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			string text = AZHelper.FormatText(registryKey?.GetValue("CurrentBuildNumber")?.ToString());
			string text2 = AZHelper.FormatText(registryKey?.GetValue("UBR")?.ToString());
			if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
			{
				text = text + "." + text2;
			}
			ProductModel2 productModel = new ProductModel2();
			productModel.Product = AZHelper.FormatText(registryKey?.GetValue("ProductName")?.ToString());
			productModel.SetText(AZHelper.FormatText(registryKey?.GetValue("EditionID")?.ToString()));
			productModel.DisplayVersion = AZHelper.FormatText(registryKey?.GetValue("DisplayVersion")?.ToString());
			productModel.SetTextString(text);
			productModel.SetText2(QueryWmi2());
			return productModel;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Safe OS enrichment is unavailable.", exception);
			return null;
		}
	}

	private static string FormatText(uint value)
	{
		if (value < 4800)
		{
			if (value < 2400)
			{
				if (value != 0)
				{
					return "below-2400";
				}
				return null;
			}
			if (value >= 3200)
			{
				return "3200-4799";
			}
			return "2400-3199";
		}
		if (value >= 6400)
		{
			return "6400-plus";
		}
		return "4800-6399";
	}

	private static string QueryWmi2()
	{
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT PCSystemType FROM Win32_ComputerSystem");
		try
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator())
			{
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					using (managementObject)
					{
						int num = Convert.ToInt32(managementObject["PCSystemType"] ?? ((object)0), CultureInfo.InvariantCulture);
						return (num == 2) ? "Mobile" : ((num > 0) ? "Desktop" : null);
					}
				}
			}
			return null;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}
}
