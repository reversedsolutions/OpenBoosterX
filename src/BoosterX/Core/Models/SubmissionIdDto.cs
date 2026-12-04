using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SubmissionIdDto
{
	[JsonProperty("submissionId")]
	public string SubmissionId { get; set; }

	[JsonProperty("runId")]
	public string RunId { get; set; }

	[JsonProperty("publishedUtc")]
	public DateTime PublishedUtc { get; set; }

	[JsonProperty("score")]
	public double? Score { get; set; }

	[JsonProperty("cpu")]
	public string Cpu { get; set; }

	[JsonProperty("gpu")]
	public string Gpu { get; set; }

	[JsonProperty("isActive")]
	public bool IsActive { get; set; }
}
