using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;

namespace BoosterX.Core;

internal static class HighBoostHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public uint Count;

		public TimeSpanManager4 TimeSpanManager4;

		public AlgorithmVersionModel AlgorithmVersionModel;

		public List<NameModel9> List;

		public float? Amount;

		public float? Amount2;

		public CoreModel2 CoreModel2;
	}

	[CompilerGenerated]
	private sealed class LocalClosure2
	{
		public HashSet<int> _set;

		public List<NameModel9> List;

		public TimeSpanManager4 TimeSpanManager4;

		public TimeSpan Duration;

		public float? Amount;

		public float? Amount2;

		public CoreModel2 CoreModel2;

		internal bool ContainsItem(NormalizedCoreIndexModel normalizedCore25)
		{
			if (_set.Count != 0)
			{
				return _set.Contains(normalizedCore25.NormalizedCoreIndex);
			}
			return true;
		}

		internal void AddEntry(string value26, IEnumerable<NormalizedCoreIndexModel> items26P1, IntegerMode integerMode26P2, bool flag326P3, ThreadMode? threadMode26P4, bool flag526P5, int count626P6)
		{
			NormalizedCoreIndexModel[] array = items26P1.Distinct().ToArray();
			if (array.Length != 0)
			{
				List<NameModel9> list = List;
				NameModel9 nameModel = new NameModel9();
				nameModel.Name = value26;
				nameModel.SetInt32(array.Select((NormalizedCoreIndexModel normalizedCore17) => normalizedCore17.NormalizedCoreIndex).ToArray());
				nameModel.SetTimeSpan(flag526P5 ? TimeSpanManager4.GetTimeSpan2() : TimeSpan.Zero);
				nameModel.SetKindModel7((array.Length != 1 || !threadMode26P4.HasValue) ? KindModel7.GetInstance2() : KindModel7.Create(array[0].NormalizedCoreIndex, threadMode26P4.Value));
				TimeSpanManager timeSpanManager = new TimeSpanManager();
				timeSpanManager.SetText(value26);
				timeSpanManager.SetIntegerMode(integerMode26P2);
				timeSpanManager.SetTimeSpan(Duration);
				timeSpanManager.SetTimeSpan2(ResolveTimeSpan(Duration));
				timeSpanManager.SetSingle(Amount);
				timeSpanManager.SetSingle2(Amount2);
				timeSpanManager.SetFlag(flag326P3);
				timeSpanManager.SetNumberInt32(CoreModel2.GetNumber());
				timeSpanManager.SetNumber(count626P6);
				timeSpanManager.SetFlagBoolean(enabled: true);
				nameModel.SetTimeSpanManager(timeSpanManager);
				list.Add(nameModel);
			}
		}

		internal bool IsValidNormalizedCoreIndexModel(NormalizedCoreIndexModel normalizedCore27, int count27P1)
		{
			return count27P1 % 2 == CoreModel2.GetNumber2() % 2;
		}
	}

	internal static NormalizedCoreIndexModelManager ResolveNormalizedCoreIndexModelManager(int value, NormalizedCoreIndexModelManager input1)
	{
		if (input1 != null && input1.GetReadOnlyList().Count > 0)
		{
			return input1;
		}
		NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = new NormalizedCoreIndexModelManager();
		normalizedCoreIndexModelManager.SetNormalizedCoreIndexModel(Enumerable.Range(0, Math.Max(1, value)).Select((int value3) => new NormalizedCoreIndexModel
		{
			NormalizedCoreIndex = value3,
			CcdIndex = value3 / 8,
			CoreIndexWithinCcd = value3 % 8
		}).ToArray());
		return normalizedCoreIndexModelManager;
	}

	private static double CreateDouble(AmdAutoCoOptionManager amdAutoCoOptionManager)
	{
		return amdAutoCoOptionManager.GetReadOnlyList().Sum((NameModel9 nameModel94) => nameModel94.GetTimeSpanManager().GetTimeSpan().TotalSeconds + nameModel94.GetTimeSpan().TotalSeconds);
	}

	internal static double CalculateValue(NormalizedCoreIndexModelManager input, AlgorithmVersionModel algorithmVersionModel, bool flag2)
	{
		CoreModel2 coreModel = new CoreModel2();
		coreModel.SetAlgorithmVersionModel(algorithmVersionModel);
		coreModel.SetLegacyMode(flag2 ? LegacyMode.RangeFloorValidation : LegacyMode.VectorScreening);
		coreModel.SetAmdAutoCoOption(flag2 ? ((AmdAutoCoOption)5) : ((AmdAutoCoOption)4));
		return CreateDouble(ResolveAmdAutoCoOptionManager2(input, coreModel, null, null, null, null));
	}

	internal static double CalculateValueAlgorithmVersionModel(AlgorithmVersionModel algorithmVersionModel)
	{
		return CreateDouble(ResolveAmdAutoCoOptionManager((AmdAutoCoOption)6, 0, null, null, null, algorithmVersionModel, flag6: true, LegacyMode.CoreValidation, 0)) * (double)algorithmVersionModel.ConfirmationRounds;
	}

	internal static double CalculateValueNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input, AlgorithmVersionModel algorithmVersionModel)
	{
		double num = CreateDouble(ResolveAmdAutoCoOptionManager((AmdAutoCoOption)3, 0, null, null, null, algorithmVersionModel, flag6: false, LegacyMode.FinalVectorValidation, 0));
		int num2 = input.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.CcdIndex).Distinct()
			.Count();
		if (algorithmVersionModel.ConservativeRepeat && num2 > 1)
		{
			num += (double)(num2 * algorithmVersionModel.FinalPerCoreSeconds);
		}
		return num * (double)algorithmVersionModel.CombinedRounds;
	}

	internal static double CalculateValue2(NormalizedCoreIndexModelManager input, AlgorithmVersionModel algorithmVersionModel, LegacyMode legacyMode)
	{
		if (legacyMode == LegacyMode.MemoryValidation)
		{
			return 3 * algorithmVersionModel.Count5 * (algorithmVersionModel.Count4 + ((algorithmVersionModel.Mode == AmdAutoCoPreset.Fast) ? 1 : 3));
		}
		CoreModel2 coreModel = new CoreModel2();
		coreModel.SetAlgorithmVersionModel(algorithmVersionModel);
		coreModel.SetLegacyMode(legacyMode);
		return CreateDouble(ResolveAmdAutoCoOptionManagerNormalizedCoreIndexModelManager(input, coreModel, null, null, null, null));
	}

	internal static double CalculateValue3(NormalizedCoreIndexModelManager input, AlgorithmVersionModel algorithmVersionModel)
	{
		return (double)input.GetReadOnlyList().Count * CalculateValueAlgorithmVersionModel(algorithmVersionModel) + CalculateValueNormalizedCoreIndexModelManager(input, algorithmVersionModel) + new LegacyMode[4]
		{
			LegacyMode.PartialVectorValidation,
			LegacyMode.SchedulerValidation,
			LegacyMode.PostLoadTransition,
			LegacyMode.MemoryValidation
		}.Sum((LegacyMode legacyMode23) => CalculateValue2(input, algorithmVersionModel, legacyMode23)) + (double)algorithmVersionModel.Count6;
	}

	internal static AmdAutoCoOptionManager ResolveAmdAutoCoOptionManager(AmdAutoCoOption amdAutoCoOption, int count, float? amount2, float? amount3, TimeSpanManager4 timeSpanManager4, AlgorithmVersionModel algorithmVersionModel, bool flag6, LegacyMode legacyMode, int count8)
	{
		algorithmVersionModel?.RunAction();
		int? num = algorithmVersionModel?.MaximumTemperatureCelsius;
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			amount3 = Math.Min(amount3 ?? ((float)valueOrDefault), valueOrDefault);
			if (amount2 >= amount3)
			{
				amount2 = null;
			}
		}
		bool flag7 = timeSpanManager4 != null;
		TimeSpanManager4 timeSpanManager5;
		if (timeSpanManager4 == null)
		{
			if (algorithmVersionModel != null)
			{
				timeSpanManager5 = algorithmVersionModel.GetTimeSpanManager4();
				if (timeSpanManager5 != null)
				{
					goto IL_00ee;
				}
			}
			timeSpanManager5 = new TimeSpanManager4();
			goto IL_00ee;
		}
		goto IL_00f3;
		IL_00ee:
		timeSpanManager4 = timeSpanManager5;
		goto IL_00f3;
		IL_00f3:
		TimeSpan timeSpan2;
		if (!flag6 && amdAutoCoOption != (AmdAutoCoOption)6 && (legacyMode != LegacyMode.RangeFloorValidation || amdAutoCoOption >= (AmdAutoCoOption)4))
		{
			TimeSpan timeSpan;
			switch (amdAutoCoOption)
			{
			case (AmdAutoCoOption)0:
				timeSpan = timeSpanManager4.GetTimeSpan4();
				break;
			case (AmdAutoCoOption)1:
				timeSpan = timeSpanManager4.GetTimeSpan5();
				break;
			case (AmdAutoCoOption)2:
				timeSpan = timeSpanManager4.GetTimeSpan6();
				break;
			default:
				timeSpan = timeSpanManager4.GetTimeSpan7();
				break;
			case (AmdAutoCoOption)4:
			case (AmdAutoCoOption)5:
				timeSpan = timeSpanManager4.GetTimeSpan5();
				break;
			}
			timeSpan2 = timeSpan;
		}
		else
		{
			timeSpan2 = timeSpanManager4.GetTimeSpan7();
		}
		TimeSpan timeout = timeSpan2;
		List<NameModel9> list = new List<NameModel9>(5)
		{
			ResolveNameModel9("HighBoost", count, (ThreadMode)0, IntegerMode.HighBoost, timeout, amount2, amount3),
			ResolveNameModel9("CalculationA", count, (ThreadMode)1, IntegerMode.CalculationVerified, timeout, amount2, amount3),
			ResolveNameModel9("CalculationB", count, (ThreadMode)1, IntegerMode.CalculationVerifiedB, timeout, amount2, amount3),
			ResolveNameModel9("Burst", count, (ThreadMode)1, IntegerMode.Burst, timeout, amount2, amount3),
			ResolveNameModel9("IdleWake", count, (ThreadMode)1, IntegerMode.IdleWake, timeout, amount2, amount3)
		};
		if (algorithmVersionModel != null && algorithmVersionModel.IncludeMixed)
		{
			list.Add(ResolveNameModel9("Mixed", count, (ThreadMode)1, IntegerMode.Mixed, timeout, amount2, amount3));
		}
		if (algorithmVersionModel != null && algorithmVersionModel.IncludeHeavy)
		{
			list.Add(ResolveNameModel9("Heavy", count, (ThreadMode)1, IntegerMode.Heavy, timeout, amount2, amount3));
		}
		if (algorithmVersionModel?.ConservativeRepeat ?? (amdAutoCoOption == (AmdAutoCoOption)2))
		{
			list.Add(ResolveNameModel9("ConservativeRepeat", count, (ThreadMode)1, IntegerMode.CalculationVerifiedB, timeout, amount2, amount3));
		}
		if (amdAutoCoOption == (AmdAutoCoOption)3)
		{
			List<NameModel9> list2 = list;
			NameModel9 nameModel99 = new NameModel9();
			nameModel99.Name = "FinalCombinedAllCore";
			nameModel99.SetKindModel7(KindModel7.GetInstance());
			nameModel99.SetTimeSpanManager(ResolveTimeSpanManager("FinalCombinedAllCore", IntegerMode.CalculationVerified, timeSpanManager4.GetTimeSpan8(), amount2, amount3));
			list2.Add(nameModel99);
		}
		if ((legacyMode == LegacyMode.BaselineSanity || legacyMode == LegacyMode.GlobalSanity) ? true : false)
		{
			List<NameModel9> list3 = new List<NameModel9>(1);
			NameModel9 nameModel100 = new NameModel9();
			nameModel100.Name = legacyMode.ToString();
			nameModel100.SetKindModel7(KindModel7.GetInstance());
			nameModel100.SetTimeSpanManager(ResolveTimeSpanManager(legacyMode.ToString(), IntegerMode.CalculationVerified, flag7 ? timeSpanManager4.GetTimeSpan4() : TimeSpan.FromSeconds(algorithmVersionModel?.Count2 ?? 4), amount2, amount3));
			list3.Add(nameModel100);
			list = list3;
		}
		else if ((uint)(legacyMode - 4) <= 2u)
		{
			list = list.Where(delegate(NameModel9 nameModel96)
			{
				string name2 = nameModel96.Name;
				return (name2 == "HighBoost" || name2 == "CalculationA") ? true : false;
			}).ToList();
		}
		else if (legacyMode == LegacyMode.FinalVectorValidation)
		{
			list = new IntegerMode[2]
			{
				IntegerMode.CalculationVerified,
				IntegerMode.Mixed
			}.Concat((algorithmVersionModel == null || !algorithmVersionModel.IncludeHeavy) ? Array.Empty<IntegerMode>() : new IntegerMode[1] { IntegerMode.Heavy }).Select(delegate(IntegerMode integerMode21)
			{
				NameModel9 nameModel101 = new NameModel9();
				nameModel101.Name = "FinalCombined" + integerMode21;
				nameModel101.SetKindModel7(KindModel7.GetInstance());
				nameModel101.SetTimeSpanManager(ResolveTimeSpanManager("FinalCombined" + integerMode21, integerMode21, timeSpanManager4.GetTimeSpan8(), amount2, amount3));
				return nameModel101;
			}).ToList();
		}
		bool flag8;
		if (flag8 = amdAutoCoOption == (AmdAutoCoOption)4)
		{
			bool flag9 = ((legacyMode == LegacyMode.BaselineSanity || legacyMode == LegacyMode.GlobalSanity) ? true : false);
			flag8 = !flag9;
		}
		if (flag8)
		{
			list = list.Where(delegate(NameModel9 nameModel97)
			{
				string name = nameModel97.Name;
				return (name == "HighBoost" || name == "CalculationA") ? true : false;
			}).ToList();
		}
		if (amdAutoCoOption == (AmdAutoCoOption)5)
		{
			list = list.Where(delegate(NameModel9 nameModel98)
			{
				switch (nameModel98.Name)
				{
				default:
					return false;
				case "HighBoost":
				case "CalculationA":
				case "CalculationB":
				case "Burst":
				case "IdleWake":
					return true;
				}
			}).ToList();
		}
		if (flag6 && legacyMode == LegacyMode.CoreValidation && algorithmVersionModel != null && algorithmVersionModel.ConservativeRepeat && count8 % 2 != 0)
		{
			list.Reverse();
		}
		foreach (NameModel9 item in list)
		{
			item.GetTimeSpanManager().SetFlagBoolean(legacyMode != LegacyMode.Legacy);
		}
		AmdAutoCoOptionManager amdAutoCoOptionManager = new AmdAutoCoOptionManager();
		amdAutoCoOptionManager.SetAmdAutoCoOption(amdAutoCoOption);
		amdAutoCoOptionManager.SetNameModel9(list);
		amdAutoCoOptionManager.SetText(AmdAutoCoOptionManager.FormatText(list));
		return amdAutoCoOptionManager;
	}

	internal static AmdAutoCoOptionManager ResolveAmdAutoCoOptionManagerNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input, CoreModel2 coreModel2, float? amount2, float? amount3, TimeSpanManager4 timeSpanManager4, long? count5)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.TimeSpanManager4 = timeSpanManager4;
		localClosure.Amount = amount3;
		localClosure.Amount2 = amount2;
		localClosure.CoreModel2 = coreModel2;
		localClosure.AlgorithmVersionModel = localClosure.CoreModel2.GetAlgorithmVersionModel() ?? new AlgorithmVersionModel();
		int? maximumTemperatureCelsius = localClosure.AlgorithmVersionModel.MaximumTemperatureCelsius;
		if (maximumTemperatureCelsius.HasValue)
		{
			int valueOrDefault = maximumTemperatureCelsius.GetValueOrDefault();
			localClosure.Amount = Math.Min(localClosure.Amount ?? ((float)valueOrDefault), valueOrDefault);
			if (localClosure.Amount2 >= localClosure.Amount)
			{
				localClosure.Amount2 = null;
			}
		}
		NormalizedCoreIndexModel[] array = input.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore9) => normalizedCore9.NormalizedCoreIndex).ToArray();
		if (array.Length == 0)
		{
			throw new InvalidOperationException("Empty validation topology");
		}
		localClosure.List = new List<NameModel9>();
		MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService = ((localClosure.CoreModel2.GetLegacyMode() == LegacyMode.MemoryValidation) ? MemoryCacheMappingIncompleteService.Create(input, count5) : null);
		if (memoryCacheMappingIncompleteService != null && memoryCacheMappingIncompleteService.GetText() != null)
		{
			AmdAutoCoOptionManager amdAutoCoOptionManager = new AmdAutoCoOptionManager();
			amdAutoCoOptionManager.SetAmdAutoCoOption(localClosure.CoreModel2.GetAmdAutoCoOption());
			amdAutoCoOptionManager.SetMemoryCacheMappingIncompleteService(memoryCacheMappingIncompleteService);
			return amdAutoCoOptionManager;
		}
		localClosure.Count = (uint)localClosure.CoreModel2.GetNumber() | 1u;
		for (int i = 0; i < localClosure.AlgorithmVersionModel.Count5; i++)
		{
			NormalizedCoreIndexModel[] array2 = array.ToArray();
			for (int num = array2.Length - 1; num > 0; num--)
			{
				int num2 = (int)(CalculateValueLocalClosure(ref localClosure) % (uint)(num + 1));
				ref NormalizedCoreIndexModel reference = ref array2[num];
				ref NormalizedCoreIndexModel reference2 = ref array2[num2];
				NormalizedCoreIndexModel normalizedCoreIndexModel = array2[num2];
				NormalizedCoreIndexModel normalizedCoreIndexModel2 = array2[num];
				reference = normalizedCoreIndexModel;
				reference2 = normalizedCoreIndexModel2;
			}
			if (localClosure.CoreModel2.GetLegacyMode() == LegacyMode.PartialVectorValidation)
			{
				foreach (int item in new int[5]
				{
					1,
					Math.Min(2, array.Length),
					Math.Max(1, array.Length / 4),
					Math.Max(1, array.Length / 2),
					array.Length
				}.Distinct())
				{
					for (int j = 0; j < Math.Min(2, array.Length); j++)
					{
						AddEntry("PartialCore", array2.Skip(j).Concat(array2.Take(j)).Take(item), IntegerMode.Burst, flag3: false, flag4: false, 256, flag6: false, ref localClosure);
					}
				}
				IGrouping<int?, NormalizedCoreIndexModel>[] array3 = array2.GroupBy((NormalizedCoreIndexModel normalizedCore11) => normalizedCore11.CcdIndex).ToArray();
				if (array3.Length > 1)
				{
					IGrouping<int?, NormalizedCoreIndexModel>[] array4 = array3;
					foreach (IGrouping<int?, NormalizedCoreIndexModel> source in array4)
					{
						AddEntry("SameCcdPartial", source.Take(Math.Max(1, source.Count() / 2)), IntegerMode.Mixed, flag3: false, flag4: false, 256, flag6: false, ref localClosure);
					}
					AddEntry("OneCorePerCcd", array3.Select((IGrouping<int?, NormalizedCoreIndexModel> grouping12) => grouping12.First()), IntegerMode.Burst, flag3: false, flag4: false, 256, flag6: false, ref localClosure);
					AddEntry("CrossCcdPartial", array3.SelectMany((IGrouping<int?, NormalizedCoreIndexModel> grouping13) => grouping13.Take(Math.Max(1, grouping13.Count() / 2))), IntegerMode.Mixed, flag3: false, flag4: false, 256, flag6: false, ref localClosure);
				}
				continue;
			}
			LegacyMode legacyMode = localClosure.CoreModel2.GetLegacyMode();
			if ((uint)(legacyMode - 11) <= 1u)
			{
				if (localClosure.CoreModel2.GetLegacyMode() == LegacyMode.PostLoadTransition)
				{
					foreach (NormalizedCoreIndexModel item2 in array2.GroupBy((NormalizedCoreIndexModel normalizedCore14) => normalizedCore14.CcdIndex).SelectMany((IGrouping<int?, NormalizedCoreIndexModel> grouping15) => grouping15))
					{
						AddEntry("PostLoadHighBoost", new NormalizedCoreIndexModel[1] { item2 }, IntegerMode.HighBoost, flag3: false, flag4: true, 256, flag6: true, ref localClosure);
					}
				}
				int[] array5 = new int[6]
				{
					1,
					Math.Max(1, array.Length / 4),
					Math.Max(1, array.Length / 2),
					1,
					Math.Max(1, array.Length / 3),
					array.Length
				};
				foreach (int num3 in array5)
				{
					AddEntry("InteractiveBurst", array2.Take(num3), IntegerMode.Burst, flag3: true, flag4: false, Math.Max(4, Math.Min(4096, 65536 / num3)), flag6: true, ref localClosure);
				}
			}
			else
			{
				if (localClosure.CoreModel2.GetLegacyMode() != LegacyMode.MemoryValidation)
				{
					continue;
				}
				foreach (int item3 in new int[3]
				{
					memoryCacheMappingIncompleteService.GetNumber(),
					memoryCacheMappingIncompleteService.GetNumber2(),
					memoryCacheMappingIncompleteService.GetNumber3()
				}.Distinct())
				{
					AddEntry("MemoryIntegrity", array2, IntegerMode.CalculationVerifiedB, flag3: false, flag4: false, item3, flag6: true, ref localClosure);
				}
			}
		}
		AmdAutoCoOptionManager amdAutoCoOptionManager2 = new AmdAutoCoOptionManager();
		amdAutoCoOptionManager2.SetAmdAutoCoOption((AmdAutoCoOption)3);
		amdAutoCoOptionManager2.SetNameModel9(localClosure.List);
		amdAutoCoOptionManager2.SetMemoryCacheMappingIncompleteService(memoryCacheMappingIncompleteService);
		amdAutoCoOptionManager2.SetText(AmdAutoCoOptionManager.FormatText(localClosure.List));
		return amdAutoCoOptionManager2;
	}

	internal static AmdAutoCoOptionManager ResolveAmdAutoCoOptionManager2(NormalizedCoreIndexModelManager input, CoreModel2 coreModel2, float? amount2, float? amount3, TimeSpanManager4 timeSpanManager4, long? count5)
	{
		LocalClosure2 closure0 = new LocalClosure2();
		closure0.TimeSpanManager4 = timeSpanManager4;
		closure0.Amount = amount2;
		closure0.Amount2 = amount3;
		closure0.CoreModel2 = coreModel2;
		AlgorithmVersionModel algorithmVersionModel = closure0.CoreModel2.GetAlgorithmVersionModel() ?? new AlgorithmVersionModel();
		algorithmVersionModel.RunAction();
		if (closure0.TimeSpanManager4 == null)
		{
			closure0.TimeSpanManager4 = algorithmVersionModel.GetTimeSpanManager4() ?? new TimeSpanManager4();
		}
		int? maximumTemperatureCelsius = algorithmVersionModel.MaximumTemperatureCelsius;
		if (maximumTemperatureCelsius.HasValue)
		{
			int valueOrDefault = maximumTemperatureCelsius.GetValueOrDefault();
			closure0.Amount2 = Math.Min(closure0.Amount2 ?? ((float)valueOrDefault), valueOrDefault);
			if (closure0.Amount >= closure0.Amount2)
			{
				closure0.Amount = null;
			}
		}
		IReadOnlyList<int> readOnlyList = closure0.CoreModel2.GetReadOnlyList();
		HashSet<int> hashSet;
		if (readOnlyList != null)
		{
			hashSet = readOnlyList.Distinct().ToHashSet();
			if (hashSet != null)
			{
				goto IL_0110;
			}
		}
		hashSet = new HashSet<int>();
		goto IL_0110;
		IL_0110:
		closure0._set = hashSet;
		NormalizedCoreIndexModel[] array = input.GetReadOnlyList().Where((NormalizedCoreIndexModel normalizedCore25) => closure0._set.Count == 0 || closure0._set.Contains(normalizedCore25.NormalizedCoreIndex)).OrderBy((NormalizedCoreIndexModel normalizedCore16) => normalizedCore16.NormalizedCoreIndex)
			.ToArray();
		if (array.Length == 0)
		{
			throw new InvalidOperationException("Empty vector-screening topology");
		}
		bool flag = closure0.CoreModel2.GetAmdAutoCoOption() == (AmdAutoCoOption)4;
		bool flag2 = closure0.CoreModel2.GetAmdAutoCoOption() == (AmdAutoCoOption)5;
		MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService = ((flag || flag2) ? null : MemoryCacheMappingIncompleteService.Create(input, count5));
		if (memoryCacheMappingIncompleteService != null && memoryCacheMappingIncompleteService.GetText() != null)
		{
			AmdAutoCoOptionManager amdAutoCoOptionManager = new AmdAutoCoOptionManager();
			amdAutoCoOptionManager.SetAmdAutoCoOption(closure0.CoreModel2.GetAmdAutoCoOption());
			amdAutoCoOptionManager.SetMemoryCacheMappingIncompleteService(memoryCacheMappingIncompleteService);
			return amdAutoCoOptionManager;
		}
		closure0.Duration = ((closure0.CoreModel2.GetLegacyMode() != LegacyMode.RangeFloorValidation || flag || flag2) ? closure0.TimeSpanManager4.GetTimeSpan5() : closure0.TimeSpanManager4.GetTimeSpan7());
		closure0.List = new List<NameModel9>();
		int num = Math.Abs(closure0.CoreModel2.GetNumber() + closure0.CoreModel2.GetNumber2()) % array.Length;
		NormalizedCoreIndexModel item = array[num];
		closure0.AddEntry("HighBoost", new BoosterX.Core.SingleItemReadOnlyList<NormalizedCoreIndexModel>(item), IntegerMode.HighBoost, flag326P3: false, (ThreadMode)0, flag526P5: false, 256);
		closure0.AddEntry("CalculationA", new BoosterX.Core.SingleItemReadOnlyList<NormalizedCoreIndexModel>(item), IntegerMode.CalculationVerified, flag326P3: false, (ThreadMode)1, flag526P5: false, 256);
		if (flag || flag2)
		{
			if (flag2)
			{
				closure0.AddEntry("CalculationB", new BoosterX.Core.SingleItemReadOnlyList<NormalizedCoreIndexModel>(item), IntegerMode.CalculationVerifiedB, flag326P3: false, (ThreadMode)1, flag526P5: false, 256);
				closure0.AddEntry("PartialCore", array.Skip(num).Concat(array.Take(num)).Take(Math.Max(1, array.Length / 2)), IntegerMode.Burst, flag326P3: false, null, flag526P5: false, 256);
				closure0.AddEntry("IdleWake", array, IntegerMode.IdleWake, flag326P3: false, null, flag526P5: true, 256);
			}
			AmdAutoCoOptionManager amdAutoCoOptionManager2 = new AmdAutoCoOptionManager();
			amdAutoCoOptionManager2.SetAmdAutoCoOption(closure0.CoreModel2.GetAmdAutoCoOption());
			amdAutoCoOptionManager2.SetNameModel9(closure0.List);
			amdAutoCoOptionManager2.SetText(AmdAutoCoOptionManager.FormatText(closure0.List));
			return amdAutoCoOptionManager2;
		}
		closure0.AddEntry("PairBurst", array.Skip(num).Concat(array.Take(num)).Take(Math.Min(2, array.Length)), IntegerMode.Burst, flag326P3: false, null, flag526P5: false, 256);
		closure0.AddEntry("PartialCore", array.Take(Math.Max(1, array.Length / 2)), IntegerMode.Burst, flag326P3: false, null, flag526P5: false, 256);
		closure0.AddEntry("AlternatingHalf", array.Where((NormalizedCoreIndexModel normalizedCore27, int count27P1) => count27P1 % 2 == closure0.CoreModel2.GetNumber2() % 2), IntegerMode.Mixed, flag326P3: false, null, flag526P5: false, 256);
		IGrouping<int?, NormalizedCoreIndexModel>[] array2 = array.GroupBy((NormalizedCoreIndexModel normalizedCore18) => normalizedCore18.CcdIndex).ToArray();
		if (array2.Length > 1)
		{
			closure0.AddEntry("CrossCcdPartial", array2.Select((IGrouping<int?, NormalizedCoreIndexModel> grouping19) => grouping19.First()), IntegerMode.Mixed, flag326P3: false, null, flag526P5: false, 256);
		}
		IEnumerable<NormalizedCoreIndexModel> items26P = array.Take(Math.Max(1, Math.Min(4, array.Length)));
		int count626P = Math.Max(32, Math.Min(4096, 16384 / array.Length));
		closure0.AddEntry("InteractiveBurst", items26P, IntegerMode.Burst, flag326P3: true, null, flag526P5: true, count626P);
		NormalizedCoreIndexModel[] items26P2 = input.GetReadOnlyList().ToArray();
		count626P = memoryCacheMappingIncompleteService.GetNumber3();
		closure0.AddEntry("MemoryIntegrity", items26P2, IntegerMode.CalculationVerifiedB, flag326P3: false, null, flag526P5: true, count626P);
		closure0.AddEntry("CombinedScreening", items26P2, IntegerMode.CalculationVerified, flag326P3: false, null, flag526P5: false, 256);
		AmdAutoCoOptionManager amdAutoCoOptionManager3 = new AmdAutoCoOptionManager();
		amdAutoCoOptionManager3.SetAmdAutoCoOption(closure0.CoreModel2.GetAmdAutoCoOption());
		amdAutoCoOptionManager3.SetNameModel9(closure0.List);
		amdAutoCoOptionManager3.SetMemoryCacheMappingIncompleteService(memoryCacheMappingIncompleteService);
		amdAutoCoOptionManager3.SetText(AmdAutoCoOptionManager.FormatText(closure0.List));
		return amdAutoCoOptionManager3;
	}

	private static NameModel9 ResolveNameModel9(string value, int count, ThreadMode threadMode, IntegerMode integerMode, TimeSpan timeout, float? amount5, float? amount6)
	{
		NameModel9 nameModel = new NameModel9();
		nameModel.Name = value;
		nameModel.SetKindModel7(KindModel7.Create(count, threadMode));
		nameModel.SetTimeSpanManager(ResolveTimeSpanManager(value, integerMode, timeout, amount5, amount6));
		return nameModel;
	}

	private static TimeSpanManager ResolveTimeSpanManager(string value, IntegerMode integerMode, TimeSpan timeout, float? amount3, float? amount4)
	{
		TimeSpanManager timeSpanManager = new TimeSpanManager();
		timeSpanManager.SetText(value);
		timeSpanManager.SetIntegerMode(integerMode);
		timeSpanManager.SetTimeSpan(timeout);
		timeSpanManager.SetTimeSpan2(ResolveTimeSpan(timeout));
		timeSpanManager.SetSingle(amount3);
		timeSpanManager.SetSingle2(amount4);
		return timeSpanManager;
	}

	private static TimeSpan ResolveTimeSpan(TimeSpan timeout)
	{
		return TimeSpan.FromMilliseconds(Math.Min(500.0, Math.Max(1.0, timeout.TotalMilliseconds / 2.0)));
	}

	internal static uint CalculateValueLocalClosure(ref LocalClosure localClosure)
	{
		localClosure.Count ^= localClosure.Count << 13;
		localClosure.Count ^= localClosure.Count >> 17;
		return localClosure.Count ^= localClosure.Count << 5;
	}

	internal static void AddEntry(string value, IEnumerable<NormalizedCoreIndexModel> items, IntegerMode integerMode, bool flag3, bool flag4, int count5, bool flag6, ref LocalClosure localClosure)
	{
		NormalizedCoreIndexModel[] array = items.Distinct().ToArray();
		TimeSpan timeSpan = localClosure.TimeSpanManager4?.GetTimeSpan() ?? TimeSpan.FromSeconds(localClosure.AlgorithmVersionModel.Count4);
		List<NameModel9> list = localClosure.List;
		NameModel9 nameModel = new NameModel9();
		nameModel.Name = value;
		nameModel.SetInt32(array.Select((NormalizedCoreIndexModel normalizedCore10) => normalizedCore10.NormalizedCoreIndex).ToArray());
		nameModel.SetTimeSpan((!flag6) ? TimeSpan.Zero : (localClosure.TimeSpanManager4?.GetTimeSpan2() ?? TimeSpan.FromSeconds((localClosure.AlgorithmVersionModel.Mode == AmdAutoCoPreset.Fast) ? 1 : 3)));
		nameModel.SetKindModel7((!flag4 || array.Length != 1) ? KindModel7.GetInstance2() : KindModel7.Create(array[0].NormalizedCoreIndex, (ThreadMode)0));
		TimeSpanManager timeSpanManager = new TimeSpanManager();
		timeSpanManager.SetText(value);
		timeSpanManager.SetIntegerMode(integerMode);
		timeSpanManager.SetTimeSpan(timeSpan);
		timeSpanManager.SetTimeSpan2(ResolveTimeSpan(timeSpan));
		timeSpanManager.SetFlagBoolean(enabled: true);
		timeSpanManager.SetSingle2(localClosure.Amount);
		timeSpanManager.SetSingle(localClosure.Amount2);
		timeSpanManager.SetFlag(flag3);
		timeSpanManager.SetNumberInt32(localClosure.CoreModel2.GetNumber());
		timeSpanManager.SetNumber(count5);
		nameModel.SetTimeSpanManager(timeSpanManager);
		list.Add(nameModel);
	}
}
