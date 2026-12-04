using System;

namespace BoosterX.Core;

internal sealed class BoosterXException16 : Exception
{
	private readonly bool _flag;

	public BoosterXException16(string value, bool flag, Exception exception)
		: base(value, exception)
	{
		_flag = flag;
	}

	internal bool GetFlag()
	{
		return _flag;
	}
}
