using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal abstract class CmdDto
{
	[JsonProperty("cmd")]
	[JsonConverter(typeof(CustomJsonConverter))]
	public DispatchMode Command { get; set; }

	[JsonProperty("nonce")]
	public string Nonce { get; set; }

	protected internal CmdDto()
	{
	}

	protected internal CmdDto(long value)
	{
		Nonce = value.ToString();
	}

	public override string ToString()
	{
		return $"Payload || Command: {Command}, Nonce: {Nonce}";
	}
}
