using System;

namespace BoosterX.Core;

internal static class StateModel3
{
	public static State3 State
	{
		get
		{
			State3 state = ResolveState3(AppSettings.Stored.GetPreOptimizationBenchmarkState());
			if (state == (State3)1 && string.IsNullOrWhiteSpace(GetText()))
			{
				return (State3)0;
			}
			return state;
		}
	}

	public static string GetText()
	{
		return AppSettings.Stored.GetPreOptimizationBenchmarkRunId();
	}

	public static void RunAction(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("A completed baseline benchmark requires a run ID.", "value");
		}
		AppSettings.Stored.SetPreOptimizationBenchmarkRunId(value);
		AppSettings.Stored.SetPreOptimizationBenchmarkState("Completed");
	}

	public static void RunAction2()
	{
		AppSettings.Stored.SetPreOptimizationBenchmarkRunId(null);
		AppSettings.Stored.SetPreOptimizationBenchmarkState("Skipped");
	}

	internal static State3 ResolveState3(string value)
	{
		if (string.Equals(value, "Completed", StringComparison.OrdinalIgnoreCase))
		{
			return (State3)1;
		}
		if (string.Equals(value, "Skipped", StringComparison.OrdinalIgnoreCase))
		{
			return (State3)2;
		}
		return (State3)0;
	}
}
