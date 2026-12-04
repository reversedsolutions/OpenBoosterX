using System;

namespace BoosterX.Core;

internal readonly struct DefaultValueRecord2 : IEquatable<DefaultValueRecord2>
{
	public ulong Value { get; }

	public static DefaultValueRecord2 DefaultValue { get; } = new DefaultValueRecord2(0uL);

	public DefaultValueRecord2(ulong value)
	{
		Value = value;
	}

	public static DefaultValueRecord2 Create(ulong value)
	{
		return new DefaultValueRecord2(value);
	}

	public string FormatText(DefaultValueRecord defaultValueRecord)
	{
		return defaultValueRecord.GetText() + "/history/?changeid=M:" + Value;
	}

	public bool Equals(DefaultValueRecord2 defaultValueRecord2)
	{
		return Value == defaultValueRecord2.Value;
	}

	bool IEquatable<DefaultValueRecord2>.Equals(DefaultValueRecord2 defaultValueRecord2)
	{

		return this.Equals(defaultValueRecord2);
	}

	public override bool Equals(object value)
	{
		if (value is DefaultValueRecord2 defaultValueRecord)
		{
			return Equals(defaultValueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DefaultValueRecord2 defaultValueRecord2, DefaultValueRecord2 defaultValueRecord22)
	{
		return defaultValueRecord2.Equals(defaultValueRecord22);
	}

	public static bool operator !=(DefaultValueRecord2 defaultValueRecord2, DefaultValueRecord2 defaultValueRecord22)
	{
		return !defaultValueRecord2.Equals(defaultValueRecord22);
	}
}
