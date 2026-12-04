using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ValidationEnvironmentModel
{
	public string ValidationEnvironment { get; set; } = "Windows";


	public string ValidationScope { get; set; } = "WindowsRuntimeValidated";


	public Guid? ActivePowerScheme { get; set; }

	public string ActivePowerSchemeName { get; set; }

	public bool? IsAcPowered { get; set; }

	public string WindowsProductName { get; set; }

	public string WindowsEdition { get; set; }

	public string WindowsDisplayVersion { get; set; }

	public string WindowsBuild { get; set; }

	public StableIdModel2 MinimumProcessorState { get; set; }

	public StableIdModel2 MaximumProcessorState { get; set; }

	public StableIdModel2 BoostMode { get; set; }

	public IReadOnlyList<StableIdModel2> EnergyPerformancePreference { get; set; } = Array.Empty<StableIdModel2>();


	public StableIdModel2 CoreParkingMinimum { get; set; }

	public StableIdModel2 CoreParkingMaximum { get; set; }

	public StableIdModel2 HeterogeneousPolicy { get; set; }

	public ExecutionSpeedControlledModel ProcessPowerThrottling { get; set; }

	public DeviceNameModel ProcessorDriver { get; set; }

	public string AmdChipsetPackage { get; set; } = "Unknown";


	public string AmdChipsetPackageSource { get; set; } = "UnavailableNoDocumentedSource";


	public string Failure { get; set; }
}
