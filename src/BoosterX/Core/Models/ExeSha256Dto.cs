using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ExeSha256Dto
{
	[JsonProperty("exe_sha256")]
	public string ExeSha256 { get; set; }
}
