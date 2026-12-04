using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class PolicyIdModel
{
	public string PolicyId { get; set; }

	public ActivationKind Activation { get; set; }

	public int MaximumCommandCount { get; set; } = 1;


	public int MaximumAttemptsPerCore { get; set; } = 1;


	public bool StopOnFirstFailure { get; set; } = true;


	public bool RequiresOwnershipLease { get; set; } = true;


	public bool AllowsAllCoreOpcode { get; set; }

	public string ReviewedEvidenceId { get; set; }

	public int MinimumMargin { get; set; } = -30;


	public int MaximumMargin { get; set; }

	public TimeSpan MaximumDuration { get; set; } = TimeSpan.FromMinutes(15.0);


	public string Purpose { get; set; } = "Manual";


	public int MaximumSessionAttempts { get; set; } = 16;


	public IReadOnlyList<int> AllowedCores { get; set; } = Array.Empty<int>();


	internal static PolicyIdModel Create()
	{
		return new PolicyIdModel
		{
			PolicyId = "Co.Session.ClosedDefault",
			Activation = (ActivationKind)0,
			MaximumCommandCount = 1,
			MaximumAttemptsPerCore = 1,
			StopOnFirstFailure = true,
			RequiresOwnershipLease = true
		};
	}

	internal static PolicyIdModel CreateString(string value, int count, int count2, bool flag3, bool flag4)
	{
		return new PolicyIdModel
		{
			PolicyId = "Co.Session.ReviewedSameBoot",
			Activation = (ActivationKind)1,
			MaximumCommandCount = count,
			MaximumAttemptsPerCore = count2,
			StopOnFirstFailure = flag3,
			RequiresOwnershipLease = true,
			AllowsAllCoreOpcode = flag4,
			ReviewedEvidenceId = value
		};
	}
}
