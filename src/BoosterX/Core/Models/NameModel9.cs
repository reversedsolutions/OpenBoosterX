using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class NameModel9
{
	private TimeSpan _timeSpan;

	private IReadOnlyList<int> _items;

	private KindModel7 _kindModel7;

	private TimeSpanManager _timeSpanManager;

	public string Name { get; set; }

	public TimeSpan GetTimeSpan()
	{
		return _timeSpan;
	}

	public void SetTimeSpan(TimeSpan timeout)
	{
		_timeSpan = timeout;
	}

	public IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	public void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}

	public KindModel7 GetKindModel7()
	{
		return _kindModel7;
	}

	public void SetKindModel7(KindModel7 kindModel7)
	{
		_kindModel7 = kindModel7;
	}

	public TimeSpanManager GetTimeSpanManager()
	{
		return _timeSpanManager;
	}

	public void SetTimeSpanManager(TimeSpanManager timeSpanManager)
	{
		_timeSpanManager = timeSpanManager;
	}
}
