using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonObject]
public sealed class UserfriendlyNameDto2
{
	[JsonProperty("UserfriendlyName")]
	public string UserfriendlyName { get; set; }

	[JsonProperty("HexSettingID")]
	public string HexSettingID { get; set; }

	[JsonProperty("Description")]
	public string Description { get; set; }

	[JsonProperty("GroupName")]
	public string GroupName { get; set; }

	[JsonProperty("AlternateNames")]
	public string AlternateNames { get; set; }

	[JsonProperty("OverrideDefault")]
	public string OverrideDefault { get; set; }

	[JsonProperty("MinRequiredDriverVersion")]
	public float MinRequiredDriverVersion { get; set; }

	[JsonProperty("MaxRequiredDriverVersion")]
	public float MaxRequiredDriverVersion { get; set; }

	[JsonProperty("Hidden")]
	public bool Hidden { get; set; }

	[JsonProperty("HasConstraints")]
	public bool HasConstraints { get; set; }

	[JsonProperty("FallbackType")]
	public string FallbackType { get; set; }

	[JsonProperty("DataType")]
	private string DataType
	{
		set
		{
			if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(FallbackType))
			{
				FallbackType = value;
			}
		}
	}

	[JsonProperty("SettingValues")]
	public List<UserfriendlyNameDto> SettingValues { get; set; }

	public uint SettingId => Convert.ToUInt32(HexSettingID.Trim(), 16);

	public uint? DefaultValue
	{
		get
		{
			if (!string.IsNullOrEmpty(OverrideDefault))
			{
				return Convert.ToUInt32(OverrideDefault.Trim(), 16);
			}
			return null;
		}
	}

	public ulong? DefaultQwordValue
	{
		get
		{
			if (!string.IsNullOrEmpty(OverrideDefault))
			{
				return Convert.ToUInt64(OverrideDefault.Trim(), 16);
			}
			return null;
		}
	}
}
