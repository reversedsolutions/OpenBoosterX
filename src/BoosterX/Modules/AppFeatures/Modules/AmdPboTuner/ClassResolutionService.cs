using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class ClassResolutionService
{
	private readonly Func<UInt32Manager3> _selector;

	internal ClassResolutionService(Func<UInt32Manager3> selector = null)
	{
		_selector = selector;
	}

	internal static ReasonModel14 CreateReasonModel14(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		return new ClassResolutionService().ResolveReasonModel14(ResolveUInt32Manager3(cpuNameModel), input1);
	}

	internal ReasonModel14 ResolveReasonModel14(UInt32Manager3 uInt32Manager3, NormalizedCoreIndexModelManager input1)
	{
		List<StepModel> list = new List<StepModel>();
		if (uInt32Manager3 == null)
		{
			uInt32Manager3 = new UInt32Manager3();
		}
		ReasonModel21 reasonModel21 = PackageTypeNotInClassTableHelper.ResolveReasonModel21(uInt32Manager3.GetNullable(), uInt32Manager3.GetNullable2(), uInt32Manager3.GetNullable4());
		int stepKind = (reasonModel21.Validate() ? 1 : 3);
		string[] obj = new string[8]
		{
			"family=",
			FormatText(uInt32Manager3.GetNullable()),
			"; model=",
			FormatText(uInt32Manager3.GetNullable2()),
			"; stepping=",
			null,
			null,
			null
		};
		int? nullable = uInt32Manager3.GetNullable3();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_00b3;
			}
		}
		obj2 = "-";
		goto IL_00b3;
		IL_0481:
		int stepKind2;
		object obj3;
		object obj4;
		bool flag;
		list.Add(CreateStepModel("AodMetadata", (StepKind)stepKind2, $"provider={obj3}; version={obj4}; ranges={flag}"));
		bool flag2 = false;
		bool flag3 = false;
		if (uInt32Manager3.GetNullable8().HasValue)
		{
			flag3 = (flag2 = CryptoHelper6.TryGetValueCSummitCPUMode(reasonModel21.GetCSummitCPUMode(), uInt32Manager3.GetNullable8().Value, out var versionModel)) && versionModel.GetReadOnlyList().Contains(reasonModel21.GetCSummitCPUMode());
			bool flag4 = flag2 && (!uInt32Manager3.GetNullable9().HasValue || uInt32Manager3.GetNullable9().Value == versionModel.GetUInt32());
			list.Add(CreateStepModel("PmTable", (flag2 && flag3 && flag4) ? ((StepKind)1) : ((StepKind)3), string.Format("version=0x{0:X8}; size={1}; schema_known={2}; proven_for_class={3}", uInt32Manager3.GetNullable8().Value, uInt32Manager3.GetNullable9().HasValue ? $"0x{uInt32Manager3.GetNullable9().Value:X}" : "-", flag2, flag3)));
			flag3 = flag3 && flag4;
		}
		else
		{
			list.Add(CreateStepModel("PmTable", (StepKind)2, "the PM table version could not be resolved"));
		}
		bool hasValue = uInt32Manager3.GetNullable12().HasValue;
		bool valueOrDefault = uInt32Manager3.GetNullable12().GetValueOrDefault();
		int stepKind3 = (hasValue ? (valueOrDefault ? 1 : 3) : 0);
		string[] obj5 = new string[6] { "cores=", null, null, null, null, null };
		nullable = uInt32Manager3.GetNullable10();
		object obj6;
		if (nullable.HasValue)
		{
			obj6 = nullable.GetValueOrDefault().ToString();
			if (obj6 != null)
			{
				goto IL_0646;
			}
		}
		obj6 = "-";
		goto IL_0646;
		IL_0773:
		object obj7;
		object obj8;
		((object[])obj7)[1] = obj8;
		((object[])obj7)[2] = "; boost_ceiling_mhz=";
		uint? nullable2 = uInt32Manager3.GetNullable14();
		object obj9;
		if (nullable2.HasValue)
		{
			obj9 = nullable2.GetValueOrDefault().ToString();
			if (obj9 != null)
			{
				goto IL_07aa;
			}
		}
		obj9 = "-";
		goto IL_07aa;
		IL_0646:
		obj5[1] = (string)obj6;
		obj5[2] = "; ccds=";
		nullable = uInt32Manager3.GetNullable11();
		object obj10;
		if (nullable.HasValue)
		{
			obj10 = nullable.GetValueOrDefault().ToString();
			if (obj10 != null)
			{
				goto IL_067e;
			}
		}
		obj10 = "-";
		goto IL_067e;
		IL_0448:
		BoosterX.Core.UInt32Manager uInt32Manager4 = uInt32Manager3.GetUInt32Manager();
		if (uInt32Manager4 != null)
		{
			nullable = uInt32Manager4.GetNullable();
			if (nullable.HasValue)
			{
				obj4 = nullable.GetValueOrDefault().ToString();
				if (obj4 != null)
				{
					goto IL_0481;
				}
			}
		}
		obj4 = "-";
		goto IL_0481;
		IL_07aa:
		((object[])obj7)[3] = obj9;
		((object[])obj7)[4] = "; scalar_readable=";
		bool? nullable3 = uInt32Manager3.GetNullable15();
		object obj11;
		if (nullable3.HasValue)
		{
			obj11 = nullable3.GetValueOrDefault().ToString();
			if (obj11 != null)
			{
				goto IL_07e2;
			}
		}
		obj11 = "not_attempted";
		goto IL_07e2;
		IL_067e:
		obj5[3] = (string)obj10;
		obj5[4] = "; complete=";
		obj5[5] = (hasValue ? valueOrDefault.ToString() : "not_attempted");
		list.Add(CreateStepModel("Topology", (StepKind)stepKind3, string.Concat(obj5)));
		IReadOnlyList<PptModeManager> readOnlyList;
		bool flag5 = readOnlyList.Any((PptModeManager pptModeManager9) => pptModeManager9.GetPptMode() == PptMode.PboBoostOverride && pptModeManager9.GetFlag3());
		bool num = readOnlyList.Any((PptModeManager pptModeManager10) => pptModeManager10.GetPptMode() == PptMode.PboScalarMultiplier && pptModeManager10.GetFlag3());
		bool flag6 = flag5 && uInt32Manager3.GetNullable13().GetValueOrDefault();
		bool flag7 = num && uInt32Manager3.GetNullable15().GetValueOrDefault();
		int stepKind4 = ((flag6 || flag7) ? 1 : 2);
		obj7 = new string[8] { "boost_ceiling_readable=", null, null, null, null, null, null, null };
		nullable3 = uInt32Manager3.GetNullable13();
		if (nullable3.HasValue)
		{
			obj8 = nullable3.GetValueOrDefault().ToString();
			if (obj8 != null)
			{
				goto IL_0773;
			}
		}
		obj8 = "not_attempted";
		goto IL_0773;
		IL_081a:
		object obj12;
		((object[])obj7)[7] = obj12;
		list.Add(CreateStepModel("SafeGetters", (StepKind)stepKind4, string.Concat((string[])obj7)));
		list.Add(CreateStepModel("ContractComparison", (StepKind)1, string.Format("contracts={0}; db={1}", readOnlyList.Count, "1.3.0")));
		ReasonModel14 reasonModel22 = new ReasonModel14();
		reasonModel22.Status = NotEvaluatedMode.Passed;
		reasonModel22.SetText("AmdPboHandshakeMatched");
		reasonModel22.Reason = "Every probed step matched the registered protocol contract.";
		reasonModel22.SetCSummitCPUMode(reasonModel21.GetCSummitCPUMode());
		reasonModel22.SetRsmuG1Mode(reasonModel21.GetRsmuG1Mode());
		MatisseMode matisseMode;
		reasonModel22.SetMatisseMode(matisseMode);
		ReasonKind reasonKind;
		reasonModel22.SetReasonKind(reasonKind);
		reasonModel22.SetFlag(enabled: true);
		reasonModel22.SetFlagBoolean(reasonModel21.GetFlag2());
		reasonModel22.SetUInt32(uInt32Manager3.GetNullable5());
		reasonModel22.SetUInt322(uInt32Manager3.GetNullable7());
		StateModelHelper.SubEntry subEntry;
		reasonModel22.SetSubEntry(subEntry);
		reasonModel22.SetUInt323(uInt32Manager3.GetNullable8());
		reasonModel22.SetUInt324(uInt32Manager3.GetNullable9());
		reasonModel22.SetFlag2(flag2);
		reasonModel22.SetFlag3(flag3);
		reasonModel22.SetTextString(uInt32Manager3.GetUInt32Manager()?.GetText());
		reasonModel22.SetInt32(uInt32Manager3.GetUInt32Manager()?.GetNullable());
		reasonModel22.SetFlag4(flag);
		reasonModel22.SetInt322(uInt32Manager3.GetNullable10());
		reasonModel22.SetInt323(uInt32Manager3.GetNullable11());
		reasonModel22.SetFlag5(valueOrDefault);
		reasonModel22.SetFlag6(flag6);
		reasonModel22.SetUInt325(uInt32Manager3.GetNullable14());
		reasonModel22.SetFlag7(flag7);
		reasonModel22.SetSingle(uInt32Manager3.GetNullable16());
		reasonModel22.SetStepModel(list);
		return reasonModel22;
		IL_00b3:
		obj[5] = (string)obj2;
		obj[6] = "; package=";
		obj[7] = FormatText(uInt32Manager3.GetNullable4());
		list.Add(CreateStepModel("CpuId", (StepKind)stepKind, string.Concat(obj)));
		list.Add(CreateStepModel("ClassResolution", reasonModel21.Validate() ? ((StepKind)1) : ((StepKind)3), $"class={reasonModel21.GetCSummitCPUMode()}; protocol={reasonModel21.GetRsmuG1Mode()}; reason={reasonModel21.Reason}"));
		matisseMode = CSummitCPUModeManager4Helper.ResolveMatisseModeCSummitCPUMode(reasonModel21.GetCSummitCPUMode(), uInt32Manager3.GetNullable2(), uInt32Manager3.GetNullable4());
		reasonKind = ResolveReasonKind(reasonModel21.GetRsmuG1Mode());
		if (!reasonModel21.Validate())
		{
			return ResolveReasonModel14String("AmdPboHandshakeCpuClassUnknown", "The CPUID tuple is not in the canonical class table.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, null);
		}
		if (!reasonModel21.GetFlag2())
		{
			return ResolveReasonModel14String("AmdPboHandshakePlatformRejectsClass", "The upstream platform predicate rejects this class or package.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, null);
		}
		if (!uInt32Manager3.GetNullable5().HasValue)
		{
			list.Add(CreateStepModel("SmuVersion", (StepKind)2, "no SMU version was read"));
			return ResolveReasonModel14String("AmdPboHandshakeSmuUnavailable", "The SMU version could not be read.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, null);
		}
		list.Add(CreateStepModel("SmuVersion", (StepKind)1, $"smu=0x{uInt32Manager3.GetNullable5().Value:X8}"));
		readOnlyList = FamilyContractsHelper.CreatePptModeManager(reasonModel21.GetCSummitCPUMode()).Where((PptModeManager pptModeManager6) => AmdPboControlHandler._amdPboControlHandler.TryGetValuePptMode(pptModeManager6.GetPptMode(), out var _)).ToArray();
		if (readOnlyList.Count != 0 && !readOnlyList.All((PptModeManager pptModeManager7) => !pptModeManager7.GetFlag()))
		{
			bool flag8 = readOnlyList.Any((PptModeManager pptModeManager2) => pptModeManager2.GetRsmuG1Mode() != reasonModel21.GetRsmuG1Mode());
			list.Add(CreateStepModel("ProtocolFamily", (!flag8) ? ((StepKind)1) : ((StepKind)3), $"expected={reasonModel21.GetRsmuG1Mode()}; registered={readOnlyList[0].GetRsmuG1Mode()}; mailbox={readOnlyList[0].GetRsmuMode()}"));
			if (flag8)
			{
				return ResolveReasonModel14String("AmdPboHandshakeProtocolFamilyMismatch", "The registered contract mailbox family does not match the resolved class.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, null);
			}
			subEntry = null;
			if (uInt32Manager3.GetNullable7().HasValue)
			{
				subEntry = StateModelHelper.ResolveSubEntry(uInt32Manager3.GetNullable7().Value);
				bool flag9 = readOnlyList.Any((PptModeManager pptModeManager3) => pptModeManager3.GetFlag() && subEntry.IsValidStateKind(pptModeManager3.GetStateKind()));
				list.Add(CreateStepModel("Capability0x6F", flag9 ? ((StepKind)1) : ((StepKind)3), StateModelHelper.SetFirmwareCapability(uInt32Manager3.GetNullable7().Value)));
				if (!flag9)
				{
					return ResolveReasonModel14String("AmdPboHandshakeCapabilityGateMissing", "No registered production feature is permitted by the capability reply.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, subEntry);
				}
				BoosterX.Core.UInt32Manager uInt32Manager5 = uInt32Manager3.GetUInt32Manager();
				flag = uInt32Manager5 != null && (uInt32Manager5.GetReadOnlyList3()?.Any((ObjectIdModel objectIdModel8) => objectIdModel8.HasCompleteRange)).GetValueOrDefault();
				BoosterX.Core.UInt32Manager uInt32Manager6 = uInt32Manager3.GetUInt32Manager();
				stepKind2 = ((uInt32Manager6 != null && uInt32Manager6.GetFlag()) ? 1 : 2);
				BoosterX.Core.UInt32Manager uInt32Manager7 = uInt32Manager3.GetUInt32Manager();
				if (uInt32Manager7 != null)
				{
					obj3 = uInt32Manager7.GetText();
					if (obj3 != null)
					{
						goto IL_0448;
					}
				}
				obj3 = "-";
				goto IL_0448;
			}
			list.Add(CreateStepModel("Capability0x6F", (StepKind)2, "the capability reply could not be read"));
			return ResolveReasonModel14String("AmdPboHandshakeCapabilityGateMissing", "The firmware capability reply is required and could not be read.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, null);
		}
		list.Add(CreateStepModel("ProtocolFamily", (StepKind)3, $"no production contract is registered for {reasonModel21.GetCSummitCPUMode()}"));
		return ResolveReasonModel14String("AmdPboHandshakeNoProductionContract", $"No production contract is registered for {reasonModel21.GetCSummitCPUMode()}; a representative read-only handshake for this class is required.", list, uInt32Manager3, reasonModel21, matisseMode, reasonKind, null);
		IL_07e2:
		((object[])obj7)[5] = obj11;
		((object[])obj7)[6] = "; scalar_multiplier=";
		float? nullable4 = uInt32Manager3.GetNullable16();
		if (nullable4.HasValue)
		{
			obj12 = nullable4.GetValueOrDefault().ToString();
			if (obj12 != null)
			{
				goto IL_081a;
			}
		}
		obj12 = "-";
		goto IL_081a;
	}

	private static ReasonModel14 ResolveReasonModel14String(string value, string text, IReadOnlyList<StepModel> items, UInt32Manager3 uInt32Manager3, ReasonModel21 reasonModel21, MatisseMode matisseMode, ReasonKind reasonKind, StateModelHelper.SubEntry subEntry)
	{
		ReasonModel14 reasonModel22 = new ReasonModel14();
		reasonModel22.Status = NotEvaluatedMode.FailedClosed;
		reasonModel22.SetText(value);
		reasonModel22.Reason = text;
		reasonModel22.SetCSummitCPUMode(reasonModel21.GetCSummitCPUMode());
		reasonModel22.SetRsmuG1Mode(reasonModel21.GetRsmuG1Mode());
		reasonModel22.SetMatisseMode(matisseMode);
		reasonModel22.SetReasonKind(reasonKind);
		reasonModel22.SetFlag(reasonModel21.Validate());
		reasonModel22.SetFlagBoolean(reasonModel21.GetFlag2());
		reasonModel22.SetUInt32(uInt32Manager3.GetNullable5());
		reasonModel22.SetUInt322(uInt32Manager3.GetNullable7());
		reasonModel22.SetSubEntry(subEntry);
		reasonModel22.SetUInt323(uInt32Manager3.GetNullable8());
		reasonModel22.SetUInt324(uInt32Manager3.GetNullable9());
		reasonModel22.SetFlag2(uInt32Manager3.GetNullable8().HasValue && CryptoHelper6.TryGetValueCSummitCPUMode(reasonModel21.GetCSummitCPUMode(), uInt32Manager3.GetNullable8().Value, out var _));
		reasonModel22.SetTextString(uInt32Manager3.GetUInt32Manager()?.GetText());
		reasonModel22.SetInt32(uInt32Manager3.GetUInt32Manager()?.GetNullable());
		reasonModel22.SetInt322(uInt32Manager3.GetNullable10());
		reasonModel22.SetInt323(uInt32Manager3.GetNullable11());
		reasonModel22.SetFlag5(uInt32Manager3.GetNullable12().GetValueOrDefault());
		reasonModel22.SetStepModel(items);
		return reasonModel22;
	}

	private static StepModel CreateStepModel(string value, StepKind stepKind, string text2)
	{
		StepModel stepModel = new StepModel();
		stepModel.Step = value;
		stepModel.SetStepKind(stepKind);
		stepModel.Detail = text2;
		return stepModel;
	}

	private static ReasonKind ResolveReasonKind(RsmuG1Mode rsmuG1Mode)
	{
		return rsmuG1Mode switch
		{
			RsmuG1Mode.RsmuG1 => (ReasonKind)1, 
			RsmuG1Mode.RsmuG2 => (ReasonKind)2, 
			RsmuG1Mode.RsmuApu => (ReasonKind)3, 
			RsmuG1Mode.RsmuG3 => (ReasonKind)4, 
			_ => (ReasonKind)0, 
		};
	}

	private static string FormatText(int? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X}";
	}

	internal static UInt32Manager3 ResolveUInt32Manager3(CpuNameModel cpuNameModel)
	{
		UInt32Manager3 uInt32Manager = new UInt32Manager3();
		uInt32Manager.SetInt32(cpuNameModel?.GetNullable());
		uInt32Manager.SetInt322(cpuNameModel?.GetNullable2());
		uInt32Manager.SetInt323(cpuNameModel?.GetNullable3());
		uInt32Manager.SetInt324(cpuNameModel?.GetNullable4());
		uInt32Manager.SetUInt32(cpuNameModel?.GetUInt32Manager()?.GetNullable6());
		uInt32Manager.SetInt64(cpuNameModel?.GetUInt32Manager()?.GetNullable5());
		uInt32Manager.SetUInt32Manager(cpuNameModel?.GetUInt32Manager2());
		UInt32Manager3 uInt32Manager2 = uInt32Manager;
		if (cpuNameModel != null && cpuNameModel.GetFlag())
		{
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager3 = cpuNameModel.GetUInt32Manager();
			if (uInt32Manager3 != null && uInt32Manager3.GetNullable3().GetValueOrDefault())
			{
				CSummitCPUMode cSummitCPUMode = CSummitCPUModeManager4Helper.ResolveCSummitCPUMode(cpuNameModel.GetMatisseMode());
				if (cSummitCPUMode == CSummitCPUMode.Unknown)
				{
					return uInt32Manager2;
				}
				return AmdHandshakeHelper.ResolveUInt32Manager3(uInt32Manager2, cSummitCPUMode);
			}
		}
		return uInt32Manager2;
	}
}
