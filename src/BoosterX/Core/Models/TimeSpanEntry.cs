using System;

namespace BoosterX.Core;

internal sealed class TimeSpanEntry
{
	private TimeSpan? _timeout;

	private bool _flag;

	public TimeSpan? GetNullable()
	{
		return _timeout;
	}

	public void SetNullable(TimeSpan? timeout)
	{
		_timeout = timeout;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
