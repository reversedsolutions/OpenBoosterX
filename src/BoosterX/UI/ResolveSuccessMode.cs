namespace BoosterX.UI;

internal enum ResolveSuccessMode
{
	ResolveSuccess,
	UpdateSuccess,
	UpdateRejectedPrerequisite,
	UpdateFailure,
	ReadSuccess,
	ReadFailure,
	LiveTableObserved,
	StaticTableObserved,
	SnapshotReadable,
	SnapshotRefreshSuccessful,
	ContinuouslyChanging,
	StageRefreshResponsive,
	ExternalOrFirmwareChangeObserved,
	StaticSnapshot,
	WorkloadQualityValid,
	WorkloadQualityInvalid,
	FirstRefreshRecovered
}
