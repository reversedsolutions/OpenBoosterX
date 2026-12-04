using System.Runtime.InteropServices;

namespace PIManagerX;

public class WfpManager
{
	[DllImport("WfpX.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool Enable();

	[DllImport("WfpX.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool Disable();

	[DllImport("WfpX.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool IsEnabled();
}
