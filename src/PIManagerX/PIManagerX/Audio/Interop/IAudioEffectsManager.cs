using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[ComImport]
[Guid("4460B3AE-4B44-4527-8676-7548A8ACD260")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IAudioEffectsManager
{
	[PreserveSig]
	int RegisterAudioEffectsChangedNotificationCallback(IntPtr callback);

	[PreserveSig]
	int UnregisterAudioEffectsChangedNotificationCallback(IntPtr callback);

	[PreserveSig]
	int GetAudioEffects(out IntPtr effects, out uint effectCount);

	[PreserveSig]
	int SetAudioEffectState(Guid effectId, AudioEffectState state);
}
