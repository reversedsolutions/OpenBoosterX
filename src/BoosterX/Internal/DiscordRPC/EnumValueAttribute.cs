using System;

namespace BoosterX.Internal.DiscordRPC;

internal sealed class EnumValueAttribute : Attribute
{
	public string Value { get; set; }

	public EnumValueAttribute(string value)
	{
		Value = value;
	}
}
