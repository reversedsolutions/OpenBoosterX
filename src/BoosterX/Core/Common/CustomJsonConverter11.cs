using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Runtime.CompilerServices;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter11 : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		return Compute(jsonTextReader);
	}

	private object Compute(JsonTextReader jsonTextReader)
	{
		if (!jsonTextReader.Validate4())
		{
			throw PathModel3.Create(jsonTextReader, "Unexpected end when reading ExpandoObject.");
		}
		switch (jsonTextReader.GetJsonToken())
		{
		default:
			if (JsonTokenHelper.IsValidJsonToken3(jsonTextReader.GetJsonToken()))
			{
				return jsonTextReader.Value;
			}
			throw PathModel3.Create(jsonTextReader, "Unexpected token when converting ExpandoObject: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		case JsonToken.StartArray:
			return ComputeJsonTextReader(jsonTextReader);
		case JsonToken.StartObject:
			return Compute2(jsonTextReader);
		}
	}

	private object ComputeJsonTextReader(JsonTextReader jsonTextReader)
	{
		IList<object> list = new List<object>();
		while (jsonTextReader.Validate())
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.Comment:
				continue;
			case JsonToken.EndArray:
				return list;
			}
			object item = Compute(jsonTextReader);
			list.Add(item);
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected end when reading ExpandoObject.");
	}

	private object Compute2(JsonTextReader jsonTextReader)
	{
		IDictionary<string, object> dictionary = new ExpandoObject();
		while (jsonTextReader.Validate())
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.PropertyName:
			{
				string key = jsonTextReader.Value.ToString();
				if (jsonTextReader.Validate())
				{
					object value = Compute(jsonTextReader);
					dictionary[key] = value;
					break;
				}
				throw PathModel3.Create(jsonTextReader, "Unexpected end when reading ExpandoObject.");
			}
			case JsonToken.EndObject:
				return dictionary;
			}
		}
		throw PathModel3.Create(jsonTextReader, "Unexpected end when reading ExpandoObject.");
	}

	public override bool CanConvert(Type type)
	{
		return type == typeof(ExpandoObject);
	}

	[SpecialName]
	public override bool CanExecute()
	{
		return false;
	}
}
