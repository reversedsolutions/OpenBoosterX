using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ErrorSchemaVersionDto
{
	[JsonProperty("error_schema_version")]
	public string ErrorSchemaVersion { get; set; }

	[JsonProperty("error")]
	public CodeDto Error { get; set; }

	[JsonProperty("exit_code")]
	public int ExitCode { get; set; }
}
