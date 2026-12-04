using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ValuesModel
{
	private int _number;

	private int? _nullable;

	private int _number2;

	private bool _flag;

	public IReadOnlyList<uint> Values { get; set; } = Array.Empty<uint>();


	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
