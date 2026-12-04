using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CodeDto
{
	[JsonProperty("code")]
	public string Code { get; set; }

	[JsonProperty("category")]
	public string Category { get; set; }

	[JsonProperty("message")]
	public string Message { get; set; }

	[JsonProperty("details")]
	public string Details { get; set; }

	[JsonProperty("win32")]
	public int Win32 { get; set; }

	[JsonProperty("hresult")]
	public string Hresult { get; set; }

	[JsonProperty("phase")]
	public string Phase { get; set; }

	[JsonProperty("recoverable")]
	public bool Recoverable { get; set; }
}
