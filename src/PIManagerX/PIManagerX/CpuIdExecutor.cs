using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace PIManagerX;

public sealed class CpuIdExecutor : IDisposable
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	private delegate void CpuIdDelegate(uint leaf, uint subleaf, out uint eax, out uint ebx, out uint ecx, out uint edx);

	private const uint MemCommit = 4096u;

	private const uint MemReserve = 8192u;

	private const uint MemRelease = 32768u;

	private const uint PageReadWrite = 4u;

	private const uint PageExecuteRead = 32u;

	private const ushort ProcessorArchitectureIntel = 0;

	private const ushort ProcessorArchitectureAmd64 = 9;

	private static readonly byte[] CpuIdX64 = new byte[37]
	{
		72, 137, 92, 36, 8, 139, 193, 139, 202, 15,
		162, 65, 137, 0, 72, 139, 68, 36, 40, 65,
		137, 25, 72, 139, 92, 36, 8, 137, 8, 72,
		139, 68, 36, 48, 137, 16, 195
	};

	private static readonly byte[] CpuIdX86 = new byte[68]
	{
		85, 139, 236, 131, 236, 16, 139, 69, 8, 139,
		77, 12, 83, 15, 162, 86, 141, 117, 240, 137,
		6, 139, 69, 16, 137, 94, 4, 137, 78, 8,
		137, 86, 12, 139, 77, 240, 137, 8, 139, 69,
		20, 139, 77, 244, 137, 8, 139, 69, 24, 139,
		77, 248, 137, 8, 139, 69, 28, 139, 77, 252,
		94, 137, 8, 91, 201, 194, 24, 0
	};

	private readonly IntPtr _code;

	private readonly CpuIdDelegate _cpuId;

	private bool _disposed;

	public CpuIdExecutor()
	{
		BoosterXWin32.GetSystemInfo(out var systemInfo);
		byte[] array = systemInfo.ProcessorArchitecture switch
		{
			9 => CpuIdX64, 
			0 => CpuIdX86, 
			_ => throw new PlatformNotSupportedException("CPUID is supported only in x86/x64 processes."), 
		};
		_code = BoosterXWin32.VirtualAlloc(IntPtr.Zero, (UIntPtr)(ulong)array.Length, 12288u, 4u);
		if (_code == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		Marshal.Copy(array, 0, _code, array.Length);
		if (!BoosterXWin32.VirtualProtect(_code, (UIntPtr)(ulong)array.Length, 32u, out var _))
		{
			Dispose();
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		BoosterXWin32.FlushInstructionCache(BoosterXWin32.GetCurrentProcess(), _code, (UIntPtr)(ulong)array.Length);
		_cpuId = Marshal.GetDelegateForFunctionPointer<CpuIdDelegate>(_code);
	}

	public void Execute(uint leaf, uint subleaf, out uint eax, out uint ebx, out uint ecx, out uint edx)
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("CpuIdExecutor");
		}
		_cpuId(leaf, subleaf, out eax, out ebx, out ecx, out edx);
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			if (_code != IntPtr.Zero)
			{
				BoosterXWin32.VirtualFree(_code, UIntPtr.Zero, 32768u);
			}
		}
	}
}
