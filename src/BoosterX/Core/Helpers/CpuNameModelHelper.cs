using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Core;

internal static class CpuNameModelHelper
{
	internal static string FormatText(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		return $"{CpuNameModelHelper2.FormatText(cpuNameModel)}:{cpuNameModel?.GetNullable3()}:{cpuNameModel?.GetUInt32Manager()?.GetNullable6()}";
	}

	internal static string FormatTextNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input)
	{
		object obj;
		if (input != null)
		{
			obj = input.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_001b;
			}
		}
		obj = Array.Empty<NormalizedCoreIndexModel>();
		goto IL_001b;
		IL_001b:
		return string.Join(";", ((IEnumerable<NormalizedCoreIndexModel>)obj).OrderBy((NormalizedCoreIndexModel normalizedCore11) => normalizedCore11.NormalizedCoreIndex).Select((NormalizedCoreIndexModel normalizedCore12) => $"{normalizedCore12.NormalizedCoreIndex}:{normalizedCore12.CcdIndex}:{normalizedCore12.CoreIndexWithinCcd}:{normalizedCore12.SmuCoreSelector}:" + string.Join(",", normalizedCore12.LogicalProcessors.Select((GroupModel groupModel13) => groupModel13.Label))));
	}

	internal static string FormatTextCpuIdentityModel(CpuIdentityModel cpuIdentityModel, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input2, string text3, DateTime timestamp)
	{
		if (cpuIdentityModel != null && cpuIdentityModel.Failure == null)
		{
			if (AmdPboRecoveryHelper.Matches(text3) && !(cpuIdentityModel.BootIdentity != text3) && !(cpuIdentityModel.CpuIdentity != FormatText(cpuNameModel)) && !(cpuIdentityModel.TopologyIdentity != FormatTextNormalizedCoreIndexModelManager(input2)))
			{
				if (!(cpuIdentityModel.StartedUtc == default(DateTime)) && !(cpuIdentityModel.CompletedUtc < cpuIdentityModel.StartedUtc) && !(cpuIdentityModel.CompletedUtc > timestamp) && !(timestamp - cpuIdentityModel.StartedUtc > TimeSpan.FromSeconds(2.0)))
				{
					if (cpuIdentityModel.Cores.Count == input2.GetReadOnlyList().Count && cpuIdentityModel.Cores.Select((PhysicalCoreIndexModel physicalCoreIn14) => physicalCoreIn14.PhysicalCoreIndex).Distinct().Count() == cpuIdentityModel.Cores.Count)
					{
						foreach (NormalizedCoreIndexModel normalizedCoreIndexModel in input2.GetReadOnlyList())
						{
							PhysicalCoreIndexModel physicalCoreIndexModel = cpuIdentityModel.Cores.SingleOrDefault((PhysicalCoreIndexModel physicalCoreIn6) => physicalCoreIn6.PhysicalCoreIndex == normalizedCoreIndexModel.NormalizedCoreIndex);
							if (AmdCoD5ReadOnlyService.TryGetValueCSummitCPUMode(cpuNameModel.GetCSummitCPUMode2(), normalizedCoreIndexModel, out var count, out var _) && physicalCoreIndexModel != null && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.FamilyContractsHelper.CreateBoolean(cpuNameModel.GetCSummitCPUMode2(), PptMode.CurveOptimizerReadback, out var pptModeManager) && physicalCoreIndexModel.Opcode == pptModeManager.GetNullable2() && physicalCoreIndexModel.CcdHardwareId == normalizedCoreIndexModel.CcdIndex && physicalCoreIndexModel.CoreWithinCcd == normalizedCoreIndexModel.CoreIndexWithinCcd && physicalCoreIndexModel.LocalCoreSelector == normalizedCoreIndexModel.SmuCoreSelector && physicalCoreIndexModel.RequestedSelector == count)
							{
								RyzenSmuCommandStatus? transportStatus = physicalCoreIndexModel.TransportStatus;
								if (((transportStatus.GetValueOrDefault() == RyzenSmuCommandStatus.Success) & transportStatus.HasValue) && physicalCoreIndexModel.SkipReason == null && physicalCoreIndexModel.SignedInt16Interpretation.HasValue && physicalCoreIndexModel.ResponseArgument0.HasValue && physicalCoreIndexModel.RawOutputArguments.Count != 0 && physicalCoreIndexModel.RawOutputArguments[0] == physicalCoreIndexModel.ResponseArgument0 && (short)physicalCoreIndexModel.ResponseArgument0.Value == physicalCoreIndexModel.SignedInt16Interpretation && !(physicalCoreIndexModel.TimestampUtc < cpuIdentityModel.StartedUtc) && !(physicalCoreIndexModel.TimestampUtc > cpuIdentityModel.CompletedUtc))
								{
									continue;
								}
							}
							return "D5PartialOrInvalidRead";
						}
						return null;
					}
					return "D5PartialVector";
				}
				return "D5Stale";
			}
			return "D5IdentityMismatch";
		}
		object obj;
		if (cpuIdentityModel != null)
		{
			obj = cpuIdentityModel.Failure;
			if (obj != null)
			{
				goto IL_03d2;
			}
		}
		obj = "D5Unavailable";
		goto IL_03d2;
		IL_03d2:
		return (string)obj;
	}

	internal static Dictionary<string, int> ResolveDictionary(CpuIdentityModel cpuIdentityModel)
	{
		return ((IEnumerable<PhysicalCoreIndexModel>)cpuIdentityModel.Cores).ToDictionary((Func<PhysicalCoreIndexModel, string>)((PhysicalCoreIndexModel physicalCoreIn15) => $"{physicalCoreIn15.CcdHardwareId}:{physicalCoreIn15.CoreWithinCcd}"), (Func<PhysicalCoreIndexModel, int>)((PhysicalCoreIndexModel physicalCoreIn16) => physicalCoreIn16.SignedInt16Interpretation.Value));
	}

	internal static bool IsValidCpuIdentityModel(CpuIdentityModel cpuIdentityModel, CpuIdentityModel cpuIdentityModel2)
	{
		if (cpuIdentityModel?.Cores.Count == cpuIdentityModel2?.Cores.Count && cpuIdentityModel != null && cpuIdentityModel2 != null)
		{
			return cpuIdentityModel.Cores.All((PhysicalCoreIndexModel physicalCoreIn18) => cpuIdentityModel2.Cores.Any((PhysicalCoreIndexModel physicalCoreIn2) => physicalCoreIn2.PhysicalCoreIndex == physicalCoreIn18.PhysicalCoreIndex && physicalCoreIn2.RequestedSelector == physicalCoreIn18.RequestedSelector && physicalCoreIn2.ResponseArgument0 == physicalCoreIn18.ResponseArgument0));
		}
		return false;
	}

	internal static MatchedMode ResolveMatchedMode(CpuIdentityModel cpuIdentityModel, CpuIdentityModel cpuIdentityModel2, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input3, string text4, int count5, int count6, DateTime timestamp)
	{
		if (FormatTextCpuIdentityModel(cpuIdentityModel, cpuNameModel, input3, text4, cpuIdentityModel?.CompletedUtc ?? default(DateTime)) == null && FormatTextCpuIdentityModel(cpuIdentityModel2, cpuNameModel, input3, text4, DateTime.UtcNow) == null && !(cpuIdentityModel.CompletedUtc > timestamp) && !(cpuIdentityModel2.StartedUtc < timestamp))
		{
			PhysicalCoreIndexModel physicalCoreIndexModel2 = cpuIdentityModel.Cores.SingleOrDefault((PhysicalCoreIndexModel physicalCoreIn8) => physicalCoreIn8.PhysicalCoreIndex == count5);
			if (physicalCoreIndexModel2 == null)
			{
				return MatchedMode.Incomplete;
			}
			foreach (PhysicalCoreIndexModel physicalCoreIndexModel in cpuIdentityModel.Cores)
			{
				PhysicalCoreIndexModel physicalCoreIndexModel3 = cpuIdentityModel2.Cores.Single((PhysicalCoreIndexModel physicalCoreIn4) => physicalCoreIn4.PhysicalCoreIndex == physicalCoreIndexModel.PhysicalCoreIndex);
				int num = ((physicalCoreIndexModel.PhysicalCoreIndex == count5) ? count6 : physicalCoreIndexModel.SignedInt16Interpretation.Value);
				if (physicalCoreIndexModel3.SignedInt16Interpretation != num)
				{
					return MatchedMode.Mismatch;
				}
			}
			if (physicalCoreIndexModel2.SignedInt16Interpretation != count6)
			{
				return MatchedMode.Matched;
			}
			return MatchedMode.NoChangeDemonstrated;
		}
		return MatchedMode.Incomplete;
	}
}
