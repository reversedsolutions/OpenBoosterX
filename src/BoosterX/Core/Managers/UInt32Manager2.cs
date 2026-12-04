namespace BoosterX.Core;

internal sealed class UInt32Manager2
{
	private uint _uInt32;

	private PptLimitMode _pptLimitMode;

	private PptLimitMode? _nullable;

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public PptLimitMode GetPptLimitMode()
	{
		return _pptLimitMode;
	}

	public void SetPptLimitMode(PptLimitMode pptLimitMode)
	{
		_pptLimitMode = pptLimitMode;
	}

	public PptLimitMode? GetNullable()
	{
		return _nullable;
	}

	public void SetPptLimitMode2(PptLimitMode? pptLimitMode)
	{
		_nullable = pptLimitMode;
	}

	internal bool Validate()
	{
		return GetNullable().HasValue;
	}
}
