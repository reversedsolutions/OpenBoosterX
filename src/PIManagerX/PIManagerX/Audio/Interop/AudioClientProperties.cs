using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

internal struct AudioClientProperties
{
	internal uint Size;

	[MarshalAs(UnmanagedType.Bool)]
	internal bool IsOffload;

	internal AudioStreamCategory Category;

	internal AudioClientStreamOptions Options;
}
