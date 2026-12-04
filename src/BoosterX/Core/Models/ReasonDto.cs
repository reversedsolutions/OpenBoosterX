using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ReasonDto
{
	[JsonProperty("reason")]
	public ImpossibleScoreMode Reason { get; set; }

	[JsonProperty("details")]
	public string Details { get; set; }
}
