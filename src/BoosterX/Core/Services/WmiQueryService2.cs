using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class WmiQueryService2
{
	private static bool _isEnabled = false;

	private static string _text = string.Empty;

	private static string _text2 = string.Empty;

	private static object _state = new object();

	private static object _state2 = new object();

	private static string _text3 = string.Empty;

	private static object _state3 = new object();

	private static string _text4 = string.Empty;

	private static object _state4 = new object();

	private static string _text5 = string.Empty;

	private static object _state5 = new object();

	private static readonly object _syncRoot = new object();

	private static string _text6 = string.Empty;

	private static readonly object _syncRoot2 = new object();

	private static string _text7 = string.Empty;

	private static readonly string _name = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "BoosterX", "device.guid");

	public static bool Validate()
	{
		lock (_state)
		{
			if (_isEnabled)
			{
				return _isEnabled;
			}
			string text = string.Empty;
			new Thread((ThreadStart)delegate
			{
				while (text == string.Empty)
				{
					int num = 0;
					try
					{
						foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor").Get())
						{
							text = item["ProcessorId"].ToString();
						}
					}
					catch
					{
					}
					if (text == string.Empty)
					{
						ProcessUtilsHelper.LaunchProcess3("reg add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\" /v \"SCMApiConnectionParam\"  /t REG_SZ /d \"1000\" /f");
						Thread.Sleep(TimeSpan.FromSeconds(1.0));
						ProcessUtilsHelper.LaunchProcess3("sc config Winmgmt start= auto");
						ProcessUtilsHelper.LaunchProcess3("net start Winmgmt");
						ProcessUtilsHelper.LaunchProcess3("winmgmt /salvagerepository");
						ProcessUtilsHelper.LaunchProcess3("winmgmt /resetRepository");
						Thread.Sleep(TimeSpan.FromSeconds(1.0));
						num++;
					}
					if (num > 3)
					{
						text = "FAILED";
					}
				}
			}).Start();
			return text != "FAILED";
		}
	}

	public static string QueryWmi()
	{
		lock (_state2)
		{
			if (_text3 != string.Empty)
			{
				return _text3;
			}
			if (!Validate())
			{
				return "FAILED";
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor").Get())
				{
					stringBuilder.Append(item["ProcessorId"]);
					stringBuilder.Append(item["Name"]);
					stringBuilder.Append(item["SocketDesignation"]);
				}
			}
			catch
			{
			}
			try
			{
				foreach (ManagementObject item2 in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard").Get())
				{
					stringBuilder.Append(item2["Product"]);
				}
			}
			catch
			{
			}
			try
			{
				foreach (ManagementObject item3 in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_ComputerSystemProduct").Get())
				{
					stringBuilder.Append(item3["UUID"]);
				}
			}
			catch
			{
			}
			_text3 = BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.ASCII.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty);
			return _text3;
		}
	}

	public static string QueryWmi2()
	{
		lock (_state3)
		{
			if (_text4 != string.Empty)
			{
				return _text4;
			}
			if (!Validate())
			{
				return "FAILED";
			}
			string text = string.Empty;
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("\\\\.\\root\\wmi", "SELECT * FROM WmiMonitorID").Get())
				{
					text = ((ushort[])item["SerialNumberID"]).FormatText().Replace("\0", string.Empty);
				}
			}
			catch
			{
			}
			finally
			{
				text = text.Replace(" ", string.Empty);
				if (text.Validate() || text.Length <= 12 || text.IsDigitsOnly() || text == "0000000000000" || text == "SerialNumber")
				{
					text = Guid.NewGuid().ToString();
				}
			}
			_text4 = text;
			return _text4;
		}
	}

	public static string QueryWmi3()
	{
		lock (_state4)
		{
			if (_text5 != string.Empty)
			{
				return _text5;
			}
			if (!Validate())
			{
				return "FAILED";
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_DiskDrive").Get())
				{
					stringBuilder.Append(item["SerialNumber"]);
				}
			}
			catch
			{
			}
			_text5 = BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.ASCII.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty);
			return _text5;
		}
	}

	public static string QueryWmi4()
	{
		lock (_state5)
		{
			if (_text != string.Empty)
			{
				return _text;
			}
			if (!Validate())
			{
				return "FAILED";
			}
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Processor").Get())
				{
					stringBuilder.Append(item["NumberOfCores"]);
					stringBuilder.Append(item["ProcessorId"]);
					stringBuilder.Append(item["Name"]);
					stringBuilder.Append(item["SocketDesignation"]);
				}
			}
			catch
			{
			}
			try
			{
				foreach (ManagementObject item2 in new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard").Get())
				{
					stringBuilder.Append(item2["Product"]);
				}
			}
			catch
			{
			}
			string text = BitConverter.ToString(new SHA1Managed().ComputeHash(Encoding.ASCII.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty);
			for (int i = 5; i < 43; i += 5)
			{
				text = text.Insert(i, "-").Remove(i - 1, 1);
			}
			_text = text.Remove(text.Length - 21, 21);
			return _text;
		}
	}

	public static async Task<string> BuildTextAsync()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		stringBuilder2.Append(await CoreController7.SendHttpRequestAsync());
		stringBuilder.Append(QueryWmi());
		return BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.ASCII.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty);
	}

	public static async Task<string> BuildTextAsync2()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		stringBuilder2.Append(await CoreController7.GetTextAsync2());
		stringBuilder.Append(QueryWmi());
		return BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.ASCII.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty);
	}

	public static string ReadRegistryValue()
	{
		if (_text2 != string.Empty)
		{
			return _text2;
		}
		string result = string.Empty;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography");
			if (registryKey != null)
			{
				object value = registryKey.GetValue("MachineGuid");
				if (value != null)
				{
					result = value.ToString();
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
		return result;
	}

	public static string GetText()
	{
		if (AppSettings.Stored.Guid != null && AppSettings.Stored.Guid != "null" && AppSettings.Stored.Guid != string.Empty)
		{
			return AppSettings.Stored.Guid;
		}
		AppSettings.Stored.Guid = Guid.NewGuid().ToString();
		return AppSettings.Stored.Guid;
	}

	public static string WriteFile()
	{
		IEnumerable<DriveInfo> enumerable = DriveInfo.GetDrives().Where((DriveInfo driveInfo7) => driveInfo7.DriveType == DriveType.Fixed);
		string path = "$RECYCLE.BIN";
		string path2 = ((CultureInfo.InstalledUICulture.TwoLetterISOLanguageName == "ru") ? "Корзина" : "Recycle bin");
		string text = "1";
		foreach (DriveInfo item in enumerable)
		{
			string text2 = Path.Combine(item.RootDirectory.FullName, path);
			if (!Directory.Exists(text2))
			{
				continue;
			}
			string text3 = Path.Combine(text2, path2);
			if (!Directory.Exists(text3))
			{
				continue;
			}
			text = Path.Combine(text3, text);
			if (File.Exists(text))
			{
				string text4 = File.ReadAllText(text);
				if (text4.Length >= 10 && !(text4 == string.Empty))
				{
					return text4;
				}
				File.Delete(text4);
			}
		}
		string text5 = Guid.NewGuid().ToString();
		foreach (DriveInfo item2 in enumerable)
		{
			string text2 = Path.Combine(item2.RootDirectory.FullName, path);
			if (Directory.Exists(text2))
			{
				string text3 = Path.Combine(text2, path2);
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
					string contents = "[.ShellClassInfo]\r\nIconResource=C:\\Windows\\System32\\SHELL32.dll,31";
					string path3 = Path.Combine(text3, "desktop.ini");
					File.WriteAllText(path3, contents, Encoding.Unicode);
					File.SetAttributes(path3, FileAttributes.Hidden | FileAttributes.System);
					File.SetAttributes(text3, FileAttributes.Hidden | FileAttributes.System);
				}
				string path4 = Path.Combine(text3, text);
				File.WriteAllText(path4, text5);
				File.SetAttributes(path4, FileAttributes.ReadOnly | FileAttributes.Hidden);
			}
		}
		return text5;
	}

	public static async Task<bool> ValidateAsync()
	{
		return await Task.Run(delegate
		{
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("Select * from Win32_ComputerSystem");
				try
				{
					using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
					foreach (ManagementBaseObject item in managementObjectCollection)
					{
						string text = item["Manufacturer"].ToString().ToLower();
						if (item["Model"].ToString().ToUpperInvariant().Contains("VIRTUAL") || text.Contains("vmware") || item["Model"].ToString() == "VirtualBox")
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
			}
			return Directory.Exists("C:\\Program Files\\VMware\\VMware Tools") ? true : false;
		});
	}

	public static string BuildText()
	{
		lock (_syncRoot)
		{
			if (!string.IsNullOrEmpty(_text6))
			{
				return _text6;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(QueryWmiString("Win32_ComputerSystemProduct", "UUID"));
			stringBuilder.Append(QueryWmiString("Win32_BIOS", "SerialNumber"));
			stringBuilder.Append(QueryWmi5());
			_text6 = ComputeHash(stringBuilder.ToString());
			return _text6;
		}
	}

	private static string QueryWmiString(string value, string text)
	{
		try
		{
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("SELECT " + text + " FROM " + value).Get().GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				return ((ManagementObject)managementObjectEnumerator.Current)[text]?.ToString()?.Trim() ?? string.Empty;
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string QueryWmi5()
	{
		try
		{
			foreach (ManagementObject item in new ManagementObjectSearcher("SELECT SerialNumber, MediaType FROM Win32_DiskDrive WHERE MediaType LIKE '%Fixed%'").Get())
			{
				string text = item["SerialNumber"]?.ToString()?.Trim();
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string ComputeHash(string value)
	{
		return BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.ASCII.GetBytes(value))).Replace("-", string.Empty);
	}

	public static string GetText2()
	{
		lock (_syncRoot2)
		{
			if (!string.IsNullOrEmpty(_text7))
			{
				return _text7;
			}
			_text7 = ReadRegistryValue2();
			if (ValidateString(_text7))
			{
				return _text7;
			}
			_text7 = ReadFile(_name);
			if (ValidateString(_text7))
			{
				WriteRegistryValue(_text7);
				return _text7;
			}
			_text7 = WriteFile();
			if (ValidateString(_text7))
			{
				RunAction(_text7);
				return _text7;
			}
			_text7 = Guid.NewGuid().ToString();
			RunAction(_text7);
			return _text7;
		}
	}

	private static bool ValidateString(string value)
	{
		if (Guid.TryParse(value, out var result))
		{
			return result != Guid.Empty;
		}
		return false;
	}

	private static string ReadRegistryValue2()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\BoosterX");
			return registryKey?.GetValue("DeviceGuid")?.ToString();
		}
		catch
		{
			return null;
		}
	}

	private static void WriteRegistryValue(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\BoosterX");
			registryKey?.SetValue("DeviceGuid", value, RegistryValueKind.String);
		}
		catch
		{
		}
	}

	private static string ReadFile(string value)
	{
		try
		{
			return File.Exists(value) ? File.ReadAllText(value) : null;
		}
		catch
		{
			return null;
		}
	}

	private static void WriteFileString(string value, string text)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(value));
			File.WriteAllText(value, text);
			File.SetAttributes(value, FileAttributes.ReadOnly | FileAttributes.Hidden);
		}
		catch
		{
		}
	}

	private static void RunAction(string value)
	{
		WriteRegistryValue(value);
		WriteFileString(_name, value);
	}
}
