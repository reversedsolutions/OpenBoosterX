using System;

namespace BoosterX.Core;

internal sealed class TimeSpanManager4
{
	private TimeSpan _timeSpan = TimeSpan.FromSeconds(15.0);

	private TimeSpan _timeSpan2 = TimeSpan.FromSeconds(3.0);

	private TimeSpan _timeSpan3 = TimeSpan.FromMinutes(5.0);

	private TimeSpan _timeSpan4 = TimeSpan.FromSeconds(4.0);

	private TimeSpan _timeSpan5 = TimeSpan.FromSeconds(12.0);

	private TimeSpan _timeSpan6 = TimeSpan.FromSeconds(25.0);

	private TimeSpan _timeSpan7 = TimeSpan.FromSeconds(15.0);

	private TimeSpan _timeSpan8 = TimeSpan.FromSeconds(30.0);

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	public TimeSpan GetTimeSpan2()
	{
		return _timeSpan2;
	}

	public void SetTimeSpan2(TimeSpan timeout)
	{
		_timeSpan2 = timeout;
	}

	public TimeSpan GetTimeSpan3()
	{
		return _timeSpan3;
	}

	public void SetTimeSpan3(TimeSpan timeout)
	{
		_timeSpan3 = timeout;
	}

	public TimeSpan GetTimeSpan4()
	{
		return _timeSpan4;
	}

	public void SetTimeSpan4(TimeSpan timeout)
	{
		_timeSpan4 = timeout;
	}

	public TimeSpan GetTimeSpan5()
	{
		return _timeSpan5;
	}

	public void SetTimeSpan5(TimeSpan timeout)
	{
		_timeSpan5 = timeout;
	}

	public TimeSpan GetTimeSpan6()
	{
		return _timeSpan6;
	}

	public void SetTimeSpan6(TimeSpan timeout)
	{
		_timeSpan6 = timeout;
	}

	public TimeSpan GetTimeSpan7()
	{
		return _timeSpan7;
	}

	public void SetTimeSpan7(TimeSpan timeout)
	{
		_timeSpan7 = timeout;
	}

	public TimeSpan GetTimeSpan8()
	{
		return _timeSpan8;
	}

	public void SetTimeSpan8(TimeSpan timeout)
	{
		_timeSpan8 = timeout;
	}
}
