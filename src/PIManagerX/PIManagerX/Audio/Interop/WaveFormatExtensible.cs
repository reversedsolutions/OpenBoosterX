using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[StructLayout(LayoutKind.Sequential, Pack = 2)]
internal struct WaveFormatExtensible
{
	internal WaveFormatEx Format;

	internal ushort ValidBitsPerSample;

	internal uint ChannelMask;

	internal Guid SubFormat;
}
