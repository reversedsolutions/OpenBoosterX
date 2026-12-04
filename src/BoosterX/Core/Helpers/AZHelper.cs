using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace BoosterX.Core;

internal static class AZHelper
{
	private static readonly Regex _regex = new Regex("[a-z][a-z0-9+.-]*://|mailto:|www\\.|[\\p{L}\\p{N}._%+-]+@[\\p{L}\\p{N}-]+\\.|(?<![\\p{L}\\p{N}_-])[\\p{L}\\p{N}](?:[\\p{L}\\p{N}-]*[\\p{L}\\p{N}])?(?:\\.[\\p{L}\\p{N}](?:[\\p{L}\\p{N}-]*[\\p{L}\\p{N}])?)*\\.(?:com|net|org|ru|рф|su|io|gg|me|co|tv|dev|app|xyz|info|biz|online|site|shop|top|ua|by|kz|de|uk|us|cc|ly)(?![\\p{L}\\p{N}_-])|(?<![\\p{L}\\p{N}_-])[\\p{L}\\p{N}](?:[\\p{L}\\p{N}-]*[\\p{L}\\p{N}])?\\.[\\p{L}]{2,63}[/?:#]", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100.0));

	internal static readonly string[] _entries = new string[16]
	{
		"Windows user name", "machine host name", "email address", "license key", "absolute local paths", "bundle path", "serial numbers", "MAC address", "Windows MachineGuid", "raw HWID and install identifiers",
		"client IP address", "process list", "command lines", "registry, service, driver, and autorun dumps", "full optimization profile", "credentials and tokens"
	};

	internal static string MatchPattern(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (value.Length > 256)
		{
			return "invalid_format";
		}
		string source;
		try
		{
			source = value.Normalize(NormalizationForm.FormKC);
		}
		catch (ArgumentException)
		{
			return "invalid_format";
		}
		string text = new string(source.Where((char ch3) => !char.IsWhiteSpace(ch3) && char.GetUnicodeCategory(ch3) != UnicodeCategory.Format).ToArray());
		text = text.Replace("[.]", ".").Replace("(.)", ".").Replace('。', '.');
		try
		{
			if (_regex.IsMatch(text))
			{
				return "link";
			}
		}
		catch (RegexMatchTimeoutException)
		{
			return "invalid_format";
		}
		string text2 = NormalizeText(value);
		if (text2 != null && text2.Length >= 3)
		{
			int num = text2.Count((char ch4) => ch4 == '.');
			bool flag = false;
			for (int i = 0; i + 1 < text2.Length; i++)
			{
				if (text2[i] == '.' && char.IsLetter(text2[i + 1]))
				{
					flag = true;
					break;
				}
			}
			if (num > 1 || flag)
			{
				return "invalid_format";
			}
			return null;
		}
		return "invalid_format";
	}

	internal static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string text = new string(value.Where((char ch5) => !char.IsControl(ch5)).ToArray());
		text = text.Trim();
		if (!Path.IsPathRooted(text) && !text.StartsWith("\\\\", StringComparison.Ordinal))
		{
			if (text.Length > 256)
			{
				return text.Substring(0, 256);
			}
			return text;
		}
		return null;
	}

	internal static string NormalizeText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && !value.Any(char.IsControl))
		{
			string text = Regex.Replace(value.Trim(), " +", " ");
			int length = text.Length;
			bool flag = ((length < 3 || length > 32) ? true : false);
			if (!flag && !text.Any(delegate(char ch6)
			{
				bool flag2;
				if (!(flag2 = (ch6 >= 'A' && ch6 <= 'Z') || (ch6 >= 'a' && ch6 <= 'z') || (ch6 >= '0' && ch6 <= '9')))
				{
					bool flag3 = ((ch6 == '-' || ch6 == '.' || ch6 == '_') ? true : false);
					flag2 = flag3;
				}
				return !flag2;
			}))
			{
				return text;
			}
			return null;
		}
		return null;
	}

	internal static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string[] value10 = new string(value.Replace("\r\n", "\n").Replace('\r', '\n').Select((char ch7) => (char.IsControl(ch7) && ch7 != '\n') ? ' ' : ch7)
			.ToArray()).Split('\n').Select((string value8) => Regex.Replace(value8, " +", " ").Trim()).Where((string value9) => value9.Length != 0)
			.Take(3)
			.ToArray();
		string text = string.Join(Environment.NewLine, value10).Trim();
		int length = text.Length;
		if (length <= 256)
		{
			if (length == 0)
			{
				return null;
			}
			return text;
		}
		return text.Substring(0, 256).TrimEnd();
	}
}
