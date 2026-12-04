using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SchemaVersionDto2
{
	[JsonProperty("schemaVersion")]
	public int SchemaVersion { get; set; } = 2;


	[JsonProperty("capturedAtUtc")]
	public DateTime CapturedAtUtc { get; set; }

	[JsonProperty("boosterXVersion")]
	public string BoosterXVersion { get; set; } = string.Empty;


	[JsonProperty("sections")]
	public List<KindDto> Sections { get; set; } = new List<KindDto>();

}
