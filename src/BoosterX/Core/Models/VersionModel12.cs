using System;

namespace BoosterX.Core;

internal sealed class VersionModel12
{
	public int Version { get; set; } = 1;


	public Guid SessionId { get; set; }

	public string BootIdentity { get; set; }

	public string CpuName { get; set; }

	public int Family { get; set; }

	public int Model { get; set; }

	public int Stepping { get; set; }

	public int PackageType { get; set; }

	public MatisseMode CodeName { get; set; }

	public Am4V2Mode ProtocolGroup { get; set; }

	public uint SmuVersion { get; set; }

	public int NormalizedCoreIndex { get; set; }

	public int CcdIndex { get; set; }

	public int CoreIndexWithinCcd { get; set; }

	public int SmuCoreSelector { get; set; }

	public FullCcdContiguousMode SelectorEvidence { get; set; }

	public MarginKind Control { get; set; } = (MarginKind)1;


	public Mp1Mode Mailbox { get; set; } = Mp1Mode.Rsmu;


	public uint CommandId { get; set; }

	public int CandidateMargin { get; set; }

	public uint EncodedArgument { get; set; }

	public string ConsentScope { get; set; }

	public DateTime TimestampUtc { get; set; }

	public string Phase { get; set; }

	public bool CommandAttempted { get; set; }

	public bool RebootRequired { get; set; }

	public string Result { get; set; }

	public string PreviousResult { get; set; }
}
