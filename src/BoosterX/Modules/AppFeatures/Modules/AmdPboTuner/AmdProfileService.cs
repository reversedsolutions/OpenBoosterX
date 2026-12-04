using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdProfileService
{
	internal static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "autoco-result.json");
	}

	internal static VersionModel17 ResolveVersionModel17(VersionModel17 versionModel17)
	{
		if (versionModel17 != null)
		{
			return JsonConvert.DeserializeObject<VersionModel17>(JsonConvert.SerializeObject2(versionModel17));
		}
		return null;
	}

	internal static VersionModel17 ResolveVersionModel172(VersionModel17 versionModel17, IReadOnlyDictionary<AmdPboControl, int> map)
	{
		if (versionModel17 == null)
		{
			return null;
		}
		VersionModel17 versionModel18 = ResolveVersionModel17(versionModel17);
		Dictionary<AmdPboControl, int> dictionary = ((map == null) ? new Dictionary<AmdPboControl, int>(versionModel18.Controls ?? new Dictionary<AmdPboControl, int>()) : map.ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair5) => keyValuePair5.Key, (KeyValuePair<AmdPboControl, int> keyValuePair6) => keyValuePair6.Value));
		if (!AmdProfileValidator.IsValidReadOnlyDictionary(dictionary, versionModel18.CodeName))
		{
			throw new ArgumentOutOfRangeException("desiredControls", "The profile contains an unsupported or out-of-range desired control value.");
		}
		if (IsValidReadOnlyDictionary(versionModel18.Controls, dictionary))
		{
			return versionModel18;
		}
		JObject jObject = JObject.Create3(versionModel18);
		jObject["Controls"] = JObject.Create3(dictionary);
		return ResolveVersionModel175(jObject.Compute3<VersionModel17>());
	}

	internal static VersionModel17 ResolveVersionModel173(VersionModel17 versionModel17, IReadOnlyDictionary<string, int> map)
	{
		if (versionModel17 == null)
		{
			return null;
		}
		VersionModel17 versionModel18 = ResolveVersionModel17(versionModel17);
		Dictionary<string, int> dictionary = ((map == null) ? new Dictionary<string, int>(versionModel18.CurveOptimizer ?? new Dictionary<string, int>(), StringComparer.Ordinal) : map.ToDictionary((KeyValuePair<string, int> keyValuePair7) => keyValuePair7.Key, (KeyValuePair<string, int> keyValuePair8) => keyValuePair8.Value, StringComparer.Ordinal));
		if (dictionary.Keys.Any(string.IsNullOrWhiteSpace))
		{
			throw new ArgumentException("The profile contains an empty Curve Optimizer key.", "desiredCurveOptimizer");
		}
		if (IsValidReadOnlyDictionary(versionModel18.CurveOptimizer, dictionary))
		{
			return versionModel18;
		}
		JObject jObject = JObject.Create3(versionModel18);
		jObject["CurveOptimizer"] = JObject.Create3(dictionary);
		return ResolveVersionModel175(jObject.Compute3<VersionModel17>());
	}

	internal static VersionModel17 ResolveVersionModel174(VersionModel17 versionModel17)
	{
		if (versionModel17 == null)
		{
			return null;
		}
		VersionModel17 versionModel18 = ResolveVersionModel17(versionModel17);
		Dictionary<AmdPboControl, int> dictionary = new Dictionary<AmdPboControl, int>(versionModel18.Controls ?? new Dictionary<AmdPboControl, int>());
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(versionModel18.CurveOptimizer ?? new Dictionary<string, int>(), StringComparer.Ordinal);
		if (!AmdProfileValidator.IsValidReadOnlyDictionary(dictionary, versionModel18.CodeName))
		{
			throw new ArgumentOutOfRangeException("profile", "The profile contains an unsupported or out-of-range desired control value.");
		}
		if (dictionary2.Keys.Any(string.IsNullOrWhiteSpace))
		{
			throw new ArgumentException("The profile contains an empty Curve Optimizer key.", "profile");
		}
		if (IsValidReadOnlyDictionary(versionModel18.BiosDesired, dictionary) && IsValidReadOnlyDictionary(versionModel18.BiosCurveOptimizer, dictionary2))
		{
			return versionModel18;
		}
		JObject jObject = JObject.Create3(versionModel18);
		jObject["BiosDesired"] = JObject.Create3(dictionary);
		jObject["BiosCurveOptimizer"] = JObject.Create3(dictionary2);
		return jObject.Compute3<VersionModel17>();
	}

	internal static VersionModel17 ResolveVersionModel175(VersionModel17 versionModel17)
	{
		if (versionModel17 == null)
		{
			return null;
		}
		JObject jObject = JObject.Create3(ResolveVersionModel17(versionModel17));
		jObject["ValidationScope"] = ParentModel.Create2(AmdWindowsValidationScope.NeedsValidation);
		jObject["ValidatedUtc"] = HasValuesModel.GetInstance();
		jObject["CombinedValidated"] = HasValuesModel.GetInstance();
		return jObject.Compute3<VersionModel17>();
	}

	internal static VersionModel17 ResolveVersionModel176(VersionModel17 versionModel17, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2)
	{
		if (versionModel17 != null && AmdProfileValidator.Check(versionModel17, cpuNameModel, input2).GetFlag() && !versionModel17.SyntheticEvidence)
		{
			IReadOnlyList<CSummitCPUModeManager> list = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, input2, null);
			List<AmdPboControl> list2 = versionModel17.Controls.Keys.ToList();
			if (versionModel17.CurveOptimizer.Count > 0)
			{
				list2.Add(versionModel17.CurveOptimizer.ContainsKey("all") ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore);
			}
			if (list2.Count != 0 && !list2.Any(delegate(AmdPboControl amdPboControl10)
			{
				CSummitCPUModeManager cSummitCPUModeManager = list.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode2) => cSummitCPUMode2.GetAmdPboControl() == amdPboControl10);
				return cSummitCPUModeManager == null || !cSummitCPUModeManager.GetFlag6();
			}))
			{
				JObject jObject = JObject.Create3(ResolveVersionModel17(versionModel17));
				jObject["Source"] = ParentModel.Create2(AmdTuningProfileSource.Manual);
				jObject["ApplyAtStartupOptIn"] = true;
				jObject["QualifiedControls"] = ParentModel.Create2(list2);
				return jObject.Compute3<VersionModel17>();
			}
			return null;
		}
		return null;
	}

	private static bool IsValidReadOnlyDictionary<TKey>(IReadOnlyDictionary<TKey, int> map, IReadOnlyDictionary<TKey, int> map2)
	{
		if (map == map2)
		{
			return true;
		}
		if (map != null && map2 != null && map.Count == map2.Count)
		{
			foreach (KeyValuePair<TKey, int> item in map)
			{
				if (!map2.TryGetValue(item.Key, out var value) || value != item.Value)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	internal static void RunAction(string value, string text, string text2, VersionModel17 versionModel17, Exception exception)
	{
		string value2 = "[AmdProfile] operation=" + value + "; path=" + text + "; result=" + text2 + "; " + $"session={versionModel17?.AutoCoSessionId}; profile={versionModel17?.Name}; source={versionModel17?.Source}; " + $"vector={JsonConvert.SerializeObject2(versionModel17?.CurveOptimizer)}; validation_scope={versionModel17?.ValidationScope}; tuning_writes=0";
		if (exception == null)
		{
			AppLogger.Info(value2);
		}
		else
		{
			AppLogger.WarnString(value2, exception);
		}
	}

	internal void RunActionString(string value, VersionModel17 versionModel17)
	{
		if (versionModel17 == null)
		{
			throw new ArgumentNullException("profile");
		}
		if (versionModel17.Version != 3)
		{
			throw new BoosterXException2(value, CurrentMode.SchemaUnknown, "RefusingToSaveNonCurrentProfileSchema");
		}
		if (AmdProfileValidator.IsValidReadOnlyDictionary(versionModel17.Controls, versionModel17.CodeName) && AmdProfileValidator.IsValidReadOnlyDictionary(versionModel17.BiosDesired, versionModel17.CodeName) && AmdProfileValidator.IsValidVersionModel17(versionModel17))
		{
			try
			{
				AmdJournalHelper.DeletePath(value, JsonConvert.FormatText13(versionModel17, (JsonSerializerResult3)1), null);
				RunAction("Save", value, "Saved", versionModel17, null);
				return;
			}
			catch (Exception exception)
			{
				RunAction("Save", value, "Failed", versionModel17, exception);
				throw;
			}
		}
		throw new BoosterXException2(value, CurrentMode.Corrupt, "RefusingToSaveInvalidProfileValues");
	}

	internal void RunAction2(string value, VersionModel17 versionModel17)
	{
		RunActionString(value, versionModel17);
	}

	internal VersionModel17 ResolveVersionModel17String(string value)
	{
		BoosterX.Core.ReasonModel6<VersionModel17> reasonModel = ReadFile(value);
		if (!reasonModel.Validate())
		{
			throw new BoosterXException2(value, reasonModel.Status, reasonModel.Reason);
		}
		return reasonModel.Value;
	}

	internal BoosterX.Core.ReasonModel6<VersionModel17> ReadFile(string value)
	{
		string value2;
		try
		{
			value2 = File.ReadAllText(value);
		}
		catch (IOException ex)
		{
			BoosterX.Core.ReasonModel6<VersionModel17> reasonModel = new BoosterX.Core.ReasonModel6<VersionModel17>();
			reasonModel.Status = CurrentMode.Corrupt;
			reasonModel.SetNumber(3);
			reasonModel.Reason = "ProfileReadFailed:" + ex.GetType().Name;
			return reasonModel;
		}
		return CreatedUtcHelper.ResolveReasonModel6(value2);
	}

	internal VersionModelManager ReadFileString(string value, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2)
	{
		string value2;
		try
		{
			value2 = File.ReadAllText(value);
		}
		catch (IOException ex)
		{
			VersionModelManager versionModelManager = new VersionModelManager();
			versionModelManager.SetFlag(enabled: false);
			versionModelManager.SetCurrentMode(CurrentMode.Corrupt);
			versionModelManager.SetString(new BoosterX.Core.SingleItemReadOnlyList<string>("ProfileReadFailed:" + ex.GetType().Name));
			return versionModelManager;
		}
		return EmptyProfileHelper.ResolveVersionModelManager(value2, cpuNameModel, input2);
	}
}
