using System.Runtime.InteropServices;

namespace NvidiaX.NVIDIA.Native.NVAPI;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
public struct NVDRS_PROFILE
{
	public uint version;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string profileName;

	public NVDRS_GPU_SUPPORT gpuSupport;

	public uint isPredefined;

	public uint numOfApps;

	public uint numOfSettings;
}
