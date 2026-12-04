using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CoresModel3
{
	private DateTimeOffset _dateTimeOffset;

	private TimeSpan _timeSpan;

	private double? _nullable;

	private Guid? _nullable2;

	private Guid? _nullable3;

	private bool? _nullable4;

	private IReadOnlyList<IdModel3> _items = Array.Empty<IdModel3>();

	private string _text;

	private CpuPerformanceStackOption _cpuPerformanceStackOption;

	public IReadOnlyList<UInt16Manager> Cores { get; set; } = Array.Empty<UInt16Manager>();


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

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetDouble(double? value)
	{
		_nullable = value;
	}

	public Guid? GetNullable2()
	{
		return _nullable2;
	}

	public void SetGuid(Guid? id)
	{
		_nullable2 = id;
	}

	public Guid? GetNullable3()
	{
		return _nullable3;
	}

	public void SetGuid2(Guid? id)
	{
		_nullable3 = id;
	}

	public bool? GetNullable4()
	{
		return _nullable4;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable4 = enabled;
	}

	public IReadOnlyList<IdModel3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetIdModel3(IReadOnlyList<IdModel3> items)
	{
		_items = items;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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
