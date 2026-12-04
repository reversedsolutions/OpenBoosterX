using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ApplicationIdDto2
{
	[JsonProperty("ApplicationId")]
	public string ApplicationId { get; set; }

	[JsonProperty("DeclarationOrder")]
	public long DeclarationOrder { get; set; }

	[JsonProperty("Extensions")]
	public List<string> Extensions { get; set; }
}
