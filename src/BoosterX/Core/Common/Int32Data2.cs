using System;

namespace BoosterX.Core;

internal struct Int32Data2
{
	public int Count;

	public int Count2;

	public int Count3;

	public int Count4;

	public int Count5;

	public int Count6;

	public int Count7;

	public int Count8;

	public int Count9;

	public BoosterXOptionKind30 BoosterXOptionKind30;

	private char[] _chars;

	private int _count;

	private static readonly int[] _values;

	private static readonly int _count2;

	private static readonly int _count3;

	private static readonly int _count4;

	private static readonly int _count5;

	private static readonly int _count6;

	private static readonly int _count7;

	private static readonly int _count8;

	private static readonly int _count9;

	private static readonly int _count10;

	private static readonly int _count11;

	private static readonly int _count12;

	private static readonly int _count13;

	private static readonly int _count14;

	static Int32Data2()
	{
		_values = new int[7] { -1, 10, 100, 1000, 10000, 100000, 1000000 };
		_count2 = 4;
		_count3 = 5;
		_count4 = 7;
		_count5 = 8;
		_count6 = 10;
		_count7 = 11;
		_count8 = 2;
		_count9 = 3;
		_count10 = 5;
		_count11 = 6;
		_count12 = 8;
		_count13 = 1;
		_count14 = 3;
	}

	public bool IsValidChar(char[] chars, int count, int count2)
	{
		_chars = chars;
		_count = count + count2;
		if (Validate(count) && Validate4(_count6 + count, 'T') && ValidateInt32(_count7 + count))
		{
			return true;
		}
		return false;
	}

	private bool Validate(int value)
	{
		if (TryGetValue(value, out Count) && 1 <= Count && Validate4(value + _count2, '-') && TryGetValueInt32(value + _count3, out Count2) && 1 <= Count2 && Count2 <= 12 && Validate4(value + _count4, '-') && TryGetValueInt32(value + _count5, out Count3) && 1 <= Count3)
		{
			return Count3 <= DateTime.DaysInMonth(Count, Count2);
		}
		return false;
	}

	private bool ValidateInt32(int value)
	{
		if (Validate2(ref value))
		{
			return Validate3(value);
		}
		return false;
	}

	private bool Validate2(ref int value)
	{
		if (TryGetValueInt32(value, out Count4) && Count4 <= 24 && Validate4(value + _count8, ':') && TryGetValueInt32(value + _count9, out Count5) && Count5 < 60 && Validate4(value + _count10, ':') && TryGetValueInt32(value + _count11, out Count6) && Count6 < 60 && (Count4 != 24 || (Count5 == 0 && Count6 == 0)))
		{
			value += _count12;
			if (Validate4(value, '.'))
			{
				Count7 = 0;
				int num = 0;
				while (++value < _count && num < 7)
				{
					int num2 = _chars[value] - 48;
					if (num2 < 0 || num2 > 9)
					{
						break;
					}
					Count7 = Count7 * 10 + num2;
					num++;
				}
				if (num < 7)
				{
					if (num == 0)
					{
						return false;
					}
					Count7 *= _values[7 - num];
				}
				if (Count4 == 24 && Count7 != 0)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private bool Validate3(int value)
	{
		if (value < _count)
		{
			char c = _chars[value];
			if (c != 'Z' && c != 'z')
			{
				if (value + 2 < _count && TryGetValueInt32(value + _count13, out Count8) && Count8 <= 99)
				{
					switch (c)
					{
					case '-':
						BoosterXOptionKind30 = (BoosterXOptionKind30)2;
						value += _count14;
						break;
					case '+':
						BoosterXOptionKind30 = (BoosterXOptionKind30)3;
						value += _count14;
						break;
					}
				}
				if (value < _count)
				{
					if (Validate4(value, ':'))
					{
						value++;
						if (value + 1 < _count && TryGetValueInt32(value, out Count9) && Count9 <= 99)
						{
							value += 2;
						}
					}
					else if (value + 1 < _count && TryGetValueInt32(value, out Count9) && Count9 <= 99)
					{
						value += 2;
					}
				}
			}
			else
			{
				BoosterXOptionKind30 = (BoosterXOptionKind30)1;
				value++;
			}
		}
		return value == _count;
	}

	private bool TryGetValue(int value, out int count)
	{
		if (value + 3 < _count)
		{
			int num = _chars[value] - 48;
			int num2 = _chars[value + 1] - 48;
			int num3 = _chars[value + 2] - 48;
			int num4 = _chars[value + 3] - 48;
			if (0 <= num && num < 10 && 0 <= num2 && num2 < 10 && 0 <= num3 && num3 < 10 && 0 <= num4 && num4 < 10)
			{
				count = ((num * 10 + num2) * 10 + num3) * 10 + num4;
				return true;
			}
		}
		count = 0;
		return false;
	}

	private bool TryGetValueInt32(int value, out int count)
	{
		if (value + 1 < _count)
		{
			int num = _chars[value] - 48;
			int num2 = _chars[value + 1] - 48;
			if (0 <= num && num < 10 && 0 <= num2 && num2 < 10)
			{
				count = num * 10 + num2;
				return true;
			}
		}
		count = 0;
		return false;
	}

	private bool Validate4(int value, char ch1)
	{
		if (value < _count)
		{
			return _chars[value] == ch1;
		}
		return false;
	}
}
