using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class PassedValidationDto
{
	[JsonProperty("PassedValidation")]
	public bool PassedValidation { get; set; }

	[JsonProperty("RevisionId")]
	public string RevisionId { get; set; }

	[JsonProperty("ValidationResultUri")]
	public string ValidationResultUri { get; set; }
}
