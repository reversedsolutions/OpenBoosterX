using System;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class CpuNameModelHelper
{
	internal static bool IsValidCpuNameModel(CpuNameModel cpuNameModel, AmdPboControl amdPboControl)
	{
		if (AmdPmTableOffsetsHelper.TryGetValue(amdPboControl, out var idModel))
		{
			return idModel.IsValidCpuNameModel2(cpuNameModel, null);
		}
		return false;
	}

	internal static string FormatText(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, bool flag2, bool flag3, bool flag4, SourceModel7 sourceModel7)
	{
		return FormatTextCpuNameModel(cpuNameModel, amdPboControl, flag2, flag3, flag4, sourceModel7, null);
	}

	internal static string FormatTextCpuNameModel(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, bool flag2, bool flag3, bool flag4, SourceModel7 sourceModel7, Func<CpuNameModel, AmdPboControl, bool> selector)
	{
		Func<CpuNameModel, AmdPboControl, bool> func = selector ?? new Func<CpuNameModel, AmdPboControl, bool>(IsValidCpuNameModel);
		if (!flag2)
		{
			return "Explicit user confirmation is required.";
		}
		switch (amdPboControl)
		{
		case AmdPboControl.Tdc:
		{
			if (func(cpuNameModel, amdPboControl))
			{
				return null;
			}
			object obj = FormatText4(cpuNameModel, flag3, flag4);
			if (obj == null)
			{
				if (!IsValidAmdPboControl(AmdPboControl.Tdc, sourceModel7))
				{
					return "BlockedPendingPmTelemetryRequalification: live canonical PMTV 0x00540104 telemetry with StageRefreshIfStale/StageRefreshResponsive stages and TDC observed at offset 0x24 is required before a TDC write.";
				}
				obj = null;
			}
			return (string)obj;
		}
		case AmdPboControl.Edc:
			return "EDC qualification is blocked because no independent observed-current verifier is available.";
		case AmdPboControl.ThermalLimit:
			return "Thermal qualification remains blocked pending its own hardware evidence policy.";
		default:
			return "This control has no hardware qualification path.";
		}
	}

	internal static string FormatText2(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, bool flag2, bool flag3)
	{
		if ((uint)(amdPboControl - 2) > 1u)
		{
			return "Direct limit qualification is available only for EDC and Thermal Limit.";
		}
		if (!flag2)
		{
			return "Explicit user confirmation is required.";
		}
		if (flag3)
		{
			return "An unfinished qualification marker exists. Reboot before another test.";
		}
		string text = CpuNameModelHelper2.FormatText(cpuNameModel);
		if (text != null)
		{
			return text;
		}
		if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueAm4V2Mode(cpuNameModel.GetAm4V2Mode(), amdPboControl, out var stateModel) && stateModel.State == (State15)0 && stateModel.GetFlag6() && stateModel.GetFlag7() && stateModel.GetRsmuMode() == RsmuMode.Rsmu && stateModel.GetNullable() == (uint?)((amdPboControl == AmdPboControl.Edc) ? 88 : 89) && stateModel.GetHardwareSensorResult() == ((amdPboControl != AmdPboControl.Edc) ? ((HardwareSensorResult)1) : ((HardwareSensorResult)0)))
		{
			if (!BoosterX.Core.CpuNameModelHelper2.TryGetValue(amdPboControl, out var _))
			{
				return "The direct-limit range policy is unavailable.";
			}
			return null;
		}
		return "The exact Raphael direct-limit protocol mapping is unavailable.";
	}

	internal static string FormatText3(CpuNameModel cpuNameModel, SourceModel7 sourceModel7)
	{
		if (IsValidCpuNameModel(cpuNameModel, AmdPboControl.Tdc))
		{
			return "ReviewedQualificationInForce: the exact-hardware TDC write (RSMU 0x57 plus the direct +0x20 limit readback) is already qualified on this CPU, so no repeat qualification write is required. The retired +0x50 secondary observation was reclassified as CPU/package power and does not affect this evidence.";
		}
		if (!IsValidAmdPboControl(AmdPboControl.Tdc, sourceModel7))
		{
			return "BlockedPendingPmTelemetryRequalification: live canonical PMTV 0x00540104 telemetry with StageRefreshIfStale/StageRefreshResponsive stages and TDC observed at offset 0x24 is required before a TDC write.";
		}
		return "LiveCanonicalPmTelemetryQualified";
	}

	internal static string FormatText4(CpuNameModel cpuNameModel, bool flag, bool flag2)
	{
		if (!flag)
		{
			return "Hardware qualification is disabled in this build.";
		}
		string text = CpuNameModelHelper2.FormatTextCpuNameModel(cpuNameModel, flag: true, flag2: true, flag3: false);
		if (text != null)
		{
			return text;
		}
		if (flag2)
		{
			return "An unfinished qualification marker exists. Reboot before another test.";
		}
		return null;
	}

	internal static bool TryGetValue(AmdPboControl amdPboControl, float? amount, out uint count2)
	{
		count2 = 0u;
		if (!IsValidSingle2(amount))
		{
			return false;
		}
		bool flag;
		switch (amdPboControl)
		{
		case AmdPboControl.ThermalLimit:
			return TryGetValueSingle(amount.Value, out count2);
		case AmdPboControl.Tdc:
		case AmdPboControl.Edc:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag && BoosterX.Core.CpuNameModelHelper2.TryGetValue(amdPboControl, out var uInt32Entry) && amount.Value >= (float)(uInt32Entry.GetUInt32() + 5))
		{
			uint val = (uint)Math.Floor(amount.Value * 0.85f);
			val = Math.Max(uInt32Entry.GetUInt32(), Math.Min(uInt32Entry.GetUInt322(), val));
			if ((float)(val + 3) > amount.Value)
			{
				return false;
			}
			count2 = val;
			return true;
		}
		return false;
	}

	internal static bool TryGetValueAmdPboControl(AmdPboControl amdPboControl, float? amount, float? amount2, out uint count3)
	{
		count3 = 0u;
		switch (amdPboControl)
		{
		case AmdPboControl.Edc:
		{
			if (IsValidSingle2(amount) && BoosterX.Core.CpuNameModelHelper2.TryGetValue(amdPboControl, out var uInt32Entry2) && !(amount.Value < (float)uInt32Entry2.GetUInt32()) && amount.Value <= (float)uInt32Entry2.GetUInt322())
			{
				return TryGetValue(amdPboControl, amount, out count3);
			}
			return false;
		}
		case AmdPboControl.ThermalLimit:
		{
			if (!IsValidSingle2(amount) || !IsValidSingle2(amount2) || !BoosterX.Core.CpuNameModelHelper2.TryGetValue(amdPboControl, out var uInt32Entry))
			{
				break;
			}
			float value = amount.Value;
			float value2 = amount2.Value;
			if (!(value < (float)(uInt32Entry.GetUInt32() + 5)) && !(value > (float)uInt32Entry.GetUInt322()) && !(value2 < 0f) && value2 <= 100f)
			{
				uint num = (uint)Math.Floor(value) - 5;
				float num2 = value2 + 10f;
				if (num >= uInt32Entry.GetUInt32() && num <= uInt32Entry.GetUInt322() && !((float)num >= value) && !((float)num < num2) && (float)(num + 5) <= value)
				{
					count3 = num;
					return true;
				}
				return false;
			}
			return false;
		}
		}
		return false;
	}

	private static bool TryGetValueSingle(float value, out uint count)
	{
		count = 0u;
		if (BoosterX.Core.CpuNameModelHelper2.TryGetValue(AmdPboControl.ThermalLimit, out var uInt32Entry) && !(value > (float)uInt32Entry.GetUInt322()) && value >= 80f)
		{
			uint val = (uint)Math.Floor(value) - 5;
			val = Math.Max(75u, Math.Min(84u, val));
			if (val >= uInt32Entry.GetUInt32() && val <= uInt32Entry.GetUInt322() && (float)(val + 5) <= value)
			{
				count = val;
				return true;
			}
			return false;
		}
		return false;
	}

	internal static float? ResolveSingle(AmdPboControl amdPboControl, SourceModel7 sourceModel7)
	{
		return amdPboControl switch
		{
			AmdPboControl.Tdc => sourceModel7?.GetMinimumModelManager4()?.GetMinimumModel34()?.Maximum, 
			AmdPboControl.Edc => null, 
			AmdPboControl.ThermalLimit => sourceModel7?.GetMinimumModelManager4()?.GetMinimumModel319()?.Maximum, 
			_ => null, 
		};
	}

	internal static bool IsValidAmdPboControl(AmdPboControl amdPboControl, SourceModel7 sourceModel7)
	{
		if (amdPboControl == AmdPboControl.Tdc)
		{
			return ContainsItem(sourceModel7);
		}
		return false;
	}

	private static bool ContainsItem(SourceModel7 sourceModel7)
	{
		if (sourceModel7 != null && sourceModel7.GetUInt32() == 5505284 && sourceModel7.GetExplicitMode() == ExplicitMode.StageRefreshIfStale && sourceModel7.GetExplicitLiveMode() == ExplicitLiveMode.StageRefreshResponsive && sourceModel7.GetFlag() && sourceModel7.GetFlag2() && sourceModel7.States.Contains(ResolveSuccessMode.LiveTableObserved) && sourceModel7.States.Contains(ResolveSuccessMode.WorkloadQualityValid) && sourceModel7.States.Contains(ResolveSuccessMode.StageRefreshResponsive) && sourceModel7.States.Contains(ResolveSuccessMode.SnapshotRefreshSuccessful) && IsValidMinimumModelManager(sourceModel7.GetMinimumModelManager()) && IsValidMinimumModelManager(sourceModel7.GetMinimumModelManager4()) && IsValidMinimumModelManager(sourceModel7.GetMinimumModelManager5()) && (sourceModel7.GetMinimumModelManager2() == null || IsValidMinimumModelManager(sourceModel7.GetMinimumModelManager2())))
		{
			if (sourceModel7.GetObservedExpectedDynamicsMode2() == ObservedExpectedDynamicsMode.ObservedExpectedDynamics && IsValidSingle(sourceModel7.GetMinimumModelManager().GetNullable4()) && (sourceModel7.GetMinimumModelManager2() == null || IsValidSingle(sourceModel7.GetMinimumModelManager2().GetNullable4())) && IsValidSingle(sourceModel7.GetMinimumModelManager4().GetNullable4()))
			{
				return IsValidSingle(sourceModel7.GetMinimumModelManager5().GetNullable4());
			}
			return false;
		}
		return false;
	}

	private static bool IsValidMinimumModelManager(MinimumModelManager minimumModelManager)
	{
		if (minimumModelManager != null && minimumModelManager.GetFlag10() && minimumModelManager.GetFlag3() && minimumModelManager.GetNullable15().HasValue && minimumModelManager.GetNullable16().HasValue)
		{
			return minimumModelManager.GetNullable16().Value > minimumModelManager.GetNullable15().Value;
		}
		return false;
	}

	private static bool IsValidSingle(float? value)
	{
		if (value.HasValue && !float.IsNaN(value.Value) && !float.IsInfinity(value.Value))
		{
			return value.Value > 0f;
		}
		return false;
	}

	internal static bool IsValidAmdPboControl2(AmdPboControl amdPboControl, float amount, float? amount2, uint count3)
	{
		if (!IsValidSingle2(amount2))
		{
			return false;
		}
		if (amdPboControl == AmdPboControl.ThermalLimit)
		{
			if (amount >= (float)(count3 + 5) && amount2.Value >= (float)(count3 - 2) && amount2.Value <= (float)(count3 + 3))
			{
				return amount2.Value <= amount - 2f;
			}
			return false;
		}
		float num = Math.Max(2f, (float)count3 * 0.05f);
		if (amount >= (float)(count3 + 3) && amount2.Value <= (float)count3 + num)
		{
			return amount2.Value <= amount - 2f;
		}
		return false;
	}

	private static bool IsValidSingle2(float? value)
	{
		if (value.HasValue && !float.IsNaN(value.Value))
		{
			return !float.IsInfinity(value.Value);
		}
		return false;
	}
}
