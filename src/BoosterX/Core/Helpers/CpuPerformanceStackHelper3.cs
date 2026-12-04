using System.Diagnostics;

namespace BoosterX.Core;

internal static class CpuPerformanceStackHelper3
{
	[Conditional("DEBUG")]
	public static void RunAction(string value)
	{
		AppLogger.Debug("[CpuPerformanceStack][Analysis] " + value);
	}
}
