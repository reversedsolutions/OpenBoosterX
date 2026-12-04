using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

public static class StringExtensions
{
	public static string BuildText(this string value, string text, string text2, StringComparison stringComparison)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			int num2;
			while ((num2 = value.IndexOf(text, num, stringComparison)) != -1)
			{
				stringBuilder.Append(value, num, num2 - num).Append(text2);
				num = num2 + text.Length;
			}
			stringBuilder.Append(value, num, value.Length - num);
			return stringBuilder.ToString();
		}
		return value;
	}

	public static string FormatText(this string value, string text)
	{
		string text2 = string.Empty;
		try
		{
			text2 = value.Split('\n').ToList().First((string value2) => value2.StartsWith(text))
				.Split(':')
				.Last();
			int i;
			for (i = 0; i < text2.Length && text2[i] == ' '; i++)
			{
			}
			text2 = text2.Substring(i);
		}
		catch
		{
		}
		return text2.Replace("\r", string.Empty);
	}

	public static string FormatTextString(this string value, int count)
	{
		return value.Split('\n')[count].Replace("\r", string.Empty);
	}

	public static bool Validate(this string value, string text)
	{
		return value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	public static string FormatText2(this string value)
	{
		if (value != null)
		{
			if (value == string.Empty)
			{
				throw new ArgumentException("input cannot be empty", "value");
			}
			return value[0].ToString().ToUpper() + value.Substring(1);
		}
		throw new ArgumentNullException("value");
	}

	public static IEnumerable<string> ResolveString(this string value, int count)
	{
		if (value == null)
		{
			throw new ArgumentNullException("s");
		}
		if (count <= 0)
		{
			throw new ArgumentException("Part length has to be positive.", "partLength");
		}
		for (int i = 0; i < value.Length; i += count)
		{
			yield return value.Substring(i, Math.Min(count, value.Length - i));
		}
	}
}
