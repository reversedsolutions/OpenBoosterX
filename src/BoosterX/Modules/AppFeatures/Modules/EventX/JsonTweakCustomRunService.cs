using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Tweaking;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

internal sealed class JsonTweakCustomRunService
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public bool IsEnabled;

		public bool IsEnabled2;

		internal void RunAction(string value23)
		{
			ReadRegistryValueString(value23, flag: false, delegate(RegistryKey registryKey24, string text24P1, string text224P2)
			{
				if (ValidateString(text24P1, text224P2))
				{
					IsEnabled = true;
					object value24 = registryKey24.GetValue("DisableDynamicPstate");
					if (value24 != null)
					{
						try
						{
							if (Convert.ToInt32(value24) != 1)
							{
								IsEnabled2 = false;
							}
							return;
						}
						catch
						{
							IsEnabled2 = false;
							return;
						}
					}
					IsEnabled2 = false;
				}
			});
		}

		internal void ReadRegistryValue(RegistryKey registryKey24, string text24P1, string text224P2)
		{
			if (!ValidateString(text24P1, text224P2))
			{
				return;
			}
			IsEnabled = true;
			object value = registryKey24.GetValue("DisableDynamicPstate");
			if (value == null)
			{
				IsEnabled2 = false;
				return;
			}
			try
			{
				if (Convert.ToInt32(value) != 1)
				{
					IsEnabled2 = false;
				}
			}
			catch
			{
				IsEnabled2 = false;
			}
		}
	}

	private static readonly string _name = "SYSTEM\\CurrentControlSet\\Control\\Class\\{4d36e968-e325-11ce-bfc1-08002be10318}";

	private static readonly string _name2 = "SYSTEM\\ControlSet001\\Control\\Class\\{4d36e968-e325-11ce-bfc1-08002be10318}";

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"DisplayEnhancementService", "PcaSvc", "WdiSystemHost", "AudioEndpointBuilder", "DeviceAssociationService", "NcbService", "StorSvc", "SysMain", "TextInputManagementService", "TrkWks",
		"hidserv", "Appinfo", "BITS", "LanmanServer", "SENS", "Schedule", "ShellHWDetection", "Themes", "TokenBroker", "UserManager",
		"UsoSvc", "Winmgmt", "WpnService", "gpsvc", "iphlpsvc", "wuauserv", "WinHttpAutoProxySvc", "EventLog", "TimeBrokerSvc", "lmhosts",
		"Dhcp", "FontCache", "nsi", "netprofm", "SstpSvc", "DispBrokerDesktopSvc", "CDPSvc", "EventSystem", "LicenseManager", "SystemEventsBroker",
		"Power", "LSM", "DcomLaunch", "BrokerInfrastructure", "CoreMessagingRegistrar", "DPS", "NcdAutoSetup", "AppXSvc", "ClipSVC", "camsvc",
		"StateRepository", "FDResPub", "SSDPSRV", "CryptSvc", "Dnscache", "NlaSvc", "LanmanWorkstation", "KeyIso", "VaultSvc", "SamSs"
	};

	private static readonly HashSet<string> __set2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"BFE", "BrokerInfrastructure", "DcomLaunch", "DisplayEnhancementService\\Parameters", "mpssvc", "OneSyncSvc", "PimIndexMaintenanceSvc", "PlugPlay", "Power", "RasMan",
		"RemoteAccess", "RpcEptMapper", "RpcSs", "SensorService\\Parameters", "SystemEventsBroker", "UnistoreSvc", "UserDataSvc"
	};

	private static readonly string[] _entries = new string[3] { "CDPUserSvc_", "OneSyncSvc_", "WpnUserService_" };

	private static readonly Dictionary<string, int> _cache = new Dictionary<string, int>
	{
		{ "RMHdcpKeyglobZero", 1 },
		{ "RmDisableHdcp22", 1 },
		{ "RmSkipHdcp22Init", 1 }
	};

	private static readonly string[] _entries2 = new string[4] { "cphs", "cplspcon", "IntelCpHDCPSvc", "IntelCpHDCPSvcPS" };

	internal static bool Validate(string value)
	{
		switch (value)
		{
		default:
			return false;
		case "DUALBOOTCONTEXTMENU":
		case "RAMCACHECONTEXTMENU":
		case "JUNKCLEANUPCONTEXTMENU":
		case "POWERSCHEMECONTEXTMENU":
			return true;
		}
	}

	public static void RunAction(string value, string text)
	{
		if (value == null)
		{
			return;
		}
		switch (value.Length)
		{
		case 7:
			if (value == "MITWEAK")
			{
				RunAction9(text);
			}
			break;
		case 8:
			switch (value[0])
			{
			case 'W':
				if (value == "WFPTWEAK")
				{
					RunAction6(text);
				}
				break;
			case 'M':
				if (value == "MELTDOWN")
				{
					WriteRegistryValue("MELTDOWN", text);
				}
				break;
			case 'D':
				if (value == "DOWNFALL")
				{
					WriteRegistryValue("DOWNFALL", text);
				}
				break;
			}
			break;
		case 11:
			switch (value[4])
			{
			case 'F':
				if (value == "DWMOFFTWEAK")
				{
					RunAction11(text);
				}
				break;
			case 'D':
				if (value == "HDCPDISABLE")
				{
					RunAction2(text);
				}
				break;
			case 'A':
				if (value == "VISUALTWEAK")
				{
					RunAction13(text);
				}
				break;
			case 'R':
				if (value == "HYBERNATION")
				{
					RunAction10(text);
				}
				break;
			case 'O':
				if (value == "DEBLOATEDGE")
				{
					EdgeDebloatService.DeletePath();
				}
				break;
			case 'W':
				if (!(value == "VBSTWEAKW11"))
				{
					if (value == "VBSTWEAKW10")
					{
						RunAction8(text);
					}
				}
				else
				{
					RunAction7(text);
				}
				break;
			case 'V':
				if (value == "REMOVEFONTS")
				{
					ReadRegistryValue2(text);
				}
				break;
			}
			break;
		case 12:
			if (value == "SVCHOSTTWEAK")
			{
				WriteFileString(text);
			}
			break;
		case 13:
			switch (value[0])
			{
			case 'S':
				if (value == "SPECTREONBEST")
				{
					WriteRegistryValue("SPECTREONBEST", text);
				}
				break;
			case 'N':
				if (value == "NVIDIAPSTATES")
				{
					RunAction3(text);
				}
				break;
			case 'D':
				if (value == "DEFENDERTWEAK")
				{
					RunAction14(text);
				}
				break;
			}
			break;
		case 14:
			if (value == "SPECTREOFFBEST")
			{
				WriteRegistryValue("SPECTREOFFBEST", text);
			}
			break;
		case 15:
			if (value == "RUNTRUSTEDTWEAK")
			{
				CleanupResources(text);
			}
			break;
		case 16:
			if (value == "SMARTSCREENTWEAK")
			{
				RunAction17(text);
			}
			break;
		case 18:
			if (value == "DEVTELEMETRYOPTOUT")
			{
				RunActionString(text);
			}
			break;
		case 19:
			switch (value[0])
			{
			case 'R':
				if (value == "RAMCACHECONTEXTMENU")
				{
					TaskmgrHelper.RunAction(string.Equals(text, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "ON", StringComparison.OrdinalIgnoreCase));
				}
				break;
			case 'D':
				if (value == "DUALBOOTCONTEXTMENU")
				{
					MsconfigHelper.RunAction(string.Equals(text, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "ON", StringComparison.OrdinalIgnoreCase));
				}
				break;
			}
			break;
		case 22:
			switch (value[0])
			{
			case 'P':
				if (value == "POWERSCHEMECONTEXTMENU")
				{
					ProcessHelper.RunAction(string.Equals(text, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "ON", StringComparison.OrdinalIgnoreCase));
				}
				break;
			case 'J':
				if (value == "JUNKCLEANUPCONTEXTMENU")
				{
					CleanmgrHelper.RunAction(string.Equals(text, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "ON", StringComparison.OrdinalIgnoreCase));
				}
				break;
			}
			break;
		case 9:
		case 10:
		case 17:
		case 20:
		case 21:
			break;
		}
	}

	private static void RunActionString(string value)
	{
		bool flag = string.Equals(value, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OFF", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OPTIMAL", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(value, "DEFAULT", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "ON", StringComparison.OrdinalIgnoreCase);
		if (flag || flag2)
		{
			WriteFile(flag);
		}
	}

	private static void WriteFile(bool enabled)
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Code", "User", "settings.json");
			if (File.Exists(path))
			{
				string text = File.ReadAllText(path, Encoding.UTF8);
				string text2 = MatchPattern(text, enabled);
				if (!string.Equals(text2, text, StringComparison.Ordinal))
				{
					File.WriteAllText(path, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[JsonTweakCustomRun] Failed to update VS Code telemetry setting", exception);
		}
	}

	internal static string MatchPattern(string value, bool flag)
	{
		Regex regex = new Regex("\"telemetry\\.telemetryLevel\"\\s*:\\s*\"[^\"]*\"", RegexOptions.IgnoreCase);
		if (flag)
		{
			if (regex.IsMatch(value))
			{
				return regex.Replace(value, "\"telemetry.telemetryLevel\": \"off\"");
			}
			int num = value.IndexOf('{');
			if (num < 0)
			{
				return value;
			}
			string text = (value.Contains("\r\n") ? "\r\n" : "\n");
			return value.Insert(num + 1, text + "    \"telemetry.telemetryLevel\": \"off\"," + text);
		}
		string text2 = new Regex("(?m)^[ \\t]*\"telemetry\\.telemetryLevel\"\\s*:\\s*\"[^\"]*\"[ \\t]*,?[ \\t]*(?:\\r?\\n)?", RegexOptions.IgnoreCase).Replace(value, string.Empty, 1);
		if (!string.Equals(text2, value, StringComparison.Ordinal))
		{
			return text2;
		}
		text2 = new Regex("\"telemetry\\.telemetryLevel\"\\s*:\\s*\"[^\"]*\"\\s*,\\s*", RegexOptions.IgnoreCase).Replace(value, string.Empty, 1);
		if (!string.Equals(text2, value, StringComparison.Ordinal))
		{
			return text2;
		}
		text2 = new Regex(",\\s*\"telemetry\\.telemetryLevel\"\\s*:\\s*\"[^\"]*\"", RegexOptions.IgnoreCase).Replace(value, string.Empty, 1);
		if (!string.Equals(text2, value, StringComparison.Ordinal))
		{
			return text2;
		}
		return regex.Replace(value, string.Empty, 1);
	}

	private static void RunAction2(string value)
	{
		bool flag = string.Equals(value, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OFF", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OPTIMAL", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(value, "DEFAULT", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "ON", StringComparison.OrdinalIgnoreCase);
		if (!flag && !flag2)
		{
			return;
		}
		bool isEnabled = false;
		bool isEnabled2 = false;
		ReadRegistryValueString(_name, flag: false, delegate(RegistryKey registryKey17, string text17P1, string text217P2)
		{
			if (ValidateString(text17P1, text217P2))
			{
				isEnabled = true;
			}
			else if (Validate2(text17P1, text217P2))
			{
				isEnabled2 = true;
			}
		});
		if (isEnabled)
		{
			RunAction5(_name, flag);
			RunAction5(_name2, flag);
		}
		if (isEnabled2)
		{
			RunActionBoolean(flag);
		}
	}

	private static void RunAction3(string value)
	{
		bool flag = string.Equals(value, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OFF", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OPTIMAL", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(value, "DEFAULT", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "ON", StringComparison.OrdinalIgnoreCase);
		if (flag || flag2)
		{
			RunAction4(_name, flag);
			RunAction4(_name2, flag);
		}
	}

	private static void RunAction4(string value, bool flag)
	{
		ReadRegistryValueString(value, flag: true, delegate(RegistryKey registryKey21, string text21P1, string text221P2)
		{
			if (ValidateString(text21P1, text221P2))
			{
				if (flag)
				{
					try
					{
						registryKey21.SetValue("DisableDynamicPstate", 1, RegistryValueKind.DWord);
						return;
					}
					catch
					{
						return;
					}
				}
				DeleteRegistryEntry(registryKey21, "DisableDynamicPstate");
			}
		});
	}

	private static void RunActionBoolean(bool enabled)
	{
		string[] entries = _entries2;
		foreach (string text in entries)
		{
			if (!ReadRegistryValue("SYSTEM\\CurrentControlSet\\Services\\" + text))
			{
				continue;
			}
			try
			{
				if (enabled)
				{
					ProcessHelper3.FormatText("cmd /c sc stop " + text, flag: false);
					SvchostService.ConfigureWindowsServiceString(text);
				}
				else
				{
					SvchostService.ConfigureWindowsService4(text, "3");
					ProcessHelper3.FormatText("cmd /c sc start " + text, flag: false);
				}
			}
			catch
			{
			}
		}
	}

	private static void RunAction5(string value, bool flag)
	{
		ReadRegistryValueString(value, flag: true, delegate(RegistryKey registryKey26, string text26P1, string text226P2)
		{
			if (!ValidateString(text26P1, text226P2))
			{
				return;
			}
			if (flag)
			{
				foreach (KeyValuePair<string, int> item in _cache)
				{
					try
					{
						registryKey26.SetValue(item.Key, item.Value, RegistryValueKind.DWord);
					}
					catch
					{
					}
				}
				return;
			}
			foreach (KeyValuePair<string, int> item2 in _cache)
			{
				DeleteRegistryEntry(registryKey26, item2.Key);
			}
		});
	}

	private static void DeleteRegistryEntry(RegistryKey registryKey, string text)
	{
		try
		{
			registryKey.DeleteValue(text, throwOnMissingValue: false);
		}
		catch
		{
		}
	}

	private static bool ReadRegistryValue(string value)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(value);
			return registryKey != null;
		}
		catch
		{
			return false;
		}
	}

	private static void ReadRegistryValueString(string value, bool flag, Action<RegistryKey, string, string> callback)
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(value, flag);
			if (registryKey == null)
			{
				return;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string name in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name, flag);
				if (registryKey2 != null)
				{
					string arg = Convert.ToString(registryKey2.GetValue("ProviderName")) ?? string.Empty;
					string arg2 = Convert.ToString(registryKey2.GetValue("DriverDesc")) ?? string.Empty;
					callback(registryKey2, arg, arg2);
				}
			}
		}
		catch
		{
		}
	}

	private static bool ValidateString(string value, string text)
	{
		if (value != null && value.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (text == null)
		{
			return false;
		}
		return text.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static bool Validate2(string value, string text)
	{
		if (value != null && value.IndexOf("INTEL", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		if (text == null)
		{
			return false;
		}
		return text.IndexOf("INTEL", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	public static bool Validate3()
	{
		bool isEnabled = false;
		bool isEnabled2 = true;
		bool isEnabled3 = false;
		ReadRegistryValueString(_name, flag: false, delegate(RegistryKey registryKey15, string text15P1, string text215P2)
		{
			if (ValidateString(text15P1, text215P2))
			{
				isEnabled = true;
				if (!ReadRegistryValueRegistryKey(registryKey15))
				{
					isEnabled2 = false;
				}
			}
			else if (Validate2(text15P1, text215P2))
			{
				isEnabled3 = true;
			}
		});
		bool flag = ReadRegistryValueBoolean(isEnabled3);
		if (!isEnabled || isEnabled2)
		{
			return !isEnabled3 || flag;
		}
		return false;
	}

	public static string GetText()
	{
		LocalClosure localClosure = new LocalClosure();
		localClosure.IsEnabled = false;
		localClosure.IsEnabled2 = true;
		localClosure.RunAction(_name);
		localClosure.RunAction(_name2);
		if (!localClosure.IsEnabled)
		{
			return "DEFAULT";
		}
		if (!localClosure.IsEnabled2)
		{
			return "DEFAULT";
		}
		return "BEST";
	}

	private static bool ReadRegistryValueRegistryKey(RegistryKey registryKey)
	{
		foreach (KeyValuePair<string, int> item in _cache)
		{
			object value = registryKey.GetValue(item.Key);
			if (value != null)
			{
				try
				{
					if (Convert.ToInt32(value) != item.Value)
					{
						return false;
					}
				}
				catch
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool ReadRegistryValueBoolean(bool enabled)
	{
		if (!enabled)
		{
			return true;
		}
		bool flag = false;
		bool flag2 = true;
		string[] entries = _entries2;
		foreach (string text in entries)
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text, writable: false);
			if (registryKey == null)
			{
				continue;
			}
			flag = true;
			object value = registryKey.GetValue("Start");
			try
			{
				if (Convert.ToInt32(value) != 4)
				{
					flag2 = false;
				}
			}
			catch
			{
				flag2 = false;
			}
		}
		return !flag || flag2;
	}

	private static void RunAction6(string value)
	{
		try
		{
			if (value == "BEST")
			{
				WfpManager.Enable();
			}
			else
			{
				WfpManager.Disable();
			}
		}
		catch
		{
		}
	}

	private static void WriteRegistryValue(string value, string text)
	{
		text = text?.ToUpperInvariant();
		uint num;
		bool flag;
		switch (value)
		{
		default:
			return;
		case "DOWNFALL":
			num = 33554432u;
			flag = text == "BEST" || text == "OFF";
			break;
		case "MELTDOWN":
			num = 2u;
			flag = text == "BEST" || text == "OFF";
			break;
		case "SPECTREOFFBEST":
			num = 1u;
			flag = text == "BEST" || text == "OFF";
			break;
		case "SPECTREONBEST":
			num = 1u;
			flag = text == "OFF";
			break;
		}
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management", writable: true);
		if (registryKey != null)
		{
			uint num2 = ReadRegistryValue5(registryKey, "FeatureSettingsOverride");
			uint num3 = ReadRegistryValue5(registryKey, "FeatureSettingsOverrideMask");
			num2 = ((!flag) ? (num2 & ~num) : (num2 | num));
			num3 |= num;
			registryKey.SetValue("FeatureSettingsOverride", num2, RegistryValueKind.DWord);
			registryKey.SetValue("FeatureSettingsOverrideMask", num3, RegistryValueKind.DWord);
		}
	}

	private static void RunAction7(string value)
	{
		if (value == "BEST")
		{
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity\" /v \"Enabled\" /t REG_DWORD /d \"0\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\KernelShadowStacks\" /v \"Enabled\" /t REG_DWORD /d \"0\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\KernelShadowStacks\" /v \"ChangedInBootCycle\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\KernelShadowStacks\" /v \"WasEnabledBy\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\CredentialGuard\" /v \"Enabled\" /t REG_DWORD /d \"0\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\CredentialGuard\" /v \"ChangedInBootCycle\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\CredentialGuard\" /v \"WasEnabledBy\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Lsa\" /v \"RunAsPPL\" /t REG_DWORD /d \"0\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\" /v \"EnableVirtualizationBasedSecurity\" /t REG_DWORD /d \"0\" /f", flag: false);
		}
		else
		{
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\KernelShadowStacks\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\CredentialGuard\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Lsa\" /v \"RunAsPPL\" /t REG_DWORD /d \"2\" /f", flag: false);
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\" /v \"EnableVirtualizationBasedSecurity\" /f", flag: false);
		}
	}

	private static void RunAction8(string value)
	{
		if (value == "BEST")
		{
			ProcessHelper3.FormatText("Reg.exe add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\" /v \"EnableVirtualizationBasedSecurity\" /t REG_DWORD /d \"0\" /f", flag: false);
		}
		else
		{
			ProcessHelper3.FormatText("Reg.exe delete \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\" /v \"EnableVirtualizationBasedSecurity\" /f", flag: false);
		}
	}

	private static void RunAction9(string value)
	{
		if (value == "BEST")
		{
			ProcessHelper3.FormatText("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity\" /v \"Enabled\" /t REG_DWORD /d \"0\" /f", flag: false);
		}
		else
		{
			ProcessHelper3.FormatText("Reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity\" /v \"Enabled\" /f", flag: false);
		}
	}

	private static void RunAction10(string value)
	{
		if (value == "BEST")
		{
			ProcessUtilsHelper.LaunchProcess3("powercfg /h off");
			ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v \"HiberbootEnabled\" /t REG_DWORD /d \"0\" /f");
		}
		else
		{
			ProcessUtilsHelper.LaunchProcess3("powercfg /h on");
			ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Power\" /v \"HiberbootEnabled\" /t REG_DWORD /d \"1\" /f");
		}
	}

	private static void ReadRegistryValue2(string value)
	{
		if (!(value == "BEST"))
		{
			return;
		}
		RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts");
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] valueNames = registryKey.GetValueNames();
		foreach (string text in valueNames)
		{
			dictionary.Add(text, registryKey.GetValue(text).ToString());
		}
		string[] array = new string[6] { "Segoe UI", "Segoe MDL2 Assets", "Consolas", "Lucida Console", "Microsoft Sans Serif", "Tahoma" };
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			bool flag = false;
			valueNames = array;
			foreach (string value2 in valueNames)
			{
				if (item.Key.StartsWith(value2))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ProcessUtilsHelper.LaunchProcess3("Reg.exe delete \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Fonts\" /v \"" + item.Key + "\" /f");
				ProcessUtilsHelper.LaunchProcess3("Reg.exe delete \"HKLM\\SOFTWARE\\Wow6432Node\\Microsoft\\Windows NT\\CurrentVersion\\Fonts\" /v \"" + item.Key + "\" /f");
				string text2 = Path.Combine("C:\\Windows\\Fonts", item.Value);
				ProcessHelper3.Validate("cmd /c del /f /q \"" + text2 + "\"", flag: false);
				ProcessHelper3.Validate("cmd /c del /f /q \"" + text2.Split('.')[0] + ".fon\"", flag: false);
			}
		}
	}

	private static void RunAction11(string value)
	{
		ProcessUtilsHelper.RunAction();
		ProcessUtilsHelper.RunActionString("explorer");
		ProcessUtilsHelper.RunActionString("sihost");
		ProcessHelper3.Validate("cmd /c REN C:\\Windows\\System32\\dwm.exe dwmx.exe", flag: false);
		ProcessHelper3.Validate("cmd /c copy C:\\Windows\\System32\\rundll32.exe C:\\Windows\\System32\\dwm.exe", flag: false);
		ProcessHelper3.Validate("cmd /c REN C:\\Windows\\System32\\Windows.UI.Logon.dll Windows.UI.LogonX.dll", flag: false);
		ProcessHelper3.Validate("cmd /c REN C:\\Windows\\SystemApps SystemAppsX", flag: false);
		ProcessUtilsHelper.CleanupResources2("winlogon");
		ProcessUtilsHelper.LaunchProcess2();
	}

	private static void CleanupResources(string value)
	{
		if (value == "BEST")
		{
			foreach (string item in GetString())
			{
				RunAction12(item);
			}
			return;
		}
		foreach (string item2 in GetString())
		{
			ProcessUtilsHelper.LaunchProcess3("Reg.exe delete \"HKCR\\" + item2 + "\\shell\\BoosterX\" /f");
		}
	}

	private static IEnumerable<string> GetString()
	{
		yield return "regfile";
		yield return "exefile";
		yield return "batfile";
		yield return "Microsoft.PowerShellScript.1";
		yield return "ps1file";
		yield return "SystemFileAssociations\\.ps1";
	}

	private static void RunAction12(string value)
	{
		string lastLaunchLocation = AppSettings.Stored.GetLastLaunchLocation();
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCR\\" + value + "\\shell\\BoosterX\" /v \"MUIVerb\" /t REG_SZ /d \"" + LocalizationService.GetString("RunAsTrusted") + "\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCR\\" + value + "\\shell\\BoosterX\" /v \"Icon\" /t REG_SZ /d \"\\\"" + lastLaunchLocation + "\\\", 4\" /f");
		ProcessUtilsHelper.LaunchProcess3("Reg.exe add \"HKCR\\" + value + "\\shell\\BoosterX\\Command\" /ve /t REG_SZ /d \"\\\"" + lastLaunchLocation + "\\\" \\\"%1\\\"\" /f");
	}

	private static void RunAction13(string value)
	{
		if (value == "BEST")
		{
			SystemManagerService3.RunAction(enabled: true);
		}
		else if (value == "OPTIMAL")
		{
			SystemManagerService3.RunAction(enabled: true);
		}
		else
		{
			SystemManagerService3.RunAction(enabled: false);
		}
	}

	public static void RunAction14(string value)
	{
		if (!WmiQueryService5.ReadRegistryValue2())
		{
			ProcessUtilsHelper.LaunchProcess10("Get-ChildItem @(\"C:\\Windows\\servicing\\Packages\\Microsoft-Windows-GroupPolicy-ClientTools-Package*.mum\", \"C:\\Windows\\servicing\\Packages\\Microsoft-Windows-GroupPolicy-ClientExtensions-Package*.mum\") | ForEach-Object { dism.exe /online /norestart /add-package:\"$_\" }");
		}
		if (value == "BEST")
		{
			RunAction15();
		}
		else
		{
			RunAction16();
		}
	}

	public static void RunAction15()
	{
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender!DisableAntiSpyware", "1", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender!AllowFastServiceStartup", "0", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender!ServiceKeepAlive", "0", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableRealtimeMonitoring", "1", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableBehaviorMonitoring", "1", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableIOAVProtection", "1", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableOnAccessProtection", "1", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableScanOnRealtimeEnable", "1", RegistryValueKind.DWord);
		DeletePath("Resources.Embedded.Tweaks.Defender", "disable.bat");
	}

	public static void RunAction16()
	{
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender!DisableAntiSpyware", "0", RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender!AllowFastServiceStartup", null, RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender!ServiceKeepAlive", null, RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableRealtimeMonitoring", null, RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableBehaviorMonitoring", null, RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableIOAVProtection", null, RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableOnAccessProtection", null, RegistryValueKind.DWord);
		SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\Real-Time Protection!DisableScanOnRealtimeEnable", null, RegistryValueKind.DWord);
		DeletePath("Resources.Embedded.Tweaks.Defender", "enable.bat");
		if (Directory.Exists("C:\\Windows\\System32\\SecurityHealth"))
		{
			string[] directories = Directory.GetDirectories("C:\\Windows\\System32\\SecurityHealth");
			if (directories.Length != 0)
			{
				Array.Sort(directories);
				ProcessHelper3.FormatText("cmd /c Reg.exe add \"HKLM\\SOFTWARE\\Microsoft\\Windows Security Health\\Platform\" /v \"CoreLocation\" /t REG_SZ /d \"" + directories.Last() + "\" /f", flag: false);
			}
		}
	}

	private static void RunAction17(string value)
	{
		if (value == "BEST")
		{
			SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows\\System!EnableSmartScreen", "0", RegistryValueKind.DWord);
			SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\SmartScreen!ConfigureAppInstallControlEnabled", "1", RegistryValueKind.DWord);
			SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\SmartScreen!ConfigureAppInstallControl", "Anywhere", RegistryValueKind.String);
			DeletePath("Resources.Embedded.Tweaks.Smartscreen", "disable.bat");
		}
		else
		{
			SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows\\System!EnableSmartScreen", null, RegistryValueKind.DWord);
			SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\SmartScreen!ConfigureAppInstallControlEnabled", null, RegistryValueKind.DWord);
			SystemManagerService9.RunActionString("HKLM\\Software\\Policies\\Microsoft\\Windows Defender\\SmartScreen!ConfigureAppInstallControl", null, RegistryValueKind.String);
			DeletePath("Resources.Embedded.Tweaks.Smartscreen", "enable.bat");
		}
	}

	private static void DeletePath(string value, string text)
	{
		string text2 = Path.Combine(DisabledDevicesService.Text11, $"BoosterX-{Guid.NewGuid():N}");
		string text3 = Path.Combine(text2, text);
		Directory.CreateDirectory(text2);
		try
		{
			FileUtilsService.CleanupResources("BoosterX", text2, value, text, flag4: false);
			ProcessHelper3.Validate("cmd.exe /c \"" + text3 + "\"", flag: false);
		}
		finally
		{
			try
			{
				Directory.Delete(text2, recursive: true);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to delete embedded tweak directory: " + text2, exception);
			}
		}
	}

	public static void WriteFileString(string value)
	{
		bool flag = string.Equals(value, "BEST", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "ON", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(value, "DEFAULT", StringComparison.OrdinalIgnoreCase) || string.Equals(value, "OFF", StringComparison.OrdinalIgnoreCase);
		if (!flag && !flag2)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder("@echo off");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine($"reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\" /v \"SvcHostSplitThresholdInKB\" /t REG_DWORD /d 0x{3670016:X8} /f");
		foreach (string item in ReadRegistryValue4(flag))
		{
			if (flag)
			{
				stringBuilder.AppendLine("reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + item + "\" /v \"SvcHostSplitDisable\" /t REG_DWORD /d 1 /f");
			}
			else
			{
				stringBuilder.AppendLine("reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + item + "\" /v \"SvcHostSplitDisable\" /f");
			}
		}
		string text = Path.Combine(DisabledDevicesService.Text11, "svchost-tweak.bat");
		File.WriteAllText(text, stringBuilder.ToString(), Encoding.ASCII);
		ProcessHelper3.Validate("cmd.exe /c \"" + text + "\"", flag: false);
		File.Delete(text);
	}

	internal static bool ReadRegistryValue3()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control");
		int? value2 = ((!(registryKey?.GetValue("SvcHostSplitThresholdInKB") is int value)) ? null : new int?(value));
		List<int?> list = new List<int?>();
		string[] array = new string[3] { "AudioEndpointBuilder", "BITS", "EventLog" };
		foreach (string text in array)
		{
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + text);
			list.Add((!(registryKey2?.GetValue("SvcHostSplitDisable") is int value3)) ? null : new int?(value3));
		}
		return ValidateInt32(value2, list);
	}

	internal static bool ValidateInt32(int? value, IEnumerable<int?> items)
	{
		if (value.GetValueOrDefault() != 3670016)
		{
			return false;
		}
		bool result = false;
		foreach (int? item in items)
		{
			result = true;
			if (item.GetValueOrDefault() != 1)
			{
				return false;
			}
		}
		return result;
	}

	internal static bool ContainsItem(string value, bool flag)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		bool flag2 = __set2.Contains(value);
		if (!(flag && flag2) && (!__set.Contains(value) || (!flag && flag2)))
		{
			return _entries.Any((string value19) => value.StartsWith(value19, StringComparison.OrdinalIgnoreCase));
		}
		return true;
	}

	private static IReadOnlyCollection<string> ReadRegistryValue4(bool enabled)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services") ?? throw new InvalidOperationException("Unable to open the services registry key.");
		List<string> list = registryKey.GetSubKeyNames().Where((string value2) => ContainsItem(value2, enabled)).ToList();
		if (enabled)
		{
			list.AddRange(__set2.Where((string value13) => value13.Contains("\\") && ReadRegistryValue("SYSTEM\\CurrentControlSet\\Services\\" + value13)));
		}
		return list;
	}

	internal static uint ReadRegistryValue5(RegistryKey registryKey, string text)
	{
		object value = registryKey.GetValue(text);
		if (value is int result)
		{
			return (uint)result;
		}
		if (value is uint result2)
		{
			return result2;
		}
		if (value is long num)
		{
			return (uint)num;
		}
		if (value is string s && uint.TryParse(s, NumberStyles.HexNumber, null, out var result3))
		{
			return result3;
		}
		return 0u;
	}
}
