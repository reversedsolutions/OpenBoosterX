using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SourcesModel3
{
	private DateTimeOffset _dateTimeOffset;

	private DateTimeOffset _dateTimeOffset2;

	private TimeSpan _timeSpan;

	private TimeSpan _timeSpan2;

	private TimeSpan _timeSpan3;

	private ErrorModel2 _errorModel2;

	private IReadOnlyList<CoresModel3> _items = Array.Empty<CoresModel3>();

	private int _number;

	private int _number2;

	private int _number3;

	private int _number4;

	private int _number5;

	private ReasonModel _reasonModel;

	public IReadOnlyList<ReasonModel11> Sources { get; set; } = Array.Empty<ReasonModel11>();


	public DateTimeOffset GetDateTimeOffset()
	{
		return _dateTimeOffset;
	}

	public void SetDateTimeOffset(DateTimeOffset timestamp)
	{
		_dateTimeOffset = timestamp;
	}

	public DateTimeOffset GetDateTimeOffset2()
	{
		return _dateTimeOffset2;
	}

	public void SetDateTimeOffset2(DateTimeOffset timestamp)
	{
		_dateTimeOffset2 = timestamp;
	}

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

	public ErrorModel2 GetErrorModel2()
	{
		return _errorModel2;
	}

	public void SetErrorModel2(ErrorModel2 errorModel2)
	{
		_errorModel2 = errorModel2;
	}

	public IReadOnlyList<CoresModel3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCoresModel3(IReadOnlyList<CoresModel3> items)
	{
		_items = items;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public int GetNumber4()
	{
		return _number4;
	}

	public void SetNumber3(int value)
	{
		_number4 = value;
	}

	public int GetNumber5()
	{
		return _number5;
	}

	public void SetNumber4(int value)
	{
		_number5 = value;
	}

	public ReasonModel GetReasonModel()
	{
		return _reasonModel;
	}

	public void SetReasonModel(ReasonModel reasonModel)
	{
		_reasonModel = reasonModel;
	}
}
