namespace BoosterX.Core;

internal readonly struct ValueRecord4
{
	public static readonly ValueRecord4 ValueRecord42 = new ValueRecord4(string.Empty);

	public string Value { get; }

	public ValueRecord4(string value)
	{
		Value = value;
	}

	public static ValueRecord4 Create(string value)
	{
		return new ValueRecord4(value);
	}

	public static ValueRecord4 CreateString(string value)
	{
		return new ValueRecord4(value);
	}

	public override string ToString()
	{
		return Value;
	}

	public static implicit operator ValueRecord4(string value)
	{
		return new ValueRecord4(value);
	}
}
