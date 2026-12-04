using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

internal sealed class DictionaryManager3
{
	private sealed class SubEntry
	{
		private readonly SubEntry2 _subEntry2;

		private readonly SubEntry2 _subEntry22;

		private SubEntry2 _subEntry23;

		internal SubEntry(SubEntry2 subEntry2, SubEntry2 subEntry22)
		{
			_subEntry2 = subEntry2;
			_subEntry22 = subEntry22;
		}

		internal SubEntry2 GetSubEntry2()
		{
			return _subEntry2;
		}

		internal SubEntry2 GetSubEntry22()
		{
			return _subEntry22;
		}

		internal SubEntry2 GetSubEntry23()
		{
			return _subEntry23;
		}

		internal void SetSubEntry2(SubEntry2 subEntry2)
		{
			_subEntry23 = subEntry2;
		}
	}

	internal sealed class SubEntry2
	{
		private readonly Kind _kind;

		private readonly int _number;

		private readonly int _number2;

		private readonly string _text;

		private readonly int _number3;

		internal SubEntry2(Kind kind, int count, int count2, string text3, int count4)
		{
			_kind = kind;
			_number = count;
			_number2 = count2;
			_text = text3;
			_number3 = count4;
		}

		internal Kind GetKind()
		{
			return _kind;
		}

		internal int GetNumber()
		{
			return _number;
		}

		internal int GetNumber2()
		{
			return _number2;
		}

		internal string GetText()
		{
			return _text;
		}

		internal int GetNumber3()
		{
			return _number3;
		}
	}

	internal enum Kind
	{

	}

	private sealed class SubEntry3
	{
		private readonly SubEntry2 _subEntry2;

		private readonly SubEntry2 _subEntry22;

		internal SubEntry3(SubEntry2 subEntry2, SubEntry2 subEntry22)
		{
			_subEntry2 = subEntry2;
			_subEntry22 = subEntry22;
		}

		internal SubEntry2 GetSubEntry2()
		{
			return _subEntry2;
		}

		internal SubEntry2 GetSubEntry22()
		{
			return _subEntry22;
		}
	}

	private readonly string _name;

	private readonly Dictionary<string, SubEntry3> _cache;

	private readonly Dictionary<string, SubEntry> _cache2;

	internal DictionaryManager3(string value)
	{
		_name = value ?? throw new ArgumentNullException("value");
		_cache = new Dictionary<string, SubEntry3>(StringComparer.OrdinalIgnoreCase);
		_cache2 = new Dictionary<string, SubEntry>(StringComparer.OrdinalIgnoreCase);
		ApplySubEntry2(IsWhitespace(value));
	}

	internal bool TryGetValue(IReadOnlyList<string> items, out string text)
	{
		if (_cache.TryGetValue(BuildTextString(items, -1), out var value))
		{
			text = value.GetSubEntry22().GetText();
			return true;
		}
		text = null;
		return false;
	}

	internal int CalculateValue(IReadOnlyList<string> items)
	{
		RunAction(items);
		int num = items.Count - 1;
		while (true)
		{
			if (num > 0)
			{
				if (_cache2.ContainsKey(BuildTextString(items, num)))
				{
					break;
				}
				num--;
				continue;
			}
			return 0;
		}
		return num;
	}

