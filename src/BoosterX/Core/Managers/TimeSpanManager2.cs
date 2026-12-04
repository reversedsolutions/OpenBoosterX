using System;

namespace BoosterX.Core;

internal sealed class TimeSpanManager2
{
	private TimeSpan _timeSpan;

	private TimeSpan _timeSpan2;

	private int _number;

	private CpuPerformanceStackOption _cpuPerformanceStackOption;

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

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public CpuPerformanceStackOption GetCpuPerformanceStackOption()
	{
		return _cpuPerformanceStackOption;
	}

	public void SetCpuPerformanceStackOption(CpuPerformanceStackOption cpuPerformanceStackOption)
	{
		_cpuPerformanceStackOption = cpuPerformanceStackOption;
	}
}
