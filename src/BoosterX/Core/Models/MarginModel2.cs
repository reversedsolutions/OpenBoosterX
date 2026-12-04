using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class MarginModel2
{
	private int _number;

	private bool _flag;

	public int Margin { get; set; }

	public IReadOnlyList<UInt32Handler3> Targets { get; set; } = Array.Empty<UInt32Handler3>();


	public string Reason { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return "HostCompositePerCcdOperation";
	}
}
