using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StatusModel3
{
	private DateTime _dateTime;

	private DateTime _dateTime2;

	private IReadOnlyList<WorkloadPerformanceModel> _items = Array.Empty<WorkloadPerformanceModel>();

	private string _text;

	private string _text2;

	private bool _flag;

	public PassedMode2 Status { get; set; }

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	public void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	public DateTime GetDateTime2()
	{
		return _dateTime2;
	}

	public void SetDateTime2(DateTime timestamp)
	{
		_dateTime2 = timestamp;
	}

	public IReadOnlyList<WorkloadPerformanceModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetWorkloadPerformanceModel(IReadOnlyList<WorkloadPerformanceModel> items)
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

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public int CalculateValue()
	{
		return 0;
	}

	public TimeSpan GetTimeSpan()
	{
		return GetDateTime2() - GetDateTime();
	}

	public long CreateInt64()
	{
		return GetReadOnlyList().Sum((WorkloadPerformanceModel workloadPerfor3) => workloadPerfor3.CalculationBlocksCompleted);
	}

	public int CreateInt32()
	{
		return GetReadOnlyList().Sum((WorkloadPerformanceModel workloadPerfor4) => workloadPerfor4.CalculationErrorCount);
	}

	public int CreateInt322()
	{
		return GetReadOnlyList().Sum((WorkloadPerformanceModel workloadPerfor5) => workloadPerfor5.WheaEvents.Count);
	}

	public float? GetSingle()
	{
		return GetReadOnlyList().Where((WorkloadPerformanceModel workloadPerfor6) => workloadPerfor6.Telemetry?.MaximumTemperatureCelsius.HasValue ?? false).Select((Func<WorkloadPerformanceModel, float?>)((WorkloadPerformanceModel workloadPerfor7) => workloadPerfor7.Telemetry.MaximumTemperatureCelsius.Value)).Max();
	}

	public double? GetDouble()
	{
		return GetReadOnlyList().Where((WorkloadPerformanceModel workloadPerfor8) => workloadPerfor8.Telemetry?.MaximumSampleGapMilliseconds.HasValue ?? false).Select((Func<WorkloadPerformanceModel, double?>)((WorkloadPerformanceModel workloadPerfor9) => workloadPerfor9.Telemetry.MaximumSampleGapMilliseconds.Value)).Max();
	}
}
