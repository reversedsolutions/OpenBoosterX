using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class ReasonModel6Helper
{
	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "$type", "$values", "$ref", "$id", "$schema" };

	internal static BoosterX.Core.ReasonModel6<T> ResolveReasonModel6<T>(string value, int count, Func<JObject, T> selector, string text3)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			BoosterX.Core.ReasonModel6<T> reasonModel = new BoosterX.Core.ReasonModel6<T>();
			reasonModel.Status = CurrentMode.Corrupt;
			reasonModel.SetNumber(count);
			reasonModel.Reason = text3 + ":EmptyDocument";
			return reasonModel;
		}
		JObject jObject;
		try
		{
			jObject = JObject.CreateString(value);
		}
		catch (BoosterXException3 boosterXException)
		{
			BoosterX.Core.ReasonModel6<T> reasonModel2 = new BoosterX.Core.ReasonModel6<T>();
			reasonModel2.Status = CurrentMode.Corrupt;
			reasonModel2.SetNumber(count);
			reasonModel2.Reason = text3 + ":MalformedJson:" + boosterXException.GetType().Name;
			return reasonModel2;
		}
		if (TryGetValue(jObject, out var text4))
		{
			BoosterX.Core.ReasonModel6<T> reasonModel3 = new BoosterX.Core.ReasonModel6<T>();
			reasonModel3.Status = CurrentMode.SchemaUnknown;
			reasonModel3.SetNumber(count);
			reasonModel3.Reason = text3 + ":PolymorphicPayloadRejected:" + text4;
			return reasonModel3;
		}
		ParentModel parentModel = jObject["Version"];
		int? num = ((parentModel == null || parentModel.Type != BoosterX.UI.ObjectMode.Integer) ? null : new int?(parentModel.Value<int>()));
		int? num2 = num;
		int num3 = 0;
		if (num2 < 0)
		{
			BoosterX.Core.ReasonModel6<T> reasonModel4 = new BoosterX.Core.ReasonModel6<T>();
			reasonModel4.Status = CurrentMode.SchemaUnknown;
			reasonModel4.SetNumber(count);
			reasonModel4.SetInt32(num);
			reasonModel4.Reason = text3 + ":NegativeSchemaVersion";
			return reasonModel4;
		}
		if (num == count)
		{
			try
			{
				BoosterX.Core.ReasonModel6<T> reasonModel5 = new BoosterX.Core.ReasonModel6<T>();
				reasonModel5.Status = CurrentMode.Current;
				reasonModel5.Value = jObject.Compute3<T>();
				reasonModel5.SetInt32(num);
				reasonModel5.SetNumber(count);
				return reasonModel5;
			}
			catch (BoosterXException3 boosterXException2)
			{
				BoosterX.Core.ReasonModel6<T> reasonModel6 = new BoosterX.Core.ReasonModel6<T>();
				reasonModel6.Status = CurrentMode.Corrupt;
				reasonModel6.SetInt32(num);
				reasonModel6.SetNumber(count);
				reasonModel6.Reason = text3 + ":FieldTypeMismatch:" + boosterXException2.GetType().Name;
				return reasonModel6;
			}
		}
		if (num > count)
		{
			BoosterX.Core.ReasonModel6<T> reasonModel7 = new BoosterX.Core.ReasonModel6<T>();
			reasonModel7.Status = CurrentMode.SchemaUnknown;
			reasonModel7.SetInt32(num);
			reasonModel7.SetNumber(count);
			reasonModel7.Reason = text3 + ":FutureSchemaVersion";
			return reasonModel7;
		}
		try
		{
			BoosterX.Core.ReasonModel6<T> reasonModel8 = new BoosterX.Core.ReasonModel6<T>();
			reasonModel8.Status = CurrentMode.Migrated;
			reasonModel8.Value = selector(jObject);
			reasonModel8.SetInt32(num.GetValueOrDefault(1));
			reasonModel8.SetNumber(count);
			reasonModel8.Reason = text3 + ":LegacySchemaMigratedInMemory";
			return reasonModel8;
		}
		catch (Exception ex) when (((ex is BoosterXException3 || ex is FormatException || ex is InvalidCastException || ex is OverflowException) ? 1 : 0) != 0)
		{
			BoosterX.Core.ReasonModel6<T> reasonModel9 = new BoosterX.Core.ReasonModel6<T>();
			reasonModel9.Status = CurrentMode.Corrupt;
			reasonModel9.SetInt32(num);
			reasonModel9.SetNumber(count);
			reasonModel9.Reason = text3 + ":LegacyMigrationFailed:" + ex.GetType().Name;
			return reasonModel9;
		}
	}

	internal static bool TryGetValue(ParentModel parentModel, out string text)
	{
		if (parentModel is JObject jObject)
		{
			foreach (NameModel4 item in jObject.GetNameModel4())
			{
				if (!__set.Contains(item.Name))
				{
					if (TryGetValue(item.Value, out text))
					{
						return true;
					}
					continue;
				}
				text = item.Name;
				return true;
			}
		}
		else if (parentModel is JArray jArray)
		{
			foreach (ParentModel item2 in jArray)
			{
				if (TryGetValue(item2, out text))
				{
					return true;
				}
			}
		}
		text = null;
		return false;
	}

	internal static IReadOnlyList<string> ResolveString(JObject jObject, ISet<string> set)
	{
		List<string> list = new List<string>();
		foreach (NameModel4 item in jObject.GetNameModel4())
		{
			if (!set.Contains(item.Name))
			{
				list.Add(item.Name);
			}
		}
		return list;
	}
}
