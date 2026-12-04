using System;

namespace BoosterX.Modules.PcBenchmark.Community;

internal sealed class CommunityRequest
{
	public string Code { get; set; }

	public string Status { get; set; }

	public string Decision { get; set; }

	public string ContactsText { get; set; } = string.Empty;


	public string[] BadgeIds { get; set; } = Array.Empty<string>();

}
