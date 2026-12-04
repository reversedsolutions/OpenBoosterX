using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using PIManagerX;

namespace BoosterX.Core;

internal static class ProcessHelper2
{
	public static async Task<int> BuildTextAsync(string value, IReadOnlyList<string> items, string text2, TimeSpan timeout, CancellationToken cancellationToken)
	{
		StringBuilder stringBuilder = new StringBuilder(BuildText(value));
		foreach (string item in items)
		{
			stringBuilder.Append(' ').Append(BuildText(item));
		}
		IntPtr intPtr = (Validate() ? GetIntPtr() : IntPtr.Zero);
		IntPtr intPtr2 = BoosterXWin32.CreateJobObject(IntPtr.Zero, null);
		if (intPtr2 == IntPtr.Zero)
		{
			PManagerX.CloseHandle(intPtr);
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to create firmware parser job.");
		}
		BoosterXWin32.ProcessInformation processInformation = default(BoosterXWin32.ProcessInformation);
		try
		{
			ApplyIntPtr(intPtr2);
			BoosterXWin32.StartupInfo startupInfo = default(BoosterXWin32.StartupInfo);
			startupInfo.Cb = Marshal.SizeOf<BoosterXWin32.StartupInfo>();
			BoosterXWin32.StartupInfo startupInfo2 = startupInfo;
			if (!((intPtr != IntPtr.Zero) ? BoosterXWin32.CreateProcessWithTokenW(intPtr, 1u, value, stringBuilder, 134217732u, IntPtr.Zero, text2, ref startupInfo2, out processInformation) : BoosterXWin32.CreateProcessW(value, stringBuilder, IntPtr.Zero, IntPtr.Zero, inheritHandles: false, 134217732u, IntPtr.Zero, text2, ref startupInfo2, out processInformation)))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to start firmware parser without elevation.");
			}
			if (!BoosterXWin32.AssignProcessToJobObject(intPtr2, processInformation.Process))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to isolate firmware parser process.");
			}
			if (BoosterXWin32.ResumeThread(processInformation.Thread) == uint.MaxValue)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to resume firmware parser process.");
			}
			Task<uint> task = Task.Run(() => BoosterXWin32.WaitForSingleObject(processInformation.Process, uint.MaxValue));
			Task task2 = Task.Delay(timeout, cancellationToken);
			if (await Task.WhenAny(task, task2).ConfigureAwait(continueOnCapturedContext: false) != task)
			{
				BoosterXWin32.TerminateJobObject(intPtr2, 1u);
				cancellationToken.ThrowIfCancellationRequested();
				throw new TimeoutException($"Firmware parser exceeded the {timeout.TotalSeconds:0}-second limit.");
			}
			if (await task.ConfigureAwait(continueOnCapturedContext: false) != 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed while waiting for firmware parser.");
			}
			if (!BoosterXWin32.GetExitCodeProcess(processInformation.Process, out var exitCode))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to read firmware parser exit code.");
			}
			return (int)exitCode;
		}
		finally
		{
			if (processInformation.Thread != IntPtr.Zero)
			{
				PManagerX.CloseHandle(processInformation.Thread);
			}
			if (processInformation.Process != IntPtr.Zero)
			{
				PManagerX.CloseHandle(processInformation.Process);
			}
			PManagerX.CloseHandle(intPtr2);
			PManagerX.CloseHandle(intPtr);
		}
	}

	internal static string BuildText(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		if (value.Length > 0 && value.All((char ch7) => !char.IsWhiteSpace(ch7) && ch7 != '"'))
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder("\"");
		int num = 0;
		string text = value;
		foreach (char c in text)
		{
			switch (c)
			{
			case '\\':
				num++;
				break;
			case '"':
				stringBuilder.Append('\\', num * 2 + 1).Append('"');
				num = 0;
				break;
			default:
				stringBuilder.Append('\\', num).Append(c);
				num = 0;
				break;
			}
		}
		stringBuilder.Append('\\', num * 2).Append('"');
		return stringBuilder.ToString();
	}

	private static IntPtr GetIntPtr()
	{
		if (!BoosterXWin32.OpenProcessToken(BoosterXWin32.GetCurrentProcess(), 11u, out var tokenHandle))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to open the BoosterX process token.");
		}
		try
		{
			IntPtr intPtr = Marshal.AllocHGlobal(IntPtr.Size);
			try
			{
				if (BoosterXWin32.GetTokenInformation(tokenHandle, 19, intPtr, IntPtr.Size, out var _))
				{
					IntPtr handle = Marshal.ReadIntPtr(intPtr);
					try
					{
						return CreateIntPtr(handle);
					}
					finally
					{
						PManagerX.CloseHandle(handle);
					}
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return GetIntPtr2();
		}
		finally
		{
			PManagerX.CloseHandle(tokenHandle);
		}
	}

	private static bool Validate()
	{
		if (!BoosterXWin32.OpenProcessToken(BoosterXWin32.GetCurrentProcess(), 8u, out var tokenHandle))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to inspect the BoosterX process token.");
		}
		try
		{
			IntPtr intPtr = Marshal.AllocHGlobal(4);
			try
			{
				if (!BoosterXWin32.GetTokenInformation(tokenHandle, 20, intPtr, 4, out var _))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to inspect BoosterX elevation state.");
				}
				return Marshal.ReadInt32(intPtr) != 0;
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		finally
		{
			PManagerX.CloseHandle(tokenHandle);
		}
	}

	private static IntPtr GetIntPtr2()
	{
		int count = Process.GetCurrentProcess().SessionId;
		Process process3 = Process.GetProcessesByName("explorer").FirstOrDefault((Process process2) => process2.SessionId == count);
		if (process3 == null)
		{
			throw new InvalidOperationException("The interactive Windows shell token is unavailable.");
		}
		IntPtr intPtr = PManagerX.OpenProcess(4096u, inheritHandle: false, process3.Id);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to open the Windows shell process.");
		}
		try
		{
			if (!BoosterXWin32.OpenProcessToken(intPtr, 11u, out var tokenHandle))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to open the Windows shell token.");
			}
			try
			{
				return CreateIntPtr(tokenHandle);
			}
			finally
			{
				PManagerX.CloseHandle(tokenHandle);
			}
		}
		finally
		{
			PManagerX.CloseHandle(intPtr);
			process3.Dispose();
		}
	}

	private static IntPtr CreateIntPtr(IntPtr handle)
	{
		if (!BoosterXWin32.DuplicateTokenEx(handle, 33554432u, IntPtr.Zero, 2, 1, out var newToken))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to create an unelevated parser token.");
		}
		return newToken;
	}

	private static void ApplyIntPtr(IntPtr handle)
	{
		BoosterXWin32.JobObjectExtendedLimitInformation jobObjectExtendedLimitInformation = default(BoosterXWin32.JobObjectExtendedLimitInformation);
		jobObjectExtendedLimitInformation.BasicLimitInformation = new BoosterXWin32.JobObjectBasicLimitInformation
		{
			LimitFlags = 8456u,
			ActiveProcessLimit = 1u
		};
		jobObjectExtendedLimitInformation.ProcessMemoryLimit = new UIntPtr(1073741824uL);
		BoosterXWin32.JobObjectExtendedLimitInformation structure = jobObjectExtendedLimitInformation;
		int num = Marshal.SizeOf<BoosterXWin32.JobObjectExtendedLimitInformation>();
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
			if (!BoosterXWin32.SetInformationJobObject(handle, 9u, intPtr, (uint)num))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "Failed to configure firmware parser isolation.");
			}
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}
}
