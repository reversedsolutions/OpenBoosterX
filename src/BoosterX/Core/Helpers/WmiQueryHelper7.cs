using System;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BoosterX.Core;

public static class WmiQueryHelper7
{
	private static readonly Lazy<string> _lazy = new Lazy<string>(ReadRegistryValue2, LazyThreadSafetyMode.ExecutionAndPublication);

	private static readonly Lazy<bool> _lazy2 = new Lazy<bool>(delegate
	{
		string value2 = _lazy.Value;
		return !string.IsNullOrWhiteSpace(value2) && value2.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0;
	}, LazyThreadSafetyMode.ExecutionAndPublication);

	private static readonly Lazy<bool> _lazy3 = new Lazy<bool>(delegate
	{
		if (!_lazy2.Value)
		{
			return false;
		}
		string value = _lazy.Value;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string[] array = value.Split('-');
		string text = ((array.Length > 1) ? array[array.Length - 1] : value);
		return text.IndexOf('K') >= 0 || text.IndexOf('k') >= 0;
	}, LazyThreadSafetyMode.ExecutionAndPublication);

	private static readonly Lazy<bool> _lazy4 = new Lazy<bool>(QueryWmi, LazyThreadSafetyMode.ExecutionAndPublication);

	public static bool Validate(int value)
	{
		return ReadRegistryValue() >= value;
	}

	public static uint ReadRegistryValue()
	{
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion"))
		{
			if (registryKey != null && uint.TryParse((registryKey.GetValue("CurrentBuildNumber") as string) ?? (registryKey.GetValue("CurrentBuild") as string), out var result))
			{
				return result;
			}
		}
		return 0u;
	}

	public static string GetText()
	{
		return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
	}

	public static bool ContainsItem()
	{
		return WmiQueryService5.QueryWmi().Contains("11");
	}

	public static bool ContainsItem2()
	{
		return WmiQueryService5.QueryWmi().Contains("10");
	}

	public static bool Validate2()
	{
		string text = WmiQueryService5.ReadRegistryValue();
		if (text.Count() == 4 && Convert.ToInt32(text.Substring(0, 2)) > 21)
		{
			return true;
		}
		return false;
	}

	public static bool Validate3()
	{
		return SystemInformation.PowerStatus.BatteryChargeStatus != BatteryChargeStatus.NoSystemBattery;
	}

	public static bool Validate4()
	{
		return _lazy2.Value;
	}

	public static bool Validate5()
	{
		return _lazy3.Value;
	}

	public static bool Validate6()
	{
		return _lazy4.Value;
	}

	private static int MatchPattern(string value)
	{
		Match match = Regex.Match(value, "\\d+");
		if (match.Success && int.TryParse(match.Value, out var result))
		{
			return result;
		}
		return 0;
	}

	private static string ReadRegistryValue2()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
			string text = registryKey?.GetValue("ProcessorNameString")?.ToString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		catch
		{
		}
		try
		{
			foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMV2", "SELECT Name FROM Win32_Processor").Get())
			{
				string text2 = item["Name"]?.ToString();
				if (!string.IsNullOrWhiteSpace(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static bool QueryWmi()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select * from Win32_VideoController");
			try
			{
				foreach (ManagementBaseObject item in managementObjectSearcher.Get())
				{
					string text = item["Name"]?.ToString();
					if (string.IsNullOrWhiteSpace(text))
					{
						continue;
					}
					if (text.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (MatchPattern(text) >= 1050)
						{
							return true;
						}
					}
					else if (text.IndexOf("Radeon", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (MatchPattern(text) >= 5600)
						{
							return true;
						}
					}
					else if (text.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) >= 0 && MatchPattern(text) >= 1000)
					{
						return true;
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	public static Version ReadRegistryValue3()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion", writable: false);
			if (registryKey != null)
			{
				object value = registryKey.GetValue("CurrentMajorVersionNumber");
				object value2 = registryKey.GetValue("CurrentMinorVersionNumber");
				object value3 = registryKey.GetValue("CurrentBuildNumber");
				object value4 = registryKey.GetValue("UBR");
				int major;
				int minor;
				if (value is int num && value2 is int num2)
				{
					major = num;
					minor = num2;
				}
				else
				{
					string text = registryKey.GetValue("CurrentVersion") as string;
					if (string.IsNullOrEmpty(text) || !Version.TryParse(text, out var result))
					{
						throw new InvalidOperationException("Не удалось определить Major/Minor из реестра");
					}
					major = result.Major;
					minor = result.Minor;
				}
				int build;
				if (value3 is string s && int.TryParse(s, out var result2))
				{
					build = result2;
				}
				else
				{
					if (!(value3 is int num3))
					{
						throw new InvalidOperationException("Не удалось определить Build из реестра");
					}
					build = num3;
				}
				int revision = ((value4 is int num4) ? num4 : 0);
				return new Version(major, minor, build, revision);
			}
		}
		catch
		{
		}
		try
		{
			return Environment.OSVersion.Version;
		}
		catch
		{
			return new Version(0, 0, 0, 0);
		}
	}
}
