using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VersionDto3
{
	[JsonProperty("version")]
	public string Version { get; set; }

	[JsonProperty("hash")]
	public string Hash { get; set; }

	[JsonProperty("statistics_version")]
	public string StatisticsVersion { get; set; }

	[JsonProperty("score_model_id")]
	public string ScoreModelId { get; set; }

	[JsonProperty("reference_profile_id")]
	public string ReferenceProfileId { get; set; }

	[JsonProperty("reference_profile_hash")]
	public string ReferenceProfileHash { get; set; }

	[JsonProperty("run_quality_model")]
	public string RunQualityModel { get; set; }

	[JsonProperty("duration_profile_id")]
	public string DurationProfileId { get; set; }

	[JsonProperty("calibration_contract_id")]
	public string CalibrationContractId { get; set; }
}
