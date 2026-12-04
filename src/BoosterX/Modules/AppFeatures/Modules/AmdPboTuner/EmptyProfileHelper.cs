using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class EmptyProfileHelper
{
	internal static VersionModelManager ResolveVersionModelManager(string value, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2)
	{
		BoosterX.Core.ReasonModel6<VersionModel17> reasonModel = CreatedUtcHelper.ResolveReasonModel6(value);
		if (!reasonModel.Validate())
		{
			return ResolveVersionModelManagerCurrentMode(reasonModel.Status, reasonModel.Reason);
		}
		IReadOnlyList<string> readOnlyList = CreatedUtcHelper.ResolveString(value);
		if (readOnlyList.Count > 0)
		{
			return ResolveVersionModelManagerCurrentMode(reasonModel.Status, "DataOnlyShapeViolation:" + string.Join(",", readOnlyList));
		}
		VersionModel17 value2 = reasonModel.Value;
		if (value2 == null)
		{
			return ResolveVersionModelManagerCurrentMode(reasonModel.Status, "EmptyProfile");
		}
		ReasonModel16 reasonModel2 = AmdProfileValidator.Check(value2, cpuNameModel, input2);
		if (!reasonModel2.GetFlag())
		{
			return ResolveVersionModelManagerCurrentMode(reasonModel.Status, reasonModel2.Reason ?? "AmdPboProductProfileValueInvalid");
		}
		IReadOnlyList<CSummitCPUModeManager> source = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input2, null);
		HashSet<AmdPboControl> _set = source.Where((CSummitCPUModeManager cSummitCPUMode3) => cSummitCPUMode3.GetFlag6()).Select((CSummitCPUModeManager cSummitCPUMode4) => cSummitCPUMode4.GetAmdPboControl()).ToHashSet();
		IReadOnlyList<AmdPboControl> source2 = value2.QualifiedControls ?? Array.Empty<AmdPboControl>();
		AmdPboControl[] array = source2.Where((AmdPboControl amdPboControl9) => !_set.Contains(amdPboControl9)).ToArray();
		if (array.Length != 0)
		{
			return ResolveVersionModelManagerCurrentMode(reasonModel.Status, "AmdPboProductProfileUnqualifiedControl:" + string.Join(",", array.Select((AmdPboControl amdPboControl5) => amdPboControl5.ToString())));
		}
		List<string> list = new List<string>();
		if (value2.SyntheticEvidence)
		{
			list.Add("SyntheticEvidenceHasNoAuthority");
		}
		if (value2.ApplyAtStartupOptIn)
		{
			list.Add("ImportedStartupOptInRequiresExplicitQualification");
		}
		if (reasonModel.Status == CurrentMode.Migrated)
		{
			list.Add("LegacySchemaMigratedInMemory");
		}
		VersionModelManager versionModelManager = new VersionModelManager();
		versionModelManager.SetFlag(enabled: true);
		versionModelManager.SetCurrentMode(reasonModel.Status);
		versionModelManager.SetString(list);
		versionModelManager.SetVersionModel17(new VersionModel17
		{
			Version = 3,
			Name = value2.Name,
			CreatedUtc = value2.CreatedUtc,
			CpuName = value2.CpuName,
			Family = value2.Family,
			Model = value2.Model,
			Stepping = value2.Stepping,
			PackageType = value2.PackageType,
			IsX3D = value2.IsX3D,
			SmuVersion = value2.SmuVersion,
			CodeName = value2.CodeName,
			ProtocolGroup = value2.ProtocolGroup,
			Topology = value2.Topology,
			Controls = (value2.Controls ?? new Dictionary<AmdPboControl, int>()),
			BiosDesired = (value2.BiosDesired ?? new Dictionary<AmdPboControl, int>()),
			CurveOptimizer = (value2.CurveOptimizer ?? new Dictionary<string, int>()),
			BiosCurveOptimizer = (value2.BiosCurveOptimizer ?? new Dictionary<string, int>()),
			CurveShaper = value2.CurveShaper,
			ValidationScope = value2.ValidationScope,
			ValidatedUtc = value2.ValidatedUtc,
			Environment = value2.Environment,
			Confidence = value2.Confidence,
			Source = AmdTuningProfileSource.Imported,
			OriginalSource = (value2.OriginalSource ?? value2.Source),
			AutoCoSessionId = value2.AutoCoSessionId,
			WorkloadSignature = value2.WorkloadSignature,
			TunedCoreIndices = value2.TunedCoreIndices,
			CombinedValidated = value2.CombinedValidated,
			FinalValidationEvidence = value2.FinalValidationEvidence,
			QualifiedControls = source2.Where(_set.Contains).ToArray(),
			ApplyAtStartupOptIn = value2.ApplyAtStartupOptIn,
			SyntheticEvidence = value2.SyntheticEvidence,
			ExtensionData = ResolveDictionary(value2.ExtensionData)
		});
		return versionModelManager;
	}

	private static IDictionary<string, ParentModel> ResolveDictionary(IDictionary<string, ParentModel> map)
	{
		if (map != null && map.Count != 0)
		{
			return map.ToDictionary((KeyValuePair<string, ParentModel> keyValuePair6) => keyValuePair6.Key, (KeyValuePair<string, ParentModel> keyValuePair7) => keyValuePair7.Value?.GetParentModel5(), StringComparer.Ordinal);
		}
		return new Dictionary<string, ParentModel>(StringComparer.Ordinal);
	}

	private static VersionModelManager ResolveVersionModelManagerCurrentMode(CurrentMode currentMode, string text)
	{
		VersionModelManager versionModelManager = new VersionModelManager();
		versionModelManager.SetFlag(enabled: false);
		versionModelManager.SetCurrentMode(currentMode);
		versionModelManager.SetString(new BoosterX.Core.SingleItemReadOnlyList<string>(text ?? "AmdPboProductProfileValueInvalid"));
		return versionModelManager;
	}
}
