using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class DateTimeStylesCustomJsonConverter4 : CustomJsonConverter4
{
	private DateTimeStyles _dateTimeStyles = DateTimeStyles.RoundtripKind;

	private string _name;

	private CultureInfo _cultureInfo;

	public string Name
	{
		get
		{
			return _name ?? string.Empty;
		}
		set
		{
			_name = (StringUtils.Validate(value) ? null : value);
		}
	}

	public DateTimeStyles GetDateTimeStyles()
	{
		return _dateTimeStyles;
	}

	public void SetDateTimeStyles(DateTimeStyles dateTimeStyles)
	{
		_dateTimeStyles = dateTimeStyles;
	}

	public CultureInfo GetCultureInfo()
	{
		return _cultureInfo ?? CultureInfo.CurrentCulture;
	}

	public void SetCultureInfo(CultureInfo formatProvider)
	{
		_cultureInfo = formatProvider;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		string value;
		if (target is DateTime dateTime)
		{
			if ((_dateTimeStyles & DateTimeStyles.AdjustToUniversal) == DateTimeStyles.AdjustToUniversal || (_dateTimeStyles & DateTimeStyles.AssumeUniversal) == DateTimeStyles.AssumeUniversal)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			value = dateTime.ToString(_name ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK", GetCultureInfo());
		}
		else
		{
			if (!(target is DateTimeOffset dateTimeOffset))
			{
				throw new PathModel3("Unexpected value when converting date. Expected DateTime or DateTimeOffset, got {0}.".FormatText(CultureInfo.InvariantCulture, ReflectionUtils.ResolveType(target)));
			}
			if ((_dateTimeStyles & DateTimeStyles.AdjustToUniversal) == DateTimeStyles.AdjustToUniversal || (_dateTimeStyles & DateTimeStyles.AssumeUniversal) == DateTimeStyles.AssumeUniversal)
			{
				dateTimeOffset = dateTimeOffset.ToUniversalTime();
			}
			value = dateTimeOffset.ToString(_name ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK", GetCultureInfo());
		}
		topModel.ApplyDateTime(value);
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		bool flag = ReflectionUtils.IsValidType3(type);
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			if (!flag)
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert null value to {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
			return null;
		}
		Type type2 = (flag ? Nullable.GetUnderlyingType(type) : type);
		if (jsonTextReader.GetJsonToken() == JsonToken.Date)
		{
			if (type2 == typeof(DateTimeOffset))
			{
				if (!(jsonTextReader.Value is DateTimeOffset))
				{
					return new DateTimeOffset((DateTime)jsonTextReader.Value);
				}
				return jsonTextReader.Value;
			}
			if (jsonTextReader.Value is DateTimeOffset dateTimeOffset)
			{
				return dateTimeOffset.DateTime;
			}
			return jsonTextReader.Value;
		}
		if (jsonTextReader.GetJsonToken() != JsonToken.String)
		{
			throw PathModel3.Create(jsonTextReader, "Unexpected token parsing date. Expected String, got {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		string text = jsonTextReader.Value?.ToString();
		if (StringUtils.Validate(text) && flag)
		{
			return null;
		}
		if (type2 == typeof(DateTimeOffset))
		{
			if (!StringUtils.Validate(_name))
			{
				return DateTimeOffset.ParseExact(text, _name, GetCultureInfo(), _dateTimeStyles);
			}
			return DateTimeOffset.Parse(text, GetCultureInfo(), _dateTimeStyles);
		}
		if (!StringUtils.Validate(_name))
		{
			return DateTime.ParseExact(text, _name, GetCultureInfo(), _dateTimeStyles);
		}
		return DateTime.Parse(text, GetCultureInfo(), _dateTimeStyles);
	}
}
