using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Management.Automation;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using ElevRightsX;
using PIManagerX;

namespace BoosterX.Core;

internal static class ProcessUtilsHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public Dictionary<int, int> Cache;

		public HashSet<int> _set;
	}

	private static readonly object _syncRoot = new object();

	private static readonly Dictionary<string, string> _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, string> _cache2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, string> _cache3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static bool _isEnabled = false;

	public static string FormatText(string value)
	{
		return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess) ? "Sysnative" : "System32"), value);
	}

	internal static void CleanupResources()
	{
		string text = FormatText("WSReset.exe");
		if (!File.Exists(text))
		{
			throw new FileNotFoundException("WSReset.exe was not found.", text);
		}
		if (!int.TryParse(ProcessHelper3.FormatTextString("\"" + text + "\" -i", flag: false), out var result))
		{
			throw new InvalidOperationException("Failed to start WSReset.exe as the signed-in user.");
		}
		using Process process = Process.GetProcessById(result);
		process.WaitForExit();
		if (process.ExitCode != 0)
		{
			throw new InvalidOperationException($"WSReset.exe failed with exit code {process.ExitCode}.");
		}
	}

	private static string GetText()
	{
		return FormatText("cmd.exe");
	}

	private static string GetText2()
	{
		return FormatText(Path.Combine("WindowsPowerShell", "v1.0", "powershell.exe"));
	}

	public static List<UInt64Manager2> GetUInt64Manager2()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
			"Idle", "System", "Registry", "smss", "csrss", "wininit", "services", "lsass", "winlogon", "svchost",
			"fontdrvhost", "dllhost", "dasHost", "conhost", "audiodg", "WUDFHost", "WmiPrvSE", "sihost", "RuntimeBroker"
		};
		Process[] processes = Process.GetProcesses();
		LocalClosure localClosure = default(LocalClosure);
		localClosure._set = new HashSet<int>(processes.Where((Process process7) => process7.MainWindowHandle != IntPtr.Zero).Select((Process process8) => process8.Id));
		localClosure.Cache = QueryWmi();
		List<UInt64Manager2> list = new List<UInt64Manager2>();
		Process[] array = processes;
		foreach (Process process9 in array)
		{
			if (!hashSet.Contains(process9.ProcessName) && !localClosure._set.Contains(process9.Id) && !ContainsItem(process9.Id, ref localClosure))
			{
				UInt64Manager2 uInt64Manager30 = new UInt64Manager2();
				uInt64Manager30.SetText(process9.ProcessName);
				uInt64Manager30.SetTextString(FormatTextString(() => process9.MainModule?.FileName) ?? "N/A");
				uInt64Manager30.SetText2(FormatTextInt64(Compute(() => process9.WorkingSet64).GetValueOrDefault()));
				uInt64Manager30.SetNullable(Compute(() => PManagerX.GetCpuCycles(process9)));
				UInt64Manager2 item = uInt64Manager30;
				list.Add(item);
			}
		}
		return list.OrderByDescending((UInt64Manager2 uInt64Manager29) => CalculateValue(uInt64Manager29.GetText3())).ToList();
	}

	private static Dictionary<int, int> QueryWmi()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT ProcessId, ParentProcessId FROM Win32_Process");
		try
		{
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				int key = (int)(uint)item["ProcessId"];
				int value = (int)(uint)item["ParentProcessId"];
				dictionary[key] = value;
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)managementObjectSearcher).Dispose();
		}
	}

	private static T? Compute<T>(Func<T> selector) where T : struct
	{
		try
		{
			return selector();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get process property", exception);
			return null;
		}
	}

	private static string FormatTextString(Func<string> selector)
	{
		try
		{
			return selector();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get process string property", exception);
			return "N/A";
		}
	}

	private static string FormatTextInt64(long value)
	{
		if ((double)value < 1024.0)
		{
			return $"{value} B";
		}
		if ((double)value < 1048576.0)
		{
			return $"{(double)value / 1024.0:F1} KB";
		}
		if ((double)value < 1073741824.0)
		{
			return $"{(double)value / 1024.0 / 1024.0:F1} MB";
		}
		return $"{(double)value / 1024.0 / 1024.0 / 1024.0:F1} GB";
	}

	private static long CalculateValue(string value)
	{
		if (!long.TryParse(value.Split(' ')[0], out var result))
		{
			return 0L;
		}
		return result;
	}

	private static long CalculateValueProcess(Process process)
	{
		PerformanceCounter performanceCounter = new PerformanceCounter("Process", "Context Switches/sec", process.ProcessName, readOnly: true);
		try
		{
			performanceCounter.NextValue();
			Thread.Sleep(200);
			return (long)((double)performanceCounter.NextValue() * process.StartTime.Subtract(Process.GetCurrentProcess().StartTime).TotalSeconds);
		}
		finally
		{
			((IDisposable)performanceCounter).Dispose();
		}
	}

	public static bool IsValidProcess(Process process)
	{
		string text = FormatText2(process.ProcessName);
		if (!string.IsNullOrEmpty(text))
		{
			return text.StartsWith("C:\\Program Files\\WindowsApps\\", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static void ApplyProcess(Process process)
	{
		LaunchProcessString(process.ProcessName);
	}

	public static void LaunchProcess(string value, string text)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = value,
				Arguments = text,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			}).WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to start hidden process", exception);
		}
	}

	public static void LaunchProcessString(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = value,
				UseShellExecute = true,
				Arguments = "-silent",
				WindowStyle = ProcessWindowStyle.Minimized
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to start process", exception);
		}
	}

	public static bool Validate(string value)
	{
		string[] array = value.Split('\\');
		if (array.Length < 5)
		{
			return false;
		}
		string[] array2 = array[3].Split('_');
		if (array2.Length < 5)
		{
			return false;
		}
		string text = array2[0];
		string text2 = array2[4];
		string text3 = FormatText5(text);
		if (text3 == null)
		{
			return false;
		}
		LaunchProcess3("explorer.exe shell:appsFolder\\" + text + "_" + text2 + "!" + text3);
		return true;
	}

	public static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		value = value.Trim();
		string text = FormatText5(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			AppLogger.Warn("[ProcessUtils] Failed to resolve UWP AppID for package: " + value);
			return false;
		}
		string value2 = FormatText6(value);
		if (string.IsNullOrWhiteSpace(value2))
		{
			AppLogger.Warn("[ProcessUtils] Failed to resolve UWP PackageFamilyName for package: " + value);
			return false;
		}
		return Validate2(value2, text, value);
	}

	private static bool Validate2(string value, string text, string text2)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			try
			{
				LaunchProcess3("explorer.exe shell:appsFolder\\" + value + "!" + text);
				AppLogger.Info("[ProcessUtils] UWP launch requested for " + text2 + ": " + value + "!" + text);
				return true;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[ProcessUtils] Failed to launch UWP for package " + text2, exception);
				return false;
			}
		}
		return false;
	}

	public static double CalculateValueDirectoryInfo(DirectoryInfo directoryInfo)
	{
		try
		{
			return Math.Round((double)CalculateValue3(directoryInfo) / 1048576.0, 2);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get directory size in MB", exception);
			return 0.0;
		}
	}

	public static double CalculateValueString(string value)
	{
		try
		{
			return Math.Round((double)CreateInt64(value) / 1048576.0, 2);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get directory size in MB from string path", exception);
			return 0.0;
		}
	}

	public static double CalculateValue2(string value)
	{
		try
		{
			return Math.Round((double)CreateInt64(value) / 1073741824.0, 2);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get directory size in GB", exception);
			return 0.0;
		}
	}

	public static long CreateInt64(string value)
	{
		try
		{
			return CalculateValue3(new DirectoryInfo(value));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get directory size", exception);
			return 0L;
		}
	}

	public static long CalculateValue3(DirectoryInfo directoryInfo)
	{
		long num = 0L;
		Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
		stack.Push(directoryInfo);
		while (stack.Count > 0)
		{
			DirectoryInfo directoryInfo2 = stack.Pop();
			FileInfo[] array;
			try
			{
				array = directoryInfo2.GetFiles();
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[ProcessUtils] Failed to get files in directory", exception);
				array = Array.Empty<FileInfo>();
			}
			FileInfo[] array2 = array;
			foreach (FileInfo fileInfo in array2)
			{
				num += fileInfo.Length;
			}
			DirectoryInfo[] array3;
			try
			{
				array3 = directoryInfo2.GetDirectories();
			}
			catch (Exception exception2)
			{
				AppLogger.WarnString("[ProcessUtils] Failed to get subdirectories", exception2);
				array3 = Array.Empty<DirectoryInfo>();
			}
			DirectoryInfo[] array4 = array3;
			foreach (DirectoryInfo item in array4)
			{
				stack.Push(item);
			}
		}
		return num;
	}

	public static string CopyFile(string value)
	{
		try
		{
			string text = FormatText4(value);
			if (!File.Exists(text))
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				text = ByteHelper.Compute2(Directory.GetFiles(value, fileNameWithoutExtension + "*.png", SearchOption.AllDirectories));
				if (string.IsNullOrWhiteSpace(text))
				{
					return string.Empty;
				}
			}
			string text2 = Path.Combine(Path.GetTempPath(), Path.GetFileName(value).Split('_').First() + Path.GetFileName(text));
			if (!File.Exists(text2))
			{
				File.Copy(text, text2, overwrite: true);
			}
			return text2;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get appx icon path", exception);
			return string.Empty;
		}
	}

	public static void LaunchProcess2()
	{
		try
		{
			string path = "explorer.exe";
			Process.Start(new ProcessStartInfo
			{
				FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), path),
				UseShellExecute = true
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to start explorer", exception);
		}
	}

	public static string FormatTextProcess(Process process)
	{
		return FormatText2(process.ProcessName);
	}

	public static string FormatText2(string value)
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName(value);
			if (processesByName.Length == 0)
			{
				return string.Empty;
			}
			return processesByName[0].MainModule.FileName;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to get process path", exception);
			return string.Empty;
		}
	}

	public static void ApplyProcess2(Process process)
	{
		RunActionString(process.ProcessName);
	}

	public static void RunAction()
	{
		if (BackEndService.IsEnabled5)
		{
			RunActionString("SearchApp.exe");
			RunActionString("TextInputHost.exe");
			RunActionString("StartMenuExperienceHost.exe");
			RunActionString("ShellExperienceHost.exe");
			CleanupResourcesString("winlogon");
			RunActionString("dwm.exe");
		}
	}

	public static void RunActionString(string value)
	{
		Process[] processesByName = Process.GetProcessesByName(value);
		foreach (Process process in processesByName)
		{
			try
			{
				process.Kill();
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[ProcessUtils] Failed to kill process in SafeKill", exception);
			}
		}
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			value += ".exe";
		}
		LaunchProcess3("taskkill /F /IM " + value + " && exit");
	}

	public static bool Validate3(string value)
	{
		try
		{
			return Process.GetProcessesByName(value).Length != 0;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to check if process exists", exception);
			return false;
		}
	}

	public static void CleanupResourcesString(string value)
	{
		try
		{
			Process process = ByteHelper.Compute2(Process.GetProcessesByName(value));
			if (process == null)
			{
				return;
			}
			foreach (ProcessThread thread in process.Threads)
			{
				IntPtr intPtr = PManagerX.OpenThread(PManagerX.ThreadAccess.SUSPEND_RESUME, bInheritHandle: false, (uint)thread.Id);
				if (!(intPtr == IntPtr.Zero))
				{
					PManagerX.SuspendThread(intPtr);
					PManagerX.CloseHandle(intPtr);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to suspend process", exception);
		}
	}

	public static void CleanupResources2(string value)
	{
		try
		{
			Process process = ByteHelper.Compute2(Process.GetProcessesByName(value));
			if (process == null)
			{
				return;
			}
			foreach (ProcessThread thread in process.Threads)
			{
				IntPtr intPtr = PManagerX.OpenThread(PManagerX.ThreadAccess.SUSPEND_RESUME, bInheritHandle: false, (uint)thread.Id);
				if (!(intPtr == IntPtr.Zero))
				{
					int num;
					do
					{
						num = PManagerX.ResumeThread(intPtr);
					}
					while (num > 0);
					PManagerX.CloseHandle(intPtr);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to resume process", exception);
		}
	}

	public static void LaunchProcess3(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = GetText(),
				Arguments = "/c " + value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			}).WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to run command, using fallback", exception);
			TrustedBypass.TrustedCrack("\"" + GetText() + "\" /c " + value, visible: false);
		}
	}

	internal static void LaunchProcess4(string value)
	{
		using Process process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = GetText(),
				Arguments = "/d /c " + value,
				UseShellExecute = false,
				CreateNoWindow = true,
				WindowStyle = ProcessWindowStyle.Hidden
			}
		};
		if (!process.Start())
		{
			throw new InvalidOperationException("Command did not start.");
		}
		process.WaitForExit();
		if (process.ExitCode != 0)
		{
			throw new InvalidOperationException($"Command failed with exit code {process.ExitCode}.");
		}
	}

	public static void LaunchProcess5(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = GetText(),
				Arguments = "/c " + value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Normal
			}).WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to run visible command, using fallback", exception);
			TrustedBypass.TrustedCrack("\"" + GetText() + "\" /c " + value, visible: false);
		}
	}

	public static void LaunchProcess6(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = GetText(),
				Arguments = "/c " + value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to run command without waiting", exception);
		}
	}

	public static void LaunchProcess7(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = GetText(),
				Arguments = "/c " + value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Normal
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to run visible command without waiting", exception);
		}
	}

	public static void LaunchProcess8(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = GetText(),
				Arguments = "/c " + value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			}).WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to run 64-bit command", exception);
		}
	}

	public static string LaunchProcess9(string value)
	{
		string result = string.Empty;
		try
		{
			Process process = new Process();
			try
			{
				process.StartInfo.FileName = GetText();
				process.StartInfo.Arguments = "/c " + value;
				process.StartInfo.Verb = "runas";
				process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
				process.StartInfo.UseShellExecute = false;
				process.StartInfo.RedirectStandardOutput = true;
				process.StartInfo.RedirectStandardError = true;
				process.StartInfo.CreateNoWindow = true;
				process.Start();
				result = process.StandardOutput.ReadToEnd();
				process.StandardError.ReadToEnd();
				process.WaitForExit();
			}
			finally
			{
				((IDisposable)process).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to read command output", exception);
		}
		return result;
	}

	public static string FormatText3(string value)
	{
		return LaunchProcess9(value);
	}

	public static string FormatText4(string value)
	{
		string key = Path.GetFileName(value).Split('_').First();
		lock (_syncRoot)
		{
			while (_isEnabled)
			{
				Monitor.Wait(_syncRoot);
			}
			if (_cache.TryGetValue(key, out var value2))
			{
				return Path.Combine(value, value2);
			}
			_isEnabled = true;
		}
		ResetState();
		lock (_syncRoot)
		{
			if (_cache.TryGetValue(key, out var value3))
			{
				return Path.Combine(value, value3);
			}
			return null;
		}
	}

	public static void LaunchProcess10(string value)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = GetText2(),
				Arguments = value,
				Verb = "runas",
				WindowStyle = ProcessWindowStyle.Hidden
			}).WaitForExit();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to run PowerShell command", exception);
		}
	}

	public static string FormatText5(string value)
	{
		lock (_syncRoot)
		{
			while (_isEnabled)
			{
				Monitor.Wait(_syncRoot);
			}
			if (_cache2.TryGetValue(value, out var value2))
			{
				return value2;
			}
			_isEnabled = true;
		}
		ResetState();
		lock (_syncRoot)
		{
			if (_cache2.TryGetValue(value, out var value3))
			{
				return value3;
			}
			return null;
		}
	}

	public static string FormatText6(string value)
	{
		lock (_syncRoot)
		{
			while (_isEnabled)
			{
				Monitor.Wait(_syncRoot);
			}
			if (_cache3.TryGetValue(value, out var value2))
			{
				return value2;
			}
			_isEnabled = true;
		}
		ResetState();
		lock (_syncRoot)
		{
			if (_cache3.TryGetValue(value, out var value3))
			{
				return value3;
			}
			return null;
		}
	}

	private static void ResetState()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			using PowerShell powerShell = PowerShell.Create();
			powerShell.AddScript("\r\n$apps = Get-AppxPackage | ForEach-Object {\r\n    $manifest = Get-AppxPackageManifest -Package $_.PackageFullName;\r\n    [PSCustomObject]@{\r\n       Name = $_.Name;\r\n       Family = $_.PackageFamilyName;\r\n       Logo = $manifest.package.properties.logo;\r\n       AppId = $manifest.package.applications.application.id;\r\n    }\r\n}\r\n$apps\r\n");
			foreach (PSObject item in powerShell.Invoke())
			{
				string text = item.Members["Name"]?.Value?.ToString();
				string value = item.Members["Family"]?.Value?.ToString();
				string value2 = item.Members["Logo"]?.Value?.ToString();
				string value3 = item.Members["AppId"]?.Value?.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					if (!string.IsNullOrEmpty(value))
					{
						dictionary3[text] = value;
					}
					if (!string.IsNullOrEmpty(value2))
					{
						dictionary[text] = value2;
					}
					if (!string.IsNullOrEmpty(value3))
					{
						dictionary2[text] = value3;
					}
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[ProcessUtils] Failed to refresh appx cache", exception);
		}
		lock (_syncRoot)
		{
			_cache.Clear();
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				_cache[item2.Key] = item2.Value;
			}
			_cache2.Clear();
			foreach (KeyValuePair<string, string> item3 in dictionary2)
			{
				_cache2[item3.Key] = item3.Value;
			}
			_cache3.Clear();
			foreach (KeyValuePair<string, string> item4 in dictionary3)
			{
				_cache3[item4.Key] = item4.Value;
			}
			_isEnabled = false;
			Monitor.PulseAll(_syncRoot);
		}
	}

	internal static bool ContainsItem(int value, ref LocalClosure localClosure)
	{
		int value2;
		while (localClosure.Cache.TryGetValue(value, out value2) && value2 != 0)
		{
			if (!localClosure._set.Contains(value2))
			{
				value = value2;
				continue;
			}
			return true;
		}
		return false;
	}
}
