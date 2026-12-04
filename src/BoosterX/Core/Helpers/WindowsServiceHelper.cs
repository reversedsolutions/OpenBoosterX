using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Tweaking;
using Microsoft.Win32;

namespace BoosterX.Core;

public static class WindowsServiceHelper
{
	public sealed class StateItem
	{
		private string _text;

		public string State { get; set; }

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}
	}

	private static List<string> _list = new List<string>
	{
		"aarsvc", "bcastdvruserservice", "bluetoothuserservice", "captureservice", "cbdhsvc", "cdpusersvc", "consentuxusersvc", "credentialenrollmentmanagerusersvc", "deviceassociationbrokersvc", "devicepickerusersvc",
		"devicesflowusersvc", "messagingservice", "onesyncsvc", "pimindexmaintenancesvc", "printworkflowusersvc", "udkusersvc", "unistoresvc", "userdatasvc", "wpnuserservice"
	};

	public static string ConfigureWindowsService(string value)
	{
		string result = value;
		try
		{
			result = ServiceController.GetServices().First((ServiceController serviceControl12) => serviceControl12.ServiceName.ToLower() == value.ToLower()).DisplayName;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to get display name for service: " + value, exception);
		}
		return result;
	}

	public static ServiceStartMode ReadRegistryValue(string value)
	{
		try
		{
			return ResolveServiceStartMode(Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value).GetValue("Start").ToString());
		}
		catch
		{
			return ServiceStartMode.Disabled;
		}
	}

	public static ServiceStartMode ResolveServiceStartMode(string value)
	{
		return value switch
		{
			"4" => ServiceStartMode.Disabled, 
			"3" => ServiceStartMode.Manual, 
			"2" => ServiceStartMode.Automatic, 
			"1" => ServiceStartMode.System, 
			"0" => ServiceStartMode.Boot, 
			_ => ServiceStartMode.Disabled, 
		};
	}

	public static string FormatText(ServiceStartMode? serviceStartMode)
	{
		return serviceStartMode switch
		{
			ServiceStartMode.Boot => "0", 
			ServiceStartMode.System => "1", 
			ServiceStartMode.Automatic => "2", 
			ServiceStartMode.Manual => "3", 
			ServiceStartMode.Disabled => "4", 
			_ => "4", 
		};
	}

	public static string FormatTextServiceStartMode(ServiceStartMode? serviceStartMode)
	{
		return serviceStartMode switch
		{
			ServiceStartMode.Boot => LocalizationService.GetString("Boot"), 
			ServiceStartMode.System => LocalizationService.GetString("System"), 
			ServiceStartMode.Automatic => LocalizationService.GetString("Automatic"), 
			ServiceStartMode.Manual => LocalizationService.GetString("Manual"), 
			ServiceStartMode.Disabled => LocalizationService.GetString("Disabled"), 
			_ => LocalizationService.GetString("Unknown"), 
		};
	}

	public static string FormatText2(ServiceStartMode? serviceStartMode)
	{
		return serviceStartMode switch
		{
			ServiceStartMode.Boot => "boot", 
			ServiceStartMode.System => "system", 
			ServiceStartMode.Automatic => "auto", 
			ServiceStartMode.Manual => "demand", 
			ServiceStartMode.Disabled => "disabled", 
			_ => "unknown", 
		};
	}

	public static string FormatTextServiceControllerStatus(ServiceControllerStatus? serviceControllerStatus)
	{
		return serviceControllerStatus switch
		{
			ServiceControllerStatus.Stopped => "stop", 
			ServiceControllerStatus.Running => "start", 
			ServiceControllerStatus.ContinuePending => "continue", 
			ServiceControllerStatus.Paused => "pause", 
			_ => "unknown", 
		};
	}

	public static StateItem ResolveStateItem(ServiceControllerStatus? serviceControllerStatus)
	{
		StateItem stateItem = new StateItem
		{
			State = FormatText3(serviceControllerStatus)
		};
		if (serviceControllerStatus.GetValueOrDefault() == ServiceControllerStatus.Running)
		{
			stateItem.SetText("-ErrorAction Stop -Confirm:$false");
		}
		else if (serviceControllerStatus.GetValueOrDefault() == ServiceControllerStatus.Stopped)
		{
			stateItem.SetText("-Force -ErrorAction Stop -Confirm:$false");
		}
		return stateItem;
	}

	public static string FormatText3(ServiceControllerStatus? serviceControllerStatus)
	{
		return serviceControllerStatus switch
		{
			ServiceControllerStatus.Stopped => "Stop-Service", 
			ServiceControllerStatus.Running => "Start-Service", 
			ServiceControllerStatus.ContinuePending => "Restart-Service", 
			ServiceControllerStatus.Paused => "Suspend-Service", 
			_ => "unknown", 
		};
	}

	public static string FormatText4(ServiceControllerStatus serviceControllerStatus)
	{
		return serviceControllerStatus switch
		{
			ServiceControllerStatus.Stopped => LocalizationService.GetString("Stopped"), 
			ServiceControllerStatus.StartPending => LocalizationService.GetString("StartPending"), 
			ServiceControllerStatus.StopPending => LocalizationService.GetString("StopPending"), 
			ServiceControllerStatus.Running => LocalizationService.GetString("Running"), 
			ServiceControllerStatus.ContinuePending => LocalizationService.GetString("ContinuePending"), 
			ServiceControllerStatus.PausePending => LocalizationService.GetString("PausePending"), 
			ServiceControllerStatus.Paused => LocalizationService.GetString("Paused"), 
			_ => LocalizationService.GetString("Unknown"), 
		};
	}

	public static List<string> ResolveString(string value)
	{
		value = FormatTextString(value);
		return TweaksResourceLoader2.GetInstance()[value]?.WillBrakeLoc;
	}

	public static bool Validate(string value)
	{
		value = FormatTextString(value);
		if (BackEndService.IsEnabled4)
		{
			return TweaksResourceLoader2.GetInstance()[value]?.IsBlocked11 ?? false;
		}
		return TweaksResourceLoader2.GetInstance()[value]?.IsBlocked ?? false;
	}

	public static ServiceStartMode? ResolveServiceStartModeString(string value)
	{
		value = FormatTextString(value);
		return TweaksResourceLoader2.GetInstance()[value]?.DefaultStartMode;
	}

	public static bool ConfigureWindowsServiceServiceController(ServiceController serviceController)
	{
		try
		{
			return serviceController.ServiceName != null;
		}
		catch
		{
			return false;
		}
	}

	public static string FormatTextServiceController(ServiceController[] serviceControllerArray)
	{
		return FormatText5(serviceControllerArray.ToList());
	}

	public static string FormatText5(List<ServiceController> items)
	{
		return ConfigureWindowsService3(items.First((ServiceController serviceControl5) => _list.Contains(ConfigureWindowsService2(serviceControl5).ToLower()) && ConfigureWindowsService3(serviceControl5) != null));
	}

	public static string ConfigureWindowsService2(ServiceController serviceController)
	{
		return serviceController.ServiceName.Split('_').First();
	}

	public static string ConfigureWindowsService3(ServiceController serviceController)
	{
		if (!serviceController.ServiceName.Contains('_'))
		{
			return null;
		}
		return serviceController.ServiceName.Split('_').Last();
	}

	public static string FormatTextString(string value)
	{
		if (value.Contains("_") && value.Contains(StoreXWARNService5.Create().GetText()))
		{
			return value.Split('_').First();
		}
		return value;
	}

	public static Dictionary<string, string> QueryWmi()
	{
		string[] array = new string[2] { "Win32_Service", "Win32_SystemDriver" };
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				foreach (ManagementObject item in new ManagementObjectSearcher(new SelectQuery(array2[i])).Get())
				{
					string text = item.Properties["Description"].Value?.ToString();
					string text2 = item.Properties["Name"].Value?.ToString();
					if (text2 != null && text != null)
					{
						dictionary.Add(text2, text);
					}
				}
			}
		}
		catch
		{
		}
		return dictionary;
	}

	public static List<NameModel25> ResolveNameModel25(string value)
	{
		string[] array = File.ReadAllLines(value);
		List<NameModel25> list = new List<NameModel25>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].StartsWith("[HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services"))
			{
				continue;
			}
			string text = array[i].Split('\\').Last().Replace("]", string.Empty)
				.ToLower();
			_list.ForEach(delegate(string value2)
			{
				if (text.StartsWith(value2))
				{
					text = value2;
				}
			});
			try
			{
				list.Add(new NameModel25
				{
					Name = text,
					Status = ResolveServiceStartMode(array[i + 1].ToCharArray().Last().ToString())
				});
			}
			catch
			{
			}
		}
		return new List<NameModel25>();
	}

	public static void ApplyServiceModel(ServiceModel serviceModel)
	{
		serviceModel.DependOn.ForEach(delegate(ServiceModel serviceModel6)
		{
			if (serviceModel6.Service.CurrentStartMode == ServiceStartMode.Disabled)
			{
				RunAction(serviceModel6.Service.ServiceName, FormatText(serviceModel6.Service.DefaultStartMode));
			}
		});
		RunAction(serviceModel.Service.ServiceName, FormatText(serviceModel.Service.DefaultStartMode));
	}

	public static void RunAction(string value, string text)
	{
		ProcessHelper3.FormatText("Reg.exe add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"Start\" /t REG_DWORD /d \"" + text + "\" /f", flag: false);
		ProcessHelper3.FormatText("Reg.exe add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + FormatTextString(value) + "\" /v \"Start\" /t REG_DWORD /d \"" + text + "\" /f", flag: false);
		if (text == "2")
		{
			ProcessHelper3.FormatText("sc start " + value, flag: false);
		}
	}

	public static async Task<BitmapSource> ResolveBitmapSourceAsync(string value)
	{
		try
		{
			string text = RegistryService3.FormatTextString("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + value, "ImagePath");
			text = text.Replace("\"", string.Empty);
			if (text.ToLower().Contains("system32"))
			{
				return MicrosoftXboxService.ResolveBitmapSource(LocalizationService.GetDrawingImage("ServicesSvg"));
			}
			return await FileUtilsService.UpdateUiAsync(text);
		}
		catch
		{
			return MicrosoftXboxService.ResolveBitmapSource(LocalizationService.GetDrawingImage("ServicesSvg"));
		}
	}

	public static void AddEntry(string value, string text)
	{
		if (value.ToLower() == "rdyboost" && text == "4")
		{
			BackEndService.List5.Add("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{71a27cdd-812a-11d0-bec7-08002be2092f}\" /v \"LowerFilters\" /t REG_MULTI_SZ /d \"fvevol\\0iorate\" /f");
		}
		if (value.ToLower() == "rdyboost" && text != "4")
		{
			BackEndService.List5.Add("reg add \"HKLM\\SYSTEM\\CurrentControlSet\\Control\\Class\\{71a27cdd-812a-11d0-bec7-08002be2092f}\" /v \"LowerFilters\" /t REG_MULTI_SZ /d \"fvevol\\0iorate\\0rdyboost\" /f");
		}
		if (value.ToLower() == "keyiso" && text == "4")
		{
			BackEndService.List5.Add("net accounts /maxpwage:unlimited");
		}
		if (value.ToLower() == "sppsvc" && text == "4")
		{
			TaskManagerService.RunActionString("Microsoft\\Windows\\SoftwareProtectionPlatform\\SvcRestartTask");
			TaskManagerService.RunActionString("Microsoft\\Windows\\SoftwareProtectionPlatform\\SvcRestartTaskLogon");
			TaskManagerService.RunActionString("Microsoft\\Windows\\SoftwareProtectionPlatform\\SvcRestartTaskNetwork");
		}
		if (value.ToLower() == "sppsvc" && text != "4")
		{
			TaskManagerService.RunAction("Microsoft\\Windows\\SoftwareProtectionPlatform\\SvcRestartTask");
			TaskManagerService.RunAction("Microsoft\\Windows\\SoftwareProtectionPlatform\\SvcRestartTaskLogon");
			TaskManagerService.RunAction("Microsoft\\Windows\\SoftwareProtectionPlatform\\SvcRestartTaskNetwork");
		}
	}

	internal static bool ValidateString(string value, string text)
	{
		if (text != "4")
		{
			return false;
		}
		if (StoreXServicesManager.IsRedItem18.Services.Any((string value8) => value8.Equals(value, StringComparison.OrdinalIgnoreCase)) && PincodeHelper.DeletePath())
		{
			return true;
		}
		return false;
	}
}
