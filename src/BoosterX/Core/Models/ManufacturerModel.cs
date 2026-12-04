using System;

namespace BoosterX.Core;

internal sealed class ManufacturerModel
{
	private int _number;

	private int _number2;

	public string Name { get; set; }

	public string Manufacturer { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public bool IsIntelCpu()
	{
		if (!Validate(Manufacturer, "GenuineIntel"))
		{
			return Validate(Name, "Intel");
		}
		return true;
	}

	public bool IsAmdCpu()
	{
		if (!Validate(Manufacturer, "AuthenticAMD"))
		{
			return Validate(Name, "AMD");
		}
		return true;
	}

	private static bool Validate(string value, string text)
	{
		if (value == null)
		{
			return false;
		}
		return value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
	}
}
