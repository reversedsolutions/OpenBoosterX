using System;
using System.Globalization;

namespace BoosterX.Core;

internal readonly struct DefaultValueRecord : IEquatable<DefaultValueRecord>
{
	public uint Value { get; }

	public static DefaultValueRecord DefaultValue { get; } = new DefaultValueRecord(0u);

	public DefaultValueRecord(uint value)
	{
		Value = value;
	}

	public static DefaultValueRecord Create(uint value)
	{
		return new DefaultValueRecord(value);
	}

	public string GetText()
	{
		return "https://steamdb.info/depot/" + Value.ToString(CultureInfo.InvariantCulture);
	}

	public bool Equals(DefaultValueRecord defaultValueRecord)
	{
		return Value == defaultValueRecord.Value;
	}

	bool IEquatable<DefaultValueRecord>.Equals(DefaultValueRecord defaultValueRecord)
	{

		return this.Equals(defaultValueRecord);
	}

	public override bool Equals(object value)
	{
		if (value is DefaultValueRecord defaultValueRecord)
		{
			return Equals(defaultValueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DefaultValueRecord defaultValueRecord, DefaultValueRecord defaultValueRecord2)
	{
		return defaultValueRecord.Equals(defaultValueRecord2);
	}

	public static bool operator !=(DefaultValueRecord defaultValueRecord, DefaultValueRecord defaultValueRecord2)
	{
		return !defaultValueRecord.Equals(defaultValueRecord2);
	}
}
