using System;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
public sealed class StartModel
{
	[JsonIgnore]
	public DateTime? Start { get; set; }

	[JsonIgnore]
	public DateTime? DateTime { get; set; }

	[JsonProperty("start", NullValueHandling = (NullValueHandling)1)]
	public ulong? Start2
	{
		get
		{
			if (!Start.HasValue)
			{
				return null;
			}
			return CalculateValue(Start.Value);
		}
		set
		{
			Start = (value.HasValue ? new DateTime?(ResolveDateTime(value.Value)) : null);
		}
	}

	[JsonProperty("end", NullValueHandling = (NullValueHandling)1)]
	public ulong? End
	{
		get
		{
			if (!DateTime.HasValue)
			{
				return null;
			}
			return CalculateValue(DateTime.Value);
		}
		set
		{
			DateTime = (value.HasValue ? new DateTime?(ResolveDateTime(value.Value)) : null);
		}
	}

	public StartModel()
	{
		Start = null;
		DateTime = null;
	}

	public StartModel(DateTime timestamp)
	{
		Start = timestamp;
		DateTime = null;
	}

	public StartModel(DateTime timestamp, DateTime timestamp2)
	{
		Start = timestamp;
		DateTime = timestamp2;
	}

	public static StartModel GetInstance()
	{
		return new StartModel(System.DateTime.UtcNow);
	}

	public static StartModel Create(double value)
	{
		return CreateTimeSpan(TimeSpan.FromSeconds(value));
	}

	public static StartModel CreateTimeSpan(TimeSpan timeout)
	{
		return new StartModel
		{
			Start = System.DateTime.UtcNow,
			DateTime = System.DateTime.UtcNow + timeout
		};
	}

	public static DateTime ResolveDateTime(ulong value)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds(Convert.ToDouble(value));
	}

	public static ulong CalculateValue(DateTime timestamp)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return Convert.ToUInt64((timestamp - dateTime).TotalMilliseconds);
	}
}
