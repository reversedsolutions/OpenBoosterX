using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

internal static class CpuPerformanceStackHelper
{
	private sealed class VersionItem
	{
		private string _text;

		private string _text2;

		private string _text3;

		public string Version { get; set; }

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
	}

	private static readonly string[] _entries = new string[13]
	{
		"intel", "amd", "dptf", "esif", "ipf_", "ppm", "pmf", "micropep", "3dvcache", "vcache",
		"apo", "hetero", "thread director"
	};

	public static IReadOnlyList<SourceModel2> CreateSourceModel2()
	{
		List<SourceModel2> list = new List<SourceModel2>();
		list.AddRange(GetSourceModel2());
		list.AddRange(ReadRegistryValue());
		return list;
	}

	private static IReadOnlyList<SourceModel2> GetSourceModel2()
	{
		IntPtr intPtr = BoosterXWin32.SetupDiGetClassDevsW(IntPtr.Zero, null, IntPtr.Zero, 4u);
		if (intPtr == BoosterXWin32.InvalidHandleValue)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		try
		{
			List<SourceModel2> list = new List<SourceModel2>();
			uint num = 0u;
			while (true)
			{
				BoosterXWin32.SpDevinfoData spDevinfoData = default(BoosterXWin32.SpDevinfoData);
				spDevinfoData.Size = (uint)Marshal.SizeOf<BoosterXWin32.SpDevinfoData>();
				BoosterXWin32.SpDevinfoData deviceInfoData = spDevinfoData;
				if (!BoosterXWin32.SetupDiEnumDeviceInfo(intPtr, num, ref deviceInfoData))
				{
					break;
				}
				string text = FormatText(intPtr, ref deviceInfoData, 9u);
				VersionItem versionItem = ReadRegistryValueString(text);
				uint status;
				uint problemNumber;
				int num2 = BoosterXWin32.CM_Get_DevNode_Status(out status, out problemNumber, deviceInfoData.DevInst, 0u);
				bool? boolean = null;
				bool? boolean2 = null;
				bool? boolean3 = null;
				uint? uInt = null;
				if (num2 == 0)
				{
					boolean = (status & 2) != 0;
					boolean3 = (status & 8) != 0;
					boolean2 = problemNumber == 0 && (status & 0x400) == 0;
					uInt = problemNumber;
				}
				SourceModel2 sourceModel = new SourceModel2();
				sourceModel.Source = PnpDeviceMode.PnpDevice;
				sourceModel.Name = FormatText(intPtr, ref deviceInfoData, 12u) ?? FormatText(intPtr, ref deviceInfoData, 0u);
				sourceModel.Manufacturer = FormatText(intPtr, ref deviceInfoData, 11u);
				sourceModel.InstanceId = FormatTextIntPtr(intPtr, ref deviceInfoData);
				sourceModel.SetText(FormatText(intPtr, ref deviceInfoData, 1u));
				sourceModel.SetTextString(FormatText(intPtr, ref deviceInfoData, 7u));
				sourceModel.ServiceName = FormatText(intPtr, ref deviceInfoData, 4u);
				sourceModel.SetText2(text);
				sourceModel.SetText3(versionItem.GetText());
				sourceModel.SetText4(versionItem.Version);
				sourceModel.SetText5(versionItem.GetText2());
				sourceModel.SetText6(versionItem.GetText3());
				sourceModel.SetUInt32(uInt);
				sourceModel.SetBoolean(boolean);
				sourceModel.SetBoolean2(boolean2);
				sourceModel.SetBoolean3(boolean3);
				list.Add(sourceModel);
				num++;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error != 259)
			{
				throw new Win32Exception(lastWin32Error);
			}
			return list;
		}
		finally
		{
			BoosterXWin32.SetupDiDestroyDeviceInfoList(intPtr);
		}
	}

