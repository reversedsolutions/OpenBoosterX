using System;
using System.IO;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class AutorunsTweakService : NameModel16
{
	private AutorunVMService _autorunVMService;

	private readonly bool _isEnabled;

	public AutorunsTweakService(AutorunVMService autorunVMService, bool flag = false)
	{
		_autorunVMService = autorunVMService;
		_isEnabled = flag;
	}

	internal AutorunVMService GetAutorunVMService()
	{
		return _autorunVMService;
	}

	protected override void DeletePath(object value)
	{
		string text = (string)value;
		if (_isEnabled && BackgroundProcessSafetyHelper.IsValidKeyModel4(new KeyModel4
		{
			Type = _autorunVMService.Type,
			Name = _autorunVMService.Name,
			Runs = _autorunVMService.Runs
		}))
		{
			throw new InvalidOperationException("[AutorunsTweak] Refusing to change a protected background source: " + _autorunVMService.Name);
		}
		if (_autorunVMService.Type == BoosterX.UI.FileMode.Service)
		{
			BackgroundProcessSafetyHelper.RunAction(_autorunVMService.Name);
			_autorunVMService.ARPath = "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + _autorunVMService.Name;
		}
		if (text == "Disable")
		{
			RunAction2(LocalizationService.GetString("Disabling") + " " + _autorunVMService.Name, (ProcessOption)0);
			if (_autorunVMService.Type == BoosterX.UI.FileMode.Registry)
			{
				ProcessUtilsHelper.LaunchProcess3("reg add \"" + _autorunVMService.ARPath + "\\AutorunsDisabled\" /v \"" + _autorunVMService.Name + "\" /t REG_SZ /d \"" + _autorunVMService.Runs + "\" /f");
				ProcessUtilsHelper.LaunchProcess3("reg delete \"" + _autorunVMService.ARPath + "\" /v \"" + _autorunVMService.Name + "\" /f");
				return;
			}
			if (_autorunVMService.Type == BoosterX.UI.FileMode.File)
			{
				string text2 = Path.Combine(_autorunVMService.ARPath, "AutorunsDisabled");
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				new DirectoryInfo(text2).Attributes |= FileAttributes.Hidden;
				DeletePathString(Path.Combine(_autorunVMService.ARPath, _autorunVMService.Name), Path.Combine(text2, _autorunVMService.Name));
				return;
			}
			if (_autorunVMService.Type == BoosterX.UI.FileMode.Service)
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + _autorunVMService.Name))
				{
					if (registryKey == null)
					{
						AppLogger.Warn("[AutorunsTweak] Service registry key no longer exists: " + _autorunVMService.Name);
					}
					else
					{
						object value2 = registryKey.GetValue("Start");
						if (value2 == null)
						{
							AppLogger.Warn("[AutorunsTweak] Service registry value 'Start' is missing: " + _autorunVMService.Name);
						}
						else
						{
							ProcessUtilsHelper.LaunchProcess3($"reg add \"{_autorunVMService.ARPath}\" /v \"AutorunsDisabled\" /t REG_DWORD /d \"{value2}\" /f");
							ProcessUtilsHelper.LaunchProcess3("reg add \"" + _autorunVMService.ARPath + "\" /v \"Start\" /t REG_DWORD /d \"4\" /f");
							ProcessUtilsHelper.LaunchProcess3("sc stop \"" + _autorunVMService.Name + "\"");
						}
					}
					return;
				}
			}
			if (_autorunVMService.ARPath.StartsWith("\\"))
			{
				ProcessUtilsHelper.LaunchProcess3("schtasks /Change /TN \"" + _autorunVMService.ARPath + "\" /Disable");
			}
			else
			{
				ProcessUtilsHelper.LaunchProcess3("schtasks /Change /TN \"\\" + _autorunVMService.ARPath + "\" /Disable");
			}
		}
		else if (text == "Enable")
		{
			RunAction2(LocalizationService.GetString("Enabling") + " " + _autorunVMService.Name, (ProcessOption)0);
			if (_autorunVMService.Type == BoosterX.UI.FileMode.Registry)
			{
				if (_autorunVMService.ARPath.EndsWith("\\AutorunsDisabled", StringComparison.OrdinalIgnoreCase))
				{
					string text3 = _autorunVMService.ARPath.Remove(_autorunVMService.ARPath.Length - 17);
					ProcessUtilsHelper.LaunchProcess3("reg add \"" + text3 + "\" /v \"" + _autorunVMService.Name + "\" /t REG_SZ /d \"" + _autorunVMService.Runs + "\" /f");
					ProcessUtilsHelper.LaunchProcess3("reg delete \"" + _autorunVMService.ARPath + "\" /v \"" + _autorunVMService.Name + "\" /f");
				}
				StartupApprovedServiceHelper.WriteRegistryValue(_autorunVMService.Type, _autorunVMService.ARPath, _autorunVMService.Name);
				return;
			}
			if (_autorunVMService.Type == BoosterX.UI.FileMode.File)
			{
				if (_autorunVMService.ARPath.EndsWith("\\AutorunsDisabled", StringComparison.OrdinalIgnoreCase))
				{
					string path = FormatText(_autorunVMService.ARPath);
					DeletePathString(Path.Combine(_autorunVMService.ARPath, _autorunVMService.Name), Path.Combine(path, _autorunVMService.Name));
				}
				StartupApprovedServiceHelper.WriteRegistryValue(_autorunVMService.Type, _autorunVMService.ARPath, _autorunVMService.Name);
				return;
			}
			if (_autorunVMService.Type == BoosterX.UI.FileMode.Service)
			{
				using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + _autorunVMService.Name))
				{
					int num2 = ((!(registryKey2?.GetValue("AutorunsDisabled") is int num) || num < 2 || num > 3) ? 2 : num);
					ProcessUtilsHelper.LaunchProcess3($"reg add \"{_autorunVMService.ARPath}\" /v \"Start\" /t REG_DWORD /d \"{num2}\" /f");
					ProcessUtilsHelper.LaunchProcess3("reg delete \"" + _autorunVMService.ARPath + "\" /v \"AutorunsDisabled\" /f");
					return;
				}
			}
			if (_autorunVMService.ARPath.StartsWith("\\"))
			{
				ProcessUtilsHelper.LaunchProcess3("schtasks /Change /TN \"" + _autorunVMService.ARPath + "\" /Enable");
			}
			else
			{
				ProcessUtilsHelper.LaunchProcess3("schtasks /Change /TN \"\\" + _autorunVMService.ARPath + "\" /Enable");
			}
		}
		else
		{
			RunAction2(LocalizationService.GetString("Deleting") + " " + _autorunVMService.Name, (ProcessOption)0);
			if (_autorunVMService.Type == BoosterX.UI.FileMode.Registry)
			{
				ProcessUtilsHelper.LaunchProcess3("reg delete \"" + _autorunVMService.ARPath + "\" /v \"" + _autorunVMService.Name + "\" /f");
			}
			else if (_autorunVMService.Type == BoosterX.UI.FileMode.File)
			{
				ProcessUtilsHelper.LaunchProcess3("del /f /Q \"" + _autorunVMService.ARPath + "\\" + _autorunVMService.Name + "\"");
			}
			else if (_autorunVMService.Type == BoosterX.UI.FileMode.Service)
			{
				ProcessUtilsHelper.LaunchProcess3("sc stop \"" + _autorunVMService.Name + "\" & sc delete \"" + _autorunVMService.Name + "\"");
			}
			else if (_autorunVMService.ARPath.StartsWith("\\"))
			{
				ProcessUtilsHelper.LaunchProcess3("schtasks /Delete /TN \"" + _autorunVMService.ARPath + "\" /F");
			}
			else
			{
				ProcessUtilsHelper.LaunchProcess3("schtasks /Delete /TN \"\\" + _autorunVMService.ARPath + "\" /F");
			}
		}
	}

	private static string FormatText(string value)
	{
		if (value != null && value.EndsWith("\\AutorunsDisabled", StringComparison.OrdinalIgnoreCase))
		{
			return value.Substring(0, value.Length - 17);
		}
		return value;
	}

	private static void DeletePathString(string value, string text)
	{
		string fullPath = Path.GetFullPath(value);
		string fullPath2 = Path.GetFullPath(text);
		if (string.Equals(fullPath, fullPath2, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		if (!File.Exists(fullPath))
		{
			if (File.Exists(fullPath2))
			{
				AppLogger.Info("[AutorunsTweak] Autorun file is already in target location: " + fullPath2);
				return;
			}
			throw new FileNotFoundException("Autorun source file was not found.", fullPath);
		}
		string directoryName = Path.GetDirectoryName(fullPath2);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (File.Exists(fullPath2))
		{
			File.Delete(fullPath);
			AppLogger.Info("[AutorunsTweak] Autorun target already exists; removed duplicate source: " + fullPath);
		}
		else
		{
			File.Move(fullPath, fullPath2);
		}
	}
}
