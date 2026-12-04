using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;

[JsonObject((MemberSerialization)1)]
internal sealed class ActiveMemorySnapshot
{
	internal bool ChannelsOnly { get; set; }

	[JsonProperty("captured_utc")]
	public DateTimeOffset CapturedUtc { get; set; } = DateTimeOffset.UtcNow;


	[JsonProperty("status")]
	public string Status { get; set; } = "unavailable";


	[JsonProperty("source", NullValueHandling = (NullValueHandling)1)]
	public string Source { get; set; }

	[JsonProperty("reason", NullValueHandling = (NullValueHandling)1)]
	public string Reason { get; set; }

	[JsonProperty("ddr_generation", NullValueHandling = (NullValueHandling)1)]
	public string DdrGeneration { get; set; }

	[JsonProperty("channels")]
	public List<ControllerDto> Channels { get; set; } = new List<ControllerDto>();


	public bool ShouldSerializeCapturedUtc()
	{
		return !ChannelsOnly;
	}

	public bool ShouldSerializeStatus()
	{
		return !ChannelsOnly;
	}

	public bool ShouldSerializeSource()
	{
		return !ChannelsOnly;
	}

	public bool ShouldSerializeReason()
	{
		return !ChannelsOnly;
	}

	public bool ShouldSerializeDdrGeneration()
	{
		return !ChannelsOnly;
	}

	internal static ActiveMemorySnapshot Unavailable(string reason)
	{
		return new ActiveMemorySnapshot
		{
			Reason = reason
		};
	}

	internal int? Common(Func<ControllerDto, int?> selector)
	{
		if (!(Status != "available") && Channels.Count != 0 && !Channels.Any((ControllerDto controllerDto3) => !controllerDto3.Validate()))
		{
			int?[] array = Channels.Select(selector).Distinct().ToArray();
			if (array.Length != 1)
			{
				return null;
			}
			return array[0];
		}
		return null;
	}

	internal double? CommonClock()
	{
		if (!(Status != "available") && Channels.Count != 0 && !Channels.Any((ControllerDto controllerDto4) => !controllerDto4.Validate()))
		{
			double?[] array = Channels.Select((ControllerDto controllerDto5) => controllerDto5.MemoryClockMhz).Distinct().ToArray();
			if (array.Length != 1)
			{
				return null;
			}
			return array[0];
		}
		return null;
	}
}
