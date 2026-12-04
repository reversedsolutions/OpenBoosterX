using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PIManagerX;

public static class PriorityManager
{
	private enum PROCESS_INFORMATION_CLASS
	{
		ProcessBasicInformation,
		ProcessQuotaLimits,
		ProcessIoCounters,
		ProcessVmCounters,
		ProcessTimes,
		ProcessBasePriority,
		ProcessRaisePriority,
		ProcessDebugPort,
		ProcessExceptionPort,
		ProcessAccessToken,
		ProcessLdtInformation,
		ProcessLdtSize,
		ProcessDefaultHardErrorMode,
		ProcessIoPortHandlers,
		ProcessPooledUsageAndLimits,
		ProcessWorkingSetWatch,
		ProcessUserModeIOPL,
		ProcessEnableAlignmentFaultFixup,
		ProcessPriorityClass,
		ProcessWx86Information,
		ProcessHandleCount,
		ProcessAffinityMask,
		ProcessPriorityBoost,
		ProcessDeviceMap,
		ProcessSessionInformation,
		ProcessForegroundInformation,
		ProcessWow64Information,
		ProcessImageFileName,
		ProcessLUIDDeviceMapsEnabled,
		ProcessBreakOnTermination,
		ProcessDebugObjectHandle,
		ProcessDebugFlags,
		ProcessHandleTracing,
		ProcessIoPriority,
		ProcessExecuteFlags,
		ProcessTlsInformation,
		ProcessCookie,
		ProcessImageInformation,
		ProcessCycleTime,
		ProcessPagePriority
	}

	private enum IO_PRIORITY_HINT
	{
		VeryLow,
		Low,
		Normal,
		High,
		Critical
	}

	private struct PAGE_PRIORITY_INFORMATION
	{
		public uint PagePriority;
	}

	private const int STATUS_SUCCESS = 0;

	private const uint IDLE_PRIORITY_CLASS = 64u;

	private const uint BELOW_NORMAL_PRIORITY_CLASS = 16384u;

	private const uint NORMAL_PRIORITY_CLASS = 32u;

	private const uint ABOVE_NORMAL_PRIORITY_CLASS = 32768u;

	private const uint HIGH_PRIORITY_CLASS = 128u;

	private const uint REALTIME_PRIORITY_CLASS = 256u;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetPriorityClass(IntPtr hProcess, uint dwPriorityClass);

	[DllImport("ntdll.dll")]
	private static extern int NtSetInformationProcess(IntPtr processHandle, PROCESS_INFORMATION_CLASS processInformationClass, ref IO_PRIORITY_HINT processInformation, int processInformationLength);

	[DllImport("ntdll.dll")]
	private static extern int NtSetInformationProcess(IntPtr processHandle, PROCESS_INFORMATION_CLASS processInformationClass, ref PAGE_PRIORITY_INFORMATION processInformation, int processInformationLength);

	[DllImport("ntdll.dll")]
	private static extern int NtQueryInformationProcess(IntPtr processHandle, PROCESS_INFORMATION_CLASS processInformationClass, out IO_PRIORITY_HINT processInformation, int processInformationLength, out int returnLength);

	[DllImport("ntdll.dll")]
	private static extern int NtQueryInformationProcess(IntPtr processHandle, PROCESS_INFORMATION_CLASS processInformationClass, out PAGE_PRIORITY_INFORMATION processInformation, int processInformationLength, out int returnLength);

	public static bool TrySetCpuPriority(string exeName, int priorityClassValue)
	{
		uint priorityClass = (uint)priorityClassValue;
		if (!IsKnownPriorityClass(priorityClass))
		{
			return false;
		}
		return TryApply(exeName, delegate(IntPtr handle)
		{
			if (!SetPriorityClass(handle, priorityClass))
			{
				ThrowLastWin32Error("SetPriorityClass failed");
			}
			return true;
		});
	}

	public static bool TrySetIoPriority(string exeName, int ioPriority)
	{
		if (!TryNormalizeIoPriority(ioPriority, out var hint))
		{
			return false;
		}
		return TryApply(exeName, (IntPtr handle) => SetIoPriority(handle, hint));
	}

