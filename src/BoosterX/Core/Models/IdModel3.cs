namespace BoosterX.Core;

internal sealed class IdModel3
{
	private ushort _uInt16;

	private byte __byte;

	private byte _byte2;

	private byte _byte3;

	private byte _byte4;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	public uint Id { get; set; }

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

	public byte GetByte4()
	{
		return _byte4;
	}

	public void SetByte4(byte data)
	{
		_byte4 = data;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public string GetText()
	{
		return $"G{GetUInt16()}:P{GetByte()}";
	}
}
