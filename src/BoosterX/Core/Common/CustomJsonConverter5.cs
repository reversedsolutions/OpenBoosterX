using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter5 : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		if (!(target is Version))
		{
			throw new PathModel3("Expected Version object value");
		}
		topModel.ApplyDateTime(target.ToString());
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			return null;
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.String)
		{
			try
			{
				return new Version((string)jsonTextReader.Value);
			}
			catch (Exception exception)
			{
				throw PathModel3.CreateJsonTextReader(jsonTextReader, "Error parsing version string: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.Value), exception);
			}
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected token or value when parsing version. Token: {0}, Value: {1}".FormatTextString(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken(), jsonTextReader.Value));
	}

	public override bool CanConvert(Type type)
	{
		return type == typeof(Version);
	}
}
