using System;
using System.Threading;

namespace BoosterX.Core;

internal sealed class CustomCharHandler : CharHandler
{
	internal sealed class SubEntry
	{
		internal readonly string _name;

		internal readonly int _count;

		internal SubEntry _subEntry;

		internal SubEntry(string value, int count, SubEntry subEntry)
		{
			_name = value;
			_count = count;
			_subEntry = subEntry;
		}
	}

	private static readonly int _count;

	private int _count2;

	private SubEntry[] _subEntryArray;

	private int _count3 = 31;

	static CustomCharHandler()
	{
		_count = Environment.TickCount;
	}

	public CustomCharHandler()
	{
		_subEntryArray = new SubEntry[_count3 + 1];
	}

	public override string FormatText(char[] chars, int count, int count2)
	{
		if (count2 == 0)
		{
			return string.Empty;
		}
		int num = count2 + _count;
		num += (num << 7) ^ chars[count];
		int num2 = count + count2;
		for (int i = count + 1; i < num2; i++)
		{
			num += (num << 7) ^ chars[i];
		}
		num -= num >> 17;
		num -= num >> 11;
		num -= num >> 5;
		int num3 = Volatile.Read(ref _count3);
		int num4 = num & num3;
		SubEntry subEntry = _subEntryArray[num4];
		while (true)
		{
			if (subEntry != null)
			{
				if (subEntry._count == num && Validate(subEntry._name, chars, count, count2))
				{
					break;
				}
				subEntry = subEntry._subEntry;
				continue;
			}
			return null;
		}
		return subEntry._name;
	}

	public string FormatTextString(string value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		int length = value.Length;
		if (length == 0)
		{
			return string.Empty;
		}
		int num = length + _count;
		for (int i = 0; i < value.Length; i++)
		{
			num += (num << 7) ^ value[i];
		}
		num -= num >> 17;
		num -= num >> 11;
		num -= num >> 5;
		SubEntry subEntry = _subEntryArray[num & _count3];
		while (true)
		{
			if (subEntry != null)
			{
				if (subEntry._count == num && subEntry._name.Equals(value, StringComparison.Ordinal))
				{
					break;
				}
				subEntry = subEntry._subEntry;
				continue;
			}
			return FormatText2(value, num);
		}
		return subEntry._name;
	}

	private string FormatText2(string value, int count)
	{
		int num = count & _count3;
		SubEntry subEntry = new SubEntry(value, count, _subEntryArray[num]);
		_subEntryArray[num] = subEntry;
		if (_count2++ == _count3)
		{
			RunAction();
		}
		return subEntry._name;
	}

	private void RunAction()
	{
		SubEntry[] subEntryArray = _subEntryArray;
		int num = _count3 * 2 + 1;
		SubEntry[] array = new SubEntry[num + 1];
		for (int i = 0; i < subEntryArray.Length; i++)
		{
			SubEntry subEntry = subEntryArray[i];
			while (subEntry != null)
			{
				int num2 = subEntry._count & num;
				SubEntry subEntry2 = subEntry._subEntry;
				subEntry._subEntry = array[num2];
				array[num2] = subEntry;
				subEntry = subEntry2;
			}
		}
		_subEntryArray = array;
		Volatile.Write(ref _count3, num);
	}

	private static bool Validate(string value, char[] chars, int count2, int count3)
	{
		if (value.Length != count3)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < value.Length)
			{
				if (value[num] != chars[count2 + num])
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
}
