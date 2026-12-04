using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class VersionModel2
{
	public int Version { get; set; } = 3;


	public string TransactionId { get; set; }

	public string BootIdentity { get; set; }

	public string BootId { get; set; }

	public string CpuName { get; set; }

	public int Family { get; set; }

	public int Model { get; set; }

	public int Stepping { get; set; }

	public int PackageType { get; set; }

	public MatisseMode CodeName { get; set; }

	public Am4V2Mode ProtocolGroup { get; set; }

	public uint SmuVersion { get; set; }

	public uint PmTableVersion { get; set; }

	public ulong PmTableBase { get; set; }

	public float ObservedBaselinePeakPptWatts { get; set; }

	public uint RequestedPptWatts { get; set; }

	public AmdPboControl Control { get; set; }

	public RsmuMode Mailbox { get; set; }

	public uint CommandId { get; set; }

	public uint EncodedMilliwatts { get; set; }

	public float ObservedBaseline { get; set; }

	public uint RequestedValue { get; set; }

	public uint EncodedValue { get; set; }

	public string PreviousResult { get; set; }

	public DateTime TimestampUtc { get; set; }

	public string Phase { get; set; }

	public bool CommandAttempted { get; set; }

	public bool RebootRequired { get; set; }

	public string Result { get; set; }

	public string DirectClassification { get; set; }

	public float? DirectLimitBefore { get; set; }

	public float? DirectLimitAfter { get; set; }

	public float? DirectTctlBefore { get; set; }

	public float? DirectTctlAfter { get; set; }
}
