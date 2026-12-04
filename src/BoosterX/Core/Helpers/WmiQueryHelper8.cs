using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

public static class WmiQueryHelper8
{
	public sealed class NameItem
	{
		private long _number;

		private long _number2;

		private bool _flag;

		public string Name { get; set; }

		public string Path { get; set; }

		public long GetNumber()
		{
			return _number;
		}

		public void SetNumber(long value)
		{
			_number = value;
		}

		public long GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt64(long value)
		{
			_number2 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	public sealed class ExistsItem
	{
		private string _text;

		private string _text2;

		private string _text3;

		private bool _flag;

		public bool Exists { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	internal sealed class DisksItem
	{
		private List<PathItem> _list;

		private bool? _nullable;

		private long? _nullable2;

		private long? _nullable3;

		private long? _nullable4;

		public List<NameItem> Disks { get; set; }

		public List<PathItem> GetList()
		{
			return _list;
		}

		public void SetList(List<PathItem> items)
		{
			_list = items;
		}

		public bool? GetNullable()
		{
			return _nullable;
		}

		public void SetNullable(bool? enabled)
		{
			_nullable = enabled;
		}

		public long? GetNullable2()
		{
			return _nullable2;
		}

		public void SetNullableInt64(long? value)
		{
			_nullable2 = value;
		}

		public long? GetNullable3()
		{
			return _nullable3;
		}

		public void SetNullable2(long? value)
		{
			_nullable3 = value;
		}

		public long? GetNullable4()
		{
			return _nullable4;
		}

		public void SetNullable3(long? value)
		{
			_nullable4 = value;
		}
	}

	internal sealed class PathItem
	{
		private long _number;

		private long _number2;

		private long _number3;

		private bool _flag;

		public string Path { get; set; }

		public long GetNumber()
		{
			return _number;
		}

		public void SetNumber(long value)
		{
			_number = value;
		}

		public long GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt64(long value)
		{
			_number2 = value;
		}

		public long GetNumber3()
		{
			return _number3;
		}

		public void SetNumber2(long value)
		{
			_number3 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	private static string _text;

	private static string _text2;

	internal static DisksItem QueryWmi()
	{
		DisksItem disksItem = new DisksItem();
		checked
		{
			try
			{
				List<PathItem> list = new List<PathItem>();
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, AllocatedBaseSize, CurrentUsage, PeakUsage, TempPageFile FROM Win32_PageFileUsage");
				try
				{
					managementObjectSearcher.Options.Timeout = TimeSpan.FromSeconds(5.0);
					using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
					bool flag = default(bool);
					foreach (ManagementObject item in managementObjectCollection)
					{
						using (item)
						{
							if (item["Name"] is string text && !string.IsNullOrWhiteSpace(text) && item["AllocatedBaseSize"] != null && item["CurrentUsage"] != null && item["PeakUsage"] != null)
							{
								PathItem pathItem = new PathItem();
								pathItem.Path = text;
								pathItem.SetNumber(Convert.ToInt64(item["AllocatedBaseSize"]) * 1048576L);
								pathItem.SetNumberInt64(Convert.ToInt64(item["CurrentUsage"]) * 1048576L);
								pathItem.SetNumber2(Convert.ToInt64(item["PeakUsage"]) * 1048576L);
								object obj = item["TempPageFile"];
								int num;
								if (obj is bool)
								{
									flag = (bool)obj;
									num = 1;
								}
								else
								{
									num = 0;
								}
								pathItem.SetFlag(unchecked((byte)((uint)num & (flag ? 1u : 0u))) != 0);
								list.Add(pathItem);
								continue;
							}
							throw new InvalidOperationException("Incomplete Win32_PageFileUsage data.");
						}
					}
					disksItem.SetList(list);
				}
				finally
				{
					((IDisposable)managementObjectSearcher).Dispose();
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to read active page file usage", exception);
			}
			try
			{
				ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("SELECT AutomaticManagedPagefile FROM Win32_ComputerSystem");
				try
				{
					managementObjectSearcher2.Options.Timeout = TimeSpan.FromSeconds(5.0);
					using ManagementObjectCollection managementObjectCollection2 = managementObjectSearcher2.Get();
					foreach (ManagementObject item2 in managementObjectCollection2)
					{
						using (item2)
						{
							disksItem.SetNullable(item2["AutomaticManagedPagefile"] as bool?);
						}
					}
				}
				finally
				{
					((IDisposable)managementObjectSearcher2).Dispose();
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to read page file management mode", exception2);
			}
			try
			{
				disksItem.Disks = GetNameItem();
			}
			catch (Exception exception3)
			{
				AppLogger.WarnString("Failed to read page file disk space", exception3);
			}
			try
			{
				if (!PManagerX.GetPerformanceInfo(out var PerformanceInformation, Marshal.SizeOf<PManagerX.PerformanceInformation>()))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				long num2 = PerformanceInformation.PageSize.ToInt64();
				if (num2 <= 0L || PerformanceInformation.CommitLimit.ToInt64() <= 0L)
				{
					throw new InvalidOperationException("Invalid system commit information.");
				}
				disksItem.SetNullableInt64(PerformanceInformation.CommitTotal.ToInt64() * num2);
				disksItem.SetNullable2(PerformanceInformation.CommitLimit.ToInt64() * num2);
				disksItem.SetNullable3(PerformanceInformation.CommitPeak.ToInt64() * num2);
			}
			catch (Exception exception4)
			{
				AppLogger.WarnString("Failed to read system commit information", exception4);
			}
			return disksItem;
		}
	}

	public static bool Validate()
	{
		return CreateExistsItem() != null;
	}

	public static bool Validate2()
	{
		if (ReadRegistryValue().GetValueOrDefault())
		{
			return true;
		}
		return GetExistsItem().Any((ExistsItem existsItem3) => existsItem3.GetFlag());
	}

	public static bool? ReadRegistryValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management", writable: false);
			object obj = registryKey?.GetValue("AutomaticManagedPagefile");
			if (obj is int num)
			{
				return num != 0;
			}
			if (obj is long num2)
			{
				return (ulong)num2 > 0uL;
			}
			if (obj is string s && int.TryParse(s, out var result))
			{
				return result != 0;
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get AutomaticManagedPagefile flag from registry", exception);
		}
		return null;
	}

	public static void WriteRegistryValue(bool enabled)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management", writable: true);
		if (registryKey == null)
		{
			throw new InvalidOperationException(string.Format(LocalizationService.GetString("PageFileRegistryOpenError"), "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management"));
		}
		registryKey.SetValue("AutomaticManagedPagefile", enabled ? 1 : 0, RegistryValueKind.DWord);
	}

	public static List<ExistsItem> GetExistsItem()
	{
		if (!ReadRegistryValue2())
		{
			return new List<ExistsItem>();
		}
		List<string> list = _text.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select((string value4) => value4.Trim()).Where((string value5) => !string.IsNullOrWhiteSpace(value5))
			.ToList();
		List<ExistsItem> list2 = new List<ExistsItem>();
		foreach (string item in list)
		{
			string[] array = item.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			string text = array[0];
			ExistsItem existsItem = new ExistsItem();
			existsItem.SetText(text);
			existsItem.SetTextString((array.Length > 1) ? array[1] : "0");
			existsItem.SetText2((array.Length > 2) ? array[2] : "0");
			existsItem.SetFlag(text.StartsWith("?:\\", StringComparison.OrdinalIgnoreCase) || array.Length == 1 || (array.Length >= 3 && array[1] == "0" && array[2] == "0"));
			list2.Add(existsItem);
		}
		return list2;
	}

	public static List<string> GetString()
	{
		if (!ReadRegistryValue3())
		{
			return new List<string>();
		}
		return _text2.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select((string value6) => value6.Trim()).Where((string value7) => !string.IsNullOrWhiteSpace(value7))
			.Select(delegate(string value8)
			{
				string text = value8;
				if (text.StartsWith("\\??\\", StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(4);
				}
				return text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0];
			})
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public static List<ExistsItem> GetExistsItem2()
	{
		List<ExistsItem> existsItem10 = GetExistsItem();
		List<string> @string = GetString();
		if (existsItem10.Any((ExistsItem existsItem9) => existsItem9.GetFlag()) && ByteHelper.CreateBoolean(@string))
		{
			return @string.Select(delegate(string value10)
			{
				ExistsItem existsItem11 = new ExistsItem();
				existsItem11.SetText(value10);
				existsItem11.SetTextString("0");
				existsItem11.SetText2("0");
				existsItem11.SetFlag(enabled: true);
				existsItem11.Exists = File.Exists(value10);
				return existsItem11;
			}).ToList();
		}
		foreach (ExistsItem item in existsItem10)
		{
			item.Exists = File.Exists(item.GetText());
		}
		return existsItem10;
	}

	public static ExistsItem CreateExistsItem()
	{
		return GetExistsItem2().FirstOrDefault((ExistsItem existsItem11) => existsItem11.Exists);
	}

	public static List<NameItem> GetNameItem()
	{
		List<NameItem> list = new List<NameItem>();
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			if (driveInfo.IsReady && driveInfo.DriveType == DriveType.Fixed)
			{
				NameItem nameItem = new NameItem();
				nameItem.Name = driveInfo.Name.TrimEnd('\\');
				nameItem.Path = driveInfo.Name;
				nameItem.SetNumber(driveInfo.AvailableFreeSpace);
				nameItem.SetNumberInt64(driveInfo.TotalSize);
				nameItem.SetFlag(driveInfo.IsReady);
				list.Add(nameItem);
			}
		}
		return list;
	}

	public static List<string> GetString2()
	{
		return GetString();
	}

	public static ExistsItem GetExistsItem3()
	{
		List<ExistsItem> existsItem13 = GetExistsItem();
		ExistsItem existsItem14 = CreateExistsItem();
		if (!ReadRegistryValue().GetValueOrDefault() && !existsItem13.Any((ExistsItem existsItem12) => existsItem12.GetFlag()))
		{
			return existsItem14 ?? null;
		}
		ExistsItem existsItem15 = new ExistsItem();
		existsItem15.SetText("?:\\pagefile.sys");
		existsItem15.SetTextString("0");
		existsItem15.SetText2("0");
		existsItem15.SetFlag(enabled: true);
		existsItem15.Exists = existsItem14 != null;
		return existsItem15;
	}

	private static bool ReadRegistryValue2()
	{
		try
		{
			object obj = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management")?.GetValue("PagingFiles");
			if (obj is string[] value)
			{
				_text = string.Join("\n", value);
			}
			else if (obj is string text)
			{
				_text = text;
			}
			else
			{
				_text = null;
			}
			return !string.IsNullOrEmpty(_text);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to read PagingFiles from registry", exception);
			return false;
		}
	}

	private static bool ReadRegistryValue3()
	{
		try
		{
			object obj = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management")?.GetValue("ExistingPageFiles");
			if (obj is string[] value)
			{
				_text2 = string.Join("\n", value);
			}
			else if (obj is string text)
			{
				_text2 = text;
			}
			else
			{
				_text2 = null;
			}
			return !string.IsNullOrEmpty(_text2);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to read ExistingPageFiles from registry", exception);
			return false;
		}
	}

	public static void WriteRegistryValueString(string[] values)
	{
		string text = "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management";
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text, writable: true);
		if (registryKey == null)
		{
			throw new InvalidOperationException(string.Format(LocalizationService.GetString("PageFileRegistryOpenError"), text));
		}
		registryKey.SetValue("AutomaticManagedPagefile", 0, RegistryValueKind.DWord);
		registryKey.SetValue("PagingFiles", values, RegistryValueKind.MultiString);
	}
}
