using System;
using System.IO;
using System.Text;
using PIManagerX;

namespace BoosterX.Core;

internal sealed class SystemManagerService4
{
	private sealed class SubEntry
	{
		private readonly string _text;

		private readonly string _text2;

		public SubEntry(string value, string text)
		{
			_text = value;
			_text2 = text;
		}

		public string GetText()
		{
			return _text;
		}

		public string GetText2()
		{
			return _text2;
		}
	}

	public static void RunAction(string value)
	{
		RunAction2(value, flag: true);
	}

	public static void RunActionString(string value)
	{
		RunAction2(value, flag: false);
	}

	private static void RunAction2(string value, bool flag)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			SubEntry subEntry = ResolveSubEntry(value);
			string text = FormatTextString(subEntry.GetText());
			string text2 = (string.IsNullOrWhiteSpace(subEntry.GetText2()) ? string.Empty : (" " + subEntry.GetText2()));
			if (text.Equals(".reg", StringComparison.OrdinalIgnoreCase))
			{
				ProcessHelper3.FormatText("cmd.exe /c \"" + subEntry.GetText() + "\"", flag: false);
			}
			else if (text.Equals(".bat", StringComparison.OrdinalIgnoreCase))
			{
				ProcessHelper3.FormatText("cmd.exe /c call \"" + subEntry.GetText() + "\"" + text2, flag);
			}
			else if (text.Equals(".ps1", StringComparison.OrdinalIgnoreCase))
			{
				ProcessHelper3.FormatText("powershell.exe -NoProfile -ExecutionPolicy Bypass -File \"" + subEntry.GetText() + "\"" + text2, flag);
			}
			else
			{
				ProcessHelper3.FormatText(FormatTextSubEntry(subEntry, text2), flag);
			}
		}
	}

	private static SubEntry ResolveSubEntry(string value)
	{
		string text = FormatText(value.Trim());
		SubEntry result = new SubEntry(text, string.Empty);
		if (!FormatTextString(text).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
		{
			return result;
		}
		PManagerX.ShellLink shellLink = new PManagerX.ShellLink();
		((PManagerX.IPersistFile)shellLink).Load(text, 0u);
		StringBuilder stringBuilder = new StringBuilder(260);
		StringBuilder stringBuilder2 = new StringBuilder(260);
		PManagerX.WIN32_FIND_DATAW pfd = default(PManagerX.WIN32_FIND_DATAW);
		((PManagerX.IShellLink)shellLink).GetPath(stringBuilder, stringBuilder.Capacity, out pfd, (PManagerX.SLGP_FLAGS)0);
		((PManagerX.IShellLink)shellLink).GetArguments(stringBuilder2, stringBuilder2.Capacity);
		string value2 = stringBuilder.ToString();
		if (string.IsNullOrWhiteSpace(value2))
		{
			return result;
		}
		return new SubEntry(value2, stringBuilder2.ToString());
	}

	private static string FormatText(string value)
	{
		if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
		{
			return value.Substring(1, value.Length - 2);
		}
		return value;
	}

	private static string FormatTextString(string value)
	{
		try
		{
			return Path.GetExtension(value) ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string FormatTextSubEntry(SubEntry subEntry, string text)
	{
		if (string.IsNullOrWhiteSpace(subEntry.GetText2()) && !Validate(subEntry.GetText()))
		{
			return subEntry.GetText() + text;
		}
		return "\"" + subEntry.GetText() + "\"" + text;
	}

	private static bool Validate(string value)
	{
		try
		{
			return File.Exists(value);
		}
		catch
		{
			return false;
		}
	}
}
