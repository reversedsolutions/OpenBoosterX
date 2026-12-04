namespace BoosterX.Core;

internal readonly struct ValueRecord2
{
	public string Value { get; }

	public ValueRecord2(string value)
	{
		Value = value ?? string.Empty;
	}

	public static ValueRecord2 Create(string value)
	{
		return new ValueRecord2(value);
	}
}
