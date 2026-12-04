using System;

namespace BoosterX.Core;

internal static class ValidationEnvironmentModelHelper
{
	internal static bool Matches(ValidationEnvironmentModel validationEnvironmentModel, ValidationEnvironmentModel validationEnvironmentModel2)
	{
		if (validationEnvironmentModel != null && validationEnvironmentModel2 != null)
		{
			if (string.Equals(validationEnvironmentModel.WindowsBuild, validationEnvironmentModel2.WindowsBuild, StringComparison.Ordinal))
			{
				Guid? activePowerScheme = validationEnvironmentModel.ActivePowerScheme;
				Guid? activePowerScheme2 = validationEnvironmentModel2.ActivePowerScheme;
				if (activePowerScheme.HasValue == activePowerScheme2.HasValue && (!activePowerScheme.HasValue || activePowerScheme.GetValueOrDefault() == activePowerScheme2.GetValueOrDefault()) && IsValidStableIdModel2(validationEnvironmentModel.MinimumProcessorState, validationEnvironmentModel2.MinimumProcessorState) && IsValidStableIdModel2(validationEnvironmentModel.MaximumProcessorState, validationEnvironmentModel2.MaximumProcessorState) && IsValidStableIdModel2(validationEnvironmentModel.BoostMode, validationEnvironmentModel2.BoostMode) && IsValidStableIdModel2(validationEnvironmentModel.CoreParkingMinimum, validationEnvironmentModel2.CoreParkingMinimum) && IsValidStableIdModel2(validationEnvironmentModel.CoreParkingMaximum, validationEnvironmentModel2.CoreParkingMaximum))
				{
					return validationEnvironmentModel.ProcessPowerThrottling?.ExecutionSpeedThrottled == validationEnvironmentModel2.ProcessPowerThrottling?.ExecutionSpeedThrottled;
				}
			}
			return false;
		}
		return false;
	}

	private static bool IsValidStableIdModel2(StableIdModel2 stableIdModel2, StableIdModel2 stableIdModel22)
	{
		if (stableIdModel2?.AcValue == stableIdModel22?.AcValue)
		{
			return stableIdModel2?.DcValue == stableIdModel22?.DcValue;
		}
		return false;
	}
}
