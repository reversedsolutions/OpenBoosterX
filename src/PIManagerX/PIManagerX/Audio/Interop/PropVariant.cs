using System;
using System.Runtime.InteropServices;

namespace PIManagerX.Audio.Interop;

[StructLayout(LayoutKind.Explicit)]
internal struct PropVariant
{
	[FieldOffset(0)]
	internal ushort VariantType;

	[FieldOffset(8)]
	internal IntPtr PointerValue;

	[FieldOffset(8)]
	internal uint UIntValue;

	[FieldOffset(8)]
	internal float FloatValue;

	[FieldOffset(8)]
	internal short BoolValue;

	[FieldOffset(8)]
	internal PropVariantBlob BlobValue;

	internal static PropVariant FromUInt32(uint value)
	{
		PropVariant result = default(PropVariant);
		result.VariantType = 19;
		result.UIntValue = value;
		return result;
	}
}
