using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class CpuPerformanceStackService3 : IDisposable
{
	private readonly IntPtr _handle;

	private readonly BoosterXWin32.GroupAffinity _groupAffinity;

	private bool _isEnabled;

	private CpuPerformanceStackService3(IntPtr handle, BoosterXWin32.GroupAffinity groupAffinity)
	{
		_handle = handle;
		_groupAffinity = groupAffinity;
		_isEnabled = true;
	}

	public static CpuPerformanceStackService3 Create(ushort value, byte byteValue1)
	{
		int num = IntPtr.Size * 8;
		if (byteValue1 >= num)
		{
			throw new PlatformNotSupportedException("Logical processor index exceeds process affinity mask width.");
		}
		BoosterXWin32.GroupAffinity groupAffinity = default(BoosterXWin32.GroupAffinity);
		groupAffinity.Mask = (UIntPtr)(ulong)(1L << (int)byteValue1);
		groupAffinity.Group = value;
		BoosterXWin32.GroupAffinity groupAffinity2 = groupAffinity;
		IntPtr currentThread = BoosterXWin32.GetCurrentThread();
		if (!BoosterXWin32.SetThreadGroupAffinity(currentThread, ref groupAffinity2, out var previousGroupAffinity))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return new CpuPerformanceStackService3(currentThread, previousGroupAffinity);
	}

	public void Dispose()
	{
		if (_isEnabled)
		{
			_isEnabled = false;
			BoosterXWin32.GroupAffinity groupAffinity = _groupAffinity;
			if (!BoosterXWin32.SetThreadGroupAffinity(_handle, ref groupAffinity, out var _))
			{
				AppLogger.Warn($"[CpuPerformanceStack] Failed to restore thread group affinity: {Marshal.GetLastWin32Error()}");
			}
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}
}
