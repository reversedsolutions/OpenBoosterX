using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Windows.Forms;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;
using LibreHardwareMonitor.Hardware.Cpu;
using Microsoft.Win32;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService3
{
	internal SchemaVersionDto ResolveSchemaVersionDto(SummaryModel summaryModel, ActiveMemorySnapshot activeMemorySnapshot)
	{
		if (summaryModel?.Summary == null)
		{
			throw new ArgumentNullException("result");
		}
		DateTimeManager4 dateTimeManager = GetDateTimeManager4();
		bool? flag = ReadRegistryValueRegistryHive(RegistryHive.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\GraphicsDrivers", "HwSchMode", 2, 1);
		return new SchemaVersionDto
		{
			Cpu = ResolveNameModel15(summaryModel, dateTimeManager),
			Gpus = ResolveNameModel18(summaryModel, flag),
			Memory = QueryWmi(summaryModel, activeMemorySnapshot),
			Windows = ReadRegistryValue(summaryModel, flag),
			Motherboard = GetManufacturerModel3(),
			Display = GetWidthModel(),
			BenchmarkEnvironment = ResolvePresentationPathModel(dateTimeManager, summaryModel?.GetBaselineModel2()),
			BoosterXContext = null,
			CollectionMetadata = new CollectedUtcDto
			{
				CollectedUtc = DateTimeOffset.UtcNow
			}
		};
	}

	private static NameModel15 ResolveNameModel15(SummaryModel summaryModel, DateTimeManager4 dateTimeManager4)
	{
		int? family = null;
		int? model = null;
		int? stepping = null;
		string value = null;
		try
		{
			(Vendor, int, int, int, string) valueTuple = BoosterX.Modules.Common.Utils.Hardware.HardwareSensorService2.GetValueTuple();
			value = valueTuple.Item1.ToString();
			family = ResolveInt322(valueTuple.Item2);
			model = ResolveInt322(valueTuple.Item3);
			stepping = CreateInt32(valueTuple.Item4);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Extended CPU identity is unavailable.", exception);
		}
		int? num = ResolveInt322(summaryModel.GetOperatingSystemModel()?.PhysicalCores) ?? ResolveInt32("NumberOfCores");
		int? num2 = ResolveInt322(summaryModel.GetOperatingSystemModel()?.LogicalProcessors) ?? ResolveInt32("NumberOfLogicalProcessors");
		bool flag = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled2 && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count > 0;
		return new NameModel15
		{
			Name = (FormatText3(summaryModel.GetOperatingSystemModel()?.CpuModel) ?? FormatText3(FastHWUtilsService.ReadRegistryValue())),
			Vendor = FormatText3(value),
			Family = family,
			Model = model,
			Stepping = stepping,
			PhysicalCores = num,
			LogicalProcessors = num2,
			PerformanceCores = (flag ? CreateInt32(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count3) : null),
			EfficiencyCores = (flag ? CreateInt32(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count4) : null),
			SmtEnabled = (flag ? BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled : (num2 > num)),
			NominalClockMhz = ResolveInt32("CurrentClockSpeed"),
			MaxClockMhz = ResolveInt32("MaxClockSpeed"),
			EffectiveClockMhz = dateTimeManager4?.GetNullable5(),
			Microcode = null,
			Hypervisor = summaryModel.GetDebuggerModel()?.GetFlag6()
		};
	}

	private static List<NameModel18> ResolveNameModel18(SummaryModel summaryModel, bool? flag)
	{
		OperatingSystemModel operatingSystemModel = summaryModel.GetOperatingSystemModel();
		CoreController13 coreController = FastHWUtilsService.QueryWmi(operatingSystemModel?.GpuVendorId, operatingSystemModel?.GpuDeviceId, operatingSystemModel?.GpuAdapterName, flag3: true);
		int num = QueryWmi3();
		long? subsystemId = QueryWmiInt32(operatingSystemModel?.GpuVendorId, operatingSystemModel?.GpuDeviceId);
		int? vendorId = operatingSystemModel?.GpuVendorId ?? coreController?.GetNullable();
		return new List<NameModel18>(1)
		{
			new NameModel18
			{
				Name = (FormatText3(operatingSystemModel?.GpuAdapterName) ?? FormatText3(coreController?.GetText())),
				VendorId = vendorId,
				DeviceId = (operatingSystemModel?.GpuDeviceId ?? coreController?.GetNullable2()),
				SubsystemId = subsystemId,
				VramBytes = ResolveInt642(operatingSystemModel?.VramBytes),
				IsDiscrete = ((vendorId.GetValueOrDefault() == 4318) ? new bool?(true) : null),
				IsPrimary = true,
				HybridGraphics = ((num > 1) ? new bool?(true) : ((num == 1) ? new bool?(false) : null)),
				DriverVersion = (FormatText3(operatingSystemModel?.DriverVersion) ?? FormatText3(coreController?.GetText4())),
				DriverVersionRaw = FormatText3(coreController?.GetText3()),
				DriverProvider = FormatText3(coreController?.GetText2()),
				DriverBranch = null,
				PcieLinkWidth = null,
				PcieLinkSpeedGtps = null,
				ResizableBar = null,
				Hags = flag,
				Vbios = null
			}
		};
	}

	private static ModelsModel QueryWmi(SummaryModel summaryModel, ActiveMemorySnapshot activeMemorySnapshot)
	{
		List<long> list = new List<long>();
		int? num = null;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int num2 = 0;
		int num3 = 0;
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Capacity, SMBIOSMemoryType, ConfiguredClockSpeed, Manufacturer, PartNumber FROM Win32_PhysicalMemory");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				num = managementObjectCollection.Count;
				foreach (ManagementObject item in managementObjectCollection)
				{
					using (item)
					{
						long num4 = CalculateValue2(item["Capacity"]);
						if (num4 > 0L)
						{
							list.Add(num4);
						}
						num2 = Math.Max(num2, CalculateValue(item["SMBIOSMemoryType"]));
						num3 = Math.Max(num3, CalculateValue(item["ConfiguredClockSpeed"]));
						AddEntry(hashSet, item["Manufacturer"]);
						AddEntry(hashSet2, item["PartNumber"]);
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
			list.Clear();
			num = null;
			AppLogger.WarnString("[PCBenchmark] Extended memory information is unavailable.", exception);
		}
		return new ModelsModel
		{
			ActiveTimings = activeMemorySnapshot,
			TotalBytes = ResolveInt642(summaryModel.GetOperatingSystemModel()?.RamBytes),
			DdrGeneration = FormatTextInt32(num2),
			ModuleCount = ((num > 0) ? num : null),
			ModuleCapacitiesBytes = ((list.Count > 0) ? list : null),
			ConfiguredSpeedMtps = ResolveInt322(num3),
			MemoryClockMhz = activeMemorySnapshot?.CommonClock(),
			ChannelMode = null,
			CasLatency = activeMemorySnapshot?.Common((ControllerDto controllerDto3) => controllerDto3.Cl),
			Trcd = activeMemorySnapshot?.Common((ControllerDto controllerDto4) => controllerDto4.TrcdRd),
			Trp = activeMemorySnapshot?.Common((ControllerDto controllerDto5) => controllerDto5.Trp),
			Tras = activeMemorySnapshot?.Common((ControllerDto controllerDto6) => controllerDto6.Tras),
			Trc = activeMemorySnapshot?.Common((ControllerDto controllerDto7) => controllerDto7.Trc),
			CommandRate = activeMemorySnapshot?.Common((ControllerDto controllerDto8) => controllerDto8.CommandRate),
			GearMode = null,
			XmpExpo = null,
			Manufacturers = ((hashSet.Count > 0) ? hashSet.OrderBy((string value9) => value9).ToList() : null),
			Models = ((hashSet2.Count > 0) ? hashSet2.OrderBy((string value10) => value10).ToList() : null),
			Ranks = null
		};
	}

	private static ProductModel ReadRegistryValue(SummaryModel summaryModel, bool? flag)
	{
		string text = null;
		string edition = null;
		string version = null;
		int? num = null;
		int? ubr = null;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			text = FormatText3(registryKey?.GetValue("ProductName"));
			edition = FormatText3(registryKey?.GetValue("EditionID"));
			version = FormatText3(registryKey?.GetValue("DisplayVersion"));
			num = ResolveInt322(CalculateValue(registryKey?.GetValue("CurrentBuildNumber")));
			ubr = CreateInt32(CalculateValue(registryKey?.GetValue("UBR")));
			text = FormatText(text, summaryModel.GetOperatingSystemModel()?.OperatingSystem, num);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Extended Windows identity is unavailable.", exception);
		}
		(bool?, bool?) tuple = QueryWmi2();
		return new ProductModel
		{
			Product = text,
			Edition = edition,
			Version = version,
			Build = num,
			Ubr = ubr,
			Vbs = ReadRegistryValueRegistryHive(RegistryHive.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\DeviceGuard", "EnableVirtualizationBasedSecurity", 1, 0),
			Hvci = ReadRegistryValueRegistryHive(RegistryHive.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity", "Enabled", 1, 0),
			VbsRunning = tuple.Item1,
			HvciRunning = tuple.Item2,
			Hypervisor = summaryModel.GetDebuggerModel()?.GetFlag6(),
			GameMode = GetBoolean(),
			Hags = flag,
			PowerPlan = GetText()
		};
	}

	private static (bool?, bool?) QueryWmi2()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(new ManagementScope("root\\Microsoft\\Windows\\DeviceGuard"), new ObjectQuery("SELECT VirtualizationBasedSecurityStatus, SecurityServicesRunning FROM Win32_DeviceGuard"), new EnumerationOptions
			{
				Timeout = TimeSpan.FromSeconds(3.0),
				ReturnImmediately = false
			});
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					using (managementObject)
					{
						return (ResolveBoolean(managementObject["VirtualizationBasedSecurityStatus"] as uint?), CreateBoolean(managementObject["SecurityServicesRunning"] as uint[]));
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
			AppLogger.WarnString("[PCBenchmark] Device Guard runtime status is unavailable.", exception);
		}
		return (null, null);
	}

	internal static bool? ResolveBoolean(uint? value)
	{
		switch (value)
		{
		case 2u:
			return true;
		case 0u:
		case 1u:
			return false;
		default:
			return null;
		}
	}

	internal static bool? CreateBoolean(uint[] uInt32Array)
	{
		return uInt32Array?.Contains(2u);
	}

	internal static string FormatText(string value, string text, int? count2)
	{
		string text2 = FormatText3(value);
		string text3 = FormatText3(text);
		if (!string.IsNullOrWhiteSpace(text3) && text3.IndexOf("Windows 11", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return text3;
		}
		if (count2 >= 22000 && !string.IsNullOrWhiteSpace(text2) && text2.IndexOf("Windows 10", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return text2.Replace("Windows 10", "Windows 11");
		}
		return text2 ?? text3;
	}

	private static ManufacturerModel3 GetManufacturerModel3()
	{
		ManagementObject managementObject = QueryWmiString("SELECT Manufacturer, Product FROM Win32_BaseBoard");
		ManagementObject managementObject2 = QueryWmiString("SELECT SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS");
		try
		{
			return new ManufacturerModel3
			{
				Manufacturer = FormatText3(managementObject?["Manufacturer"]),
				Model = FormatText3(managementObject?["Product"]),
				Chipset = null,
				BiosVersion = FormatText3(managementObject2?["SMBIOSBIOSVersion"]),
				BiosDate = FormatText2(managementObject2?["ReleaseDate"])
			};
		}
		finally
		{
			managementObject?.Dispose();
			managementObject2?.Dispose();
		}
	}

	private static WidthModel GetWidthModel()
	{
		try
		{
			Screen primaryScreen = Screen.PrimaryScreen;
			ManagementObject managementObject = QueryWmiString("SELECT CurrentRefreshRate FROM Win32_VideoController WHERE CurrentHorizontalResolution IS NOT NULL");
			try
			{
				return new WidthModel
				{
					Width = ResolveInt322(primaryScreen?.Bounds.Width),
					Height = ResolveInt322(primaryScreen?.Bounds.Height),
					RefreshRateHz = ResolveInt322(CalculateValue(managementObject?["CurrentRefreshRate"])),
					MonitorCount = ResolveInt322(Screen.AllScreens.Length),
					PrimaryDisplay = null,
					Hdr = null,
					Vrr = null
				};
			}
			finally
			{
				managementObject?.Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Extended display information is unavailable.", exception);
			return null;
		}
	}

	private static PresentationPathModel ResolvePresentationPathModel(DateTimeManager4 dateTimeManager4, BaselineModel2 baselineModel2)
	{
		long num = SystemManagerService6.CalculateValue2();
		long num2 = SystemManagerService6.CalculateValue();
		long? backgroundRamBytes = ((num <= 0L || num2 < 0L || num2 > num) ? null : new long?((num - num2) * 1024L * 1024L));
		int? processCount = null;
		try
		{
			Process[] processes = Process.GetProcesses();
			processCount = processes.Length;
			Process[] array = processes;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Aggregate process count is unavailable.", exception);
		}
		PresentationPathModel presentationPathModel = new PresentationPathModel();
		presentationPathModel.BackgroundCpuPercent = dateTimeManager4?.GetNullable3();
		presentationPathModel.BackgroundRamBytes = backgroundRamBytes;
		presentationPathModel.ProcessCount = processCount;
		presentationPathModel.CpuTemperatureC = dateTimeManager4?.GetNullable2();
		presentationPathModel.GpuTemperatureC = dateTimeManager4?.GetNullable6();
		presentationPathModel.CpuEffectiveClockMhz = dateTimeManager4?.GetNullable5();
		presentationPathModel.GpuClockMhz = dateTimeManager4?.GetNullable8();
		presentationPathModel.CpuPackagePowerWatts = dateTimeManager4?.GetNullable4();
		presentationPathModel.GpuBoardPowerWatts = null;
		presentationPathModel.PresentMode = ((baselineModel2 == null) ? null : string.Join(" / ", new string[2]
		{
			baselineModel2.GetText(),
			baselineModel2.GetText2()
		}.Where((string value11) => !string.IsNullOrWhiteSpace(value11))));
		presentationPathModel.PresentationPath = ((baselineModel2 == null) ? null : string.Join(" · ", new string[4]
		{
			baselineModel2.GetText3(),
			baselineModel2.GetText4(),
			baselineModel2.Mode,
			(!baselineModel2.Width.HasValue || !baselineModel2.Height.HasValue) ? null : $"{baselineModel2.Width}×{baselineModel2.Height}"
		}.Where((string value12) => !string.IsNullOrWhiteSpace(value12))));
		return presentationPathModel;
	}

	private static DateTimeManager4 GetDateTimeManager4()
	{
		DateTimeManager4 dateTimeManager = LibreHardwareService.GetDateTimeManager4();
		double? num = dateTimeManager?.ResolveDouble(DateTime.UtcNow);
		int num2;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 0.0)
			{
				num2 = ((valueOrDefault <= 10000.0) ? 1 : 0);
				goto IL_0051;
			}
		}
		num2 = 0;
		goto IL_0051;
		IL_0051:
		bool flag = (byte)num2 != 0;
		if (num2 != 0)
		{
			UnavailableMode unavailableMode = dateTimeManager.GetUnavailableMode();
			bool flag2 = (uint)(unavailableMode - 2) <= 1u;
			flag = flag2;
		}
		if (!flag)
		{
			return null;
		}
		return dateTimeManager;
	}

	private static int? ResolveInt32(string value)
	{
		ManagementObject managementObject = QueryWmiString("SELECT " + value + " FROM Win32_Processor");
		try
		{
			return ResolveInt322(CalculateValue(managementObject?[value]));
		}
		finally
		{
			managementObject?.Dispose();
		}
	}

	private static int QueryWmi3()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT PNPDeviceID FROM Win32_VideoController");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				return managementObjectCollection.Count;
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
			return 0;
		}
	}

	private static long? QueryWmiInt32(int? value, int? count)
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT PNPDeviceID FROM Win32_VideoController");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				foreach (ManagementObject item in managementObjectCollection)
				{
					using (item)
					{
						string value2 = item["PNPDeviceID"]?.ToString();
						int? num = ResolveInt32String(value2, "VEN_", 4);
						int? num2 = ResolveInt32String(value2, "DEV_", 4);
						if ((value.HasValue && num != value) || (count.HasValue && num2 != count))
						{
							continue;
						}
						return ResolveInt64(value2);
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
			AppLogger.WarnString("[PCBenchmark] GPU subsystem ID is unavailable.", exception);
		}
		return null;
	}

	private static ManagementObject QueryWmiString(string value)
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(value);
			try
			{
				using ManagementObjectCollection source = managementObjectSearcher.Get();
				return source.Cast<ManagementObject>().FirstOrDefault();
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] WMI profile field is unavailable.", exception);
			return null;
		}
	}

	private static bool? GetBoolean()
	{
		return ReadRegistryValueRegistryHive(RegistryHive.CurrentUser, "SOFTWARE\\Microsoft\\GameBar", "AutoGameModeEnabled", 1, 0) ?? ReadRegistryValueRegistryHive(RegistryHive.CurrentUser, "SOFTWARE\\Microsoft\\GameBar", "AllowAutoGameMode", 1, 0);
	}

	private static bool? ReadRegistryValueRegistryHive(RegistryHive hive, string text, string text2, int count3, int count4)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default);
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
			object obj = registryKey2?.GetValue(text2);
			if (obj == null)
			{
				return null;
			}
			int num = Convert.ToInt32(obj, CultureInfo.InvariantCulture);
			if (num == count3)
			{
				return true;
			}
			if (num == count4)
			{
				return false;
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Registry profile field " + text2 + " is unavailable.", exception);
		}
		return null;
	}

	private static string GetText()
	{
		try
		{
			return FormatText3(RegistryHelper2.ReadRegistryValue2());
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Active power plan is unavailable.", exception);
			return null;
		}
	}

	private static string FormatText2(object value)
	{
		string text = value?.ToString();
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		try
		{
			return ManagementDateTimeConverter.ToDateTime(text).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
		}
		catch
		{
			return null;
		}
	}

	internal static long? ResolveInt64(string value)
	{
		int num = value?.IndexOf("SUBSYS_", StringComparison.OrdinalIgnoreCase) ?? (-1);
		if (num >= 0 && num + 15 <= value.Length)
		{
			if (!uint.TryParse(value.Substring(num + 7, 8), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
			{
				return null;
			}
			return result;
		}
		return null;
	}

	private static int? ResolveInt32String(string value, string text, int count2)
	{
		int num = value?.IndexOf(text, StringComparison.OrdinalIgnoreCase) ?? (-1);
		if (num < 0)
		{
			return null;
		}
		num += text.Length;
		if (num + count2 <= value.Length && int.TryParse(value.Substring(num, count2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return result;
		}
		return null;
	}

	internal static string FormatTextInt32(int value)
	{
		switch (value)
		{
		case 34:
		case 35:
			return "DDR5";
		case 20:
			return "DDR";
		case 21:
			return "DDR2";
		case 24:
			return "DDR3";
		default:
			return null;
		case 26:
			return "DDR4";
		}
	}

	private static void AddEntry(ISet<string> set, object target)
	{
		string text = FormatText3(target);
		if (text != null)
		{
			set.Add(text);
		}
	}

	private static string FormatText3(object value)
	{
		string text = value?.ToString()?.Trim();
		if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "Unknown", StringComparison.OrdinalIgnoreCase) && text.Length <= 160)
		{
			return text;
		}
		return null;
	}

	private static int CalculateValue(object value)
	{
		if (!int.TryParse(value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static long CalculateValue2(object value)
	{
		if (!long.TryParse(value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0L;
		}
		return result;
	}

	private static int? ResolveInt322(int? value)
	{
		if (!(value > 0))
		{
			return null;
		}
		return value;
	}

	private static long? ResolveInt642(long? value)
	{
		if (!(value > 0L))
		{
			return null;
		}
		return value;
	}

	private static int? CreateInt32(int value)
	{
		if (value < 0)
		{
			return null;
		}
		return value;
	}
}
