namespace BoosterX.Core;

internal enum TargetWheaMode
{
	None,
	TargetWhea,
	OtherCoreWhea,
	CalculationMismatch,
	Reboot,
	TelemetryFailure,
	ThermalAbort,
	Cancellation,
	ContradictoryPass,
	AmbiguousWrite,
	ApplyRejected,
	AppliedVectorMismatch,
	UnknownBaseline,
	PerformanceRegression,
	ThermalRegression,
	InsufficientPerformanceEvidence
}
