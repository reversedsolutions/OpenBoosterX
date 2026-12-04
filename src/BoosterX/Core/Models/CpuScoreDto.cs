using System;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark.Community;
using BoosterX.Modules.PcBenchmark.Online.Contracts;

namespace BoosterX.Core;

internal sealed class CpuScoreDto
{
	[JsonProperty("cpu_score")]
	public double? CpuScore { get; set; }

	[JsonProperty("gpu_score")]
	public double? GpuScore { get; set; }

	[JsonProperty("total_score")]
	public double? TotalScore { get; set; }

	[JsonProperty("pro_badge")]
	public bool ProBadge { get; set; }

	[JsonProperty("badges")]
	public CommunityBadge[] Badges { get; set; } = Array.Empty<CommunityBadge>();


	[JsonProperty("contacts_text")]
	public string ContactsText { get; set; } = string.Empty;


	[JsonProperty("community_revision")]
	public string CommunityRevision { get; set; }

	[JsonProperty("measurement_profile_id")]
	public string MeasurementProfileId { get; set; }

	[JsonProperty("ranking_policy_revision")]
	public long RankingPolicyRevision { get; set; }

	[JsonProperty("generation")]
	public string Generation { get; set; }

	[JsonProperty("score_model")]
	public string ScoreModel { get; set; }

	[JsonProperty("original_score_model")]
	public string OriginalScoreModel { get; set; }

	[JsonProperty("original_score")]
	public double? OriginalScore { get; set; }

	[JsonProperty("os")]
	public DisplayNameDto OperatingSystem { get; set; }

	[JsonProperty("submission_id")]
	public string SubmissionId { get; set; }

	[JsonProperty("report_reference")]
	public string ReportReference { get; set; }

	[JsonProperty("rank")]
	public long Rank { get; set; }

	[JsonProperty("score")]
	public double Score { get; set; }

	[JsonProperty("pc_score")]
	public double? PcScore { get; set; }

	[JsonProperty("performance")]
	public double? Performance { get; set; }

	[JsonProperty("core_latency")]
	public double? CoreLatency { get; set; }

	[JsonProperty("consistency")]
	public double? Consistency { get; set; }

	[JsonProperty("public_alias")]
	public string PublicAlias { get; set; }

	[JsonProperty("anonymous_label")]
	public string AnonymousLabel { get; set; }

	[JsonProperty("display_name")]
	public string DisplayName { get; set; }

	[JsonProperty("cpu")]
	public string Cpu { get; set; }

	[JsonProperty("gpu")]
	public string Gpu { get; set; }

	[JsonProperty("ram_tier")]
	public string RamTier { get; set; }

	[JsonProperty("ranking_class")]
	public CandidateMode RankingClass { get; set; }

	[JsonProperty("quality_badge")]
	public string QualityBadge { get; set; }

	[JsonProperty("quality")]
	public string Quality { get; set; }

	[JsonProperty("percentile")]
	public double? Percentile { get; set; }

	[JsonProperty("coarse_date")]
	public string CoarseDate { get; set; }

	[JsonProperty("date")]
	public string Date { get; set; }

	[JsonProperty("optimization_index")]
	public double? OptimizationIndex { get; set; }

	[JsonProperty("hardware")]
	public CpuDto Hardware { get; set; }

	[JsonProperty("verification_level")]
	public PcBenchmarkVerificationLevel VerificationLevel { get; set; }

	[JsonIgnore]
	public double Amount => PcScore ?? Score;

	[JsonIgnore]
	public string Name
	{
		get
		{
			string text = Cpu;
			if (text == null)
			{
				CpuDto hardware = Hardware;
				if (hardware == null)
				{
					return null;
				}
				VendorDto cpu = hardware.Cpu;
				if (cpu == null)
				{
					return null;
				}
				text = cpu.DisplayName;
			}
			return text;
		}
	}

	[JsonIgnore]
	public string Name2
	{
		get
		{
			string text = Gpu;
			if (text == null)
			{
				CpuDto hardware = Hardware;
				if (hardware == null)
				{
					return null;
				}
				VendorDto2 gpu = hardware.Gpu;
				if (gpu == null)
				{
					return null;
				}
				text = gpu.DisplayName;
			}
			return text;
		}
	}

	[JsonIgnore]
	public string Name3 => DisplayName ?? PublicAlias ?? AnonymousLabel;

	[JsonIgnore]
	public string Name4 => Quality ?? QualityBadge;

	[JsonIgnore]
	public string Name5 => Date ?? CoarseDate;

	[JsonIgnore]
	public string Name6 => ReportReference;
}
