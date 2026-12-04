using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class FamilyContractsHelper
{
	private static readonly IReadOnlyDictionary<(CSummitCPUMode, PptMode), PptModeManager> _readOnlyDictionary = GetReadOnlyDictionary();

	internal static IReadOnlyCollection<PptModeManager> GetReadOnlyCollection()
	{
		return (IReadOnlyCollection<PptModeManager>)(object)_readOnlyDictionary.Values.ToArray();
	}

	internal static bool CreateBoolean(CSummitCPUMode cSummitCPUMode, PptMode pptMode, out PptModeManager pptModeManager)
	{
		return _readOnlyDictionary.TryGetValue((cSummitCPUMode, pptMode), out pptModeManager);
	}

	internal static bool TryGetValue(CSummitCPUMode cSummitCPUMode, PptMode pptMode, out PptModeManager pptModeManager, out string text3)
	{
		if (cSummitCPUMode == CSummitCPUMode.Unknown)
		{
			pptModeManager = null;
			text3 = "CpuClassUnknown";
			return false;
		}
		if (!_readOnlyDictionary.TryGetValue((cSummitCPUMode, pptMode), out pptModeManager))
		{
			text3 = "FeatureNotInClassScope";
			return false;
		}
		text3 = null;
		return true;
	}

	internal static IReadOnlyList<PptModeManager> CreatePptModeManager(CSummitCPUMode cSummitCPUMode)
	{
		return _readOnlyDictionary.Values.Where((PptModeManager pptModeManager2) => pptModeManager2.GetCSummitCPUMode() == cSummitCPUMode).ToArray();
	}

	internal static bool CreateBooleanCSummitCPUMode(CSummitCPUMode cSummitCPUMode, PptMode pptMode)
	{
		return _readOnlyDictionary.ContainsKey((cSummitCPUMode, pptMode));
	}

	private static IReadOnlyDictionary<(CSummitCPUMode, PptMode), PptModeManager> GetReadOnlyDictionary()
	{
		List<PptModeManager> list = new List<PptModeManager>();
		CSummitCPUMode[] array = new CSummitCPUMode[2]
		{
			CSummitCPUMode.CRaphaelCPU,
			CSummitCPUMode.CGraniteCPU
		};
		for (int i = 0; i < array.Length; i++)
		{
			CSummitCPUMode cSummitCPUMode = array[i];
			cSummitCPUMode.ToString();
			bool flag = cSummitCPUMode == CSummitCPUMode.CRaphaelCPU;
			PptLimitMode pptLimitMode = PptLimitMode.PptLimit;
			PptLimitMode value = PptLimitMode.PptObserved;
			PptLimitMode pptLimitMode2 = PptLimitMode.TdcLimit;
			PptLimitMode value2 = PptLimitMode.TdcObserved;
			PptLimitMode pptLimitMode3 = PptLimitMode.ThermalLimit;
			PptLimitMode pptLimitMode4 = PptLimitMode.EdcLimit;
			PptModeManager pptModeManager5 = new PptModeManager();
			pptModeManager5.SetText("PPT.zen4_zen5_desktop");
			pptModeManager5.SetPptMode(PptMode.Ppt);
			pptModeManager5.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager5.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager5.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager5.SetUInt32(86u);
			pptModeManager5.SetUInt323(flag ? new uint?(203u) : null);
			pptModeManager5.SetHardwareSensorOption((HardwareSensorOption)0);
			pptModeManager5.SetTextString("mW");
			pptModeManager5.SetText2("W");
			pptModeManager5.SetSourceModel5(SourceModel5.CreateUInt32(327681u, "AOD descriptor 0x50001 supplies the PPT range; the class setter rejects an out-of-range value before the SMU write."));
			pptModeManager5.SetStateKind((StateKind)2);
			pptModeManager5.SetUInt32Manager2(CreateUInt32Manager2(5505284u, pptLimitMode, value));
			pptModeManager5.SetHardwareSensorOption2((HardwareSensorOption2)3);
			pptModeManager5.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager5.SetFlag(enabled: true);
			pptModeManager5.SetText5("PBO package power target. W -> mW conversion is the caller's job; the transport passes the value unchanged.");
			pptModeManager5.SetText4("Package-wide; no per-core selector.");
			list.Add(pptModeManager5);
			PptModeManager pptModeManager6 = new PptModeManager();
			pptModeManager6.SetText("TDC_VDD.zen4_zen5_desktop");
			pptModeManager6.SetPptMode(PptMode.Tdc);
			pptModeManager6.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager6.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager6.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager6.SetUInt32(87u);
			pptModeManager6.SetHardwareSensorOption((HardwareSensorOption)0);
			pptModeManager6.SetTextString("mA");
			pptModeManager6.SetText2("A");
			pptModeManager6.SetSourceModel5(SourceModel5.CreateUInt32(327682u, "AOD descriptor 0x50002 supplies min/max for TDC."));
			pptModeManager6.SetStateKind((StateKind)2);
			pptModeManager6.SetUInt32Manager2(CreateUInt32Manager2(5505284u, pptLimitMode2, value2));
			pptModeManager6.SetHardwareSensorOption2((HardwareSensorOption2)3);
			pptModeManager6.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager6.SetFlag(enabled: true);
			pptModeManager6.SetText5("Sustained current limit. A -> mA conversion is the caller's job.");
			pptModeManager6.SetText4("Package-wide; no per-core selector.");
			list.Add(pptModeManager6);
			PptModeManager pptModeManager7 = new PptModeManager();
			pptModeManager7.SetText("EDC_VDD.zen4_zen5_desktop");
			pptModeManager7.SetPptMode(PptMode.Edc);
			pptModeManager7.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager7.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager7.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager7.SetUInt32(88u);
			pptModeManager7.SetHardwareSensorOption((HardwareSensorOption)0);
			pptModeManager7.SetTextString("mA");
			pptModeManager7.SetText2("A");
			pptModeManager7.SetSourceModel5(SourceModel5.CreateUInt32(327683u, "AOD descriptor 0x50003 supplies min/max for EDC."));
			pptModeManager7.SetStateKind((StateKind)2);
			pptModeManager7.SetUInt32Manager2(CreateUInt32Manager2(5505284u, pptLimitMode4, PptLimitMode.EdcObserved));
			pptModeManager7.SetHardwareSensorOption2((HardwareSensorOption2)3);
			pptModeManager7.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager7.SetFlag(enabled: true);
			pptModeManager7.SetText5("Peak current limit. A -> mA conversion is the caller's job.");
			pptModeManager7.SetText4("Package-wide; no per-core selector.");
			list.Add(pptModeManager7);
			PptModeManager pptModeManager8 = new PptModeManager();
			pptModeManager8.SetText("THM_LIMIT.zen4_zen5_desktop");
			pptModeManager8.SetPptMode(PptMode.PboThermalLimit);
			pptModeManager8.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager8.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager8.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager8.SetUInt32(89u);
			pptModeManager8.SetHardwareSensorOption((HardwareSensorOption)1);
			pptModeManager8.SetTextString("degC");
			pptModeManager8.SetText2("C");
			pptModeManager8.SetSourceModel5(SourceModel5.CreateString("The upper bound is the fused/capability-derived maximum held in the CPU object, not a constant."));
			pptModeManager8.SetStateKind((StateKind)0);
			pptModeManager8.SetUInt32Manager2(CreateUInt32Manager2(5505284u, pptLimitMode3, PptLimitMode.Tctl));
			pptModeManager8.SetHardwareSensorOption2((HardwareSensorOption2)3);
			pptModeManager8.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager8.SetFlag(enabled: true);
			pptModeManager8.SetText5("PBO thermal limit in whole degrees Celsius. Reachable on the anchor where 0x6F bit 0 is CLEAR, so no 0x6F gate is recorded.");
			pptModeManager8.SetText4("Package-wide; no per-core selector.");
			list.Add(pptModeManager8);
			PptModeManager pptModeManager9 = new PptModeManager();
			pptModeManager9.SetText("PBO_SCALAR.z4_multiplier");
			pptModeManager9.SetPptMode(PptMode.PboScalarMultiplier);
			pptModeManager9.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager9.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager9.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager9.SetUInt32(91u);
			pptModeManager9.SetUInt322(109u);
			pptModeManager9.SetHardwareSensorOption((HardwareSensorOption)2);
			pptModeManager9.SetTextString("multiplier x 100");
			pptModeManager9.SetText2("x");
			pptModeManager9.SetSourceModel5(SourceModel5.Create(100u, 1000u, 100u, "The AOD descriptor enumerates {100..1000}; the boolean enable/disable preset is the same domain, not a separate contract."));
			pptModeManager9.SetStateKind((StateKind)3);
			pptModeManager9.SetUInt32Manager2(null);
			pptModeManager9.SetHardwareSensorOption2((HardwareSensorOption2)0);
			pptModeManager9.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager9.SetFlag(enabled: true);
			pptModeManager9.SetFlag2(enabled: true);
			pptModeManager9.SetText5("PBO scalar multiplier as an IEEE float readback (opcode 0x6D). There is no separate enable opcode.");
			pptModeManager9.SetText4("Package-wide; no per-core selector.");
			list.Add(pptModeManager9);
			PptModeManager pptModeManager10 = new PptModeManager();
			pptModeManager10.SetText("PBO_BOOST_OVERRIDE.zen4_zen5_smu");
			pptModeManager10.SetPptMode(PptMode.PboBoostOverride);
			pptModeManager10.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager10.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager10.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager10.SetUInt32(112u);
			pptModeManager10.SetUInt322(110u);
			pptModeManager10.SetHardwareSensorOption((HardwareSensorOption)4);
			pptModeManager10.SetTextString("MHz (absolute)");
			pptModeManager10.SetText2("MHz");
			pptModeManager10.SetSourceModel5(SourceModel5.CreateUInt32(131126u, "AOD descriptor 0x20036 supplies min/max/step; the class setter also validates against the CPU FMax base field."));
			pptModeManager10.SetStateKind((StateKind)3);
			pptModeManager10.SetUInt32Manager2(null);
			pptModeManager10.SetHardwareSensorOption2((HardwareSensorOption2)0);
			pptModeManager10.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager10.SetFlag(enabled: true);
			pptModeManager10.SetFlag2(enabled: true);
			pptModeManager10.SetText5("PBO max CPU boost clock override. The wire value is an ABSOLUTE FMax ceiling; the user-facing value is the delta over the captured baseline FMax.");
			pptModeManager10.SetText4("Package-wide; no per-core selector.");
			pptModeManager10.SetText3(null);
			list.Add(pptModeManager10);
			PptModeManager pptModeManager11 = new PptModeManager();
			pptModeManager11.SetText("MANUAL_OC_FREQ_PER_CORE.zen4_zen5");
			pptModeManager11.SetPptMode(PptMode.ManualOcFreqPerCore);
			pptModeManager11.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager11.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager11.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager11.SetUInt32(96u);
			pptModeManager11.SetHardwareSensorOption((HardwareSensorOption)3);
			pptModeManager11.SetTextString("MHz");
			pptModeManager11.SetText2("MHz");
			pptModeManager11.SetSourceModel5(SourceModel5.Create(600u, 8000u, 1u, "The class setter rejects mhz-600 > 0x1CE8, so the inclusive bound is 8000 MHz."));
			pptModeManager11.SetStateKind((StateKind)1);
			pptModeManager11.SetUInt32Manager2(null);
			pptModeManager11.SetHardwareSensorOption2((HardwareSensorOption2)0);
			pptModeManager11.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager11.SetFlag(enabled: false);
			pptModeManager11.SetText3("ManualPerCoreOverclockIsNotThePboBoostOverride");
			pptModeManager11.SetText5("Manual fixed per-core frequency. It is NOT the PBO boost override and must never be used to implement one.");
			pptModeManager11.SetText4("Packed (physical_ccd << 28) | (node_key << 20) | MHz; guarded by die == 0 and node <= 7.");
			list.Add(pptModeManager11);
			PptModeManager pptModeManager12 = new PptModeManager();
			pptModeManager12.SetText("CO_ALL.zen4_zen5");
			pptModeManager12.SetPptMode(PptMode.CurveOptimizerAllCore);
			pptModeManager12.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager12.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager12.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager12.SetUInt32(7u);
			pptModeManager12.SetUInt322(213u);
			pptModeManager12.SetHardwareSensorOption((HardwareSensorOption)6);
			pptModeManager12.SetTextString("CO counts");
			pptModeManager12.SetText2("step");
			pptModeManager12.SetSourceModel5(SourceModel5.CreateUInt32(327690u, "AOD descriptor 0x5000A supplies min/max; the range is provider derived, not a constant."));
			pptModeManager12.SetStateKind((StateKind)3);
			pptModeManager12.SetUInt32Manager2(null);
			pptModeManager12.SetHardwareSensorOption2((HardwareSensorOption2)3);
			pptModeManager12.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager12.SetFlag(enabled: true);
			pptModeManager12.SetText5("All-core Curve Optimizer margin; the setter negates the user margin before the write.");
			pptModeManager12.SetText4("All active cores; the effect is verified per core with 0xD5.");
			list.Add(pptModeManager12);
			PptModeManager pptModeManager13 = new PptModeManager();
			pptModeManager13.SetText("CO_CORE.zen4_zen5");
			pptModeManager13.SetPptMode(PptMode.CurveOptimizerPerCore);
			pptModeManager13.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager13.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager13.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager13.SetUInt32(6u);
			pptModeManager13.SetUInt322(213u);
			pptModeManager13.SetHardwareSensorOption((HardwareSensorOption)5);
			pptModeManager13.SetTextString("signed 16-bit margin");
			pptModeManager13.SetText2("step");
			pptModeManager13.SetSourceModel5(SourceModel5.CreateUInt32(327690u, "AOD descriptor 0x5000A supplies min/max; the 16-bit field is the transport width, not the permitted range."));
			pptModeManager13.SetStateKind((StateKind)3);
			pptModeManager13.SetUInt32Manager2(null);
			pptModeManager13.SetHardwareSensorOption2((HardwareSensorOption2)3);
			pptModeManager13.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager13.SetFlag(enabled: true);
			pptModeManager13.SetText5("Per-core Curve Optimizer margin packed with the physical (ccd, core) selector.");
			pptModeManager13.SetText4("selector = (physical_ccd << 28) | (core_within_ccd << 20) | uint16(margin); bits [19:16] are reserved and observed zero.");
			list.Add(pptModeManager13);
			PptModeManager pptModeManager14 = new PptModeManager();
			pptModeManager14.SetText("CO_CCD.zen4_zen5");
			pptModeManager14.SetPptMode(PptMode.CurveOptimizerPerCcd);
			pptModeManager14.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager14.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager14.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager14.SetUInt32(6u);
			pptModeManager14.SetUInt322(213u);
			pptModeManager14.SetHardwareSensorOption((HardwareSensorOption)5);
			pptModeManager14.SetTextString("signed 16-bit margin");
			pptModeManager14.SetText2("step");
			pptModeManager14.SetSourceModel5(SourceModel5.CreateUInt32(327690u, "Inherits the per-core range from AOD descriptor 0x5000A."));
			pptModeManager14.SetStateKind((StateKind)3);
			pptModeManager14.SetUInt32Manager2(null);
			pptModeManager14.SetHardwareSensorOption2((HardwareSensorOption2)0);
			pptModeManager14.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager14.SetFlag(enabled: true);
			pptModeManager14.SetFlagBoolean(enabled: true);
			pptModeManager14.SetText5("No dedicated per-CCD firmware opcode exists: the operation is a host-side loop over the per-core setter (0x06). The loop is not atomic and is verified per core.");
			pptModeManager14.SetText4("Iterates every active core of the CCD; a partial failure leaves a partially applied state.");
			list.Add(pptModeManager14);
			PptModeManager pptModeManager15 = new PptModeManager();
			pptModeManager15.SetText("CO_READ.zen4_zen5");
			pptModeManager15.SetPptMode(PptMode.CurveOptimizerReadback);
			pptModeManager15.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager15.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager15.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager15.SetUInt322(213u);
			pptModeManager15.SetHardwareSensorOption((HardwareSensorOption)5);
			pptModeManager15.SetTextString("signed 16-bit margin");
			pptModeManager15.SetText2("step");
			pptModeManager15.SetSourceModel5(SourceModel5.Create2("A getter has no range of its own."));
			pptModeManager15.SetStateKind((StateKind)0);
			pptModeManager15.SetHardwareSensorOption2((HardwareSensorOption2)2);
			pptModeManager15.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager15.SetFlag(enabled: true);
			pptModeManager15.SetText5("Reads the ACTIVE firmware state, so it reflects a runtime override. A persistent JSON cache is not a readback.");
			pptModeManager15.SetText4("selector = (physical_ccd << 28) | (core << 20); the reply's low 16 bits are the signed margin. A failing core must be reported as unknown, never as zero.");
			list.Add(pptModeManager15);
			PptModeManager pptModeManager16 = new PptModeManager();
			pptModeManager16.SetText("GFX_CURVE_OPTIMIZER.zen4_zen5");
			pptModeManager16.SetPptMode(PptMode.GfxCurveOptimizer);
			pptModeManager16.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager16.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager16.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager16.SetUInt32(167u);
			pptModeManager16.SetUInt322(215u);
			pptModeManager16.SetHardwareSensorOption((HardwareSensorOption)7);
			pptModeManager16.SetTextString("signed margin");
			pptModeManager16.SetText2("step");
			pptModeManager16.SetSourceModel5(SourceModel5.CreateUInt32(327696u, "AOD descriptor 0x50010 supplies the iGPU PSM margin range."));
			pptModeManager16.SetStateKind((StateKind)3);
			pptModeManager16.SetHardwareSensorOption2((HardwareSensorOption2)1);
			pptModeManager16.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager16.SetFlag(enabled: true);
			pptModeManager16.SetText5("GFX (iGPU) Curve Optimizer. It is NOT Curve Shaper; the earlier Curve Shaper attribution of 0xA7/0xD7 is superseded.");
			pptModeManager16.SetText4("iGPU-wide.");
			list.Add(pptModeManager16);
			PptModeManager pptModeManager17 = new PptModeManager();
			pptModeManager17.SetText("EXPO_STATUS_GET.zen4_zen5");
			pptModeManager17.SetPptMode(PptMode.ExpoStatus);
			pptModeManager17.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager17.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager17.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager17.SetUInt322(53u);
			pptModeManager17.SetHardwareSensorOption((HardwareSensorOption)7);
			pptModeManager17.SetTextString("status");
			pptModeManager17.SetText2("status");
			pptModeManager17.SetSourceModel5(SourceModel5.Create2("A status getter has no range."));
			pptModeManager17.SetStateKind((StateKind)0);
			pptModeManager17.SetHardwareSensorOption2((HardwareSensorOption2)2);
			pptModeManager17.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager17.SetFlag(enabled: true);
			pptModeManager17.SetText5("EXPO active when (reply & 0xF) == 2. No bit-24 clause exists in the reference implementation.");
			pptModeManager17.SetText4("Memory subsystem.");
			list.Add(pptModeManager17);
			PptModeManager pptModeManager18 = new PptModeManager();
			pptModeManager18.SetText("CAP_PROBE.0x6F_init");
			pptModeManager18.SetPptMode(PptMode.FirmwareCapabilityProbe);
			pptModeManager18.SetCSummitCPUMode(cSummitCPUMode);
			pptModeManager18.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
			pptModeManager18.SetRsmuMode(RsmuMode.Rsmu);
			pptModeManager18.SetUInt322(111u);
			pptModeManager18.SetHardwareSensorOption((HardwareSensorOption)7);
			pptModeManager18.SetTextString("capability bitfield");
			pptModeManager18.SetText2("bitfield");
			pptModeManager18.SetSourceModel5(SourceModel5.Create2("A bitfield has no numeric range."));
			pptModeManager18.SetStateKind((StateKind)0);
			pptModeManager18.SetHardwareSensorOption2((HardwareSensorOption2)2);
			pptModeManager18.SetCSummitCPUModeManager3(GetCSummitCPUModeManager3());
			pptModeManager18.SetFlag(enabled: true);
			pptModeManager18.SetText5("Capability bitfield read from the SMN argument register. CRaphaelCPU sends no argument; CGraniteCPU sends arg 0.");
			pptModeManager18.SetText4("Per-boot firmware state.");
			list.Add(pptModeManager18);
		}
		PptModeManager pptModeManager19 = new PptModeManager();
		pptModeManager19.SetText("CURVE_SHAPER.zen5_granite");
		pptModeManager19.SetPptMode(PptMode.CurveShaper);
		pptModeManager19.SetCSummitCPUMode(CSummitCPUMode.CGraniteCPU);
		pptModeManager19.SetRsmuG1Mode(RsmuG1Mode.RsmuG2);
		pptModeManager19.SetRsmuMode(RsmuMode.Rsmu);
		pptModeManager19.SetUInt32(166u);
		pptModeManager19.SetUInt322(132u);
		pptModeManager19.SetHardwareSensorOption((HardwareSensorOption)7);
		pptModeManager19.SetTextString("margin bytes");
		pptModeManager19.SetText2("step");
		pptModeManager19.SetSourceModel5(SourceModel5.CreateUInt32(131161u, "AOD descriptor 0x20059 is the Curve Shaper margin descriptor."));
		pptModeManager19.SetStateKind((StateKind)4);
		pptModeManager19.SetHardwareSensorOption2((HardwareSensorOption2)0);
		CSummitCPUModeManager3 cSummitCPUModeManager = new CSummitCPUModeManager3();
		cSummitCPUModeManager.SetCSummitCPUMode(new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(CSummitCPUMode.CGraniteCPU));
		cSummitCPUModeManager.SetString(new BoosterX.Core.SingleItemReadOnlyList<string>("device.dll 3.1.1.5502"));
		cSummitCPUModeManager.SetString2(Array.Empty<string>());
		pptModeManager19.SetCSummitCPUModeManager3(cSummitCPUModeManager);
		pptModeManager19.SetFlag(enabled: false);
		pptModeManager19.SetText3("DeferredNoHardwareRunAndUnprovenZen5MarginUnit");
		pptModeManager19.SetText5("Known future feature. The wire pair is proven to exist; the margin-byte unit on Zen5 silicon is not.");
		pptModeManager19.SetText4("Per frequency tier.");
		list.Add(pptModeManager19);
		CSummitCPUModeManager3 cSummitCPUModeManager2 = new CSummitCPUModeManager3();
		cSummitCPUModeManager2.SetCSummitCPUMode(new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(CSummitCPUMode.CStormPeakCPU));
		cSummitCPUModeManager2.SetString(new BoosterX.Core.SingleItemReadOnlyList<string>("device.dll 3.1.1.5502"));
		cSummitCPUModeManager2.SetString2(Array.Empty<string>());
		CSummitCPUModeManager3 cSummitCPUModeManager3 = cSummitCPUModeManager2;
		PptMode[] array2 = new PptMode[1] { PptMode.FirmwareCapabilityProbe };
		foreach (PptMode pptMode in array2)
		{
			PptModeManager pptModeManager20 = list.FirstOrDefault((PptModeManager pptModeManager4) => pptModeManager4.GetCSummitCPUMode() == CSummitCPUMode.CRaphaelCPU && pptModeManager4.GetPptMode() == pptMode);
			if (pptModeManager20 != null)
			{
				list.Add(ResolvePptModeManager2(pptModeManager20, CSummitCPUMode.CStormPeakCPU, cSummitCPUModeManager3));
			}
		}
		AddEntry(list);
		Dictionary<(CSummitCPUMode, PptMode), PptModeManager> dictionary = new Dictionary<(CSummitCPUMode, PptMode), PptModeManager>();
		foreach (PptModeManager item in list)
		{
			if (item != null)
			{
				if (dictionary.ContainsKey((item.GetCSummitCPUMode(), item.GetPptMode())))
				{
					throw new InvalidOperationException("Duplicate AMD protocol contract registration: " + item.GetText9() + ".");
				}
				dictionary[(item.GetCSummitCPUMode(), item.GetPptMode())] = item;
			}
		}
		return dictionary;
	}

	private static void AddEntry(List<PptModeManager> items)
	{
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCatslePeakCPU, PptMode.Ppt, 83u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00021ec0.txt; sha256=accd353e4a5142384f891b435911bbc42a528945f4c6dc81fe90bbcdfa6ee532", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x74b != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCatslePeakCPU, PptMode.Tdc, 84u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00021e60.txt; sha256=40cda23325b7e607dfe3e7d27894b73d479e8cd01ce2d8a9639f8644f5cd1ec4", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x74b != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCatslePeakCPU, PptMode.Edc, 85u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00021e00.txt; sha256=97718748b4bc4f0b5afb9f05dcefae830276a3733c66123517df906d7b38e7d7", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x74b != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCatslePeakCPU, PptMode.PboThermalLimit, 86u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00021f20.txt; sha256=75afbede8d581dc798b58a8112a15439191f5bb871c29dfbb5a757c5b4cc3bf3", "{\"kind\":\"thermal_upper_bound\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"range\":\"uint32(input) <= uint32(CPU+0x754)\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCatslePeakCPU, PptMode.PboScalarMultiplier, 88u, 108u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00020f50.txt; sha256=7f07e3a6d12faadd743c46062aae5703ab6a1c729c4af5cf27591b98eddf094b; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00020df0.txt; getter_sha256=e05191c7069dbea8a29864179c4a68dd0b0b5c6b8e114732740475b709cf7fbd", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"byte CPU+0x74b !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCezanneCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000273f0.txt; sha256=aecdf42cd9103ea6dfc01b407fa33842a7d2a5c8765cb4e7d67fbbf13f514cac", "{\"kind\":\"ungated_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCezanneCPU, PptMode.PboScalarMultiplier, 63u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00026740.txt; sha256=c51f1cf472c9dd8bd6cc1ca3934d3bfb493e40acda6d005b2dc18b887a6d6a24; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000265d0.txt; getter_sha256=b9d6f6346fcfae73c2a1849f6ff8c35d4f4b297526343a5ae89087db589c26b1", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e67d4 !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0 AND (byte CPU+0x79c==0 OR scaled<0x12d); then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCezanneCPU, PptMode.CurveOptimizerAllCore, 177u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), -30, 0, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00027750.txt; sha256=335b0f93d3c38310c7511df23164fa574658cbf4f5ad4086a5f6b608f426007b", "{\"kind\":\"co_all_negative30\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e67d4 != 0\",\"zero_argument\":\"Explicit write-enable=1; zero is written if gate/range allows\",\"range\":[-30,0],\"range_expression\":\"uint16(int16(input)+30) < 31\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCezanneCPU, PptMode.CurveOptimizerPerCore, 82u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), -30, 0, flag9: false, flag10: true, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000277e0.txt; sha256=152941a0a90544732d14f8c32b161023ef57ec1c67838a64204fc7487fd82ec8", "{\"kind\":\"co_core_apu\",\"gate\":\"DAT_1800e67d4 !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"success\":0,\"transport_failure\":-1,\"margin_encoding\":\"uint16 bit pattern in bits0..15; no sign extension into selector fields\",\"transport\":\"Explicit write1/read0; zero argument is written\",\"readback\":\"No post-write query; success does not establish applied firmware state\",\"active_core_check\":\"No enabled-core mask check in wrapper; index bound does not prove target core exists\",\"margin_range\":[-30,0],\"range_expression\":\"uint16(uint16(margin)+30)<31\",\"core_range\":[0,7],\"ccd_range\":\"CCD index must equal0\",\"input_wire_transform\":\"(coreIndex<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CCezanneCPU, PptMode.CurveOptimizerReadback, null, 195u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00027890.txt; sha256=76e248aaf4c43af2ea2f000a76fa599431bb5b35cdc33efefd979363dd3cd38b", "{\"kind\":\"co_read_plain_core\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing enumerated core index, skipping inactive cores\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"all returned values zero\",\"1\":\"equal nonzero values\",\"2\":\"unequal values\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"Wrapper attempts first-element access after loop without proving a value was appended; caller must ensure nonempty complete topology\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\"],\"gate\":\"No local CO support-byte test\",\"selector\":\"Unpacked physical core index (not core<<20)\",\"enumeration\":\"core=0..uint32(CPU+0x76c)-1; active mask from vtable slot0x1E0 for CCD0\",\"failure\":\"Mask-helper or transport error propagated\",\"success\":0}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.Ppt, 83u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002dba0.txt; sha256=9a428a27153a897adc8456e674903191a8eaa4a2377d41f21102fe6813fba020", "{\"kind\":\"global_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"DAT_1800e67f2 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.Tdc, 84u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002db40.txt; sha256=0788702cad28f72d85c65abd09c5a0ca0609995669d4914fa3692dcd055c4b67", "{\"kind\":\"global_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"DAT_1800e67f2 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.Edc, 85u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002dae0.txt; sha256=f5201a73287145836b94bed2bb311f659ac5daeca21faee995fc0dd2cb982e15", "{\"kind\":\"global_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"DAT_1800e67f2 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.PboThermalLimit, 86u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002dc00.txt; sha256=bd9ca36fd7106cd706a9bd05430ce2de1bd866f30fb073ccd7b09791bdf4e2e7", "{\"kind\":\"thermal_upper_bound\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"range\":\"uint32(input) <= uint32(CPU+0x728)\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.PboScalarMultiplier, 88u, 108u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002cbc0.txt; sha256=37e43c0da12e65bbaa797015a9d143b029a153e107f2fc7a898cb469b8fa9bc0; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002ca60.txt; getter_sha256=96abc36c852d6ae8733d342cc35b31988bf271f3dd2e53c076c40a1f65ef99b6", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e67f2 !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.CurveOptimizerAllCore, 11u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002e0c0.txt; sha256=578e93fc134c80442829bc0d4eb16d4bd029382420cddec1f15c207949eb62ef", "{\"kind\":\"co_all_unbounded_local\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e67f2 != 0\",\"zero_argument\":\"Explicit write-enable=1; zero is written if gate/range allows\",\"range\":\"No local numeric bound. Typed int16 input does not prove the firmware legal domain\",\"restore_condition\":\"Legal firmware range must be established before using this setter for restoration\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.CurveOptimizerPerCore, 10u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002e130.txt; sha256=474d9a90c50715ba1c795fef1f5df8b53a75a27485273da7c7e6e9c592f4d060", "{\"kind\":\"co_core_chagall\",\"gate\":\"DAT_1800e67f2 !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"success\":0,\"transport_failure\":-1,\"margin_encoding\":\"uint16 bit pattern in bits0..15; no sign extension into selector fields\",\"transport\":\"Explicit write1/read0; zero argument is written\",\"readback\":\"No post-write query; success does not establish applied firmware state\",\"active_core_check\":\"No enabled-core mask check in wrapper; index bound does not prove target core exists\",\"margin_range\":\"No local numeric margin validation; does not establish full int16 firmware domain\",\"core_range\":[0,7],\"ccd_range\":\"Exact logical map membership\",\"topology\":\"Lookup logicalCCD in tree CPU+0x870, then require physicalCCD membership in tree CPU+0x880; key ushort+0x1A, first value ushort+0x1C\",\"input_wire_transform\":\"(physicalCCD<<28)|(coreIndex<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CChagallCPU, PptMode.CurveOptimizerReadback, null, 124u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0002e270.txt; sha256=14cf2b597b3059db2d24871d48cf78fa4af43332576e4d8b7f6fedebd247553f", "{\"kind\":\"co_read_mapped_ccd\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing logicalCCD, then increasing active core0..7; flat vector carries no explicit identity tags\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"uniform zero\",\"1\":\"uniform nonzero\",\"2\":\"unequal values within a CCD\",\"3\":\"uniform values within CCDs but different first values across CCDs\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"No guard before dereferencing first per-CCD vector after normal loop completion; zero CCD count or no selected cores cannot be accepted as a valid snapshot\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\",\"Validate vector identity/count independently even when return status is0\"],\"gate\":\"No local CO support-byte test\",\"enumeration\":\"logicalCCD=0..DAT_1800e69f4-1, active core mask from slot0x1E0, core0..7\",\"selector\":\"(physicalCCD<<28)|(core<<20)\",\"success\":0,\"failure\":\"Mask/transport failures propagate; partial prefix remains\",\"physical_mapping\":\"Lookup uint16 logicalCCD key in tree at CPU+0x870; key at node+0x1A, physicalCCD value at node+0x1C\",\"mapping_failure\":\"Missing map entry exits via cleanup with status from successful mask call (0), possibly empty/partial vector; status alone cannot prove completeness\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CColfaxCPU, PptMode.Ppt, 88u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00036730.txt; sha256=959bf15c84e6e8a8c76c7317bcd8e10f16366cf1d85eeb020cdf2cf09b836f55", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x762 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CColfaxCPU, PptMode.Tdc, 107u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000366d0.txt; sha256=3baa2fa63bc3c9acdb738867688f5c03e07c195d6cec2abeb83bf0a99d929a59", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x762 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CColfaxCPU, PptMode.Edc, 108u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00036610.txt; sha256=6457b2364995e1df28a21a5790a0203f5681c8613e7b39a6062c39b8c31d1270", "{\"kind\":\"edc_loop\",\"success\":0,\"failure\":-1,\"input_wire_transform\":\"low32(input) unchanged\",\"physical_units\":\"Requires producer/consumer evidence\",\"readback\":\"No applied-value query\",\"gate\":\"byte CPU+0x762!=0\",\"gate_failure\":4,\"sequence\":\"For i=0..uint32(CPU+0x650)-1 use SMU instance uint32(CPU+0x788+4*i)\",\"atomic\":false,\"rollback\":\"None; stop on first failed instance\",\"empty_count\":\"Returns0 without a write\",\"zero_argument\":\"Argument-sentinel helper skips input write for0\",\"range\":\"No local numeric bounds\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CColfaxCPU, PptMode.PboScalarMultiplier, 111u, null, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00035060.txt; sha256=ec68691754ff92016beb1de33f9b25d526ca558ad3968a8059ed7bd966210257", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"byte CPU+0x762 !=0\",\"input_range\":[1,7],\"aod_validation\":\"None\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackan2CPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042b80.txt; sha256=9d521a04d1d25d274d765d8e866cfe595daf03125d5288601af5981ca21dd94f", "{\"kind\":\"thermal_bounded\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x728)\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"When param8!=0, write param9 including literal zero\",\"gate\":\"No local support gate\",\"range_failure\":1}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackan2CPU, PptMode.PboScalarMultiplier, 62u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000426c0.txt; sha256=53902c863187ff2e9d39f303e4bda6234f2dbb37fee89a89c57b954cfd0a08c5; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042550.txt; getter_sha256=b74f198a83fb03ada9cca6f0c78a6575ff2816aa69fdee5d55e91f9ceecb6589", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e6a1b !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"1<=input<=(byte CPU+0x730!=0 ? 10 : 4); then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackan2CPU, PptMode.CurveOptimizerAllCore, 93u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: true, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042090.txt; sha256=d5538f8b9664b0b35e45df8dd7fe30e468befbb9fdfd38b025928142e103963e", "{\"kind\":\"co_all_aod_unsigned16\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(uint16(input)); zero extension\",\"gate\":\"DAT_1800e6a1b != 0\",\"range\":\"DAT_1800e6fa0 <= -int16(input) <= DAT_1800e6fa4 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e6fa0\",\"max\":\"DAT_1800e6fa4\",\"step_cache\":\"DAT_1800e6fa8\",\"refresh_condition\":\"DAT_1800e6fa8 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackan2CPU, PptMode.CurveOptimizerPerCore, 83u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: true, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042180.txt; sha256=dc48a282d09a2cb94f7cdd752828ed535a19b367499003152dbbeb6949382104", "{\"kind\":\"co_core_aod_krackan\",\"gate\":\"DAT_1800e6a1b !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e6fa8 ==0\",\"min\":\"DAT_1800e6fa0\",\"max\":\"DAT_1800e6fa4\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"ccd_range\":\"int16(CCD input)==0\",\"core_range\":[0,7],\"validation_order\":\"support, metadata, bounds/index, transport\",\"input_wire_transform\":\"(coreIndex<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackan2CPU, PptMode.CurveOptimizerReadback, null, 94u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042280.txt; sha256=bda2f6ecc747844c9497687585af30a3c506c0af33b08dc73692eeb2c02b5807", "{\"kind\":\"co_read_krackan\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing enumerated core index, skipping inactive cores\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"all returned values zero\",\"1\":\"equal nonzero values\",\"2\":\"unequal values\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"Wrapper attempts first-element access after loop without proving a value was appended; caller must ensure nonempty complete topology\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\"],\"gate\":\"No local CO support-byte test\",\"active_mask\":\"DAT_1800e7154\",\"enumeration\":\"indices0..7\",\"selector\":\"index<<20\",\"failure\":\"Initial status-1; latest SMU helper result saved in R15D\",\"success\":\"0 after at least one successful query\",\"decompiler_correction\":\"unaff_R15D is not uninitialized: machine code MOV R15D,-1 then MOV R15D,EAX after helper\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackanCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042b80.txt; sha256=9d521a04d1d25d274d765d8e866cfe595daf03125d5288601af5981ca21dd94f", "{\"kind\":\"thermal_bounded\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x728)\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"When param8!=0, write param9 including literal zero\",\"gate\":\"No local support gate\",\"range_failure\":1}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackanCPU, PptMode.PboScalarMultiplier, 62u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000489d0.txt; sha256=db165159eb27b4181809fe2692929cd4cf7eef87f5404a0446bbffff927dbbea; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00042550.txt; getter_sha256=b74f198a83fb03ada9cca6f0c78a6575ff2816aa69fdee5d55e91f9ceecb6589", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e6bce !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"1<=input<=(byte CPU+0x730!=0 ? 10 : 4); then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackanCPU, PptMode.CurveOptimizerAllCore, 93u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: true, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00048500.txt; sha256=0c5d5596e9f7de6e19c955e14e98887780348e0d0942e4b2ac20af76dac0560d", "{\"kind\":\"co_all_aod_unsigned16\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(uint16(input)); zero extension\",\"gate\":\"DAT_1800e6bce != 0\",\"range\":\"DAT_1800e7330 <= -int16(input) <= DAT_1800e7334 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e7330\",\"max\":\"DAT_1800e7334\",\"step_cache\":\"DAT_1800e7338\",\"refresh_condition\":\"DAT_1800e7338 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackanCPU, PptMode.CurveOptimizerPerCore, 83u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: true, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000485f0.txt; sha256=86c461169fa6b943ca738536c334056c61668cca3f3fb5b20642e49f4a12855b", "{\"kind\":\"co_core_aod_krackan\",\"gate\":\"DAT_1800e6bce !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e7338 ==0\",\"min\":\"DAT_1800e7330\",\"max\":\"DAT_1800e7334\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"ccd_range\":\"int16(CCD input)==0\",\"core_range\":[0,7],\"validation_order\":\"support, metadata, bounds/index, transport\",\"input_wire_transform\":\"(coreIndex<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CKrackanCPU, PptMode.CurveOptimizerReadback, null, 94u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000486f0.txt; sha256=4fa0150143159968abc6f6f575a6814e2162150002f1c69e1421a7db2e1345b6", "{\"kind\":\"co_read_krackan\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing enumerated core index, skipping inactive cores\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"all returned values zero\",\"1\":\"equal nonzero values\",\"2\":\"unequal values\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"Wrapper attempts first-element access after loop without proving a value was appended; caller must ensure nonempty complete topology\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\"],\"gate\":\"No local CO support-byte test\",\"active_mask\":\"DAT_1800e74e4\",\"enumeration\":\"indices0..7\",\"selector\":\"index<<20\",\"failure\":\"Initial status-1; latest SMU helper result saved in R15D\",\"success\":\"0 after at least one successful query\",\"decompiler_correction\":\"unaff_R15D is not uninitialized: machine code MOV R15D,-1 then MOV R15D,EAX after helper\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CMatisseCPU, PptMode.Ppt, 83u, null, (HardwareSensorOption)0, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00050c00.txt; sha256=9b3412f510e0a9385959f150bccea3ac739ec464d5d00e2684bed2fd4e9e4b64", "{\"kind\":\"ungated_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CMatisseCPU, PptMode.Tdc, 84u, null, (HardwareSensorOption)0, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00050bb0.txt; sha256=1d0eb38e9e013fb17752d46da6fc3006780b3938f272b3cabfc07c411d4b2e3e", "{\"kind\":\"ungated_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CMatisseCPU, PptMode.Edc, 85u, null, (HardwareSensorOption)0, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00050b60.txt; sha256=3c1a34909c96a2502897fdf6c7bd75a3be0c3581fe1ef70b9f5582a2110e3811", "{\"kind\":\"ungated_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CMatisseCPU, PptMode.PboThermalLimit, 86u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00051c30.txt; sha256=0ae6898af38e9b603a1d3b9e6bd2b26ee0967fe4358fce90d8a5997adcad320d", "{\"kind\":\"thermal_upper_bound\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"range\":\"uint32(input) <= uint32(CPU+0x76c)\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CMatisseCPU, PptMode.PboScalarMultiplier, 88u, 108u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00050e00.txt; sha256=a13794d0869c3d4e1b25c963e5d38853d8ee0453d6b879eb77404fb7bf6f068d; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00050ca0.txt; getter_sha256=799af74022bfb69ef399d3f9cc275f14657e2361cf6590b9747073a8f33eea5e", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"byte CPU+0x751 !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPhoenixCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00056b10.txt; sha256=7afd51dbbccf2ff00cf0c92a362c131d2a64c5dc3374a4e394fbc9aa2841a908", "{\"kind\":\"thermal_bounded_legacy_transport\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x778)\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPhoenixCPU, PptMode.PboScalarMultiplier, 62u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00055f00.txt; sha256=794c38a27623bcf7d1ce05326c367d64b23b609f7f0976e6e43ed648b7f8d040; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000265d0.txt; getter_sha256=b9d6f6346fcfae73c2a1849f6ff8c35d4f4b297526343a5ae89087db589c26b1", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e6ded !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0 AND (byte CPU+0x7a0==0 OR scaled<0x191); then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPhoenixCPU, PptMode.CurveOptimizerAllCore, 93u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00056f00.txt; sha256=57d683e7a3af7a40d350295e3ef16114e551478354a856be646bba25af506738", "{\"kind\":\"co_all_aod\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e6ded != 0\",\"range\":\"DAT_1800e76d0 <= -int16(input) <= DAT_1800e76d4 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e76d0\",\"max\":\"DAT_1800e76d4\",\"step_cache\":\"DAT_1800e76d8\",\"refresh_condition\":\"DAT_1800e76d8 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPhoenixCPU, PptMode.CurveOptimizerPerCore, 83u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: true, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00056fe0.txt; sha256=faca3d0907434bff83b42a15fabf5d93ed0bbd8c94c5839cd40eb28e3fa83a94", "{\"kind\":\"co_core_aod_phoenix\",\"gate\":\"DAT_1800e6ded !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e76d8 ==0\",\"min\":\"DAT_1800e76d0\",\"max\":\"DAT_1800e76d4\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"ccd_range\":\"int16(CCD input)==0\",\"core_range\":[0,7],\"validation_order\":\"support, metadata, bounds/index, transport\",\"topology\":\"If byte CPU+0x7DC!=0 replace coreIndex by uint16 remap at CPU+0x7DE+4*coreIndex; otherwise retain input index\",\"input_wire_transform\":\"((mappedOrInputCore&0xFF)<<20)|uint16(margin)\",\"remap_limit\":\"No post-remap physical index or enabled-mask check\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPhoenixCPU, PptMode.CurveOptimizerReadback, null, 225u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00057100.txt; sha256=6c456b96777efb4f7e06e88098590a0acbf2f3002a180bac2ceef00359664aa9", "{\"kind\":\"co_read_phoenix_remap\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing enumerated core index, skipping inactive cores\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"all returned values zero\",\"1\":\"equal nonzero values\",\"2\":\"unequal values\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"Wrapper attempts first-element access after loop without proving a value was appended; caller must ensure nonempty complete topology\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\"],\"gate\":\"No local CO support-byte test\",\"selector\":\"uint32(sign_extend(int16(CPU+0x7DE+logicalCore*4))); unpacked physical core ID\",\"enumeration\":\"logicalCore=0..CPU+0x76C-1; remap array is used unconditionally by getter\",\"active_mask\":\"CPU+0x7D8 unless CPU+0x7DC is set; then refreshed through guarded DeviceIoControl read\",\"failure\":\"Initial status-1; latest SMU helper result saved in EDI; early driver failure returns-1\",\"success\":\"0 after at least one successful query\",\"decompiler_correction\":\"unaff_EDI is not uninitialized: machine code MOV EDI,-1 then MOV EDI,EAX after helper\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPicassoCPU, PptMode.PboScalarMultiplier, 124u, 98u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0005dbb0.txt; sha256=01d75621b53fe812d7305c9caef5da63535369885f76ff9cecbacf04643ee049; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0005cf60.txt; getter_sha256=44c1f9235a85c972613e8f745e03b3487a0d375abc11de78f296a21eb54dc715", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"byte CPU+0x760 !=0\",\"input_range\":[1,10],\"aod_validation\":\"None\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPinnacleCPU, PptMode.Ppt, 88u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00060190.txt; sha256=43c1b73aa363a9f1b0c67c5c4bcdc66eef27a98da16d6c80355bda2f28058c7b", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x752 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPinnacleCPU, PptMode.Tdc, 101u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00060130.txt; sha256=3111f44810cc9b37129e7178e26d074d61ece8e976385eba5e53c314649e312f", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x752 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPinnacleCPU, PptMode.Edc, 102u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000600d0.txt; sha256=64aaae6229c6abbbd6c1f2b74b037c3dd3b2a005059b67e4064cc71c94a51525", "{\"kind\":\"object_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"byte CPU+0x752 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CPinnacleCPU, PptMode.PboScalarMultiplier, 106u, null, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00060550.txt; sha256=87c50511fd351d6a0545bbad81e5dbf3d90ab2525eaad7704d146352195a4d35", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"(byte CPU+0x76c !=0 OR byte CPU+0x76d !=0) AND (byte CPU+0x752 &1)!=0\",\"input_range\":[1,7],\"aod_validation\":\"None\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRembrandtCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000273f0.txt; sha256=aecdf42cd9103ea6dfc01b407fa33842a7d2a5c8765cb4e7d67fbbf13f514cac", "{\"kind\":\"ungated_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRembrandtCPU, PptMode.PboScalarMultiplier, 62u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000749d0.txt; sha256=9f64f89a1fd4f514177bdf42a42491b725c576c18e60f51a642001624e5a079c; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000265d0.txt; getter_sha256=b9d6f6346fcfae73c2a1849f6ff8c35d4f4b297526343a5ae89087db589c26b1", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e717a !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0 AND (byte CPU+0x79d==0 OR scaled<0x191); then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRembrandtCPU, PptMode.CurveOptimizerAllCore, 93u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), -30, 0, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000758c0.txt; sha256=a79f75eb48b05bc8f6215b1eb671c3103c3261aa0cbf74b2b0f6599f6f99d2fa", "{\"kind\":\"co_all_negative30\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e717a != 0\",\"zero_argument\":\"Explicit write-enable=1; zero is written if gate/range allows\",\"range\":[-30,0],\"range_expression\":\"uint16(int16(input)+30) < 31\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRembrandtCPU, PptMode.CurveOptimizerPerCore, 83u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), -30, 0, flag9: false, flag10: true, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00075950.txt; sha256=cfac7ba155fb33672535c934bbec3a20a66d965b4d063484f2f733fccb14d5c2", "{\"kind\":\"co_core_apu\",\"gate\":\"DAT_1800e717a !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"success\":0,\"transport_failure\":-1,\"margin_encoding\":\"uint16 bit pattern in bits0..15; no sign extension into selector fields\",\"transport\":\"Explicit write1/read0; zero argument is written\",\"readback\":\"No post-write query; success does not establish applied firmware state\",\"active_core_check\":\"No enabled-core mask check in wrapper; index bound does not prove target core exists\",\"margin_range\":[-30,0],\"range_expression\":\"uint16(uint16(margin)+30)<31\",\"core_range\":[0,7],\"ccd_range\":\"CCD index must equal0\",\"input_wire_transform\":\"(coreIndex<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRembrandtCPU, PptMode.CurveOptimizerReadback, null, 47u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00075a00.txt; sha256=3a8a34a3e3fc4c4351bcfe1f27e472cb779887962b54ae5b7e5bbd6a4498d00c", "{\"kind\":\"co_read_plain_core\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing enumerated core index, skipping inactive cores\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"all returned values zero\",\"1\":\"equal nonzero values\",\"2\":\"unequal values\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"Wrapper attempts first-element access after loop without proving a value was appended; caller must ensure nonempty complete topology\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\"],\"gate\":\"No local CO support-byte test\",\"selector\":\"Unpacked physical core index (not core<<20)\",\"enumeration\":\"core=0..uint32(CPU+0x76c)-1; active mask from vtable slot0x1E0 for CCD0\",\"failure\":\"Mask-helper or transport error propagated\",\"success\":0}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRenoirCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0007c260.txt; sha256=a1d24cee9e0104fc60733a0323d51d802a58f27312b757ca74397c7381566058", "{\"kind\":\"ungated_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CRenoirCPU, PptMode.PboScalarMultiplier, 63u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0007b510.txt; sha256=d4c4a64961659fefd60a736cc609522e81c3192dc40f56ecd2cd486f7379a883; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0007b390.txt; getter_sha256=b771afc941419951b001f42505286954569fded9d3fa60462839a64e508e34be", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"byte CPU+0x760 !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.Ppt, 86u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00080cb0.txt; sha256=312b77b81c67a4bfc28adc6237f99503b13c63a80c741eff01e9c6ceee409fff", "{\"kind\":\"ppt_special\",\"success\":0,\"transport_failure\":-1,\"input_wire_transform\":\"low32(input)\",\"readback\":\"None\",\"atomic\":false,\"rollback\":\"None after successful earlier command\",\"gate\":\"DAT_1800e74fe!=0\",\"range\":\"When DAT_1800e732e==0 reject if float32(CPU+0x748)*1000.0<float32(uint32(input))\",\"range_failure\":1,\"float_comparison_limit\":\"This is an ordered floating comparison, not integer clamping; NaN/rounding behavior must be retained\",\"scale\":{\"global\":\"DAT_1800dacd8\",\"value\":1000.0,\"proof\":\"PE float32\"},\"zero_argument\":\"Explicit write1 includes0\",\"sequence\":\"Single command56\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.Tdc, 87u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00080c10.txt; sha256=a1bfbcff18a7367c02353794966ee4f736222cce4ca0cdecf8af669fb8b0a5eb", "{\"kind\":\"gated_current\",\"success\":0,\"failure\":-1,\"input_wire_transform\":\"low32(input) unchanged\",\"physical_units\":\"Requires producer/consumer evidence\",\"readback\":\"No applied-value query\",\"gate\":\"DAT_1800e74fe!=0\",\"range\":\"When DAT_1800e732e==0 require uint32(input)<=uint32(int32(CPU+0x758)*1000); otherwise bypass bound\",\"range_failure\":1,\"zero_argument\":\"Explicit write1 includes zero\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.Edc, 88u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00080b70.txt; sha256=10f5014b8ede5fed09195ffe6e6d5df3d32b6f92fd84de3cbb1620bbb44c9924", "{\"kind\":\"gated_current\",\"success\":0,\"failure\":-1,\"input_wire_transform\":\"low32(input) unchanged\",\"physical_units\":\"Requires producer/consumer evidence\",\"readback\":\"No applied-value query\",\"gate\":\"DAT_1800e74fe!=0\",\"range\":\"When DAT_1800e732e==0 require uint32(input)<=uint32(int32(CPU+0x750)*1000); otherwise bypass bound\",\"range_failure\":1,\"zero_argument\":\"Explicit write1 includes zero\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.PboThermalLimit, 89u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00080d60.txt; sha256=888e3134440085919c483ca9ebb1acb511d2c8886d84d5f2db56ccb5f1ff2ed6", "{\"kind\":\"thermal_bounded\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x75c)\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"When param8!=0, write param9 including literal zero\",\"gate\":\"No local support gate\",\"range_failure\":1}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.PboScalarMultiplier, 91u, 109u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00080000.txt; sha256=2c9682295542b058516f8303bcc5b66eaf83248371178dc36245610f39e2dd58; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0007fe90.txt; getter_sha256=e3e659456417572a5686aca205321ca668f585287af207364cfa2929e8b6b13c", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e732d !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.CurveOptimizerAllCore, 7u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00080f40.txt; sha256=1396d8bc1b39351005a27cf75528cbf23259c8d92696b730c98925b200e9341c", "{\"kind\":\"co_all_aod\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e732d != 0\",\"range\":\"DAT_1800e7cc0 <= -int16(input) <= DAT_1800e7cc4 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e7cc0\",\"max\":\"DAT_1800e7cc4\",\"step_cache\":\"DAT_1800e7cc8\",\"refresh_condition\":\"DAT_1800e7cc8 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.CurveOptimizerPerCore, 6u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00081020.txt; sha256=e9470d6ba8b8d0e7a5b1a04dc69822f7a94092e3ccb1a70e22691272e6d95313", "{\"kind\":\"co_core_aod_mapped\",\"gate\":\"DAT_1800e732d !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e7cc8 ==0\",\"min\":\"DAT_1800e7cc0\",\"max\":\"DAT_1800e7cc4\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"topology\":\"Exact logicalCCD key in tree CPU+0x9a0, then exact physicalCCD key in tree CPU+0x9b0; ushort key+0x1A/value+0x1C\",\"core_range\":[0,7],\"input_wire_transform\":\"(physicalCCD<<28)|(coreIndex<<20)|uint16(margin)\",\"validation_order\":\"support, maps, metadata/bounds, transport\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CShimadaPeakCPU, PptMode.CurveOptimizerReadback, null, 163u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000811d0.txt; sha256=501e97f11e73681dfa9fac0962d4b74b956348ca661dd6d7a31f43c8c96fa327", "{\"kind\":\"co_read_mapped_ccd\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing logicalCCD, then increasing active core0..7; flat vector carries no explicit identity tags\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"uniform zero\",\"1\":\"uniform nonzero\",\"2\":\"unequal values within a CCD\",\"3\":\"uniform values within CCDs but different first values across CCDs\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"No guard before dereferencing first per-CCD vector after normal loop completion; zero CCD count or no selected cores cannot be accepted as a valid snapshot\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\",\"Validate vector identity/count independently even when return status is0\"],\"gate\":\"No local CO support-byte test\",\"enumeration\":\"logicalCCD=0..DAT_1800e7e78-1, active core mask from slot0x1E0, core0..7\",\"selector\":\"(physicalCCD<<28)|(core<<20)\",\"success\":0,\"failure\":\"Mask/transport failures propagate; partial prefix remains\",\"physical_mapping\":\"Lookup uint16 logicalCCD key in tree at CPU+0x9a0; key at node+0x1A, physicalCCD value at node+0x1C\",\"mapping_failure\":\"Missing map entry exits via cleanup with status from successful mask call (0), possibly empty/partial vector; status alone cannot prove completeness\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.Ppt, 86u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008ae30.txt; sha256=4fb291607921ee5664494855b496117aafc7339461ca1426d4f5ff62edf6da26", "{\"kind\":\"global_gate_single_limit_explicit_write\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"gate_failure\":4,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"gate\":\"DAT_1800e751b != 0\",\"range\":\"No local numeric bound\",\"zero_argument\":\"Explicit write-enable=1; zero is written\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.Tdc, 87u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008adc0.txt; sha256=a8eded334d34b7ac918cf3ddb0e8504baa1498797a2ee9c968751423df36a1ad", "{\"kind\":\"global_gate_single_limit_explicit_write\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"gate_failure\":4,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"gate\":\"DAT_1800e751b != 0\",\"range\":\"No local numeric bound\",\"zero_argument\":\"Explicit write-enable=1; zero is written\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.Edc, 88u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008ad50.txt; sha256=a9c218e4d2b2436c95c797cfa2f13c8ca83abf2ea4413aa8cb3931436f7b27c1", "{\"kind\":\"global_gate_single_limit_explicit_write\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"gate_failure\":4,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"gate\":\"DAT_1800e751b != 0\",\"range\":\"No local numeric bound\",\"zero_argument\":\"Explicit write-enable=1; zero is written\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.PboThermalLimit, 89u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008aea0.txt; sha256=6493d93e3ad624d6f86baeb9356f59ef35663d1ddb8866485ab8b6b67438df67", "{\"kind\":\"thermal_bounded\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x760)\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"When param8!=0, write param9 including literal zero\",\"gate\":\"No local support gate\",\"range_failure\":1}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.PboScalarMultiplier, 91u, 109u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008a3b0.txt; sha256=f48b9ef978da6e641d01ca4720480427c24e17f1c5439d2857373b22530c44bc; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008a240.txt; getter_sha256=c03de36a54975984a9c597436b20021e3fdd7a0ddb1d189cf9875e2cec87ccdc", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e751a !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.CurveOptimizerAllCore, 7u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008b080.txt; sha256=8b972504fad16ba98af9d82ab2fe26c11d253400e5d0a624633cb97db737209c", "{\"kind\":\"co_all_aod\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e751a != 0\",\"range\":\"DAT_1800e7f20 <= -int16(input) <= DAT_1800e7f24 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e7f20\",\"max\":\"DAT_1800e7f24\",\"step_cache\":\"DAT_1800e7f28\",\"refresh_condition\":\"DAT_1800e7f28 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.CurveOptimizerPerCore, 6u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008b160.txt; sha256=9168dfa3c8bab45c47d6e6b925a2dba6c1c84ba1cd4c07ce69192f5e2a790c0c", "{\"kind\":\"co_core_aod_mapped\",\"gate\":\"DAT_1800e751b !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e7f28 ==0\",\"min\":\"DAT_1800e7f20\",\"max\":\"DAT_1800e7f24\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"topology\":\"Exact logicalCCD key in tree CPU+0x928, then exact physicalCCD key in tree CPU+0x938; ushort key+0x1A/value+0x1C\",\"core_range\":[0,7],\"input_wire_transform\":\"(physicalCCD<<28)|(coreIndex<<20)|uint16(margin)\",\"validation_order\":\"support, maps, metadata/bounds, transport\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStormPeakCPU, PptMode.CurveOptimizerReadback, null, 213u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0008b310.txt; sha256=95d5d21e0b76f2f849aad616f2b679dafe10982c71cde0e6153bbe6c21d054a7", "{\"kind\":\"co_read_mapped_ccd\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing logicalCCD, then increasing active core0..7; flat vector carries no explicit identity tags\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"uniform zero\",\"1\":\"uniform nonzero\",\"2\":\"unequal values within a CCD\",\"3\":\"uniform values within CCDs but different first values across CCDs\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"No guard before dereferencing first per-CCD vector after normal loop completion; zero CCD count or no selected cores cannot be accepted as a valid snapshot\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\",\"Validate vector identity/count independently even when return status is0\"],\"gate\":\"No local CO support-byte test\",\"enumeration\":\"logicalCCD=0..DAT_1800e8138-1, active core mask from slot0x1E0, core0..7\",\"selector\":\"(physicalCCD<<28)|(core<<20)\",\"success\":0,\"failure\":\"Mask/transport failures propagate; partial prefix remains\",\"physical_mapping\":\"Lookup uint16 logicalCCD key in tree at CPU+0x928; key at node+0x1A, physicalCCD value at node+0x1C\",\"mapping_failure\":\"Missing map entry exits via cleanup with status from successful mask call (0), possibly empty/partial vector; status alone cannot prove completeness\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00093b30.txt; sha256=820b0f1b61f627ffeb4301072fab25cf397f8bbe8fd967c2a0b5a84aaac59d76", "{\"kind\":\"thermal_bounded\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x768)\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"When param8!=0, write param9 including literal zero\",\"gate\":\"No local support gate\",\"range_failure\":1}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixCPU, PptMode.PboScalarMultiplier, 62u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000935e0.txt; sha256=fa8d56d611f1cd3c155f9afc0de6c928830ab4591b3289f6b0790742cae813df; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000265d0.txt; getter_sha256=b9d6f6346fcfae73c2a1849f6ff8c35d4f4b297526343a5ae89087db589c26b1", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e76cc !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"1<=input<=4; then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixCPU, PptMode.CurveOptimizerAllCore, 93u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: true, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00093cd0.txt; sha256=bb43b92e457861dcacbf220343cd839933157e018f4ba4c218fbf4d7f7718cec", "{\"kind\":\"co_all_aod_two_groups\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(uint16(input)); zero extension\",\"gate\":\"DAT_1800e76cc != 0\",\"range\":\"DAT_1800e8310 <= -int16(input) <= DAT_1800e8314 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e8310\",\"max\":\"DAT_1800e8314\",\"step_cache\":\"DAT_1800e8318\",\"refresh_condition\":\"DAT_1800e8318 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"sequence\":[\"group0: uint16(margin)\",\"group1: uint16(margin)|0x10000000\"],\"atomic\":false,\"partial_failure\":\"Stops at first transport failure; no rollback\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixCPU, PptMode.CurveOptimizerPerCore, 83u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00093e20.txt; sha256=68a6b7a98f729a761a1aefef7182f864103766136eb6d238a53bb7171789d802", "{\"kind\":\"co_core_aod_strix\",\"gate\":\"DAT_1800e76cc !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e8318 ==0\",\"min\":\"DAT_1800e8310\",\"max\":\"DAT_1800e8314\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"ccd_range\":\"int16(CCD input)==0\",\"core_range\":[0,15],\"validation_order\":\"support, metadata, bounds/index, transport\",\"input_wire_transform\":\"((coreIndex>=8 ? 1 : 0)<<28)|((coreIndex%8)<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixCPU, PptMode.CurveOptimizerReadback, null, 94u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00093f40.txt; sha256=838d3886ef84fca50a6b530d6f6ce864018e3a50dc73fa38c8f796f4ba6e5c44", "{\"kind\":\"co_read_strix_groups\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing enumerated core index, skipping inactive cores\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"all returned values zero\",\"1\":\"equal nonzero values\",\"2\":\"unequal values\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"Wrapper attempts first-element access after loop without proving a value was appended; caller must ensure nonempty complete topology\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\"],\"gate\":\"No local CO support-byte test\",\"active_mask\":\"DAT_1800e84c0\",\"enumeration\":\"indices0..15\",\"selector\":\"(index/8)<<28 | (index%8)<<20\",\"failure\":\"Initial status-1; latest SMU helper result saved in R15D\",\"success\":\"0 after at least one successful query\",\"decompiler_correction\":\"unaff_R15D is not uninitialized: machine code MOV R15D,-1 then MOV R15D,EAX after helper\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixHaloCPU, PptMode.PboThermalLimit, 55u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0009bad0.txt; sha256=bfd239b61484e7563d74a8a1a4db4328167715730c8346cf27da580669944c02", "{\"kind\":\"thermal_bounded\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"60 <= uint32(input) <= uint32(CPU+0x714)\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"When param8!=0, write param9 including literal zero\",\"gate\":\"No local support gate\",\"range_failure\":1}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixHaloCPU, PptMode.PboScalarMultiplier, 62u, 15u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0009a400.txt; sha256=acecb4695826d41cd5f7129857e0156b32c273efedf767657e357f01c6ca8bb8; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0009a2a0.txt; getter_sha256=848a8955eb2f7640ffd6dc04c957063cec3a40db5a8cde6de28bfc265b7b5ffb", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e7895 !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"1<=input<=4; then AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixHaloCPU, PptMode.CurveOptimizerAllCore, 93u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: true, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0009b3f0.txt; sha256=acc4f4632c510da024a2bbce83b45957d229f90780888e4915e71ae3d833f3ba", "{\"kind\":\"co_all_aod_group_loop\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(uint16(input)); zero extension\",\"gate\":\"DAT_1800e7895 != 0\",\"range\":\"DAT_1800e84f0 <= -int16(input) <= DAT_1800e84f4 (signed comparisons)\",\"metadata\":{\"object\":\"0x5000A\",\"min\":\"DAT_1800e84f0\",\"max\":\"DAT_1800e84f4\",\"step_cache\":\"DAT_1800e84f8\",\"refresh_condition\":\"DAT_1800e84f8 == 0\",\"step_enforced\":false},\"metadata_failure\":-1,\"zero_argument\":\"Explicit write-enable=1; zero is written if range/gate allows\",\"restore_condition\":\"Original margin must satisfy the same current range and gate; no unconditional zero-restore guarantee\",\"sequence\":\"for group=0..DAT_1800e8864-1: (group<<28)|uint16(margin)\",\"atomic\":false,\"partial_failure\":\"Stops at first transport failure; no rollback\",\"zero_group_count\":\"Returns success without issuing a command when cached group count is zero\",\"metadata_helper_limitation\":\"RVA0x5620 can return1 when its query helper returns0 without copying Min/Max/Stepping; return1 alone does not establish freshly populated metadata\",\"metadata_evidence\":\"tasks/runs/20260926_amd-family-contract-expansion/evidence/311/review_5620.c\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixHaloCPU, PptMode.CurveOptimizerPerCore, 83u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.CreateUInt32(327690u, "Reference compares the negated signed margin with current AOD min/max; metadata must be validated independently."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0009b520.txt; sha256=5b7b3b23c360a1615c4dcf09807eaaefb679156afebb87ff0dd1f737697a376a", "{\"kind\":\"co_core_aod_mapped\",\"gate\":\"DAT_1800e7895 !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"metadata_or_transport_failure\":-1,\"success\":0,\"aod_bounds\":{\"object\":\"0x5000A\",\"helper\":\"FUN_180005620\",\"load_when\":\"DAT_1800e84f8 ==0\",\"min\":\"DAT_1800e84f0\",\"max\":\"DAT_1800e84f4\",\"comparison\":\"Min <= -int32(int16(margin)) <= Max\",\"stepping\":\"No stepping check in this wrapper\",\"limitation\":\"Runtime values and validity of metadata outputs not established by wrapper review\"},\"margin_encoding\":\"uint16(margin) placed in bits0..15\",\"transport\":\"Explicit write1/read0, including zero selector/margin\",\"readback\":\"No applied-value query\",\"active_core_check\":\"No enabled-core mask validation in wrapper\",\"topology\":\"Exact logicalCCD key in tree CPU+0x780, then exact physicalCCD key in tree CPU+0x790; ushort key+0x1A/value+0x1C\",\"core_range\":[0,7],\"input_wire_transform\":\"(physicalCCD<<28)|(coreIndex<<20)|uint16(margin)\",\"validation_order\":\"support, maps, metadata/bounds, transport\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CStrixHaloCPU, PptMode.CurveOptimizerReadback, null, 96u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/0009af20.txt; sha256=c3a78cd318ad81d0e7fe4ee02181cca5e9d1e23185ffa443b605fab4855a430d", "{\"kind\":\"co_read_mapped_ccd\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing logicalCCD, then increasing active core0..7; flat vector carries no explicit identity tags\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"uniform zero\",\"1\":\"uniform nonzero\",\"2\":\"unequal values within a CCD\",\"3\":\"uniform values within CCDs but different first values across CCDs\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"No guard before dereferencing first per-CCD vector after normal loop completion; zero CCD count or no selected cores cannot be accepted as a valid snapshot\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\",\"Validate vector identity/count independently even when return status is0\"],\"gate\":\"No local CO support-byte test\",\"enumeration\":\"logicalCCD=0..DAT_1800e8864-1, active core mask from slot0x1E0, core0..7\",\"selector\":\"(physicalCCD<<28)|(core<<20)\",\"success\":0,\"failure\":\"Mask/transport failures propagate; partial prefix remains\",\"physical_mapping\":\"Lookup uint16 logicalCCD key in tree at CPU+0x780; key at node+0x1A, physicalCCD value at node+0x1C\",\"mapping_failure\":\"Missing map entry exits via cleanup with status from successful mask call (0), possibly empty/partial vector; status alone cannot prove completeness\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.Ppt, 83u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b6aa0.txt; sha256=02a858275416e1fc6cff6a3402e21f9fae2c7cbd8258461df2db615d07fce225", "{\"kind\":\"global_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"DAT_1800e78b5 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.Tdc, 84u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b6a40.txt; sha256=d588e231ca325d84ddcaa6f70ac6d87c860dd32b373dd4b6ac843fc8565f538f", "{\"kind\":\"global_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"DAT_1800e78b5 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.Edc, 85u, null, (HardwareSensorOption)0, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b69e0.txt; sha256=11202e195a4c3cf9626b6177ee30194f1cd2ec129baa24e3e74054e5d6c14303", "{\"kind\":\"global_gate_single_limit\",\"input_wire_transform\":\"low32(input), unchanged bit pattern\",\"range\":\"No local numeric bound; this does not establish firmware legal range\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"zero_argument\":\"Only when int32(param8)!=0; zero skips argument-register write\",\"gate\":\"DAT_1800e78b5 != 0\",\"gate_failure\":4}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.PboThermalLimit, 86u, null, (HardwareSensorOption)1, (StateKind)0, SourceModel5.CreateString("Upper bound comes from the current CPU object."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00021f20.txt; sha256=75afbede8d581dc798b58a8112a15439191f5bb871c29dfbb5a757c5b4cc3bf3", "{\"kind\":\"thermal_upper_bound\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"input_wire_transform\":\"low32(input) unchanged unless specified below\",\"range\":\"uint32(input) <= uint32(CPU+0x754)\",\"gate\":\"No local support gate\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.PboScalarMultiplier, 88u, 108u, (HardwareSensorOption)2, (StateKind)5, SourceModel5.CreateUInt32(327684u, "Reference scalar requires a current per-family AOD domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b6bd0.txt; sha256=d9c45ef57456443f94b284c1a6d785b2e9bdb104d986ec1a5605522f5c5a9a18; getter=tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/00020df0.txt; getter_sha256=e05191c7069dbea8a29864179c4a68dd0b0b5c6b8e114732740475b709cf7fbd", "{\"kind\":\"scalar_numeric\",\"input_type\":\"uint16\",\"input_wire_transform\":\"uint32(input)*100\",\"success\":0,\"gate_failure\":4,\"range_failure\":1,\"transport_failure\":-1,\"readback\":\"No separate applied-value query; transport output ignored\",\"restore_suitability\":\"Only whole scalar units admitted by uint16 input; arbitrary fractional float readback may not be exactly representable\",\"wire_zero\":\"Input0 rejected before transport; argument-sentinel zero omission not reached\",\"gate\":\"DAT_1800e78b5 !=0\",\"aod_validation\":{\"object\":\"0x50004\",\"helper\":\"FUN_18000c490\",\"dependencies\":[\"FUN_18000c380\",\"FUN_180005620\"]},\"local_range\":\"input!=0; then runtime AOD domain\",\"firmware_range\":\"Not established by static metadata access\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.CurveOptimizerAllCore, 11u, null, (HardwareSensorOption)6, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), -30, 0, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b7c00.txt; sha256=e3234d9332a2971f9bf10f36f3379a79cbe7cb3613c9f1c582445a2ff619de52", "{\"kind\":\"co_all_negative30\",\"success\":0,\"transport_failure\":-1,\"readback\":\"No post-write readback\",\"range_failure\":1,\"gate_failure\":4,\"input_wire_transform\":\"uint32(sign_extend(int16(input)))\",\"gate\":\"DAT_1800e78b5 != 0\",\"zero_argument\":\"Explicit write-enable=1; zero is written if gate/range allows\",\"range\":[-30,0],\"range_expression\":\"uint16(int16(input)+30) < 31\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.CurveOptimizerPerCore, 10u, null, (HardwareSensorOption)5, (StateKind)5, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), -30, 0, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b7c90.txt; sha256=a410300be58fa789b15e38ec67504f44eeb7e43ca7f211681c0967544589c384", "{\"kind\":\"co_core_vermeer\",\"gate\":\"DAT_1800e78b5 !=0\",\"gate_failure\":4,\"range_or_topology_failure\":1,\"success\":0,\"transport_failure\":-1,\"margin_encoding\":\"uint16 bit pattern in bits0..15; no sign extension into selector fields\",\"transport\":\"Explicit write1/read0; zero argument is written\",\"readback\":\"No post-write query; success does not establish applied firmware state\",\"active_core_check\":\"No enabled-core mask check in wrapper; index bound does not prove target core exists\",\"margin_range\":[-30,0],\"range_expression\":\"uint16(uint16(margin)+30)<31\",\"core_range\":[0,7],\"ccd_range\":\"logicalCCD<DAT_1800e8a30\",\"physical_ccd\":\"DAT_1800e78b4==2 ? 1 : logicalCCD\",\"input_wire_transform\":\"(physicalCCD<<28)|(coreIndex<<20)|uint16(margin)\"}"));
		items.Add(ResolvePptModeManager(CSummitCPUMode.CVermeerCPU, PptMode.CurveOptimizerReadback, null, 124u, (HardwareSensorOption)5, (StateKind)0, SourceModel5.Create2("See reference semantics; product bounds alone do not establish a firmware domain."), null, null, flag9: false, flag10: false, flag11: false, "tasks/runs/20260926_amd-family-contract-expansion/evidence/311/functions/000b7d60.txt; sha256=01cff0aa803b7c3b607c040e77bf5d49062fe9c3068178475856d1eb299c29c3", "{\"kind\":\"co_read_vermeer_ccd\",\"operation\":\"Clear output vector size, iterate active cores, explicit selector write and reply read for each core\",\"reply\":\"Append low16(reply) as signed int16 margin\",\"output_order\":\"Increasing logicalCCD, then increasing active core0..7; flat vector carries no explicit identity tags\",\"output_on_failure\":\"Already appended prefix remains; reject as incomplete\",\"summary_mode\":{\"0\":\"uniform zero\",\"1\":\"uniform nonzero\",\"2\":\"unequal values within a CCD\",\"3\":\"uniform values within CCDs but different first values across CCDs\"},\"atomic_snapshot\":false,\"freshness\":\"Each selected core queried; values may change between transactions\",\"empty_selection\":\"No guard before dereferencing first per-CCD vector after normal loop completion; zero CCD count or no selected cores cannot be accepted as a valid snapshot\",\"restore_requirements\":[\"Successful status\",\"Expected active-core count matched\",\"Stable physical mapping\",\"Every original margin inside current setter domain\",\"Validate vector identity/count independently even when return status is0\"],\"gate\":\"No local CO support-byte test\",\"enumeration\":\"logicalCCD=0..DAT_1800e8a34-1, active core mask from slot0x1E0, core0..7\",\"selector\":\"(physicalCCD<<28)|(core<<20)\",\"success\":0,\"failure\":\"Mask/transport failures propagate; partial prefix remains\",\"physical_mapping\":\"When byte DAT_1800e78b4 == 2, force physicalCCD1; otherwise physicalCCD=logicalCCD\"}"));
	}

	private static PptModeManager ResolvePptModeManager(CSummitCPUMode cSummitCPUMode, PptMode pptMode, uint? count2, uint? count3, HardwareSensorOption hardwareSensorOption, StateKind stateKind, SourceModel5 sourceModel5, int? count7, int? count8, bool flag9, bool flag10, bool flag11, string text12, string text13)
	{
		PptModeManager pptModeManager = new PptModeManager();
		pptModeManager.SetText($"{pptMode}.{cSummitCPUMode}.rm_3_1_1");
		pptModeManager.SetCSummitCPUMode(cSummitCPUMode);
		pptModeManager.SetPptMode(pptMode);
		pptModeManager.SetRsmuG1Mode(PackageTypeNotInClassTableHelper.ResolveRsmuG1Mode(cSummitCPUMode));
		pptModeManager.SetRsmuMode(RsmuMode.Rsmu);
		pptModeManager.SetUInt32(count2);
		pptModeManager.SetUInt322(count3);
		pptModeManager.SetHardwareSensorOption(hardwareSensorOption);
		pptModeManager.SetStateKind(ResolveStateKind(cSummitCPUMode, pptMode, stateKind));
		pptModeManager.SetSourceModel5(sourceModel5);
		pptModeManager.SetUInt32Manager2(ResolveUInt32Manager2(cSummitCPUMode, pptMode));
		pptModeManager.SetInt32(count7);
		pptModeManager.SetInt322(count8);
		pptModeManager.SetFlag3(flag9);
		pptModeManager.SetFlag4(flag10);
		pptModeManager.SetFlagBoolean(flag11);
		pptModeManager.SetTextString(hardwareSensorOption switch
		{
			(HardwareSensorOption)0 => (pptMode == PptMode.Ppt) ? "mW" : "mA", 
			(HardwareSensorOption)1 => "degC", 
			(HardwareSensorOption)2 => "multiplier x 100", 
			_ => "margin", 
		});
		pptModeManager.SetText2(hardwareSensorOption switch
		{
			(HardwareSensorOption)0 => (pptMode == PptMode.Ppt) ? "W" : "A", 
			(HardwareSensorOption)1 => "C", 
			(HardwareSensorOption)2 => "x", 
			_ => "step", 
		});
		pptModeManager.SetHardwareSensorOption2((HardwareSensorOption2)0);
		pptModeManager.SetText6("20260926_amd-family-contract-expansion/handoff/family_contracts.json");
		pptModeManager.SetText7(text12);
		CSummitCPUModeManager3 cSummitCPUModeManager = new CSummitCPUModeManager3();
		cSummitCPUModeManager.SetCSummitCPUMode(new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(cSummitCPUMode));
		cSummitCPUModeManager.SetString(new BoosterX.Core.SingleItemReadOnlyList<string>("device.dll 3.1.1.5502 sha256=1ee7b321627ac633f2e5c2e2c07fd1f7f8292bcd828f0eecc321ff9368d8b5bf"));
		cSummitCPUModeManager.SetString2(Array.Empty<string>());
		pptModeManager.SetCSummitCPUModeManager3(cSummitCPUModeManager);
		pptModeManager.SetFlag(IsValidCSummitCPUMode(cSummitCPUMode, pptMode));
		pptModeManager.SetText3(IsValidCSummitCPUMode(cSummitCPUMode, pptMode) ? null : "FamilyRuntimeQualificationRequired");
		pptModeManager.SetFlag2(enabled: true);
		pptModeManager.SetText5(text13);
		PptModeManager pptModeManager2 = pptModeManager;
		bool flag12 = ((pptMode == PptMode.CurveOptimizerPerCore || pptMode == PptMode.CurveOptimizerReadback) ? true : false);
		pptModeManager2.SetText4(flag12 ? "Physical selectors require same-boot active-core mapping; logical core indices are not wire selectors." : (flag11 ? "Host group loop; a single command does not cover every core." : "Package-wide."));
		return pptModeManager;
	}

	private static bool IsValidCSummitCPUMode(CSummitCPUMode cSummitCPUMode, PptMode pptMode)
	{
		bool flag = (((uint)(cSummitCPUMode - 10) <= 1u || cSummitCPUMode == CSummitCPUMode.CStormPeakCPU) ? true : false);
		bool flag2;
		if (flag2 = flag)
		{
			bool flag3 = (uint)pptMode <= 2u;
			flag2 = flag3;
		}
		bool flag4;
		if (!(flag4 = flag2))
		{
			bool flag3;
			if (flag3 = cSummitCPUMode == CSummitCPUMode.CMatisseCPU)
			{
				bool flag5 = (uint)pptMode <= 2u;
				flag3 = flag5;
			}
			flag4 = flag3;
		}
		bool flag6;
		if (!(flag6 = flag4))
		{
			bool flag3 = (((uint)(cSummitCPUMode - 8) <= 2u || cSummitCPUMode == CSummitCPUMode.CStrixCPU) ? true : false);
			flag6 = flag3 && pptMode == PptMode.PboScalarMultiplier;
		}
		bool result;
		if (!(result = flag6))
		{
			bool flag3;
			switch (cSummitCPUMode)
			{
			default:
				flag3 = false;
				break;
			case CSummitCPUMode.CVermeerCPU:
			case CSummitCPUMode.CCezanneCPU:
			case CSummitCPUMode.CRembrandtCPU:
			case CSummitCPUMode.CPhoenixCPU:
			case CSummitCPUMode.CStormPeakCPU:
				flag3 = true;
				break;
			}
			bool flag5;
			if (flag5 = flag3)
			{
				bool flag7 = ((pptMode == PptMode.PboScalarMultiplier || (uint)(pptMode - 8) <= 1u) ? true : false);
				flag5 = flag7;
			}
			result = flag5;
		}
		return result;
	}

	private static StateKind ResolveStateKind(CSummitCPUMode cSummitCPUMode, PptMode pptMode, StateKind stateKind)
	{
		if (stateKind != (StateKind)5)
		{
			return stateKind;
		}
		switch (cSummitCPUMode)
		{
		case CSummitCPUMode.CRenoirCPU:
		case CSummitCPUMode.CMatisseCPU:
		case CSummitCPUMode.CCatslePeakCPU:
		case CSummitCPUMode.CVermeerCPU:
		case CSummitCPUMode.CCezanneCPU:
			return (StateKind)2;
		case CSummitCPUMode.CStormPeakCPU:
		{
			bool flag = ((pptMode == PptMode.PboScalarMultiplier || pptMode == PptMode.CurveOptimizerAllCore) ? true : false);
			return flag ? ((StateKind)3) : ((StateKind)2);
		}
		case CSummitCPUMode.CRembrandtCPU:
		case CSummitCPUMode.CPhoenixCPU:
		case CSummitCPUMode.CStrixCPU:
			if ((pptMode == PptMode.PboScalarMultiplier || (uint)(pptMode - 8) <= 1u) ? true : false)
			{
				return (StateKind)3;
			}
			break;
		}
		return stateKind;
	}

	private static UInt32Manager2 ResolveUInt32Manager2(CSummitCPUMode cSummitCPUMode, PptMode pptMode)
	{
		uint num;
		switch (cSummitCPUMode)
		{
		default:
			num = 0u;
			break;
		case CSummitCPUMode.CStormPeakCPU:
			num = 6030339u;
			break;
		case CSummitCPUMode.CVermeerCPU:
			num = 3672069u;
			break;
		case CSummitCPUMode.CMatisseCPU:
		case CSummitCPUMode.CCatslePeakCPU:
			num = 2361347u;
			break;
		}
		uint num2 = num;
		if (num2 == 0)
		{
			return null;
		}
		return pptMode switch
		{
			PptMode.Ppt => CreateUInt32Manager2(num2, PptLimitMode.PptLimit, PptLimitMode.PptObserved), 
			PptMode.Tdc => CreateUInt32Manager2(num2, PptLimitMode.TdcLimit, PptLimitMode.TdcObserved), 
			PptMode.Edc => CreateUInt32Manager2(num2, PptLimitMode.EdcLimit, null), 
			_ => null, 
		};
	}

	private static UInt32Manager2 CreateUInt32Manager2(uint value, PptLimitMode pptLimitMode, PptLimitMode? pptLimitMode2)
	{
		UInt32Manager2 uInt32Manager = new UInt32Manager2();
		uInt32Manager.SetNumber(value);
		uInt32Manager.SetPptLimitMode(pptLimitMode);
		uInt32Manager.SetPptLimitMode2(pptLimitMode2);
		return uInt32Manager;
	}

	private static CSummitCPUModeManager3 GetCSummitCPUModeManager3()
	{
		CSummitCPUModeManager3 cSummitCPUModeManager = new CSummitCPUModeManager3();
		cSummitCPUModeManager.SetCSummitCPUMode(new BoosterX.Core.ArrayReadOnlyList<CSummitCPUMode>(new CSummitCPUMode[2]
		{
			CSummitCPUMode.CRaphaelCPU,
			CSummitCPUMode.CGraniteCPU
		}));
		cSummitCPUModeManager.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "device.dll 2.13.1.3097", "device.dll 2.14.3.5040", "device.dll 3.1.1.5502" }));
		cSummitCPUModeManager.SetString2(new BoosterX.Core.SingleItemReadOnlyList<string>("CRaphaelCPU @ Ryzen 7 7800X3D"));
		return cSummitCPUModeManager;
	}

	private static PptModeManager ResolvePptModeManager2(PptModeManager pptModeManager, CSummitCPUMode cSummitCPUMode, CSummitCPUModeManager3 cSummitCPUModeManager3)
	{
		if (pptModeManager == null)
		{
			return null;
		}
		PptModeManager pptModeManager2 = new PptModeManager();
		pptModeManager2.SetText(pptModeManager.GetText());
		pptModeManager2.SetPptMode(pptModeManager.GetPptMode());
		pptModeManager2.SetCSummitCPUMode(cSummitCPUMode);
		pptModeManager2.SetRsmuG1Mode(ResolveRsmuG1Mode(cSummitCPUMode));
		pptModeManager2.SetRsmuMode(pptModeManager.GetRsmuMode());
		pptModeManager2.SetUInt32(pptModeManager.GetNullable());
		pptModeManager2.SetUInt322(pptModeManager.GetNullable2());
		pptModeManager2.SetUInt323(pptModeManager.GetNullable3());
		pptModeManager2.SetHardwareSensorOption(pptModeManager.GetHardwareSensorOption());
		pptModeManager2.SetTextString(pptModeManager.GetText2());
		pptModeManager2.SetText2(pptModeManager.GetText3());
		pptModeManager2.SetSourceModel5(pptModeManager.GetSourceModel5());
		pptModeManager2.SetStateKind(pptModeManager.GetStateKind());
		pptModeManager2.SetUInt32Manager2(null);
		pptModeManager2.SetHardwareSensorOption2((HardwareSensorOption2)0);
		pptModeManager2.SetCSummitCPUModeManager3(cSummitCPUModeManager3);
		pptModeManager2.SetFlag(enabled: false);
		pptModeManager2.SetText3("RepresentativeHandshakeRequired");
		pptModeManager2.SetText5(pptModeManager.GetText6());
		pptModeManager2.SetText4(pptModeManager.GetText5());
		return pptModeManager2;
	}

	private static RsmuG1Mode ResolveRsmuG1Mode(CSummitCPUMode cSummitCPUMode)
	{
		return PackageTypeNotInClassTableHelper.ResolveRsmuG1Mode(cSummitCPUMode);
	}
}
