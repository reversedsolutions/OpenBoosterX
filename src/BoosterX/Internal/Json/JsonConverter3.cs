using System;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

public abstract class JsonConverter3
{
	protected internal JsonConverter3()
	{
	}

	public abstract void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer);

	public abstract object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer);

	public abstract bool CanConvert(Type type);

	public virtual bool CanExecute2()
	{
		return true;
	}

	public virtual bool CanExecute()
	{
		return true;
	}
}
