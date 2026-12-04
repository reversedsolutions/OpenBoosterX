using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

internal static class StringUtils
{
	private enum Kind
	{

	}

	public static bool Validate(string value)
	{
		return string.IsNullOrEmpty(value);
	}

	public static string FormatText(this string value, IFormatProvider formatProvider, object obj2)
	{
		return value.FormatText4(formatProvider, new object[1] { obj2 });
	}

	public static string FormatTextString(this string value, IFormatProvider formatProvider, object obj2, object obj3)
	{
		return value.FormatText4(formatProvider, new object[2] { obj2, obj3 });
	}

	public static string FormatText2(this string value, IFormatProvider formatProvider, object obj2, object obj3, object obj4)
	{
		return value.FormatText4(formatProvider, new object[3] { obj2, obj3, obj4 });
	}

	public static string FormatText3(this string value, IFormatProvider formatProvider, object obj2, object obj3, object obj4, object obj5)
	{
		return value.FormatText4(formatProvider, new object[4] { obj2, obj3, obj4, obj5 });
	}

	private static string FormatText4(this string value, IFormatProvider formatProvider, object[] args)
	{
		ValidationUtils.ArgumentNotNull(value, "format");
		return string.Format(formatProvider, value, args);
	}

	public static bool IsWhitespace(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (value.Length == 0)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < value.Length)
			{
				if (!char.IsWhiteSpace(value[num]))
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

	public static StringWriter CreateStringWriter(int value)
	{
		return new StringWriter(new StringBuilder(value), CultureInfo.InvariantCulture);
	}

	public static void ApplyChar(char ch, char[] chars)
	{
		chars[0] = '\\';
		chars[1] = 'u';
		chars[2] = UInt64Helper2.ResolveChar(((int)ch >> 12) & 0xF);
		chars[3] = UInt64Helper2.ResolveChar(((int)ch >> 8) & 0xF);
		chars[4] = UInt64Helper2.ResolveChar(((int)ch >> 4) & 0xF);
		chars[5] = UInt64Helper2.ResolveChar(ch & 0xF);
	}

	public static TSource ResolveTSource<TSource>(this IEnumerable<TSource> items, Func<TSource, string> selector, string text2)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (selector == null)
		{
			throw new ArgumentNullException("selector");
		}
		IEnumerable<TSource> source = items.Where((TSource item2) => string.Equals(selector(item2), text2, StringComparison.OrdinalIgnoreCase));
		if (source.Count() <= 1)
		{
			return source.SingleOrDefault();
		}
		return items.Where((TSource item3) => string.Equals(selector(item3), text2, StringComparison.Ordinal)).SingleOrDefault();
	}

	public static string FormatText5(string value)
	{
		if (!Validate(value) && char.IsUpper(value[0]))
		{
			char[] array = value.ToCharArray();
			for (int i = 0; i < array.Length && (i != 1 || char.IsUpper(array[i])); i++)
			{
				bool flag = i + 1 < array.Length;
				if (!(i > 0 && flag) || char.IsUpper(array[i + 1]))
				{
					array[i] = ResolveChar(array[i]);
					continue;
				}
				if (char.IsSeparator(array[i + 1]))
				{
					array[i] = ResolveChar(array[i]);
				}
				break;
			}
			return new string(array);
		}
		return value;
	}

	private static char ResolveChar(char ch)
	{
		ch = char.ToLower(ch, CultureInfo.InvariantCulture);
		return ch;
	}

	public static string FormatText6(string value)
	{
		return BuildText(value, '_');
	}

	public static string FormatText7(string value)
	{
		return BuildText(value, '-');
	}

	private static string BuildText(string value, char ch1)
	{
		if (Validate(value))
		{
			return value;
		}
		StringBuilder stringBuilder = new StringBuilder();
		Kind kind = (Kind)0;
		for (int i = 0; i < value.Length; i++)
		{
			if (value[i] == ' ')
			{
				if (kind != 0)
				{
					kind = (Kind)3;
				}
			}
			else if (char.IsUpper(value[i]))
			{
				switch (kind)
				{
				case (Kind)2:
				{
					bool flag = i + 1 < value.Length;
					if (i > 0 && flag)
					{
						char c = value[i + 1];
						if (!char.IsUpper(c) && c != ch1)
						{
							stringBuilder.Append(ch1);
						}
					}
					break;
				}
				case (Kind)1:
				case (Kind)3:
					stringBuilder.Append(ch1);
					break;
				}
				char value2 = char.ToLower(value[i], CultureInfo.InvariantCulture);
				stringBuilder.Append(value2);
				kind = (Kind)2;
			}
			else if (value[i] == ch1)
			{
				stringBuilder.Append(ch1);
				kind = (Kind)0;
			}
			else
			{
				if (kind == (Kind)3)
				{
					stringBuilder.Append(ch1);
				}
				stringBuilder.Append(value[i]);
				kind = (Kind)1;
			}
		}
		return stringBuilder.ToString();
	}

	public static bool IsValidChar(char ch)
	{
		return char.IsHighSurrogate(ch);
	}

	public static bool IsValidChar2(char ch)
	{
		return char.IsLowSurrogate(ch);
	}

	public static int CalculateValue(string value, char ch1)
	{
		return value.IndexOf(ch1);
	}

	public static string FormatText8(string value, string text, string text2)
	{
		return value.Replace(text, text2);
	}

	public static bool ValidateString(this string value, char ch1)
	{
		if (value.Length > 0)
		{
			return value[0] == ch1;
		}
		return false;
	}

	public static bool Validate2(this string value, char ch1)
	{
		if (value.Length > 0)
		{
			return value[value.Length - 1] == ch1;
		}
		return false;
	}

	public static string IsWhitespaceString(this string value, int count, int count2)
	{
		if (value == null)
		{
			throw new ArgumentNullException();
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count2 < 0)
		{
			throw new ArgumentOutOfRangeException("count2");
		}
		int num = count + count2 - 1;
		if (num >= value.Length)
		{
			throw new ArgumentOutOfRangeException("count2");
		}
		while (count < num && char.IsWhiteSpace(value[count]))
		{
			count++;
		}
		while (num >= count && char.IsWhiteSpace(value[num]))
		{
			num--;
		}
		return value.Substring(count, num - count + 1);
	}
}
