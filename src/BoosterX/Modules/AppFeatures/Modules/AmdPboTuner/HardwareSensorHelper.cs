using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class HardwareSensorHelper
{
	internal static RyzenSmuCommandResult ResolveRyzenSmuCommandResult(CpuNameModel cpuNameModel, RyzenSmuCommandRequest ryzenSmuCommandRequest)
	{
		uint? num = cpuNameModel?.GetUInt32Manager()?.GetNullable6();
		if (num.HasValue)
		{
			uint valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault != 0 && cpuNameModel.GetUInt32Manager().GetNullable5().HasValue)
			{
				RyzenSmu ryzenSmu = null;
				try
				{
					ryzenSmu = new RyzenSmu();
					if (ryzenSmu.GetSmuVersion() != valueOrDefault || ryzenSmu.GetCodeName() != cpuNameModel.GetUInt32Manager().GetNullable5().Value)
					{
						throw new InvalidOperationException("The runtime RyzenSMU target changed after baseline validation.");
					}
					return ryzenSmu.ExecuteTransaction(new BoosterX.Core.SingleItemReadOnlyList<RyzenSmuCommandRequest>(ryzenSmuCommandRequest)).Commands.Single();
				}
				finally
				{
					ryzenSmu?.Close();
				}
			}
		}
		throw new InvalidOperationException("The runtime SMU identity is unavailable.");
	}

	internal static IReadOnlyList<RyzenSmuCommandResult> ResolveRyzenSmuCommandResultRyzenSmuCommandRequest(IReadOnlyList<RyzenSmuCommandRequest> items)
	{
		RyzenSmu ryzenSmu = null;
		try
		{
			ryzenSmu = new RyzenSmu();
			return ryzenSmu.ExecuteTransaction(items).Commands;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}
}
