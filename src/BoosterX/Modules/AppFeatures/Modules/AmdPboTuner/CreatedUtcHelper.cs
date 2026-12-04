using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class CreatedUtcHelper
{
	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.Ordinal)
	{
		"Version", "Name", "CreatedUtc", "CpuName", "Family", "Model", "Stepping", "PackageType", "IsX3D", "SmuVersion",
		"CodeName", "ProtocolGroup", "Topology", "Controls", "CurveOptimizer", "BiosDesired", "BiosCurveOptimizer", "CurveShaper", "ValidationScope", "ValidatedUtc",
		"Environment", "Confidence", "Source", "QualifiedControls", "ApplyAtStartupOptIn", "SyntheticEvidence", "OriginalSource", "AutoCoSessionId", "WorkloadSignature", "TunedCoreIndices",
		"CombinedValidated", "FinalValidationEvidence", "AutoCoConfiguration", "AutoCoConfigurationHash", "AutoCoDurationSeconds", "AutoCoConditionsFingerprint", "AutoCoResultState", "AutoCoValidationContractVersion", "AutoCoProbationValidated", "AutoCoValidationSeed",
		"AutoCoRangeFloorCores", "AutoCoInteractionFailures", "AutoCoOriginalPerformanceReferences", "AutoCoBestPerformanceReferences", "AutoCoVerifiedComputationFailureVectors"
	};

	internal static BoosterX.Core.ReasonModel6<VersionModel17> ResolveReasonModel6(string value)
	{
		try
		{
			string value2 = value ?? string.Empty;
			BoosterXOptionKindManager boosterXOptionKindManager = new BoosterXOptionKindManager();
			boosterXOptionKindManager.ApplyBoosterXOptionKind6((BoosterXOptionKind6)2);
			JObject jObject = JObject.Create2(value2, boosterXOptionKindManager);
			AddEntry(jObject, "CurveOptimizer", flag2: true, flag3: false, flag4: true);
			AddEntry(jObject, "Controls", flag2: true, flag3: true, flag4: false);
			AddEntry(jObject, "BiosDesired", flag2: false, flag3: true, flag4: false);
			AddEntry(jObject, "BiosCurveOptimizer", flag2: false, flag3: false, flag4: true);
			AddEntryJObject(jObject);
			ParentModel parentModel = jObject["Version"];
			if (parentModel == null || parentModel.Type != BoosterX.UI.ObjectMode.Integer)
			{
				throw new PathModel3("Explicit integer profile version required");
			}
		}
		catch (BoosterXException3 boosterXException)
		{
			BoosterX.Core.ReasonModel6<VersionModel17> reasonModel = new BoosterX.Core.ReasonModel6<VersionModel17>();
			reasonModel.Status = CurrentMode.Corrupt;
			reasonModel.SetNumber(3);
			reasonModel.Reason = "tuning-profile:InvalidData:" + boosterXException.Message;
			return reasonModel;
		}
		return ReasonModel6Helper.ResolveReasonModel6(value, 3, ResolveVersionModel17, "tuning-profile");
	}

	internal static IReadOnlyList<string> ResolveString(string value)
	{
		try
		{
			return ReasonModel6Helper.ResolveString(JObject.CreateString(value), __set);
		}
		catch (BoosterXException3)
		{
			return Array.Empty<string>();
		}
	}

	private static void AddEntry(JObject jObject, string text, bool flag2, bool flag3, bool flag4)
	{
		ParentModel parentModel = jObject[text];
		if (parentModel != null && parentModel.Type != BoosterX.UI.ObjectMode.Null)
		{
			JObject obj = (parentModel as JObject) ?? throw new PathModel3("Missing or invalid " + text);
			HashSet<AmdPboControl> hashSet = new HashSet<AmdPboControl>();
			{
				foreach (NameModel4 item in obj.GetNameModel4())
				{
					if (item.Value.Type == BoosterX.UI.ObjectMode.Integer)
					{
						if (!flag4 || !string.IsNullOrWhiteSpace(item.Name))
						{
							if (flag3 && (!Enum.TryParse<AmdPboControl>(item.Name, ignoreCase: true, out var result) || !Enum.IsDefined(typeof(AmdPboControl), result) || !hashSet.Add(result)))
							{
								throw new PathModel3("Duplicate or invalid control key in " + text);
							}
							continue;
						}
						throw new PathModel3("Empty key in " + text);
					}
					throw new PathModel3("Missing or invalid " + text);
				}
				return;
			}
		}
		if (flag2)
		{
			throw new PathModel3("Missing or invalid " + text);
		}
	}

	private static void AddEntryJObject(JObject jObject)
	{
		ParentModel parentModel = jObject["QualifiedControls"];
		if (parentModel == null || parentModel.Type == BoosterX.UI.ObjectMode.Null)
		{
			return;
		}
		JArray obj = (parentModel as JArray) ?? throw new PathModel3("Missing or invalid QualifiedControls");
		HashSet<AmdPboControl> hashSet = new HashSet<AmdPboControl>();
		foreach (ParentModel item in obj)
		{
			if (!Enum.TryParse<AmdPboControl>(item.ToString(), ignoreCase: true, out var result) || !Enum.IsDefined(typeof(AmdPboControl), result) || !hashSet.Add(result))
			{
				throw new PathModel3("Duplicate or invalid qualified control");
			}
		}
	}

	private static VersionModel17 ResolveVersionModel17(JObject jObject)
	{
		VersionModel17 versionModel = jObject.Compute3<VersionModel17>() ?? new VersionModel17();
		ParentModel parentModel = jObject["Version"];
		int count = ((parentModel != null && parentModel.Type == BoosterX.UI.ObjectMode.Integer) ? jObject["Version"].Value<int>() : 0);
		bool flag;
		bool flag2;
		return new VersionModel17
		{
			Version = 3,
			Name = versionModel.Name,
			CreatedUtc = versionModel.CreatedUtc,
			CpuName = versionModel.CpuName,
			Family = versionModel.Family,
			Model = versionModel.Model,
			Stepping = versionModel.Stepping,
			PackageType = versionModel.PackageType,
			IsX3D = versionModel.IsX3D,
			SmuVersion = versionModel.SmuVersion,
			CodeName = versionModel.CodeName,
			ProtocolGroup = versionModel.ProtocolGroup,
			Topology = versionModel.Topology,
			Controls = TryResolve(versionModel.Controls, count, out flag),
			BiosDesired = TryResolve(versionModel.BiosDesired, count, out flag2),
			CurveOptimizer = (versionModel.CurveOptimizer ?? new Dictionary<string, int>()),
			BiosCurveOptimizer = (versionModel.BiosCurveOptimizer ?? new Dictionary<string, int>()),
			CurveShaper = versionModel.CurveShaper,
			ValidationScope = versionModel.ValidationScope,
			ValidatedUtc = versionModel.ValidatedUtc,
			Environment = versionModel.Environment,
			Confidence = versionModel.Confidence,
			Source = versionModel.Source,
			QualifiedControls = (versionModel.QualifiedControls ?? Array.Empty<AmdPboControl>()),
			ApplyAtStartupOptIn = versionModel.ApplyAtStartupOptIn,
			SyntheticEvidence = versionModel.SyntheticEvidence,
			OriginalSource = versionModel.OriginalSource,
			AutoCoSessionId = versionModel.AutoCoSessionId,
			WorkloadSignature = versionModel.WorkloadSignature,
			TunedCoreIndices = versionModel.TunedCoreIndices,
			CombinedValidated = versionModel.CombinedValidated,
			FinalValidationEvidence = versionModel.FinalValidationEvidence,
			ExtensionData = ResolveDictionary(versionModel.ExtensionData, flag)
		};
	}

	private static Dictionary<AmdPboControl, int> TryResolve(IReadOnlyDictionary<AmdPboControl, int> map, int count, out bool flag2)
	{
		Dictionary<AmdPboControl, int> dictionary = ((map == null) ? new Dictionary<AmdPboControl, int>() : map.ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair3) => keyValuePair3.Key, (KeyValuePair<AmdPboControl, int> keyValuePair4) => keyValuePair4.Value));
		flag2 = false;
		if (count >= 2 && count < 3 && dictionary.Remove(AmdPboControl.BoostOverride))
		{
			flag2 = true;
		}
		return dictionary;
	}

	private static IDictionary<string, ParentModel> ResolveDictionary(IDictionary<string, ParentModel> map, bool flag)
	{
		Dictionary<string, ParentModel> dictionary = ((map == null) ? new Dictionary<string, ParentModel>(StringComparer.Ordinal) : new Dictionary<string, ParentModel>(map, StringComparer.Ordinal));
		if (flag)
		{
			dictionary["BoostOverrideSchemaMigration"] = ParentModel.Create2("BoostOverrideUnspecifiedBySchemaMigration");
		}
		return dictionary;
	}
}
