using System;

namespace BoosterX.Core;

internal abstract class BoosterXException : Exception
{
	protected internal BoosterXException(string value, Exception exception = null)
		: base(value, exception)
	{
	}
}
