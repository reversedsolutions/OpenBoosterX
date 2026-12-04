namespace BoosterX.Core;

internal sealed class UInt32Entry
{
	private readonly uint _uInt32;

	private readonly uint _uInt322;

	private readonly uint _uInt323;

	internal UInt32Entry(uint value, uint count, uint count2)
	{
		_uInt32 = value;
		_uInt322 = count;
		_uInt323 = count2;
	}

	internal uint GetUInt32()
	{
		return _uInt32;
	}

	internal uint GetUInt322()
	{
		return _uInt322;
	}

	internal uint GetUInt323()
	{
		return _uInt323;
	}
}
