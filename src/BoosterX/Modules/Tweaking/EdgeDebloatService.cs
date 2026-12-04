using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using ElevRightsX;
using Microsoft.Win32;

namespace BoosterX.Modules.Tweaking;

internal sealed class EdgeDebloatService
{
	public static void DeletePath()
	{
		WriteRegistryValue();
		if (TweakCheckerService.GetText4() == "BEST")
		{
			RunAction();
			return;
		}
		ReadRegistryValue();
		if (TweakCheckerService.GetText4() == "BEST")
		{
			RunAction();
			return;
		}
		FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text11, "Resources.Embedded.Tweaks.Debloat", "RemoveEgde.bat", flag4: false);
		ProcessUtilsHelper.LaunchProcess3(Path.Combine(DisabledDevicesService.Text11, "RemoveEgde.bat"));
		File.Delete(Path.Combine(DisabledDevicesService.Text11, "RemoveEgde.bat"));
		if (TweakCheckerService.GetText4() == "BEST")
		{
			RunAction();
			return;
		}
		FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text11, "Resources.Embedded.Tweaks.Debloat", "EdgeRemover2.bat", flag4: false);
		ProcessUtilsHelper.LaunchProcess3(Path.Combine(DisabledDevicesService.Text11, "EdgeRemover2.bat"));
		ProcessUtilsHelper.LaunchProcess3(Path.Combine(DisabledDevicesService.Text11, "EdgeRemover2.bat"));
		ProcessUtilsHelper.LaunchProcess3(Path.Combine(DisabledDevicesService.Text11, "EdgeRemover2.bat"));
		File.Delete(Path.Combine(DisabledDevicesService.Text11, "EdgeRemover2.bat"));
		RunAction();
	}

	private static void RunAction()
	{
		CleanupResources();
		RestartExplorer();
	}

	private static void CleanupResources()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		AddEntry(hashSet, Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms));
		AddEntry(hashSet, Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
		AddEntry(hashSet, Environment.GetFolderPath(Environment.SpecialFolder.Programs));
		AddEntry(hashSet, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
		RunActionString(hashSet, Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
		RunAction2(hashSet);
		foreach (string item in hashSet)
		{
			DeletePathString(item);
		}
	}

	private static void RunActionString(HashSet<string> set, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			AddEntry(set, Path.Combine(text, "Microsoft\\Windows\\Start Menu\\Programs"));
			AddEntry(set, Path.Combine(text, "Microsoft\\Internet Explorer\\Quick Launch"));
			AddEntry(set, Path.Combine(text, "Microsoft\\Internet Explorer\\Quick Launch\\User Pinned\\TaskBar"));
		}
	}

	private static void RunAction2(HashSet<string> set)
	{
		string directoryName = Path.GetDirectoryName(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
		if (string.IsNullOrWhiteSpace(directoryName) || !Directory.Exists(directoryName))
		{
			return;
		}
		try
		{
			string[] directories = Directory.GetDirectories(directoryName);
			foreach (string text in directories)
			{
				string fileName = Path.GetFileName(text);
				if (!string.IsNullOrWhiteSpace(fileName) && !fileName.Equals("Public", StringComparison.OrdinalIgnoreCase) && !fileName.Equals("Default", StringComparison.OrdinalIgnoreCase) && !fileName.Equals("Default User", StringComparison.OrdinalIgnoreCase) && !fileName.Equals("All Users", StringComparison.OrdinalIgnoreCase))
				{
					AddEntry(set, Path.Combine(text, "Desktop"));
					RunActionString(set, Path.Combine(text, "AppData\\Roaming"));
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[EdgeDebloat] Failed to enumerate user profiles during Edge shortcut cleanup", exception);
		}
	}

	private static void AddEntry(HashSet<string> set, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			set.Add(Path.Combine(text, "Microsoft Edge.lnk"));
		}
	}

	private static void DeletePathString(string value)
	{
		try
		{
			if (File.Exists(value))
			{
				File.Delete(value);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[EdgeDebloat] Failed to delete Edge shortcut file during cleanup", exception);
		}
	}

	private static void RestartExplorer()
	{
		ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM explorer.exe");
		ProcessUtilsHelper.LaunchProcess6("explorer.exe");
	}

	public static void LaunchProcess(string value)
	{
		try
		{
			string keyName = "HKEY_USERS\\.DEFAULT\\Control Panel\\International\\Geo";
			object value2 = Registry.GetValue(keyName, "Nation", null);
			Registry.SetValue(keyName, "Nation", "84", RegistryValueKind.String);
			string name = "ClientState\\" + value;
			using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name, writable: true);
				if (registryKey2 == null)
				{
					return;
				}
				try
				{
					registryKey2.DeleteValue("experiment_control_labels", throwOnMissingValue: false);
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("Failed to delete experiment_control_labels value", exception);
				}
				string environmentVariable = Environment.GetEnvironmentVariable("SystemRoot");
				if (string.IsNullOrEmpty(environmentVariable))
				{
					return;
				}
				string text = Path.Combine(environmentVariable, "SystemApps", "Microsoft.MicrosoftEdge_8wekyb3d8bbwe");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				File.WriteAllBytes(Path.Combine(text, "MicrosoftEdge.exe"), new byte[0]);
				Environment.SetEnvironmentVariable("windir", string.Empty, EnvironmentVariableTarget.Process);
				string text2 = registryKey2.GetValue("UninstallString") as string;
				string text3 = registryKey2.GetValue("UninstallArguments") as string;
				if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text3))
				{
					return;
				}
				text3 += " --force-uninstall --delete-profile";
				text2 = text2.Trim('"');
				if (!File.Exists(text2))
				{
					return;
				}
				Process.Start(new ProcessStartInfo
				{
					FileName = text2,
					Arguments = text3,
					UseShellExecute = false,
					CreateNoWindow = true
				}).WaitForExit();
			}
			Registry.SetValue(keyName, "Nation", value2, RegistryValueKind.String);
			using RegistryKey registryKey3 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
			using RegistryKey registryKey4 = registryKey3.OpenSubKey("SOFTWARE\\WOW6432Node\\Microsoft\\EdgeUpdate", writable: false);
			registryKey4?.GetValue("IsEdgeStableUninstalled")?.ToString();
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[EdgeDebloat] Failed to uninstall Edge browser process", exception2);
		}
	}

	public static bool WriteRegistryValue()
	{
		try
		{
			string name = "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Microsoft Edge";
			using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name, writable: true);
				if (registryKey2 != null)
				{
					try
					{
						registryKey2.DeleteValue("NoRemove", throwOnMissingValue: false);
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[EdgeDebloat] Failed to delete NoRemove registry value during Edge uninstall", exception);
					}
				}
			}
			string name2 = "SOFTWARE\\WOW6432Node\\Microsoft\\EdgeUpdateDev";
			using (RegistryKey registryKey3 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32))
			{
				using RegistryKey registryKey4 = registryKey3.OpenSubKey(name2, writable: true);
				registryKey4?.SetValue("AllowUninstall", 1, RegistryValueKind.DWord);
			}
			LaunchProcess("{56EB18F8-B008-4CBD-B6D2-8C97FE7E9062}");
			string[] array = new string[3]
			{
				Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms),
				Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory),
				Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)
			};
			for (int i = 0; i < array.Length; i++)
			{
				string path = Path.Combine(array[i], "Microsoft Edge.lnk");
				if (File.Exists(path))
				{
					try
					{
						File.Delete(path);
					}
					catch (Exception exception2)
					{
						AppLogger.WarnString("[EdgeDebloat] Failed to delete Edge shortcut file during cleanup", exception2);
					}
				}
			}
			ProcessUtilsHelper.LaunchProcess3("sc stop edgeupdate");
			ProcessUtilsHelper.LaunchProcess3("sc stop edgeupdatem");
			ProcessUtilsHelper.LaunchProcess3("sc delete edgeupdate");
			ProcessUtilsHelper.LaunchProcess3("sc delete edgeupdatem");
		}
		catch
		{
			return false;
		}
		return true;
	}

	public static bool ReadRegistryValue()
	{
		try
		{
			string text = "C:\\Windows\\System32\\IntegratedServicesRegionPolicySet.json";
			TrustedBypass.TrustedCrack("cmd /c del \"" + text + "\"", visible: false);
			FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text11, "Resources.Embedded.Tweaks.Debloat", "edge.json", flag4: false);
			TrustedBypass.TrustedCrack("cmd /c move \"" + Path.Combine(DisabledDevicesService.Text11, "edge.json") + "\" \"" + text + "\"", visible: false);
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM msedge.exe");
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM MicrosoftEdgeUpdate.exe");
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\Microsoft Edge\" /v \"NoRemove\" /t REG_DWORD /d 0 /f");
			ProcessUtilsHelper.LaunchProcess3("reg delete \"HKLM\\SOFTWARE\\WOW6432Node\\Microsoft\\EdgeUpdate\\ClientState\\{56EB18F8-B008-4CBD-B6D2-8C97FE7E9062}\" /v \"experiment_control_labels\" /f");
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\WOW6432Node\\Microsoft\\EdgeUpdateDev\" /v \"AllowUninstall\" /t REG_DWORD /d 1 /f");
			List<string> list = new List<string>();
			try
			{
				list.AddRange(Directory.GetDirectories("C:\\Program Files (x86)\\Microsoft\\Edge\\Application").ToList().Where((string value3) => value3 != "C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\SetupMetrics")
					.ToList());
				foreach (string item in list)
				{
					ProcessUtilsHelper.LaunchProcess3("\"" + item + "\\Installer\\setup.exe\" --uninstall --force-uninstall --msedge --system-level --verbose-logging");
					ProcessUtilsHelper.LaunchProcess3("\"" + item + "\\Installer\\setup.exe\" --uninstall --force-uninstall --msedge --system-level --verbose-logging");
					ProcessUtilsHelper.LaunchProcess10("Get-AppxPackage *MicrosoftEdge* | Remove-AppxPackage");
				}
			}
			catch (Exception exception)
			{
				AppLogger.LogError(exception);
			}
			if (list != null || list.Count > 0)
			{
				list.Clear();
			}
			try
			{
				list.AddRange(Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages").GetSubKeyNames().ToList()
					.Where((string value4) => value4.StartsWith("Microsoft-Windows-Internet-Browser-Package"))
					.ToList());
				foreach (string item2 in list)
				{
					ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages\\" + item2 + "\" /v Visibility /t REG_DWORD /d 1 /f");
					ProcessUtilsHelper.LaunchProcess3("reg delete \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages\\" + item2 + "\\Owners\" /va /f");
					CoreItem44.RunAction2(item2);
					ProcessUtilsHelper.LaunchProcess10("Get-AppxPackage *MicrosoftEdge* | Remove-AppxPackage");
				}
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("Failed to uninstall Edge via packages", exception2);
			}
			if (list != null || list.Count > 0)
			{
				list.Clear();
			}
			try
			{
				list.AddRange(Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages").GetSubKeyNames().ToList()
					.Where((string value5) => value5.StartsWith("Microsoft-Windows-MicrosoftEdgeDevToolsClient-Package"))
					.ToList());
				foreach (string item3 in list)
				{
					ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages\\" + item3 + "\" /v Visibility /t REG_DWORD /d 1 /f");
					ProcessUtilsHelper.LaunchProcess3("reg delete \"HKLM\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Component Based Servicing\\Packages\\" + item3 + "\\Owners\" /va /f");
					CoreItem44.RunAction2(item3);
					ProcessUtilsHelper.LaunchProcess10("Get-AppxPackage *edge* | Remove-AppxPackage");
				}
			}
			catch (Exception exception3)
			{
				AppLogger.WarnString("Failed to uninstall Edge via packages", exception3);
			}
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\EdgeUpdate\" /v \"DoNotUpdateToEdgeWithChromium\" /t REG_DWORD /d 1 /f");
		}
		catch
		{
			return false;
		}
		return true;
	}
}
