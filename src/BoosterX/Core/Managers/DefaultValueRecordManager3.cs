using System;

namespace BoosterX.Core;

internal sealed class DefaultValueRecordManager3
{
	private DefaultValueRecord4 _defaultValueRecord4;

	private DateTimeOffset _dateTimeOffset = CoreUtility33.Timestamp;

	private TimeSpan _timeSpan = TimeSpan.Zero;

	private string _text = string.Empty;

	public DefaultValueRecord4 GetDefaultValueRecord4()
	{
		return _defaultValueRecord4;
	}

	public void SetDefaultValueRecord4(DefaultValueRecord4 defaultValueRecord4)
	{
		_defaultValueRecord4 = defaultValueRecord4;
	}

	public DateTimeOffset GetDateTimeOffset()
	{
		return _dateTimeOffset;
	}

	public void SetDateTimeOffset(DateTimeOffset timestamp)
	{
		_dateTimeOffset = timestamp;
	}

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
