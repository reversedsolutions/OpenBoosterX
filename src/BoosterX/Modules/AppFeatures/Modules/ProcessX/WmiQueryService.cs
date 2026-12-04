using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Threading;
using System.Windows;
using BoosterX.Core;
using BoosterX.UI;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class WmiQueryService
{
	private readonly ProcessXRegistryStorageService __value = AppSettings.ProcessX;

	public bool Validate(string value)
	{
		RunAction6();
		ExeNameModel exeNameModel = ResolveExeNameModel(value);
		if (exeNameModel == null || !exeNameModel.Enabled)
		{
			return false;
		}
		ApplyExeNameModel(exeNameModel);
		if (!Validate3())
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(exeNameModel.PowerPlanOnStart))
		{
			RunAction5(exeNameModel.PowerPlanOnStart);
		}
		if (exeNameModel.ClearRamCache)
		{
			SystemManagerService8.CleanupResources();
		}
		List<ExeNameDto> exeNameDto = exeNameModel.GetExeNameDto2();
		if (exeNameDto != null && exeNameDto.Any(Matches))
		{
			IEnumerable<ExeNameDto> exeNameDto2 = exeNameModel.GetExeNameDto();
			foreach (ExeNameDto item in exeNameDto2 ?? Enumerable.Empty<ExeNameDto>())
			{
				WriteRegistryValue(exeNameModel.GetText(), item);
			}
		}
		CleanupResources(exeNameModel.GetExeNameDto(), flag: false, string.Empty);
		return true;
	}

	public bool ValidateString(string value)
	{
		RunAction6();
		ExeNameModel exeNameModel = ResolveExeNameModel(value);
		if (exeNameModel == null || !exeNameModel.Enabled)
		{
			return false;
		}
		if (!Validate3())
		{
			return false;
		}
		if (!string.IsNullOrWhiteSpace(exeNameModel.PowerPlanOnExit))
		{
			RunAction5(exeNameModel.PowerPlanOnExit);
		}
		bool flag = exeNameModel.GetExeNameDto2()?.Any(Matches) ?? false;
		CleanupResources(exeNameModel.GetExeNameDto2(), flag, exeNameModel.GetText());
		return true;
	}

	private void CleanupResources(IEnumerable<ExeNameDto> items, bool flag, string text2)
	{
		if (items == null)
		{
			return;
		}
		foreach (ExeNameDto item in items)
		{
			if (item == null || string.IsNullOrWhiteSpace(item.ExeName))
			{
				continue;
			}
			string value = FormatTextString(item.ExeName);
			if (Matches(item))
			{
				ReadRegistryValue(text2, item);
				continue;
			}
			if (item.StartProcess)
			{
				LaunchProcess(item);
			}
			if (item.CloseProcess || MatchesExeNameDto(item, RestoreDefaultsMode.CloseProcess))
			{
				ApplyExeNameDto(item, Math.Max(0, item.TimeoutSeconds));
			}
			if (string.Equals(item.ActionKind, RestoreDefaultsMode.SuspendProcess.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				CleanupResourcesString(value);
			}
			if (string.Equals(item.ActionKind, RestoreDefaultsMode.ResumeProcess.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				CleanupResources2(value);
			}
			if (item.EfficiencyMode)
			{
				RunAction(value);
			}
			if (item.ChangePriority)
			{
				RunAction2(value, item.CpuPriority, item.IoPriority, item.PagePriority);
			}
			if (item.ChangeAffinity)
			{
				ulong? num = ResolveUInt64(item);
				if (num.HasValue)
				{
					RunAction3(value, num.Value);
				}
			}
		}
	}

	private static bool Matches(ExeNameDto exeNameDto)
	{
		return string.Equals(exeNameDto?.ActionKind, RestoreDefaultsMode.RestoreDefaults.ToString(), StringComparison.OrdinalIgnoreCase);
	}

	private static void LaunchProcess(ExeNameDto exeNameDto)
	{
		try
		{
			string text = (string.IsNullOrWhiteSpace(exeNameDto.ProcessPath) ? exeNameDto.ExeName : exeNameDto.ProcessPath);
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (exeNameDto.TimeoutSeconds > 0)
				{
					Thread.Sleep(Math.Min(exeNameDto.TimeoutSeconds, 60) * 1000);
				}
				string text2 = text.Replace("'", "''");
				string text3 = exeNameDto.StartArguments ?? string.Empty;
				string text4 = text3.Replace("'", "''");
				string text5 = (string.IsNullOrWhiteSpace(text4) ? string.Empty : (" -ArgumentList '" + text4 + "'"));
				string text6 = (exeNameDto.StartMinimized ? " -WindowStyle Minimized" : string.Empty);
				if (string.IsNullOrWhiteSpace(ProcessHelper3.FormatTextString("powershell -Command \"Start-Process -FilePath '" + text2 + "'" + text5 + text6 + "\"", flag: false)))
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = text,
						Arguments = text3,
						UseShellExecute = true
					});
				}
			}
		}
		catch
		{
		}
	}

	private static void ApplyExeNameDto(ExeNameDto exeNameDto, int count)
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName(FormatText3(exeNameDto.ExeName));
			foreach (Process process in processesByName)
			{
				try
				{
					if (count > 0)
					{
						process.CloseMainWindow();
						if (!process.WaitForExit(count * 1000))
						{
							process.Kill();
							ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM " + process.ProcessName + " && exit");
						}
					}
					else
					{
						process.Kill();
						ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM " + process.ProcessName + " && exit");
					}
				}
				catch
				{
					AppLogger.Error("Failed to close process in ProcessXAutomation (per process).");
				}
			}
		}
		catch
		{
			AppLogger.Error("Failed to close process in ProcessXAutomation.");
		}
	}

	private static void CleanupResourcesString(string value)
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName(FormatText3(value));
			for (int i = 0; i < processesByName.Length; i++)
			{
				foreach (ProcessThread thread in processesByName[i].Threads)
				{
					IntPtr intPtr = IntPtr.Zero;
					try
					{
						intPtr = PManagerX.OpenThread(PManagerX.ThreadAccess.SUSPEND_RESUME, bInheritHandle: false, (uint)thread.Id);
						if (intPtr != IntPtr.Zero)
						{
							PManagerX.SuspendThread(intPtr);
						}
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							PManagerX.CloseHandle(intPtr);
						}
					}
				}
			}
		}
		catch
		{
			AppLogger.Error("Failed to resume process in ProcessXAutomation.");
		}
	}

	private static void CleanupResources2(string value)
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName(FormatText3(value));
			for (int i = 0; i < processesByName.Length; i++)
			{
				foreach (ProcessThread thread in processesByName[i].Threads)
				{
					IntPtr intPtr = IntPtr.Zero;
					try
					{
						intPtr = PManagerX.OpenThread(PManagerX.ThreadAccess.SUSPEND_RESUME, bInheritHandle: false, (uint)thread.Id);
						if (!(intPtr == IntPtr.Zero))
						{
							int num;
							do
							{
								num = PManagerX.ResumeThread(intPtr);
							}
							while (num > 0);
						}
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							PManagerX.CloseHandle(intPtr);
						}
					}
				}
			}
		}
		catch
		{
			AppLogger.Error("Failed to enable efficiency mode in ProcessXAutomation.");
		}
	}

	private static void RunAction(string value)
	{
		try
		{
			EfficiencyModeHelper.TryEnableForExe(value);
		}
		catch
		{
		}
	}

	private static void RunActionString(string value)
	{
		try
		{
			EfficiencyModeHelper.TryDisableForExe(value);
		}
		catch
		{
		}
	}

	private static void RunAction2(string value, string text, string text2, string text3)
	{
		try
		{
			string text4 = FormatText3(value);
			if (!string.IsNullOrWhiteSpace(text4))
			{
				if (TryGetValue(text, out var count))
				{
					PriorityManager.TrySetCpuPriority(text4, (int)count);
				}
				if (TryGetValueString(text2, out var count2))
				{
					PriorityManager.TrySetIoPriority(text4, count2);
				}
				if (TryGetValue2(text3, out var count3))
				{
					PriorityManager.TrySetPagePriority(text4, count3);
				}
			}
		}
		catch
		{
			AppLogger.Error("Failed to start process in ProcessXAutomation.");
		}
	}

	private static bool TryGetValue(string value, out uint count)
	{
		count = 0u;
		string text = value?.Trim();
		if (text != null)
		{
			int length = text.Length;
			if (length == 0)
			{
				goto IL_007b;
			}
			if (length == 1)
			{
				switch (text[0])
				{
				case '1':
					count = 64u;
					return true;
				case '3':
					count = 128u;
					return true;
				case '4':
					count = 256u;
					return true;
				case '5':
					count = 16384u;
					return true;
				case '6':
					count = 32768u;
					return true;
				case '2':
					goto IL_007b;
				}
			}
		}
		if (text != null)
		{
			return false;
		}
		goto IL_007b;
		IL_007b:
		count = 32u;
		return true;
	}

	private static bool TryGetValueString(string value, out int count)
	{
		count = 2;
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		if (int.TryParse(value, out var result) && result >= 0 && result <= 4)
		{
			count = result;
			return true;
		}
		return false;
	}

	private static bool TryGetValue2(string value, out int count)
	{
		count = 5;
		if (string.IsNullOrWhiteSpace(value))
		{
			return true;
		}
		if (!int.TryParse(value, out var result))
		{
			return false;
		}
		switch (result)
		{
		default:
			return false;
		case 0:
			count = 1;
			return true;
		case 1:
			count = 2;
			return true;
		case 2:
			count = 2;
			return true;
		case 3:
			count = 3;
			return true;
		case 4:
			count = 4;
			return true;
		case 5:
			count = 5;
			return true;
		}
	}

	private static (string, string, string) ResolveValueTuple(string value)
	{
		try
		{
			string text = FormatText3(value);
			if (string.IsNullOrWhiteSpace(text))
			{
				return (string.Empty, string.Empty, string.Empty);
			}
			Process process = ByteHelper.Compute2(Process.GetProcessesByName(text));
			if (process == null)
			{
				return (string.Empty, string.Empty, string.Empty);
			}
			return (FormatText(process.PriorityClass), FormatTextIntPtr(process.Handle), FormatText2(process.Handle));
		}
		catch
		{
			return (string.Empty, string.Empty, string.Empty);
		}
	}

	private static string FormatText(ProcessPriorityClass processPriorityClass)
	{
		return processPriorityClass switch
		{
			ProcessPriorityClass.High => "3", 
			ProcessPriorityClass.Idle => "1", 
			ProcessPriorityClass.Normal => "2", 
			ProcessPriorityClass.AboveNormal => "6", 
			ProcessPriorityClass.BelowNormal => "5", 
			ProcessPriorityClass.RealTime => "4", 
			_ => string.Empty, 
		};
	}

	private static string FormatTextIntPtr(IntPtr handle)
	{
		try
		{
			if (PManagerX.NtQueryInformationProcess(handle, 33, out int processInformation, 4, out int _) == 0 && processInformation >= 0 && processInformation <= 4)
			{
				return processInformation.ToString();
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private static string FormatText2(IntPtr handle)
	{
		try
		{
			if (PManagerX.NtQueryInformationProcess(handle, 39, out uint processInformation, 4, out int returnLength) == 0 && processInformation >= 1 && processInformation <= 5)
			{
				returnLength = (int)processInformation;
				return returnLength.ToString();
			}
		}
		catch
		{
		}
		return string.Empty;
	}

	private void WriteRegistryValue(string value, ExeNameDto exeNameDto)
	{
		string value2 = exeNameDto?.ExeName;
		if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(value2))
		{
			return;
		}
		value2 = FormatTextString(value2);
		try
		{
			(string, string, string) tuple = ResolveValueTuple(value2);
			ulong? num = ResolveUInt64String(value2);
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\BoosterX\\ProcessX\\" + value + "\\Snapshots\\" + value2, writable: true);
			if (registryKey != null)
			{
				registryKey.SetValue("CpuPriority", tuple.Item1 ?? string.Empty, RegistryValueKind.String);
				registryKey.SetValue("IoPriority", tuple.Item2 ?? string.Empty, RegistryValueKind.String);
				registryKey.SetValue("PagePriority", tuple.Item3 ?? string.Empty, RegistryValueKind.String);
				registryKey.SetValue("AffinityMask", num.HasValue ? num.Value.ToString("X") : string.Empty, RegistryValueKind.String);
				registryKey.SetValue("ActionKind", exeNameDto.ActionKind, RegistryValueKind.String);
			}
		}
		catch
		{
		}
	}

	private void ReadRegistryValue(string value, ExeNameDto exeNameDto)
	{
		string value2 = exeNameDto?.ExeName;
		if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(value2))
		{
			return;
		}
		value2 = FormatTextString(value2);
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\BoosterX\\ProcessX\\" + value + "\\Snapshots\\" + value2, writable: false);
			if (registryKey == null)
			{
				return;
			}
			object value3 = registryKey.GetValue("ActionKind");
			string text;
			if (value3 != null)
			{
				text = value3.ToString();
				if (text != null)
				{
					goto IL_006f;
				}
			}
			text = string.Empty;
			goto IL_006f;
			IL_010b:
			string text2;
			string text3 = (string)text2;
			object value4 = registryKey.GetValue("IoPriority");
			string text4;
			if (value4 != null)
			{
				text4 = value4.ToString();
				if (text4 != null)
				{
					goto IL_012c;
				}
			}
			text4 = string.Empty;
			goto IL_012c;
			IL_014d:
			string text5;
			string text6 = (string)text5;
			object value5 = registryKey.GetValue("AffinityMask");
			string text7;
			if (value5 != null)
			{
				text7 = value5.ToString();
				if (text7 != null)
				{
					goto IL_016f;
				}
			}
			text7 = string.Empty;
			goto IL_016f;
			IL_012c:
			string text8 = text4;
			object value6 = registryKey.GetValue("PagePriority");
			if (value6 != null)
			{
				text5 = value6.ToString();
				if (text5 != null)
				{
					goto IL_014d;
				}
			}
			text5 = string.Empty;
			goto IL_014d;
			IL_006f:
			if (text == "CloseProcess" && !Validate2(value2))
			{
				LaunchProcess(exeNameDto);
			}
			if (text == "StartProcess")
			{
				ApplyExeNameDto(exeNameDto, exeNameDto.TimeoutSeconds);
			}
			if (text == "SuspendProcess")
			{
				CleanupResources2(value2);
			}
			if (text == "ResumeProcess")
			{
				CleanupResourcesString(value2);
			}
			if (text == "EfficiencyMode")
			{
				RunActionString(value2);
			}
			if (!(text == "ChangePriorityAndAffinity"))
			{
				return;
			}
			object value7 = registryKey.GetValue("CpuPriority");
			if (value7 != null)
			{
				text2 = value7.ToString();
				if (text2 != null)
				{
					goto IL_010b;
				}
			}
			text2 = string.Empty;
			goto IL_010b;
			IL_016f:
			RunAction2(value2, text3, text8, text6);
			if (TryGetValue3(text7, out var count))
			{
				RunAction3(value2, count);
			}
		}
		catch
		{
		}
	}

	private static bool MatchesExeNameDto(ExeNameDto exeNameDto, RestoreDefaultsMode restoreDefaultsMode)
	{
		return string.Equals(exeNameDto?.ActionKind, restoreDefaultsMode.ToString(), StringComparison.OrdinalIgnoreCase);
	}

	private static bool TryGetValue3(string value, out ulong count)
	{
		count = 0uL;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (ulong.TryParse(value, out count))
		{
			return true;
		}
		return ulong.TryParse(value.TrimStart('0', 'x', 'X'), NumberStyles.HexNumber, null, out count);
	}

	private static ulong? ResolveUInt64(ExeNameDto exeNameDto)
	{
		if (exeNameDto == null)
		{
			return null;
		}
		if (TryGetValue3(exeNameDto.AffinityMask, out var count) && count != 0L)
		{
			return count;
		}
		return null;
	}

	private static ulong? CreateUInt64(ulong? value)
	{
		if (value.HasValue && value.Value != 0L)
		{
			return value.Value;
		}
		return null;
	}

	private void ApplyExeNameModel(ExeNameModel exeNameModel)
	{
		if (exeNameModel != null)
		{
			ulong? num = CreateUInt64(exeNameModel.GetUInt64());
			if (num.HasValue)
			{
				int count = ((exeNameModel.AffinityDelaySeconds > 0) ? (exeNameModel.AffinityDelaySeconds * 1000) : 2000);
				RunAction4(exeNameModel.ExeName, num.Value, count);
			}
		}
	}

	private static void RunAction3(string value, ulong count)
	{
		RunAction4(value, count, 2000);
	}

	private static void RunAction4(string value, ulong count, int count2)
	{
		try
		{
			string text = FormatText3(value);
			Thread.Sleep(Math.Max(0, count2));
			try
			{
				ProcessUtilsHelper.LaunchProcess3($"powershell -Command \"(Get-Process -Name \"{text}\").ProcessorAffinity = {count}\"");
				ProcessUtilsHelper.LaunchProcess3($"powershell -Command \"(Get-Process -Name \"{value}\").ProcessorAffinity = {count}\"");
			}
			catch
			{
			}
			try
			{
				ProcessHelper3.FormatTextString($"powershell -Command \"(Get-Process -Name \"{text}\").ProcessorAffinity = {count}\"", flag: false);
				ProcessHelper3.FormatTextString($"powershell -Command \"(Get-Process -Name \"{value}\").ProcessorAffinity = {count}\"", flag: false);
			}
			catch
			{
			}
			Process[] processesByName = Process.GetProcessesByName(text);
			foreach (Process process in processesByName)
			{
				try
				{
					process.ProcessorAffinity = (IntPtr)(long)count;
				}
				catch (Exception ex)
				{
					AppLogger.Error("Failed to set affinity in ProcessXAutomation (per process).\n" + ex.Message + ex.Source);
				}
			}
		}
		catch
		{
		}
	}

	private static bool Validate2(string value)
	{
		try
		{
			string text = FormatText3(value);
			if (string.IsNullOrWhiteSpace(text))
			{
				return false;
			}
			return ByteHelper.CreateBoolean2(Process.GetProcessesByName(text));
		}
		catch
		{
			return false;
		}
	}

	private static ulong? ResolveUInt64String(string value)
	{
		try
		{
			return (ulong?)ByteHelper.Compute2(Process.GetProcessesByName(FormatText3(value)))?.ProcessorAffinity.ToInt64();
		}
		catch
		{
			return null;
		}
	}

	private static bool Validate3()
	{
		string lastLaunchID = AppSettings.Stored.GetLastLaunchID();
		if (lastLaunchID.IsNullOrEmptyOrLiteralNull())
		{
			return false;
		}
		long result;
		long num = (long.TryParse(PinCryptoService.Decrypt(lastLaunchID), out result) ? result : 0L);
		if (num == 0L)
		{
			return false;
		}
		DateTime dateTime = new DateTime(num);
		if ((DateTime.UtcNow - dateTime).Days > 31)
		{
			return false;
		}
		return true;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return value + ".exe";
		}
		return value;
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && value.Length > 4)
		{
			return value.Substring(0, value.Length - 4);
		}
		return value;
	}

	private static void RunAction5(string value)
	{
		try
		{
			ProcessUtilsHelper.LaunchProcess3("powercfg /setactive " + value);
		}
		catch
		{
			AppLogger.Error("Failed to set power plan in ProcessXAutomation.");
		}
	}

	private ExeNameModel ResolveExeNameModel(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string value2 = value.Trim('"');
		string text = FormatTextString(value2);
		string text3 = FormatText3(value2);
		string text2 = ((text3.Length > 14) ? text3.Substring(0, 14) : text3);
		return __value.GetExeNameModel().FirstOrDefault((ExeNameModel exeNameModel2) => MatchesString(text, exeNameModel2) || Validate4(text2, exeNameModel2));
	}

	private static bool MatchesString(string value, ExeNameModel exeNameModel)
	{
		if (!string.IsNullOrWhiteSpace(value) && exeNameModel != null)
		{
			if (!string.IsNullOrWhiteSpace(exeNameModel.ExeName) && value.Equals(FormatTextString(exeNameModel.ExeName), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (!string.IsNullOrWhiteSpace(exeNameModel.GetText()) && value.Equals(FormatTextString(exeNameModel.GetText()), StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool Validate4(string value, ExeNameModel exeNameModel)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Length == 14 && exeNameModel != null)
		{
			string value2 = ((!string.IsNullOrWhiteSpace(exeNameModel.GetText())) ? exeNameModel.GetText() : exeNameModel.ExeName);
			if (string.IsNullOrWhiteSpace(value2))
			{
				return false;
			}
			return FormatText3(value2).StartsWith(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static void RunAction6()
	{
		CleanupResources3();
		RunAction7();
	}

	private static void RunAction7()
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("powershell");
			if (processesByName.Count() > 15)
			{
				RunAction8();
			}
			Process.GetProcessesByName("boosterx");
			if (processesByName.Count() > 10)
			{
				RunAction8();
			}
		}
		catch
		{
		}
	}

	private static void RunAction8()
	{
		new ProcessXService2().CleanupResources();
		Application.Current.Shutdown();
	}

	public static void CleanupResources3()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			int num = QueryWmi(process.Id);
			if (num <= 0)
			{
				return;
			}
			using Process process2 = Process.GetProcessById(num);
			string processName = process2.ProcessName;
			string text;
			if (processName != null)
			{
				text = processName.ToLowerInvariant();
				if (text != null)
				{
					goto IL_003a;
				}
			}
			text = string.Empty;
			goto IL_003a;
			IL_003a:
			bool flag = text == "powershell";
			bool flag2 = text == "pwsh";
			if (flag || flag2)
			{
				process2.Kill();
			}
		}
		catch
		{
		}
	}

	private static int QueryWmi(int value)
	{
		string queryString = $"SELECT ParentProcessId FROM Win32_Process WHERE ProcessId = {value}";
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", queryString);
		try
		{
			using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator();
			if (managementObjectEnumerator.MoveNext())
			{
				ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
				try
				{
					return Convert.ToInt32(managementObject["ParentProcessId"]);
				}
				catch
				{
					return 0;
				}
			}
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
		return 0;
	}
}
