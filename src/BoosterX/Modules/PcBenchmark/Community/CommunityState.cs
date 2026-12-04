using System;

namespace BoosterX.Modules.PcBenchmark.Community;

internal sealed class CommunityState
{
	public string Revision { get; set; }

	public CommunitySettings Settings { get; set; } = new CommunitySettings();


	public CommunityBadge[] Badges { get; set; } = Array.Empty<CommunityBadge>();

}
