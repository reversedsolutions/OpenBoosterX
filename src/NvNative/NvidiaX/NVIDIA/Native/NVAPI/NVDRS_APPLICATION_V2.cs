using System.Runtime.InteropServices;

namespace NvidiaX.NVIDIA.Native.NVAPI;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
public struct NVDRS_APPLICATION_V2
{
	public uint version;

	public uint isPredefined;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string appName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string userFriendlyName;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string launcher;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string fileInFolder;
}
