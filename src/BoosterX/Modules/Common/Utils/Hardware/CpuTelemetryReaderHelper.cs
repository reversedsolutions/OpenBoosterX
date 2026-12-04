using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class CpuTelemetryReaderHelper
{
	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(7.0);

	public static SourcesModel2 ResolveSourcesModel2(SourcesModel3 sourcesModel3)
	{
		if (sourcesModel3 == null)
		{
			throw new ArgumentNullException("session");
		}
		ReasonModel8 reasonModel = ResolveReasonModel8(sourcesModel3);
		(SourcesKind, ReasonModel17) tuple = ResolveValueTuple(sourcesModel3, reasonModel);
		SourcesKind item = tuple.Item1;
		ReasonModel17 item2 = tuple.Item2;
		(SourcesKind, ReasonModel13) tuple2 = ResolveValueTupleSourcesModel3(sourcesModel3);
		SourcesKind item3 = tuple2.Item1;
		ReasonModel13 item4 = tuple2.Item2;
		BoosterX.Core.ReasonModel3 reasonModel2 = ResolveReasonModel3(sourcesModel3);
		ReasonModel20 reasonModel3 = ResolveReasonModel20(sourcesModel3);
		SourcesModel2 sourcesModel4 = new SourcesModel2();
		sourcesModel4.SetSourcesKind(item);
		sourcesModel4.SetSourcesKind2((SourcesKind)5);
		sourcesModel4.SetSourcesKind3(item3);
		sourcesModel4.SetSourcesKind4(ResolveSourcesKind(reasonModel2.GetReasonKind2()));
		sourcesModel4.SetReasonKind2(reasonModel2.GetReasonKind2());
		sourcesModel4.SetReasonModel17(item2);
		sourcesModel4.SetReasonModel13(item4);
		sourcesModel4.SetReasonModel20(reasonModel3);
		sourcesModel4.SetReasonModel3(reasonModel2);
		sourcesModel4.SetReasonModel8(reasonModel);
		sourcesModel4.SetDateTimeOffset(sourcesModel3.GetDateTimeOffset());
		sourcesModel4.SetDateTimeOffset2(sourcesModel3.GetDateTimeOffset2());
		sourcesModel4.Sources = sourcesModel3.Sources;
		return sourcesModel4;
	}

	internal static (SourcesKind, ReasonModel17) ResolveValueTuple(SourcesModel3 sourcesModel3, ReasonModel8 reasonModel8)
	{
		ReasonModel11 reasonModel119 = sourcesModel3.Sources.FirstOrDefault((ReasonModel11 reasonModel118) => reasonModel118.Id == "pawnio-amd-family17" || reasonModel118.Id == "pawnio-intel-msr" || reasonModel118.Id == "pawnio-msr");
		if (reasonModel119 != null && reasonModel119.GetAvailableMode() == AvailableMode.Unsupported)
		{
			return ResolveValueTupleSourcesKind((SourcesKind)6, sourcesModel3, FormatTextString("CpuStackTelemetryFrequencyUnsupported", Array.Empty<object>()), reasonModel119.Name, null, null);
		}
		string text;
		if (reasonModel119 == null || reasonModel119.GetAvailableMode() != AvailableMode.Available)
		{
			if (reasonModel119 != null)
			{
				text = reasonModel119.Reason;
				if (text != null)
				{
					goto IL_008b;
				}
			}
			text = FormatTextString("CpuStackTelemetryCountersUnavailable", Array.Empty<object>());
			goto IL_008b;
		}
		List<double> list = new List<double>();
		List<double> list2 = new List<double>();
		foreach (CoresModel3 readOnly in sourcesModel3.GetReadOnlyList())
		{
			double[] array = readOnly.Cores.Where((UInt16Manager uInt16Manager9) => uInt16Manager9.GetFlag() && uInt16Manager9.GetNullable6().HasValue).Select((UInt16Manager uInt16Manager10) => uInt16Manager10.GetNullable6().Value).ToArray();
			if (array.Length != 0)
			{
				list.Add(array.Average());
				if (readOnly.GetNullable().HasValue)
				{
					list2.Add(readOnly.GetNullable().Value);
				}
			}
		}
		if (!(sourcesModel3.GetTimeSpan2() < _duration) && list.Count >= 12 && reasonModel8.GetAmount() >= 50.0)
		{
			double num = CalculateValueDouble(list, 0.1);
			double num2 = CalculateValueDouble(list, 0.9);
			double num3 = num2 - num;
			double num4 = ((num2 <= 0.0) ? 0.0 : (num3 / num2));
			double num5 = ((list2.Count == 0) ? 0.0 : (CalculateValueDouble(list2, 0.9) - CalculateValueDouble(list2, 0.1)));
			if (num3 >= 200.0 && num4 >= 0.08)
			{
				return ResolveValueTupleSourcesKind((SourcesKind)1, sourcesModel3, FormatTextString("CpuStackTelemetryFrequencyObservedReason", Array.Empty<object>()), reasonModel119.Name, list, list2);
			}
			if (list2.Count >= 12 && num5 >= 25.0)
			{
				if (num3 <= 200.0 && num4 <= 0.05)
				{
					return ResolveValueTupleSourcesKind((SourcesKind)3, sourcesModel3, FormatTextString("CpuStackTelemetryFrequencyFixedReason", Array.Empty<object>()), reasonModel119.Name, list, list2);
				}
				return ResolveValueTupleSourcesKind((SourcesKind)4, sourcesModel3, FormatTextString("CpuStackTelemetryFrequencyThresholdInsufficient", Array.Empty<object>()), reasonModel119.Name, list, list2);
			}
			return ResolveValueTupleSourcesKind((SourcesKind)4, sourcesModel3, FormatTextString("CpuStackTelemetryFrequencyNoStimulus", Array.Empty<object>()), reasonModel119.Name, list, list2);
		}
		return ResolveValueTupleSourcesKind((SourcesKind)4, sourcesModel3, FormatTextString("CpuStackTelemetryFrequencyInsufficientCoverage", Array.Empty<object>()), reasonModel119.Name, list, list2);
		IL_008b:
		return ResolveValueTupleSourcesKind((SourcesKind)5, sourcesModel3, text, reasonModel119?.Name, null, null);
	}

	internal static (SourcesKind, ReasonModel13) ResolveValueTupleSourcesModel3(SourcesModel3 sourcesModel3)
	{
		CoresModel3[] array = sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel311) => coresModel311.GetReadOnlyList().Count > 0).ToArray();
		if (array.Length >= 12 && !(sourcesModel3.GetTimeSpan2() < _duration))
		{
			HashSet<string> hashSet = new HashSet<string>();
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			int num = 0;
			int num2 = int.MaxValue;
			int num3 = 0;
			CoresModel3[] array2 = array;
			foreach (CoresModel3 coresModel312 in array2)
			{
				int num4 = 0;
				foreach (IdModel3 readOnly in coresModel312.GetReadOnlyList())
				{
					string text = readOnly.GetText();
					if (readOnly.GetFlag())
					{
						num4++;
						hashSet.Add(text);
					}
					if (dictionary.TryGetValue(text, out var value) && value != readOnly.GetFlag())
					{
						num++;
					}
					dictionary[text] = readOnly.GetFlag();
				}
				num2 = Math.Min(num2, num4);
				num3 = Math.Max(num3, num4);
			}
			bool flag;
			int item = ((flag = hashSet.Count > 0 || num > 0) ? 1 : 2);
			ReasonModel13 reasonModel = new ReasonModel13();
			reasonModel.SetNumber(array.Length);
			reasonModel.SetNumberInt32(hashSet.Count);
			reasonModel.SetNumber2(num);
			reasonModel.SetInt32((num2 == int.MaxValue) ? null : new int?(num2));
			reasonModel.SetInt322(num3);
			reasonModel.Reason = (flag ? FormatTextString("CpuStackTelemetryParkingObservedReason", Array.Empty<object>()) : FormatTextString("CpuStackTelemetryParkingNotObservedReason", Array.Empty<object>()));
			return ((SourcesKind)item, reasonModel);
		}
		ReasonModel13 reasonModel2 = new ReasonModel13();
		reasonModel2.SetNumber(array.Length);
		reasonModel2.Reason = FormatTextString("CpuStackTelemetryParkingInsufficient", Array.Empty<object>());
		return ((SourcesKind)4, reasonModel2);
	}

	private static ReasonModel8 ResolveReasonModel8(SourcesModel3 sourcesModel3)
	{
		UInt16Manager[] source = sourcesModel3.GetReadOnlyList().SelectMany((CoresModel3 coresModel312) => coresModel312.Cores).Where((UInt16Manager uInt16Manager13) => uInt16Manager13.GetFlag())
			.ToArray();
		int num = sourcesModel3.GetReadOnlyList().Count((CoresModel3 coresModel314) => coresModel314.Cores.Any((UInt16Manager uInt16Manager15) => uInt16Manager15.GetFlag()));
		int num2 = source.Select((UInt16Manager uInt16Manager16) => uInt16Manager16.GetText2()).Distinct().Count();
		double num3 = ((sourcesModel3.GetNumber() == 0) ? 0.0 : (100.0 * (double)num2 / (double)sourcesModel3.GetNumber()));
		int num4 = source.Select((UInt16Manager uInt16Manager17) => uInt16Manager17.GetUInt16()).Distinct().Count();
		double num5 = ((sourcesModel3.GetNumber2() == 0) ? 0.0 : (100.0 * (double)num4 / (double)sourcesModel3.GetNumber2()));
		double[] array = sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel318) => coresModel318.GetNullable().HasValue).Select((CoresModel3 coresModel319) => coresModel319.GetNullable().Value)
			.ToArray();
		double? @double = ((array.Length == 0) ? null : new double?(array.Max() - array.Min()));
		int num6 = Math.Max(1, sourcesModel3.GetReadOnlyList().Count * sourcesModel3.GetNumber() * 2);
		double num7 = 100.0 * (double)sourcesModel3.GetNumber3() / (double)num6;
		LowMode lowMode = ((sourcesModel3.GetTimeSpan2() >= TimeSpan.FromSeconds(9.0) && num >= 24 && num3 >= 80.0 && num5 >= 100.0 && sourcesModel3.GetNumber4() == 0 && sourcesModel3.GetNumber5() == 0 && !(num7 > 1.0)) ? LowMode.High : ((!(sourcesModel3.GetTimeSpan2() >= _duration) || num < 12 || !(num3 >= 50.0) || !(num5 >= 50.0) || num7 > 10.0) ? LowMode.Low : LowMode.Medium));
		ReasonModel8 reasonModel = new ReasonModel8();
		reasonModel.SetNumber(num);
		reasonModel.SetNumberInt32(sourcesModel3.GetReadOnlyList().Count);
		reasonModel.SetAmount(num3);
		reasonModel.SetAmountDouble(num5);
		reasonModel.SetDouble(@double);
		reasonModel.SetNumber2(sourcesModel3.GetNumber3());
		reasonModel.SetNumber3(sourcesModel3.GetNumber4());
		reasonModel.SetNumber4(sourcesModel3.GetNumber5());
		reasonModel.SetLowMode(lowMode);
		ReasonModel8 reasonModel2 = reasonModel;
		reasonModel2.Reason = lowMode switch
		{
			LowMode.High => FormatTextString("CpuStackTelemetryQualityHighReason", Array.Empty<object>()), 
			LowMode.Medium => FormatTextString("CpuStackTelemetryQualityMediumReason", Array.Empty<object>()), 
			_ => FormatTextString("CpuStackTelemetryQualityLowReason", Array.Empty<object>()), 
		};
		return reasonModel;
	}

	private static ReasonModel20 ResolveReasonModel20(SourcesModel3 sourcesModel3)
	{
		ErrorModel2 errorModel = sourcesModel3.GetErrorModel2() ?? new ErrorModel2();
		if (string.Equals(errorModel.GetText(), "GenuineIntel", StringComparison.Ordinal))
		{
			ReasonModel20 reasonModel = new ReasonModel20();
			reasonModel.SetText("Intel HWP / Speed Shift");
			reasonModel.SetBoolean(errorModel.GetNullable5());
			reasonModel.SetBoolean2(null);
			reasonModel.SetBoolean3(null);
			reasonModel.Reason = (errorModel.GetNullable5().GetValueOrDefault() ? FormatTextString("CpuStackTelemetryIntelHwpStateUnavailable", Array.Empty<object>()) : FormatTextString("CpuStackTelemetryIntelHwpUnsupported", Array.Empty<object>()));
			reasonModel.Source = "CPUID + PawnIO IntelMSR allowlist";
			return reasonModel;
		}
		UInt16Manager[] source = sourcesModel3.GetReadOnlyList().SelectMany((CoresModel3 coresModel320) => coresModel320.Cores).Where((UInt16Manager uInt16Manager21) => uInt16Manager21.GetNullable10().HasValue || uInt16Manager21.GetNullable11().HasValue || uInt16Manager21.GetNullable8().HasValue)
			.ToArray();
		UInt16Manager uInt16Manager29 = source.LastOrDefault((UInt16Manager uInt16Manager22) => uInt16Manager22.GetNullable11().HasValue);
		UInt16Manager uInt16Manager30 = source.LastOrDefault((UInt16Manager uInt16Manager23) => uInt16Manager23.GetNullable8().HasValue);
		ulong? num = uInt16Manager29?.GetNullable11();
		ulong? num2 = uInt16Manager30?.GetNullable8();
		UInt16Manager[] array = source.Where((UInt16Manager uInt16Manager24) => uInt16Manager24.GetNullable10().HasValue).GroupBy((UInt16Manager uInt16Manager25) => uInt16Manager25.GetText2()).Select((IGrouping<string, UInt16Manager> grouping26) => grouping26.Last())
			.ToArray();
		bool? boolean = ((array.Length != sourcesModel3.GetNumber() || array.Length == 0) ? null : (array.All((UInt16Manager uInt16Manager27) => (uInt16Manager27.GetNullable10().Value & 1L) > 0L) ? new bool?(true) : (array.All((UInt16Manager uInt16Manager28) => (uInt16Manager28.GetNullable10().Value & 1L) == 0L) ? new bool?(false) : null)));
		ReasonModel20 reasonModel2 = new ReasonModel20();
		reasonModel2.SetText("AMD CPPC");
		reasonModel2.SetBoolean(errorModel.GetNullable11());
		reasonModel2.SetBoolean2(boolean);
		reasonModel2.SetBoolean3(num.HasValue ? new bool?(true) : null);
		reasonModel2.SetByte(num.HasValue ? new byte?((byte)(num.Value >> 8)) : null);
		reasonModel2.SetByte2(num.HasValue ? new byte?((byte)num.Value) : null);
		reasonModel2.SetByte3(num.HasValue ? new byte?((byte)(num.Value >> 16)) : null);
		reasonModel2.SetByte4(num.HasValue ? new byte?((byte)(num.Value >> 24)) : null);
		reasonModel2.SetByte5(num2.HasValue ? new byte?((byte)(num2.Value >> 24)) : null);
		reasonModel2.SetByte6(num2.HasValue ? new byte?((byte)(num2.Value >> 16)) : null);
		reasonModel2.SetByte7(num2.HasValue ? new byte?((byte)(num2.Value >> 8)) : null);
		reasonModel2.SetByte8(num2.HasValue ? new byte?((byte)num2.Value) : null);
		reasonModel2.Reason = (num.HasValue ? FormatTextString("CpuStackTelemetryAmdCppcObservedReason", Array.Empty<object>()) : (errorModel.GetNullable11().GetValueOrDefault() ? FormatTextString("CpuStackTelemetryAmdCppcStateUnavailable", Array.Empty<object>()) : FormatTextString("CpuStackTelemetryAmdCppcUnsupported", Array.Empty<object>())));
		reasonModel2.Source = "CPUID + PawnIO AMDFamily17 0.1.6";
		return reasonModel2;
	}

	private static BoosterX.Core.ReasonModel3 ResolveReasonModel3(SourcesModel3 sourcesModel3)
	{
		Guid[] array = sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel329) => coresModel329.GetNullable2().HasValue).Select((CoresModel3 coresModel330) => coresModel330.GetNullable2().Value)
			.ToArray();
		BoosterX.Core.ReasonModel reasonModel = ResolveReasonModelSourcesModel3(sourcesModel3);
		bool flag = reasonModel.GetPowerModeMode() == PowerModeMode.None && array.Distinct().Skip(1).Any();
		BoosterX.Core.ReasonModel3 reasonModel2 = new BoosterX.Core.ReasonModel3();
		reasonModel2.SetFlag(flag);
		reasonModel2.SetGuid((array.Length == 0) ? null : new Guid?(array[0]));
		reasonModel2.SetGuid2((array.Length == 0) ? null : new Guid?(array[array.Length - 1]));
		reasonModel2.Reason = reasonModel.Reason ?? ((array.Length == 0) ? FormatTextString("CpuStackTelemetryPowerPlanUnavailable", Array.Empty<object>()) : (flag ? FormatTextString("CpuStackTelemetryPowerPlanChanged", Array.Empty<object>()) : FormatTextString("CpuStackTelemetryPowerPlanNotTested", Array.Empty<object>())));
		reasonModel2.SetReasonKind2(reasonModel.GetReasonKind2());
		reasonModel2.SetDoubleHandler6(reasonModel.GetDoubleHandler6());
		reasonModel2.SetDoubleHandler62(reasonModel.GetDoubleHandler62());
		reasonModel2.SetDouble(reasonModel.GetNullable());
		reasonModel2.SetDouble2(reasonModel.GetNullable2());
		reasonModel2.SetFlagBoolean(reasonModel.GetFlag());
		reasonModel2.SetPowerModeMode(reasonModel.GetPowerModeMode());
		reasonModel2.SetGuid3(reasonModel.GetNullable3());
		reasonModel2.SetGuid4(reasonModel.GetNullable4());
		reasonModel2.SetGuidManager2(reasonModel.GetReadOnlyList());
		reasonModel2.SetFlag2(reasonModel.GetFlag2());
		reasonModel2.SetFlag3(reasonModel.GetFlag3());
		return reasonModel2;
	}

	internal static BoosterX.Core.ReasonModel ResolveReasonModel(SourcesModel3 sourcesModel3)
	{
		return ResolveReasonModelSourcesModel3(sourcesModel3);
	}

	internal static BoosterX.Core.ReasonModel ResolveReasonModelSourcesModel3(SourcesModel3 sourcesModel3)
	{
		BoosterX.Core.ReasonModel reasonModel = sourcesModel3.GetReasonModel();
		if (reasonModel != null && reasonModel.GetReasonKind2() != 0)
		{
			ReasonKind2 reasonKind = reasonModel.GetReasonKind2();
			if ((uint)(reasonKind - 2) <= 1u)
			{
				ApplyReasonModel(reasonModel);
				return reasonModel;
			}
			DoubleHandler6 doubleHandler = ResolveDoubleHandler6(sourcesModel3, (CpuPerformanceStackOption)3);
			DoubleHandler6 doubleHandler2 = ResolveDoubleHandler6(sourcesModel3, (CpuPerformanceStackOption)5);
			CoresModel3[] items = sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel331) => coresModel331.GetCpuPerformanceStackOption() == (CpuPerformanceStackOption)3).ToArray();
			CoresModel3[] items2 = sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel332) => coresModel332.GetCpuPerformanceStackOption() == (CpuPerformanceStackOption)5).ToArray();
			bool flag = ((reasonModel.GetPowerModeMode() != PowerModeMode.EppTemporaryScheme) ? (CalculateValue(items, CpuPerformanceStackService4._id) >= 0.5 && CalculateValue(items2, CpuPerformanceStackService4._id2) >= 0.5) : (CalculateValueCoresModel3(items) >= 0.5 && CalculateValueCoresModel3(items2) >= 0.5));
			double? @double = ResolveDouble(doubleHandler.GetNullable2(), doubleHandler2.GetNullable2());
			double? double2 = ResolveDoubleSourcesModel3(sourcesModel3);
			double num = Math.Max(doubleHandler.GetNullable3().GetValueOrDefault(100.0), doubleHandler2.GetNullable3().GetValueOrDefault(100.0));
			double num2 = Math.Abs(doubleHandler.GetNullable5().GetValueOrDefault() - doubleHandler2.GetNullable5().GetValueOrDefault());
			bool flag2 = doubleHandler.GetNumber() >= 8 && doubleHandler2.GetNumber() >= 8 && doubleHandler.GetNumber2() >= Math.Max(1, sourcesModel3.GetNumber() / 2) && doubleHandler2.GetNumber2() >= Math.Max(1, sourcesModel3.GetNumber() / 2) && @double.HasValue && double2.HasValue && num2 <= 15.0;
			ReasonKind2 reasonKind2;
			string reason;
			if (!reasonModel.GetFlag3())
			{
				reasonKind2 = (ReasonKind2)2;
				reason = "Исходный Power Mode не удалось подтвердить после восстановления; результат сравнения отброшен.";
			}
			else if (!flag)
			{
				reasonKind2 = (ReasonKind2)3;
				reason = ((reasonModel.GetPowerModeMode() == PowerModeMode.EppTemporaryScheme) ? "EPP values были записаны, но повторное чтение не подтвердило обе тестовые фазы." : "Windows приняла user vote, но официальный callback не подтвердил разные effective Power Mode в обеих фазах.");
			}
			else if (!reasonModel.GetFlag2())
			{
				reasonKind2 = (ReasonKind2)2;
				reason = "Не удалось подтвердить одинаковое размещение controlled workload по CPU topology в обеих фазах.";
			}
			else if (!flag2)
			{
				reasonKind2 = (ReasonKind2)2;
				reason = "Недостаточно сопоставимых APERF/MPERF samples, покрытия cores или одинаковой нагрузки.";
			}
			else if (@double.Value >= 10.0 && @double.Value > num * 2.5 && double2.Value >= 75.0)
			{
				reasonKind2 = (ReasonKind2)6;
				reason = "Разница между одинаковыми workload-фазами заметно превышает внутренний шум и согласована между cores.";
			}
			else if (@double.Value >= 4.0 && @double.Value > num * 1.5 && double2.Value >= 60.0)
			{
				reasonKind2 = (ReasonKind2)5;
				reason = "Windows CPU power preference дала умеренное, воспроизводимое изменение effective performance относительно шума.";
			}
			else if (@double.Value <= Math.Max(4.0, num * 1.5))
			{
				reasonKind2 = (ReasonKind2)4;
				reason = "При одинаковой контролируемой нагрузке различие CPU power preference не вышло устойчиво за уровень telemetry noise.";
			}
			else
			{
				reasonKind2 = (ReasonKind2)2;
				reason = "Изменение не было достаточно согласованным между cores для надёжной классификации.";
			}
			BoosterX.Core.ReasonModel reasonModel2 = new BoosterX.Core.ReasonModel();
			reasonModel2.SetReasonKind2(reasonKind2);
			reasonModel2.SetDoubleHandler6(doubleHandler);
			reasonModel2.SetDoubleHandler62(doubleHandler2);
			reasonModel2.SetDouble(@double);
			reasonModel2.SetDouble2(double2);
			reasonModel2.SetFlag(flag);
			reasonModel2.SetPowerModeMode(reasonModel.GetPowerModeMode());
			reasonModel2.SetGuid(reasonModel.GetNullable3());
			reasonModel2.SetGuid2(reasonModel.GetNullable4());
			reasonModel2.SetGuidManager2(reasonModel.GetReadOnlyList());
			reasonModel2.SetFlagBoolean(reasonModel.GetFlag2());
			reasonModel2.SetFlag2(reasonModel.GetFlag3());
			reasonModel2.Reason = reason;
			ApplyReasonModel(reasonModel2);
			return reasonModel2;
		}
		BoosterX.Core.ReasonModel reasonModel3 = new BoosterX.Core.ReasonModel();
		reasonModel3.SetReasonKind2((ReasonKind2)0);
		reasonModel3.Reason = FormatTextString("CpuStackTelemetryPowerPlanNotTested", Array.Empty<object>());
		ApplyReasonModel(reasonModel3);
		return reasonModel3;
	}

	private static void ApplyReasonModel(BoosterX.Core.ReasonModel reasonModel)
	{
		RunAction("BestEfficiency", reasonModel.GetDoubleHandler6());
		RunAction("BestPerformance", reasonModel.GetDoubleHandler62());
	}

	private static void RunAction(string value, DoubleHandler6 doubleHandler6)
	{
	}

	private static string FormatText(double? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F4", CultureInfo.InvariantCulture);
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		obj = "-";
		goto IL_0030;
		IL_0030:
		return (string)obj;
	}

	private static DoubleHandler6 ResolveDoubleHandler6(SourcesModel3 sourcesModel3, CpuPerformanceStackOption cpuPerformanceStackOption)
	{
		CoresModel3[] source = sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel32) => coresModel32.GetCpuPerformanceStackOption() == cpuPerformanceStackOption).ToArray();
		double[] array = source.SelectMany((CoresModel3 coresModel333) => coresModel333.Cores).Where((UInt16Manager uInt16Manager34) => uInt16Manager34.GetFlag() && uInt16Manager34.GetNullable7().HasValue).Select((UInt16Manager uInt16Manager35) => uInt16Manager35.GetNullable7().Value)
			.ToArray();
		double[] array2 = source.SelectMany((CoresModel3 coresModel336) => coresModel336.Cores).Where((UInt16Manager uInt16Manager37) => uInt16Manager37.GetFlag() && uInt16Manager37.GetNullable6().HasValue).Select((UInt16Manager uInt16Manager38) => uInt16Manager38.GetNullable6().Value)
			.ToArray();
		double[] array3 = source.Select((CoresModel3 coresModel339) => coresModel339.Cores.Where((UInt16Manager uInt16Manager40) => uInt16Manager40.GetFlag() && uInt16Manager40.GetNullable7().HasValue).Select((UInt16Manager uInt16Manager41) => uInt16Manager41.GetNullable7().Value).ToArray()).Where((double[] doubleArray42) => doubleArray42.Length != 0).Select((double[] doubleArray43) => CalculateValueDouble(doubleArray43, 0.5))
			.ToArray();
		double? amount = ((array.Length == 0) ? null : new double?(CalculateValueDouble(array, 0.5)));
		double? @double = ((!amount.HasValue || !(amount.GetValueOrDefault() > 0.0) || array3.Length <= 1) ? null : new double?(100.0 * CalculateValueDouble(array3.Select((double value3) => Math.Abs(value3 - amount.Value)).ToArray(), 0.5) / amount.Value));
		double? double2 = ((array3.Length <= 1 || array3[0] <= 0.0) ? null : new double?(100.0 * (array3.Max() - array3[0]) / array3[0]));
		double[] array4 = source.Where((CoresModel3 coresModel344) => coresModel344.GetNullable().HasValue).Select((CoresModel3 coresModel345) => coresModel345.GetNullable().Value).ToArray();
		double[] array5 = source.Where((CoresModel3 coresModel346) => coresModel346.GetReadOnlyList().Count > 0).Select((Func<CoresModel3, double>)((CoresModel3 coresModel347) => coresModel347.GetReadOnlyList().Count((IdModel3 idModel348) => idModel348.GetFlag()))).ToArray();
		double[] array6 = source.SelectMany((CoresModel3 coresModel349) => coresModel349.Cores).Where((UInt16Manager uInt16Manager50) => uInt16Manager50.GetNullable11().HasValue).Select((Func<UInt16Manager, double>)((UInt16Manager uInt16Manager51) => (uInt16Manager51.GetNullable11().Value >> 16) & 0xFFuL))
			.ToArray();
		DoubleHandler6 doubleHandler = new DoubleHandler6();
		doubleHandler.SetNumber(array3.Length);
		doubleHandler.SetNumberInt32(source.SelectMany((CoresModel3 coresModel352) => coresModel352.Cores).Where((UInt16Manager uInt16Manager53) => uInt16Manager53.GetFlag()).Select((UInt16Manager uInt16Manager54) => uInt16Manager54.GetText2())
			.Distinct()
			.Count());
		doubleHandler.SetDouble((array2.Length == 0) ? null : new double?(CalculateValueDouble(array2, 0.5)));
		doubleHandler.SetDouble2(amount);
		doubleHandler.SetDouble3(@double);
		doubleHandler.SetDouble4(double2);
		doubleHandler.SetDouble5((array4.Length == 0) ? null : new double?(CalculateValueDouble(array4, 0.5)));
		doubleHandler.SetDouble6((array5.Length == 0) ? null : new double?(CalculateValueDouble(array5, 0.5)));
		doubleHandler.SetDouble7((array6.Length == 0) ? null : new double?(CalculateValueDouble(array6, 0.5)));
		return doubleHandler;
	}

	private static double CalculateValue(IEnumerable<CoresModel3> items, Guid id)
	{
		Guid[] array = items.Where((CoresModel3 coresModel355) => coresModel355.GetNullable3().HasValue).Select((CoresModel3 coresModel356) => coresModel356.GetNullable3().Value).ToArray();
		if (array.Length != 0)
		{
			return (double)array.Count((Guid id5) => id5 == id) / (double)array.Length;
		}
		return 0.0;
	}

	private static double CalculateValueCoresModel3(IEnumerable<CoresModel3> items)
	{
		bool?[] array = items.Select((CoresModel3 coresModel357) => coresModel357.GetNullable4()).ToArray();
		if (array.Length != 0)
		{
			return (double)array.Count((bool? enabled58) => enabled58.GetValueOrDefault()) / (double)array.Length;
		}
		return 0.0;
	}

	private static double? ResolveDouble(double? value, double? amount)
	{
		if (value.HasValue && value.GetValueOrDefault() > 0.0 && amount.HasValue)
		{
			return 100.0 * Math.Abs(amount.Value - value.Value) / value.Value;
		}
		return null;
	}

	private static double? ResolveDoubleSourcesModel3(SourcesModel3 sourcesModel3)
	{
		Dictionary<string, double> cache2 = ResolveDictionary(sourcesModel3, (CpuPerformanceStackOption)3);
		Dictionary<string, double> cache = ResolveDictionary(sourcesModel3, (CpuPerformanceStackOption)5);
		string[] array = cache2.Keys.Intersect(cache.Keys).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		double amount = cache.Values.DefaultIfEmpty().Average() - cache2.Values.DefaultIfEmpty().Average();
		if (Math.Abs(amount) < 0.0001)
		{
			return 100.0;
		}
		int num = array.Count((string value67) => Math.Sign(cache[value67] - cache2[value67]) == Math.Sign(amount));
		return 100.0 * (double)num / (double)array.Length;
	}

	private static Dictionary<string, double> ResolveDictionary(SourcesModel3 sourcesModel3, CpuPerformanceStackOption cpuPerformanceStackOption)
	{
		return sourcesModel3.GetReadOnlyList().Where((CoresModel3 coresModel369) => coresModel369.GetCpuPerformanceStackOption() == cpuPerformanceStackOption).SelectMany((CoresModel3 coresModel359) => coresModel359.Cores)
			.Where((UInt16Manager uInt16Manager60) => uInt16Manager60.GetFlag() && uInt16Manager60.GetNullable7().HasValue)
			.GroupBy((UInt16Manager uInt16Manager61) => uInt16Manager61.GetText2())
			.ToDictionary((IGrouping<string, UInt16Manager> grouping62) => grouping62.Key, (IGrouping<string, UInt16Manager> grouping63) => CalculateValueDouble(grouping63.Select((UInt16Manager uInt16Manager64) => uInt16Manager64.GetNullable7().Value).ToArray(), 0.5));
	}

	private static SourcesKind ResolveSourcesKind(ReasonKind2 reasonKind2)
	{
		switch (reasonKind2)
		{
		default:
			return (SourcesKind)0;
		case (ReasonKind2)2:
			return (SourcesKind)4;
		case (ReasonKind2)3:
			return (SourcesKind)5;
		case (ReasonKind2)4:
		case (ReasonKind2)5:
		case (ReasonKind2)6:
			return (SourcesKind)1;
		}
	}

	private static (SourcesKind, ReasonModel17) ResolveValueTupleSourcesKind(SourcesKind sourcesKind, SourcesModel3 sourcesModel3, string text2, string text3, IReadOnlyList<double> items, IReadOnlyList<double> items2)
	{
		if (items == null)
		{
			items = Array.Empty<double>();
		}
		if (items2 == null)
		{
			items2 = Array.Empty<double>();
		}
		ReasonModel17 reasonModel = new ReasonModel17();
		reasonModel.SetDouble((items.Count == 0) ? null : new double?(CalculateValueDouble(items, 0.1)));
		reasonModel.SetDouble2((items.Count == 0) ? null : new double?(CalculateValueDouble(items, 0.9)));
		reasonModel.SetDouble3((items2.Count == 0) ? null : new double?(CalculateValueDouble(items2, 0.1)));
		reasonModel.SetDouble4((items2.Count == 0) ? null : new double?(CalculateValueDouble(items2, 0.9)));
		reasonModel.SetNumber(items.Count);
		reasonModel.SetNumberInt32(sourcesModel3.GetReadOnlyList().Count);
		reasonModel.Reason = text2;
		reasonModel.Source = text3;
		return (sourcesKind, reasonModel);
	}

	private static double CalculateValueDouble(IReadOnlyList<double> items, double amount)
	{
		if (items.Count == 0)
		{
			return 0.0;
		}
		double[] array = items.OrderBy((double value65) => value65).ToArray();
		double num = amount * (double)(array.Length - 1);
		int num2 = (int)Math.Floor(num);
		int num3 = (int)Math.Ceiling(num);
		if (num2 == num3)
		{
			return array[num2];
		}
		double num4 = num - (double)num2;
		return array[num2] + (array[num3] - array[num2]) * num4;
	}

	private static string FormatTextString(string value, object[] args)
	{
		return LocalizedText.Create(value, args).GetText3();
	}
}
