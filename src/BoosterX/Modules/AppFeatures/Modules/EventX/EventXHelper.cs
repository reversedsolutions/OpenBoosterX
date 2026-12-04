using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.EventX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.EventX;

internal static class EventXHelper
{
	private static readonly Lazy<IReadOnlyList<CategoryModel>> _lazy = new Lazy<IReadOnlyList<CategoryModel>>(GetCategoryModel2);

	internal static IReadOnlyList<CategoryModel> GetCategoryModel()
	{
		return _lazy.Value;
	}

	internal static CategoryModel ResolveCategoryModel(ByteManager3 byteManager3)
	{
		return GetCategoryModel().Where((CategoryModel categoryModel2) => ContainsItem(categoryModel2, byteManager3)).OrderByDescending((CategoryModel categoryModel5) => categoryModel5.Rule.Priority).ThenByDescending((CategoryModel categoryModel6) => categoryModel6.Rule.Conditions.Length)
			.ThenBy((CategoryModel categoryModel7) => categoryModel7.Id, StringComparer.Ordinal)
			.FirstOrDefault();
	}

	internal static bool ContainsItem(CategoryModel categoryModel, ByteManager3 byteManager3)
	{
		ChannelModel channelModel = categoryModel?.Rule;
		if (byteManager3 != null && channelModel != null && categoryModel.Verification == "documented" && string.Equals(channelModel.Channel, byteManager3.GetText(), StringComparison.OrdinalIgnoreCase) && channelModel.Providers.Contains(byteManager3.GetText2(), StringComparer.OrdinalIgnoreCase) && channelModel.EventIds.Contains(byteManager3.GetNumber()) && byteManager3.GetNullable().HasValue && channelModel.Levels.Contains(byteManager3.GetNullable().Value))
		{
			return channelModel.Conditions.All((FieldsModel fieldsModel12) => Matches(fieldsModel12, byteManager3));
		}
		return false;
	}

	private static bool Matches(FieldsModel fieldsModel, ByteManager3 byteManager3)
	{
		string text = byteManager3.FormatText(fieldsModel.Fields);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (fieldsModel.Operator == "Equals")
		{
			return string.Equals(text, fieldsModel.Value, StringComparison.OrdinalIgnoreCase);
		}
		NumberStyles style = ((fieldsModel.Operator == "HexEquals") ? NumberStyles.AllowHexSpecifier : NumberStyles.None);
		if (fieldsModel.Operator == "HexEquals" && text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (!ulong.TryParse(text, style, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (fieldsModel.Operator == "NonZero")
		{
			return result > 0L;
		}
		if ((fieldsModel.Operator == "DecimalEquals" || fieldsModel.Operator == "HexEquals") && ulong.TryParse(fieldsModel.Value, style, CultureInfo.InvariantCulture, out var result2))
		{
			return result == result2;
		}
		return false;
	}

	internal static IReadOnlyList<CategoryModel> ResolveCategoryModelString(string value)
	{
		SchemaVersionModel6 schemaVersionModel = JsonConvert.DeserializeObject<SchemaVersionModel6>(value);
		if (schemaVersionModel != null && schemaVersionModel.SchemaVersion == 2 && schemaVersionModel.Entries != null && schemaVersionModel.Entries.Count != 0)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			foreach (CategoryModel entry in schemaVersionModel.Entries)
			{
				bool flag;
				if (!(flag = entry == null || string.IsNullOrWhiteSpace(entry.Id) || !hashSet.Add(entry.Id) || entry.GetString().Any(string.IsNullOrWhiteSpace)))
				{
					bool flag2;
					switch (entry.Verification)
					{
					default:
						flag2 = false;
						break;
					case "documented":
					case "needsVerification":
					case "manualOnly":
						flag2 = true;
						break;
					}
					flag = !flag2;
				}
				if (!flag && entry.SourceUrls != null && entry.SourceUrls.Length != 0 && !entry.SourceUrls.Any((string value8) => !Uri.TryCreate(value8, UriKind.Absolute, out var result) || result.Scheme != "https"))
				{
					ChannelModel rule = entry.Rule;
					if (rule == null)
					{
						continue;
					}
					if (!(entry.Verification != "documented") && !string.IsNullOrWhiteSpace(rule.Channel) && rule.Providers != null && rule.Providers.Length != 0 && !rule.Providers.Any(string.IsNullOrWhiteSpace) && rule.EventIds != null && rule.EventIds.Length != 0 && !rule.EventIds.Any((int value9) => value9 < 0 || value9 > 65535) && rule.Levels != null && rule.Levels.Length != 0 && !rule.Levels.Any((byte data10) => data10 < 1 || data10 > 5) && rule.Conditions != null && Enum.IsDefined(typeof(EventXSeverity), rule.Severity))
					{
						FieldsModel[] conditions = rule.Conditions;
						foreach (FieldsModel fieldsModel in conditions)
						{
							if (!(flag = fieldsModel == null || fieldsModel.Fields == null || fieldsModel.Fields.Length == 0 || fieldsModel.Fields.Any(string.IsNullOrWhiteSpace)))
							{
								bool flag2;
								switch (fieldsModel.Operator)
								{
								default:
									flag2 = false;
									break;
								case "Equals":
								case "DecimalEquals":
								case "HexEquals":
								case "NonZero":
									flag2 = true;
									break;
								}
								flag = !flag2;
							}
							if (flag || (fieldsModel.Operator != "NonZero" && string.IsNullOrWhiteSpace(fieldsModel.Value)))
							{
								throw new InvalidDataException("Invalid EventX field condition: " + entry.Id);
							}
						}
						continue;
					}
					throw new InvalidDataException("Invalid EventX matching rule: " + entry.Id);
				}
				throw new InvalidDataException("Invalid EventX knowledge entry.");
			}
			return schemaVersionModel.Entries.AsReadOnly();
		}
		throw new InvalidDataException("Unsupported or empty EventX knowledge base.");
	}

	private static IReadOnlyList<CategoryModel> GetCategoryModel2()
	{
		try
		{
			string value = CoreItem45.FormatText("BoosterX.Resources.Data.Json.EventXErrorKnowledge.json");
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new InvalidDataException("EventX knowledge resource is missing.");
			}
			return ResolveCategoryModelString(value);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[EventX] Failed to load the local knowledge base", exception);
			return Array.Empty<CategoryModel>();
		}
	}
}
