using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ItemsDto
{
	[JsonProperty("items")]
	public List<NameDto5> Items { get; set; } = new List<NameDto5>();


	[JsonProperty("raw_audit_opt_in")]
	public bool RawAuditOptIn { get; set; }
}
