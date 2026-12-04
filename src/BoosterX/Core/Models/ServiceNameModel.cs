namespace BoosterX.Core;

internal sealed class ServiceNameModel
{
	private long _number;

	private ulong _uInt64;

	private int _number2;

	public string ServiceName { get; set; } = string.Empty;


	public string ExecutablePath { get; set; } = string.Empty;


	public int ProcessId { get; set; }

	public long GetNumber()
	{
		return _number;
	}

	public void SetNumber(long value)
	{
		_number = value;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetUInt64(ulong value)
	{
		_uInt64 = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public bool Validate()
	{
		return GetNumber2() > 1;
	}
}
