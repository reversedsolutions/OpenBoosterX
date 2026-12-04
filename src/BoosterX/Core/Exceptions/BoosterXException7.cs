using System;

namespace BoosterX.Core;

public abstract class BoosterXException7 : Exception
{
	protected internal BoosterXException7()
	{
	}

	protected internal BoosterXException7(string value)
		: base(value)
	{
	}

	protected internal BoosterXException7(string value, Exception exception)
		: base(value, exception)
	{
	}
}
