using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class VersionModel20
{
	public int Version { get; set; } = 1;


	public string PolicyVersion { get; set; } = "startup-apply-v1";


	public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;


	public bool ExplicitUserOptIn { get; set; }

	public string ProfileName { get; set; }

	public string CpuName { get; set; }

	public int? Family { get; set; }

	public int? Model { get; set; }

	public int? Stepping { get; set; }

	public int? PackageType { get; set; }

	public MatisseMode CodeName { get; set; }

	public Am4V2Mode ProtocolGroup { get; set; }

	public uint? SmuVersion { get; set; }

	public PhysicalCoreCountModel Topology { get; set; }

	public Dictionary<AmdPboControl, int> Controls { get; set; } = new Dictionary<AmdPboControl, int>();


	public Dictionary<string, int> CurveOptimizer { get; set; } = new Dictionary<string, int>();


	public IReadOnlyList<AmdPboControl> QualifiedControls { get; set; } = Array.Empty<AmdPboControl>();

}
