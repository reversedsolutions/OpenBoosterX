using System;
using System.Globalization;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal abstract class JsonConverter<T> : JsonConverter3
{
	public sealed override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (!((target != null) ? (target is T) : ReflectionUtils.IsValidType2(typeof(T))))
		{
			throw new PathModel3("Converter cannot write specified value to JSON. {0} is required.".FormatText(CultureInfo.InvariantCulture, typeof(T)));
		}
		ProcessTopModel(topModel, (T)target, jsonSerializer);
	}

	public abstract void ProcessTopModel(TopModel topModel, T item2, JsonSerializer jsonSerializer);

	public sealed override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		bool flag;
		if (!(flag = obj2 == null) && !(obj2 is T))
		{
			throw new PathModel3("Converter cannot read JSON with the specified existing value. {0} is required.".FormatText(CultureInfo.InvariantCulture, typeof(T)));
		}
		return ProcessJsonTextReader(jsonTextReader, type, flag ? default(T) : ((T)obj2), !flag, jsonSerializer);
	}

	public abstract T ProcessJsonTextReader(JsonTextReader jsonTextReader, Type type, T item3, bool flag3, JsonSerializer jsonSerializer);

	public sealed override bool CanConvert(Type type)
	{
		return typeof(T).IsAssignableFrom(type);
	}
}
