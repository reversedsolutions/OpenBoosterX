using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

public static class GeForceHelper
{
	public sealed class NameItem
	{
		[JsonProperty("n")]
		public string Name { get; set; }

		[JsonProperty("s")]
		public int Score { get; set; }

		[JsonProperty("m")]
		public string Name2 { get; set; }

		[JsonProperty("f")]
		public double Amount { get; set; }

		[JsonProperty("c")]
		public int Cores { get; set; }
	}

	private static (int, int) ResolveValueTuple(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return (1920, 1080);
		}
		string[] array = value.Replace('×', 'x').Split(new char[1] { 'x' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2) && result > 0 && result2 > 0)
		{
			return (result, result2);
		}
		return (1920, 1080);
	}

	private static (double, double) ResolveValueTupleDouble(double value, int count, int count2)
	{
		double num = (double)(count * count2) / 2073600.0;
		double num2 = (25.0 + 0.0002 * value) * num;
		return (num2 * 0.4, num2);
	}

	public static List<NameItem> ResolveNameItem(string value)
	{
		List<NameItem> list = JObject.CreateString(value)["d"].Compute3<List<NameItem>>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			["%"] = "Intel",
			["#"] = "AMD",
			["?"] = "Core",
			["^"] = "Ryzen",
			["@"] = "Pentium",
			["&"] = "Xeon",
			["!"] = "QUALCOMM",
			["№"] = "NVIDIA",
			["*"] = "GeForce",
			["~"] = "Radeon",
			[">"] = "RTX"
		};
		foreach (NameItem item in list)
		{
			foreach (KeyValuePair<string, string> item2 in dictionary)
			{
				item.Name = item.Name.Replace(item2.Key, item2.Value);
				if (!string.IsNullOrEmpty(item.Name2))
				{
					item.Name2 = item.Name2.Replace(item2.Key, item2.Value);
				}
			}
		}
		return list;
	}

	private static string NormalizeText(string value)
	{
		return Regex.Replace(value.ToLowerInvariant(), "[^0-9a-z]", string.Empty);
	}

	private static string NormalizeTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		value = Regex.Replace(value, "\\b\\d+(st|nd|rd|th)\\s+Gen\\b", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "[\\(\\)®™]", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "tm", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "\\bprocessor\\b", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "\\bcpu\\b", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "@", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "\\b\\d+-core\\b", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "\\b[a-zA-Z]+-core\\b", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "\\bwith\\b.*$", string.Empty, RegexOptions.IgnoreCase);
		value = Regex.Replace(value, "\\b\\d+(\\.\\d+)?\\s*ghz\\b", string.Empty, RegexOptions.IgnoreCase);
		return Regex.Replace(value, "\\s+", " ").Trim();
	}

	private static (NameItem, double) ResolveValueTupleString(string value, List<NameItem> items)
	{
		string value2 = NormalizeTextString(value);
		string text = NormalizeText(value2);
		var list = items.Select((NameItem nameItem2) => new
		{
			rec = nameItem2,
			dist = BoosterXStringExtensions.ComputeEditDistanceString(NormalizeText(nameItem2.Name), text)
		}).OrderBy(input6 => input6.dist).ThenBy(input3 => Math.Abs(NormalizeText(input3.rec.Name).Length - text.Length))
			.ToList();
		if (!ByteHelper.CreateBoolean(list))
		{
			throw new ArgumentException("Device '" + value + "' not found in database");
		}
		NameItem rec = list.First().rec;
		if (rec.Score <= 0)
		{
			throw new ArgumentException(rec.Name + " has no valid score in DB");
		}
		return (rec, rec.Score);
	}

	public static (NameItem, double) ResolveValueTuple2(string value, List<NameItem> items)
	{
		return ResolveValueTupleString(value, items);
	}

	public static (int, int) ResolveValueTuple3(double value, double amount, string text2)
	{
		(int, int) tuple = ResolveValueTuple(text2);
		int item = tuple.Item1;
		int item2 = tuple.Item2;
		(double, double) tuple2 = ResolveValueTupleDouble(amount, item, item2);
		double item3 = tuple2.Item1;
		double item4 = tuple2.Item2;
		double num = amount / value;
		int item5 = 0;
		int item6 = 0;
		if (num > item4)
		{
			double val = (num - item4) / (num + 0.28 * item4);
			item5 = (int)Math.Round(Math.Min(1.0, Math.Max(0.0, val)) * 100.0);
		}
		else if (num < item3)
		{
			double val2 = (item3 - num) / (item3 + 0.28 * num);
			item6 = (int)Math.Round(Math.Min(1.0, Math.Max(0.0, val2)) * 100.0);
		}
		return (item5, item6);
	}
}
