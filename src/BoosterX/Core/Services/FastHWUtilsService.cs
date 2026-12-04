using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

public sealed class FastHWUtilsService
{
	internal sealed class NameItem
	{
		private readonly string _text;

		private readonly string _text2;

		public string Name { get; }

		public ulong Ram { get; }

		public NameItem(string value, string text, ulong count2, string text3)
		{
			Name = value;
			_text = text;
			Ram = count2;
			_text2 = text3;
		}

		public string GetText()
		{
			return _text;
		}

		public string GetText2()
		{
			return _text2;
		}

		public bool Validate()
		{
			if (GetText().IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (GetText().IndexOf("AMD", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (GetText().IndexOf("ATI", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			if (!GetText2().StartsWith("PCI\\VEN_10DE", StringComparison.OrdinalIgnoreCase))
			{
				return GetText2().StartsWith("PCI\\VEN_1002", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	public static string ReadRegistryValue()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Name from Win32_Processor");
			try
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					if (item?["Name"] is string text && !string.IsNullOrWhiteSpace(text))
					{
						return text.Trim();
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
			AppLogger.WarnString("[FastHWUtils] Failed to get CPU name via WMI", exception);
		}
		try
		{
			string text2 = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0")?.GetValue("ProcessorNameString") as string;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				return text2.Trim();
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("Failed to get CPU name via registry fallback", exception2);
		}
		return "Unknown CPU";
	}

	public static string ReadRegistryValue2()
	{
		List<NameItem> list = new List<NameItem>();
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, AdapterCompatibility, AdapterRAM, PNPDeviceID FROM Win32_VideoController");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
				ManagementObject obj;
				string text;
				string text2;
				ulong result;
				object obj3;
				string text3;
				for (; managementObjectEnumerator.MoveNext(); ulong.TryParse((string)obj3, out result), text3 = (obj["PNPDeviceID"] as string) ?? string.Empty, list.Add(new NameItem(text.Trim(), text2.Trim(), result, text3)))
				{
					obj = (ManagementObject)managementObjectEnumerator.Current;
					text = (obj["Name"] as string) ?? string.Empty;
					text2 = (obj["AdapterCompatibility"] as string) ?? string.Empty;
					result = 0uL;
					object obj2 = obj["AdapterRAM"];
					if (obj2 != null)
					{
						obj3 = obj2.ToString();
						if (obj3 != null)
						{
							continue;
						}
					}
					obj3 = "0";
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FastHWUtils] Failed to get GPU info via WMI", exception);
		}
		if (list.Count == 0)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Video");
				if (registryKey != null)
				{
					string[] subKeyNames = registryKey.GetSubKeyNames();
					foreach (string text4 in subKeyNames)
					{
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text4 + "\\0000");
						string text5 = (registryKey2?.GetValue("DriverDesc") as string) ?? (registryKey2?.GetValue("HardwareInformation.AdapterString") as string);
						if (!string.IsNullOrWhiteSpace(text5))
						{
							list.Add(new NameItem(text5.Trim(), text5.Trim(), 0uL, string.Empty));
						}
					}
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to get GPU info via registry fallback", exception2);
			}
		}
		if (list.Count == 0)
		{
			return "Unknown GPU";
		}
		return (list.Where((NameItem nameItem6) => nameItem6.Validate()).OrderByDescending((NameItem nameItem7) => nameItem7.Ram).FirstOrDefault() ?? list[0]).Name;
	}

	internal static CoreController13 QueryWmi(int? value, int? count, string text2, bool flag3)
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, AdapterCompatibility, PNPDeviceID, DriverVersion FROM Win32_VideoController");
			try
			{
				using ManagementObjectCollection source = managementObjectSearcher.Get();
				var anon = ByteHelper.Compute2(source.Cast<ManagementObject>().Select((ManagementObject managementObje8) => new
				{
					Item = managementObje8,
					Name = managementObje8["Name"]?.ToString()?.Trim(),
					Provider = managementObje8["AdapterCompatibility"]?.ToString()?.Trim(),
					PnpDeviceId = managementObje8["PNPDeviceID"]?.ToString(),
					RawVersion = managementObje8["DriverVersion"]?.ToString()?.Trim()
				}).Where(input9 => !string.IsNullOrWhiteSpace(input9.RawVersion))
					.Select(input10 => new
					{
						Name = input10.Name,
						Provider = input10.Provider,
						RawVersion = input10.RawVersion,
						VendorId = ResolveInt32(input10.PnpDeviceId, "VEN_", 4),
						DeviceId = ResolveInt32(input10.PnpDeviceId, "DEV_", 4)
					})
					.OrderByDescending(input2 => value.HasValue && count.HasValue && input2.VendorId == value && input2.DeviceId == count)
					.ThenByDescending(input3 => !string.IsNullOrWhiteSpace(text2) && string.Equals(input3.Name, text2, StringComparison.OrdinalIgnoreCase))
					.ThenByDescending(input11 =>
					{
						switch (input11.VendorId)
						{
						case 4098:
						case 4318:
							return true;
						default:
							return false;
						}
					})
					.ToArray());
				if (flag3 && anon != null && (!value.HasValue || !count.HasValue || anon.VendorId != value || anon.DeviceId != count) && (value.HasValue || count.HasValue || string.IsNullOrWhiteSpace(text2) || !string.Equals(anon.Name, text2, StringComparison.OrdinalIgnoreCase)))
				{
					return null;
				}
				object obj;
				if (anon != null)
				{
					obj = new CoreController13();
					((CoreController13)obj).SetText(anon.Name);
					((CoreController13)obj).SetTextString(anon.Provider);
					((CoreController13)obj).SetInt32(anon.VendorId);
					((CoreController13)obj).SetInt322(anon.DeviceId);
					((CoreController13)obj).SetText2(anon.RawVersion);
					((CoreController13)obj).SetText3(FormatText(anon.VendorId, anon.RawVersion));
				}
				else
				{
					obj = null;
				}
				return (CoreController13)obj;
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FastHWUtils] Failed to get display driver version via WMI", exception);
			return null;
		}
	}

	internal static string FormatText(int? value, string text)
	{
		string text2 = text?.Trim();
		if (string.IsNullOrWhiteSpace(text2))
		{
			return null;
		}
		if (value.GetValueOrDefault() == 4318)
		{
			string[] array = text2.Split('.');
			if (array.Length == 4 && int.TryParse(array[2], NumberStyles.None, CultureInfo.InvariantCulture, out var result) && int.TryParse(array[3], NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
			{
				string text3 = result.ToString(CultureInfo.InvariantCulture) + result2.ToString("D4", CultureInfo.InvariantCulture);
				if (text3.Length >= 5)
				{
					text3 = text3.Substring(text3.Length - 5);
					return text3.Substring(0, 3) + "." + text3.Substring(3);
				}
			}
		}
		return text2;
	}

	private static int? ResolveInt32(string value, string text, int count2)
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

	public static string QueryWmi2()
	{
		try
		{
			Screen primaryScreen = Screen.PrimaryScreen;
			if (primaryScreen != null)
			{
				return $"{primaryScreen.Bounds.Width}x{primaryScreen.Bounds.Height}";
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get monitor resolution via Screen.PrimaryScreen", exception);
		}
		try
		{
			PManagerX.MonitorModel monitorModel13 = PManagerX.GetMonitors().FirstOrDefault((PManagerX.MonitorModel monitorModel12) => monitorModel12.Width > 0 && monitorModel12.Height > 0);
			if (monitorModel13 != null)
			{
				return $"{monitorModel13.Width}x{monitorModel13.Height}";
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("Failed to get monitor resolution via PManagerX", exception2);
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "\r\n                SELECT CurrentHorizontalResolution, CurrentVerticalResolution\r\n                FROM Win32_VideoController\r\n                WHERE CurrentHorizontalResolution > 0\r\n                  AND CurrentVerticalResolution  > 0");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					if (item["CurrentHorizontalResolution"] is uint num && item["CurrentVerticalResolution"] is uint num2 && num != 0 && num2 != 0)
					{
						return $"{num}x{num2}";
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (ManagementException exception3)
		{
			AppLogger.WarnString("Failed to get monitor resolution via WMI (ManagementException)", exception3);
		}
		catch (Exception exception4)
		{
			AppLogger.WarnString("[FastHWUtils] Failed to get monitor resolution via WMI", exception4);
		}
		return "Unknown";
	}

	private static string FormatTextUInt64(ulong value)
	{
		return $"{value / 1048576L} MB";
	}

	private static string FormatTextInt64(long value)
	{
		if (value <= 0L)
		{
			return "Unknown";
		}
		return $"{value} MB";
	}

	public static string QueryWmi3()
	{
		try
		{
			long num = CalculateValue2();
			if (num > 0L)
			{
				return FormatTextInt64(num);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FastHWUtils] Failed to get total memory via PManagerX", exception);
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					if (item["TotalPhysicalMemory"] is ulong num2 && num2 > 0L)
					{
						return FormatTextUInt64(num2);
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
			AppLogger.WarnString("[FastHWUtils] Failed to get total memory via WMI", exception2);
		}
		return "Unknown";
	}

	public static string QueryWmi4()
	{
		try
		{
			long num = CalculateValue();
			if (num > 0L)
			{
				return FormatTextInt64(num);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get available memory via PManagerX", exception);
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					if (item["FreePhysicalMemory"] is ulong num2 && num2 > 0L)
					{
						return $"{num2 / 1024L} MB";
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
			AppLogger.WarnString("[FastHWUtils] Failed to get available memory via WMI", exception2);
		}
		return "Unknown";
	}

	public static string QueryWmi5()
	{
		try
		{
			long num = CalculateValue2();
			long num2 = CalculateValue();
			if (num > 0L && num2 >= 0L && num >= num2)
			{
				return FormatTextUInt64((ulong)((num - num2) * 1048576L));
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[FastHWUtils] Failed to get used memory via PManagerX", exception);
		}
		try
		{
			ulong num3 = 0uL;
			ulong num4 = 0uL;
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize, FreePhysicalMemory FROM Win32_OperatingSystem");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					if (item["TotalVisibleMemorySize"] is ulong num5)
					{
						num3 = num5;
					}
					if (item["FreePhysicalMemory"] is ulong num6)
					{
						num4 = num6;
					}
				}
				if (num3 > 0L && num3 >= num4)
				{
					return $"{(num3 - num4) / 1024L} MB";
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[FastHWUtils] Failed to get used memory via WMI", exception2);
		}
		return "Unknown";
	}

	public static long CalculateValue()
	{
		PManagerX.PerformanceInformation PerformanceInformation = default(PManagerX.PerformanceInformation);
		if (PManagerX.GetPerformanceInfo(out PerformanceInformation, Marshal.SizeOf(PerformanceInformation)))
		{
			return Convert.ToInt64(PerformanceInformation.PhysicalAvailable.ToInt64() * PerformanceInformation.PageSize.ToInt64() / 1048576L);
		}
		return -1L;
	}

	public static long CalculateValue2()
	{
		PManagerX.PerformanceInformation PerformanceInformation = default(PManagerX.PerformanceInformation);
		if (PManagerX.GetPerformanceInfo(out PerformanceInformation, Marshal.SizeOf(PerformanceInformation)))
		{
			return Convert.ToInt64(PerformanceInformation.PhysicalTotal.ToInt64() * PerformanceInformation.PageSize.ToInt64() / 1048576L);
		}
		return -1L;
	}

	public static string GetText()
	{
		return GetText2() ?? "Unknown";
	}

	private static string GetText2()
	{
		try
		{
			int num = QueryWmiString("SELECT SerialNumber, PartNumber, BankLabel, DeviceLocator FROM Win32_PhysicalMemory").Cast<ManagementObject>().Select(delegate(ManagementObject managementObje13)
			{
				string text = (managementObje13["SerialNumber"] ?? string.Empty).ToString().Trim();
				if (!string.IsNullOrEmpty(text) && text != "00000000")
				{
					return text;
				}
				string text2 = (managementObje13["PartNumber"] ?? string.Empty).ToString().Trim();
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
				string text3 = (managementObje13["BankLabel"] ?? string.Empty).ToString().Trim();
				string text4 = (managementObje13["DeviceLocator"] ?? string.Empty).ToString().Trim();
				return text3 + "|" + text4;
			}).Distinct(StringComparer.OrdinalIgnoreCase)
				.Count();
			return (num <= 0 || num > 8) ? null : num.ToString();
		}
		catch
		{
			return null;
		}
	}

	public static string GetText3()
	{
		return GetText5() ?? GetText6() ?? GetText7() ?? "Unknown";
	}

	public static string GetText4()
	{
		return GetText8() ?? GetText9() ?? "Unknown";
	}

	private static ManagementObjectCollection QueryWmiString(string value)
	{
		return new ManagementObjectSearcher(value).Get();
	}

	private static string GetText5()
	{
		try
		{
			uint? num = QueryWmiString("SELECT ConfiguredClockSpeed FROM Win32_PhysicalMemory").Cast<ManagementObject>().Select((ManagementObject managementObje14) => managementObje14["ConfiguredClockSpeed"] as uint?).Where((uint? value15) => value15.HasValue && value15.Value != 0)
				.Min();
			return num.HasValue ? num.Value.ToString() : null;
		}
		catch
		{
			return null;
		}
	}

	private static string GetText6()
	{
		try
		{
			uint? num = QueryWmiString("SELECT Speed FROM Win32_PhysicalMemory").Cast<ManagementObject>().Select((ManagementObject managementObje16) => managementObje16["Speed"] as uint?).Where((uint? value17) => value17.HasValue && value17.Value != 0)
				.Min();
			return num.HasValue ? num.Value.ToString() : null;
		}
		catch
		{
			return null;
		}
	}

	private static string GetText7()
	{
		try
		{
			uint? num = QueryWmiString("SELECT ExtClock FROM Win32_Processor").Cast<ManagementObject>().Select((ManagementObject managementObje18) => managementObje18["ExtClock"] as uint?).FirstOrDefault((uint? value19) => value19.HasValue && value19.Value != 0);
			return num.HasValue ? (num.Value * 2).ToString() : null;
		}
		catch
		{
			return null;
		}
	}

	private static string GetText8()
	{
		try
		{
			return QueryWmiString("SELECT SMBIOSMemoryType, MemoryType FROM Win32_PhysicalMemory").Cast<ManagementObject>().Select(delegate(ManagementObject managementObje20)
			{
				ushort valueOrDefault = (managementObje20["SMBIOSMemoryType"] as ushort?).GetValueOrDefault();
				return (valueOrDefault == 0) ? (managementObje20["MemoryType"] as ushort?).GetValueOrDefault() : valueOrDefault;
			}).FirstOrDefault() switch
			{
				36 => "DDR5", 
				20 => "DDR", 
				21 => "DDR2", 
				24 => "DDR3", 
				26 => "DDR4", 
				_ => null, 
			};
		}
		catch
		{
			return null;
		}
	}

	private static string GetText9()
	{
		if (!int.TryParse(GetText3(), out var result))
		{
			return null;
		}
		if (result >= 4800)
		{
			return "DDR5";
		}
		if (result >= 2133)
		{
			return "DDR4";
		}
		if (result >= 1066)
		{
			return "DDR3";
		}
		if (result >= 400)
		{
			return "DDR2";
		}
		return "DDR";
	}
}