	public static bool TrySetPagePriority(string exeName, int pagePriority)
	{
		if (!TryNormalizePagePriority(pagePriority, out var normalized))
		{
			return false;
		}
		return TryApply(exeName, (IntPtr handle) => SetPagePriority(handle, normalized));
	}

	private static bool TryApply(string exeName, Func<IntPtr, bool> setter)
	{
		if (string.IsNullOrWhiteSpace(exeName))
		{
			return false;
		}
		string text = EnsureExeSuffix(exeName);
		string processName = text.Substring(0, text.Length - 4);
		bool result = false;
		try
		{
			Process[] processesByName = Process.GetProcessesByName(processName);
			foreach (Process process in processesByName)
			{
				using (process)
				{
					try
					{
						if (!process.HasExited && setter(process.Handle))
						{
							result = true;
						}
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		return result;
	}

	private static bool SetIoPriority(IntPtr handle, IO_PRIORITY_HINT hint)
	{
		int num = NtSetInformationProcess(handle, PROCESS_INFORMATION_CLASS.ProcessIoPriority, ref hint, Marshal.SizeOf(typeof(int)));
		if (num != 0)
		{
			ThrowNtError("NtSetInformationProcess(ProcessIoPriority) failed", num);
		}
		return true;
	}

	private static bool SetPagePriority(IntPtr handle, uint pagePriority)
	{
		PAGE_PRIORITY_INFORMATION pAGE_PRIORITY_INFORMATION = default(PAGE_PRIORITY_INFORMATION);
		pAGE_PRIORITY_INFORMATION.PagePriority = pagePriority;
		PAGE_PRIORITY_INFORMATION processInformation = pAGE_PRIORITY_INFORMATION;
		int num = NtSetInformationProcess(handle, PROCESS_INFORMATION_CLASS.ProcessPagePriority, ref processInformation, Marshal.SizeOf(typeof(PAGE_PRIORITY_INFORMATION)));
		if (num != 0)
		{
			ThrowNtError("NtSetInformationProcess(ProcessPagePriority) failed", num);
		}
		return true;
	}

	private static bool IsKnownPriorityClass(uint value)
	{
		switch (value)
		{
		case 32u:
		case 64u:
		case 128u:
		case 256u:
		case 16384u:
		case 32768u:
			return true;
		default:
			return false;
		}
	}

	private static bool TryNormalizeIoPriority(int value, out IO_PRIORITY_HINT hint)
	{
		if (value < 0 || value > 4)
		{
			hint = IO_PRIORITY_HINT.Normal;
			return false;
		}
		hint = (IO_PRIORITY_HINT)value;
		return true;
	}

	private static bool TryNormalizePagePriority(int value, out uint pagePriority)
	{
		if (value < 1 || value > 5)
		{
			pagePriority = 0u;
			return false;
		}
		pagePriority = (uint)value;
		return true;
	}

	public static int NtQueryIoPriority(IntPtr processHandle, out int ioPriority)
	{
		IO_PRIORITY_HINT processInformation;
		int returnLength;
		int result = NtQueryInformationProcess(processHandle, PROCESS_INFORMATION_CLASS.ProcessIoPriority, out processInformation, Marshal.SizeOf(typeof(int)), out returnLength);
		ioPriority = (int)processInformation;
		return result;
	}

	public static int NtQueryPagePriority(IntPtr processHandle, out uint pagePriority)
	{
		PAGE_PRIORITY_INFORMATION processInformation;
		int returnLength;
		int result = NtQueryInformationProcess(processHandle, PROCESS_INFORMATION_CLASS.ProcessPagePriority, out processInformation, Marshal.SizeOf(typeof(PAGE_PRIORITY_INFORMATION)), out returnLength);
		pagePriority = processInformation.PagePriority;
		return result;
	}

	private static string EnsureExeSuffix(string exeName)
	{
		if (exeName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			return exeName;
		}
		return exeName + ".exe";
	}

	private static void ThrowLastWin32Error(string message)
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		throw new Win32Exception(lastWin32Error, $"{message}. Win32 error: {lastWin32Error}");
	}

	private static void ThrowNtError(string message, int status)
	{
		throw new Win32Exception(status, $"{message}. NTSTATUS: 0x{status:X}");
	}
}
