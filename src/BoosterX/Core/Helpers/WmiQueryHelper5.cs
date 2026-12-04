using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Core;

public static class WmiQueryHelper5
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public RegistryKey RegistryKey;
	}

	private static Guid _id = new Guid("4d36e972-e325-11ce-bfc1-08002be10318");

	private static int _count;

	public static Task<List<IsEnabledModel2>> CreateListAsync()
	{
		return Task.Run(delegate
		{
			List<IsEnabledModel2> list;
			try
			{
				list = QueryWmi();
				if (list.Count == 0)
				{
					list = QueryWmi2();
				}
			}
			catch
			{
				list = QueryWmi2();
			}
			return list.Where((IsEnabledModel2 isEnabledModel4) => isEnabledModel4.GetList().Count > 0).ToList();
		});
	}

	private static List<IsEnabledModel2> QueryWmi()
	{
		List<IsEnabledModel2> list = new List<IsEnabledModel2>();
		Dictionary<string, string> dictionary = ReadRegistryValue2();
		Dictionary<string, NetworkInterface> map = NetworkInterface.GetAllNetworkInterfaces().GroupBy((NetworkInterface networkInterfa5) => networkInterfa5.Id, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, NetworkInterface> grouping6) => grouping6.Key, (IGrouping<string, NetworkInterface> grouping7) => grouping7.First(), StringComparer.OrdinalIgnoreCase);
		IntPtr intPtr = NetAdapManager.SetupDiGetClassDevs(ref _id, IntPtr.Zero, IntPtr.Zero, 10u);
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
					if (NetAdapManager.SetupDiGetDeviceInstanceId(intPtr, ref DeviceInfoData, stringBuilder, stringBuilder.Capacity, out var _))
					{
						string text = stringBuilder.ToString();
						string name = FormatText(intPtr, ref DeviceInfoData, 12u) ?? FormatText(intPtr, ref DeviceInfoData, 0u) ?? text;
						string text2 = FormatText(intPtr, ref DeviceInfoData, 9u);
						dictionary.TryGetValue(text, out var value);
						if (value == null)
						{
							value = string.Empty;
						}
						string text3 = FormatText3(value, map);
						IsEnabledModel2 isEnabledModel9 = new IsEnabledModel2();
						isEnabledModel9.SetText(text);
						isEnabledModel9.SetTextString(value);
						isEnabledModel9.Name = name;
						isEnabledModel9.SetText3(text3);
						isEnabledModel9.IsEnabled = false;
						isEnabledModel9.SetText2("SYSTEM\\CurrentControlSet\\Control\\Class\\" + text2);
						isEnabledModel9.SetList(new List<KeyModel3>());
						IsEnabledModel2 isEnabledModel10 = isEnabledModel9;
						if (!string.IsNullOrEmpty(text2))
						{
							string value2 = "SYSTEM\\CurrentControlSet\\Control\\Class\\" + text2;
							isEnabledModel10.SetList(ReadRegistryValue(value2));
						}
						list.Add(isEnabledModel10);
					}
				}
			}
			finally
			{
				NetAdapManager.SetupDiDestroyDeviceInfoList(intPtr);
			}
			try
			{
				Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT PNPDeviceID, NetEnabled FROM Win32_NetworkAdapter WHERE PNPDeviceID IS NOT NULL");
				try
				{
					foreach (ManagementObject item in managementObjectSearcher.Get())
					{
						object obj2 = item["PNPDeviceID"];
						string text4;
						if (obj2 != null)
						{
							text4 = obj2.ToString();
							if (text4 != null)
							{
								goto IL_0249;
							}
						}
						text4 = string.Empty;
						goto IL_0249;
						IL_0249:
						string text5 = text4;
						bool valueOrDefault = ((bool?)item["NetEnabled"]).GetValueOrDefault();
						if (!string.IsNullOrEmpty(text5))
						{
							dictionary2[text5] = valueOrDefault;
						}
					}
					foreach (IsEnabledModel2 item2 in list)
					{
						item2.IsEnabled = dictionary2.TryGetValue(item2.GetText(), out var value3) && value3;
					}
				}
				finally
				{
					((IDisposable)managementObjectSearcher).Dispose();
				}
			}
			catch
			{
			}
			QueryWmiIsEnabledModel2(list.Where((IsEnabledModel2 isEnabledModel8) => isEnabledModel8.GetList().Count == 0));
			return list;
		}
		return list;
	}

	private static string FormatText(IntPtr handle, ref NetAdapManager.SP_DEVINFO_DATA sP_DEVINFO_DATA, uint count2)
	{
		byte[] array = new byte[1024];
		if (NetAdapManager.SetupDiGetDeviceRegistryProperty(handle, ref sP_DEVINFO_DATA, count2, out var _, array, (uint)array.Length, out var _))
		{
			return Encoding.Unicode.GetString(array).TrimEnd(default(char));
		}
		return null;
	}

	private static List<IsEnabledModel2> QueryWmi2()
	{
		List<IsEnabledModel2> list = new List<IsEnabledModel2>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT PNPDeviceID, Name, NetEnabled FROM Win32_NetworkAdapter WHERE PhysicalAdapter = True");
		try
		{
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator())
			{
				ManagementObject managementObject;
				IsEnabledModel2 isEnabledModel;
				string text2;
				for (; managementObjectEnumerator.MoveNext(); isEnabledModel.Name = text2, isEnabledModel.IsEnabled = ((bool?)managementObject["NetEnabled"]).GetValueOrDefault(), isEnabledModel.SetText2(string.Empty), isEnabledModel.SetList(new List<KeyModel3>()), list.Add(isEnabledModel))
				{
					managementObject = (ManagementObject)managementObjectEnumerator.Current;
					isEnabledModel = new IsEnabledModel2();
					object obj = managementObject["PNPDeviceID"];
					string text;
					if (obj != null)
					{
						text = obj.ToString();
						if (text != null)
						{
							goto IL_0056;
						}
					}
					text = string.Empty;
					goto IL_0056;
					IL_0056:
					isEnabledModel.SetText(text);
					object obj2 = managementObject["Name"];
					if (obj2 != null)
					{
						text2 = obj2.ToString();
						if (text2 != null)
						{
							continue;
						}
					}
					text2 = string.Empty;
				}
			}
			QueryWmiIsEnabledModel2(list);
			return list;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static List<KeyModel3> ReadRegistryValue(string value)
	{
		List<KeyModel3> list = new List<KeyModel3>();
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(value, writable: false);
			using RegistryKey registryKey2 = registryKey?.OpenSubKey("Ndi\\params");
			if (registryKey2 == null)
			{
				return list;
			}
			string[] subKeyNames = registryKey2.GetSubKeyNames();
			LocalClosure localClosure = default(LocalClosure);
			foreach (string text in subKeyNames)
			{
				localClosure.RegistryKey = registryKey2.OpenSubKey(text);
				try
				{
					if (localClosure.RegistryKey == null)
					{
						continue;
					}
					string displayName = (localClosure.RegistryKey.GetValue("ParamDesc") as string) ?? text;
					string text2;
					if (registryKey != null)
					{
						object value2 = registryKey.GetValue(text);
						if (value2 != null)
						{
							text2 = value2.ToString();
							if (text2 != null)
							{
								goto IL_00af;
							}
						}
					}
					text2 = string.Empty;
					goto IL_00af;
					IL_00af:
					string text3 = text2;
					object value3 = localClosure.RegistryKey.GetValue("Default");
					string text4;
					if (value3 != null)
					{
						text4 = value3.ToString();
						if (text4 != null)
						{
							goto IL_00d5;
						}
					}
					text4 = string.Empty;
					goto IL_00d5;
					IL_00d5:
					string text5 = text4;
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					string value4 = text3;
					string value5 = text5;
					using RegistryKey registryKey3 = localClosure.RegistryKey.OpenSubKey("Enum");
					if (registryKey3 != null)
					{
						string[] valueNames = registryKey3.GetValueNames();
						foreach (string text6 in valueNames)
						{
							string value6 = (registryKey3.GetValue(text6) as string) ?? text6;
							dictionary[text6] = value6;
						}
						dictionary.TryGetValue(text3, out value4);
						dictionary.TryGetValue(text5, out value5);
					}
					bool flag;
					if (!(flag = !string.IsNullOrEmpty(text5)))
					{
						text5 = text3;
						value5 = value4;
					}
					string text7 = ((localClosure.RegistryKey.GetValue("type") as string) ?? "enum").ToLowerInvariant();
					EnumMode enumMode = ((text7 == "edit") ? EnumMode.Edit : ((!(text7 == "enum")) ? EnumMode.Int : EnumMode.Enum));
					EnumMode type = enumMode;
					long? nullable = ReadRegistryValue3("Min", ref localClosure);
					long? nullableInt = ReadRegistryValue3("Max", ref localClosure);
					long? step = ReadRegistryValue3("Step", ref localClosure);
					long? nullable2 = ReadRegistryValue3("LimitText", ref localClosure);
					KeyModel3 keyModel = new KeyModel3();
					keyModel.Key = text;
					keyModel.DisplayName = displayName;
					keyModel.SetText(text3);
					keyModel.SetTextString(value4 ?? text3);
					keyModel.SetText2(text5);
					keyModel.SetText3(value5);
					keyModel.SetFlag(flag);
					keyModel.SetDictionary(dictionary);
					keyModel.Type = type;
					keyModel.SetNullable2(nullable2);
					keyModel.SetNullable(nullable);
					keyModel.SetNullableInt64(nullableInt);
					keyModel.Step = step;
					list.Add(keyModel);
				}
				finally
				{
					if (localClosure.RegistryKey != null)
					{
						((IDisposable)localClosure.RegistryKey).Dispose();
					}
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get network adapter properties from registry", exception);
		}
		return list;
	}

	private static void QueryWmiIsEnabledModel2(IEnumerable<IsEnabledModel2> items)
	{
		if (Volatile.Read(ref _count) != 0)
		{
			return;
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root/StandardCimv2", "SELECT InstanceID, RegistryKeyword, RegistryValue, DisplayName, DefaultRegistryValue, DefaultDisplayValue FROM MSFT_NetAdapterAdvancedPropertySettingData");
			try
			{
				Dictionary<string, List<KeyModel3>> dictionary = new Dictionary<string, List<KeyModel3>>(StringComparer.OrdinalIgnoreCase);
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					object obj = item["InstanceID"];
					string text;
					if (obj != null)
					{
						text = obj.ToString();
						if (text != null)
						{
							goto IL_006d;
						}
					}
					text = string.Empty;
					goto IL_006d;
					IL_0090:
					string text2;
					string text3 = (string)text2;
					string text4;
					if (string.IsNullOrEmpty(text4) || string.IsNullOrEmpty(text3))
					{
						continue;
					}
					object obj2 = item["DisplayName"];
					string text5;
					if (obj2 != null)
					{
						text5 = obj2.ToString();
						if (text5 != null)
						{
							goto IL_00c8;
						}
					}
					text5 = text3;
					goto IL_00c8;
					IL_010e:
					string text6;
					string text7 = (string)text6;
					object obj3 = item["DefaultDisplayValue"];
					string text8;
					if (obj3 != null)
					{
						text8 = obj3.ToString();
						if (text8 != null)
						{
							goto IL_012c;
						}
					}
					text8 = text7;
					goto IL_012c;
					IL_00c8:
					string displayName = text5;
					object obj4 = item["RegistryValue"];
					string text9;
					if (obj4 != null)
					{
						text9 = obj4.ToString();
						if (text9 != null)
						{
							goto IL_00eb;
						}
					}
					text9 = string.Empty;
					goto IL_00eb;
					IL_006d:
					text4 = text;
					object obj5 = item["RegistryKeyword"];
					if (obj5 != null)
					{
						text2 = obj5.ToString();
						if (text2 != null)
						{
							goto IL_0090;
						}
					}
					text2 = string.Empty;
					goto IL_0090;
					IL_012c:
					string text10 = text8;
					string text11;
					string text12 = text11;
					bool flag;
					if (!(flag = !string.IsNullOrEmpty(text7)))
					{
						text7 = text11;
						text10 = text12;
					}
					if (!dictionary.TryGetValue(text4, out var value))
					{
						value = (dictionary[text4] = new List<KeyModel3>());
					}
					List<KeyModel3> list2 = value;
					KeyModel3 keyModel = new KeyModel3();
					keyModel.Key = text3;
					keyModel.DisplayName = displayName;
					keyModel.SetText(text11);
					keyModel.SetTextString(text12);
					keyModel.SetText2(text7);
					keyModel.SetText3(text10);
					keyModel.SetFlag(flag);
					keyModel.SetDictionary(new Dictionary<string, string>());
					list2.Add(keyModel);
					continue;
					IL_00eb:
					text11 = text9;
					object obj6 = item["DefaultRegistryValue"];
					if (obj6 != null)
					{
						text6 = obj6.ToString();
						if (text6 != null)
						{
							goto IL_010e;
						}
					}
					text6 = string.Empty;
					goto IL_010e;
				}
				foreach (IsEnabledModel2 item2 in items)
				{
					if (dictionary.TryGetValue(item2.GetText(), out var value2) && value2.Count > 0)
					{
						item2.SetList(value2);
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (ManagementException ex) when (ex.ErrorCode == ManagementStatus.InvalidClass || ex.ErrorCode == ManagementStatus.InvalidParameter)
		{
			Volatile.Write(ref _count, 1);
			AppLogger.Info("Network adapter CIM properties are unavailable; registry data will be used");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to fill network adapter properties from CIM", exception);
		}
	}

	public static string ReadRegistryValueString(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Network\\{4D36E972-E325-11CE-BFC1-08002BE10318}\\" + value + "\\Connection");
			return registryKey.GetValue("PnpInstanceID") as string;
		}
		catch
		{
			return string.Empty;
		}
	}

	public static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (!ReadRegistryValue2().TryGetValue(value, out var value2))
		{
			return string.Empty;
		}
		return value2;
	}

	private static Dictionary<string, string> ReadRegistryValue2()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Network\\{4D36E972-E325-11CE-BFC1-08002BE10318}");
		if (registryKey == null)
		{
			return dictionary;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey(text + "\\Connection");
			string text2 = registryKey2?.GetValue("PnpInstanceID") as string;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				dictionary[text2] = text;
			}
		}
		return dictionary;
	}

	public static string FormatText2(string value)
	{
		Dictionary<string, NetworkInterface> map = NetworkInterface.GetAllNetworkInterfaces().GroupBy((NetworkInterface networkInterfa9) => networkInterfa9.Id, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, NetworkInterface> grouping10) => grouping10.Key, (IGrouping<string, NetworkInterface> grouping11) => grouping11.First(), StringComparer.OrdinalIgnoreCase);
		return FormatText3(value, map);
	}

	private static string FormatText3(string value, IReadOnlyDictionary<string, NetworkInterface> map)
	{
		try
		{
			map.TryGetValue(value ?? string.Empty, out var value2);
			if (value2 == null)
			{
				return "HelpNetworkOutline";
			}
			if (IsValidNetworkInterface(value2))
			{
				return "LanConnect";
			}
			switch (value2.NetworkInterfaceType)
			{
			case NetworkInterfaceType.Loopback:
				return "Sync";
			case NetworkInterfaceType.Ppp:
				return "Vpn";
			default:
			{
				string text = (value2.Description ?? string.Empty).ToLowerInvariant();
				if (!text.Contains("wifi") && !text.Contains("wireless"))
				{
					if (!text.Contains("tap") && !text.Contains("vpn"))
					{
						if (text.Contains("virtual"))
						{
							return "LanConnect";
						}
						return "other";
					}
					return "Vpn";
				}
				return "Wifi";
			}
			case NetworkInterfaceType.Tunnel:
				return "Vpn";
			case NetworkInterfaceType.Ethernet:
			case NetworkInterfaceType.GigabitEthernet:
				return "Ethernet";
			case NetworkInterfaceType.Wireless80211:
				return "Wifi";
			}
		}
		catch
		{
			return "other";
		}
	}

	private static bool IsValidNetworkInterface(NetworkInterface networkInterface)
	{
		NetworkInterfaceType networkInterfaceType = networkInterface.NetworkInterfaceType;
		if ((networkInterfaceType == NetworkInterfaceType.Loopback || networkInterfaceType == NetworkInterfaceType.Tunnel) ? true : false)
		{
			return true;
		}
		string @object = (networkInterface.Description ?? string.Empty).ToLowerInvariant();
		return new string[7] { "virtual", "vmware", "hyper-v", "vbox", "tap", "host-only", "npcap" }.Any(@object.Contains);
	}

	internal static long? ReadRegistryValue3(string value, ref LocalClosure localClosure)
	{
		object value2 = localClosure.RegistryKey.GetValue(value);
		if (value2 is int num)
		{
			return num;
		}
		if (value2 is long)
		{
			return (long)value2;
		}
		if (!long.TryParse(value2?.ToString(), out var result))
		{
			return null;
		}
		return result;
	}
}
