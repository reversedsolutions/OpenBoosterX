namespace BoosterX.Core;

internal enum EngineMissingMode
{
	None,
	EngineMissing,
	UnsupportedGpu,
	UnsupportedWindows,
	InvalidEnvironment,
	SelfCheckFailed,
	Canceled,
	CorruptResult,
	ProtocolMismatch,
	InternalEngineError,
	ControlledEngineFailure,
	UnknownEngineFailure,
	EmergencyTermination
}
