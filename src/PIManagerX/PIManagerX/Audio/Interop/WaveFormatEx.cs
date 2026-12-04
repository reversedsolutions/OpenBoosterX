using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[StructLayout(LayoutKind.Sequential, Pack = 2)]
internal struct WaveFormatEx
{
	internal ushort FormatTag;

	internal ushort Channels;

	internal uint SamplesPerSec;

	internal uint AverageBytesPerSec;

	internal ushort BlockAlign;

	internal ushort BitsPerSample;

	internal ushort ExtraSize;
}
