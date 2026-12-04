namespace BoosterX.Core;

internal readonly struct ValueRecord
{
	public string Value { get; }

	public ValueRecord(string value)
	{
		Value = value ?? string.Empty;
	}

	public static ValueRecord Create(string value)
	{
		return new ValueRecord(value);
	}
}
