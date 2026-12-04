using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class PnpUtilsService
{
	private static string _text = string.Empty;

	private static bool _isEnabled = false;

	private static readonly object _syncRoot = new object();

	private static readonly object _syncRoot2 = new object();

	private static readonly object _syncRoot3 = new object();

	private static readonly string _name = DisabledDevicesService.Text18;

	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(10.0);

	private static void EnsureDirectory()
	{
		if (!_isEnabled)
		{
			if (!Directory.Exists(DisabledDevicesService.Text50))
			{
				Directory.CreateDirectory(DisabledDevicesService.Text50);
			}
			if (!Directory.Exists(DisabledDevicesService.Text51))
			{
				Directory.CreateDirectory(DisabledDevicesService.Text51);
			}
			_text = "\"" + Path.Combine(DisabledDevicesService.Text50, "pnputil.exe") + "\"";
			if (!File.Exists(Path.Combine(DisabledDevicesService.Text50, "pnputil.exe")))
			{
				FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text50, "Resources.Embedded.Exes.Pnp", "pnputil.exe", flag4: false);
			}
			if (!File.Exists(Path.Combine(DisabledDevicesService.Text51, "pnputil.exe.mui")))
			{
				FileUtilsService.CleanupResources("BoosterX", DisabledDevicesService.Text51, "Resources.Embedded.Exes.Pnp", "pnputil.exe.mui", flag4: false);
			}
			_isEnabled = true;
		}
	}

	public static List<ManufacturerModel2> GetManufacturerModel2()
	{
		return LaunchProcess("/enum-devices /disconnected", flag: true);
	}

	public static List<ManufacturerModel2> ResolveManufacturerModel2(bool enabled)
	{
		return LaunchProcess("/enum-devices", enabled);
	}

	private static List<ManufacturerModel2> LaunchProcess(string value, bool flag)
	{
		try
		{
			EnsureDirectory();
			using Process process = Process.Start(new ProcessStartInfo
			{
				UseShellExecute = false,
				WindowStyle = ProcessWindowStyle.Hidden,
				CreateNoWindow = true,
				Verb = "runas",
				RedirectStandardOutput = true,
				FileName = "cmd",
				Arguments = "/c chcp 437 & " + _text + " " + value
			});
			string text = process.StandardOutput.ReadToEnd();
			process.WaitForExit();
			return ResolveManufacturerModel2List(ResolveList(text.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None)), flag);
		}
		catch
		{
			return new List<ManufacturerModel2>();
		}
	}

	private static List<List<string>> ResolveList(string[] values)
	{
		List<List<string>> list = new List<List<string>>();
		List<string> list2 = null;
		bool flag = true;
		foreach (string text in values)
		{
			if (flag)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					flag = false;
				}
			}
			else if (string.IsNullOrWhiteSpace(text))
			{
				if (list2 != null)
				{
					list.Add(list2);
					list2 = null;
				}
			}
			else
			{
				if (list2 == null)
				{
					list2 = new List<string>();
				}
				list2.Add(text);
			}
		}
		if (list2 != null)
		{
			list.Add(list2);
		}
		return list;
	}

	private static List<ManufacturerModel2> ResolveManufacturerModel2List(List<List<string>> items, bool flag)
	{
		List<ManufacturerModel2> list = new List<ManufacturerModel2>();
		foreach (List<string> item in items)
		{
			ManufacturerModel2 manufacturerModel = new ManufacturerModel2();
			foreach (string item2 in item)
			{
				int num = item2.IndexOf(':');
				if (num > 0)
				{
					string text = item2.Substring(0, num).Trim();
					string text2 = item2.Substring(num + 1).Trim();
					ApplyManufacturerModel2(manufacturerModel, text, text2);
				}
			}
			if (flag && !string.IsNullOrEmpty(manufacturerModel.Id))
			{
				manufacturerModel.SetFlag(RegistryService2.GetInstance().ReadRegistryValue(manufacturerModel.Id));
				manufacturerModel.SetFlagBoolean(!RegistryService2.GetInstance().ReadRegistryValueString(manufacturerModel.Id));
			}
			list.Add(manufacturerModel);
		}
		return list;
	}

	private static void ApplyManufacturerModel2(ManufacturerModel2 manufacturerModel2, string text, string text2)
	{
		text2 = text2 ?? string.Empty;
		if (text == null)
		{
			return;
		}
		switch (text.Length)
		{
		case 6:
			if (text == "Status")
			{
				manufacturerModel2.Status = text2;
			}
			break;
		case 10:
			switch (text[6])
			{
			case 'N':
				if (text == "Class Name")
				{
					manufacturerModel2.SetText(text2);
				}
				break;
			case 'G':
				if (text == "Class GUID")
				{
					manufacturerModel2.SetTextString(text2);
				}
				break;
			}
			break;
		case 11:
			switch (text[0])
			{
			case 'I':
				if (text == "Instance ID")
				{
					manufacturerModel2.Id = text2;
				}
				break;
			case 'D':
				if (text == "Driver Name")
				{
					manufacturerModel2.DriverName = text2;
				}
				break;
			}
			break;
		case 12:
			if (text == "Problem Code")
			{
				manufacturerModel2.SetText2(text2);
			}
			break;
		case 14:
			if (text == "Problem Status")
			{
				manufacturerModel2.SetText3(text2);
			}
			break;
		case 17:
			if (text == "Manufacturer Name")
			{
				manufacturerModel2.Manufacturer = text2;
			}
			break;
		case 18:
			if (text == "Device Description")
			{
				manufacturerModel2.Name = text2;
			}
			break;
		case 7:
		case 8:
		case 9:
		case 13:
		case 15:
		case 16:
			break;
		}
	}

	public static void RunAction(string value)
	{
		try
		{
			EnsureDirectory();
			ProcessUtilsHelper.LaunchProcess(_text, "/remove-device \"" + value + "\"");
		}
		catch
		{
		}
	}

	public static bool Validate(string value, string text, string text2)
	{
		lock (_syncRoot2)
		{
			if (!Validate4(value))
			{
				return false;
			}
			IReadOnlyList<string> readOnlyList = ResolveString(value);
			bool flag = readOnlyList.Count > 0;
			foreach (string item in readOnlyList)
			{
				DeviceStateResult deviceStateResult = ResolveDeviceStateResult(item, flag: false, flag2: true);
				DeviceStateOutcome? deviceStateOutcome = deviceStateResult?.Outcome;
				bool flag2;
				if (deviceStateOutcome.HasValue)
				{
					DeviceStateOutcome valueOrDefault = deviceStateOutcome.GetValueOrDefault();
					if ((uint)valueOrDefault <= 1u)
					{
						flag2 = true;
						goto IL_0087;
					}
				}
				flag2 = false;
				goto IL_0087;
				IL_0087:
				if (flag2)
				{
					AddEntry(item, text, text2);
				}
				flag &= deviceStateResult?.Applied ?? false;
			}
			return flag;
		}
	}

	public static bool ValidateString(string value, string text)
	{
		lock (_syncRoot2)
		{
			if (!Validate4(value))
			{
				return false;
			}
			IReadOnlyList<string> readOnlyList = ResolveString(value);
			if (readOnlyList.Count == 0)
			{
				return Validate2(value, text);
			}
			bool flag = readOnlyList.Count > 0;
			foreach (string item in readOnlyList)
			{
				flag &= Validate2(item, text);
			}
			return flag;
		}
	}

	private static bool Validate2(string value, string text)
	{
		ClassNameModel classNameModel21 = GetClassNameModel().FirstOrDefault((ClassNameModel classNameModel20) => string.Equals(classNameModel20.Id, value, StringComparison.OrdinalIgnoreCase));
		string value2 = ((!string.IsNullOrWhiteSpace(text)) ? text : classNameModel21?.ClassName);
		if (Matches(value2))
		{
			CleanupResources(value);
		}
		bool flag = !MatchesString(value2) || ConfigureWindowsService();
		bool flag2;
		if (!(flag2 = Validate5(value, flag: true, flag2: false)))
		{
			RunAction2();
			flag2 = Validate5(value, flag: true, flag2: true);
		}
		if (flag2 && Matches(value2) && Validate3(value))
		{
			RunAction2();
		}
		if (flag2 && flag)
		{
			RunActionString(value);
		}
		return flag2 && flag;
	}

	internal static IReadOnlyList<ClassNameModel> GetClassNameModel()
	{
		lock (_syncRoot3)
		{
			return ReadFile().Select(CreateClassNameModel).ToList();
		}
	}

	internal static List<ManufacturerModel2> ResolveManufacturerModel22(IEnumerable<ManufacturerModel2> items, IEnumerable<ClassNameModel> items2)
	{
		List<ManufacturerModel2> list = (items ?? Enumerable.Empty<ManufacturerModel2>()).Where((ManufacturerModel2 manufacturerMo9) => manufacturerMo9 != null).ToList();
		HashSet<string> hashSet = new HashSet<string>(list.Where((ManufacturerModel2 manufacturerMo10) => !string.IsNullOrWhiteSpace(manufacturerMo10.Id)).Select((ManufacturerModel2 manufacturerMo11) => manufacturerMo11.Id), StringComparer.OrdinalIgnoreCase);
		foreach (ClassNameModel item in items2 ?? Enumerable.Empty<ClassNameModel>())
		{
			if (Validate4(item?.Id) && hashSet.Add(item.Id))
			{
				ManufacturerModel2 manufacturerModel = new ManufacturerModel2();
				manufacturerModel.Id = item.Id;
				manufacturerModel.Name = item.Name ?? string.Empty;
				manufacturerModel.SetText(item.ClassName ?? string.Empty);
				manufacturerModel.Status = "Disabled";
				list.Add(manufacturerModel);
			}
		}
		return list;
	}

	internal static bool Validate3(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			if (!value.StartsWith("USB\\", StringComparison.OrdinalIgnoreCase) && !value.StartsWith("PCI\\", StringComparison.OrdinalIgnoreCase))
			{
				return value.StartsWith("ACPI\\", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static bool Validate4(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.IndexOf('"') < 0 && value.IndexOf('\r') < 0)
		{
			return value.IndexOf('\n') < 0;
		}
		return false;
	}

	private static bool Matches(string value)
	{
		return string.Equals(value, "Bluetooth", StringComparison.OrdinalIgnoreCase);
	}

	private static bool MatchesString(string value)
	{
		if (!string.Equals(value, "PrintQueue", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(value, "Printer", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static string FormatText(string value)
	{
		if (!Validate4(value))
		{
			return null;
		}
		return CoreUtility12.List.FirstOrDefault((string value18) => !string.IsNullOrWhiteSpace(value18) && (string.Equals(value18, value, StringComparison.OrdinalIgnoreCase) || (value.Length > value18.Length && value[value18.Length] == '\\' && value.StartsWith(value18, StringComparison.OrdinalIgnoreCase))));
	}

	private static bool Validate5(string value, bool flag, bool flag2)
	{
		return ResolveDeviceStateResult(value, flag, flag2)?.Applied ?? false;
	}

	private static DeviceStateResult ResolveDeviceStateResult(string value, bool flag, bool flag2)
	{
		try
		{
			DeviceStateResult deviceStateResult = DeviceStateManager.ChangeState(value, flag);
			if (deviceStateResult.Applied)
			{
				ReadOnlyListHelper.RunAction();
			}
			else if (flag2)
			{
				AppLogger.Warn($"[PnpUtils] Device state not applied; id={value}; enable={flag}; " + $"outcome={deviceStateResult.Outcome}; CONFIGRET=0x{deviceStateResult.OperationCode:X}; " + $"status_result=0x{deviceStateResult.StatusCode:X}; status=0x{deviceStateResult.Status:X}; problem={deviceStateResult.ProblemCode}");
			}
			return deviceStateResult;
		}
		catch (Exception exception)
		{
			AppLogger.Error($"[PnpUtils] Failed to change device state; id={value}; enable={flag}", exception);
			return null;
		}
	}

	private static IReadOnlyList<string> ResolveString(string value)
	{
		try
		{
			IReadOnlyList<string> readOnlyList = DeviceStateManager.ResolveInstanceIds(value);
			if (readOnlyList.Count == 0)
			{
				AppLogger.Warn("[PnpUtils] No present device matches exact instance or hardware ID: " + value);
			}
			return readOnlyList;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PnpUtils] Failed to resolve device: " + value, exception);
			return Array.Empty<string>();
		}
	}

	private static bool LaunchProcessString(string value, string text, out string text2)
	{
		text2 = string.Empty;
		try
		{
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = value,
				Arguments = text,
				UseShellExecute = false,
				CreateNoWindow = true,
				WindowStyle = ProcessWindowStyle.Hidden,
				RedirectStandardOutput = true,
				RedirectStandardError = true
			});
			if (process == null)
			{
				text2 = "process did not start";
				return false;
			}
			Task<string> task = process.StandardOutput.ReadToEndAsync();
			Task<string> task2 = process.StandardError.ReadToEndAsync();
			process.WaitForExit();
			Task.WaitAll(task, task2);
			text2 = string.Join(" ", task.Result, task2.Result).Trim();
			return process.ExitCode == 0;
		}
		catch (Exception ex)
		{
			text2 = ex.Message;
			AppLogger.Error("[PnpUtils] Failed to run " + Path.GetFileName(value), ex);
			return false;
		}
	}

	private static string SetOutput(string value)
	{
		string text = (value ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text.Length > 1000)
		{
			return text.Substring(0, 1000);
		}
		return text;
	}

	private static void RunAction2()
	{
		if (!LaunchProcessString(ProcessUtilsHelper.FormatText("pnputil.exe"), "/scan-devices", out var text))
		{
			AppLogger.Warn("[PnpUtils] Device scan failed; output=" + SetOutput(text));
		}
	}

	private static void CleanupResources(string value)
	{
		bool flag = false;
		foreach (ClassNameModel item in GetClassNameModel().Where((ClassNameModel classNameModel6) => Matches(classNameModel6.ClassName) && Validate3(classNameModel6.Id) && !string.Equals(classNameModel6.Id, value, StringComparison.OrdinalIgnoreCase)))
		{
			if (Validate5(item.Id, flag: true, flag2: true))
			{
				RunActionString(item.Id);
				flag = true;
			}
		}
		if (flag)
		{
			RunAction2();
		}
	}

	private static bool ConfigureWindowsService()
	{
		if (!LaunchProcessString(ProcessUtilsHelper.FormatText("sc.exe"), "config Spooler start= auto", out var text))
		{
			AppLogger.Error("[PnpUtils] Failed to set Spooler startup type; output=" + SetOutput(text));
			return false;
		}
		try
		{
			ServiceController serviceController = new ServiceController("Spooler");
			try
			{
				serviceController.Refresh();
				if (serviceController.Status == ServiceControllerStatus.Running)
				{
					return true;
				}
				if (serviceController.Status == ServiceControllerStatus.StartPending)
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Running, _duration);
					return true;
				}
				if (serviceController.Status == ServiceControllerStatus.StopPending)
				{
					serviceController.WaitForStatus(ServiceControllerStatus.Stopped, _duration);
					serviceController.Refresh();
				}
				serviceController.Start();
				serviceController.WaitForStatus(ServiceControllerStatus.Running, _duration);
				return true;
			}
			finally
			{
				((IDisposable)serviceController).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PnpUtils] Failed to start Spooler", exception);
			return false;
		}
	}

	private static void AddEntry(string value, string text, string text2)
	{
		lock (_syncRoot3)
		{
			try
			{
				List<ClassNameModel> list = ReadFile();
				ClassNameModel classNameModel3 = list.FirstOrDefault((ClassNameModel classNameModel2) => string.Equals(classNameModel2.Id, value, StringComparison.OrdinalIgnoreCase));
				if (classNameModel3 == null)
				{
					list.Add(new ClassNameModel
					{
						Id = value,
						Name = text,
						ClassName = text2
					});
				}
				else
				{
					classNameModel3.Name = (string.IsNullOrWhiteSpace(text) ? classNameModel3.Name : text);
					classNameModel3.ClassName = (string.IsNullOrWhiteSpace(text2) ? classNameModel3.ClassName : text2);
				}
				WriteFile(list);
			}
			catch (Exception exception)
			{
				AppLogger.Error("[PnpUtils] Failed to remember disabled device " + value, exception);
			}
		}
	}

	private static void RunActionString(string value)
	{
		lock (_syncRoot3)
		{
			try
			{
				List<ClassNameModel> list = ReadFile();
				if (list.RemoveAll((ClassNameModel classNameModel4) => string.Equals(classNameModel4.Id, value, StringComparison.OrdinalIgnoreCase)) > 0)
				{
					WriteFile(list);
				}
			}
			catch (Exception exception)
			{
				AppLogger.Error("[PnpUtils] Failed to forget restored device " + value, exception);
			}
		}
	}

	private static List<ClassNameModel> ReadFile()
	{
		if (!File.Exists(_name))
		{
			return new List<ClassNameModel>();
		}
		try
		{
			return (JsonConvert.DeserializeObject<List<ClassNameModel>>(File.ReadAllText(_name, Encoding.UTF8)) ?? new List<ClassNameModel>()).Where((ClassNameModel classNameModel12) => Validate4(classNameModel12?.Id)).GroupBy((ClassNameModel classNameModel13) => classNameModel13.Id, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, ClassNameModel> grouping14) => grouping14.First())
				.ToList();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[PnpUtils] Failed to load disabled devices", exception);
			return new List<ClassNameModel>();
		}
	}

	private static void WriteFile(List<ClassNameModel> items)
	{
		Directory.CreateDirectory(DisabledDevicesService.Text17);
		File.WriteAllText(_name, JsonConvert.FormatText13(items, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
	}

	private static ClassNameModel CreateClassNameModel(ClassNameModel classNameModel)
	{
		return new ClassNameModel
		{
			Id = classNameModel.Id,
			Name = classNameModel.Name,
			ClassName = classNameModel.ClassName
		};
	}

	public static bool Validate6(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		try
		{
			return DeviceStateManager.IsEnabled(value);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PnpUtils] Failed to read device state: " + value, exception);
			return false;
		}
	}

	public static void CleanupResourcesString(string value)
	{
		lock (_syncRoot)
		{
			if (Validate6(value))
			{
				return;
			}
			try
			{
				ProcessUtilsHelper.LaunchProcess6("sc config SstpSvc start= demand");
				ProcessUtilsHelper.LaunchProcess6("sc start SstpSvc");
				ProcessUtilsHelper.LaunchProcess6("sc config RasMan start= demand");
				ProcessUtilsHelper.LaunchProcess6("sc start RasMan");
				Thread.Sleep(500);
				IEnumerable<ManufacturerModel2> enumerable = MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled: false).List.Where((ManufacturerModel2 manufacturerMo15) => manufacturerMo15.Name.StartsWith("WAN Miniport"));
				int num = 0;
				while (enumerable.Any((ManufacturerModel2 manufacturerMo16) => !Validate6(manufacturerMo16.Id)))
				{
					foreach (ManufacturerModel2 item in enumerable)
					{
						ValidateString(item.Id, null);
					}
					Thread.Sleep(1000);
					if (num++ > 20)
					{
						break;
					}
				}
			}
			catch
			{
			}
		}
	}
}
