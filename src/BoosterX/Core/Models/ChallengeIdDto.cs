using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ChallengeIdDto
{
	[JsonProperty("challenge_id")]
	public string ChallengeId { get; set; }

	[JsonProperty("nonce")]
	public string Nonce { get; set; }

	[JsonProperty("engine_bound")]
	public bool EngineBound { get; set; }
}
