using System;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

public sealed class CustomJsonConverter10 : JsonConverter3
{
	public override bool CanConvert(Type type)
	{
		return type.IsAssignableFrom(typeof(DateTimeOffset));
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		DateTimeOffset dateTimeOffset = default(DateTimeOffset);
		if (jsonTextReader.GetJsonToken() != JsonToken.Null && jsonTextReader.GetJsonToken() == JsonToken.Integer && long.TryParse(jsonTextReader.Value.ToString(), out var result))
		{
			try
			{
				return DateTimeOffset.FromUnixTimeSeconds(result);
			}
			catch (ArgumentOutOfRangeException)
			{
			}
		}
		return dateTimeOffset;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		DateTimeOffset? dateTimeOffset = target as DateTimeOffset?;
		if (dateTimeOffset.HasValue)
		{
			ParentModel.Create2(dateTimeOffset.Value.ToUnixTimeSeconds()).ApplyTopModel2(topModel);
		}
		else
		{
			ParentModel.Create2(target).ApplyTopModel2(topModel);
		}
	}
}
