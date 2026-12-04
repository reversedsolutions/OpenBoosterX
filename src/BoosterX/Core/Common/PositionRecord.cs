using System;

namespace BoosterX.Core;

internal struct PositionRecord
{
	private char[] __char;

	private int _position;

	public int Position
	{
		get
		{
			return _position;
		}
		set
		{
			_position = value;
		}
	}

	public PositionRecord(BoosterX.Core.IBoosterXService8<char> boosterXService8, int count)
		: this(CharHelper.ResolveChar(boosterXService8, count))
	{
	}

	private PositionRecord(char[] chars)
	{
		__char = chars;
		_position = 0;
	}

	public bool Validate()
	{
		return __char == null;
	}

	public void ApplyBoosterXService8(BoosterX.Core.IBoosterXService8<char> boosterXService8, char ch1)
	{
		if (_position == __char.Length)
		{
			ApplyBoosterXService84(boosterXService8, 1);
		}
		__char[_position++] = ch1;
	}

	public void ApplyBoosterXService82(BoosterX.Core.IBoosterXService8<char> boosterXService8, char[] chars, int count2, int count3)
	{
		if (_position + count3 >= __char.Length)
		{
			ApplyBoosterXService84(boosterXService8, count3);
		}
		Array.Copy(chars, count2, __char, _position, count3);
		_position += count3;
	}

	public void ApplyBoosterXService83(BoosterX.Core.IBoosterXService8<char> boosterXService8)
	{
		if (__char != null)
		{
			CharHelper.ApplyBoosterXService8(boosterXService8, __char);
			__char = null;
		}
		_position = 0;
	}

	private void ApplyBoosterXService84(BoosterX.Core.IBoosterXService8<char> boosterXService8, int count)
	{
		char[] array = CharHelper.ResolveChar(boosterXService8, (_position + count) * 2);
		if (__char != null)
		{
			Array.Copy(__char, array, _position);
			CharHelper.ApplyBoosterXService8(boosterXService8, __char);
		}
		__char = array;
	}

	public override string ToString()
	{
		return FormatText(0, _position);
	}

	public string FormatText(int value, int count)
	{
		return new string(__char, value, count);
	}

	public char[] GetChar()
	{
		return __char;
	}
}
