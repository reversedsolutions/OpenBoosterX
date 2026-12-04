using System.Collections.Generic;
using System.Text;

namespace BoosterX.Core;

internal sealed class CoreController21
{
	public static string FormatText(string value)
	{
		int num = 0;
		int i = 0;
		int num2 = 0;
		int j = 0;
		string text = value;
		foreach (char num3 in text)
		{
			if (num3 == '{')
			{
				num++;
			}
			if (num3 == '}')
			{
				i++;
			}
			if (num3 == '[')
			{
				num2++;
			}
			if (num3 == ']')
			{
				j++;
			}
		}
		for (; num > i; i++)
		{
			value += "}";
		}
		for (; num2 > j; j++)
		{
			value += "]";
		}
		return value;
	}

	public static string IsWhitespace(string value)
	{
		Stack<char> stack = new Stack<char>();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		char c = '\0';
		for (int i = 0; i < value.Length; i++)
		{
			char c2 = value[i];
			if (c2 == '"' && !Validate(value, i))
			{
				if (flag && !IsWhitespaceString(value, i + 1))
				{
					stringBuilder.Append('\\');
				}
				else
				{
					flag = !flag;
				}
			}
			if (!flag)
			{
				if (c2 != '{' && c2 != '[')
				{
					if ((c2 == '}' && (stack.Count == 0 || stack.Peek() != '{')) || (c2 == ']' && (stack.Count == 0 || stack.Peek() != '[')))
					{
						continue;
					}
					if (c2 == '}' || c2 == ']')
					{
						stack.Pop();
					}
				}
				else
				{
					stack.Push(c2);
				}
				if ((c == '}' || c == ']') && (c2 == '{' || c2 == '[' || c2 == '"'))
				{
					stringBuilder.Append(',');
				}
			}
			stringBuilder.Append(c2);
			if (!char.IsWhiteSpace(c2))
			{
				c = c2;
			}
		}
		while (stack.Count > 0)
		{
			char c3 = stack.Pop();
			stringBuilder.Append((c3 == '{') ? '}' : ']');
		}
		return stringBuilder.ToString();
	}

	private static bool Validate(string value, int count)
	{
		int num = 0;
		int num2 = count - 1;
		while (num2 >= 0 && value[num2] == '\\')
		{
			num++;
			num2--;
		}
		return num % 2 != 0;
	}

	private static bool IsWhitespaceString(string value, int count)
	{
		int i;
		for (i = count; i < value.Length && char.IsWhiteSpace(value[i]); i++)
		{
		}
		if (i < value.Length && value[i] != ':' && value[i] != ',' && value[i] != '}')
		{
			return value[i] == ']';
		}
		return true;
	}
}
