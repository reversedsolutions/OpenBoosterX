using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class DeviceIdModel
{
	public Guid DeviceId { get; set; }

	public string DeviceInstancePath { get; set; }

	public string Name { get; set; }

	public string Vendor { get; set; }

	public string DeviceClass { get; set; }

	public string IconKey { get; set; }

	public MsiXMode CurrentMode { get; set; }

	public string CurrentAffinityMask { get; set; }

	public int CurrentPriority { get; set; }

	public bool SupportsMsi { get; set; }

	public bool SupportsMsiX { get; set; }

	public bool SupportsLegacy { get; set; }

	public bool RequiresReboot { get; set; }

	public IReadOnlyList<string> RegistryPaths { get; set; }

	public IReadOnlyDictionary<string, string> RegistryValues { get; set; }

	public int LogicalProcessorCount { get; set; }
}
