namespace BoosterX.Core;

internal readonly struct ErrorRecord
{
	private readonly bool _flag;

	private readonly bool _flag2;

	private readonly double? _nullable;

	private readonly double? _nullable2;

	public string Error { get; }

	private ErrorRecord(bool enabled, bool flag, double? amount2, double? amount3, string text4)
	{
		_flag = enabled;
		_flag2 = flag;
		_nullable = amount2;
		_nullable2 = amount3;
		Error = text4;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public double? GetNullable()
	{
		return _nullable;
	}

	public double? GetNullable2()
	{
		return _nullable2;
	}

	public static ErrorRecord Create(double value, double amount)
	{
		return new ErrorRecord(enabled: true, flag: false, value, amount, null);
	}

	public static ErrorRecord CreateString(string value)
	{
		return new ErrorRecord(enabled: false, flag: false, null, null, value);
	}

	public static ErrorRecord Create2(string value)
	{
		return new ErrorRecord(enabled: false, flag: true, null, null, value);
	}
}
