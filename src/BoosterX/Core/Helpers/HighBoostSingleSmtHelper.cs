using System;

namespace BoosterX.Core;

internal static class HighBoostSingleSmtHelper
{
	internal static NameModelEntry2 ResolveNameModelEntry2(int value, SingleManager3 singleManager3)
	{
		NameModelEntry2 nameModelEntry = new NameModelEntry2();
		nameModelEntry.SetNameModel9(new BoosterX.Core.ArrayReadOnlyList<NameModel9>(new NameModel9[3]
		{
			ResolveNameModel9("HighBoostSingleSmt", value, (ThreadMode)0, IntegerMode.HighBoost, singleManager3, TimeSpan.FromSeconds(8.0)),
			ResolveNameModel9("SameCoreBothSmt", value, (ThreadMode)1, IntegerMode.CalculationVerified, singleManager3, TimeSpan.FromSeconds(8.0)),
			ResolveNameModel9("BurstSameCore", value, (ThreadMode)1, IntegerMode.Burst, singleManager3, TimeSpan.FromSeconds(8.0))
		}));
		return nameModelEntry;
	}

	private static NameModel9 ResolveNameModel9(string value, int count, ThreadMode threadMode, IntegerMode integerMode, SingleManager3 singleManager3, TimeSpan timeout)
	{
		NameModel9 nameModel = new NameModel9();
		nameModel.Name = value;
		nameModel.SetKindModel7(KindModel7.Create(count, threadMode));
		TimeSpanManager timeSpanManager = new TimeSpanManager();
		timeSpanManager.SetText(value);
		timeSpanManager.SetIntegerMode(integerMode);
		timeSpanManager.SetTimeSpan(timeout);
		timeSpanManager.SetTimeSpan2(TimeSpan.FromMilliseconds(500.0));
		timeSpanManager.SetTimeSpan3(TimeSpan.FromSeconds(5.0));
		timeSpanManager.SetSingle(singleManager3.GetSingle());
		timeSpanManager.SetSingle2(singleManager3.GetSingle2());
		timeSpanManager.SetTimeSpan5(TimeSpan.FromMilliseconds(40.0));
		nameModel.SetTimeSpanManager(timeSpanManager);
		return nameModel;
	}
}
