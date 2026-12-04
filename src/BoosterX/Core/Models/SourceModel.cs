using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class SourceModel
{
	private ushort _uInt16;

	private byte __byte;

	private uint _uInt32;

	private byte _byte2;

	private byte? _nullable;

	private bool _flag;

	public CpuidLeaf1FMode Source { get; set; }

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

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public byte GetByte2()
	{
		return _byte2;
	}

	public void SetByte2(byte data)
	{
		_byte2 = data;
	}

	public byte? GetNullable()
	{
		return _nullable;
	}

	public void SetByte3(byte? data)
	{
		_nullable = data;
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
