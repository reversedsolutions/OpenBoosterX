using System;

namespace PIManagerX.Audio;

[Flags]
public enum AudioDefaultRole
{
	None = 0,
	Console = 1,
	Multimedia = 2,
	Communications = 4
}
