using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdProfileValidator
{
	internal static ReasonModel16 Check(VersionModel17 versionModel17, CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2)
	{
		if (versionModel17 != null && cpuNameModel != null)
		{
			if (versionModel17.Version != 3)
			{
				return CreateReasonModel16("AmdPboProductProfileVersionMismatch");
			}
			if (versionModel17.Family == cpuNameModel.GetNullable() && versionModel17.Model == cpuNameModel.GetNullable2() && versionModel17.Stepping == cpuNameModel.GetNullable3() && versionModel17.PackageType == cpuNameModel.GetNullable4() && versionModel17.ProtocolGroup == cpuNameModel.GetAm4V2Mode() && versionModel17.CodeName == cpuNameModel.GetMatisseMode() && versionModel17.IsX3D == cpuNameModel.GetFlag5() && versionModel17.SmuVersion == cpuNameModel.GetUInt32Manager()?.GetNullable6() && string.Equals(versionModel17.CpuName, cpuNameModel.CpuName, StringComparison.OrdinalIgnoreCase))
			{
				PhysicalCoreCountModel physicalCoreCountModel = PhysicalCoreCountModel.Create(input2);
				if (versionModel17.Topology != null && versionModel17.Topology.PhysicalCoreCount == physicalCoreCountModel.PhysicalCoreCount && versionModel17.Topology.LogicalProcessorCount == physicalCoreCountModel.LogicalProcessorCount && string.Equals(versionModel17.Topology.SelectorMap, physicalCoreCountModel.SelectorMap, StringComparison.Ordinal))
				{
					if (versionModel17.Controls != null && versionModel17.BiosDesired != null && versionModel17.CurveOptimizer != null && versionModel17.BiosCurveOptimizer != null && Enum.IsDefined(typeof(AmdWindowsValidationScope), versionModel17.ValidationScope) && Enum.IsDefined(typeof(AmdTuningProfileSource), versionModel17.Source) && (versionModel17.QualifiedControls == null || versionModel17.QualifiedControls.Distinct().Count() == versionModel17.QualifiedControls.Count) && (versionModel17.TunedCoreIndices == null || (versionModel17.TunedCoreIndices.Distinct().Count() == versionModel17.TunedCoreIndices.Count && !versionModel17.TunedCoreIndices.Any((int value10) => !input2.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.NormalizedCoreIndex == value10)))))
					{
						if (IsValidReadOnlyDictionary2(versionModel17.Controls, versionModel17.CodeName) && IsValidReadOnlyDictionary2(versionModel17.BiosDesired, versionModel17.CodeName) && !versionModel17.Controls.Any((KeyValuePair<AmdPboControl, int> keyValuePair11) => !BoosterX.Core.CpuNameModelHelper2.CreateBoolean(cpuNameModel, keyValuePair11.Key, keyValuePair11.Value, cpuNameModel.GetReasonModel14()?.GetNullable8() ?? (cpuNameModel.GetUInt32Manager()?.GetNullable13()).GetValueOrDefault())))
						{
							if (versionModel17.QualifiedControls != null && versionModel17.QualifiedControls.Any((AmdPboControl amdPboControl7) => !Enum.IsDefined(typeof(AmdPboControl), amdPboControl7)))
							{
								return CreateReasonModel16("AmdPboProductProfileValueInvalid");
							}
							if (versionModel17.CurveOptimizer.Count > 0 || versionModel17.BiosCurveOptimizer.Count > 0)
							{
								Zen3Mode zen3Mode;
								try
								{
									zen3Mode = AmdSingleCoreQualificationHelper.ResolveZen3Mode(cpuNameModel.GetNullable5());
								}
								catch (InvalidOperationException)
								{
									return CreateReasonModel16("AmdPboProductProfileValueInvalid");
								}
								Zen3ModeManager zen3ModeManager = CcdIndexHelper.ResolveZen3ModeManager(zen3Mode);
								HashSet<string> set = input2.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore8) => $"{normalizedCore8.CcdIndex}:{normalizedCore8.CoreIndexWithinCcd}").ToHashSet(StringComparer.Ordinal);
								MinimumModel2 range = AmdPboProductBlockBusyHelper.ResolveControlModel2CpuNameModel(cpuNameModel, AmdPboControl.CurveOptimizerPerCore, null, null, flag4: false, null).Range;
								if (range == null || !IsValidReadOnlyDictionary3(versionModel17.CurveOptimizer, zen3ModeManager, set, range) || !IsValidReadOnlyDictionary3(versionModel17.BiosCurveOptimizer, zen3ModeManager, set, range))
								{
									return CreateReasonModel16("AmdPboProductProfileValueInvalid");
								}
							}
							ReasonModel16 reasonModel = new ReasonModel16();
							reasonModel.SetFlag(enabled: true);
							return reasonModel;
						}
						return CreateReasonModel16("AmdPboProductProfileValueInvalid");
					}
					return CreateReasonModel16("AmdPboProductProfileValueInvalid");
				}
				return CreateReasonModel16("AmdPboProductProfileTopologyMismatch");
			}
			return CreateReasonModel16("AmdPboProductProfileCpuMismatch");
		}
		return CreateReasonModel16("AmdPboProductProfileMissing");
	}

	internal static bool IsValidReadOnlyDictionary(IReadOnlyDictionary<AmdPboControl, int> map, MatisseMode? matisseMode)
	{
		return IsValidReadOnlyDictionary2(map, matisseMode);
	}

	private static bool IsValidReadOnlyDictionary2(IReadOnlyDictionary<AmdPboControl, int> map, MatisseMode? matisseMode)
	{
		if (map == null)
		{
			return false;
		}
		foreach (KeyValuePair<AmdPboControl, int> item in map)
		{
			if (Enum.IsDefined(typeof(AmdPboControl), item.Key))
			{
				AmdPboControl key = item.Key;
				UInt32Entry uInt32Entry;
				if ((uint)key <= 2u)
				{
					if (item.Value <= 0 || item.Value * 1000L > 4294967295L)
					{
						return false;
					}
				}
				else if (BoosterX.Core.CpuNameModelHelper2.TryGetValue(item.Key, out uInt32Entry) && (item.Value < uInt32Entry.GetUInt32() || item.Value > uInt32Entry.GetUInt322()))
				{
					return false;
				}
				if (item.Key == AmdPboControl.Scalar && matisseMode.HasValue && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValue2(matisseMode.Value, AmdPboControl.Scalar, out var minimumModel) && (item.Value < 0 || !minimumModel.IsValidUInt32((uint)item.Value)))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private static bool IsValidReadOnlyDictionary3(IReadOnlyDictionary<string, int> map, Zen3ModeManager zen3ModeManager, ISet<string> set, MinimumModel2 minimumModel2)
	{
		if (!ContainsItem(map))
		{
			return false;
		}
		if (zen3ModeManager != null)
		{
			return map.All(delegate(KeyValuePair<string, int> keyValuePair2)
			{
				MinimumModel2 minimumModel3 = minimumModel2;
				bool num;
				if (minimumModel3 == null)
				{
					if (keyValuePair2.Value < zen3ModeManager.GetNumber())
					{
						goto IL_007a;
					}
					num = keyValuePair2.Value <= zen3ModeManager.GetNumber2();
				}
				else
				{
					num = minimumModel3.ContainsItem(keyValuePair2.Value);
				}
				if (num)
				{
					if (set != null && !(keyValuePair2.Key == "all"))
					{
						return set.Contains(keyValuePair2.Key);
					}
					return true;
				}
				goto IL_007a;
				IL_007a:
				return false;
			});
		}
		return false;
	}

	internal static bool IsValidVersionModel17(VersionModel17 versionModel17)
	{
		if (versionModel17?.CurveOptimizer != null && versionModel17.BiosCurveOptimizer != null && ContainsItem(versionModel17.CurveOptimizer) && ContainsItem(versionModel17.BiosCurveOptimizer))
		{
			if (versionModel17.CurveOptimizer.Count == 0 && versionModel17.BiosCurveOptimizer.Count == 0)
			{
				return true;
			}
			if (!TryGetValue(versionModel17, out var zen3ModeManager))
			{
				return false;
			}
			MinimumModel2 minimumModel = null;
			if (FamilyContractsHelper.CreateBoolean(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(versionModel17.CodeName), PptMode.CurveOptimizerPerCore, out var pptModeManager))
			{
				SourceModel5 sourceModel = pptModeManager.GetSourceModel5();
				if (sourceModel != null && sourceModel.Source == DeclaredMode.AodDescriptor)
				{
					minimumModel = new MinimumModel2
					{
						Minimum = -32768L,
						Maximum = 32767L,
						Step = 1L
					};
				}
			}
			if (zen3ModeManager != null)
			{
				if (IsValidReadOnlyDictionary3(versionModel17.CurveOptimizer, zen3ModeManager, null, minimumModel))
				{
					return IsValidReadOnlyDictionary3(versionModel17.BiosCurveOptimizer, zen3ModeManager, null, minimumModel);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool TryGetValue(VersionModel17 versionModel17, out Zen3ModeManager zen3ModeManager)
	{
		zen3ModeManager = null;
		if (versionModel17 == null)
		{
			return false;
		}
		Am4V2Mode am4V2Mode = CSummitCPUModeManager4Helper.ResolveAm4V2Mode(versionModel17.CodeName);
		if (versionModel17.CodeName != 0 && am4V2Mode != 0 && versionModel17.ProtocolGroup != am4V2Mode)
		{
			return false;
		}
		CSummitCPUModeManager4 cSummitCPUModeManager = CSummitCPUModeManager4Helper.ResolveCSummitCPUModeManager4(versionModel17.Family, versionModel17.Model, versionModel17.PackageType, versionModel17.CpuName);
		if (cSummitCPUModeManager == null)
		{
			return true;
		}
		if (cSummitCPUModeManager.GetMatisseMode() == versionModel17.CodeName && cSummitCPUModeManager.GetAm4V2Mode() == versionModel17.ProtocolGroup)
		{
			try
			{
				zen3ModeManager = CcdIndexHelper.ResolveZen3ModeManager(AmdSingleCoreQualificationHelper.ResolveZen3Mode(cSummitCPUModeManager.GetNumber()));
				return true;
			}
			catch (InvalidOperationException)
			{
				return false;
			}
		}
		return false;
	}

	private static bool ContainsItem(IReadOnlyDictionary<string, int> map)
	{
		if (map == null)
		{
			return false;
		}
		if (map.ContainsKey("all"))
		{
			return map.Count == 1;
		}
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>();
		foreach (KeyValuePair<string, int> item in map)
		{
			if (!TryGetValueString(item.Key, out var count, out var count2) || !hashSet.Add((count, count2)))
			{
				return false;
			}
		}
		return true;
	}

	private static bool TryGetValueString(string value, out int count, out int count2)
	{
		count = 0;
		count2 = 0;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		int num = value.IndexOf(':');
		if (num > 0 && num != value.Length - 1 && num == value.LastIndexOf(':'))
		{
			string text = value.Substring(0, num);
			string text2 = value.Substring(num + 1);
			if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out count) && int.TryParse(text2, NumberStyles.None, CultureInfo.InvariantCulture, out count2) && count >= 0 && count2 >= 0)
			{
				if (string.Equals(text, count.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal))
				{
					return string.Equals(text2, count2.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static ReasonModel16 CreateReasonModel16(string value)
	{
		return new ReasonModel16
		{
			Reason = value
		};
	}
}
