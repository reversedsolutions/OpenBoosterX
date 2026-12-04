using System;

namespace BoosterX.Core;

internal sealed class DateTimeEntry
{
	private DateTime _dateTime;

	private long? _nullable;

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	public void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	public long? GetNullable()
	{
		return _nullable;
	}

	public void SetInt64(long? value)
	{
		_nullable = value;
	}
}
