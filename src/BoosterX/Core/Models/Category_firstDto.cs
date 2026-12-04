using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class Category_firstDto
{
	[JsonProperty("category.first")]
	public string Category_first { get; set; }

	[JsonProperty("category.second")]
	public string Category_second { get; set; }

	[JsonProperty("category.third")]
	public string Category_third { get; set; }

	[JsonProperty("optOut.backupRestore")]
	public bool OptOut_backupRestore { get; set; }

	[JsonProperty("optOut.removeableMedia")]
	public bool OptOut_removeableMedia { get; set; }
}
