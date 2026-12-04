namespace BoosterX.Core;

internal enum BlockedMode
{
	Blocked,
	NotAttempted,
	Rejected,
	CommitUncertain,
	NotVerified,
	Verified,
	VerifiedButRecoveryStateUncertain,
	NoChanges
}
