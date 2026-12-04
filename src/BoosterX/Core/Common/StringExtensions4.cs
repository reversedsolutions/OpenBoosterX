using System;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

public static class StringExtensions4
{
	public static string FormatText(this string value)
	{
		if (value.Length != 0 && !string.IsNullOrEmpty(value.Trim()))
		{
			return value;
		}
		return null;
	}

	public static bool Validate(this string value, int count)
	{
		return value.ValidateString(count, Encoding.UTF8);
	}

	public static bool ValidateString(this string value, int count, Encoding encoding)
	{
		return encoding.GetByteCount(value) <= count;
	}

	public static string FormatTextString(this string value)
	{
		return value?.ToLowerInvariant().Split(new string[2] { "_", " " }, StringSplitOptions.RemoveEmptyEntries).Select((string value3) => char.ToUpper(value3[0]) + value3.Substring(1, value3.Length - 1))
			.Aggregate(string.Empty, (string value4, string text4P1) => value4 + text4P1);
	}

	public static string FormatText2(this string value)
	{
		if (value == null)
		{
			return null;
		}
		return string.Concat(value.Select((char ch5, int count5P1) => (count5P1 > 0 && char.IsUpper(ch5)) ? ("_" + ch5) : ch5.ToString()).ToArray()).ToUpperInvariant();
	}
}
