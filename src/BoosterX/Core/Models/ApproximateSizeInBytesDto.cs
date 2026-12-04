using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ApproximateSizeInBytesDto
{
	[JsonProperty("approximateSizeInBytes")]
	public long ApproximateSizeInBytes { get; set; }

	[JsonProperty("price")]
	public long Price { get; set; }
}
