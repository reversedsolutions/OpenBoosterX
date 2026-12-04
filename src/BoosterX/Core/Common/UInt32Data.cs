namespace BoosterX.Core;

internal readonly struct UInt32Data
{
	private readonly uint _uInt32;

	private readonly uint _uInt322;

	private readonly uint _uInt323;

	private readonly uint _uInt324;

	public UInt32Data(uint value, uint count, uint count2, uint count3)
	{
		_uInt32 = value;
		_uInt322 = count;
		_uInt323 = count2;
		_uInt324 = count3;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public uint GetUInt322()
	{
		return _uInt322;
	}

	public uint GetUInt323()
	{
		return _uInt323;
	}

	public uint GetUInt324()
	{
		return _uInt324;
	}
}
