using System;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Core;

internal static class AmdRuntimeHelper
{
	internal static bool IsValidCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel)
	{
		uint? num = cpuNameModel?.GetUInt32Manager()?.GetNullable6();
		if (num.HasValue)
		{
			uint valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(cpuNameModel.GetNullable(), cpuNameModel.GetNullable2(), cpuNameModel.GetNullable4());
				if (cpuNameModel.GetFlag() && cpuNameModel.GetUInt32Manager().GetNullable5().HasValue && reasonModel.GetFlag2() && reasonModel.GetCSummitCPUMode() == cpuNameModel.GetCSummitCPUMode2())
				{
					RyzenSmu ryzenSmu = null;
					try
					{
						ryzenSmu = new RyzenSmu();
						if (ryzenSmu.GetSmuVersion() != valueOrDefault)
						{
							return false;
						}
						if (ryzenSmu.GetCodeName() != cpuNameModel.GetUInt32Manager().GetNullable5().Value)
						{
							return false;
						}
						return true;
					}
					catch (Exception ex)
					{
						AppLogger.Debug("[AmdRuntime] Identity recheck failed: " + ex.GetType().Name);
						return false;
					}
					finally
					{
						ryzenSmu?.Close();
					}
				}
				return false;
			}
		}
		return false;
	}
}