	internal string BuildText(IReadOnlyList<string> items, string text)
	{
		RunAction(items);
		string key = BuildTextString(items, -1);
		if (_cache.TryGetValue(key, out var value))
		{
			return _name.Remove(value.GetSubEntry22().GetNumber(), value.GetSubEntry22().GetNumber2() - value.GetSubEntry22().GetNumber()).Insert(value.GetSubEntry22().GetNumber(), FormatText2(text));
		}
		int num = items.Count - 1;
		SubEntry value2 = null;
		int num2 = num;
		while (num2 > 0 && !_cache2.TryGetValue(BuildTextString(items, num2), out value2))
		{
			num2--;
		}
		if (value2 == null)
		{
			throw new InvalidOperationException("The VDF root object was not found.");
		}
		string value3 = (_name.Contains("\r\n") ? "\r\n" : "\n");
		string text2 = FormatTextInt32(value2.GetSubEntry23().GetNumber()) + "\t";
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = num2; i < num; i++)
		{
			stringBuilder.Append(text2).Append(FormatText2(items[i])).Append(value3);
			stringBuilder.Append(text2).Append('{').Append(value3);
			text2 += "\t";
		}
		stringBuilder.Append(text2).Append(FormatText2(items[items.Count - 1])).Append("\t\t")
			.Append(FormatText2(text))
			.Append(value3);
		for (int num3 = num - 1; num3 >= num2; num3--)
		{
			text2 = text2.Substring(0, Math.Max(0, text2.Length - 1));
			stringBuilder.Append(text2).Append('}').Append(value3);
		}
		return _name.Insert(value2.GetSubEntry23().GetNumber3(), stringBuilder.ToString());
	}

	internal string FormatText(IReadOnlyList<string> items, int count)
	{
		RunAction(items);
		if (!_cache.TryGetValue(BuildTextString(items, -1), out var value))
		{
			return _name;
		}
		int num = value.GetSubEntry2().GetNumber3();
		int num2 = CalculateValueInt32(value.GetSubEntry22().GetNumber2());
		if (!IsWhitespaceInt32(num, value.GetSubEntry2().GetNumber()))
		{
			num = value.GetSubEntry2().GetNumber();
			num2 = value.GetSubEntry22().GetNumber2();
		}
		string text = _name.Remove(num, num2 - num);
		for (int num3 = items.Count - 1; num3 > count; num3--)
		{
			text = new DictionaryManager3(text).FormatTextString(items, num3);
		}
		return text;
	}

	private string FormatTextString(IReadOnlyList<string> items, int count)
	{
		string text2 = BuildTextString(items, count);
		string text = text2 + "\n";
		if (_cache2.TryGetValue(text2, out var value4) && !_cache.Keys.Any((string value2) => value2.StartsWith(text, StringComparison.OrdinalIgnoreCase)) && !_cache2.Keys.Any((string value3) => value3.Length > text2.Length && value3.StartsWith(text, StringComparison.OrdinalIgnoreCase)))
		{
			int number = value4.GetSubEntry2().GetNumber3();
			int num = CalculateValueInt32(value4.GetSubEntry23().GetNumber2());
			return _name.Remove(number, num - number);
		}
		return _name;
	}

	private void ApplySubEntry2(List<SubEntry2> items)
	{
		int count = 0;
		ResolveSubEntry2(items, ref count, new List<string>(), flag3: false);
	}

	private SubEntry2 ResolveSubEntry2(List<SubEntry2> items, ref int count, List<string> items2, bool flag3)
	{
		while (count < items.Count)
		{
			SubEntry2 subEntry = items[count];
			if (subEntry.GetKind() != (Kind)2)
			{
				if (subEntry.GetKind() != 0)
				{
					count++;
					continue;
				}
				SubEntry2 subEntry2 = subEntry;
				count++;
				while (count < items.Count && items[count].GetKind() == (Kind)3)
				{
					count++;
				}
				if (count >= items.Count)
				{
					break;
				}
				List<string> list = new List<string>(items2) { subEntry2.GetText() };
				SubEntry2 subEntry3 = items[count++];
				if (subEntry3.GetKind() == (Kind)0)
				{
					_cache[BuildTextString(list, -1)] = new SubEntry3(subEntry2, subEntry3);
				}
				else if (subEntry3.GetKind() == (Kind)1)
				{
					SubEntry subEntry4 = new SubEntry(subEntry2, subEntry3);
					_cache2[BuildTextString(list, -1)] = subEntry4;
					subEntry4.SetSubEntry2(ResolveSubEntry2(items, ref count, list, flag3: true));
				}
				continue;
			}
			count++;
			return subEntry;
		}
		if (flag3)
		{
			throw new InvalidDataException("The VDF object is not closed.");
		}
		return null;
	}

	private static List<SubEntry2> IsWhitespace(string value)
	{
		List<SubEntry2> list = new List<SubEntry2>();
		int i = 0;
		while (i < value.Length)
		{
			char c = value[i];
			if (char.IsWhiteSpace(c))
			{
				i++;
				continue;
			}
			if (c == '/' && i + 1 < value.Length && value[i + 1] == '/')
			{
				i = CalculateValue2(value, i + 2);
				continue;
			}
			switch (c)
			{
			default:
			{
				int num = i++;
				for (; i < value.Length && !char.IsWhiteSpace(value[i]) && value[i] != '{' && value[i] != '}'; i++)
				{
				}
				list.Add(new SubEntry2((Kind)3, num, i, value.Substring(num, i - num), CalculateValueString(value, num)));
				break;
			}
			case '"':
			{
				int count = i++;
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				while (i < value.Length)
				{
					char c2 = value[i++];
					if (c2 == '\\' && i < value.Length)
					{
						char c3 = value[i++];
						stringBuilder.Append(c3 switch
						{
							't' => '\t', 
							'n' => '\n', 
							_ => c3, 
						});
						continue;
					}
					if (c2 != '"')
					{
						stringBuilder.Append(c2);
						continue;
					}
					flag = true;
					break;
				}
				if (flag)
				{
					list.Add(new SubEntry2((Kind)0, count, i, stringBuilder.ToString(), CalculateValueString(value, count)));
					break;
				}
				throw new InvalidDataException("The VDF string is not closed.");
			}
			case '{':
			case '}':
				list.Add(new SubEntry2((c == '{') ? ((Kind)1) : ((Kind)2), i, i + 1, string.Empty, CalculateValueString(value, i)));
				i++;
				break;
			}
		}
		return list;
	}

	private static string BuildTextString(IReadOnlyList<string> items, int count)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		if (count < 0)
		{
			count = items.Count;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append('\n');
			}
			stringBuilder.Append(items[i]);
		}
		return stringBuilder.ToString();
	}

	private static void RunAction(IReadOnlyList<string> items)
	{
		if (items == null || items.Count < 2 || items.Any(string.IsNullOrWhiteSpace))
		{
			throw new ArgumentException("A VDF path must contain an object and a key.", "items");
		}
	}

	private static string FormatText2(string value)
	{
		return "\"" + (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
	}

	private string FormatTextInt32(int value)
	{
		int num = CalculateValueString(_name, value);
		int i;
		for (i = num; i < value && (_name[i] == ' ' || _name[i] == '\t'); i++)
		{
		}
		return _name.Substring(num, i - num);
	}

	private int CalculateValueInt32(int value)
	{
		int i;
		for (i = value; i < _name.Length && _name[i] != '\r' && _name[i] != '\n'; i++)
		{
		}
		if (i < _name.Length && _name[i] == '\r')
		{
			i++;
		}
		if (i < _name.Length && _name[i] == '\n')
		{
			i++;
		}
		return i;
	}

	private bool IsWhitespaceInt32(int value, int count)
	{
		int num = value;
		while (true)
		{
			if (num < count)
			{
				if (!char.IsWhiteSpace(_name[num]))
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

	private static int CalculateValueString(string value, int count)
	{
		int num = Math.Min(count, value.Length);
		while (num > 0 && value[num - 1] != '\n')
		{
			num--;
		}
		return num;
	}

	private static int CalculateValue2(string value, int count)
	{
		int i;
		for (i = count; i < value.Length && value[i] != '\n'; i++)
		{
		}
		return Math.Min(value.Length, i + 1);
	}
}
