using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CanonicalizationDto
{
	[JsonProperty("canonicalization")]
	public string Canonicalization { get; set; } = "pcbx-canonical-json-v1";


	[JsonProperty("bundle_manifest_sha256")]
	public string BundleManifestSha256 { get; set; }

	[JsonProperty("artifact_manifest_sha256")]
	public string ArtifactManifestSha256 { get; set; }

	[JsonProperty("canonical_payload_sha256")]
	public string CanonicalPayloadSha256 { get; set; }

	[JsonProperty("challenge_binding")]
	public ChallengeIdDto ChallengeBinding { get; set; }
}
