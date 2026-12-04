namespace BoosterX.Core;

internal sealed class UInt16Manager
{
	private ushort _uInt16;

	private byte __byte;

	private byte _byte2;

	private byte _byte3;

	private bool? _nullable;

	private ulong? _nullable2;

	private ulong? _nullable3;

	private double? _nullable4;

	private double? _nullable5;

	private long _number;

	private double _amount;

	private double? _nullable6;

	private double? _nullable7;

	private bool _flag;

	private string _error;

	private ulong? _nullable8;

	private ulong? _nullable9;

	private ulong? _nullable10;

	private ulong? _nullable11;

	private ulong? _nullable12;

	public ushort GetUInt16()
	{
		return _uInt16;
	}

	public void SetUInt16(ushort value)
	{
		_uInt16 = value;
	}

	public byte GetByte()
	{
		return __byte;
	}

	public void SetByte(byte data)
	{
		__byte = data;
	}

	public byte GetByte2()
	{
		return _byte2;
	}

	public void SetByte2(byte data)
	{
		_byte2 = data;
	}

	public byte GetByte3()
	{
		return _byte3;
	}

	public void SetByte3(byte data)
	{
		_byte3 = data;
	}

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable = enabled;
	}

	public ulong? GetNullable2()
	{
		return _nullable2;
	}

	public void SetUInt64(ulong? value)
	{
		_nullable2 = value;
	}

	public ulong? GetNullable3()
	{
		return _nullable3;
	}

	public void SetUInt642(ulong? value)
	{
		_nullable3 = value;
	}

	public double? GetNullable4()
	{
		return _nullable4;
	}

	public void SetDouble(double? value)
	{
		_nullable4 = value;
	}

	public double? GetNullable5()
	{
		return _nullable5;
	}

	public void SetDouble2(double? value)
	{
		_nullable5 = value;
	}

	public long GetNumber()
	{
		return _number;
	}

	public void SetNumber(long value)
	{
		_number = value;
	}

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	public double? GetNullable6()
	{
		return _nullable6;
	}

	public void SetDouble3(double? value)
	{
		_nullable6 = value;
	}

	public double? GetNullable7()
	{
		return _nullable7;
	}

	public void SetDouble4(double? value)
	{
		_nullable7 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetError()
	{
		return _error;
	}

	public void SetText(string value)
	{
		_error = value;
	}

	public ulong? GetNullable8()
	{
		return _nullable8;
	}

	public void SetUInt643(ulong? value)
	{
		_nullable8 = value;
	}

	public ulong? GetNullable9()
	{
		return _nullable9;
	}

	public void SetUInt644(ulong? value)
	{
		_nullable9 = value;
	}

	public ulong? GetNullable10()
	{
		return _nullable10;
	}

	public void SetUInt645(ulong? value)
	{
		_nullable10 = value;
	}

	public ulong? GetNullable11()
	{
		return _nullable11;
	}

	public void SetUInt646(ulong? value)
	{
		_nullable11 = value;
	}

	public ulong? GetNullable12()
	{
		return _nullable12;
	}

	public void SetUInt647(ulong? value)
	{
		_nullable12 = value;
	}

	public string GetText()
	{
		return $"G{GetUInt16()}:P{GetByte()}";
	}

	public string GetText2()
	{
		return $"G{GetUInt16()}:C{GetByte2()}";
	}
}
