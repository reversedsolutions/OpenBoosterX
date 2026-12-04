namespace BoosterX.Core;

internal enum NotStartedMode
{
	NotStarted,
	Baseline,
	ApplyingCandidate,
	ValidatingCandidate,
	CoreQualified,
	ApplyingFinalVector,
	FinalValidation,
	Completed,
	Cancelled,
	Blocked,
	Aborted,
	ResumeRequired,
	Preflight,
	Resuming
}
