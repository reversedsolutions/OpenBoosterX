using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[ComImport]
[Guid("7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioClient3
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

	[PreserveSig]
	int IsOffloadCapable(AudioStreamCategory category, [MarshalAs(UnmanagedType.Bool)] out bool isOffloadCapable);

	[PreserveSig]
	int SetClientProperties(IntPtr properties);

	[PreserveSig]
	int GetBufferSizeLimits(IntPtr format, [MarshalAs(UnmanagedType.Bool)] bool eventDriven, out long minimumBufferDuration, out long maximumBufferDuration);

	[PreserveSig]
	int GetSharedModeEnginePeriod(IntPtr format, out uint defaultPeriodFrames, out uint fundamentalPeriodFrames, out uint minimumPeriodFrames, out uint maximumPeriodFrames);

	[PreserveSig]
	int GetCurrentSharedModeEnginePeriod(out IntPtr format, out uint currentPeriodFrames);

	[PreserveSig]
	int InitializeSharedAudioStream(int streamFlags, uint periodInFrames, IntPtr format, IntPtr audioSessionGuid);
}
