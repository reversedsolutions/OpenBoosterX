using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text.RegularExpressions;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class SvchostService
{
	private static List<ServiceController> _list;

	public static List<TypeDto2> ConfigureWindowsService()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		ServiceController[] services = ServiceController.GetServices();
		ServiceController[] devices = ServiceController.GetDevices();
		ServiceController[] array = services;
		foreach (ServiceController serviceController in array)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.Service,
				Name = serviceController.ServiceName,
				State = ConfigureWindowsServiceServiceController(serviceController)
			});
		}
		array = devices;
		foreach (ServiceController serviceController2 in array)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.Service,
				Name = serviceController2.ServiceName,
				State = ConfigureWindowsServiceServiceController(serviceController2)
			});
		}
		return list;
	}

	public static List<TypeDto2> ConfigureWindowsService2()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		ServiceController[] services = ServiceController.GetServices();
		ServiceController[] devices = ServiceController.GetDevices();
		ServiceController[] array = services;
		foreach (ServiceController serviceController in array)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.Service,
				Name = MatchPattern(serviceController.ServiceName),
				State = ConfigureWindowsServiceServiceController(serviceController)
			});
		}
		array = devices;
		foreach (ServiceController serviceController2 in array)
		{
			list.Add(new TypeDto2
			{
				Type = AutorunsMode.Service,
				Name = serviceController2.ServiceName,
				State = ConfigureWindowsServiceServiceController(serviceController2)
			});
		}
		return list;
	}

	public static string MatchPattern(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		string pattern = "_[0-9a-fA-F]{5,6}$";
		if (Regex.IsMatch(value, pattern))
		{
			return Regex.Replace(value, pattern, string.Empty);
		}
		return value;
	}

	public static List<ServiceController> ConfigureWindowsService3()
	{
		List<ServiceController> list = ServiceController.GetServices().ToList();
		list.AddRange(ServiceController.GetDevices());
		return list;
	}

	private static string ConfigureWindowsServiceServiceController(ServiceController serviceController)
	{
		try
		{
			return serviceController.StartType switch
			{
				ServiceStartMode.Boot => "0", 
				ServiceStartMode.System => "1", 
				ServiceStartMode.Automatic => "2", 
				ServiceStartMode.Manual => "3", 
				ServiceStartMode.Disabled => "4", 
				_ => "0", 
			};
		}
		catch
		{
			return "Unknown";
		}
	}

	public static void ConfigureWindowsServiceString(string value)
	{
		if (_list == null)
		{
			_list = ServiceController.GetServices().ToList();
			_list.AddRange(ServiceController.GetDevices().ToList());
		}
		ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"Start\" /t REG_DWORD /d \"4\" /f", flag: false);
		ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"LaunchProtected\" /t REG_DWORD /d \"4\" /f", flag: false);
		ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"ErrorControl\" /t REG_DWORD /d \"0\" /f", flag: false);
		ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"DelayedAutoStart\" /t REG_DWORD /d \"0\" /f", flag: false);
		string text2 = WindowsServiceHelper.FormatText5(_list);
		if (_list.Any((ServiceController serviceControl11) => serviceControl11.ServiceName == value + "_" + text2))
		{
			ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"Start\" /t REG_DWORD /d \"4\" /f", flag: false);
			ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"LaunchProtected\" /t REG_DWORD /d \"4\" /f", flag: false);
			ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"ErrorControl\" /t REG_DWORD /d \"0\" /f", flag: false);
			ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"DelayedAutoStart\" /t REG_DWORD /d \"0\" /f", flag: false);
		}
	}

	public static void ConfigureWindowsService4(string value, string text)
	{
		if (_list == null)
		{
			_list = ServiceController.GetServices().ToList();
			_list.AddRange(ServiceController.GetDevices().ToList());
		}
		ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"Start\" /t REG_DWORD /d \"" + text + "\" /f", flag: false);
		ProcessHelper3.FormatText("cmd /c reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"LaunchProtected\" /f", flag: false);
		ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"ErrorControl\" /t REG_DWORD /d \"1\" /f", flag: false);
		ProcessHelper3.FormatText("cmd /c reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "\" /v \"DelayedAutoStart\" /f", flag: false);
		string text2 = WindowsServiceHelper.FormatText5(_list);
		if (_list.Any((ServiceController serviceControl9) => serviceControl9.ServiceName == value + "_" + text2))
		{
			ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"Start\" /t REG_DWORD /d \"" + text + "\" /f", flag: false);
			ProcessHelper3.FormatText("cmd /c reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"LaunchProtected\" /f", flag: false);
			ProcessHelper3.FormatText("cmd /c reg.exe add \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"ErrorControl\" /t REG_DWORD /d \"1\" /f", flag: false);
			ProcessHelper3.FormatText("cmd /c reg.exe delete \"HKLM\\SYSTEM\\CurrentControlSet\\Services\\" + value + "_" + text2 + "\" /v \"DelayedAutoStart\" /f", flag: false);
		}
	}

	public static void ConfigureWindowsService5(string value)
	{
		if (_list == null)
		{
			_list = ServiceController.GetServices().ToList();
			_list.AddRange(ServiceController.GetDevices().ToList());
		}
		ProcessUtilsHelper.LaunchProcess3("sc start " + value);
		ProcessHelper3.FormatText("cmd /c sc start " + value, flag: false);
		string text2 = WindowsServiceHelper.FormatText5(_list);
		if (_list.Any((ServiceController serviceControl4) => serviceControl4.ServiceName == value + "_" + text2))
		{
			ProcessUtilsHelper.LaunchProcess3("sc start " + value + "_" + text2);
			ProcessHelper3.FormatText("cmd /c sc start " + value + "_" + text2, flag: false);
		}
	}

	public static bool CreateBoolean(string value)
	{
		return ConfigureWindowsService().Any((TypeDto2 typeDto213) => typeDto213.Name.Equals(value, StringComparison.InvariantCultureIgnoreCase));
	}

	public static bool CreateBooleanString(string value)
	{
		return ConfigureWindowsService().First((TypeDto2 typeDto22) => typeDto22.Name.Equals(value, StringComparison.InvariantCultureIgnoreCase)).State == "4";
	}

	public static bool ConfigureWindowsService6(string value)
	{
		return ServiceController.GetServices().ToList().First((ServiceController serviceControl17) => serviceControl17.ServiceName.Equals(value, StringComparison.InvariantCultureIgnoreCase))
			.Status == ServiceControllerStatus.Running;
	}

	internal static ServiceControllerStatus ConfigureWindowsService7(string value)
	{
		return ConfigureWindowsService3().First((ServiceController serviceControl15) => serviceControl15.ServiceName.Equals(value, StringComparison.InvariantCultureIgnoreCase)).Status;
	}

	public static List<CoreController15> ConfigureWindowsService8()
	{
		HashSet<string> hashSet = new HashSet<string>(CoreItem4.GetString(), StringComparer.OrdinalIgnoreCase);
		List<CoreController15> list = new List<CoreController15>();
		foreach (ServiceController item2 in ConfigureWindowsService3().Where((ServiceController serviceControl7) => serviceControl7.Status == ServiceControllerStatus.Running))
		{
			if (!hashSet.Contains(item2.ServiceName))
			{
				continue;
			}
			bool flag = (item2.ServiceType & (ServiceType.Adapter | ServiceType.FileSystemDriver | ServiceType.KernelDriver | ServiceType.RecognizerDriver)) != 0;
			string text = NormalizeText(ReadRegistryValue(item2.ServiceName));
			(FileVersionInfo, string, long)? tuple = ResolveValueTuple(text);
			CoreController15 coreController = new CoreController15();
			coreController.SetText(item2.DisplayName ?? item2.ServiceName);
			object obj;
			if (tuple.HasValue)
			{
				obj = tuple.GetValueOrDefault().Item1.CompanyName;
				if (obj != null)
				{
					goto IL_00cf;
				}
			}
			obj = "Unknown";
			goto IL_00cf;
			IL_00cf:
			coreController.SetTextString((string)obj);
			coreController.SetText2(flag ? "Driver" : "Service");
			object obj2;
			if (tuple.HasValue)
			{
				obj2 = tuple.GetValueOrDefault().Item2;
				if (obj2 != null)
				{
					goto IL_0116;
				}
			}
			obj2 = Path.GetFileName(text) ?? "-";
			goto IL_0116;
			IL_0116:
			coreController.SetText3((string)obj2);
			object text2;
			if (tuple.HasValue)
			{
				long item = tuple.GetValueOrDefault().Item3;
				text2 = FormatText(item);
			}
			else
			{
				text2 = "-";
			}
			coreController.SetText4((string)text2);
			list.Add(coreController);
		}
		return list;
	}

	private static string ReadRegistryValue(string value)
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value);
		string text;
		if (registryKey != null)
		{
			object value2 = registryKey.GetValue("ImagePath");
			if (value2 != null)
			{
				text = value2.ToString();
				if (text != null)
				{
					goto IL_003c;
				}
			}
		}
		text = string.Empty;
		goto IL_003c;
		IL_003c:
		string text2 = text;
		if (text2.ToLower().Contains("svchost.exe"))
		{
			using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\" + value + "\\Parameters"))
			{
				string text3;
				if (registryKey2 != null)
				{
					object value3 = registryKey2.GetValue("ServiceDll");
					if (value3 != null)
					{
						text3 = value3.ToString();
						if (text3 != null)
						{
							goto IL_0090;
						}
					}
				}
				text3 = string.Empty;
				goto IL_0090;
				IL_0090:
				return text3;
			}
		}
		return text2;
	}

	private static string NormalizeText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return Environment.ExpandEnvironmentVariables(Regex.Replace(value.Trim(), "^\"|\"$", string.Empty));
		}
		return string.Empty;
	}

	private static (FileVersionInfo, string, long)? ResolveValueTuple(string value)
	{
		try
		{
			if (!File.Exists(value))
			{
				return null;
			}
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(value);
			FileInfo fileInfo = new FileInfo(value);
			return (versionInfo, fileInfo.Name, fileInfo.Length);
		}
		catch
		{
			return null;
		}
	}

	private static string FormatText(long value)
	{
		if (value < 1048576L)
		{
			if (value >= 1024L)
			{
				return $"{(double)value / 1024.0:F1} KB";
			}
			return $"{value} B";
		}
		if (value >= 1073741824L)
		{
			return $"{(double)value / 1073741824.0:F1} GB";
		}
		return $"{(double)value / 1048576.0:F1} MB";
	}
}
