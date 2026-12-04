namespace BoosterX.Modules.PcBenchmark.Community;

internal sealed class CommunitySettings
{
	public bool BadgesVisible { get; set; }

	public bool RequestsEnabled { get; set; }

	public bool RequireProForRequests { get; set; } = true;


	public bool ContactsVisible { get; set; }

	public bool ContactsEditingEnabled { get; set; }

	public bool RequireProForContacts { get; set; } = true;


	public bool FiltersEnabled { get; set; }

	public bool RequireProForFilters { get; set; } = true;

}
