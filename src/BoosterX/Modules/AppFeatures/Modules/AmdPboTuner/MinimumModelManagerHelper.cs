using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class MinimumModelManagerHelper
{
	internal static readonly TimeSpan _duration = TimeSpan.FromMilliseconds(500.0);

	internal static readonly TimeSpan _duration2 = TimeSpan.FromSeconds(2.0);

	internal static readonly TimeSpan _duration3 = TimeSpan.FromSeconds(25.0);

	internal static int CalculateValue()
	{
		return 3 + (int)Math.Ceiling(_duration2.TotalMilliseconds / _duration.TotalMilliseconds);
	}

	internal static bool IsValidMinimumModelManager(MinimumModelManager minimumModelManager)
	{
		if (minimumModelManager == null || !minimumModelManager.GetFlag())
		{
			return true;
		}
		if (minimumModelManager.GetNumber() >= 3)
		{
			return minimumModelManager.GetNullable14() <= _duration.TotalMilliseconds * 2.0;
		}
		return false;
	}

	internal static bool IsValidMinimumModelManager2(MinimumModelManager minimumModelManager)
	{
		if (IsValidMinimumModelManager4(minimumModelManager))
		{
			return minimumModelManager.GetNullable9() >= 80f;
		}
		return false;
	}

	internal static bool Validate(bool enabled, bool flag, bool flag2)
	{
		if (enabled)
		{
			return !flag || flag2;
		}
		return false;
	}

	internal static long CalculateValueInt64(long value, bool flag, int count2)
	{
		if (flag && count2 > 0)
		{
			return value + 1L;
		}
		return value;
	}

	internal static bool IsValidUInt64(ulong value, bool flag, ulong count2)
	{
		if (flag)
		{
			if (value != 0L)
			{
				return value == count2;
			}
			return true;
		}
		return false;
	}

	internal static string FormatText(CpuNameModel cpuNameModel, bool flag)
	{
		if (!flag)
		{
			return "PM table layout qualification is disabled outside Debug builds.";
		}
		if (cpuNameModel != null && cpuNameModel.GetFlag() && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97 && cpuNameModel.GetNullable3().GetValueOrDefault() == 2)
		{
			int? nullable = cpuNameModel.GetNullable4();
			if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael)
			{
				string cpuName = cpuNameModel.CpuName;
				if (cpuName != null && cpuName.IndexOf("7800X3D", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return "Only the Ryzen 7 7800X3D qualification machine is allowed.";
				}
				if (cpuNameModel.GetUInt32Manager().GetNullable().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable2().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable3().GetValueOrDefault())
				{
					RyzenSmuProbeStatus? nullable2 = cpuNameModel.GetUInt32Manager().GetNullable7();
					if (((nullable2.GetValueOrDefault() == RyzenSmuProbeStatus.Success) & nullable2.HasValue) && cpuNameModel.GetUInt32Manager().GetNullable6().GetValueOrDefault() == 72614912)
					{
						return null;
					}
				}
				return "The read-only PawnIO/RyzenSMU preflight is incomplete.";
			}
		}
		return "Only the qualified Ryzen 7 7800X3D Raphael target is allowed.";
	}

	internal static bool ValidateBoolean(bool enabled, uint count, int count2)
	{
		if (enabled && count == 5505284)
		{
			return count2 == 1704;
		}
		return false;
	}

	internal static bool TryGetValue(byte[] bytes, int count, out float amount2)
	{
		amount2 = 0f;
		if (bytes != null && count >= 0 && count <= bytes.Length - 4 && count % 4 == 0)
		{
			amount2 = BitConverter.ToSingle(bytes, count);
			if (!float.IsNaN(amount2) && !float.IsInfinity(amount2))
			{
				return amount2 > 0f;
			}
			return false;
		}
		return false;
	}

	internal static MinimumModelManager ResolveMinimumModelManager(string value, IReadOnlyList<DateTimeManager6> items, DoubleHandler doubleHandler, bool flag3, bool flag4, bool flag5, DateTimeManager6 dateTimeManager6, IReadOnlyList<DateTimeManager6> items2)
	{
		if (items2 == null)
		{
			items2 = Array.Empty<DateTimeManager6>();
		}
		DateTimeManager6 dateTimeManager7 = ((flag4 && flag5) ? dateTimeManager6 : null);
		IReadOnlyList<DateTimeManager6> source = ((dateTimeManager7 == null) ? Array.Empty<DateTimeManager6>() : items2.Where((DateTimeManager6 dateTimeManage46) => dateTimeManage46.GetNumber() == dateTimeManager7.GetNumber()).ToArray());
		IReadOnlyList<DateTimeManager6> readOnlyList2;
		if (dateTimeManager6 != null)
		{
			IReadOnlyList<DateTimeManager6> readOnlyList = items.Concat(new BoosterX.Core.SingleItemReadOnlyList<DateTimeManager6>(dateTimeManager6)).ToArray();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = items;
		}
		IReadOnlyList<DateTimeManager6> source2 = readOnlyList2;
		int num = 0;
		for (int i = 1; i < items.Count; i++)
		{
			if (items[i - 1].GetNumber() == items[i].GetNumber() && items[i - 1].GetFlag() && items[i].GetFlag() && items[i - 1].GetUInt64() != items[i].GetUInt64())
			{
				num++;
			}
		}
		MinimumModelManager minimumModelManager = new MinimumModelManager();
		minimumModelManager.SetText(value);
		minimumModelManager.SetNumber(items.Count);
		minimumModelManager.SetMinimumModel3(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage5) => dateTimeManage5.GetNullable())));
		minimumModelManager.SetMinimumModel32(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage6) => dateTimeManage6.GetNullable2())));
		minimumModelManager.SetMinimumModel33(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage7) => dateTimeManage7.GetNullable3())));
		minimumModelManager.SetMinimumModel34(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage8) => dateTimeManage8.GetNullable4())));
		minimumModelManager.SetMinimumModel35(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage9) => dateTimeManage9.GetNullable5())));
		minimumModelManager.SetMinimumModel36(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage10) => dateTimeManage10.GetNullable6())));
		minimumModelManager.SetMinimumModel37(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage11) => dateTimeManage11.GetNullable7())));
		minimumModelManager.SetMinimumModel38(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage12) => dateTimeManage12.GetNullable8())));
		minimumModelManager.SetMinimumModel39(ResolveMinimumModel3(source2.Select((DateTimeManager6 dateTimeManage13) => dateTimeManage13.GetNullable9())));
		minimumModelManager.SetMinimumModel310(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage14) => dateTimeManage14.GetNullable())));
		minimumModelManager.SetMinimumModel311(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage15) => dateTimeManage15.GetNullable2())));
		minimumModelManager.SetMinimumModel312(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage16) => dateTimeManage16.GetNullable3())));
		minimumModelManager.SetMinimumModel313(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage17) => dateTimeManage17.GetNullable4())));
		minimumModelManager.SetMinimumModel314(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage18) => dateTimeManage18.GetNullable5())));
		minimumModelManager.SetMinimumModel315(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage19) => dateTimeManage19.GetNullable6())));
		minimumModelManager.SetMinimumModel316(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage20) => dateTimeManage20.GetNullable7())));
		minimumModelManager.SetMinimumModel317(ResolveMinimumModel3(source.Select((DateTimeManager6 dateTimeManage21) => dateTimeManage21.GetNullable8())));
		minimumModelManager.SetSingle(dateTimeManager7?.GetNullable());
		minimumModelManager.SetSingle2(dateTimeManager7?.GetNullable2());
		minimumModelManager.SetSingle3(dateTimeManager7?.GetNullable3());
		minimumModelManager.SetSingle4(dateTimeManager7?.GetNullable4());
		minimumModelManager.SetSingle5(dateTimeManager7?.GetNullable5());
		minimumModelManager.SetSingle6(dateTimeManager7?.GetNullable6());
		minimumModelManager.SetSingle7(dateTimeManager7?.GetNullable7());
		minimumModelManager.SetSingle8(dateTimeManager7?.GetNullable8());
		minimumModelManager.SetMinimumModel318(ResolveMinimumModel3(items.Select((DateTimeManager6 dateTimeManage22) => dateTimeManage22.GetNullable10())));
		minimumModelManager.SetSingle9(CreateSingle(items.Select((DateTimeManager6 dateTimeManage23) => dateTimeManage23.GetNullable10())));
		minimumModelManager.SetSingle10(CreateSingle(items.Select((DateTimeManager6 dateTimeManage24) => dateTimeManage24.GetNullable11())));
		minimumModelManager.SetMinimumModel319(ResolveMinimumModel3(items.Select((DateTimeManager6 dateTimeManage25) => dateTimeManage25.GetNullable11())));
		minimumModelManager.SetSingle11(CreateSingle(items.Select((DateTimeManager6 dateTimeManage26) => dateTimeManage26.GetNullable12())));
		minimumModelManager.SetNumberInt32(source2.Count((DateTimeManager6 dateTimeManage27) => dateTimeManage27.GetFlag()));
		minimumModelManager.SetNumber2(num);
		minimumModelManager.SetInt32(source2.SelectMany((DateTimeManager6 dateTimeManage28) => dateTimeManage28.GetReadOnlyList()).Distinct().OrderBy((int value29) => value29)
			.ToArray());
		minimumModelManager.SetNumber3(doubleHandler?.GetNumber() ?? 0);
		minimumModelManager.SetAmount(doubleHandler?.GetAmount() ?? 0.0);
		minimumModelManager.SetDouble((doubleHandler == null || doubleHandler.GetReadOnlyList2().Count <= 0) ? null : new double?(doubleHandler.GetReadOnlyList2().Min()));
		minimumModelManager.SetDouble2((doubleHandler == null || doubleHandler.GetReadOnlyList2().Count <= 0) ? null : new double?(doubleHandler.GetReadOnlyList2().Max()));
		minimumModelManager.SetDouble3((doubleHandler == null || doubleHandler.GetReadOnlyList2().Count <= 0) ? null : new double?(doubleHandler.GetReadOnlyList2().Max()));
		minimumModelManager.SetFlag(doubleHandler != null);
		minimumModelManager.SetNumberUInt64(source2.FirstOrDefault((DateTimeManager6 dateTimeManage30) => dateTimeManage30.GetFlag())?.GetUInt64() ?? 0L);
		minimumModelManager.SetNumber4(source2.LastOrDefault((DateTimeManager6 dateTimeManage31) => dateTimeManage31.GetFlag())?.GetUInt64() ?? 0L);
		minimumModelManager.SetTextString(source2.LastOrDefault((DateTimeManager6 dateTimeManage32) => dateTimeManage32.GetFlag())?.GetText());
		minimumModelManager.SetFlagBoolean(flag3);
		minimumModelManager.SetFlag2(flag4);
		minimumModelManager.SetFlag3(flag5);
		return minimumModelManager;
	}

	internal static SourceModel7 ResolveSourceModel7(uint value, MinimumModelManager minimumModelManager, MinimumModelManager minimumModelManager2, MinimumModelManager minimumModelManager3, ExplicitMode explicitMode, IEnumerable<ResolveSuccessMode> items, string text6, string text7, string text8, ulong count9)
	{
		return ResolveSourceModel72(value, minimumModelManager, null, minimumModelManager2, minimumModelManager3, explicitMode, items, text6, text7, text8, count9);
	}

	internal static SourceModel7 ResolveSourceModel7UInt32(uint value, MinimumModelManager minimumModelManager, MinimumModelManager minimumModelManager2, MinimumModelManager minimumModelManager3, MinimumModelManager minimumModelManager4, ExplicitMode explicitMode, IEnumerable<ResolveSuccessMode> items, string text7, string text8, string text9, ulong count10)
	{
		return ResolveSourceModel72(value, minimumModelManager, minimumModelManager2, minimumModelManager3, minimumModelManager4, explicitMode, items, text7, text8, text9, count10);
	}

	private static SourceModel7 ResolveSourceModel72(uint value, MinimumModelManager minimumModelManager, MinimumModelManager minimumModelManager2, MinimumModelManager minimumModelManager3, MinimumModelManager minimumModelManager4, ExplicitMode explicitMode, IEnumerable<ResolveSuccessMode> items, string text7, string text8, string text9, ulong count10)
	{
		MinimumModelManager[] array = ((minimumModelManager2 != null) ? new MinimumModelManager[4] { minimumModelManager, minimumModelManager2, minimumModelManager3, minimumModelManager4 } : new MinimumModelManager[3] { minimumModelManager, minimumModelManager3, minimumModelManager4 });
		bool num = array.All(IsValidMinimumModelManager3);
		bool flag = num && array.Sum((MinimumModelManager minimumModelMa33) => minimumModelMa33.GetNumber3()) > 0;
		bool flag2;
		bool flag3 = (flag2 = num && array.Any((MinimumModelManager minimumModelMa34) => minimumModelMa34.GetFlag4()) && array.Zip(array.Skip(1), (MinimumModelManager minimumModelMa35, MinimumModelManager minimumModelMa35P1) => minimumModelMa35.GetUInt642() != minimumModelMa35P1.GetUInt642()).Any((bool enabled36) => enabled36)) && array.Any((MinimumModelManager minimumModelMa37) => minimumModelMa37.GetFlag3() && minimumModelMa37.GetFlag4());
		bool flag4 = flag2 && array.Any((MinimumModelManager minimumModelMa38) => !minimumModelMa38.GetFlag3() && minimumModelMa38.GetFlag4());
		bool flag5 = ((explicitMode == ExplicitMode.StageRefreshIfStale) ? flag3 : (flag || flag2)) && array.SelectMany((MinimumModelManager minimumModelMa39) => minimumModelMa39.GetReadOnlyList()).Distinct().Count() >= 2;
		bool flag6 = IsValidMinimumModelManager4(minimumModelManager) && (minimumModelManager2 == null || IsValidMinimumModelManager4(minimumModelManager2)) && IsValidMinimumModelManager2(minimumModelManager3) && IsValidMinimumModelManager4(minimumModelManager4);
		bool enabled37 = minimumModelManager.GetNullable9().HasValue && minimumModelManager3.GetNullable9().HasValue && minimumModelManager4.GetNullable9().HasValue && flag6 && minimumModelManager3.GetNullable9().Value >= minimumModelManager.GetNullable9().Value + 20f && minimumModelManager4.GetNullable9().Value <= minimumModelManager3.GetNullable9().Value - 20f;
		ObservedExpectedDynamicsMode observedExpectedDynamicsMode = ResolveObservedExpectedDynamicsMode(enabled37, minimumModelManager, minimumModelManager2, minimumModelManager3, minimumModelManager4, (MinimumModelManager minimumModelMa40) => minimumModelMa40.GetNullable2(), 300f, 3f);
		ObservedExpectedDynamicsMode observedExpectedDynamicsMode2 = ResolveObservedExpectedDynamicsMode(enabled37, minimumModelManager, minimumModelManager2, minimumModelManager3, minimumModelManager4, (MinimumModelManager minimumModelMa41) => minimumModelMa41.GetNullable4(), 400f, 2f);
		HashSet<ResolveSuccessMode> hashSet = new HashSet<ResolveSuccessMode>(items ?? Array.Empty<ResolveSuccessMode>())
		{
			flag5 ? ResolveSuccessMode.LiveTableObserved : ResolveSuccessMode.StaticTableObserved,
			flag6 ? ResolveSuccessMode.WorkloadQualityValid : ResolveSuccessMode.WorkloadQualityInvalid,
			flag ? ResolveSuccessMode.ContinuouslyChanging : (flag3 ? ResolveSuccessMode.StageRefreshResponsive : (flag4 ? ResolveSuccessMode.ExternalOrFirmwareChangeObserved : ResolveSuccessMode.StaticSnapshot))
		};
		ExplicitLiveMode explicitLiveMode;
		bool flag7;
		if (!flag6)
		{
			explicitLiveMode = ExplicitLiveMode.WorkloadInvalid;
		}
		else if (flag3)
		{
			explicitLiveMode = ExplicitLiveMode.StageRefreshResponsive;
		}
		else
		{
			if (flag7 = flag5)
			{
				bool flag8 = ((explicitMode == ExplicitMode.Explicit || explicitMode == ExplicitMode.StageRefreshIfStale) ? true : false);
				flag7 = flag8;
			}
			explicitLiveMode = (flag7 ? ExplicitLiveMode.ExplicitLive : ((flag5 && explicitMode == ExplicitMode.ExternalOrFirmware) ? ExplicitLiveMode.ExternalOrFirmwareLive : ((!hashSet.Contains(ResolveSuccessMode.UpdateFailure)) ? ExplicitLiveMode.StaticFallback : ExplicitLiveMode.UpdateFailure)));
		}
		SourceModel7 sourceModel = new SourceModel7();
		sourceModel.SetNumber(value);
		sourceModel.SetMinimumModelManager(minimumModelManager);
		sourceModel.SetMinimumModelManager2(minimumModelManager2);
		sourceModel.SetMinimumModelManager3(minimumModelManager3);
		sourceModel.SetMinimumModelManager4(minimumModelManager3);
		sourceModel.SetMinimumModelManager5(minimumModelManager4);
		sourceModel.SetObservedExpectedDynamicsMode(observedExpectedDynamicsMode);
		sourceModel.SetObservedExpectedDynamicsMode2(observedExpectedDynamicsMode2);
		sourceModel.SetObservedExpectedDynamicsMode3(ObservedExpectedDynamicsMode.Unavailable);
		sourceModel.SetExplicitMode(explicitMode);
		sourceModel.SetExplicitLiveMode(explicitLiveMode);
		SourceModel7 sourceModel2 = sourceModel;
		flag7 = (uint)(explicitLiveMode - 1) <= 2u;
		sourceModel2.SetFlag(flag7);
		sourceModel.SetFlagBoolean(flag6);
		sourceModel.SetFlag2(flag3);
		sourceModel.SetFlag3(observedExpectedDynamicsMode == ObservedExpectedDynamicsMode.ObservedExpectedDynamics);
		sourceModel.SetFlag4(observedExpectedDynamicsMode2 == ObservedExpectedDynamicsMode.ObservedExpectedDynamics);
		sourceModel.SetFlag5(observedExpectedDynamicsMode == ObservedExpectedDynamicsMode.ObservedExpectedDynamics && observedExpectedDynamicsMode2 == ObservedExpectedDynamicsMode.ObservedExpectedDynamics);
		sourceModel.SetText(text7);
		sourceModel.Source = text8;
		sourceModel.SetTextString(text9);
		sourceModel.SetNumberUInt64(count10);
		sourceModel.States = (IReadOnlyCollection<ResolveSuccessMode>)(object)hashSet.ToArray();
		return sourceModel;
	}

	internal static bool TryGetValueInt64(long[] int64Array, out ValuesModel3 valuesModel3)
	{
		valuesModel3 = null;
		if (int64Array != null && int64Array.Length * 8 == 1704)
		{
			if (CryptoHelper6.TryGetValue(5505284u, out var versionModel))
			{
				return CryptoHelper6.ComputeHash(versionModel, int64Array, out valuesModel3);
			}
			return false;
		}
		return false;
	}

	internal static ulong CalculateValue2(long[] int64Array)
	{
		ulong num = 14695981039346656037uL;
		for (int i = 0; i < int64Array.Length; i++)
		{
			ulong num2 = (ulong)int64Array[i];
			for (int j = 0; j < 8; j++)
			{
				num ^= (byte)(num2 >> j * 8);
				num *= 1099511628211L;
			}
		}
		return num;
	}

	internal static int[] ResolveInt32(byte[] bytes, byte[] bytes2)
	{
		if (bytes != null && bytes2 != null && bytes.Length == bytes2.Length)
		{
			return Enumerable.Range(0, bytes2.Length / 4).Where((int value2) => BitConverter.ToInt32(bytes, value2 * 4) != BitConverter.ToInt32(bytes2, value2 * 4)).Select((int value42) => value42 * 4)
				.ToArray();
		}
		return Array.Empty<int>();
	}

	private static ObservedExpectedDynamicsMode ResolveObservedExpectedDynamicsMode(bool enabled, MinimumModelManager minimumModelManager, MinimumModelManager minimumModelManager2, MinimumModelManager minimumModelManager3, MinimumModelManager minimumModelManager4, Func<MinimumModelManager, float?> selector, float amount6, float amount7)
	{
		float? num = ((minimumModelManager == null) ? null : selector(minimumModelManager));
		float? num2 = ((minimumModelManager2 == null) ? null : selector(minimumModelManager2));
		float? num3 = ((minimumModelManager3 == null) ? null : selector(minimumModelManager3));
		float? num4 = ((minimumModelManager4 == null) ? null : selector(minimumModelManager4));
		if (num.HasValue && (minimumModelManager2 == null || num2.HasValue) && num3.HasValue && num4.HasValue)
		{
			if (IsValidSingle(num.Value, amount6) && (minimumModelManager2 == null || IsValidSingle(num2.Value, amount6)) && IsValidSingle(num3.Value, amount6) && IsValidSingle(num4.Value, amount6))
			{
				if (!enabled)
				{
					return ObservedExpectedDynamicsMode.NotObserved;
				}
				float num5 = Math.Max(amount7, num.Value * 0.15f);
				float num6 = Math.Max(amount7 * 0.5f, num3.Value * 0.1f);
				if (num3.Value >= num.Value + num5 && !(num4.Value > num3.Value - num6))
				{
					return ObservedExpectedDynamicsMode.ObservedExpectedDynamics;
				}
				return ObservedExpectedDynamicsMode.NotObserved;
			}
			return ObservedExpectedDynamicsMode.NotObserved;
		}
		return ObservedExpectedDynamicsMode.InsufficientEvidence;
	}

	private static bool IsValidSingle(float value, float amount)
	{
		if (!float.IsNaN(value) && !float.IsInfinity(value) && value > 0f)
		{
			return value <= amount;
		}
		return false;
	}

	private static bool IsValidMinimumModelManager3(MinimumModelManager minimumModelManager)
	{
		if (minimumModelManager != null)
		{
			return minimumModelManager.GetNumber2() >= 1;
		}
		return false;
	}

	private static bool IsValidMinimumModelManager4(MinimumModelManager minimumModelManager)
	{
		if (IsValidMinimumModelManager(minimumModelManager) && (minimumModelManager == null || !minimumModelManager.GetFlag9() || minimumModelManager.GetFlag10()) && (minimumModelManager == null || minimumModelManager.GetNullable27() != false))
		{
			if (minimumModelManager == null)
			{
				return true;
			}
			return minimumModelManager.GetNullable28() != false;
		}
		return false;
	}

	private static MinimumModel3 ResolveMinimumModel3(IEnumerable<float?> items)
	{
		float[] array = ResolveSingle(items).ToArray();
		MinimumModel3 minimumModel = new MinimumModel3();
		minimumModel.SetNumber(array.Length);
		minimumModel.Minimum = ((array.Length == 0) ? null : new float?(array.Min()));
		minimumModel.Average = ((array.Length == 0) ? null : new float?(array.Average()));
		minimumModel.Maximum = ((array.Length == 0) ? null : new float?(array.Max()));
		return minimumModel;
	}

	private static float? CreateSingle(IEnumerable<float?> items)
	{
		float[] array = ResolveSingle(items).ToArray();
		if (array.Length != 0)
		{
			return array.Average();
		}
		return null;
	}

	private static IEnumerable<float> ResolveSingle(IEnumerable<float?> items)
	{
		return items.Where((float? value43) => value43.HasValue && !float.IsNaN(value43.Value) && !float.IsInfinity(value43.Value)).Select((float? value44) => value44.Value);
	}
}
