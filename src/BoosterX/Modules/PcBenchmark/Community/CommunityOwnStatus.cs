using System;

namespace BoosterX.Modules.PcBenchmark.Community;

internal sealed class CommunityOwnStatus
{
	public CommunityRequest Request { get; set; }

	public string ContactsText { get; set; } = string.Empty;


	public bool ContactsHidden { get; set; }

	public string[] BadgeIds { get; set; } = Array.Empty<string>();

}
