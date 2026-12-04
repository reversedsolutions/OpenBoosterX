namespace BoosterX.Core;

internal enum CandidateMode2
{
	Candidate,
	ScreenPassed,
	CoreValidated,
	VectorValidated,
	Failed,
	Inconclusive,
	CombinedValidated,
	TransitionValidated,
	ProbationValidated,
	ProvisionallyValidated,
	ExternalInterference,
	ThermalAbort,
	InfrastructureFailure,
	Cancelled,
	PostValidationFailure,
	ProbationInterrupted,
	NeedsRevalidation,
	GroupInteractionFailure,
	StableButNoBenefit,
	ClockStretchDetected,
	PerformanceRegression
}
