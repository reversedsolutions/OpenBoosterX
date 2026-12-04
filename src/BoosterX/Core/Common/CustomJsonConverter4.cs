using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal abstract class CustomJsonConverter4 : JsonConverter3
{
	protected internal CustomJsonConverter4()
	{
	}

	public override bool CanConvert(Type type)
	{
		if (!(type == typeof(DateTime)) && !(type == typeof(DateTime?)))
		{
			if (!(type == typeof(DateTimeOffset)) && !(type == typeof(DateTimeOffset?)))
			{
				return false;
			}
			return true;
		}
		return true;
	}
}
