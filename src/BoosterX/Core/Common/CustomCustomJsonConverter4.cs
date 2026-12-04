using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomCustomJsonConverter4 : CustomJsonConverter4
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		long value;
		if (target is DateTime dateTime)
		{
			value = DateTimeExtensions2.CalculateValue3(dateTime.ToUniversalTime());
		}
		else
		{
			if (!(target is DateTimeOffset dateTimeOffset))
			{
				throw new PathModel3("Expected date object value.");
			}
			value = DateTimeExtensions2.CalculateValue3(dateTimeOffset.ToUniversalTime().UtcDateTime);
		}
		topModel.RunAction7("Date");
		topModel.ApplyDateTime(value);
		topModel.RunAction8();
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			if (!ReflectionUtils.IsValidType2(type))
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert null value to {0}.".FormatText(CultureInfo.InvariantCulture, type));
			}
			return null;
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.StartConstructor && string.Equals(jsonTextReader.Value?.ToString(), "Date", StringComparison.Ordinal))
		{
			if (!JsonSerializerResultHelper.TryGetValue(jsonTextReader, out var timestamp, out var text))
			{
				throw PathModel3.Create(jsonTextReader, text);
			}
			if ((ReflectionUtils.IsValidType3(type) ? Nullable.GetUnderlyingType(type) : type) == typeof(DateTimeOffset))
			{
				return new DateTimeOffset(timestamp);
			}
			return timestamp;
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected token or value when parsing date. Token: {0}, Value: {1}".FormatTextString(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken(), jsonTextReader.Value));
	}
}
