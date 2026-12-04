namespace BoosterX.Core;

internal enum ExplicitLiveMode
{
	Unknown,
	ExplicitLive,
	ExternalOrFirmwareLive,
	StageRefreshResponsive,
	StaticFallback,
	UpdateFailure,
	WorkloadInvalid
}
