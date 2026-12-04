using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SessionIdModel
{
	public Guid? SessionId { get; set; }

	public Guid? AutoCoSessionId { get; set; }

	public string TopologyIdentity { get; set; }

	public string ExactCpuIdentity { get; set; }

	public bool Active { get; set; }

	public bool RebootRequired { get; set; }

	public int ParameterWrites { get; set; }

	public int VerifiedChanges { get; set; }

	public string StopReason { get; set; }

	public Dictionary<string, int> VerifiedValues { get; set; } = new Dictionary<string, int>();


	public int Version { get; set; } = 1;


	public string BootIdentity { get; set; }

	public string CpuKey { get; set; }

	public Guid? PendingTransactionId { get; set; }

	public Dictionary<string, int> AcceptedValues { get; set; } = new Dictionary<string, int>();


	public DateTime? LastAppliedUtc { get; set; }
}
