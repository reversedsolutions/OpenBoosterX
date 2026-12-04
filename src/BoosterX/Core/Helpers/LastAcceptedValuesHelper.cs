using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class LastAcceptedValuesHelper
{
	internal static BoosterX.Core.ReasonModel6<VersionModel9> CreateReasonModel6(string value)
	{
		return ReasonModel6Helper.ResolveReasonModel6(value, 2, ResolveVersionModel9, "runtime-session");
	}

	private static VersionModel9 ResolveVersionModel9(JObject jObject)
	{
		Dictionary<AmdPboControl, int> dictionary = ResolveDictionary(jObject, "LastAcceptedValues");
		Dictionary<AmdPboControl, int> dictionary2 = ResolveDictionary(jObject, "PendingValues");
		Dictionary<AmdPboControl, int> dictionary3 = ResolveDictionary(jObject, "LastAttemptedValues");
		ApplyJObject(jObject, "LastAcceptedPptWatts", dictionary);
		ApplyJObject(jObject, "PendingPptWatts", dictionary2);
		ApplyJObject(jObject, "LastAttemptedPptWatts", dictionary3);
		return new VersionModel9
		{
			Version = 2,
			BootIdentity = jObject.Compute<string>("BootIdentity"),
			CpuKey = jObject.Compute<string>("CpuKey"),
			ProcessSessionId = jObject.Compute<string>("ProcessSessionId"),
			LastAcceptedValues = dictionary,
			PendingValues = dictionary2,
			LastAttemptedValues = dictionary3,
			LastControlResults = ResolveDictionaryJObject(jObject, "LastControlResults"),
			LastResult = jObject.Compute<string>("LastResult"),
			LastAppliedUtc = jObject.Compute<DateTime?>("LastAppliedUtc"),
			BoostBaseMhz = jObject.Compute<uint?>("BoostBaseMhz")
		};
	}

	private static Dictionary<AmdPboControl, int> ResolveDictionary(JObject jObject, string text)
	{
		Dictionary<AmdPboControl, int> dictionary = new Dictionary<AmdPboControl, int>();
		if (!(jObject[text] is JObject jObject2))
		{
			return dictionary;
		}
		foreach (NameModel4 item in jObject2.GetNameModel4())
		{
			if (Enum.TryParse<AmdPboControl>(item.Name, out var result) && item.Value.Type == BoosterX.UI.ObjectMode.Integer)
			{
				dictionary[result] = item.Value.Value<int>();
			}
		}
		return dictionary;
	}

	private static Dictionary<AmdPboControl, string> ResolveDictionaryJObject(JObject jObject, string text)
	{
		Dictionary<AmdPboControl, string> dictionary = new Dictionary<AmdPboControl, string>();
		if (!(jObject[text] is JObject jObject2))
		{
			return dictionary;
		}
		foreach (NameModel4 item in jObject2.GetNameModel4())
		{
			if (Enum.TryParse<AmdPboControl>(item.Name, out var result))
			{
				dictionary[result] = ((item.Value.Type == BoosterX.UI.ObjectMode.String) ? item.Value.Value<string>() : item.Value.ToString());
			}
		}
		return dictionary;
	}

	private static void ApplyJObject(JObject jObject, string text, IDictionary<AmdPboControl, int> map)
	{
		ParentModel parentModel = jObject[text];
		if (parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.Integer)
		{
			map[AmdPboControl.Ppt] = parentModel.Value<int>();
		}
	}
}
