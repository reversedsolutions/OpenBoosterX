using System;

namespace BoosterX.Core;

public sealed class BoosterXException9 : Exception
{
	internal BoosterXException9(string value)
		: base(value)
	{
	}

	internal BoosterXException9()
		: this("Cannot perform action because the client has not been initialized yet or has been deinitialized.")
	{
	}
}
