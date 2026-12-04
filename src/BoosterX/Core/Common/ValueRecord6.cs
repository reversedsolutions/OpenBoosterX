using System;

namespace BoosterX.Core;

internal readonly struct ValueRecord6 : IEquatable<ValueRecord6>
{
	public long Value { get; }

	public ValueRecord6(long value)
	{
		Value = value;
	}

	public static ValueRecord6 Create(long value)
	{
		return new ValueRecord6(value);
	}

	public bool Equals(ValueRecord6 valueRecord6)
	{
		return Value == valueRecord6.Value;
	}

	bool IEquatable<ValueRecord6>.Equals(ValueRecord6 valueRecord6)
	{

		return this.Equals(valueRecord6);
	}

	public override bool Equals(object value)
	{
		if (value is ValueRecord6 valueRecord)
		{
			return Equals(valueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(ValueRecord6 valueRecord6, ValueRecord6 valueRecord62)
	{
		return valueRecord6.Equals(valueRecord62);
	}

	public static bool operator !=(ValueRecord6 valueRecord6, ValueRecord6 valueRecord62)
	{
		return !valueRecord6.Equals(valueRecord62);
	}
}
