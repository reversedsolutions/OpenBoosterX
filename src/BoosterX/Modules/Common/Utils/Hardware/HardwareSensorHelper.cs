using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class HardwareSensorHelper
{
	private static readonly IReadOnlyDictionary<AmdPboControl, MinimumModel> _readOnlyDictionary = new Dictionary<AmdPboControl, MinimumModel>
	{
		[AmdPboControl.Ppt] = new MinimumModel(45u, 230u, 1u),
		[AmdPboControl.Tdc] = new MinimumModel(20u, 300u, 1u),
		[AmdPboControl.Edc] = new MinimumModel(20u, 300u, 1u),
		[AmdPboControl.ThermalLimit] = new MinimumModel(60u, 95u, 1u),
		[AmdPboControl.Scalar] = new MinimumModel(1u, 10u, 1u)
	};

	internal static MinimumModel GetMinimumModel()
	{
		return _readOnlyDictionary[AmdPboControl.Scalar];
	}

	internal static bool TryGetValue(AmdPboControl amdPboControl, out MinimumModel minimumModel)
	{
		return _readOnlyDictionary.TryGetValue(amdPboControl, out minimumModel);
	}

	internal static IReadOnlyList<StateModel7> ResolveStateModel7(MatisseMode matisseMode)
	{
		return ResolveStateModel7CSummitCPUMode(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode));
	}

	internal static IReadOnlyList<StateModel7> ResolveStateModel7Am4V2Mode(Am4V2Mode am4V2Mode)
	{
		if (am4V2Mode != Am4V2Mode.Am5V1)
		{
			return Array.Empty<StateModel7>();
		}
		return ResolveStateModel7CSummitCPUMode(CSummitCPUMode.CRaphaelCPU);
	}

	internal static IReadOnlyList<StateModel7> ResolveStateModel7CSummitCPUMode(CSummitCPUMode cSummitCPUMode)
	{
		if (cSummitCPUMode == CSummitCPUMode.Unknown)
		{
			return Array.Empty<StateModel7>();
		}
		List<StateModel7> list = new List<StateModel7>();
		foreach (AmdPboControl value in Enum.GetValues(typeof(AmdPboControl)))
		{
			if (TryGetValue11(cSummitCPUMode, value, out var stateModel))
			{
				list.Add(stateModel);
			}
		}
		return list;
	}

	internal static bool TryGetValueMatisseMode(MatisseMode matisseMode, AmdPboControl amdPboControl, out StateModel7 stateModel7)
	{
		return TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), amdPboControl, out stateModel7);
	}

	internal static bool TryGetValueAm4V2Mode(Am4V2Mode am4V2Mode, AmdPboControl amdPboControl, out StateModel7 stateModel7)
	{
		return TryGetValue11((am4V2Mode == Am4V2Mode.Am5V1) ? CSummitCPUMode.CRaphaelCPU : CSummitCPUMode.Unknown, amdPboControl, out stateModel7);
	}

	internal static bool TryGetValueCSummitCPUMode(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, out StateModel7 stateModel7)
	{
		return TryGetValue11(cSummitCPUMode, amdPboControl, out stateModel7);
	}

	internal static bool TryGetValue2(MatisseMode matisseMode, AmdPboControl amdPboControl, out MinimumModel minimumModel)
	{
		minimumModel = null;
		if (TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), amdPboControl, out var stateModel))
		{
			return (minimumModel = stateModel.GetMinimumModel()) != null;
		}
		return false;
	}

	internal static bool IsValidMatisseMode(MatisseMode matisseMode, AmdPboControl amdPboControl)
	{
		if (TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), amdPboControl, out var stateModel) && stateModel.GetFlag6())
		{
			return stateModel.GetFlag2();
		}
		return false;
	}

	internal static string FormatText(MatisseMode matisseMode, AmdPboControl amdPboControl, bool flag2, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StateModelHelper.SubEntry subEntry)
	{
		if (TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), amdPboControl, out var stateModel) && stateModel.GetFlag6())
		{
			if (!stateModel.GetFlag9())
			{
				return stateModel.GetText9() ?? "TransferPolicyBlocked";
			}
			if (amdPboControl == AmdPboControl.Scalar && !stateModel.GetFlag3())
			{
				return "BlockedNoQualifiedReadback";
			}
			if (stateModel.GetMinimumModel() == null)
			{
				return "BlockedRangeUnknown";
			}
			if (!stateModel.GetFlag2())
			{
				return "CodecSourceUnqualified";
			}
			if (!stateModel.GetFlag3())
			{
				return "BlockedNoQualifiedReadback";
			}
			if (subEntry != null && !subEntry.IsValidStateKind(stateModel.GetStateKind()))
			{
				return "CapabilityGateAbsent";
			}
			return string.Empty;
		}
		return "ProtocolUnknown";
	}

	internal static bool TryGetValue3(MatisseMode matisseMode, uint count, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		if (TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), AmdPboControl.Scalar, out var stateModel))
		{
			MinimumModel minimumModel = stateModel.GetMinimumModel();
			if (minimumModel != null && minimumModel.IsValidUInt32(count))
			{
				return TryGetValueStateModel7(stateModel, count, out ryzenSmuCommandRequest, flag3: true);
			}
		}
		return false;
	}

	internal static bool TryGetValue4(MatisseMode matisseMode, uint count, out uint count2)
	{
		count2 = 0u;
		if (TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), AmdPboControl.Scalar, out var stateModel) && stateModel.GetNullable3().HasValue && stateModel.GetHardwareSensorResult() == (HardwareSensorResult)2 && count % 100 == 0)
		{
			count2 = count / 100;
			return stateModel.GetMinimumModel()?.IsValidUInt32(count2) ?? false;
		}
		return false;
	}

	internal static bool TryGetValue5(MatisseMode matisseMode, int count, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		if (count >= 0 && TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), AmdPboControl.BoostOverride, out var stateModel))
		{
			return TryGetValueStateModel7(stateModel, (uint)count, out ryzenSmuCommandRequest, flag3: true);
		}
		return false;
	}

	internal static bool TryGetValue6(MatisseMode matisseMode, AmdPboControl amdPboControl, uint count2, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		return TryGetValue7(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), amdPboControl, count2, out ryzenSmuCommandRequest);
	}

	internal static bool TryGetValue7(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, uint count2, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		if (TryGetValue11(cSummitCPUMode, amdPboControl, out var stateModel))
		{
			return TryGetValueStateModel7(stateModel, count2, out ryzenSmuCommandRequest, flag3: true);
		}
		return false;
	}

	internal static bool TryGetValue8(MatisseMode matisseMode, AmdPboControl amdPboControl, int count2, int count3, int count4, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		CSummitCPUMode cSummitCPUMode = CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode);
		if (TryGetValue11(cSummitCPUMode, amdPboControl, out var stateModel) && stateModel.State == (State15)0 && stateModel.GetNullable().HasValue)
		{
			if ((cSummitCPUMode != CSummitCPUMode.CRaphaelCPU && cSummitCPUMode != CSummitCPUMode.CGraniteCPU) || 1 == 0)
			{
				bool flag = (uint)(amdPboControl - 6) <= 1u;
				if (flag && CcdIndexHelper.TryGetValue(cSummitCPUMode, (amdPboControl != AmdPboControl.CurveOptimizerAllCore) ? ((MarginKind)1) : ((MarginKind)0), count2, count3, count4, null, out var commandModel))
				{
					ryzenSmuCommandRequest = new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, commandModel.Command, commandModel.GetReadOnlyList().ToArray());
					return true;
				}
				return false;
			}
			if (TryGetValue10(cSummitCPUMode, out var count5, out var count6) && count2 >= count5 && count2 <= count6)
			{
				switch (amdPboControl)
				{
				case AmdPboControl.CurveOptimizerPerCore:
				{
					bool flag = ((count3 < 0 || count3 > 15) ? true : false);
					bool flag2;
					if (!(flag2 = flag))
					{
						bool flag3 = ((count4 < 0 || count4 > 7) ? true : false);
						flag2 = flag3;
					}
					if (flag2)
					{
						return false;
					}
					uint num = UInt32Helper2.CalculateValue(count2, count3, count4);
					ryzenSmuCommandRequest = new RyzenSmuCommandRequest(CreateRyzenSmuMailbox(stateModel.GetRsmuMode()), stateModel.GetNullable().Value, num);
					return true;
				}
				default:
					return false;
				case AmdPboControl.CurveOptimizerAllCore:
					ryzenSmuCommandRequest = new RyzenSmuCommandRequest(CreateRyzenSmuMailbox(stateModel.GetRsmuMode()), stateModel.GetNullable().Value, UInt32Helper2.CalculateValueInt32(count2));
					return true;
				}
			}
			return false;
		}
		return false;
	}

	internal static bool TryGetValue9(MatisseMode matisseMode, uint count, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		if (CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode) == CSummitCPUMode.CRaphaelCPU && count >= 60 && count <= 100)
		{
			return TryGetValue6(matisseMode, AmdPboControl.Ppt, count, out ryzenSmuCommandRequest);
		}
		return false;
	}

	internal static bool IsValidMatisseMode2(MatisseMode matisseMode, AmdPboControl amdPboControl)
	{
		if (TryGetValue11(CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(matisseMode), amdPboControl, out var stateModel))
		{
			return stateModel.GetFlag9();
		}
		return false;
	}

	private static bool TryGetValue10(CSummitCPUMode cSummitCPUMode, out int count, out int count2)
	{
		count = 0;
		count2 = 0;
		int num = CSummitCPUModeManager4Helper.CalculateValue(cSummitCPUMode);
		if ((uint)(num - 3) > 2u)
		{
			return false;
		}
		Zen3ModeManager zen3ModeManager = CcdIndexHelper.ResolveZen3ModeManager(AmdSingleCoreQualificationHelper.ResolveZen3Mode(num));
		count = zen3ModeManager.GetNumber();
		count2 = zen3ModeManager.GetNumber2();
		return true;
	}

	internal static bool TryGetValueCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, AmdPboControl amdPboControl, int count2, uint count3, out RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		ryzenSmuCommandRequest = null;
		if (BoosterX.Core.CpuNameModelHelper2.CreateBoolean(cpuNameModel, amdPboControl, count2, count3) && BoosterX.Core.CpuNameModelHelper2.TryGetValue2(amdPboControl, count2, count3, out var count4) && TryGetValue11(cpuNameModel.GetCSummitCPUMode2(), amdPboControl, out var stateModel))
		{
			return TryGetValueStateModel7(stateModel, count4, out ryzenSmuCommandRequest, flag3: false);
		}
		return false;
	}

	private static bool TryGetValueStateModel7(StateModel7 stateModel7, uint count, out RyzenSmuCommandRequest ryzenSmuCommandRequest, bool flag3)
	{
		ryzenSmuCommandRequest = null;
		if (stateModel7 != null && stateModel7.State == (State15)0 && stateModel7.GetFlag7() && stateModel7.GetNullable().HasValue)
		{
			if (flag3 && stateModel7.GetMinimumModel() != null && !stateModel7.GetMinimumModel().IsValidUInt32(count))
			{
				return false;
			}
			uint num;
			try
			{
				num = checked(stateModel7.GetHardwareSensorOption() switch
				{
					(HardwareSensorOption)0 => count * 1000, 
					(HardwareSensorOption)1 => count, 
					(HardwareSensorOption)2 => count * 100, 
					(HardwareSensorOption)3 => count, 
					(HardwareSensorOption)4 => count, 
					_ => throw new InvalidOperationException("The control requires a dedicated codec."), 
				});
			}
			catch (OverflowException)
			{
				return false;
			}
			ryzenSmuCommandRequest = new RyzenSmuCommandRequest(CreateRyzenSmuMailbox(stateModel7.GetRsmuMode()), stateModel7.GetNullable().Value, num);
			return true;
		}
		return false;
	}

	private static bool TryGetValue11(CSummitCPUMode cSummitCPUMode, AmdPboControl amdPboControl, out StateModel7 stateModel7)
	{
		stateModel7 = null;
		MinimumModel minimumModel;
		bool flagBoolean;
		bool flag3;
		StateModel7 stateModel8;
		int declaredMode;
		bool flag;
		bool flag2;
		if (AmdPboControlHandler._amdPboControlHandler.TryGetValue(amdPboControl, out var pptMode) && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.FamilyContractsHelper.TryGetValue(cSummitCPUMode, pptMode, out var pptModeManager, out var _))
		{
			minimumModel = (_readOnlyDictionary.TryGetValue(amdPboControl, out var value) ? value : null);
			if (amdPboControl == AmdPboControl.Scalar)
			{
				if (cSummitCPUMode == CSummitCPUMode.CCezanneCPU)
				{
					minimumModel = new MinimumModel(1u, 3u, 1u);
				}
				if ((cSummitCPUMode == CSummitCPUMode.CRembrandtCPU || cSummitCPUMode == CSummitCPUMode.CPhoenixCPU || cSummitCPUMode == CSummitCPUMode.CStrixCPU) ? true : false)
				{
					minimumModel = new MinimumModel(1u, 4u, 1u);
				}
			}
			if (!(flag = pptModeManager.GetNullable().HasValue || pptModeManager.GetFlag2()))
			{
				PptMode pptMode2 = pptModeManager.GetPptMode();
				flag2 = ((pptMode2 == PptMode.CurveOptimizerReadback || pptMode2 == PptMode.FirmwareCapabilityProbe) ? true : false);
				flag = flag2;
			}
			flagBoolean = flag;
			flag3 = pptModeManager.GetNullable2().HasValue || pptModeManager.GetUInt32Manager2() != null;
			stateModel8 = new StateModel7();
			stateModel8.SetAm4V2Mode(CSummitCPUModeManager4Helper.ResolveAm4V2Mode(CSummitCPUModeManager4Helper.ResolveMatisseMode(cSummitCPUMode)));
			stateModel8.SetCSummitCPUMode(pptModeManager.GetCSummitCPUMode());
			stateModel8.SetRsmuG1Mode(pptModeManager.GetRsmuG1Mode());
			stateModel8.SetPptMode(pptModeManager.GetPptMode());
			stateModel8.SetText(pptModeManager.GetText());
			stateModel8.SetAmdPboControl(amdPboControl);
			stateModel8.SetRsmuMode(pptModeManager.GetRsmuMode());
			stateModel8.SetUInt32(pptModeManager.GetNullable());
			stateModel8.SetRsmuMode2(RsmuMode.Unknown);
			stateModel8.SetUInt322(null);
			stateModel8.SetUInt323(pptModeManager.GetNullable2());
			stateModel8.SetHardwareSensorResult(ResolveHardwareSensorResult(pptModeManager.GetHardwareSensorOption()));
			stateModel8.SetHardwareSensorOption(pptModeManager.GetHardwareSensorOption());
			stateModel8.SetTextString(pptModeManager.GetText3());
			stateModel8.SetMinimumModel(minimumModel);
			if (minimumModel != null)
			{
				SourceModel5 sourceModel = pptModeManager.GetSourceModel5();
				if (sourceModel != null && sourceModel.Source == DeclaredMode.Declared)
				{
					declaredMode = 0;
					goto IL_01ba;
				}
			}
			declaredMode = (int)(pptModeManager.GetSourceModel5()?.Source ?? DeclaredMode.Unasserted);
			goto IL_01ba;
		}
		return false;
		IL_01ba:
		stateModel8.SetDeclaredMode((DeclaredMode)declaredMode);
		stateModel8.SetUInt324(pptModeManager.GetSourceModel5()?.GetNullable());
		stateModel8.SetFlag(minimumModel != null || (pptModeManager.GetSourceModel5()?.GetFlag() ?? false));
		stateModel8.SetFlagBoolean(flagBoolean);
		stateModel8.SetFlag2(flag3);
		StateModel7 stateModel9 = stateModel8;
		HardwareSensorOption hardwareSensorOption = pptModeManager.GetHardwareSensorOption();
		flag = (uint)(hardwareSensorOption - 5) <= 2u;
		stateModel9.SetFlag3(flag);
		StateModel7 stateModel10 = stateModel8;
		HardwareSensorOption hardwareSensorOption2 = pptModeManager.GetHardwareSensorOption();
		flag2 = (uint)(hardwareSensorOption2 - 5) <= 2u;
		stateModel10.SetFlag4(flag2);
		stateModel8.SetText2(pptModeManager.GetText6());
		stateModel8.SetFlag5(enabled: true);
		StateModel7 stateModel11 = stateModel8;
		RsmuG1Mode rsmuG1Mode = pptModeManager.GetRsmuG1Mode();
		bool flag4 = (uint)(rsmuG1Mode - 2) <= 1u;
		stateModel11.SetFlag6(flag4 && pptModeManager.GetRsmuMode() == RsmuMode.Rsmu);
		stateModel8.SetFlag7(pptModeManager.GetHardwareSensorOption2() == (HardwareSensorOption2)3);
		stateModel8.SetFlag8(pptModeManager.GetFlag());
		stateModel8.State = ((!pptModeManager.GetFlag()) ? ((State15)1) : ((State15)0));
		stateModel8.SetHardwareSensorResult2(ResolveHardwareSensorResult2(pptModeManager.GetHardwareSensorOption2()));
		stateModel8.SetText3(string.Join("; ", (pptModeManager.GetText7() ?? "20260918_ryzen-master-contract-db/bundle_v1.3.0").Split('/')));
		stateModel8.SetText4(string.Join("; ", pptModeManager.GetCSummitCPUModeManager3().GetReadOnlyList2()));
		stateModel8.SetText5(pptModeManager.GetText8() ?? pptModeManager.GetText());
		stateModel8.SetText6((pptModeManager.GetCSummitCPUModeManager3().GetReadOnlyList3().Count == 0) ? "No hardware write evidence on this protocol scope." : string.Join("; ", pptModeManager.GetCSummitCPUModeManager3().GetReadOnlyList3()));
		stateModel8.SetStateKind(pptModeManager.GetStateKind());
		stateModel8.SetUInt32Manager2(pptModeManager.GetUInt32Manager2());
		stateModel8.SetHardwareSensorOption2(pptModeManager.GetHardwareSensorOption2());
		stateModel8.SetCSummitCPUMode2(pptModeManager.GetCSummitCPUModeManager3().GetReadOnlyList());
		stateModel8.SetString(pptModeManager.GetCSummitCPUModeManager3().GetReadOnlyList2());
		stateModel8.SetString2(pptModeManager.GetCSummitCPUModeManager3().GetReadOnlyList3());
		stateModel8.SetText7(pptModeManager.GetText5());
		stateModel8.SetFlag9(pptModeManager.GetFlag2());
		stateModel8.SetFlag10(pptModeManager.GetFlag3());
		stateModel8.SetText8(pptModeManager.GetFlag() ? null : pptModeManager.GetText4());
		stateModel7 = stateModel8;
		return true;
	}

	private static HardwareSensorResult ResolveHardwareSensorResult(HardwareSensorOption hardwareSensorOption)
	{
		return hardwareSensorOption switch
		{
			(HardwareSensorOption)0 => (HardwareSensorResult)0, 
			(HardwareSensorOption)1 => (HardwareSensorResult)1, 
			(HardwareSensorOption)2 => (HardwareSensorResult)2, 
			(HardwareSensorOption)3 => (HardwareSensorResult)3, 
			(HardwareSensorOption)4 => (HardwareSensorResult)4, 
			(HardwareSensorOption)5 => (HardwareSensorResult)6, 
			(HardwareSensorOption)6 => (HardwareSensorResult)5, 
			_ => (HardwareSensorResult)7, 
		};
	}

	private static HardwareSensorResult2 ResolveHardwareSensorResult2(HardwareSensorOption2 hardwareSensorOption2)
	{
		return hardwareSensorOption2 switch
		{
			(HardwareSensorOption2)3 => (HardwareSensorResult2)2, 
			(HardwareSensorOption2)2 => (HardwareSensorResult2)1, 
			_ => (HardwareSensorResult2)1, 
		};
	}

	private static RyzenSmuMailbox CreateRyzenSmuMailbox(RsmuMode rsmuMode)
	{
		return rsmuMode switch
		{
			RsmuMode.Mp1 => RyzenSmuMailbox.Mp1, 
			RsmuMode.Rsmu => RyzenSmuMailbox.Rsmu, 
			_ => throw new InvalidOperationException("No mailbox is selected for this control."), 
		};
	}
}
