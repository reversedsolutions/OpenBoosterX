using System;

namespace BoosterX.Core;

internal sealed class RunIdModel
{
	private DateTimeOffset _dateTimeOffset;

	private long _number;

	public string RunId { get; set; }

	public string Status { get; set; }

	public DateTimeOffset GetDateTimeOffset()
	{
		return _dateTimeOffset;
	}

	public void SetDateTimeOffset(DateTimeOffset timestamp)
	{
		_dateTimeOffset = timestamp;
	}

	public long GetNumber()
	{
		return _number;
	}

	public void SetNumber(long value)
	{
		_number = value;
	}
}
