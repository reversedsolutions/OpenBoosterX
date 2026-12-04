using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

public static class NetAdapterHelper
{
	public static void RunAction()
	{
		UpdateAsync().ApplyTask(flag: false);
	}

	public static async Task UpdateAsync()
	{
		await Task.Run(delegate
		{
			lock (BackEndService.State)
			{
				try
				{
					if (BackEndService.List4.Count() != 0)
					{
						BackEndService.RunActionString("RestartingNetworkAdapters", (ProcessOption)1);
						string[] array = ResolveString(BackEndService.List4);
						for (int i = 0; i < array.Length; i++)
						{
							QueryWmi(array[i]);
						}
					}
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[NetAdapterHelper] Failed to restart network adapters during batch restart", exception);
				}
				finally
				{
					BackEndService.List4.Clear();
				}
			}
		});
	}

	internal static string[] ResolveString(IEnumerable<string> items)
	{
		return items.Where((string value6) => !string.IsNullOrWhiteSpace(value6)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
	}

	public static void QueryWmi(string value)
	{
		if (string.IsNullOrEmpty(value) || Matches(value))
		{
			return;
		}
		string text = ReadRegistryValue(value);
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				ProcessUtilsHelper.LaunchProcess3("netsh interface set interface name=\"" + text + "\" admin=DISABLED");
				Thread.Sleep(1200);
				ProcessUtilsHelper.LaunchProcess3("netsh interface set interface name=\"" + text + "\" admin=ENABLED");
				return;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to restart adapter via netsh", exception);
			}
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_NetworkAdapter WHERE PNPDeviceID = \"" + value.Replace("\\", "\\\\") + "\"");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject obj = (ManagementObject)managementObjectEnumerator.Current;
					obj.InvokeMethod("Disable", null);
					Thread.Sleep(1200);
					obj.InvokeMethod("Enable", null);
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[NetAdapterHelper] Failed to restart network adapter via WMI method", exception2);
		}
	}

	private static bool Matches(string value)
	{
		IntPtr intPtr = NetAdapManager.SetupDiGetClassDevs(ref NetAdapManager.GUID_DEVCLASS_NET, IntPtr.Zero, IntPtr.Zero, 10u);
		if (!(intPtr == IntPtr.Zero) && !(intPtr == (IntPtr)(-1)))
		{
			try
			{
				NetAdapManager.SP_DEVINFO_DATA sP_DEVINFO_DATA = default(NetAdapManager.SP_DEVINFO_DATA);
				sP_DEVINFO_DATA.cbSize = (uint)Marshal.SizeOf(typeof(NetAdapManager.SP_DEVINFO_DATA));
				NetAdapManager.SP_DEVINFO_DATA DeviceInfoData = sP_DEVINFO_DATA;
				for (uint num = 0u; NetAdapManager.SetupDiEnumDeviceInfo(intPtr, num, ref DeviceInfoData); num++)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					if (NetAdapManager.SetupDiGetDeviceInstanceId(intPtr, ref DeviceInfoData, stringBuilder, stringBuilder.Capacity, out var _) && value.Equals(stringBuilder.ToString(), StringComparison.OrdinalIgnoreCase))
					{
						return IsValidIntPtr(intPtr, ref DeviceInfoData, 2u) && IsValidIntPtr(intPtr, ref DeviceInfoData, 1u);
					}
				}
			}
			finally
			{
				NetAdapManager.SetupDiDestroyDeviceInfoList(intPtr);
			}
			return false;
		}
		return false;
	}

	private static bool IsValidIntPtr(IntPtr handle, ref NetAdapManager.SP_DEVINFO_DATA sP_DEVINFO_DATA, uint count2)
	{
		NetAdapManager.SP_PROPCHANGE_PARAMS sP_PROPCHANGE_PARAMS = default(NetAdapManager.SP_PROPCHANGE_PARAMS);
		sP_PROPCHANGE_PARAMS.ClassInstallHeader = new NetAdapManager.SP_CLASSINSTALL_HEADER
		{
			cbSize = (uint)Marshal.SizeOf(typeof(NetAdapManager.SP_CLASSINSTALL_HEADER)),
			InstallFunction = 18u
		};
		sP_PROPCHANGE_PARAMS.StateChange = count2;
		sP_PROPCHANGE_PARAMS.Scope = 1u;
		sP_PROPCHANGE_PARAMS.HwProfile = 0u;
		NetAdapManager.SP_PROPCHANGE_PARAMS param = sP_PROPCHANGE_PARAMS;
		if (NetAdapManager.SetupDiSetClassInstallParams(handle, ref sP_DEVINFO_DATA, ref param, Marshal.SizeOf(param)))
		{
			return NetAdapManager.SetupDiCallClassInstaller(18u, handle, ref sP_DEVINFO_DATA);
		}
		return false;
	}

	private static string ReadRegistryValue(string value)
	{
		IntPtr intPtr = NetAdapManager.SetupDiGetClassDevs(ref NetAdapManager.GUID_DEVCLASS_NET, IntPtr.Zero, IntPtr.Zero, 10u);
		if (!(intPtr == IntPtr.Zero) && !(intPtr == (IntPtr)(-1)))
		{
			byte[] array = new byte[1024];
			try
			{
				NetAdapManager.SP_DEVINFO_DATA sP_DEVINFO_DATA = default(NetAdapManager.SP_DEVINFO_DATA);
				sP_DEVINFO_DATA.cbSize = (uint)Marshal.SizeOf(typeof(NetAdapManager.SP_DEVINFO_DATA));
				NetAdapManager.SP_DEVINFO_DATA DeviceInfoData = sP_DEVINFO_DATA;
				for (uint num = 0u; NetAdapManager.SetupDiEnumDeviceInfo(intPtr, num, ref DeviceInfoData); num++)
				{
					StringBuilder stringBuilder = new StringBuilder(512);
					if (!NetAdapManager.SetupDiGetDeviceInstanceId(intPtr, ref DeviceInfoData, stringBuilder, stringBuilder.Capacity, out var _) || !value.Equals(stringBuilder.ToString(), StringComparison.OrdinalIgnoreCase) || !NetAdapManager.SetupDiGetDeviceRegistryProperty(intPtr, ref DeviceInfoData, 10u, out var _, array, (uint)array.Length, out var _))
					{
						continue;
					}
					string text = Encoding.Unicode.GetString(array).TrimEnd(default(char));
					using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\\\CurrentControlSet\\\\Control\\\\Network\\\\{4d36e972-e325-11ce-bfc1-08002be10318}\\\\" + text + "\\\\Connection");
					string text2;
					if (registryKey != null)
					{
						object value2 = registryKey.GetValue("Name");
						if (value2 != null)
						{
							text2 = value2.ToString();
							if (text2 != null)
							{
								goto IL_011c;
							}
						}
					}
					text2 = string.Empty;
					goto IL_011c;
					IL_011c:
					return text2;
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to get interface name via SetupAPI", exception);
			}
			finally
			{
				NetAdapManager.SetupDiDestroyDeviceInfoList(intPtr);
			}
			return string.Empty;
		}
		return string.Empty;
	}
}
