using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PIManagerX;

public sealed class JobObjectGuard : IDisposable
{
	private struct JobObjectBasicLimitInformation
	{
		public long PerProcessUserTimeLimit;

		public long PerJobUserTimeLimit;

		public uint LimitFlags;

		public UIntPtr MinimumWorkingSetSize;

		public UIntPtr MaximumWorkingSetSize;

		public uint ActiveProcessLimit;

		public UIntPtr Affinity;

		public uint PriorityClass;

		public uint SchedulingClass;
	}

	private struct IoCounters
	{
		public ulong ReadOperationCount;

		public ulong WriteOperationCount;

		public ulong OtherOperationCount;

		public ulong ReadTransferCount;

		public ulong WriteTransferCount;

		public ulong OtherTransferCount;
	}

	private struct JobObjectExtendedLimitInformation
	{
		public JobObjectBasicLimitInformation BasicLimitInformation;

		public IoCounters IoInfo;

		public UIntPtr ProcessMemoryLimit;

		public UIntPtr JobMemoryLimit;

		public UIntPtr PeakProcessMemoryUsed;

		public UIntPtr PeakJobMemoryUsed;
	}

	private const int JobObjectExtendedLimitInformationClass = 9;

	private const uint JobObjectLimitKillOnJobClose = 8192u;

	private const uint JobObjectLimitActiveProcess = 8u;

	private IntPtr _handle;

	private bool _disposed;

	public bool IsActive
	{
		get
		{
			if (!_disposed)
			{
				return _handle != IntPtr.Zero;
			}
			return false;
		}
	}

	private JobObjectGuard(IntPtr handle)
	{
		_handle = handle;
	}

	public static JobObjectGuard Create()
	{
		IntPtr intPtr = CreateJobObject(IntPtr.Zero, null);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error(), "CreateJobObject failed.");
		}
		JobObjectGuard jobObjectGuard = new JobObjectGuard(intPtr);
		try
		{
			jobObjectGuard.Configure();
			return jobObjectGuard;
		}
		catch
		{
			jobObjectGuard.Dispose();
			throw;
		}
	}

	public bool TryAssign(IntPtr processHandle, out int win32Error)
	{
		if (!IsActive)
		{
			win32Error = 6;
			return false;
		}
		if (AssignProcessToJobObject(_handle, processHandle))
		{
			win32Error = 0;
			return true;
		}
		win32Error = Marshal.GetLastWin32Error();
		return false;
	}

	public void Terminate()
	{
		if (IsActive)
		{
			TerminateJobObject(_handle, 1u);
		}
	}

	private void Configure()
	{
		JobObjectExtendedLimitInformation jobObjectExtendedLimitInformation = default(JobObjectExtendedLimitInformation);
		jobObjectExtendedLimitInformation.BasicLimitInformation = new JobObjectBasicLimitInformation
		{
			LimitFlags = 8200u
		};
		JobObjectExtendedLimitInformation structure = jobObjectExtendedLimitInformation;
		structure.BasicLimitInformation.ActiveProcessLimit = 1u;
		int num = Marshal.SizeOf<JobObjectExtendedLimitInformation>();
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		try
		{
			Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
			if (!SetInformationJobObject(_handle, 9, intPtr, (uint)num))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error(), "SetInformationJobObject failed.");
			}
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			if (_handle != IntPtr.Zero)
			{
				CloseHandle(_handle);
				_handle = IntPtr.Zero;
			}
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr CreateJobObject(IntPtr securityAttributes, string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool SetInformationJobObject(IntPtr job, int informationClass, IntPtr information, uint informationLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool AssignProcessToJobObject(IntPtr job, IntPtr process);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool TerminateJobObject(IntPtr job, uint exitCode);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr handle);
}
