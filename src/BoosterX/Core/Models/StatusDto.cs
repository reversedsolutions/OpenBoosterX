using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class StatusDto
{
	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonIgnore]
	public bool IsEnabled
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Id))
			{
				return !string.Equals(Status, "Rejected", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}
}
