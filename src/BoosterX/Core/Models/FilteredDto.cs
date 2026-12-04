using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal class FilteredDto
{
	[JsonProperty("filtered")]
	public bool Filtered { get; set; }

	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; } = "pcbx-leaderboard-response-v1";


	[JsonProperty("scope")]
	public GlobalMode Scope { get; set; }

	[JsonProperty("available")]
	public bool Available { get; set; } = true;


	[JsonProperty("unavailable_reason")]
	public BoosterXOptionKind19? UnavailableReason { get; set; }

	[JsonProperty("ranking_class")]
	public CandidateMode RankingClass { get; set; }

	[JsonProperty("representative_policy")]
	public string RepresentativePolicy { get; set; }

	[JsonProperty("items")]
	public List<CpuScoreDto> Items { get; set; } = new List<CpuScoreDto>();


	[JsonProperty("entries")]
	public List<CpuScoreDto> Entries { get; set; } = new List<CpuScoreDto>();


	[JsonProperty("page")]
	public int Page { get; set; } = 1;


	[JsonProperty("page_size")]
	public int PageSize { get; set; } = 25;


	[JsonProperty("total")]
	public long Total { get; set; }

	[JsonProperty("self")]
	public ScopeDto Self { get; set; }

	[JsonIgnore]
	public IReadOnlyList<CpuScoreDto> Items2
	{
		get
		{
			List<CpuScoreDto> items = Items;
			List<CpuScoreDto> list;
			if (items == null || items.Count <= 0)
			{
				list = Entries;
				if (list == null)
				{
					return new List<CpuScoreDto>();
				}
			}
			else
			{
				list = Items;
			}
			return list;
		}
	}
}
