using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace BoosterX.Core;

internal static class WindowsPathHelper
{
	private static readonly Regex _regex = new Regex("%([^%]+)%", RegexOptions.Compiled);

	public static string FormatText(string value)
	{
		value = NormalizeText(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		try
		{
			value = Environment.ExpandEnvironmentVariables(value.Trim());
			value = value.Trim('"');
			if (value.StartsWith("\\??\\", StringComparison.Ordinal))
			{
				value = value.Substring(4);
			}
			if (value.StartsWith("\\\\?\\", StringComparison.Ordinal))
			{
				value = value.Substring(4);
			}
			value = FormatText3(value);
			if (ContainsItem(value) && Validate(value))
			{
				return Path.GetFullPath(value).TrimEnd('\\');
			}
			return string.Empty;
		}
		catch
		{
			value = value.Trim().Trim('"').TrimEnd('\\');
			return (!ContainsItem(value) || !Validate(value)) ? string.Empty : value;
		}
	}

	public static string FormatTextString(string value)
	{
		string text = FormatText2(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		try
		{
			string text2;
			if (File.Exists(text))
			{
				string directoryName = Path.GetDirectoryName(text);
				if (directoryName != null)
				{
					text2 = directoryName.TrimEnd('\\');
					if (text2 != null)
					{
						goto IL_0044;
					}
				}
				text2 = string.Empty;
				goto IL_0044;
			}
			return Path.GetFullPath(text).TrimEnd('\\');
			IL_0044:
			return text2;
		}
		catch
		{
			return text.TrimEnd('\\');
		}
	}

	private static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		try
		{
			value = Environment.ExpandEnvironmentVariables(value.Trim());
			value = value.Trim('"');
			if (value.StartsWith("\\??\\", StringComparison.Ordinal))
			{
				value = value.Substring(4);
			}
			if (value.StartsWith("\\\\?\\", StringComparison.Ordinal))
			{
				value = value.Substring(4);
			}
			value = FormatText3(value);
			if (ContainsItem(value) && Validate(value))
			{
				return Path.GetFullPath(value).TrimEnd('\\');
			}
			return string.Empty;
		}
		catch
		{
			value = value.Trim().Trim('"').TrimEnd('\\');
			return (!ContainsItem(value) || !Validate(value)) ? string.Empty : value;
		}
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (string.IsNullOrWhiteSpace(folderPath))
		{
			return value;
		}
		string text = value.TrimStart('\\', '/');
		if (text.StartsWith("SystemRoot\\", StringComparison.OrdinalIgnoreCase))
		{
			return Path.Combine(folderPath, text.Substring(11));
		}
		if (text.StartsWith("Windows\\", StringComparison.OrdinalIgnoreCase))
		{
			string pathRoot = Path.GetPathRoot(folderPath);
			if (!string.IsNullOrWhiteSpace(pathRoot))
			{
				return Path.Combine(pathRoot, text);
			}
			return value;
		}
		if (!text.StartsWith("System32\\", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("SysWOW64\\", StringComparison.OrdinalIgnoreCase) && !text.StartsWith("System\\", StringComparison.OrdinalIgnoreCase))
		{
			return value;
		}
		return Path.Combine(folderPath, text);
	}

	private static bool ContainsItem(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		try
		{
			if (!Path.IsPathRooted(value) && !value.Contains("\\") && !value.Contains("/"))
			{
				string extension = Path.GetExtension(value);
				return extension.Equals(".exe", StringComparison.OrdinalIgnoreCase) || extension.Equals(".dll", StringComparison.OrdinalIgnoreCase) || extension.Equals(".sys", StringComparison.OrdinalIgnoreCase) || extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase) || extension.Equals(".bat", StringComparison.OrdinalIgnoreCase) || extension.Equals(".cmd", StringComparison.OrdinalIgnoreCase) || extension.Equals(".ps1", StringComparison.OrdinalIgnoreCase) || extension.Equals(".msi", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	private static bool Validate(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (value.StartsWith("\\\\", StringComparison.Ordinal))
		{
			return true;
		}
		try
		{
			string pathRoot = Path.GetPathRoot(value);
			return pathRoot != null && pathRoot.Length >= 3 && pathRoot[1] == ':' && (pathRoot[2] == '\\' || pathRoot[2] == '/');
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	public static bool Matches(string value, string text)
	{
		value = FormatText(value);
		text = FormatTextString(text);
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (!text.EndsWith("\\", StringComparison.Ordinal))
			{
				text += "\\";
			}
			return value.StartsWith(text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public static bool ValidateString(string value)
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		if (!Matches(value, Path.Combine(folderPath, "System32")))
		{
			return Matches(value, Path.Combine(folderPath, "SysWOW64"));
		}
		return true;
	}

	public static bool Validate2(string value)
	{
		value = FormatText(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = FormatTextString(Environment.GetFolderPath(Environment.SpecialFolder.Windows));
		string text2 = FormatTextString(Path.Combine(text, "System32"));
		string text3 = FormatTextString(Path.Combine(text, "SysWOW64"));
		if (!Matches(value, text2) && !Matches(value, text3))
		{
			return Matches(value, text);
		}
		return true;
	}

	public static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = _regex.Replace(value.Trim(), (Match match12) => match12.Value);
		value = value.Trim();
		if (value.StartsWith("\"", StringComparison.Ordinal))
		{
			int num = value.IndexOf('"', 1);
			if (num > 1)
			{
				return value.Substring(1, num - 1);
			}
		}
		int num2 = value.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
		if (num2 >= 0)
		{
			return value.Substring(0, num2 + 4).Trim();
		}
		int num3 = value.IndexOf(".sys", StringComparison.OrdinalIgnoreCase);
		if (num3 >= 0)
		{
			return value.Substring(0, num3 + 4).Trim();
		}
		int num4 = value.IndexOf(".dll", StringComparison.OrdinalIgnoreCase);
		if (num4 >= 0)
		{
			return value.Substring(0, num4 + 4).Trim();
		}
		int num5 = value.IndexOf(".ico", StringComparison.OrdinalIgnoreCase);
		if (num5 >= 0)
		{
			return value.Substring(0, num5 + 4).Trim();
		}
		int num6 = value.IndexOf(' ');
		if (num6 <= 0)
		{
			return value;
		}
		return value.Substring(0, num6).Trim();
	}

	public static bool Validate3(string value, string text, string text2, string text3)
	{
		if (!ContainsItemString(value, text2, text3))
		{
			return ContainsItem2(text, text2, text3);
		}
		return true;
	}

	public static bool ContainsItemString(string value, string text, string text2)
	{
		string value15 = (text + " " + Path.GetFileNameWithoutExtension(text2)).ToLowerInvariant();
		string value16 = IsAlphanumeric(value);
		if (!string.IsNullOrWhiteSpace(value16) && IsAlphanumeric(value15).Contains(value16))
		{
			return true;
		}
		List<string> list = ResolveString(value).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		string text3 = IsAlphanumeric(value15);
		return list.Any((string value14) => text3.Contains(value14));
	}

	public static bool ContainsItem2(string value, string text, string text2)
	{
		string value2 = (text + " " + Path.GetFileNameWithoutExtension(text2)).ToLowerInvariant();
		string value3 = IsAlphanumeric(value);
		if (!string.IsNullOrWhiteSpace(value3))
		{
			return IsAlphanumeric(value2).Contains(value3);
		}
		return false;
	}

	public static string FormatText4(string value)
	{
		try
		{
			value = FormatText(value);
			if (!File.Exists(value))
			{
				return string.Empty;
			}
			FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(value);
			return versionInfo.ProductName ?? versionInfo.FileDescription ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string IsAlphanumeric(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		string text = value.ToLowerInvariant();
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private static IEnumerable<string> ResolveString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			yield break;
		}
		foreach (Match item in Regex.Matches(value.ToLowerInvariant(), "[a-z0-9]+"))
		{
			string value2 = item.Value;
			if (value2.Length >= 3 && !value2.All(char.IsDigit) && !Validate4(value2))
			{
				yield return IsAlphanumeric(value2);
			}
		}
	}

	private static bool Validate4(string value)
	{
		switch (value)
		{
		case "llc":
		case "amd":
		case "inc":
		case "app":
		case "ltd":
		case "corp":
		case "cloud":
		case "intel":
		case "apple":
		case "setup":
		case "adobe":
		case "nvidia":
		case "system":
		case "update":
		case "google":
		case "helper":
		case "install":
		case "company":
		case "service":
		case "updater":
		case "windows":
		case "monitor":
		case "services":
		case "software":
		case "microsoft":
		case "uninstall":
		case "application":
		case "corporation":
			return true;
		default:
			return false;
		}
	}
}
