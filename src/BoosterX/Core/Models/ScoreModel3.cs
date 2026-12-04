namespace BoosterX.Core;

internal sealed class ScoreModel3
{
	private DoubleHandler3 _doubleHandler3;

	private DoubleHandler3 _doubleHandler32;

	private DoubleHandler3 _doubleHandler33;

	private DoubleHandler3 _doubleHandler34;

	public double? Score { get; set; }

	public DoubleHandler3 Cpu { get; set; }

	public DoubleHandler3 BaselineLatency { get; set; }

	public DoubleHandler3 LoadedLatency { get; set; }

	public DoubleHandler3 GetDoubleHandler3()
	{
		return _doubleHandler3;
	}

	public void SetDoubleHandler3(DoubleHandler3 doubleHandler3)
	{
		_doubleHandler3 = doubleHandler3;
	}

	public DoubleHandler3 GetDoubleHandler32()
	{
		return _doubleHandler32;
	}

	public void SetDoubleHandler32(DoubleHandler3 doubleHandler3)
	{
		_doubleHandler32 = doubleHandler3;
	}

	public DoubleHandler3 GetDoubleHandler33()
	{
		return _doubleHandler33;
	}

	public void SetDoubleHandler33(DoubleHandler3 doubleHandler3)
	{
		_doubleHandler33 = doubleHandler3;
	}

	public DoubleHandler3 GetDoubleHandler34()
	{
		return _doubleHandler34;
	}

	public void SetDoubleHandler34(DoubleHandler3 doubleHandler3)
	{
		_doubleHandler34 = doubleHandler3;
	}
}
