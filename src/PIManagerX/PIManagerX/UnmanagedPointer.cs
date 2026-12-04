using System;
using System.Runtime.InteropServices;

namespace PIManagerX;

internal sealed class UnmanagedPointer : IDisposable
{
	private IntPtr _ptr;

	private readonly AllocMethod _method;

	internal UnmanagedPointer(IntPtr ptr, AllocMethod method)
	{
		_ptr = ptr;
		_method = method;
	}

	public void Dispose()
	{
		if (_ptr != IntPtr.Zero)
		{
			if (_method == AllocMethod.HGlobal)
			{
				Marshal.FreeHGlobal(_ptr);
			}
			else
			{
				Marshal.FreeCoTaskMem(_ptr);
			}
			_ptr = IntPtr.Zero;
			GC.SuppressFinalize(this);
		}
	}

	public static implicit operator IntPtr(UnmanagedPointer p)
	{
		return p._ptr;
	}
}
