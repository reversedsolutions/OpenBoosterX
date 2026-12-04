using System;

namespace BoosterX.Core;

internal static class TimeSpanHelper
{
	internal static class SubEntry
	{
	}

	internal static TimeSpan GetTimeSpan()
	{
		return TimeSpan.FromSeconds(2.0);
	}

	internal static TimeSpan GetTimeSpan2()
	{
		return TimeSpan.FromSeconds(15.0);
	}

	internal static TimeSpan GetTimeSpan3()
	{
		return TimeSpan.FromSeconds(1.0);
	}

	internal static CoreController31 ResolveCoreController31(IntegerMode integerMode, bool flag)
	{
		switch (integerMode)
		{
		default:
			return new CoreController31("mixed.wholecpu", "mixed", "continuous");
		case IntegerMode.Mixed:
			return new CoreController31("mixed.wholecpu", "mixed", "continuous");
		case IntegerMode.Heavy:
			if (!flag)
			{
				return new CoreController31("fp64.sse2", "sse2", "continuous");
			}
			return new CoreController31("fma64.avx2", "avx2", "continuous");
		case IntegerMode.Integer:
		case IntegerMode.CalculationVerified:
			return new CoreController31("integer.a", "sse2", "continuous");
		case IntegerMode.CalculationVerifiedB:
			return new CoreController31("integer.b", "sse2", "continuous");
		case IntegerMode.Burst:
			return new CoreController31("fp32.sse2", "sse2", "burst");
		case IntegerMode.HighBoost:
			return new CoreController31("highboost.sse2", "sse2", "continuous");
		case IntegerMode.IdleWake:
			return new CoreController31("integer.a", "sse2", "idle_wake");
		}
	}
}
