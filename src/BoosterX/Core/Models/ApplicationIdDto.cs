using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ApplicationIdDto : DetailsModel
{
	[JsonProperty("application_id")]
	public string ApplicationId { get; private set; }

	[JsonProperty("name")]
	public new string Name { get; private set; }
}
