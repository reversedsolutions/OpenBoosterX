using System;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Principal;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class WmiQueryService5
{
	private static string _text;

	public static string Text = string.Empty;

	private static bool? _isEnabled;

	public static string QueryWmi()
	{
		if (!_text.IsNullOrEmptyOrLiteralNull())
		{
			return _text;
		}
		object obj = new ManagementObjectSearcher("SELECT Caption FROM Win32_OperatingSystem").Get().Cast<ManagementObject>().Select((ManagementObject managementObje3) => managementObje3.GetPropertyValue("Caption"))
			.FirstOrDefault();
		_text = ((obj != null) ? obj.ToString() : "Unknown");
		return _text;
	}

	public static string ReadRegistryValue()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			return registryKey.GetValue("DisplayVersion").ToString();
		}
		catch
		{
			return "Unknown";
		}
	}

	public static bool ReadRegistryValue2()
	{
		try
		{
			if (File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "gpedit.msc")))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion");
			string text;
			if (registryKey != null)
			{
				object value = registryKey.GetValue("EditionID");
				if (value != null)
				{
					text = value.ToString();
					if (text != null)
					{
						goto IL_005b;
					}
				}
			}
			text = string.Empty;
			goto IL_005b;
			IL_005b:
			string text2 = text;
			if (!string.IsNullOrEmpty(text2))
			{
				string[] array = new string[3] { "Professional", "Enterprise", "Education" };
				foreach (string value2 in array)
				{
					if (text2.Contains(value2))
					{
						return true;
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static int QueryWmi2()
	{
		return new ManagementObjectSearcher("Select * from Win32_Processor").Get().Cast<ManagementBaseObject>().Sum((ManagementBaseObject managementBase4) => int.Parse(managementBase4["NumberOfLogicalProcessors"].ToString()));
	}

	public static int QueryWmi3()
	{
		return new ManagementObjectSearcher("Select * from Win32_Processor").Get().Cast<ManagementBaseObject>().Sum((ManagementBaseObject managementBase5) => int.Parse(managementBase5["NumberOfCores"].ToString()));
	}

	public static void ReadRegistryValueString(string value, bool flag)
	{
		string text = null;
		try
		{
			text = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer").GetValue("SettingsPageVisibility").ToString();
		}
		catch
		{
			if (flag)
			{
				return;
			}
		}
		if (flag && text != null)
		{
			if (!text.EndsWith(";") && !text.EndsWith(":"))
			{
				text += ";";
			}
			string text2 = text.Replace(value + ";", string.Empty);
			ProcessUtilsHelper.LaunchProcess3("REG ADD HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer /v SettingsPageVisibility /t REG_SZ /d " + text2 + " /f");
		}
		else if (!flag && text != null)
		{
			if (!text.EndsWith(";") && !text.EndsWith(":"))
			{
				text += ";";
			}
			string text2 = text + value + ";";
			ProcessUtilsHelper.LaunchProcess3("REG ADD HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer /v SettingsPageVisibility /t REG_SZ /d " + text2 + " /f");
		}
		else if (!flag && text == null)
		{
			string text2 = "hide:" + value + ";";
			ProcessUtilsHelper.LaunchProcess3("REG ADD HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer /v SettingsPageVisibility /t REG_SZ /d " + text2 + " /f");
		}
	}

	public static string GetText()
	{
		if (!Text.IsNullOrEmptyOrLiteralNull())
		{
			return Text;
		}
		Text = WindowsIdentity.GetCurrent().User.Value;
		return Text;
	}

	public static bool QueryWmi4()
	{
		if (_isEnabled.HasValue)
		{
			return _isEnabled.Value;
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem WHERE BootupState LIKE 'Fail-safe%'");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				_isEnabled = managementObjectCollection.Count > 0;
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch
		{
			_isEnabled = false;
		}
		return _isEnabled.Value;
	}
}
