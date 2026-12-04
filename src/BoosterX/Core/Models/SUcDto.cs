using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SUcDto
{
	[JsonProperty("SUC")]
	public bool SUc { get; set; }

	[JsonProperty("PING")]
	public double Ping { get; set; } = -1.0;


	[JsonProperty("SEND")]
	public long SEND { get; set; }

	[JsonProperty("RECT")]
	public long RECT { get; set; }

	[JsonProperty("SY")]
	public bool SY { get; set; } = true;


	public double CalculateValue(double value)
	{
		if (!(value - Ping > 100.0))
		{
			return value - Ping;
		}
		return 100.0;
	}
}
