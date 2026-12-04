using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class ConcurrentDictionaryEntryJsonConverter : JsonConverter3
{
	internal sealed class SubEntry
	{
		public readonly int Count;

		public readonly string Name;

		public readonly PropertyInfo[] PropertyInfoArray;

		public readonly CoreItem18 CoreItem18;

		public readonly CoreItem18 CoreItem182;

		public SubEntry(int value, string text, PropertyInfo[] propertyInfoArray, CoreItem18 coreItem18, CoreItem18 coreItem182)
		{
			Count = value;
			Name = text;
			PropertyInfoArray = propertyInfoArray;
			CoreItem18 = coreItem18;
			CoreItem182 = coreItem182;
		}
	}

	internal sealed class SubEntry2
	{
		public readonly CoreItem18 CoreItem18;

		public readonly List<SubEntry> List;

		public SubEntry2(CoreItem18 coreItem18, List<SubEntry> items)
		{
			CoreItem18 = coreItem18;
			List = items;
		}
	}

	private static readonly BoosterX.Core.ConcurrentDictionaryEntry<Type, SubEntry2> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<Type, SubEntry2>(ResolveSubEntry2);

	private static readonly BoosterX.Core.ConcurrentDictionaryEntry<Type, Type> _concurrentDictionaryEntry2 = new BoosterX.Core.ConcurrentDictionaryEntry<Type, Type>(ResolveType);

	private static Type ResolveType(Type type)
	{
		object arg = ((object[])IsUnionService.GetInstance().MethodInvoker2(null, type, null)).First();
		return (Type)IsUnionService.GetInstance().GetFunc()(arg);
	}

	private static SubEntry2 ResolveSubEntry2(Type type)
	{
		SubEntry2 subEntry = new SubEntry2((CoreItem18)IsUnionService.GetInstance().MethodInvoker3(null, type, null), new List<SubEntry>());
		object[] array = (object[])IsUnionService.GetInstance().MethodInvoker2(null, type, null);
		foreach (object obj in array)
		{
			SubEntry item = new SubEntry((int)IsUnionService.GetInstance().GetFunc3()(obj), (string)IsUnionService.GetInstance().GetFunc2()(obj), (PropertyInfo[])IsUnionService.GetInstance().MethodInvoker6(obj), (CoreItem18)IsUnionService.GetInstance().MethodInvoker4(null, obj, null), (CoreItem18)IsUnionService.GetInstance().MethodInvoker5(null, obj, null));
			subEntry.List.Add(item);
		}
		return subEntry;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		ShouldSerializeService shouldSerializeService = jsonSerializer.GetIJsonContractProvider() as ShouldSerializeService;
		Type item = _concurrentDictionaryEntry2.Compute(target.GetType());
		SubEntry2 subEntry3 = _concurrentDictionaryEntry.Compute(item);
		int count = (int)subEntry3.CoreItem18.Compute(new object[1] { target });
		SubEntry subEntry4 = subEntry3.List.Single((SubEntry subEntry2) => subEntry2.Count == count);
		topModel.RunAction10();
		topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Case") : "Case");
		topModel.ApplyDateTime(subEntry4.Name);
		if (subEntry4.PropertyInfoArray != null && subEntry4.PropertyInfoArray.Length != 0)
		{
			object[] obj = (object[])subEntry4.CoreItem18.Compute(new object[1] { target });
			topModel.RemoveEntry((shouldSerializeService != null) ? shouldSerializeService.FormatTextString("Fields") : "Fields");
			topModel.RunAction5();
			object[] array = obj;
			foreach (object target2 in array)
			{
				jsonSerializer.ApplyTopModel3(topModel, target2);
			}
			topModel.RunAction6();
		}
		topModel.RunAction11();
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		if (jsonTextReader.GetJsonToken() == JsonToken.Null)
		{
			return null;
		}
		SubEntry subEntry5 = null;
		string text = null;
		JArray jArray = null;
		jsonTextReader.RunAction9();
		object[] array;
		while (true)
		{
			if (jsonTextReader.GetJsonToken() == JsonToken.PropertyName)
			{
				string text2 = jsonTextReader.Value.ToString();
				if (string.Equals(text2, "Case", StringComparison.OrdinalIgnoreCase))
				{
					jsonTextReader.RunAction9();
					SubEntry2 subEntry6 = _concurrentDictionaryEntry.Compute(type);
					text = jsonTextReader.Value.ToString();
					subEntry5 = subEntry6.List.SingleOrDefault((SubEntry subEntry4) => subEntry4.Name == text);
					if (subEntry5 == null)
					{
						throw PathModel3.Create(jsonTextReader, "No union type found with the name '{0}'.".FormatText(CultureInfo.InvariantCulture, text));
					}
				}
				else
				{
					if (!string.Equals(text2, "Fields", StringComparison.OrdinalIgnoreCase))
					{
						throw PathModel3.Create(jsonTextReader, "Unexpected property '{0}' found when reading union.".FormatText(CultureInfo.InvariantCulture, text2));
					}
					jsonTextReader.RunAction9();
					if (jsonTextReader.GetJsonToken() != JsonToken.StartArray)
					{
						throw PathModel3.Create(jsonTextReader, "Union fields must been an array.");
					}
					jArray = (JArray)ParentModel.Create4(jsonTextReader);
				}
				jsonTextReader.RunAction9();
				continue;
			}
			if (subEntry5 == null)
			{
				throw PathModel3.Create(jsonTextReader, "No '{0}' property with union name found.".FormatText(CultureInfo.InvariantCulture, "Case"));
			}
			array = new object[subEntry5.PropertyInfoArray.Length];
			if (subEntry5.PropertyInfoArray.Length != 0 && jArray == null)
			{
				throw PathModel3.Create(jsonTextReader, "No '{0}' property with union fields found.".FormatText(CultureInfo.InvariantCulture, "Fields"));
			}
			if (jArray == null)
			{
				break;
			}
			if (subEntry5.PropertyInfoArray.Length != jArray.Count)
			{
				throw PathModel3.Create(jsonTextReader, "The number of field values does not match the number of properties defined by union '{0}'.".FormatText(CultureInfo.InvariantCulture, text));
			}
			for (int i = 0; i < jArray.Count; i++)
			{
				ParentModel parentModel = jArray[i];
				PropertyInfo propertyInfo = subEntry5.PropertyInfoArray[i];
				array[i] = parentModel.Compute4(propertyInfo.PropertyType, jsonSerializer);
			}
			break;
		}
		object[] args = new object[1] { array };
		return subEntry5.CoreItem182.Compute(args);
	}

	public override bool CanConvert(Type type)
	{
		if (typeof(IEnumerable).IsAssignableFrom(type))
		{
			return false;
		}
		object[] customAttributes = type.GetCustomAttributes(inherit: true);
		bool flag = false;
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			Type type2 = array[i].GetType();
			if (type2.FullName == "Microsoft.FSharp.Core.CompilationMappingAttribute")
			{
				IsUnionService.ApplyAssembly(type2.ResolveAssembly());
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return (bool)IsUnionService.GetInstance().MethodInvoker(null, type, null);
	}
}
