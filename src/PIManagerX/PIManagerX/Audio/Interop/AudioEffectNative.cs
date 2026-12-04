using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

internal struct AudioEffectNative
{
	internal Guid Id;

	[MarshalAs(UnmanagedType.Bool)]
	internal bool CanSetState;

	internal AudioEffectState State;
}
