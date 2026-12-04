using System;
using System.Globalization;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CreatorModelJsonConverter : JsonConverter3
{
	private static CreatorModel _creatorModel;

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		ApplyType(target.GetType());
		ShouldSerializeService shouldSerializeService = jsonSerializer.GetIJsonContractProvider() as ShouldSerializeService;
		string value = (string)_creatorModel.Compute(target, "Key");
		object obj = _creatorModel.Compute(target, "Value");
		Type type = obj?.GetType();
		topModel.RunAction10();
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Key") : "Key");
		topModel.ApplyDateTime(value);
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Type") : "Type");
		topModel.ApplyDateTime(type?.FullName);
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Value") : "Value");
		if (type != null)
		{
			if (JsonSerializerInternal.TryGetValue(obj, type, out var text))
			{
				topModel.ApplyDateTime(text);
			}
			else
			{
				topModel.ApplyDateTime(obj);
			}
		}
		else
		{
			topModel.RunAction2();
		}
		topModel.RunAction11();
	}

	private static void ApplyJsonTextReader(JsonTextReader jsonTextReader, string text)
	{
		jsonTextReader.RunAction9();
		if (jsonTextReader.GetJsonToken() != JsonToken.PropertyName || !string.Equals(jsonTextReader.Value?.ToString(), text, StringComparison.OrdinalIgnoreCase))
		{
			throw new PathModel3("Expected JSON property '{0}'.".FormatText(CultureInfo.InvariantCulture, text));
		}
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		ApplyType(type);
		object obj3 = _creatorModel.Creator();
		ApplyJsonTextReader(jsonTextReader, "Key");
		jsonTextReader.RunAction9();
		_creatorModel.RunAction(obj3, "Key", jsonTextReader.Value?.ToString());
		ApplyJsonTextReader(jsonTextReader, "Type");
		jsonTextReader.RunAction9();
		Type type2 = Type.GetType(jsonTextReader.Value?.ToString());
		ApplyJsonTextReader(jsonTextReader, "Value");
		jsonTextReader.RunAction9();
		_creatorModel.RunAction(obj3, "Value", jsonSerializer.Compute3(jsonTextReader, type2));
		jsonTextReader.RunAction9();
		return obj3;
	}

	private static void ApplyType(Type type)
	{
		if (_creatorModel == null)
		{
			_creatorModel = CreatorModel.Create(type, new string[2] { "Key", "Value" });
		}
	}

	public override bool CanConvert(Type type)
	{
		return type.IsValidType12("System.Data.EntityKeyMember");
	}
}
