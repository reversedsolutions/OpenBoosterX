using System;

namespace BoosterX.Core;

internal sealed class BoosterXException11 : Exception
{
	private readonly string _name;

	private readonly Exception _exception;

	internal BoosterXException11(string value, Exception exception)
		: base(value, exception)
	{
		_name = value;
		_exception = exception;
	}

	public override string ToString()
	{
		if (_exception != null)
		{
			return $"{_name}\n{_exception}";
		}
		return _name;
	}
}
