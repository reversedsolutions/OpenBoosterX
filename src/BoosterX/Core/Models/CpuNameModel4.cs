namespace BoosterX.Core;

internal sealed class CpuNameModel4
{
	private Am4V2Mode _am4V2Mode;

	private float _single;

	private uint _uInt32;

	public string CpuName { get; set; }

	public Am4V2Mode GetAm4V2Mode()
	{
		return _am4V2Mode;
	}

	public void SetAm4V2Mode(Am4V2Mode am4V2Mode)
	{
		_am4V2Mode = am4V2Mode;
	}

	public float GetSingle()
	{
		return _single;
	}

	public void SetAmount(float value)
	{
		_single = value;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}
}
