using System;
using System.Runtime.CompilerServices;
using BoosterX.Core;
using Newtonsoft.Json;

namespace BoosterX.Internal.Json;

internal abstract class JsonConverter2<T> : JsonConverter3
{
	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			return null;
		}
		T val = ProcessType(type);
		if (val == null)
		{
			throw new PathModel3("No object created.");
		}
		jsonSerializer.ApplyJsonTextReader2(jsonTextReader, val);
		return val;
	}

	public abstract T ProcessType(Type type);

	public override bool CanConvert(Type type)
	{
		return typeof(T).IsAssignableFrom(type);
	}

	[SpecialName]
	public override bool CanExecute()
	{
		return false;
	}
}
