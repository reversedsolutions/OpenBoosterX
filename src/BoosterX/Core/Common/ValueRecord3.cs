namespace BoosterX.Core;

internal readonly struct ValueRecord3
{
	public string Value { get; }

	public ValueRecord3(string value)
	{
		Value = value ?? string.Empty;
	}

	public static ValueRecord3 Create(string value)
	{
		return new ValueRecord3(value);
	}
}
