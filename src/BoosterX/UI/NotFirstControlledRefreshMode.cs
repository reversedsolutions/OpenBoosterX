namespace BoosterX.UI;

internal enum NotFirstControlledRefreshMode
{
	NotFirstControlledRefresh,
	NotRejectedPrerequisite,
	SnapshotChangedOrUnreadable,
	OwnershipLost,
	Cancelled,
	PrerequisiteChanged,
	CanonicalReadFailed,
	ExternalChangeDetected,
	RetryAttempted
}
