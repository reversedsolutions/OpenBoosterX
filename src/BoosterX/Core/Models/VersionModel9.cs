using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class VersionModel9
{
	public int Version { get; set; } = 2;


	public string BootIdentity { get; set; }

	public string CpuKey { get; set; }

	public string ProcessSessionId { get; set; }

	public bool ResumeRequired { get; set; }

	public string RecoveryClassification { get; set; }

	public Dictionary<AmdPboControl, int> LastAcceptedValues { get; set; } = new Dictionary<AmdPboControl, int>();


	public Dictionary<AmdPboControl, int> PendingValues { get; set; } = new Dictionary<AmdPboControl, int>();


	public Dictionary<AmdPboControl, int> LastAttemptedValues { get; set; } = new Dictionary<AmdPboControl, int>();


	public Dictionary<AmdPboControl, string> LastControlResults { get; set; } = new Dictionary<AmdPboControl, string>();


	public string LastResult { get; set; }

	public string TransactionId { get; set; }

	public string PlanHash { get; set; }

	public DateTime? LastAppliedUtc { get; set; }

	public uint? BoostBaseMhz { get; set; }

	[JsonIgnore]
	public uint? UInt32
	{
		get
		{
			if (LastAcceptedValues.TryGetValue(AmdPboControl.Ppt, out var value) && value >= 0)
			{
				return (uint)value;
			}
			return null;
		}
		set
		{
			RemoveEntry(LastAcceptedValues, AmdPboControl.Ppt, value);
		}
	}

	[JsonIgnore]
	public uint? UInt322
	{
		get
		{
			if (PendingValues.TryGetValue(AmdPboControl.Ppt, out var value) && value >= 0)
			{
				return (uint)value;
			}
			return null;
		}
		set
		{
			RemoveEntry(PendingValues, AmdPboControl.Ppt, value);
		}
	}

	[JsonIgnore]
	public uint? UInt323
	{
		get
		{
			if (LastAttemptedValues.TryGetValue(AmdPboControl.Ppt, out var value) && value >= 0)
			{
				return (uint)value;
			}
			return null;
		}
		set
		{
			RemoveEntry(LastAttemptedValues, AmdPboControl.Ppt, value);
		}
	}

	private static void RemoveEntry(IDictionary<AmdPboControl, int> map, AmdPboControl amdPboControl, uint? count2)
	{
		if (count2.HasValue)
		{
			map[amdPboControl] = checked((int)count2.Value);
		}
		else
		{
			map.Remove(amdPboControl);
		}
	}
}
