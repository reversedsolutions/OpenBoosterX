using System;
using System.Globalization;

namespace BoosterX.Core;

internal readonly struct DefaultValueRecord3 : IEquatable<DefaultValueRecord3>
{
	public uint Value { get; }

	public static DefaultValueRecord3 DefaultValue { get; } = new DefaultValueRecord3(0u);

	public DefaultValueRecord3(uint value)
	{
		Value = value;
	}

	public static DefaultValueRecord3 Create(uint value)
	{
		return new DefaultValueRecord3(value);
	}

	public string GetText()
	{
		return "https://steamdb.info/patchnotes/" + Value.ToString(CultureInfo.InvariantCulture);
	}

	public bool Equals(DefaultValueRecord3 defaultValueRecord3)
	{
		return Value == defaultValueRecord3.Value;
	}

	bool IEquatable<DefaultValueRecord3>.Equals(DefaultValueRecord3 defaultValueRecord3)
	{

		return this.Equals(defaultValueRecord3);
	}

	public override bool Equals(object value)
	{
		if (value is DefaultValueRecord3 defaultValueRecord)
		{
			return Equals(defaultValueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DefaultValueRecord3 defaultValueRecord3, DefaultValueRecord3 defaultValueRecord32)
	{
		return defaultValueRecord3.Equals(defaultValueRecord32);
	}

	public static bool operator !=(DefaultValueRecord3 defaultValueRecord3, DefaultValueRecord3 defaultValueRecord32)
	{
		return !defaultValueRecord3.Equals(defaultValueRecord32);
	}
}
