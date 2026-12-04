namespace BoosterX.UI;

internal enum PassedMode2
{
	Passed,
	WheaError,
	WorkerFailure,
	WorkloadStoppedUnexpectedly,
	ThermalAbort,
	Timeout,
	Cancelled,
	TelemetryInsufficient,
	EvidenceInsufficient,
	CalculationMismatch,
	InterruptedByReboot
}
