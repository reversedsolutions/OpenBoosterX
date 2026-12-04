using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Numerics;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class WmiQueryService4
{
	public static string ReadRegistryValue(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Enum\\" + value + "\\Device Parameters\\Interrupt Management\\Affinity Policy");
			if (registryKey == null)
			{
				return "default";
			}
			if (!(registryKey.GetValue("AssignmentSetOverride") is byte[] array))
			{
				return "default";
			}
			return FormatText(BitConverter.ToString(array));
		}
		catch
		{
			return "default";
		}
	}

	private static string FormatText(string value)
	{
		if (!ulong.TryParse((value.Length > 2) ? string.Concat(value.Split('-').Reverse()) : value, NumberStyles.HexNumber, null, out var result))
		{
			return "ERROR";
		}
		List<string> list = new List<string>();
		uint num = 0u;
		while (result > 0L)
		{
			if ((result & 1L) == 1L)
			{
				list.Add(num.ToString());
			}
			result >>= 1;
			num++;
		}
		if (list.Count <= 0)
		{
			return "ERROR";
		}
		return string.Join(", ", list);
	}

	public static string QueryWmi(ManagementObject managementObject)
	{
		string value = managementObject["PNPDeviceID"]?.ToString();
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		string result = string.Empty;
		foreach (ManagementObject item in new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity").Get())
		{
			object[] array = new object[2]
			{
				new string[2] { "DEVPKEY_Device_InstanceId", "DEVPKEY_Device_LastKnownParent" },
				null
			};
			item.InvokeMethod("GetDeviceProperties", array);
			if (!(array[1] is ManagementBaseObject[] array2) || array2.Length < 2)
			{
				continue;
			}
			string text = array2[0]?.Properties["Data"]?.Value?.ToString();
			if (!string.IsNullOrEmpty(text) && text.Contains(value))
			{
				object obj = array2[1]?.Properties["Data"]?.Value;
				if (obj != null)
				{
					result = obj.ToString();
				}
			}
		}
		return result;
	}

	public static ManagementObject QueryWmiString(string value)
	{
		foreach (ManagementObject item in new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity").Get())
		{
			object[] array = new object[2]
			{
				new string[1] { "DEVPKEY_Device_InstanceId" },
				null
			};
			item.InvokeMethod("GetDeviceProperties", array);
			if (array[1] is ManagementBaseObject[] array2 && array2.Length != 0)
			{
				string text = array2[0]?.Properties["Data"]?.Value?.ToString();
				if (!string.IsNullOrEmpty(text) && text.Equals(value.ToUpper(), StringComparison.Ordinal))
				{
					return item;
				}
			}
		}
		return null;
	}

	public static string FormatTextString(string value)
	{
		int result;
		List<int> list = value.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select((string value3) => value3.Trim()).Select((string value4) => (!int.TryParse(value4, out result)) ? null : new int?(result))
			.Where((int? value5) => value5.HasValue)
			.Select((int? value6) => value6.Value)
			.ToList();
		if (!ByteHelper.CreateBoolean(list))
		{
			return string.Empty;
		}
		BigInteger zero = BigInteger.Zero;
		foreach (int item in list)
		{
			int num = item + 1;
			int exponent = (num - 1) / 4;
			int num2 = CalculateValue(num);
			zero += num2 * BigInteger.Pow(16, exponent);
		}
		string text = zero.ToString("X");
		if (text.Length % 2 != 0)
		{
			text = "0" + text;
		}
		if (text.Length > 2)
		{
			text = FormatText2(text);
		}
		return text;
	}

	private static int CalculateValue(int value)
	{
		return (value % 4) switch
		{
			0 => 8, 
			1 => 1, 
			2 => 2, 
			3 => 4, 
			_ => 0, 
		};
	}

	private static string FormatText2(string value)
	{
		int num = value.Length / 2;
		string[] array = new string[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = value.Substring(i * 2, 2);
		}
		Array.Reverse(array);
		return string.Concat(array);
	}
}
