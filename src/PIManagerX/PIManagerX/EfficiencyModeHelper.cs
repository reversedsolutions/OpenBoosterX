using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace PIManagerX;

public static class EfficiencyModeHelper
{
	private enum PROCESS_INFORMATION_CLASS
	{
		ProcessMemoryPriority,
		ProcessMemoryExhaustionInfo,
		ProcessAppMemoryInfo,
		ProcessInPrivateInfo,
		ProcessPowerThrottling
	}

	private struct PROCESS_POWER_THROTTLING_STATE
	{
		public uint Version;

		public uint ControlMask;

		public uint StateMask;
	}

	private const uint NORMAL_PRIORITY_CLASS = 32u;

	private const uint IDLE_PRIORITY_CLASS = 64u;

	private const uint PROCESS_POWER_THROTTLING_CURRENT_VERSION = 1u;

	private const uint PROCESS_POWER_THROTTLING_EXECUTION_SPEED = 1u;

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool SetPriorityClass(IntPtr hProcess, uint dwPriorityClass);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetProcessInformation(IntPtr hProcess, PROCESS_INFORMATION_CLASS infoClass, ref PROCESS_POWER_THROTTLING_STATE info, int infoSize);

	public static bool TryEnableForExe(string exeName)
	{
		return TryApply(exeName, EnableEfficiencyMode);
	}

	public static bool TryDisableForExe(string exeName)
	{
		return TryApply(exeName, DisableEfficiencyMode);
	}

	public static bool TryApply(string exeName, Func<Process, bool> action)
	{
		if (string.IsNullOrWhiteSpace(exeName))
		{
			return false;
		}
		string processName = TrimExe(exeName);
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
						if (action(process))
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

	public static bool EnableEfficiencyMode(Process process)
	{
		IntPtr handle = process.Handle;
		if (!SetPriorityClass(handle, 64u))
		{
			ThrowLastWin32Error("SetPriorityClass(IDLE_PRIORITY_CLASS) failed");
		}
		PROCESS_POWER_THROTTLING_STATE info = new PROCESS_POWER_THROTTLING_STATE
		{
			Version = 1u,
			ControlMask = 1u,
			StateMask = 1u
		};
		if (!SetProcessInformation(handle, PROCESS_INFORMATION_CLASS.ProcessPowerThrottling, ref info, Marshal.SizeOf(typeof(PROCESS_POWER_THROTTLING_STATE))))
		{
			ThrowLastWin32Error("SetProcessInformation(ProcessPowerThrottling, ON) failed");
		}
		return true;
	}

	public static bool DisableEfficiencyMode(Process process)
	{
		IntPtr handle = process.Handle;
		PROCESS_POWER_THROTTLING_STATE info = new PROCESS_POWER_THROTTLING_STATE
		{
			Version = 1u,
			ControlMask = 1u,
			StateMask = 0u
		};
		if (!SetProcessInformation(handle, PROCESS_INFORMATION_CLASS.ProcessPowerThrottling, ref info, Marshal.SizeOf(typeof(PROCESS_POWER_THROTTLING_STATE))))
		{
			ThrowLastWin32Error("SetProcessInformation(ProcessPowerThrottling, OFF) failed");
		}
		if (!SetPriorityClass(handle, 32u))
		{
			ThrowLastWin32Error("SetPriorityClass(NORMAL_PRIORITY_CLASS) failed");
		}
		return true;
	}

	private static string TrimExe(string exeName)
	{
		if (exeName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && exeName.Length > 4)
		{
			return exeName.Substring(0, exeName.Length - 4);
		}
		return exeName;
	}

	private static void ThrowLastWin32Error(string message)
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		throw new Win32Exception(lastWin32Error, $"{message}. Win32 error: {lastWin32Error}");
	}
}
