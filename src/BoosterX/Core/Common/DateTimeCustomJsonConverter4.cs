using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class DateTimeCustomJsonConverter4 : CustomJsonConverter4
{
	internal static readonly DateTime _timestamp = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private bool _flag;

	public DateTimeCustomJsonConverter4()
		: this(enabled: false)
	{
	}

	public DateTimeCustomJsonConverter4(bool enabled)
	{
		SetFlag(enabled);
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		long num;
		if (target is DateTime dateTime)
		{
			num = (long)(dateTime.ToUniversalTime() - _timestamp).TotalSeconds;
		}
		else
		{
			if (!(target is DateTimeOffset dateTimeOffset))
			{
				throw new PathModel3("Expected date object value.");
			}
			num = (long)(dateTimeOffset.ToUniversalTime() - _timestamp).TotalSeconds;
		}
		if (!GetFlag() && num < 0L)
		{
			throw new PathModel3("Cannot convert date value that is before Unix epoch of 00:00:00 UTC on 1 January 1970.");
		}
		topModel.ApplyDateTime(num);
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		bool flag = ReflectionUtils.IsValidType2(type);
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			if (!flag)
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert null value to {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
			return null;
		}
		long result;
		if (jsonTextReader.GetJsonToken() == JsonToken.Integer)
		{
			result = (long)jsonTextReader.Value;
		}
		else
		{
			if (jsonTextReader.GetJsonToken() != JsonToken.String)
			{
				throw PathModel3.Create(jsonTextReader, "Unexpected token parsing date. Expected Integer or String, got {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
			}
			if (!long.TryParse((string)jsonTextReader.Value, out result))
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert invalid value to {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
		}
		if (!GetFlag() && result < 0L)
		{
			throw PathModel3.Create(jsonTextReader, "Cannot convert value that is before Unix epoch of 00:00:00 UTC on 1 January 1970 to {0}.".FormatText(CultureInfo.InvariantCulture, type));
		}
		DateTime dateTime = _timestamp.AddSeconds(result);
		if ((flag ? Nullable.GetUnderlyingType(type) : type) == typeof(DateTimeOffset))
		{
			return new DateTimeOffset(dateTime, TimeSpan.Zero);
		}
		return dateTime;
	}
}
