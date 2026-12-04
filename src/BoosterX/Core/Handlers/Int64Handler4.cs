using System;
using System.Threading;

namespace BoosterX.Core;

internal sealed class Int64Handler4
{
	private DateTimeManager4 _dateTimeManager4 = CreateDateTimeManager4(0L, 0L, UnavailableMode.Unavailable, DateTime.UtcNow);

	private long _length;

	private long _length2;

	internal DateTimeManager4 GetDateTimeManager4()
	{
		return Volatile.Read(ref _dateTimeManager4);
	}

	internal long CalculateValue(DateTime timestamp)
	{
		long num = Interlocked.Increment(ref _length);
		Interlocked.Exchange(ref _dateTimeManager4, CreateDateTimeManager4(num, Volatile.Read(ref _length2), UnavailableMode.Initializing, timestamp));
		return num;
	}

	internal bool TryGetValue(long value, SingleManager6 singleManager6, DateTime timestamp, DateTime timestamp2, out DateTimeManager4 dateTimeManager4)
	{
		if (singleManager6 == null)
		{
			throw new ArgumentNullException("values");
		}
		DateTimeManager4 dateTimeManager5 = new DateTimeManager4();
		dateTimeManager5.SetNumber(value);
		dateTimeManager5.SetNumberInt64(Interlocked.Increment(ref _length2));
		dateTimeManager5.SetDateTime(timestamp);
		dateTimeManager5.SetDateTime2(timestamp2);
		dateTimeManager5.SetUnavailableMode((!singleManager6.GetNullable().HasValue || !singleManager6.GetNullable2().HasValue || !singleManager6.GetNullable4().HasValue) ? UnavailableMode.Partial : UnavailableMode.Success);
		dateTimeManager5.SetSingle(singleManager6.GetNullable());
		dateTimeManager5.SetSingle2(singleManager6.GetNullable2());
		dateTimeManager5.SetSingle3(singleManager6.GetNullable3());
		dateTimeManager5.SetSingle4(singleManager6.GetNullable4());
		dateTimeManager5.SetSingle5(singleManager6.GetNullable5());
		dateTimeManager5.SetSingle6(singleManager6.GetNullable6());
		dateTimeManager5.SetSingle7(singleManager6.GetNullable7());
		dateTimeManager5.SetSingle8(singleManager6.GetNullable8());
		DateTimeManager4 dateTimeManager6 = dateTimeManager5;
		if (IsValidInt642(value, dateTimeManager6))
		{
			dateTimeManager4 = dateTimeManager6;
			return true;
		}
		dateTimeManager4 = GetDateTimeManager4();
		return false;
	}

	internal bool IsValidInt64(long value, string text, DateTime timestamp)
	{
		DateTimeManager4 dateTimeManager;
		DateTimeManager4 value2;
		do
		{
			dateTimeManager = GetDateTimeManager4();
			if (dateTimeManager.GetNumber() == value)
			{
				value2 = ResolveDateTimeManager4(dateTimeManager, UnavailableMode.Failed, text, timestamp);
				continue;
			}
			return false;
		}
		while (Interlocked.CompareExchange(ref _dateTimeManager4, value2, dateTimeManager) != dateTimeManager);
		return true;
	}

	internal long CalculateValueDateTime(DateTime timestamp)
	{
		long num = Interlocked.Increment(ref _length);
		Interlocked.Exchange(ref _dateTimeManager4, CreateDateTimeManager4(num, Volatile.Read(ref _length2), UnavailableMode.Closed, timestamp));
		return num;
	}

	private bool IsValidInt642(long value, DateTimeManager4 dateTimeManager4)
	{
		DateTimeManager4 dateTimeManager5;
		do
		{
			dateTimeManager5 = GetDateTimeManager4();
			if (dateTimeManager5.GetNumber() != value)
			{
				return false;
			}
		}
		while (Interlocked.CompareExchange(ref _dateTimeManager4, dateTimeManager4, dateTimeManager5) != dateTimeManager5);
		return true;
	}

	private static DateTimeManager4 ResolveDateTimeManager4(DateTimeManager4 dateTimeManager4, UnavailableMode unavailableMode, string text2, DateTime timestamp)
	{
		DateTimeManager4 dateTimeManager5 = new DateTimeManager4();
		dateTimeManager5.SetNumber(dateTimeManager4.GetNumber());
		dateTimeManager5.SetNumberInt64(dateTimeManager4.GetNumber2());
		dateTimeManager5.SetDateTime(dateTimeManager4.GetNullable());
		dateTimeManager5.SetDateTime2(timestamp);
		dateTimeManager5.SetUnavailableMode(unavailableMode);
		dateTimeManager5.SetText(text2);
		dateTimeManager5.SetSingle(dateTimeManager4.GetNullable2());
		dateTimeManager5.SetSingle2(dateTimeManager4.GetNullable3());
		dateTimeManager5.SetSingle3(dateTimeManager4.GetNullable4());
		dateTimeManager5.SetSingle4(dateTimeManager4.GetNullable5());
		dateTimeManager5.SetSingle5(dateTimeManager4.GetNullable6());
		dateTimeManager5.SetSingle6(dateTimeManager4.GetNullable7());
		dateTimeManager5.SetSingle7(dateTimeManager4.GetNullable8());
		dateTimeManager5.SetSingle8(dateTimeManager4.GetNullable9());
		return dateTimeManager5;
	}

	private static DateTimeManager4 CreateDateTimeManager4(long value, long count, UnavailableMode unavailableMode, DateTime timestamp)
	{
		DateTimeManager4 dateTimeManager = new DateTimeManager4();
		dateTimeManager.SetNumber(value);
		dateTimeManager.SetNumberInt64(count);
		dateTimeManager.SetDateTime2(timestamp);
		dateTimeManager.SetUnavailableMode(unavailableMode);
		return dateTimeManager;
	}
}
