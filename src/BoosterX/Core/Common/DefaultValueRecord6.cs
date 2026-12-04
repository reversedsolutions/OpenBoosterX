using System;

namespace BoosterX.Core;

internal readonly struct DefaultValueRecord6 : IEquatable<DefaultValueRecord6>
{
	public ulong Value { get; }

	public static DefaultValueRecord6 DefaultValue { get; } = new DefaultValueRecord6(0uL);

	public DefaultValueRecord6(ulong value)
	{
		Value = value;
	}

	public static DefaultValueRecord6 Create(ulong value)
	{
		return new DefaultValueRecord6(value);
	}

	public bool Equals(DefaultValueRecord6 defaultValueRecord6)
	{
		return Value == defaultValueRecord6.Value;
	}

	bool IEquatable<DefaultValueRecord6>.Equals(DefaultValueRecord6 defaultValueRecord6)
	{

		return this.Equals(defaultValueRecord6);
	}

	public override bool Equals(object value)
	{
		if (value is DefaultValueRecord6 defaultValueRecord)
		{
			return Equals(defaultValueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DefaultValueRecord6 defaultValueRecord6, DefaultValueRecord6 defaultValueRecord62)
	{
		return defaultValueRecord6.Equals(defaultValueRecord62);
	}

	public static bool operator !=(DefaultValueRecord6 defaultValueRecord6, DefaultValueRecord6 defaultValueRecord62)
	{
		return !defaultValueRecord6.Equals(defaultValueRecord62);
	}
}
