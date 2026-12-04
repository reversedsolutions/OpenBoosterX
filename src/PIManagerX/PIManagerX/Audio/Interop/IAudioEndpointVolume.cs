using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[ComImport]
[Guid("5CDF2C82-841E-4546-9722-0CF74078229A")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioEndpointVolume
{
	[PreserveSig]
	int RegisterControlChangeNotify(IntPtr notificationClient);

	[PreserveSig]
	int UnregisterControlChangeNotify(IntPtr notificationClient);

	[PreserveSig]
	int GetChannelCount(out uint channelCount);

	[PreserveSig]
	int SetMasterVolumeLevel(float levelDecibels, IntPtr eventContext);

	[PreserveSig]
	int SetMasterVolumeLevelScalar(float level, IntPtr eventContext);

	[PreserveSig]
	int GetMasterVolumeLevel(out float levelDecibels);

	[PreserveSig]
	int GetMasterVolumeLevelScalar(out float level);

	[PreserveSig]
	int SetChannelVolumeLevel(uint channelNumber, float levelDecibels, IntPtr eventContext);

	[PreserveSig]
	int SetChannelVolumeLevelScalar(uint channelNumber, float level, IntPtr eventContext);

	[PreserveSig]
	int GetChannelVolumeLevel(uint channelNumber, out float levelDecibels);

	[PreserveSig]
	int GetChannelVolumeLevelScalar(uint channelNumber, out float level);

	[PreserveSig]
	int SetMute([MarshalAs(UnmanagedType.Bool)] bool isMuted, IntPtr eventContext);

	[PreserveSig]
	int GetMute([MarshalAs(UnmanagedType.Bool)] out bool isMuted);

	[PreserveSig]
	int GetVolumeStepInfo(out uint step, out uint stepCount);

	[PreserveSig]
	int VolumeStepUp(IntPtr eventContext);

	[PreserveSig]
	int VolumeStepDown(IntPtr eventContext);

	[PreserveSig]
	int QueryHardwareSupport(out uint hardwareSupportMask);

	[PreserveSig]
	int GetVolumeRange(out float minimumDecibels, out float maximumDecibels, out float incrementDecibels);
}
