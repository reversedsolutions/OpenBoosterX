using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonObject]
public sealed class UserfriendlyNameDto
{
	public uint SettingValue => Convert.ToUInt32(HexValue.Trim(), 16);

	public ulong QwordSettingValue => Convert.ToUInt64(HexValue.Trim(), 16);

	[JsonProperty("UserfriendlyName")]
	public string UserfriendlyName { get; set; }

	[JsonProperty("HexValue")]
	public string HexValue { get; set; }
}
