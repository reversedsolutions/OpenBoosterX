namespace BoosterX.Core;

internal enum TransportRejectedMode
{
	TransportRejected,
	AcceptedButReadbackUnavailable,
	AcceptedButLimitUnchanged,
	AcceptedAndLimitReadbackObserved,
	TelemetryInsufficient,
	IdentityChanged,
	Cancelled,
	Error
}
