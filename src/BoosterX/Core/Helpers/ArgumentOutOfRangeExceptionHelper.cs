using System;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class ArgumentOutOfRangeExceptionHelper
{
	[Conditional("DEBUG")]
	public static void RunAction(bool enabled, string text)
	{
	}

	public static bool Matches(object value, object target)
	{
		if (value == target)
		{
			return true;
		}
		if (value != null && target != null)
		{
			if (value.GetType() != target.GetType())
			{
				if (JToken.Validate(value) && JToken.Validate(target))
				{
					return Convert.ToDecimal(value, CultureInfo.CurrentCulture).Equals(Convert.ToDecimal(target, CultureInfo.CurrentCulture));
				}
				if ((!(value is double) && !(value is float) && !(value is decimal)) || (!(target is double) && !(target is float) && !(target is decimal)))
				{
					return false;
				}
				return UInt64Helper2.IsValidDouble(Convert.ToDouble(value, CultureInfo.CurrentCulture), Convert.ToDouble(target, CultureInfo.CurrentCulture));
			}
			return value.Equals(target);
		}
		return false;
	}

	public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string value, object target, string text2)
	{
		string message = text2 + Environment.NewLine + "Actual value was {0}.".FormatText(CultureInfo.InvariantCulture, target);
		return new ArgumentOutOfRangeException(value, message);
	}

	public static string FormatText(object value)
	{
		if (value == null)
		{
			return "{null}";
		}
		if (!(value is string text))
		{
			return value.ToString();
		}
		return "\"" + text + "\"";
	}

	public static int CalculateValue(byte[] bytes, byte[] bytes2)
	{
		int num = bytes.Length.CompareTo(bytes2.Length);
		if (num != 0)
		{
			return num;
		}
		int num2 = 0;
		int num3;
		while (true)
		{
			if (num2 < bytes.Length)
			{
				num3 = bytes[num2].CompareTo(bytes2[num2]);
				if (num3 != 0)
				{
					break;
				}
				num2++;
				continue;
			}
			return 0;
		}
		return num3;
	}

	public static string FormatTextString(string value)
	{
		TryResolve(value, out var text, out var _);
		return text;
	}

	public static string FormatText2(string value)
	{
		TryResolve(value, out var _, out var text2);
		return text2;
	}

	public static void TryResolve(string value, out string text, out string text2)
	{
		int num = StringUtils.CalculateValue(value, ':');
		if (num != -1 && num != 0 && value.Length - 1 != num)
		{
			text = value.Substring(0, num);
			text2 = value.Substring(num + 1);
		}
		else
		{
			text = null;
			text2 = value;
		}
	}

	internal static RegexOptions ResolveRegexOptions(string value)
	{
		RegexOptions regexOptions = RegexOptions.None;
		for (int i = 0; i < value.Length; i++)
		{
			switch (value[i])
			{
			case 'm':
				regexOptions |= RegexOptions.Multiline;
				break;
			case 'i':
				regexOptions |= RegexOptions.IgnoreCase;
				break;
			case 'x':
				regexOptions |= RegexOptions.ExplicitCapture;
				break;
			case 's':
				regexOptions |= RegexOptions.Singleline;
				break;
			}
		}
		return regexOptions;
	}
}
