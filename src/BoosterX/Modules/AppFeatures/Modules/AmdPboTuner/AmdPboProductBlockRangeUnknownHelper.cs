using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboProductBlockRangeUnknownHelper
{
	internal static bool IsValidCpuNameModel(CpuNameModel cpuNameModel)
	{
		return ResolveReasonModel14(cpuNameModel)?.Validate() ?? false;
	}

	internal static ReasonModel14 ResolveReasonModel14(CpuNameModel cpuNameModel)
	{
		ReasonModel14 reasonModel = cpuNameModel?.GetReasonModel14();
		if (reasonModel != null && reasonModel.Status != 0)
		{
			return reasonModel;
		}
		return AmdCompatibilityService.ResolveReasonModel14(cpuNameModel);
	}

	internal static IReadOnlyList<CSummitCPUModeManager> ResolveCSummitCPUModeManager(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, ReasonModel14 reasonModel14)
	{
		if (reasonModel14 == null)
		{
			reasonModel14 = ResolveReasonModel14(cpuNameModel);
		}
		object obj;
		if (cpuNameModel != null)
		{
			obj = cpuNameModel.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_0020;
			}
		}
		obj = Array.Empty<StateModel7>();
		goto IL_0020;
		IL_0020:
		Dictionary<AmdPboControl, StateModel7> dictionary = ((IEnumerable<StateModel7>)obj).ToDictionary((StateModel7 stateModel73) => stateModel73.GetAmdPboControl());
		AmdCpuCodenameHelper.NameItem nameItem = AmdCpuCodenameHelper.ResolveNameItem(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, cpuNameModel?.GetNullable4());
		bool flag = AmdTopologyHelper.ResolveNoActiveCoreInCcdService(input1).GetFlag() && input1.GetReadOnlyList().Count > 0 && input1.GetReadOnlyList().All((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.CcdIndex.HasValue && normalizedCore4.CoreIndexWithinCcd.HasValue && normalizedCore4.SmuCoreSelector.HasValue && normalizedCore4.SelectorEvidence != FullCcdContiguousMode.None);
		bool flag2;
		switch (cpuNameModel?.GetCSummitCPUMode2())
		{
		case CSummitCPUMode.CVermeerCPU:
		case CSummitCPUMode.CStormPeakCPU:
			flag2 = true;
			break;
		default:
			flag2 = false;
			break;
		}
		if (flag2)
		{
			flag &= input1?.GetReadOnlyList().All((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.SelectorEvidence == FullCcdContiguousMode.ApicAndSmuFuse) ?? false;
		}
		string text;
		bool flag3 = AmdCpuCodenameHelper.TryGetValue(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, cpuNameModel?.GetNullable4(), reasonModel14, out text);
		bool flag4 = AmdCpuCodenameHelper.IsValidNameItem(nameItem, reasonModel14);
		List<CSummitCPUModeManager> list = new List<CSummitCPUModeManager>();
		foreach (AmdPboControl value2 in Enum.GetValues(typeof(AmdPboControl)))
		{
			dictionary.TryGetValue(value2, out var value);
			AmdPboControlHandler._amdPboControlHandler.TryGetValue(value2, out var pptMode);
			IdModel10 idModel;
			bool flag5 = AmdPmTableOffsetsHelper.TryGetValue(value2, out idModel) && idModel.IsValidCpuNameModel2(cpuNameModel, input1);
			bool flag6;
			IdModel10 idModel2;
			bool flag7 = (flag6 = AmdPmTableOffsetsHelper.TryGetValue(value2, out idModel2) && idModel2.IsValidCpuNameModel(cpuNameModel)) || (cpuNameModel != null && cpuNameModel.GetCSummitCPUMode2() == CSummitCPUMode.CRaphaelCPU && AmdPmTableOffsetsHelper.ContainsItem(value2));
			bool flag8 = value != null && value.GetFlag6() && value.State == (State15)0 && value.GetNullable().HasValue && value.GetRsmuMode() == RsmuMode.Rsmu;
			bool flag9 = reasonModel14?.GetSubEntry() == null || value == null || reasonModel14.GetSubEntry().IsValidStateKind(value.GetStateKind());
			bool flag10 = value2 != AmdPboControl.CurveOptimizerPerCore || flag;
			bool num = value?.GetFlag11() ?? false;
			bool flag11 = num;
			bool flag12 = !num || IsValidAmdPboControl2(value2, cpuNameModel, reasonModel14);
			flag2 = (uint)(value2 - 6) <= 1u;
			bool flag13 = flag2;
			SourceModel5 sourceModel = cpuNameModel?.GetUInt32Manager2()?.ResolveSourceModel5(327690u);
			int num3;
			if (flag13)
			{
				CSummitCPUMode cSummitCPUMode = cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown;
				bool marginKind = value2 != AmdPboControl.CurveOptimizerAllCore;
				uint? num2 = sourceModel?.Minimum;
				int count;
				if (num2.HasValue)
				{
					uint valueOrDefault = num2.GetValueOrDefault();
					count = (int)(0 - valueOrDefault);
				}
				else
				{
					count = 0;
				}
				num3 = (CcdIndexHelper.TryGetValue(cSummitCPUMode, marginKind ? ((MarginKind)1) : ((MarginKind)0), count, 0, 0, sourceModel, out var _) ? 1 : 0);
			}
			else
			{
				num3 = 1;
			}
			bool flag14 = (byte)num3 != 0;
			bool flag15 = flag5 || (flag8 && flag3 && flag4 && flag9 && flag10 && flag12 && nameItem.GetFlag() && flag14 && (!flag13 || flag));
			if (value?.GetUInt32Manager2() != null && (reasonModel14 == null || !reasonModel14.GetFlag4()))
			{
				flag15 = false;
			}
			if (value2 == AmdPboControl.Scalar && value != null && value.GetDeclaredMode() == DeclaredMode.AodDescriptor)
			{
				int? num4 = cpuNameModel?.GetUInt32Manager2()?.GetInt32().Count;
				if (!num4.HasValue || num4.GetValueOrDefault() <= 0)
				{
					flag15 = false;
				}
			}
			bool flag16 = AmdPboProductBlockBusyHelper.ResolveMinimumModel2(value2, cpuNameModel, reasonModel14?.GetNullable8() ?? cpuNameModel?.GetUInt32Manager()?.GetNullable13(), flag12) != null;
			flag15 = flag15 && flag16;
			bool flag17 = flag5 || (flag11 && flag12) || (flag6 && value?.GetUInt32Manager2() != null) || (flag7 && value?.GetUInt32Manager2() != null) || flag7;
			if (flag2 = flag15)
			{
				bool flag18 = (uint)(value2 - 6) <= 1u;
				flag2 = flag18;
			}
			bool flag19 = flag2 && flag10 && (flag5 || value == null || value.GetDeclaredMode() != DeclaredMode.AodDescriptor || (sourceModel != null && sourceModel.Step == 1));
			List<ProtocolKnownMode> list2 = new List<ProtocolKnownMode>();
			if (value != null && value.GetFlag6())
			{
				list2.Add(ProtocolKnownMode.ProtocolKnown);
			}
			if (value != null && value.GetFlag2())
			{
				list2.Add(ProtocolKnownMode.SourceQualified);
			}
			if (flag17)
			{
				list2.Add(ProtocolKnownMode.TelemetryQualified);
			}
			if (flag5)
			{
				list2.Add(ProtocolKnownMode.RuntimeHardwareQualified);
			}
			if (flag6)
			{
				list2.Add(ProtocolKnownMode.RepresentativeHardwareCorroborated);
			}
			if (flag15)
			{
				list2.Add(ProtocolKnownMode.ProtocolTransferQualified);
				list2.Add(ProtocolKnownMode.ProductEnabled);
				list2.Add(ProtocolKnownMode.StartupEligible);
			}
			if (flag19)
			{
				list2.Add(ProtocolKnownMode.AutoTuneEligible);
			}
			CSummitCPUModeManager cSummitCPUModeManager = new CSummitCPUModeManager();
			cSummitCPUModeManager.SetCSummitCPUMode(cpuNameModel?.GetCSummitCPUMode2());
			cSummitCPUModeManager.SetSourceModel5(sourceModel);
			cSummitCPUModeManager.SetAmdPboControl(value2);
			cSummitCPUModeManager.SetPptMode(pptMode);
			cSummitCPUModeManager.SetFlag(value?.GetFlag6() ?? false);
			cSummitCPUModeManager.SetFlagBoolean(flag5);
			cSummitCPUModeManager.SetFlag2(flag6);
			cSummitCPUModeManager.SetFlag3(list2.Contains(ProtocolKnownMode.ProtocolTransferQualified));
			cSummitCPUModeManager.SetFlag4(flag17);
			cSummitCPUModeManager.SetFlag5(flag15);
			cSummitCPUModeManager.SetFlag6(flag19);
			cSummitCPUModeManager.SetFlag7(list2.Contains(ProtocolKnownMode.StartupEligible));
			cSummitCPUModeManager.SetFlag8(enabled: false);
			cSummitCPUModeManager.SetFlag9(flag10);
			cSummitCPUModeManager.SetFlag10(value?.GetFlag2() ?? false);
			cSummitCPUModeManager.SetText(value?.GetText2());
			cSummitCPUModeManager.SetTextString((!flag14 || (flag8 && flag12 && !flag16)) ? "AmdPboProductBlockRangeUnknown" : ((!flag13 || flag) ? FormatText(value2, value, cpuNameModel, flag15, flag10, flag3, flag9, text, nameItem, reasonModel14) : "AmdPboProductBlockTopologyUnknown"));
			cSummitCPUModeManager.SetRsmuMode(value?.GetRsmuMode() ?? RsmuMode.Unknown);
			cSummitCPUModeManager.SetUInt32(value?.GetNullable());
			cSummitCPUModeManager.SetText2(flag5 ? idModel.Id : (flag6 ? "CRaphaelCPU @ Ryzen 7 7800X3D" : null));
			cSummitCPUModeManager.SetText3(flag5 ? idModel.GetText3() : (flag6 ? idModel2.GetText3() : null));
			cSummitCPUModeManager.SetStateKind(value?.GetStateKind() ?? ((StateKind)0));
			cSummitCPUModeManager.SetText4((value == null || !value.GetNullable().HasValue) ? null : $"{value.GetRsmuMode()}/0x{value.GetNullable().Value:X2}/{value.GetText2()}");
			list.Add(cSummitCPUModeManager);
		}
		return list;
	}

	internal static bool IsValidAmdPboControl(AmdPboControl amdPboControl, ReasonModel14 reasonModel14)
	{
		return amdPboControl switch
		{
			AmdPboControl.Ppt => IsValidReasonModel14(reasonModel14, PptLimitMode.PptLimit), 
			AmdPboControl.Tdc => IsValidReasonModel14(reasonModel14, PptLimitMode.TdcLimit), 
			AmdPboControl.Edc => IsValidReasonModel14(reasonModel14, PptLimitMode.EdcLimit), 
			AmdPboControl.ThermalLimit => IsValidReasonModel14(reasonModel14, PptLimitMode.ThermalLimit), 
			AmdPboControl.Scalar => reasonModel14?.GetFlag8() ?? false, 
			AmdPboControl.BoostOverride => reasonModel14?.GetFlag7() ?? false, 
			_ => true, 
		};
	}

	private static bool IsValidReasonModel14(ReasonModel14 reasonModel14, PptLimitMode pptLimitMode)
	{
		PptLimitModeManager pptLimitModeManager;
		if (reasonModel14 != null && reasonModel14.GetFlag4() && reasonModel14.GetNullable3().HasValue && CryptoHelper6.TryGetValueCSummitCPUMode(reasonModel14.GetCSummitCPUMode(), reasonModel14.GetNullable3().Value, out var versionModel))
		{
			return versionModel.TryGetValue(pptLimitMode, out pptLimitModeManager);
		}
		return false;
	}

	private static bool IsValidAmdPboControl2(AmdPboControl amdPboControl, CpuNameModel cpuNameModel, ReasonModel14 reasonModel14)
	{
		return amdPboControl switch
		{
			AmdPboControl.BoostOverride => (reasonModel14 != null && reasonModel14.GetFlag7()) || (reasonModel14 == null && cpuNameModel != null && (cpuNameModel.GetUInt32Manager()?.GetNullable12()).GetValueOrDefault()), 
			AmdPboControl.Scalar => (reasonModel14 != null && reasonModel14.GetFlag8()) || (reasonModel14 == null && cpuNameModel != null && (cpuNameModel.GetUInt32Manager()?.GetNullable14()).GetValueOrDefault()), 
			_ => IsValidAmdPboControl(amdPboControl, reasonModel14), 
		};
	}

	private static string FormatText(AmdPboControl amdPboControl, StateModel7 stateModel7, CpuNameModel cpuNameModel, bool flag3, bool flag4, bool flag5, bool flag6, string text7, AmdCpuCodenameHelper.NameItem nameItem, ReasonModel14 reasonModel14)
	{
		if (flag3)
		{
			return null;
		}
		if (stateModel7 != null && stateModel7.GetFlag6())
		{
			if (stateModel7.GetNullable().HasValue && stateModel7.State == (State15)0)
			{
				if (reasonModel14 != null && reasonModel14.Status != 0)
				{
					if (!reasonModel14.Validate())
					{
						return reasonModel14.GetText() ?? "AmdPboTransferHandshakeFailed";
					}
					if (!flag5)
					{
						return text7 ?? "AmdPboTransferProtocolNotReusable";
					}
					if (!flag6)
					{
						return "AmdPboTransferCapabilityGateAbsent";
					}
					if (stateModel7.GetFlag11() && !IsValidAmdPboControl2(amdPboControl, cpuNameModel, reasonModel14))
					{
						return "AmdPboTransferReadbackUnavailable";
					}
					if (!flag4 && amdPboControl == AmdPboControl.CurveOptimizerPerCore)
					{
						return "AmdPboProductBlockTopologyUnknown";
					}
					if (nameItem != null && !nameItem.GetFlag())
					{
						return "AmdPboTransferProtocolNotReusable";
					}
					return "AmdPboProductBlockRuntimeUnqualified";
				}
				return "AmdPboTransferHandshakeNotEvaluated";
			}
			return stateModel7.GetText9() ?? "AmdPboProductBlockProtocolUnknown";
		}
		return "AmdPboProductBlockProtocolUnknown";
	}
}
