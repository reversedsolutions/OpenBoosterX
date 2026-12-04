using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CapturePolicyRevisionModel
{
	public long CapturePolicyRevision { get; set; }

	public long RankingPolicyRevision { get; set; }

	public string MeasurementProfileId { get; set; }

	public double? RankingPerformanceScore { get; set; }

	public double? RankingCoreLatencyScore { get; set; }

	public string RunId { get; set; }

	public DateTimeOffset TimestampUtc { get; set; }

	public string EngineVersion { get; set; }

	public string ProtocolVersion { get; set; }

	public string WorkloadFingerprint { get; set; }

	public string ScoreModelId { get; set; }

	public string ProtocolIdentityVersion { get; set; }

	public string ProtocolIdentityHash { get; set; }

	public string ReferenceProfileId { get; set; }

	public string ReferenceProfileHash { get; set; }

	public string DurationProfileId { get; set; }

	public string ExecutionProfileVersion { get; set; }

	public string ExecutionProfileKind { get; set; }

	public string ExecutionProfileHash { get; set; }

	public string UserProfileName { get; set; }

	public OperatingSystemModel Hardware { get; set; }

	public SchemaVersionDto SystemProfile { get; set; }

	public double? RankingPcScore { get; set; }

	public double? RankingConsistencyScore { get; set; }

	public string RankingScoreModel { get; set; }

	public double? PcScore { get; set; }

	public double? PerformanceScore { get; set; }

	public double? CoreLatencyScore { get; set; }

	public double? ConsistencyScore { get; set; }

	public string RunQuality { get; set; }

	public bool? Eligible { get; set; }

	public bool ScoreAvailable { get; set; }

	public BoosterX.UI.CandidateMode ScoreKind { get; set; }

	public string ScoreUnavailableReason { get; set; }

	public string BundlePath { get; set; }

	public long BundleSizeBytes { get; set; }

	public long RawSizeBytes { get; set; }

	public DateTimeOffset CreatedUtc { get; set; }
}
