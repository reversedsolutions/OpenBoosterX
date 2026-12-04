using System;

namespace BoosterX.Core;

internal sealed class CustomBoosterXException : BoosterXException
{
	internal CustomBoosterXException(string value, Exception exception = null)
		: base(value, exception)
	{
	}
}
