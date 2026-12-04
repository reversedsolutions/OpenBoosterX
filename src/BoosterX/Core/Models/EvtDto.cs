using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class EvtDto : CmdDto
{
	[JsonProperty("data", NullValueHandling = (NullValueHandling)1)]
	public JObject Data { get; set; }

	[JsonProperty("evt")]
	[JsonConverter(typeof(CustomJsonConverter))]
	public ReadyMode? Evt { get; set; }

	public EvtDto()
	{
		Data = null;
	}

	public EvtDto(long value)
		: base(value)
	{
		Data = null;
	}

	public T Compute<T>()
	{
		if (Data == null)
		{
			return default(T);
		}
		return Data.Compute3<T>();
	}

	public override string ToString()
	{
		return "Event " + base.ToString() + ", Event: " + (Evt.HasValue ? Evt.ToString() : "N/A");
	}
}
