using System;

namespace BoosterX.Core;

internal static class LengthRecordExtensions
{
	public static int CalculateValue(this LengthRecord2 lengthRecord2, char ch1, int count2, int count3)
	{
		int num = Array.IndexOf(lengthRecord2.GetChar(), ch1, lengthRecord2.GetNumber() + count2, count3);
		if (num == -1)
		{
			return -1;
		}
		return num - lengthRecord2.GetNumber();
	}

	public static bool IsValidLengthRecord2(this LengthRecord2 lengthRecord2, string text)
	{
		if (text.Length > lengthRecord2.Length)
		{
			return false;
		}
		char[] @char = lengthRecord2.GetChar();
		int num = 0;
		while (true)
		{
			if (num < text.Length)
			{
				if (text[num] != @char[num + lengthRecord2.GetNumber()])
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

	public static bool IsValidLengthRecord22(this LengthRecord2 lengthRecord2, string text)
	{
		if (text.Length > lengthRecord2.Length)
		{
			return false;
		}
		char[] @char = lengthRecord2.GetChar();
		int num = lengthRecord2.GetNumber() + lengthRecord2.Length - text.Length;
		int num2 = 0;
		while (true)
		{
			if (num2 < text.Length)
			{
				if (text[num2] != @char[num2 + num])
				{
					break;
				}
				num2++;
				continue;
			}
			return true;
		}
		return false;
	}
}
