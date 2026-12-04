using System;
using System.Globalization;

namespace BoosterX.Core;

internal readonly struct ProcessEntry
{
	private readonly int _number;

	private readonly long _number2;

	private readonly long _number3;

	private readonly string _text;

	internal ProcessEntry(int value, long count, string text2 = null, long count3 = 0L)
	{
		_number = value;
		_number2 = count;
		_number3 = Math.Max(count3, count);
		_text = (string.IsNullOrWhiteSpace(text2) ? ("PID " + value.ToString(CultureInfo.InvariantCulture)) : text2);
	}

	internal int GetNumber()
	{
		return _number;
	}

	internal long GetNumber2()
	{
		return _number2;
	}

	internal long GetNumber3()
	{
		return _number3;
	}

	internal string GetText()
	{
		return _text;
	}
}
