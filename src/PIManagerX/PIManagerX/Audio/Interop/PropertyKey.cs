using System;

namespace PIManagerX.Audio.Interop;

internal struct PropertyKey
{
	internal Guid FormatId;

	internal uint PropertyId;

	internal PropertyKey(Guid formatId, uint propertyId)
	{
		FormatId = formatId;
		PropertyId = propertyId;
	}
}
