using System;

namespace BoosterX.Core;

internal sealed class CustomBoosterXException3 : BoosterXException
{
	internal CustomBoosterXException3(string value, Exception exception = null)
		: base(value, exception)
	{
	}
}
