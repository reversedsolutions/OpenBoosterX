using System.Threading;

namespace BoosterX.Core;

internal static class AmdRuntimeSessionSummaryHelper
{
	private static int _count;

	private static int _count2;

	internal static int CalculateValue()
	{
		return Volatile.Read(ref _count);
	}

	internal static void AddEntry(int value)
	{
		Interlocked.Add(ref _count, value);
	}

	internal static void RunAction()
	{
		if (Interlocked.Exchange(ref _count2, 1) == 0)
		{
			AppLogger.Info($"[AmdRuntimeSessionSummary] parameter_writes={CalculateValue()};");
		}
	}
}
