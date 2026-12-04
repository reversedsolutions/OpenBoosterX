using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ULPDto
{
	[JsonProperty("DS")]
	public double DS { get; set; }

	[JsonProperty("US")]
	public double US { get; set; }

	[JsonProperty("ULP")]
	public List<PingModel> ULP { get; set; } = new List<PingModel>();


	[JsonProperty("DP")]
	public List<PingModel> DP { get; set; } = new List<PingModel>();


	[JsonProperty("UP")]
	public List<PingModel> UP { get; set; } = new List<PingModel>();

}
