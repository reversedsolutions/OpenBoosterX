using System;

namespace PIManagerX.Audio.Interop;

[Flags]
internal enum ClsContext : uint
{
	InprocServer = 1u,
	LocalServer = 4u,
	All = 5u
}
