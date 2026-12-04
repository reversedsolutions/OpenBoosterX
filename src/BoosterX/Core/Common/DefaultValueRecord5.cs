using System;
using System.Globalization;

namespace BoosterX.Core;

internal readonly struct DefaultValueRecord5 : IEquatable<DefaultValueRecord5>
{
	public ulong Value { get; }

	public static DefaultValueRecord5 DefaultValue { get; } = new DefaultValueRecord5(0uL);

	public DefaultValueRecord5(ulong value)
	{
		Value = value;
	}

	public static DefaultValueRecord5 Create(ulong value)
	{
		return new DefaultValueRecord5(value);
	}

	public string GetText()
	{
		return "https://steamcommunity.com/sharedfiles/filedetails/?id=" + Value.ToString(CultureInfo.InvariantCulture);
	}

	public bool Equals(DefaultValueRecord5 defaultValueRecord5)
	{
		return Value == defaultValueRecord5.Value;
	}

	bool IEquatable<DefaultValueRecord5>.Equals(DefaultValueRecord5 defaultValueRecord5)
	{

		return this.Equals(defaultValueRecord5);
	}

	public override bool Equals(object value)
	{
		if (value is DefaultValueRecord5 defaultValueRecord)
		{
			return Equals(defaultValueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DefaultValueRecord5 defaultValueRecord5, DefaultValueRecord5 defaultValueRecord52)
	{
		return defaultValueRecord5.Equals(defaultValueRecord52);
	}

	public static bool operator !=(DefaultValueRecord5 defaultValueRecord5, DefaultValueRecord5 defaultValueRecord52)
	{
		return !defaultValueRecord5.Equals(defaultValueRecord52);
	}
}
