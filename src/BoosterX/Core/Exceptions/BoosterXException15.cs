using System;

namespace BoosterX.Core;

internal sealed class BoosterXException15 : Exception
{
	public BoosterXException15()
	{
	}

	public BoosterXException15(string value)
		: base(value)
	{
	}

	public BoosterXException15(string value, Exception exception)
		: base(value, exception)
	{
	}
}
