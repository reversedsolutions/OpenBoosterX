using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ProtocolVersionDto
{
	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; } = "pcbx-leaderboard-response-v1";


	[JsonProperty("ranking_class")]
	public CandidateMode RankingClass { get; set; }

	[JsonProperty("representative_policy")]
	public string RepresentativePolicy { get; set; }

	[JsonProperty("items")]
	public List<ScopeDto> Items { get; set; } = new List<ScopeDto>();

}
