using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SubmissionIdDto2
{
	[JsonProperty("submission_id")]
	public string SubmissionId { get; set; }

	[JsonProperty("upload_available")]
	public bool UploadAvailable { get; set; }

	[JsonProperty("required_artifacts")]
	public List<NameDto> RequiredArtifacts { get; set; } = new List<NameDto>();

}
