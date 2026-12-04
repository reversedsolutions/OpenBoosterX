using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class VersionModel17
{
	[JsonProperty(Required = (DefaultValueResult)2)]
	public int Version { get; set; } = 3;


	public string Name { get; set; }

	public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;


	public string CpuName { get; set; }

	public int? Family { get; set; }

	public int? Model { get; set; }

	public int? Stepping { get; set; }

	public int? PackageType { get; set; }

	public bool IsX3D { get; set; }

	public uint? SmuVersion { get; set; }

	public MatisseMode CodeName { get; set; }

	public Am4V2Mode ProtocolGroup { get; set; }

	public PhysicalCoreCountModel Topology { get; set; }

	public Dictionary<AmdPboControl, int> Controls { get; set; } = new Dictionary<AmdPboControl, int>();


	public Dictionary<AmdPboControl, int> BiosDesired { get; set; } = new Dictionary<AmdPboControl, int>();


	public Dictionary<string, int> CurveOptimizer { get; set; } = new Dictionary<string, int>();


	public Dictionary<string, int> BiosCurveOptimizer { get; set; } = new Dictionary<string, int>();


	public ParentModel CurveShaper { get; set; }

	[JsonExtensionData]
	public IDictionary<string, ParentModel> ExtensionData { get; set; } = new Dictionary<string, ParentModel>(StringComparer.Ordinal);


	public AmdWindowsValidationScope ValidationScope { get; set; }

	public DateTime? ValidatedUtc { get; set; }

	public ValidationEnvironmentModel Environment { get; set; }

	public string Confidence { get; set; }

	public AmdTuningProfileSource Source { get; set; }

	public AmdTuningProfileSource? OriginalSource { get; set; }

	public IReadOnlyList<AmdPboControl> QualifiedControls { get; set; } = Array.Empty<AmdPboControl>();


	public bool ApplyAtStartupOptIn { get; set; }

	public bool SyntheticEvidence { get; set; }

	public Guid? AutoCoSessionId { get; set; }

	public string WorkloadSignature { get; set; }

	public IReadOnlyList<int> TunedCoreIndices { get; set; }

	public bool? CombinedValidated { get; set; }

	public StagesModel FinalValidationEvidence { get; set; }

	internal bool IsValidAmdPboControl(AmdPboControl amdPboControl)
	{
		return false;
	}
}
