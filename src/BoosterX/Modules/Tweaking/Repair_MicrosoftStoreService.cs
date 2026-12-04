using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.EventX;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using BoosterX.RemoteRepairContract;

namespace BoosterX.Modules.Tweaking;

internal sealed class Repair_MicrosoftStoreService
{
	public static async Task<List<NameModel13>> GetListAsync()
	{
		List<NameModel13> list = new List<NameModel13>();
		NameModel13 nameModel = new NameModel13();
		nameModel.Name = "WB25022503";
		nameModel.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Fixes", "FixTemp.bat", null, null);
		});
		list.Add(nameModel);
		NameModel13 nameModel2 = new NameModel13();
		nameModel2.Name = "WB0x80070005";
		nameModel2.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Fixes", "FixTemp.bat", null, null);
		});
		list.Add(nameModel2);
		NameModel13 nameModel3 = new NameModel13();
		nameModel3.Name = "WB0x80004002";
		nameModel3.SetAction(LaunchProcess);
		list.Add(nameModel3);
		NameModel13 nameModel4 = new NameModel13();
		nameModel4.Name = "WBWSL3";
		nameModel4.SetAction(delegate
		{
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"VirtualMachinePlatform\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Windows-Subsystem-Linux\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V-All\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V-Tools-All\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V-Management-PowerShell\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V-Hypervisor\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V-Services\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"Microsoft-Hyper-V-Management-Clients\" /NoRestart");
			ProcessUtilsHelper.LaunchProcess3("dism /online /enable-feature /featurename:\"HostGuardian\" /NoRestart");
			PnpUtilsService.ValidateString("ROOT\\CompositeBus", null);
			PnpUtilsService.ValidateString("ROOT\\umbus", null);
			PnpUtilsService.ValidateString("ROOT\\vdrvroot", null);
			PnpUtilsService.ValidateString("ROOT\\NdisVirtualBus", null);
		});
		list.Add(nameModel4);
		NameModel13 nameModel5 = new NameModel13();
		nameModel5.Name = "WBMSTSC";
		nameModel5.SetAction(LaunchProcess2);
		list.Add(nameModel5);
		NameModel13 nameModel6 = new NameModel13();
		nameModel6.Name = "WBWindows11DragAndDrop";
		nameModel6.SetAction(RunAction4);
		nameModel6.SetTask(new Task<bool>(() => WmiQueryHelper7.ReadRegistryValue() >= 22000 && RegistryService3.FormatTextString("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "EnableLUA") == "0"));
		list.Add(nameModel6);
		NameModel13 nameModel7 = new NameModel13();
		nameModel7.Name = "WBISOMounting";
		nameModel7.SetAction(delegate
		{
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\ShellHWDetection\" /v \"Start\" /t REG_DWORD /d \"2\" /f");
			try
			{
				PnpUtilsService.ValidateString("ROOT\\vdrvroot\\0000", null);
			}
			catch
			{
			}
		});
		list.Add(nameModel7);
		NameModel13 nameModel8 = new NameModel13();
		nameModel8.Name = "WBInternetShortCut";
		nameModel8.SetAction(delegate
		{
			ProcessUtilsHelper.LaunchProcess3("assoc .URL=InternetShortcut");
		});
		list.Add(nameModel8);
		NameModel13 nameModel9 = new NameModel13();
		nameModel9.Name = "WBBluetoothHandsFree";
		nameModel9.SetAction(delegate
		{
			try
			{
				foreach (ManagementObject item in new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%Hands-Free%' OR Name LIKE '%Handsfree%'").Get())
				{
					item.InvokeMethod("Disable", null, null);
				}
			}
			catch
			{
			}
		});
		list.Add(nameModel9);
		NameModel13 nameModel10 = new NameModel13();
		nameModel10.Name = "Vanguard requires CFG enabled (Valorant)";
		nameModel10.SetAction(delegate
		{
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\vgc.exe\" /v \"MitigationOptions\" /t REG_BINARY /d \"000000000001000000000000000000000000000000000000\" /f");
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\vgc.exe\" /v \"MitigationAuditOptions\" /t REG_BINARY /d \"000000000000000000000000000000000000000000000000\" /f");
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKLM\\SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\vgc.exe\" /v \"EAFModules\" /t REG_SZ /d \"\" /f");
		});
		list.Add(nameModel10);
		NameModel13 nameModel11 = new NameModel13();
		nameModel11.Name = "WBPatchedWindowsLoaderEAC";
		nameModel11.SetAction(delegate
		{
			ProcessHelper3.Validate("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\" /v \"EnableVirtualizationBasedSecurity\" /t REG_DWORD /d 1 /f", flag: false);
			ProcessHelper3.Validate("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\DeviceGuard\\Scenarios\\HypervisorEnforcedCodeIntegrity\" /v \"Enabled\" /t REG_DWORD /d 1 /f", flag: false);
		});
		list.Add(nameModel11);
		NameModel13 nameModel12 = new NameModel13();
		nameModel12.Name = "WBBlueStacks";
		nameModel12.SetAction(delegate
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "bluestacks-services", "BlueStacksServices.exe");
			ProcessUtilsHelper.LaunchProcess3("reg delete \"HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run\\Disabled\" /v \"electron.app.BlueStacks Services\" /f");
			ProcessUtilsHelper.LaunchProcess3("reg add \"HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run\" /v \"electron.app.BlueStacks Services\" /t REG_SZ /d \"" + text + " --hidden\" /f");
			ProcessUtilsHelper.LaunchProcess3("schtasks /change /TN \"BlueStacksHelper_nxt\" /Enable");
			ProcessUtilsHelper.LaunchProcess3("schtasks /change /TN \"\\BlueStacksHelper_nxt\" /Enable");
		});
		nameModel12.SetTask(new Task<bool>(delegate
		{
			if (RegistryService3.ReadRegistryValueString("HKEY_CURRENT_USER\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run\\Disabled", "electron.app.BlueStacks Services"))
			{
				return true;
			}
			return (!TaskManagerService.ValidateString("BlueStacksHelper_nxt")) ? true : false;
		}));
		list.Add(nameModel12);
		NameModel13 nameModel13 = new NameModel13();
		nameModel13.Name = "WBAppxIncorrect";
		nameModel13.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Fixes", "appxfixer.ps1", (string value25) => "cmd.exe /c powershell \"" + value25 + "\"", null);
		});
		list.Add(nameModel13);
		NameModel13 nameModel14 = new NameModel13();
		nameModel14.Name = "WBDefenderFix";
		nameModel14.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Fixes", "FixDefenderUI.bat", null, null);
		});
		list.Add(nameModel14);
		NameModel13 nameModel15 = new NameModel13();
		nameModel15.Name = "WBNightLightFix";
		nameModel15.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Fixes", "NightLightFix.bat", null, null);
		});
		list.Add(nameModel15);
		NameModel13 nameModel16 = new NameModel13();
		nameModel16.Name = "WBNvidia3DAccessError";
		nameModel16.SetAction(delegate
		{
			ProcessUtilsHelper.LaunchProcess3("rmdir /s /q \"C:\\ProgramData\\Nvidia Corporation\\Drs\"");
			ProcessUtilsHelper.LaunchProcess3("mkdir \"C:\\ProgramData\\Nvidia Corporation\\Drs\"");
		});
		list.Add(nameModel16);
		NameModel13 nameModel17 = new NameModel13();
		nameModel17.Name = "WBNightLightFix2";
		nameModel17.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Fixes", "BlueLightDefault.bat", null, null);
		});
		list.Add(nameModel17);
		NameModel13 nameModel18 = new NameModel13();
		nameModel18.Name = "WBMicrosoftStoreFullRepair";
		nameModel18.SetAction(RunAction2);
		list.Add(nameModel18);
		NameModel13 nameModel19 = new NameModel13();
		nameModel19.Name = "WBMicrosoftStoreInstall";
		nameModel19.SetAction(delegate
		{
			ConfigureWindowsService("WBMicrosoft Store");
			RunAction3();
			ProcessUtilsHelper.CleanupResources();
		});
		list.Add(nameModel19);
		NameModel13 nameModel20 = new NameModel13();
		nameModel20.Name = "WBUpdatesFull";
		nameModel20.SetAction(delegate
		{
			RunAction("Resources.Embedded.Tweaks.Updates", "enable.bat", null, null);
		});
		nameModel20.SetTask(new Task<bool>(() => (TweakCheckerService.ReadRegistryValue12("wuauserv") == "BEST") ? true : false));
		list.Add(nameModel20);
		NameModel13 nameModel21 = new NameModel13();
		nameModel21.Name = "WBDefender";
		nameModel21.SetAction(delegate
		{
			JsonTweakCustomRunService.RunAction14("DEFAULT");
		});
		list.Add(nameModel21);
		NameModel13 nameModel22 = new NameModel13();
		nameModel22.Name = "WBWARP";
		nameModel22.SetAction(delegate
		{
			ConfigureWindowsService("WBVPN");
		});
		list.Add(nameModel22);
		List<NameModel13> list2 = list;
		foreach (NameBModel nameBModel in await TweaksResourceLoader.GetListAsync())
		{
			if (nameBModel.WillBrake.Count() == 0)
			{
				continue;
			}
			bool flag = !nameBModel.Validate4();
			foreach (string item2 in nameBModel.WillBrake)
			{
				NameModel13 nameModel23 = new NameModel13();
				nameModel23.Name = item2;
				nameModel23.SetText(GuidHelper.FormatTextGuid(nameBModel.GetGuid(), item2));
				nameModel23.SetFuncTask(() => nameBModel.UpdateAsyncString("DEFAULT"));
				nameModel23.SetFlag(flag);
				list2.Add(nameModel23);
			}
		}
		List<NameModel13> list3 = list2;
		list3.AddRange(await GetListAsync2());
		return list2;
	}

	internal static async Task<List<NameModel13>> GetListAsync2()
	{
		List<NameModel13> list = new List<NameModel13>();
		var array = await Task.Run(() => RepairCatalogHelper.ResolveRepairRule("BoosterX.Resources.Data.Fixes.fixes.json").Select((RepairRule repairRule36) => new
		{
			Rule = repairRule36,
			State = RepairCatalogHelper.ResolveRepairCatalogResult(repairRule36)
		}).ToArray());
		foreach (var anon in array)
		{
			RepairRule repairRule37 = anon.Rule;
			RepairCatalogResult state = anon.State;
			if (state != (RepairCatalogResult)2)
			{
				NameModel13 nameModel = new NameModel13();
				nameModel.Name = repairRule37.Name;
				nameModel.SetTextString(repairRule37.Description);
				nameModel.SetText(GuidHelper.FormatTextString(repairRule37.Id));
				nameModel.SetFlag(state == (RepairCatalogResult)1);
				nameModel.SetText2(RepairCatalogHelper.FormatText(state));
				nameModel.SetFunc(() => RepairCatalogHelper.RunSynchronizedAsync("BoosterX.Resources.Data.Fixes.fixes.json", repairRule37));
				list.Add(nameModel);
			}
		}
		return list;
	}

	private static void RunAction(string value, string text, Func<string, string> selector, Func<int, bool> selector2)
	{
		CmdHelper.CalculateValue(value, text, (string value10) => CmdHelper.CalculateValueString((selector ?? ((Func<string, string>)((string value37) => "cmd.exe /d /c \"" + value37 + "\"")))(value10), flag: false), selector2, default(CancellationToken));
	}

	private static void RunAction2()
	{
		RunAction("Resources.Embedded.Tweaks.Fixes", "Repair-MicrosoftStore.ps1", (string value38) => "\"" + ProcessUtilsHelper.FormatText(Path.Combine("WindowsPowerShell", "v1.0", "powershell.exe")) + "\" -NoProfile -NonInteractive -ExecutionPolicy Bypass -File \"" + value38 + "\" -DeepRepair -SkipLaunchCheck -NoElevation", (int value39) => value39 == 0 || value39 == 3010);
	}

	private static void ConfigureWindowsService(string value)
	{
		ServiceController[] services = ServiceController.GetServices();
		try
		{
			foreach (ServiceNameDto serviceNameDto in TweaksResourceLoader2.GetInstance().GetDictionary().Values)
			{
				if (!serviceNameDto.DefaultStartMode.HasValue || !serviceNameDto.WillBrakeLoc.Any((string value42) => value42.Equals(value, StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				string text2 = WindowsServiceHelper.FormatText(serviceNameDto.DefaultStartMode);
				string text = serviceNameDto.ServiceName + "_";
				List<string> list = services.Select((ServiceController serviceControl40) => serviceControl40.ServiceName).Where((string value2) => value2.Equals(serviceNameDto.ServiceName, StringComparison.OrdinalIgnoreCase) || value2.StartsWith(text, StringComparison.OrdinalIgnoreCase)).ToList();
				if (list.Count == 0)
				{
					continue;
				}
				foreach (string item in list.Append(serviceNameDto.ServiceName).Distinct(StringComparer.OrdinalIgnoreCase))
				{
					ProcessHelper3.Validate("Reg.exe add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + item + "\" /v \"Start\" /t REG_DWORD /d \"" + text2 + "\" /f", flag: false);
					if (serviceNameDto.DefaultStartMode.GetValueOrDefault() == ServiceStartMode.Automatic)
					{
						ProcessHelper3.Validate("sc.exe start \"" + item + "\"", flag: false);
					}
				}
			}
		}
		finally
		{
			ServiceController[] array = services;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
	}

	private static void RunAction3()
	{
		RunAction("Resources.Embedded.Tweaks.Updates", "enable.bat", null, null);
	}

	private static void LaunchProcess()
	{
		using Process process = Process.Start(new ProcessStartInfo
		{
			FileName = ProcessUtilsHelper.FormatText("sfc.exe"),
			Arguments = "/scannow",
			UseShellExecute = true,
			Verb = "runas",
			WindowStyle = ProcessWindowStyle.Normal
		}) ?? throw new InvalidOperationException("Failed to start sfc.exe.");
		process.WaitForExit();
	}

	private static void LaunchProcess2()
	{
		using Process process = Process.Start(new ProcessStartInfo
		{
			FileName = ProcessUtilsHelper.FormatText(Path.Combine("WindowsPowerShell", "v1.0", "powershell.exe")),
			Arguments = "-NoProfile -NonInteractive -EncodedCommand " + Convert.ToBase64String(Encoding.Unicode.GetBytes("$ErrorActionPreference = 'Stop'\r\n\r\n& \"$env:WINDIR\\System32\\dism.exe\" /Online /Enable-Feature /FeatureName:Microsoft-RemoteDesktopConnection /NoRestart\r\nif ($LASTEXITCODE -notin @(0, 3010)) {\r\n    throw \"DISM failed to enable Microsoft-RemoteDesktopConnection with exit code $LASTEXITCODE.\"\r\n}\r\n\r\nforeach ($serviceName in @('RDPDR', 'TermService', 'UmRdpService')) {\r\n    & \"$env:WINDIR\\System32\\sc.exe\" config $serviceName start= demand | Out-Null\r\n    if ($LASTEXITCODE -ne 0) {\r\n        throw \"Failed to restore service $serviceName with exit code $LASTEXITCODE.\"\r\n    }\r\n}\r\n\r\nforeach ($serviceName in @('TermService', 'UmRdpService')) {\r\n    if ((Get-Service -Name $serviceName).Status -ne 'Running') {\r\n        Start-Service -Name $serviceName\r\n    }\r\n}")),
			UseShellExecute = true,
			Verb = "runas",
			WindowStyle = ProcessWindowStyle.Hidden
		}) ?? throw new InvalidOperationException("Failed to start powershell.exe.");
		process.WaitForExit();
		if (process.ExitCode != 0)
		{
			throw new InvalidOperationException($"Failed to restore Remote Desktop Connection with exit code {process.ExitCode}.");
		}
	}

	private static void RunAction4()
	{
		ProcessUtilsHelper.LaunchProcess3("reg add \"HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System\" /v \"EnableLUA\" /t REG_DWORD /d 1 /f && reg add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\luafv\" /v \"Start\" /t REG_DWORD /d 2 /f && reg add \"HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System\" /v \"PromptOnSecureDesktop\" /t REG_DWORD /d 0 /f && reg add \"HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System\" /v \"ConsentPromptBehaviorAdmin\" /t REG_DWORD /d 0 /f");
		if (RegistryService3.FormatTextString("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "EnableLUA") != "1" || RegistryService3.FormatTextString("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\luafv", "Start") != "2" || RegistryService3.FormatTextString("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "PromptOnSecureDesktop") != "0" || RegistryService3.FormatTextString("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Policies\\System", "ConsentPromptBehaviorAdmin") != "0")
		{
			throw new InvalidOperationException("Failed to restore Windows 11 drag and drop UAC settings.");
		}
	}
}
