using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.StresserX;

internal static class StresserXErrorHelper
{
	internal static BoosterX.Core.PassedMode ResolvePassedMode(WorkloadPerformanceModel workloadPerformanceModel, int count, IReadOnlyCollection<int> items)
	{
		if (workloadPerformanceModel == null)
		{
			return BoosterX.Core.PassedMode.InfrastructureFailure;
		}
		bool flag;
		if (flag = workloadPerformanceModel.Status == PassedMode2.WorkerFailure)
		{
			bool flag2;
			switch (workloadPerformanceModel.Failure)
			{
			default:
				flag2 = false;
				break;
			case "StresserXUnsupportedException":
			case "StresserXPackageUnavailableException":
			case "StresserXLaunchFailureException":
			case "StresserXProtocolErrorException":
				flag2 = true;
				break;
			}
			flag = flag2;
		}
		if (flag)
		{
			return BoosterX.Core.PassedMode.InfrastructureFailure;
		}
		switch (workloadPerformanceModel.Status)
		{
		default:
			return BoosterX.Core.PassedMode.InfrastructureFailure;
		case PassedMode2.Passed:
			return BoosterX.Core.PassedMode.Passed;
		case PassedMode2.WheaError:
			return ResolvePassedModeWorkloadPerformanceModel(workloadPerformanceModel, count, items);
		case PassedMode2.ThermalAbort:
			return BoosterX.Core.PassedMode.EnvironmentalAbort;
		case PassedMode2.Cancelled:
			return BoosterX.Core.PassedMode.Cancelled;
		case PassedMode2.Timeout:
		case PassedMode2.TelemetryInsufficient:
		case PassedMode2.EvidenceInsufficient:
			return BoosterX.Core.PassedMode.InfrastructureFailure;
		case PassedMode2.WorkerFailure:
		case PassedMode2.WorkloadStoppedUnexpectedly:
		case PassedMode2.CalculationMismatch:
		case PassedMode2.InterruptedByReboot:
			return BoosterX.Core.PassedMode.CandidateInstability;
		}
	}

	private static BoosterX.Core.PassedMode ResolvePassedModeWorkloadPerformanceModel(WorkloadPerformanceModel workloadPerformanceModel, int count, IReadOnlyCollection<int> items)
	{
		if (workloadPerformanceModel.WheaEvents.Any((EventIdModel eventIdModel2) => eventIdModel2.NormalizedCoreIndex == count || (eventIdModel2.NormalizedCoreIndex.HasValue && (items?.Contains(eventIdModel2.NormalizedCoreIndex.Value) ?? false))))
		{
			return BoosterX.Core.PassedMode.CandidateInstability;
		}
		return BoosterX.Core.PassedMode.SystemInstabilityAmbiguous;
	}
}
