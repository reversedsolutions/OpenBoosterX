using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace BoosterX.Core;

internal static class BoosterXStringExtensions
{
	private static string[] _entries = new string[10] { "a", "an", "the", "in", "on", "is", "are", "and", "or", "not" };

	public static Dictionary<string, string> ParseExecutableCommandLine(string value)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrWhiteSpace(value))
		{
			return dictionary;
		}
		Match match = Regex.Match(value, "^\\s*\"?(?<path>.*?\\.exe)\"?\\s*(?<args>.*)$", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			string value2 = match.Groups["path"].Value;
			string value3 = match.Groups["args"].Value.Trim();
			dictionary[value2] = value3;
		}
		else
		{
			dictionary[value.Trim()] = string.Empty;
		}
		return dictionary;
	}

	public static string FormatWithSpaces(this string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		for (int num2 = value.Length - 1; num2 >= 0; num2--)
		{
			num++;
			stringBuilder.Insert(0, value[num2]);
			if (num % 3 == 0 && num2 != 0)
			{
				stringBuilder.Insert(0, " ");
			}
		}
		return stringBuilder.ToString();
	}

	public static bool Validate(this string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		char c = value[0];
		int num = 1;
		while (true)
		{
			if (num < value.Length)
			{
				if (value[num] != c)
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static string StripCommandLineArguments(this string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		value = value.Trim();
		if (value.StartsWith("\"") && value.EndsWith("\""))
		{
			value = value.Substring(1, value.Length - 2);
		}
		int num = value.IndexOf(" --");
		if (num == -1)
		{
			num = value.IndexOf(" -");
		}
		if (num != -1)
		{
			value = value.Substring(0, num);
		}
		return value;
	}

	public static bool IsDigitsOnly(this string value)
	{
		string source = "0123456789";
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		int num = 1;
		while (true)
		{
			if (num < value.Length)
			{
				if (!source.Contains(value[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static bool IsDigitsOrSpaces(this string value)
	{
		string source = "0123456789 ";
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		int num = 1;
		while (true)
		{
			if (num < value.Length)
			{
				if (!source.Contains(value[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static bool IsHexString(this string value)
	{
		string source = "0123456789abcdefABCDEF";
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		int num = 1;
		while (true)
		{
			if (num < value.Length)
			{
				if (!source.Contains(value[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	public static bool IsValidLicenseKeyFormat(this string value)
	{
		string pattern = "^[A-Z0-9]{6,10}(?:-[A-Z0-9]{6}){5}$";
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		value = value.Trim();
		return new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant).IsMatch(value);
	}

	public static string StripGuidSuffix(this string value)
	{
		if (value.Validate(WmiQueryService5.GetText()))
		{
			return value.Replace(WmiQueryService5.GetText(), string.Empty);
		}
		string pattern = "_[0-9A-Fa-f]{32}";
		value = Regex.Replace(value, "\\{\\b[A-Fa-f0-9]{8}(?:-[A-Fa-f0-9]{4}){3}-[A-Fa-f0-9]{12}\\b\\}", string.Empty);
		value = Regex.Replace(value, pattern, string.Empty);
		return value;
	}

	public static bool IsValidEmail(this string value)
	{
		return new Regex("^([a-zA-Z0-9_\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([a-zA-Z0-9\\-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$").IsMatch(value);
	}

	public static bool IsNullOrEmptyOrLiteralNull(this string value)
	{
		if (value != null && value.Any())
		{
			return value == "null";
		}
		return true;
	}

	public static bool FormatWithSpacesString(this string value, string text)
	{
		List<string> list = value.ToLower().Split(' ').ToList();
		for (int i = 0; i < list.Count; i++)
		{
			List<int> list2 = new List<int>();
			for (int j = i; j < list.Count; j++)
			{
				list2.Add(j);
				List<string> list3 = new List<string>();
				foreach (int item in list2)
				{
					list3.Add(list[item]);
				}
				string text2 = string.Join(" ", list3);
				if (text.ComputeEditDistance(text2) <= 2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int ComputeEditDistance(this string value, string text)
	{
		return ComputeEditDistanceString(value, text);
	}

	public static int ComputeEditDistanceString(string value, string text)
	{
		if (string.IsNullOrEmpty(value))
		{
			if (!string.IsNullOrEmpty(text))
			{
				return text.Length;
			}
			return 0;
		}
		if (string.IsNullOrEmpty(text))
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value.Length;
			}
			return 0;
		}
		int length = value.Length;
		int length2 = text.Length;
		int[,] array = new int[length + 1, length2 + 1];
		for (int i = 0; i <= array.GetUpperBound(0); i++)
		{
			array[i, 0] = i;
		}
		for (int j = 0; j <= array.GetUpperBound(1); j++)
		{
			array[0, j] = j;
		}
		for (int k = 1; k <= array.GetUpperBound(0); k++)
		{
			for (int l = 1; l <= array.GetUpperBound(1); l++)
			{
				int num = ((value[k - 1] != text[l - 1]) ? 1 : 0);
				int val = array[k - 1, l] + 1;
				int val2 = array[k, l - 1] + 1;
				int val3 = array[k - 1, l - 1] + num;
				array[k, l] = Math.Min(val, Math.Min(val2, val3));
				if (k > 1 && l > 1 && value[k - 1] == text[l - 2] && value[k - 2] == text[l - 1])
				{
					array[k, l] = Math.Min(array[k, l], array[k - 2, l - 2] + num);
				}
			}
		}
		return array[array.GetUpperBound(0), array.GetUpperBound(1)];
	}

	public static string[] ResolveString(this object value, string[] values)
	{
		List<string> list = new List<string>();
		string[] array = value as string[];
		foreach (string text in array)
		{
			for (int j = 0; j < values.Length; j++)
			{
				if (values[j] != text)
				{
					list.Add(text);
				}
			}
		}
		return list.ToArray();
	}

	public static string FormatText(this object value)
	{
		string text;
		if (!(value is IFormattable formattable))
		{
			if (value != null)
			{
				text = value.ToString();
				if (text != null)
				{
					goto IL_0031;
				}
			}
			return string.Empty;
		}
		text = formattable.ToString("#,0.##", CultureInfo.CurrentCulture);
		goto IL_0031;
		IL_0031:
		return text;
	}

	public static string FormatTextString(string value, int count, char ch2)
	{
		if (value.Length >= count)
		{
			return value;
		}
		string text = value;
		for (int i = 0; i < count - value.Length; i++)
		{
			text += ch2;
		}
		return text;
	}

	public static string FormatText2(string value, int count)
	{
		string text = value.Replace('.', ',');
		if (!text.Contains(","))
		{
			return text;
		}
		char[] array = text.Split(',')[1].ToCharArray();
		if (array.Length == 0)
		{
			return text.Replace(",", string.Empty);
		}
		if (array.Length > 1)
		{
			string text2 = text.Split(',')[0] + ",";
			for (int i = 0; i < count; i++)
			{
				text2 += array[i];
			}
			return text2;
		}
		return text;
	}

	public static string FormatText3(this string value, int count)
	{
		string text = value.Replace('.', ',');
		if (!text.Contains(","))
		{
			return text;
		}
		char[] array = text.Split(',')[1].ToCharArray();
		if (array.Length == 0)
		{
			return text.Replace(",", string.Empty);
		}
		if (array.Length > 1)
		{
			string text2 = text.Split(',')[0] + ",";
			for (int i = 0; i < count; i++)
			{
				text2 += array[i];
			}
			return text2;
		}
		return text;
	}

	public static string FormatText4(string value)
	{
		string[] array = value.Split(new char[7] { ' ', ',', ';', '.', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].ToLowerInvariant();
			if (!_entries.Contains(text) && text.Length > 2)
			{
				if (dictionary.ContainsKey(text))
				{
					dictionary[text]++;
				}
				else
				{
					dictionary.Add(text, 1);
				}
			}
		}
		return dictionary.OrderByDescending((KeyValuePair<string, int> keyValuePair3) => keyValuePair3.Value).FirstOrDefault().Key;
	}

	public static bool ValidateString(this string value)
	{
		return value.Split(new char[4] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length == 1;
	}
}
