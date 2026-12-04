using System;
using System.Globalization;
using System.IO;
using System.Xml;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class DateTimeExtensions2
{
	internal static readonly long _length;

	private static readonly int[] _values;

	private static readonly int[] _values2;

	static DateTimeExtensions2()
	{
		_length = 621355968000000000L;
		_values = new int[13]
		{
			0, 31, 59, 90, 120, 151, 181, 212, 243, 273,
			304, 334, 365
		};
		_values2 = new int[13]
		{
			0, 31, 60, 91, 121, 152, 182, 213, 244, 274,
			305, 335, 366
		};
	}

	public static TimeSpan ResolveTimeSpan(this DateTime timestamp)
	{
		return TimeZoneInfo.Local.GetUtcOffset(timestamp);
	}

	public static XmlDateTimeSerializationMode ResolveXmlDateTimeSerializationMode(DateTimeKind dateTimeKind)
	{
		return dateTimeKind switch
		{
			DateTimeKind.Unspecified => XmlDateTimeSerializationMode.Unspecified, 
			DateTimeKind.Utc => XmlDateTimeSerializationMode.Utc, 
			DateTimeKind.Local => XmlDateTimeSerializationMode.Local, 
			_ => throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("kind", dateTimeKind, "Unexpected DateTimeKind value."), 
		};
	}

	internal static DateTime ResolveDateTime(DateTime timestamp, JsonTextReaderKind2 jsonTextReaderKind2)
	{
		switch (jsonTextReaderKind2)
		{
		default:
			throw new ArgumentException("Invalid date time handling value.");
		case (JsonTextReaderKind2)0:
			timestamp = ResolveDateTime2(timestamp);
			break;
		case (JsonTextReaderKind2)1:
			timestamp = ResolveDateTime3(timestamp);
			break;
		case (JsonTextReaderKind2)2:
			timestamp = new DateTime(timestamp.Ticks, DateTimeKind.Unspecified);
			break;
		case (JsonTextReaderKind2)3:
			break;
		}
		return timestamp;
	}

	private static DateTime ResolveDateTime2(DateTime timestamp)
	{
		return timestamp.Kind switch
		{
			DateTimeKind.Unspecified => new DateTime(timestamp.Ticks, DateTimeKind.Local), 
			DateTimeKind.Utc => timestamp.ToLocalTime(), 
			DateTimeKind.Local => timestamp, 
			_ => timestamp, 
		};
	}

	private static DateTime ResolveDateTime3(DateTime timestamp)
	{
		return timestamp.Kind switch
		{
			DateTimeKind.Unspecified => new DateTime(timestamp.Ticks, DateTimeKind.Utc), 
			DateTimeKind.Utc => timestamp, 
			DateTimeKind.Local => timestamp.ToUniversalTime(), 
			_ => timestamp, 
		};
	}

	private static long CalculateValue(DateTime timestamp)
	{
		if (timestamp.Kind == DateTimeKind.Utc)
		{
			return timestamp.Ticks;
		}
		return CalculateValueDateTime(timestamp, timestamp.ResolveTimeSpan());
	}

	private static long CalculateValueDateTime(DateTime timestamp, TimeSpan timeout)
	{
		if (timestamp.Kind != DateTimeKind.Utc && !(timestamp == DateTime.MaxValue) && !(timestamp == DateTime.MinValue))
		{
			long num = timestamp.Ticks - timeout.Ticks;
			if (num > 3155378975999999999L)
			{
				return 3155378975999999999L;
			}
			if (num < 0L)
			{
				return 0L;
			}
			return num;
		}
		return timestamp.Ticks;
	}

	internal static long CalculateValue2(DateTime timestamp, TimeSpan timeout)
	{
		return CalculateValueInt64(CalculateValueDateTime(timestamp, timeout));
	}

	internal static long CalculateValue3(DateTime timestamp)
	{
		return CalculateValue4(timestamp, flag: true);
	}

	internal static long CalculateValue4(DateTime timestamp, bool flag)
	{
		return CalculateValueInt64(flag ? CalculateValue(timestamp) : timestamp.Ticks);
	}

	private static long CalculateValueInt64(long value)
	{
		return (value - _length) / 10000L;
	}

	internal static DateTime CreateDateTime(long value)
	{
		return new DateTime(value * 10000L + _length, DateTimeKind.Utc);
	}

	internal static bool TryGetValue(LengthRecord2 lengthRecord2, JsonTextReaderKind2 jsonTextReaderKind2, out DateTime timestamp)
	{
		Int32Data2 int32Data = default(Int32Data2);
		if (!int32Data.IsValidChar(lengthRecord2.GetChar(), lengthRecord2.GetNumber(), lengthRecord2.Length))
		{
			timestamp = default(DateTime);
			return false;
		}
		DateTime timestamp2 = ResolveDateTimeInt32Data2(int32Data);
		switch (int32Data.BoosterXOptionKind30)
		{
		case (BoosterXOptionKind30)1:
			timestamp2 = new DateTime(timestamp2.Ticks, DateTimeKind.Utc);
			break;
		case (BoosterXOptionKind30)2:
		{
			TimeSpan timeSpan2 = new TimeSpan(int32Data.Count8, int32Data.Count9, 0);
			long num = timestamp2.Ticks + timeSpan2.Ticks;
			if (num <= DateTime.MaxValue.Ticks)
			{
				timestamp2 = new DateTime(num, DateTimeKind.Utc).ToLocalTime();
				break;
			}
			num += timestamp2.ResolveTimeSpan().Ticks;
			if (num > DateTime.MaxValue.Ticks)
			{
				num = DateTime.MaxValue.Ticks;
			}
			timestamp2 = new DateTime(num, DateTimeKind.Local);
			break;
		}
		case (BoosterXOptionKind30)3:
		{
			TimeSpan timeSpan = new TimeSpan(int32Data.Count8, int32Data.Count9, 0);
			long num = timestamp2.Ticks - timeSpan.Ticks;
			if (num >= DateTime.MinValue.Ticks)
			{
				timestamp2 = new DateTime(num, DateTimeKind.Utc).ToLocalTime();
				break;
			}
			num += timestamp2.ResolveTimeSpan().Ticks;
			if (num < DateTime.MinValue.Ticks)
			{
				num = DateTime.MinValue.Ticks;
			}
			timestamp2 = new DateTime(num, DateTimeKind.Local);
			break;
		}
		}
		timestamp = ResolveDateTime(timestamp2, jsonTextReaderKind2);
		return true;
	}

	internal static bool TryGetValueLengthRecord2(LengthRecord2 lengthRecord2, out DateTimeOffset timestamp)
	{
		Int32Data2 int32Data = default(Int32Data2);
		if (!int32Data.IsValidChar(lengthRecord2.GetChar(), lengthRecord2.GetNumber(), lengthRecord2.Length))
		{
			timestamp = default(DateTimeOffset);
			return false;
		}
		DateTime dateTime = ResolveDateTimeInt32Data2(int32Data);
		TimeSpan offset = int32Data.BoosterXOptionKind30 switch
		{
			(BoosterXOptionKind30)1 => new TimeSpan(0L), 
			(BoosterXOptionKind30)2 => new TimeSpan(-int32Data.Count8, -int32Data.Count9, 0), 
			(BoosterXOptionKind30)3 => new TimeSpan(int32Data.Count8, int32Data.Count9, 0), 
			_ => TimeZoneInfo.Local.GetUtcOffset(dateTime), 
		};
		long num = dateTime.Ticks - offset.Ticks;
		if (num >= 0L && num <= 3155378975999999999L)
		{
			timestamp = new DateTimeOffset(dateTime, offset);
			return true;
		}
		timestamp = default(DateTimeOffset);
		return false;
	}

	private static DateTime ResolveDateTimeInt32Data2(Int32Data2 int32Data2)
	{
		bool flag;
		if (int32Data2.Count4 == 24)
		{
			flag = true;
			int32Data2.Count4 = 0;
		}
		else
		{
			flag = false;
		}
		DateTime result = new DateTime(int32Data2.Count, int32Data2.Count2, int32Data2.Count3, int32Data2.Count4, int32Data2.Count5, int32Data2.Count6).AddTicks(int32Data2.Count7);
		if (flag)
		{
			result = result.AddDays(1.0);
		}
		return result;
	}

	internal static bool IsDigitsOnly(LengthRecord2 lengthRecord2, JsonTextReaderKind2 jsonTextReaderKind2, string text2, CultureInfo formatProvider, out DateTime timestamp)
	{
		if (lengthRecord2.Length > 0)
		{
			int number = lengthRecord2.GetNumber();
			if (lengthRecord2[number] == '/')
			{
				if (lengthRecord2.Length >= 9 && lengthRecord2.IsValidLengthRecord2("/Date(") && lengthRecord2.IsValidLengthRecord22(")/") && TryGetValue3(lengthRecord2, jsonTextReaderKind2, out timestamp))
				{
					return true;
				}
			}
			else if (lengthRecord2.Length >= 19 && lengthRecord2.Length <= 40 && char.IsDigit(lengthRecord2[number]) && lengthRecord2[number + 10] == 'T' && TryGetValue(lengthRecord2, jsonTextReaderKind2, out timestamp))
			{
				return true;
			}
			if (!StringUtils.Validate(text2) && TryGetValueString(lengthRecord2.ToString(), jsonTextReaderKind2, text2, formatProvider, out timestamp))
			{
				return true;
			}
		}
		timestamp = default(DateTime);
		return false;
	}

	internal static bool IsDigitsOnlyString(string value, JsonTextReaderKind2 jsonTextReaderKind2, string text2, CultureInfo formatProvider, out DateTime timestamp)
	{
		if (value.Length > 0)
		{
			if (value[0] == '/')
			{
				if (value.Length >= 9 && value.StartsWith("/Date(", StringComparison.Ordinal) && value.EndsWith(")/", StringComparison.Ordinal) && TryGetValue3(new LengthRecord2(value.ToCharArray(), 0, value.Length), jsonTextReaderKind2, out timestamp))
				{
					return true;
				}
			}
			else if (value.Length >= 19 && value.Length <= 40 && char.IsDigit(value[0]) && value[10] == 'T' && DateTime.TryParseExact(value, "yyyy-MM-ddTHH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out timestamp))
			{
				timestamp = ResolveDateTime(timestamp, jsonTextReaderKind2);
				return true;
			}
			if (!StringUtils.Validate(text2) && TryGetValueString(value, jsonTextReaderKind2, text2, formatProvider, out timestamp))
			{
				return true;
			}
		}
		timestamp = default(DateTime);
		return false;
	}

	internal static bool IsDigitsOnlyLengthRecord2(LengthRecord2 lengthRecord2, string text, CultureInfo formatProvider, out DateTimeOffset timestamp)
	{
		if (lengthRecord2.Length > 0)
		{
			int number = lengthRecord2.GetNumber();
			if (lengthRecord2[number] == '/')
			{
				if (lengthRecord2.Length >= 9 && lengthRecord2.IsValidLengthRecord2("/Date(") && lengthRecord2.IsValidLengthRecord22(")/") && TryGetValue4(lengthRecord2, out timestamp))
				{
					return true;
				}
			}
			else if (lengthRecord2.Length >= 19 && lengthRecord2.Length <= 40 && char.IsDigit(lengthRecord2[number]) && lengthRecord2[number + 10] == 'T' && TryGetValueLengthRecord2(lengthRecord2, out timestamp))
			{
				return true;
			}
			if (!StringUtils.Validate(text) && TryGetValue5(lengthRecord2.ToString(), text, formatProvider, out timestamp))
			{
				return true;
			}
		}
		timestamp = default(DateTimeOffset);
		return false;
	}

	internal static bool IsDigitsOnly2(string value, string text, CultureInfo formatProvider, out DateTimeOffset timestamp)
	{
		if (value.Length > 0)
		{
			if (value[0] == '/')
			{
				if (value.Length >= 9 && value.StartsWith("/Date(", StringComparison.Ordinal) && value.EndsWith(")/", StringComparison.Ordinal) && TryGetValue4(new LengthRecord2(value.ToCharArray(), 0, value.Length), out timestamp))
				{
					return true;
				}
			}
			else if (value.Length >= 19 && value.Length <= 40 && char.IsDigit(value[0]) && value[10] == 'T' && DateTimeOffset.TryParseExact(value, "yyyy-MM-ddTHH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out timestamp) && TryGetValueLengthRecord2(new LengthRecord2(value.ToCharArray(), 0, value.Length), out timestamp))
			{
				return true;
			}
			if (!StringUtils.Validate(text) && TryGetValue5(value, text, formatProvider, out timestamp))
			{
				return true;
			}
		}
		timestamp = default(DateTimeOffset);
		return false;
	}

	private static bool TryGetValue2(LengthRecord2 lengthRecord2, out long count, out TimeSpan timeout, out DateTimeKind dateTimeKind)
	{
		dateTimeKind = DateTimeKind.Utc;
		int num = lengthRecord2.CalculateValue('+', 7, lengthRecord2.Length - 8);
		if (num == -1)
		{
			num = lengthRecord2.CalculateValue('-', 7, lengthRecord2.Length - 8);
		}
		if (num != -1)
		{
			dateTimeKind = DateTimeKind.Local;
			if (!TryGetValue6(lengthRecord2, num + lengthRecord2.GetNumber(), out timeout))
			{
				count = 0L;
				return false;
			}
		}
		else
		{
			timeout = TimeSpan.Zero;
			num = lengthRecord2.Length - 2;
		}
		return JToken.TryResolve3(lengthRecord2.GetChar(), 6 + lengthRecord2.GetNumber(), num - 6, out count) == (JTokenResult)1;
	}

	private static bool TryGetValue3(LengthRecord2 lengthRecord2, JsonTextReaderKind2 jsonTextReaderKind2, out DateTime timestamp)
	{
		if (!TryGetValue2(lengthRecord2, out var count, out var _, out var dateTimeKind))
		{
			timestamp = default(DateTime);
			return false;
		}
		DateTime dateTime = CreateDateTime(count);
		switch (dateTimeKind)
		{
		default:
			timestamp = dateTime;
			break;
		case DateTimeKind.Local:
			timestamp = dateTime.ToLocalTime();
			break;
		case DateTimeKind.Unspecified:
			timestamp = DateTime.SpecifyKind(dateTime.ToLocalTime(), DateTimeKind.Unspecified);
			break;
		}
		timestamp = ResolveDateTime(timestamp, jsonTextReaderKind2);
		return true;
	}

	private static bool TryGetValueString(string value, JsonTextReaderKind2 jsonTextReaderKind2, string text2, CultureInfo formatProvider, out DateTime timestamp)
	{
		if (DateTime.TryParseExact(value, text2, formatProvider, DateTimeStyles.RoundtripKind, out var result))
		{
			result = ResolveDateTime(result, jsonTextReaderKind2);
			timestamp = result;
			return true;
		}
		timestamp = default(DateTime);
		return false;
	}

	private static bool TryGetValue4(LengthRecord2 lengthRecord2, out DateTimeOffset timestamp)
	{
		if (!TryGetValue2(lengthRecord2, out var count, out var timeout, out var _))
		{
			timestamp = default(DateTime);
			return false;
		}
		timestamp = new DateTimeOffset(CreateDateTime(count).Add(timeout).Ticks, timeout);
		return true;
	}

	private static bool TryGetValue5(string value, string text, CultureInfo formatProvider, out DateTimeOffset timestamp)
	{
		if (DateTimeOffset.TryParseExact(value, text, formatProvider, DateTimeStyles.RoundtripKind, out var result))
		{
			timestamp = result;
			return true;
		}
		timestamp = default(DateTimeOffset);
		return false;
	}

	private static bool TryGetValue6(LengthRecord2 lengthRecord2, int count, out TimeSpan timeout)
	{
		bool flag = lengthRecord2[count] == '-';
		if (JToken.TryResolveChar(lengthRecord2.GetChar(), count + 1, 2, out var count2) != (JTokenResult)1)
		{
			timeout = default(TimeSpan);
			return false;
		}
		int count3 = 0;
		if (lengthRecord2.Length - count > 5 && JToken.TryResolveChar(lengthRecord2.GetChar(), count + 3, 2, out count3) != (JTokenResult)1)
		{
			timeout = default(TimeSpan);
			return false;
		}
		timeout = TimeSpan.FromHours(count2) + TimeSpan.FromMinutes(count3);
		if (flag)
		{
			timeout = timeout.Negate();
		}
		return true;
	}

	internal static void ApplyTextWriter(TextWriter writer, DateTime timestamp, JsonSerializerResult2 jsonSerializerResult2, string text3, CultureInfo formatProvider)
	{
		if (StringUtils.Validate(text3))
		{
			char[] array = new char[64];
			int count = CalculateValueChar(array, 0, timestamp, null, timestamp.Kind, jsonSerializerResult2);
			writer.Write(array, 0, count);
		}
		else
		{
			writer.Write(timestamp.ToString(text3, formatProvider));
		}
	}

	internal static int CalculateValueChar(char[] chars, int count, DateTime timestamp, TimeSpan? timeout, DateTimeKind dateTimeKind, JsonSerializerResult2 jsonSerializerResult2)
	{
		int num = count;
		if (jsonSerializerResult2 == (JsonSerializerResult2)1)
		{
			TimeSpan timeout2 = timeout ?? timestamp.ResolveTimeSpan();
			long num2 = CalculateValue2(timestamp, timeout2);
			"\\/Date(".CopyTo(0, chars, num, 7);
			num += 7;
			string text = num2.ToString(CultureInfo.InvariantCulture);
			text.CopyTo(0, chars, num, text.Length);
			num += text.Length;
			switch (dateTimeKind)
			{
			case DateTimeKind.Local:
				num = CalculateValue6(chars, num, timeout2, jsonSerializerResult2);
				break;
			case DateTimeKind.Unspecified:
				if (timestamp != DateTime.MaxValue && timestamp != DateTime.MinValue)
				{
					num = CalculateValue6(chars, num, timeout2, jsonSerializerResult2);
				}
				break;
			}
			")\\/".CopyTo(0, chars, num, 3);
			num += 3;
		}
		else
		{
			num = CalculateValue5(chars, num, timestamp);
			switch (dateTimeKind)
			{
			case DateTimeKind.Local:
				num = CalculateValue6(chars, num, timeout ?? timestamp.ResolveTimeSpan(), jsonSerializerResult2);
				break;
			case DateTimeKind.Utc:
				chars[num++] = 'Z';
				break;
			}
		}
		return num;
	}

	internal static int CalculateValue5(char[] chars, int count, DateTime timestamp)
	{
		int num = 19;
		TryResolve(timestamp, out var count2, out var count3, out var count4);
		ApplyChar(chars, count, count2, 4);
		chars[count + 4] = '-';
		ApplyChar(chars, count + 5, count3, 2);
		chars[count + 7] = '-';
		ApplyChar(chars, count + 8, count4, 2);
		chars[count + 10] = 'T';
		ApplyChar(chars, count + 11, timestamp.Hour, 2);
		chars[count + 13] = ':';
		ApplyChar(chars, count + 14, timestamp.Minute, 2);
		chars[count + 16] = ':';
		ApplyChar(chars, count + 17, timestamp.Second, 2);
		int num2 = (int)(timestamp.Ticks % 10000000L);
		if (num2 != 0)
		{
			int num3 = 7;
			while (num2 % 10 == 0)
			{
				num3--;
				num2 /= 10;
			}
			chars[count + 19] = '.';
			ApplyChar(chars, count + 20, num2, num3);
			num += num3 + 1;
		}
		return count + num;
	}

	private static void ApplyChar(char[] chars, int count, int count2, int count3)
	{
		while (count3-- != 0)
		{
			chars[count + count3] = (char)(count2 % 10 + 48);
			count2 /= 10;
		}
	}

	internal static int CalculateValue6(char[] chars, int count, TimeSpan timeout, JsonSerializerResult2 jsonSerializerResult2)
	{
		chars[count++] = ((timeout.Ticks >= 0L) ? '+' : '-');
		int count2 = Math.Abs(timeout.Hours);
		ApplyChar(chars, count, count2, 2);
		count += 2;
		if (jsonSerializerResult2 == (JsonSerializerResult2)0)
		{
			chars[count++] = ':';
		}
		int count3 = Math.Abs(timeout.Minutes);
		ApplyChar(chars, count, count3, 2);
		count += 2;
		return count;
	}

	internal static void ApplyTextWriter2(TextWriter writer, DateTimeOffset timestamp, JsonSerializerResult2 jsonSerializerResult2, string text3, CultureInfo formatProvider)
	{
		if (StringUtils.Validate(text3))
		{
			char[] array = new char[64];
			int count = CalculateValueChar(array, 0, (jsonSerializerResult2 == (JsonSerializerResult2)0) ? timestamp.DateTime : timestamp.UtcDateTime, timestamp.Offset, DateTimeKind.Local, jsonSerializerResult2);
			writer.Write(array, 0, count);
		}
		else
		{
			writer.Write(timestamp.ToString(text3, formatProvider));
		}
	}

	private static void TryResolve(DateTime timestamp, out int count, out int count2, out int count3)
	{
		int num = (int)(timestamp.Ticks / 864000000000L);
		int num2 = num / 146097;
		num -= num2 * 146097;
		int num3 = num / 36524;
		if (num3 == 4)
		{
			num3 = 3;
		}
		num -= num3 * 36524;
		int num4 = num / 1461;
		num -= num4 * 1461;
		int num5 = num / 365;
		if (num5 == 4)
		{
			num5 = 3;
		}
		count = num2 * 400 + num3 * 100 + num4 * 4 + num5 + 1;
		num -= num5 * 365;
		int[] array = ((num5 == 3 && (num4 != 24 || num3 == 3)) ? _values2 : _values);
		int i;
		for (i = num >> 6; num >= array[i]; i++)
		{
		}
		count2 = i;
		count3 = num - array[i - 1] + 1;
	}
}
