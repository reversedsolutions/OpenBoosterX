using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace BoosterX.Internal.Json;

public static class AssemblyHelper
{
	public enum Kind
	{

	}

	public sealed class SubEntry
	{
		private string _text;

		private string _text2;

		private long _number;

		private Kind _kind = (Kind)2;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public long GetNumber()
		{
			return _number;
		}

		public void SetNumber(long value)
		{
			_number = value;
		}

		public Kind GetKind()
		{
			return _kind;
		}

		public void SetKind(Kind kind)
		{
			_kind = kind;
		}
	}

	private static readonly List<SubEntry> _list;

	static AssemblyHelper()
	{
		List<SubEntry> list = new List<SubEntry>();
		SubEntry subEntry = new SubEntry();
		subEntry.SetText("Newtonsoft.Json.dll");
		subEntry.SetTextString("13.0.0.0");
		subEntry.SetNumber(701992L);
		subEntry.SetKind((Kind)2);
		list.Add(subEntry);
		_list = list;
	}

	public static bool ContainsItem()
	{
		try
		{
			if (_list.Count == 0)
			{
				return true;
			}
			Dictionary<string, (Assembly, string)> dictionary = new Dictionary<string, (Assembly, string)>(StringComparer.OrdinalIgnoreCase);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				try
				{
					string text = FormatText(assembly);
					if (!string.IsNullOrEmpty(text) && File.Exists(text))
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
						if (!dictionary.ContainsKey(fileNameWithoutExtension))
						{
							dictionary[fileNameWithoutExtension] = (assembly, text);
						}
					}
				}
				catch
				{
				}
			}
			string b = FormatTextString(AppContext.BaseDirectory);
			string text2 = FormatTextString(Path.GetTempPath());
			foreach (SubEntry item3 in _list)
			{
				string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(item3.GetText());
				if (!dictionary.TryGetValue(fileNameWithoutExtension2, out var value))
				{
					return false;
				}
				(Assembly, string) tuple = value;
				Assembly item = tuple.Item1;
				string item2 = tuple.Item2;
				string text3 = FormatTextString(Path.GetDirectoryName(item2));
				if (string.Equals(text3, b, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				if (item3.GetKind() == (Kind)1 && !Validate(text3, text2))
				{
					return false;
				}
				try
				{
					if (new FileInfo(item2).Length != item3.GetNumber())
					{
						return false;
					}
				}
				catch
				{
					return false;
				}
				if (!Matches(item.GetName().Version?.ToString() ?? "0.0.0.0", item3.GetText2()))
				{
					return false;
				}
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string FormatText(Assembly assembly)
	{
		try
		{
			return assembly.Location;
		}
		catch
		{
			return null;
		}
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		return Path.GetFullPath(value).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
	}

	private static bool Validate(string value, string text)
	{
		if (string.IsNullOrEmpty(value) || string.IsNullOrEmpty(text))
		{
			return false;
		}
		string text2 = FormatTextString(value) + Path.DirectorySeparatorChar;
		string value2 = FormatTextString(text) + Path.DirectorySeparatorChar;
		return text2.StartsWith(value2, StringComparison.OrdinalIgnoreCase);
	}

	private static bool Matches(string value, string text)
	{
		if (TryGetValue(value, out var version) && TryGetValue(text, out var version2))
		{
			return version.Equals(version2);
		}
		return string.Equals(value?.Trim(), text?.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool TryGetValue(string value, out Version version)
	{
		try
		{
			version = new Version(value);
			return true;
		}
		catch
		{
			version = null;
			return false;
		}
	}
}
