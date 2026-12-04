using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ValueModel11
{
	public byte[] Value { get; }

	public ValueModel11(byte[] bytes)
	{
		ValidationUtils.ArgumentNotNull(bytes, "value");
		if (bytes.Length != 12)
		{
			throw new ArgumentException("An ObjectId must be 12 bytes", "bytes");
		}
		Value = bytes;
	}
}
