namespace BoosterX.Core;

internal enum PboModeMode
{
	Unknown,
	PboMode,
	PptLimitWatts,
	TdcLimitAmps,
	EdcLimitAmps,
	CoMode,
	CoAllCoreMargin,
	CoUnit,
	CoPerCoreMargin,
	PboLimitsMode,
	CoAllCoreSign,
	CoAllCoreMagnitude,
	CoPerCoreSign,
	CoPerCoreMagnitude,
	ThermalLimitCelsius,
	Scalar,
	BoostOverrideMhz,
	ScalarControl,
	BoostOverrideControl,
	BoostPositiveMagnitude,
	BoostNegativeMagnitude,
	ThermalControl
}
