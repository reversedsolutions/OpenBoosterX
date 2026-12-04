using System;

namespace BoosterX.Core;

internal sealed class CustomBoosterXException2 : BoosterXException
{
	internal CustomBoosterXException2(string value, Exception exception = null)
		: base(value, exception)
	{
	}
}
