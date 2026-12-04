using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter8 : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		ValueModel11 valueModel = (ValueModel11)target;
		if (topModel is BinaryWriterManagerTopModel binaryWriterManagerTopModel)
		{
			binaryWriterManagerTopModel.ApplyByte(valueModel.Value);
		}
		else
		{
			topModel.ApplyDateTime(valueModel.Value);
		}
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() != JsonToken.Bytes)
		{
			throw new PathModel3("Expected Bytes but got {0}.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		}
		return new ValueModel11((byte[])jsonTextReader.Value);
	}

	public override bool CanConvert(Type type)
	{
		return type == typeof(ValueModel11);
	}
}
