using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class WorkloadPerformanceModel
{
	public StageModel2 WorkloadPerformance { get; set; }

	public Guid SessionId { get; set; }

	public DateTime StartedUtc { get; set; }

	public DateTime FinishedUtc { get; set; }

	public TimeSpan Duration => FinishedUtc - StartedUtc;

	public KindModel7 Target { get; set; }

	public PassedMode2 Status { get; set; }

	public int WorkerCount { get; set; }

	public string Failure { get; set; }

	public ExpectedSamplesModel Telemetry { get; set; }

	public IReadOnlyList<EventIdModel> WheaEvents { get; set; } = Array.Empty<EventIdModel>();


	public bool WheaMonitoringAvailable { get; set; }

	public string WheaMonitoringFailure { get; set; }

	public string WorkloadStage { get; set; }

	public string FirstFailingStage { get; set; }

	public long CalculationBlocksCompleted { get; set; }

	public int CalculationErrorCount { get; set; }

	public WorkerIndexModel FirstCalculationMismatch { get; set; }

	public NormalizedCoreIndexModel TargetCoreEvidence { get; set; }

	public IReadOnlyList<GroupModel> TargetedLogicalProcessors { get; set; } = Array.Empty<GroupModel>();


	public Guid? ProfileSessionId { get; set; }

	public string ValidationProfile { get; set; }

	public string ValidationEnvironment { get; set; }

	public string ValidationScope { get; set; }

	public int? AppliedCurveOptimizer { get; set; }

	public int TransitionCount { get; set; }

	public int LoadPhaseCount { get; set; }

	public int IdlePhaseCount { get; set; }

	public double BlocksPerSecond
	{
		get
		{
			if (!(Duration.TotalSeconds > 0.0))
			{
				return 0.0;
			}
			return (double)CalculationBlocksCompleted / Duration.TotalSeconds;
		}
	}
}
