using System;

namespace BoosterX.Core;

internal readonly struct ValueRecord5 : IEquatable<ValueRecord5>
{
	public string Value { get; }

	public ValueRecord5(string value)
	{
		Value = value ?? string.Empty;
	}

	public static ValueRecord5 Create(string value)
	{
		return new ValueRecord5(value);
	}

	public bool Equals(ValueRecord5 valueRecord5)
	{
		return string.Equals(Value, valueRecord5.Value, StringComparison.OrdinalIgnoreCase);
	}

	bool IEquatable<ValueRecord5>.Equals(ValueRecord5 valueRecord5)
	{

		return this.Equals(valueRecord5);
	}

	public override bool Equals(object value)
	{
		if (value is ValueRecord5 valueRecord)
		{
			return Equals(valueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return StringComparer.OrdinalIgnoreCase.GetHashCode(Value ?? string.Empty);
	}

	public static bool operator ==(ValueRecord5 valueRecord5, ValueRecord5 valueRecord52)
	{
		return valueRecord5.Equals(valueRecord52);
	}

	public static bool operator !=(ValueRecord5 valueRecord5, ValueRecord5 valueRecord52)
	{
		return !valueRecord5.Equals(valueRecord52);
	}
}