	private static IReadOnlyList<SourceModel2> ReadRegistryValue()
	{
		List<SourceModel2> list = new List<SourceModel2>();
		using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey("SYSTEM\\CurrentControlSet\\Services", writable: false);
		if (registryKey == null)
		{
			return list;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			try
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text, writable: false);
				string text2 = registryKey2?.GetValue("DisplayName")?.ToString();
				string text3 = registryKey2?.GetValue("ImagePath")?.ToString();
				if (Validate(new string[3] { text, text2, text3 }))
				{
					bool? boolean = ConfigureWindowsService(text);
					SourceModel2 sourceModel = new SourceModel2();
					sourceModel.Source = PnpDeviceMode.Service;
					sourceModel.Name = (string.IsNullOrWhiteSpace(text2) ? text : text2);
					sourceModel.ServiceName = text;
					sourceModel.SetText6(text3);
					sourceModel.SetBoolean(true);
					sourceModel.SetBoolean2(null);
					sourceModel.SetBoolean3(boolean);
					list.Add(sourceModel);
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[CpuPerformanceStack] Failed to inspect service " + text, exception);
			}
		}
		return list;
	}

	private static bool Validate(string[] values)
	{
		string text = string.Join(" ", values ?? Array.Empty<string>()).ToLowerInvariant();
		string[] entries = _entries;
		int num = 0;
		while (true)
		{
			if (num < entries.Length)
			{
				string value = entries[num];
				if (text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool? ConfigureWindowsService(string value)
	{
		try
		{
			ServiceController serviceController = new ServiceController(value);
			try
			{
				ServiceControllerStatus status = serviceController.Status;
				return (status == ServiceControllerStatus.StartPending || (uint)(status - 4) <= 1u) ? true : false;
			}
			finally
			{
				((IDisposable)serviceController).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Failed to query service state for " + value, exception);
			return null;
		}
	}

	private static string FormatText(IntPtr handle, ref BoosterXWin32.SpDevinfoData spDevinfoData, uint count2)
	{
		byte[] array = new byte[1024];
		if (!BoosterXWin32.SetupDiGetDeviceRegistryPropertyW(handle, ref spDevinfoData, count2, out var propertyRegDataType, array, (uint)array.Length, out var requiredSize))
		{
			if (Marshal.GetLastWin32Error() != 122 || requiredSize == 0)
			{
				return null;
			}
			array = new byte[requiredSize];
			if (!BoosterXWin32.SetupDiGetDeviceRegistryPropertyW(handle, ref spDevinfoData, count2, out propertyRegDataType, array, (uint)array.Length, out requiredSize))
			{
				return null;
			}
		}
		return Encoding.Unicode.GetString(array, 0, checked((int)Math.Min(requiredSize, (uint)array.Length))).TrimEnd(default(char)).Replace("\0", " | ")
			.Trim();
	}

	private static string FormatTextIntPtr(IntPtr handle, ref BoosterXWin32.SpDevinfoData spDevinfoData)
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		if (BoosterXWin32.SetupDiGetDeviceInstanceIdW(handle, ref spDevinfoData, stringBuilder, stringBuilder.Capacity, out var requiredSize))
		{
			return stringBuilder.ToString();
		}
		if (Marshal.GetLastWin32Error() == 122 && requiredSize > 0)
		{
			stringBuilder = new StringBuilder(requiredSize);
			if (!BoosterXWin32.SetupDiGetDeviceInstanceIdW(handle, ref spDevinfoData, stringBuilder, stringBuilder.Capacity, out var _))
			{
				return null;
			}
			return stringBuilder.ToString();
		}
		return null;
	}

	private static VersionItem ReadRegistryValueString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return new VersionItem();
		}
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Class\\" + value, writable: false);
			string text = registryKey?.GetValue("Service")?.ToString();
			string text2 = null;
			if (!string.IsNullOrWhiteSpace(text))
			{
				using RegistryKey registryKey2 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64).OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text, writable: false);
				text2 = registryKey2?.GetValue("ImagePath")?.ToString();
			}
			VersionItem versionItem = new VersionItem();
			versionItem.SetText(registryKey?.GetValue("ProviderName")?.ToString());
			versionItem.Version = registryKey?.GetValue("DriverVersion")?.ToString();
			versionItem.SetTextString(registryKey?.GetValue("InfPath")?.ToString());
			versionItem.SetText2(text2);
			return versionItem;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Failed to read driver metadata for " + value, exception);
			return new VersionItem();
		}
	}
}
