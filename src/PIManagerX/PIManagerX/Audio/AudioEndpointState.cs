using System;

namespace PIManagerX.Audio;

[Flags]
public enum AudioEndpointState
{
	Active = 1,
	Disabled = 2,
	NotPresent = 4,
	Unplugged = 8
}
