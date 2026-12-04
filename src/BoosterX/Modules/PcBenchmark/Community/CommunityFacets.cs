using System;

namespace BoosterX.Modules.PcBenchmark.Community;

internal sealed class CommunityFacets
{
	public CommunityFacet[] Cpus { get; set; } = Array.Empty<CommunityFacet>();


	public CommunityFacet[] Gpus { get; set; } = Array.Empty<CommunityFacet>();


	public string[] RamTiers { get; set; } = Array.Empty<string>();


	public string[] FormFactors { get; set; } = Array.Empty<string>();

}
