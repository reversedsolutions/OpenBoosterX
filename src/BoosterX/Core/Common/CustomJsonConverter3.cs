using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter3 : JsonConverter3
{
	[SpecialName]
	public override bool CanExecute()
	{
		return false;
	}

	public override bool CanConvert(Type type)
	{
		return type == typeof(List<string>);
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.String)
		{
			return (((string)jsonTextReader.Value) ?? string.Empty).Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select((string value3) => value3.Trim()).Where((string value4) => value4.Length > 0)
				.ToList();
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
		{
			return JArray.Create9(jsonTextReader).Compute2<string>().Where((string value5) => !string.IsNullOrWhiteSpace(value5))
				.Select((string value6) => value6.Trim())
				.ToList();
		}
		if (jsonTextReader.GetJsonToken() != JsonToken.Null)
		{
			throw new PathModel3("enabled_tests must be a string or an array.");
		}
		return new List<string>();
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		throw new NotSupportedException();
	}
}
