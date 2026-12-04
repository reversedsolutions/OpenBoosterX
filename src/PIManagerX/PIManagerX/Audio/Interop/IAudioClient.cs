using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[ComImport]
[Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioClient
{
	[PreserveSig]
	int Initialize(AudioClientShareMode shareMode, int streamFlags, long bufferDuration, long periodicity, IntPtr format, IntPtr audioSessionGuid);

	[PreserveSig]
	int GetBufferSize(out uint bufferFrames);

	[PreserveSig]
	int GetStreamLatency(out long latency);

	[PreserveSig]
	int GetCurrentPadding(out uint paddingFrames);

	[PreserveSig]
	int IsFormatSupported(AudioClientShareMode shareMode, IntPtr format, out IntPtr closestMatch);

	[PreserveSig]
	int GetMixFormat(out IntPtr deviceFormat);

	[PreserveSig]
	int GetDevicePeriod(out long defaultPeriod, out long minimumPeriod);

	[PreserveSig]
	int Start();

	[PreserveSig]
	int Stop();

	[PreserveSig]
	int Reset();

	[PreserveSig]
	int SetEventHandle(IntPtr eventHandle);

	[PreserveSig]
	int GetService(ref Guid interfaceId, [MarshalAs(UnmanagedType.IUnknown)] out object service);
}
