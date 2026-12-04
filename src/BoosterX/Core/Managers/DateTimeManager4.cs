using System;

namespace BoosterX.Core;

internal sealed class DateTimeManager4
{
	private long _number;

	private long _number2;

	private DateTime? _timestamp;

	private DateTime _dateTime;

	private UnavailableMode _unavailableMode;

	private string _text;

	private float? _nullable2;

	private float? _nullable3;

	private float? _nullable4;

	private float? _nullable5;

	private float? _nullable6;

	private float? _nullable7;

	private float? _nullable8;

	private float? _nullable9;

	internal long GetNumber()
	{
		return _number;
	}

	internal void SetNumber(long value)
	{
		_number = value;
	}

	internal long GetNumber2()
	{
		return _number2;
	}

	internal void SetNumberInt64(long value)
	{
		_number2 = value;
	}

	internal DateTime? GetNullable()
	{
		return _timestamp;
	}

	internal void SetDateTime(DateTime? timestamp)
	{
		_timestamp = timestamp;
	}

	internal DateTime GetDateTime()
	{
		return _dateTime;
	}

	internal void SetDateTime2(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	internal UnavailableMode GetUnavailableMode()
	{
		return _unavailableMode;
	}

	internal void SetUnavailableMode(UnavailableMode unavailableMode)
	{
		_unavailableMode = unavailableMode;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}

	internal float? GetNullable2()
	{
		return _nullable2;
	}

	internal void SetSingle(float? value)
	{
		_nullable2 = value;
	}

	internal float? GetNullable3()
	{
		return _nullable3;
	}

	internal void SetSingle2(float? value)
	{
		_nullable3 = value;
	}

	internal float? GetNullable4()
	{
		return _nullable4;
	}

	internal void SetSingle3(float? value)
	{
		_nullable4 = value;
	}

	internal float? GetNullable5()
	{
		return _nullable5;
	}

	internal void SetSingle4(float? value)
	{
		_nullable5 = value;
	}

	internal float? GetNullable6()
	{
		return _nullable6;
	}

	internal void SetSingle5(float? value)
	{
		_nullable6 = value;
	}

	internal float? GetNullable7()
	{
		return _nullable7;
	}

	internal void SetSingle6(float? value)
	{
		_nullable7 = value;
	}

	internal float? GetNullable8()
	{
		return _nullable8;
	}

	internal void SetSingle7(float? value)
	{
		_nullable8 = value;
	}

	internal float? GetNullable9()
	{
		return _nullable9;
	}

	internal void SetSingle8(float? value)
	{
		_nullable9 = value;
	}

	internal bool Validate()
	{
		if (GetNullable2().HasValue && GetNullable3().HasValue)
		{
			return GetNullable5().HasValue;
		}
		return false;
	}

	internal double? ResolveDouble(DateTime timestamp)
	{
		if (!GetNullable().HasValue)
		{
			return null;
		}
		return Math.Max(0.0, (timestamp - GetNullable().Value).TotalMilliseconds);
	}
}
