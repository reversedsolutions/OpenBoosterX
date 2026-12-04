using System;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal static class CpuNameModelHelper2
{
	internal static bool IsValidCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		return IsValidCpuNameModel3(cpuNameModel, AmdPboControl.Ppt);
	}

	internal static bool IsValidUInt32(uint value)
	{
		return IsValidAmdPboControl(AmdPboControl.Ppt, value);
	}

	internal static bool TryGetValue(AmdPboControl amdPboControl, out UInt32Entry uInt32Entry)
	{
		uInt32Entry = null;
		if (!BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValue(amdPboControl, out var minimumModel))
		{
			return false;
		}
		uInt32Entry = new UInt32Entry(minimumModel.Minimum, minimumModel.Maximum, minimumModel.Step);
		return true;
	}

	internal static bool TryGetValueCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, AmdPboControl amdPboControl, out UInt32Entry uInt32Entry)
	{
		uInt32Entry = null;
		if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, amdPboControl, out var stateModel) && stateModel.GetMinimumModel() != null)
		{
			uInt32Entry = new UInt32Entry(stateModel.GetMinimumModel().Minimum, stateModel.GetMinimumModel().Maximum, stateModel.GetMinimumModel().Step);
			return true;
		}
		return false;
	}

	internal static bool TryGetValueUInt32(uint value, out int count, out int count2)
	{
		count = 0;
		count2 = 0;
		if (value == 0)
		{
			return false;
		}
		count = -200;
		long val = (long)value + 200L;
		count2 = (int)Math.Min(val, 65535L) - (int)value;
		return count2 >= count;
	}

	internal static bool IsValidAmdPboControl(AmdPboControl amdPboControl, uint count)
	{
		if (TryGetValue(amdPboControl, out var uInt32Entry) && count >= uInt32Entry.GetUInt32())
		{
			return count <= uInt32Entry.GetUInt322();
		}
		return false;
	}

	internal static bool IsValidAmdPboControl2(AmdPboControl amdPboControl, uint count, uint count2)
	{
		if (count <= int.MaxValue)
		{
			return IsValidAmdPboControl3(amdPboControl, checked((int)count), count2);
		}
		return false;
	}

	internal static bool IsValidAmdPboControl3(AmdPboControl amdPboControl, int count, uint count2)
	{
		if (amdPboControl != AmdPboControl.BoostOverride)
		{
			if (count >= 0)
			{
				return IsValidAmdPboControl(amdPboControl, checked((uint)count));
			}
			return false;
		}
		if (TryGetValueUInt32(count2, out var count3, out var count4) && count >= count3)
		{
			return count <= count4;
		}
		return false;
	}

	internal static bool TryGetValueAmdPboControl(AmdPboControl amdPboControl, uint count, uint count2, out uint count3)
	{
		if (count > int.MaxValue)
		{
			count3 = 0u;
			return false;
		}
		return TryGetValue2(amdPboControl, checked((int)count), count2, out count3);
	}

	internal static bool TryGetValue2(AmdPboControl amdPboControl, int count, uint count2, out uint count3)
	{
		count3 = ((count >= 0) ? checked((uint)count) : 0u);
		if (amdPboControl != AmdPboControl.BoostOverride)
		{
			return count >= 0;
		}
		return UInt32Helper4.TryGetValueUInt32(count2, count, out count3);
	}

	internal static bool IsValidCpuNameModel2(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, AmdPboControl amdPboControl, uint count2)
	{
		return CreateBoolean(cpuNameModel, amdPboControl, count2, cpuNameModel?.GetReasonModel14()?.GetNullable8() ?? (cpuNameModel?.GetUInt32Manager()?.GetNullable13()).GetValueOrDefault());
	}

	internal static bool CreateBoolean(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, AmdPboControl amdPboControl, long count2, uint count3)
	{
		return AmdPboProductBlockBusyHelper.ResolveMinimumModel2(amdPboControl, cpuNameModel, count3, flag3: true)?.ContainsItem(count2) ?? false;
	}

	internal static bool IsValidCpuNameModel3(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, AmdPboControl amdPboControl)
	{
		if (cpuNameModel != null && cpuNameModel.GetFlag4() && cpuNameModel.State == NotAmdMode.ReadyForValidatedRuntimeTuning)
		{
			if (!AmdPboProductBlockRangeUnknownHelper.IsValidCpuNameModel(cpuNameModel))
			{
				return false;
			}
			return AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, null, null).Any((CSummitCPUModeManager cSummitCPUMode2) => cSummitCPUMode2.GetAmdPboControl() == amdPboControl && cSummitCPUMode2.GetFlag6());
		}
		return false;
	}

	internal static string FormatText(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		return $"{cpuNameModel?.GetNullable():X}:{cpuNameModel?.GetNullable2():X}:{cpuNameModel?.GetNullable4():X}:{cpuNameModel?.GetCSummitCPUMode()}:{cpuNameModel?.GetAm4V2Mode()}";
	}

	internal static bool IsValidCpuNameModel4(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, AmdPboControl amdPboControl)
	{
		if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCSummitCPUMode(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, amdPboControl, out var stateModel))
		{
			return stateModel.GetFlag11();
		}
		return false;
	}
}
