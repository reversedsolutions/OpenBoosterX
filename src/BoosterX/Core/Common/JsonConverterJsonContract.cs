using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal class JsonConverterJsonContract : JsonContract
{
	private JsonContract _jsonContract;

	private JsonContract _jsonContract2;

	private JsonConverter3 _jsonConverter3;

	private bool? _nullable2;

	private JsonSerializerKind2? _nullable3;

	private JsonSerializerKind8? _nullable4;

	internal JsonConverterJsonContract(Type type)
		: base(type)
	{
		JsonContainerAttribute jsonContainerAttribute = JsonTypeReflector.Compute<JsonContainerAttribute>(type);
		if (jsonContainerAttribute != null)
		{
			if (jsonContainerAttribute.TargetType != null)
			{
				SetJsonConverter3(JsonTypeReflector.ResolveJsonConverter3Type(jsonContainerAttribute.TargetType, jsonContainerAttribute.Value));
			}
			SetNullableBoolean(jsonContainerAttribute._isEnabled2);
			SetNullableJsonSerializerKind2(jsonContainerAttribute._jsonSerializerKind2);
			SetNullableJsonSerializerKind8(jsonContainerAttribute._jsonSerializerKind8);
		}
	}

	internal JsonContract GetJsonContract()
	{
		return _jsonContract;
	}

	internal void ApplyJsonContract(JsonContract jsonContract)
	{
		_jsonContract = jsonContract;
		if (_jsonContract != null)
		{
			_jsonContract2 = (_jsonContract.GetType().IsValidType7() ? _jsonContract : null);
		}
		else
		{
			_jsonContract2 = null;
		}
	}

	internal JsonContract GetJsonContract2()
	{
		return _jsonContract2;
	}

	public JsonConverter3 GetJsonConverter3()
	{
		return _jsonConverter3;
	}

	public void SetJsonConverter3(JsonConverter3 jsonConverter3)
	{
		_jsonConverter3 = jsonConverter3;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableBoolean(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public JsonSerializerKind2? GetNullable3()
	{
		return _nullable3;
	}

	public void SetNullableJsonSerializerKind2(JsonSerializerKind2? jsonSerializerKind2)
	{
		_nullable3 = jsonSerializerKind2;
	}

	public JsonSerializerKind8? GetNullable4()
	{
		return _nullable4;
	}

	public void SetNullableJsonSerializerKind8(JsonSerializerKind8? jsonSerializerKind8)
	{
		_nullable4 = jsonSerializerKind8;
	}
}
