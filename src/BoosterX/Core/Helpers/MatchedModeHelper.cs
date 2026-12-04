using System;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal static class MatchedModeHelper
{
	internal static MatchedMode ResolveMatchedMode(CpuIdentityModel cpuIdentityModel, CpuIdentityModel cpuIdentityModel2, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input3, string text4, int count5, DateTime timestamp, DateTime timestamp2)
	{
		if (CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, cpuNameModel, input3, text4, cpuIdentityModel?.CompletedUtc ?? default(DateTime)) == null && CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel2, cpuNameModel, input3, text4, timestamp2) == null && !(cpuIdentityModel.CompletedUtc > timestamp) && !(cpuIdentityModel2.StartedUtc < timestamp))
		{
			if (cpuIdentityModel.Cores.Any((PhysicalCoreIndexModel physicalCoreIn2) => physicalCoreIn2.SignedInt16Interpretation == count5))
			{
				return MatchedMode.NoChangeDemonstrated;
			}
			if (!cpuIdentityModel2.Cores.All((PhysicalCoreIndexModel physicalCoreIn3) => physicalCoreIn3.SignedInt16Interpretation == count5))
			{
				return MatchedMode.Mismatch;
			}
			return MatchedMode.Matched;
		}
		return MatchedMode.Incomplete;
	}
}
