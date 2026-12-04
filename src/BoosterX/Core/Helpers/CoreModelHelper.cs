using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class CoreModelHelper
{
	internal static IReadOnlyList<CoreModel6> ResolveCoreModel6(NormalizedCoreIndexModelManager input, SingleManager3 singleManager3)
	{
		if (input == null)
		{
			throw new ArgumentNullException("topology");
		}
		if (singleManager3 == null)
		{
			throw new ArgumentNullException("thermal");
		}
		return input.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore3) => normalizedCore3.CcdIndex.GetValueOrDefault(int.MaxValue)).ThenBy((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.CoreIndexWithinCcd.GetValueOrDefault(int.MaxValue))
			.ThenBy((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.NormalizedCoreIndex)
			.Select(delegate(NormalizedCoreIndexModel normalizedCore7)
			{
				CoreModel6 coreModel = new CoreModel6();
				coreModel.Core = normalizedCore7;
				coreModel.SetNameModel9(new BoosterX.Core.ArrayReadOnlyList<NameModel9>(new NameModel9[5]
				{
					ResolveNameModel9("HighBoostSingleSmt", normalizedCore7.NormalizedCoreIndex, (ThreadMode)0, IntegerMode.HighBoost, singleManager3, TimeSpan.FromSeconds(4.0)),
					ResolveNameModel9("CalculationPatternABothSmt", normalizedCore7.NormalizedCoreIndex, (ThreadMode)1, IntegerMode.CalculationVerified, singleManager3, TimeSpan.FromSeconds(3.0)),
					ResolveNameModel9("CalculationPatternBBothSmt", normalizedCore7.NormalizedCoreIndex, (ThreadMode)1, IntegerMode.CalculationVerifiedB, singleManager3, TimeSpan.FromSeconds(3.0)),
					ResolveNameModel9("BurstTransitionsBothSmt", normalizedCore7.NormalizedCoreIndex, (ThreadMode)1, IntegerMode.Burst, singleManager3, TimeSpan.FromSeconds(3.0)),
					ResolveNameModel9("IdleWakeBothSmt", normalizedCore7.NormalizedCoreIndex, (ThreadMode)1, IntegerMode.IdleWake, singleManager3, TimeSpan.FromSeconds(3.0))
				}));
				return coreModel;
			})
			.ToArray();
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
		timeSpanManager.SetTimeSpan5(TimeSpan.FromMilliseconds(80.0));
		timeSpanManager.SetTimeSpan6(TimeSpan.FromMilliseconds(25.0));
		timeSpanManager.SetTimeSpan7(TimeSpan.FromMilliseconds(50.0));
		nameModel.SetTimeSpanManager(timeSpanManager);
		return nameModel;
	}
}
