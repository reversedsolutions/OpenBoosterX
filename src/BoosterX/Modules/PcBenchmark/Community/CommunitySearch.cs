using System;

namespace BoosterX.Modules.PcBenchmark.Community;

internal sealed class CommunitySearch
{
	public string MeasurementProfileId { get; set; }

	public string Generation { get; set; } = "Current";


	public int Page { get; set; } = 1;


	public int PageSize { get; set; } = 25;


	public string Cpu { get; set; } = string.Empty;


	public string Gpu { get; set; } = string.Empty;


	public string Nickname { get; set; } = string.Empty;


	public bool ExactNickname { get; set; }

	public string RamTier { get; set; } = string.Empty;


	public string FormFactor { get; set; } = string.Empty;


	public bool HasRamTimings { get; set; }

	public bool HasContacts { get; set; }

	public bool HasAnyBadge { get; set; }

	public string[] BadgeIds { get; set; } = Array.Empty<string>();


	public double? MinScore { get; set; }

	public double? MaxScore { get; set; }
}
