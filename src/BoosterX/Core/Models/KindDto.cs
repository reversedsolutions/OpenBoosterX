using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KindDto
{
	[JsonProperty("kind")]
	public WindowsMode Kind { get; set; }

	[JsonProperty("state")]
	public State13 State { get; set; }

	[JsonProperty("errorCode", NullValueHandling = (NullValueHandling)1)]
	public string ErrorCode { get; set; }

	[JsonProperty("entries")]
	public List<NameDto6> Entries { get; set; } = new List<NameDto6>();

}
