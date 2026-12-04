using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class CustomJsonConverter7 : JsonConverter3
{
	private static readonly BoosterX.Core.ConcurrentDictionaryEntry<Type, CreatorModel> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<Type, CreatorModel>(ResolveCreatorModel);

	private static CreatorModel ResolveCreatorModel(Type type)
	{
		Type[] genericArguments = type.GetGenericArguments();
		Type type2 = ((IList<Type>)genericArguments)[0];
		Type type3 = ((IList<Type>)genericArguments)[1];
		return CreatorModel.CreateType(type, type.GetConstructor(new Type[2] { type2, type3 }), new string[2] { "Key", "Value" });
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		CreatorModel creatorModel = _concurrentDictionaryEntry.Compute(target.GetType());
		ShouldSerializeService shouldSerializeService = jsonSerializer.GetIJsonContractProvider() as ShouldSerializeService;
		topModel.RunAction10();
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Key") : "Key");
		jsonSerializer.ApplyTopModel2(topModel, creatorModel.Compute(target, "Key"), creatorModel.ResolveType("Key"));
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Value") : "Value");
		jsonSerializer.ApplyTopModel2(topModel, creatorModel.Compute(target, "Value"), creatorModel.ResolveType("Value"));
		topModel.RunAction11();
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			if (!ReflectionUtils.IsValidType3(type))
			{
				throw PathModel3.Create(jsonTextReader, "Cannot convert null value to KeyValuePair.");
			}
			return null;
		}
		object obj3 = null;
		object obj4 = null;
		jsonTextReader.RunAction9();
		Type item = (ReflectionUtils.IsValidType3(type) ? Nullable.GetUnderlyingType(type) : type);
		CreatorModel creatorModel = _concurrentDictionaryEntry.Compute(item);
		JsonContract jsonContract = jsonSerializer.GetIJsonContractProvider().ResolveJsonContract(creatorModel.ResolveType("Key"));
		JsonContract jsonContract2 = jsonSerializer.GetIJsonContractProvider().ResolveJsonContract(creatorModel.ResolveType("Value"));
		while (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
		{
			string a = jsonTextReader.Value.ToString();
			if (string.Equals(a, "Key", StringComparison.OrdinalIgnoreCase))
			{
				jsonTextReader.ApplyJsonContract(jsonContract, flag: false);
				obj3 = jsonSerializer.Compute3(jsonTextReader, jsonContract.GetType());
			}
			else if (string.Equals(a, "Value", StringComparison.OrdinalIgnoreCase))
			{
				jsonTextReader.ApplyJsonContract(jsonContract2, flag: false);
				obj4 = jsonSerializer.Compute3(jsonTextReader, jsonContract2.GetType());
			}
			else
			{
				jsonTextReader.RunAction5();
			}
			jsonTextReader.RunAction9();
		}
		return creatorModel.Creator(obj3, obj4);
	}

	public override bool CanConvert(Type type)
	{
		Type type2 = (ReflectionUtils.IsValidType3(type) ? Nullable.GetUnderlyingType(type) : type);
		if (type2.IsValidType10() && type2.IsValidType3())
		{
			return type2.GetGenericTypeDefinition() == typeof(KeyValuePair<, >);
		}
		return false;
	}
}
