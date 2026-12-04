using System;
using System.Globalization;
using System.Web;

namespace BoosterX.Core;

internal readonly struct DefaultValueRecord4 : IEquatable<DefaultValueRecord4>
{
	public uint Value { get; }

	public static DefaultValueRecord4 DefaultValue { get; } = new DefaultValueRecord4(0u);

	public DefaultValueRecord4(uint value)
	{
		Value = value;
	}

	public static DefaultValueRecord4 Create(uint value)
	{
		return new DefaultValueRecord4(value);
	}

	public string GetText()
	{
		return "https://steamdb.info/app/" + Value.ToString(CultureInfo.InvariantCulture);
	}

	public string FormatText(string value)
	{
		string text = "https://store.steampowered.com/app/" + Value.ToString(CultureInfo.InvariantCulture);
		if (value != null)
		{
			return text + "/?utm_source=" + HttpUtility.UrlEncode(value);
		}
		return text;
	}

	public bool Equals(DefaultValueRecord4 defaultValueRecord4)
	{
		return Value == defaultValueRecord4.Value;
	}

	bool IEquatable<DefaultValueRecord4>.Equals(DefaultValueRecord4 defaultValueRecord4)
	{

		return this.Equals(defaultValueRecord4);
	}

	public override bool Equals(object value)
	{
		if (value is DefaultValueRecord4 defaultValueRecord)
		{
			return Equals(defaultValueRecord);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public static bool operator ==(DefaultValueRecord4 defaultValueRecord4, DefaultValueRecord4 defaultValueRecord42)
	{
		return defaultValueRecord4.Equals(defaultValueRecord42);
	}

	public static bool operator !=(DefaultValueRecord4 defaultValueRecord4, DefaultValueRecord4 defaultValueRecord42)
	{
		return !defaultValueRecord4.Equals(defaultValueRecord42);
	}
}
