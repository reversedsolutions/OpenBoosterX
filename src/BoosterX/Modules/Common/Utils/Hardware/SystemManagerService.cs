using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using PIManagerX;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class SystemManagerService
{
	internal readonly struct Entry
	{
		private readonly ulong _uInt64;

		private readonly ulong _uInt642;

		private readonly ulong _uInt643;

		public Entry(ulong value, ulong count, ulong count2)
		{
			_uInt64 = value;
			_uInt642 = count;
			_uInt643 = count2;
		}

		public ulong GetUInt64()
		{
			return _uInt64;
		}

		public ulong GetUInt642()
		{
			return _uInt642;
		}

		public ulong GetUInt643()
		{
			return _uInt643;
		}
	}

	private readonly struct Entry2
	{
		private readonly ulong _uInt64;

		private readonly ulong _uInt642;

		private readonly TimeSpan _timeSpan;

		public Entry2(ulong value, ulong count, TimeSpan timeout)
		{
			_uInt64 = value;
			_uInt642 = count;
			_timeSpan = timeout;
		}

		public ulong GetUInt64()
		{
			return _uInt64;
		}

		public ulong GetUInt642()
		{
			return _uInt642;
		}

		public TimeSpan GetTimeSpan()
		{
			return _timeSpan;
		}
	}

	public static readonly TimeSpan Duration = TimeSpan.FromSeconds(18.0);

	public static readonly TimeSpan Duration2 = TimeSpan.FromMilliseconds(250.0);

	private readonly TimeSpan _duration;

	private readonly TimeSpan _duration2;

	public SystemManagerService()
		: this(Duration, Duration2)
	{
	}

	internal SystemManagerService(TimeSpan timeout, TimeSpan timeout2)
	{
		_duration = timeout;
		_duration2 = timeout2;
	}

	public Task<SourcesModel3> ResolveSourcesModel3Async(IProgress<TimeSpanManager2> progress, CancellationToken cancellationToken)
	{
		return Task.Run(() => ResolveSourcesModel3(progress, cancellationToken), cancellationToken);
	}

	private SourcesModel3 ResolveSourcesModel3(IProgress<TimeSpanManager2> progress, CancellationToken cancellationToken)
	{
		string value = Guid.NewGuid().ToString("N").Substring(0, 8);
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		Stopwatch stopwatch = Stopwatch.StartNew();
		ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
		SystemManagerHelper9.TryGetValue(out var items, out var _);
		IdModel3[] array = items.GroupBy((IdModel3 idModel33) => (idModel33.GetUInt16(), idModel33.GetByte2())).Select((IGrouping<(ushort, byte), IdModel3> grouping4) => grouping4.OrderBy((IdModel3 idModel35) => idModel35.GetByte()).First()).OrderBy((IdModel3 idModel36) => idModel36.GetUInt16())
			.ThenBy((IdModel3 idModel37) => idModel37.GetByte2())
			.ToArray();
		int numberInt = array.Select((IdModel3 idModel38) => idModel38.GetUInt16()).Distinct().Count();
		List<CoresModel3> list = new List<CoresModel3>();
		Dictionary<string, Entry2> map = new Dictionary<string, Entry2>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		TimeSpan? timeSpan = null;
		Entry? entry = null;
		CpuPerformanceStackService4 input = null;
		CancellationTokenSourceEntry cancellationTokenSourceEntry = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		string text2 = null;
		bool flag4 = true;
		bool flag5 = true;
		PowerModeMode powerModeMode = PowerModeMode.None;
		Guid? guid = null;
		Guid? guid2 = null;
		IReadOnlyList<GuidManager2> guidManager = Array.Empty<GuidManager2>();
		CpuPerformanceStackOption? cpuPerformanceStackOption = null;
		using CpuPerformanceStackService cpuPerformanceStackService = CpuPerformanceStackService.Create(errorModel);
		IReadOnlyList<ReasonModel11> readOnlyList = new BoosterX.Core.ArrayReadOnlyList<ReasonModel11>(new ReasonModel11[4]
		{
			GetReasonModel11(),
			cpuPerformanceStackService.Status,
			GetReasonModel112(),
			ResolveReasonModel11(errorModel, cpuPerformanceStackService.Status)
		});
		foreach (ReasonModel11 item2 in readOnlyList)
		{
			_ = item2;
		}
		bool flag6;
		if (cpuPerformanceStackService.Status.GetAvailableMode() != AvailableMode.Available)
		{
			flag6 = false;
			text2 = "APERF/MPERF telemetry недоступна; безопасное A/B сравнение Power Mode не запускалось.";
		}
		else if (flag6 = CpuPerformanceStackService4.TryGetValue(out input, out text2))
		{
			powerModeMode = input.GetPowerModeMode();
			guid = input.GetNullable();
			guid2 = input.GetGuid();
			guidManager = input.GetReadOnlyList();
		}
		try
		{
			while (stopwatch.Elapsed < _duration)
			{
				cancellationToken.ThrowIfCancellationRequested();
				TimeSpan elapsed = stopwatch.Elapsed;
				CpuPerformanceStackOption cpuPerformanceStackOption2 = ResolveCpuPerformanceStackOption(elapsed, flag6 && !flag3);
				if (cpuPerformanceStackOption != cpuPerformanceStackOption2)
				{
					cpuPerformanceStackOption = cpuPerformanceStackOption2;
				}
				if (input != null && input.Validate())
				{
					text2 = "Источник питания изменился во время теста; сравнение отменено.";
					flag3 = true;
					flag4 = input.Validate2();
					input = null;
					cancellationTokenSourceEntry?.Dispose();
					cancellationTokenSourceEntry = null;
					cpuPerformanceStackOption2 = (CpuPerformanceStackOption)0;
				}
				if (input != null && elapsed >= TimeSpan.FromSeconds(4.0) && !flag && !(flag = input.TryGetValueString(out text2)))
				{
					flag3 = true;
					flag4 = input.Validate2();
					input = null;
				}
				if (input != null && elapsed >= TimeSpan.FromSeconds(10.0) && !flag2 && !(flag2 = input.TryGetValue2(out text2)))
				{
					flag3 = true;
					flag4 = input.Validate2();
					input = null;
				}
				bool flag7;
				switch (cpuPerformanceStackOption2)
				{
				default:
					flag7 = false;
					break;
				case (CpuPerformanceStackOption)1:
				case (CpuPerformanceStackOption)3:
				case (CpuPerformanceStackOption)5:
					flag7 = true;
					break;
				}
				bool flag8;
				if ((flag8 = flag7) && cancellationTokenSourceEntry == null)
				{
					cancellationTokenSourceEntry = new CancellationTokenSourceEntry(array);
					flag5 &= cancellationTokenSourceEntry.GetFlag();
				}
				else if (!flag8 && cancellationTokenSourceEntry != null)
				{
					cancellationTokenSourceEntry.Dispose();
					cancellationTokenSourceEntry = null;
				}
				if (timeSpan.HasValue && elapsed - timeSpan.Value > TimeSpan.FromTicks(_duration2.Ticks * 5L / 2L))
				{
					num3++;
				}
				timeSpan = elapsed;
				SystemManagerHelper9.TryGetValue(out var items2, out var text3);
				Dictionary<string, IdModel3> dictionary = items2.ToDictionary((IdModel3 idModel39) => idModel39.GetText());
				bool flag9 = (list.Count & 3) == 0;
				List<UInt16Manager> list2 = new List<UInt16Manager>(array.Length);
				IdModel3[] array2 = array;
				foreach (IdModel3 idModel40 in array2)
				{
					cancellationToken.ThrowIfCancellationRequested();
					IdModel3 value2;
					IdModel3 idModel41 = (dictionary.TryGetValue(idModel40.GetText(), out value2) ? value2 : idModel40);
					int count;
					UInt16Manager uInt16Manager = cpuPerformanceStackService.TryResolve(idModel41, flag9, out count, flag3: false);
					num += count;
					bool flag10;
					UInt16Manager item = TryResolve(uInt16Manager, elapsed, map, out flag10);
					if (flag10)
					{
						num2++;
					}
					list2.Add(item);
				}
				double? @double = ResolveDouble(ref entry);
				Guid id;
				Guid? guid3 = (SystemManagerHelper12.TryGetValue(out id) ? new Guid?(id) : null);
				Guid id2;
				Guid? guid4 = ((input == null || !input.TryGetValueGuid(out id2)) ? null : new Guid?(id2));
				CoresModel3 coresModel = new CoresModel3();
				coresModel.SetDateTimeOffset(DateTimeOffset.UtcNow);
				coresModel.SetTimeSpan(elapsed);
				coresModel.SetDouble(@double);
				coresModel.SetGuid(guid3);
				coresModel.SetGuid2(guid4);
				coresModel.SetBoolean(input?.GetBoolean());
				coresModel.SetIdModel3(items2);
				coresModel.Cores = list2;
				coresModel.SetText(text3);
				coresModel.SetCpuPerformanceStackOption(cpuPerformanceStackOption2);
				CoresModel3 coresModel2 = coresModel;
				list.Add(coresModel2);
				BuildText(value, list.Count, coresModel2, num, num2, num3);
				TimeSpan timeSpan2 = _duration - stopwatch.Elapsed;
				if (timeSpan2 < TimeSpan.Zero)
				{
					timeSpan2 = TimeSpan.Zero;
				}
				if (progress != null)
				{
					TimeSpanManager2 timeSpanManager = new TimeSpanManager2();
					timeSpanManager.SetTimeSpan(stopwatch.Elapsed);
					timeSpanManager.SetTimeSpan2(timeSpan2);
					timeSpanManager.SetNumber(list.Count);
					timeSpanManager.SetCpuPerformanceStackOption(cpuPerformanceStackOption2);
					progress.Report(timeSpanManager);
				}
				TimeSpan timeSpan3 = TimeSpan.FromTicks(list.Count * _duration2.Ticks - stopwatch.Elapsed.Ticks);
				if (timeSpan3 > TimeSpan.Zero && cancellationToken.WaitHandle.WaitOne(timeSpan3))
				{
					cancellationToken.ThrowIfCancellationRequested();
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			cancellationTokenSourceEntry?.Dispose();
			if (input != null)
			{
				if (progress != null)
				{
					TimeSpanManager2 timeSpanManager2 = new TimeSpanManager2();
					timeSpanManager2.SetTimeSpan(stopwatch.Elapsed);
					timeSpanManager2.SetTimeSpan2(TimeSpan.Zero);
					timeSpanManager2.SetNumber(list.Count);
					timeSpanManager2.SetCpuPerformanceStackOption((CpuPerformanceStackOption)6);
					progress.Report(timeSpanManager2);
				}
				flag4 = input.Validate2();
			}
		}
		stopwatch.Stop();
		SourcesModel3 sourcesModel = new SourcesModel3();
		sourcesModel.SetDateTimeOffset(utcNow);
		sourcesModel.SetDateTimeOffset2(DateTimeOffset.UtcNow);
		sourcesModel.SetTimeSpan(_duration);
		sourcesModel.SetTimeSpan2(stopwatch.Elapsed);
		sourcesModel.SetTimeSpan3(_duration2);
		sourcesModel.SetErrorModel2(errorModel);
		sourcesModel.Sources = readOnlyList;
		sourcesModel.SetCoresModel3(list);
		sourcesModel.SetNumber(array.Length);
		sourcesModel.SetNumberInt32(numberInt);
		sourcesModel.SetNumber2(num);
		sourcesModel.SetNumber3(num2);
		sourcesModel.SetNumber4(num3);
		BoosterX.Core.ReasonModel reasonModel = new BoosterX.Core.ReasonModel();
		reasonModel.SetReasonKind2((flag6 && flag && flag2 && !flag3) ? ((ReasonKind2)1) : (flag3 ? ((ReasonKind2)2) : ((ReasonKind2)3)));
		reasonModel.SetPowerModeMode(powerModeMode);
		reasonModel.SetGuid(guid);
		reasonModel.SetGuid2(guid2);
		reasonModel.SetGuidManager2(guidManager);
		reasonModel.SetFlagBoolean(flag5);
		reasonModel.SetFlag2(flag4);
		reasonModel.Reason = text2;
		sourcesModel.SetReasonModel(reasonModel);
		return sourcesModel;
	}

	private static void BuildText(string value, int count, CoresModel3 coresModel3, int count3, int count4, int count5)
	{
		coresModel3.GetReadOnlyList().Count((IdModel3 idModel310) => idModel310.GetFlag());
		UInt16Manager[] source = coresModel3.Cores.Where((UInt16Manager uInt16Manager11) => uInt16Manager11.GetFlag()).ToArray();
		source.Where((UInt16Manager uInt16Manager12) => uInt16Manager12.GetNullable6().HasValue).Select((UInt16Manager uInt16Manager13) => uInt16Manager13.GetNullable6().Value).ToArray();
		source.Where((UInt16Manager uInt16Manager14) => uInt16Manager14.GetNullable7().HasValue).Select((UInt16Manager uInt16Manager15) => uInt16Manager15.GetNullable7().Value).ToArray();
		string.Join(",", coresModel3.Cores.Where((UInt16Manager uInt16Manager16) => !uInt16Manager16.GetFlag()).GroupBy((UInt16Manager uInt16Manager17) => uInt16Manager17.GetError() ?? "unknown").Select((IGrouping<string, UInt16Manager> grouping18) => $"{grouping18.Key}:{grouping18.Count()}"));
		StringBuilder stringBuilder = new StringBuilder();
		using IEnumerator<UInt16Manager> enumerator = coresModel3.Cores.GetEnumerator();
		UInt16Manager current;
		StringBuilder stringBuilder4;
		object obj3;
		for (; enumerator.MoveNext(); stringBuilder4.Append((string)obj3).Append(",mhz=").Append(FormatText(current.GetNullable6()))
			.Append(",ratio=")
			.Append(FormatText(current.GetNullable7()))
			.Append(",valid=")
			.Append(current.GetFlag())
			.Append(",error=")
			.Append(current.GetError() ?? "none")
			.Append(",cppc-cap1=")
			.Append(FormatTextUInt64(current.GetNullable8()))
			.Append(",cppc-cap2=")
			.Append(FormatTextUInt64(current.GetNullable9()))
			.Append(",cppc-enable=")
			.Append(FormatTextUInt64(current.GetNullable10()))
			.Append(",cppc-request=")
			.Append(FormatTextUInt64(current.GetNullable11()))
			.Append(",cppc-status=")
			.Append(FormatTextUInt64(current.GetNullable12())))
		{
			current = enumerator.Current;
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" | ");
			}
			StringBuilder stringBuilder2 = stringBuilder.Append(current.GetText()).Append("/C").Append(current.GetByte2())
				.Append("/E")
				.Append(current.GetByte3())
				.Append(":parked=");
			bool? nullable = current.GetNullable();
			object obj;
			if (nullable.HasValue)
			{
				obj = nullable.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_0215;
				}
			}
			obj = "unknown";
			goto IL_0215;
			IL_0255:
			object stringBuilder3;
			object obj2;
			stringBuilder4 = ((StringBuilder)stringBuilder3).Append((string)obj2).Append(",mperf=");
			ulong? nullable2 = current.GetNullable3();
			if (nullable2.HasValue)
			{
				obj3 = nullable2.GetValueOrDefault().ToString(CultureInfo.InvariantCulture);
				if (obj3 != null)
				{
					continue;
				}
			}
			obj3 = "-";
			continue;
			IL_0215:
			stringBuilder3 = stringBuilder2.Append((string)obj).Append(",aperf=");
			nullable2 = current.GetNullable2();
			if (nullable2.HasValue)
			{
				obj2 = nullable2.GetValueOrDefault().ToString(CultureInfo.InvariantCulture);
				if (obj2 != null)
				{
					goto IL_0255;
				}
			}
			obj2 = "-";
			goto IL_0255;
		}
	}

	private static double? CreateDouble(double[] doubleArray)
	{
		if (doubleArray.Length != 0)
		{
			return doubleArray.Min();
		}
		return null;
	}

	private static double? CreateDouble2(double[] doubleArray)
	{
		if (doubleArray.Length != 0)
		{
			return doubleArray.Max();
		}
		return null;
	}

	private static double? CreateDouble3(double[] doubleArray)
	{
		if (doubleArray.Length != 0)
		{
			return doubleArray.Average();
		}
		return null;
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

	private static string FormatTextGuid(Guid? id)
	{
		object obj;
		if (id.HasValue)
		{
			obj = id.GetValueOrDefault().ToString("D");
			if (obj != null)
			{
				goto IL_002b;
			}
		}
		obj = "-";
		goto IL_002b;
		IL_002b:
		return (string)obj;
	}

	private static string FormatTextUInt64(ulong? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X16}";
	}

	private static CpuPerformanceStackOption ResolveCpuPerformanceStackOption(TimeSpan timeout, bool flag)
	{
		if (!flag)
		{
			if (timeout >= TimeSpan.FromSeconds(6.0) && timeout < TimeSpan.FromSeconds(9.0))
			{
				return (CpuPerformanceStackOption)1;
			}
			return (CpuPerformanceStackOption)0;
		}
		if (timeout < TimeSpan.FromSeconds(4.0))
		{
			return (CpuPerformanceStackOption)0;
		}
		if (timeout < TimeSpan.FromSeconds(6.0))
		{
			return (CpuPerformanceStackOption)2;
		}
		if (timeout < TimeSpan.FromSeconds(9.0))
		{
			return (CpuPerformanceStackOption)3;
		}
		if (timeout < TimeSpan.FromSeconds(12.0))
		{
			return (CpuPerformanceStackOption)4;
		}
		if (timeout < TimeSpan.FromSeconds(15.0))
		{
			return (CpuPerformanceStackOption)5;
		}
		return (CpuPerformanceStackOption)7;
	}

	internal static ErrorRecord ResolveErrorRecord(ulong value, ulong count, TimeSpan timeout, ulong count3, ulong count4, TimeSpan timeout2)
	{
		if (timeout2 <= timeout)
		{
			return ErrorRecord.CreateString("NonMonotonicTimestamp");
		}
		if (count3 >= value && count4 >= count)
		{
			ulong num = count3 - value;
			ulong num2 = count4 - count;
			double totalSeconds = (timeout2 - timeout).TotalSeconds;
			if (num != 0L && num2 != 0L && totalSeconds > 0.0)
			{
				double num3 = (double)num / totalSeconds / 1000000.0;
				double num4 = (double)num / (double)num2;
				if (!double.IsNaN(num3) && !double.IsInfinity(num3) && !double.IsNaN(num4) && !double.IsInfinity(num4) && !(num3 <= 0.0) && !(num3 > 20000.0) && !(num4 <= 0.0) && num4 <= 10.0)
				{
					return ErrorRecord.Create(num3, num4);
				}
				return ErrorRecord.CreateString("CounterDeltaOutOfRange");
			}
			return ErrorRecord.CreateString("NoCounterProgress");
		}
		return ErrorRecord.Create2("CounterResetOrOverflow");
	}

	private static UInt16Manager TryResolve(UInt16Manager uInt16Manager, TimeSpan timeout, IDictionary<string, Entry2> map, out bool flag3)
	{
		flag3 = false;
		ErrorRecord errorRecord = ErrorRecord.CreateString(uInt16Manager.GetError() ?? "InitialCounterSample");
		if (uInt16Manager.GetNullable2().HasValue && uInt16Manager.GetNullable3().HasValue)
		{
			if (map.TryGetValue(uInt16Manager.GetText(), out var value))
			{
				errorRecord = ResolveErrorRecord(value.GetUInt64(), value.GetUInt642(), value.GetTimeSpan(), uInt16Manager.GetNullable2().Value, uInt16Manager.GetNullable3().Value, timeout);
				flag3 = errorRecord.GetFlag2();
			}
			map[uInt16Manager.GetText()] = new Entry2(uInt16Manager.GetNullable2().Value, uInt16Manager.GetNullable3().Value, timeout);
		}
		UInt16Manager uInt16Manager2 = new UInt16Manager();
		uInt16Manager2.SetUInt16(uInt16Manager.GetUInt16());
		uInt16Manager2.SetByte(uInt16Manager.GetByte());
		uInt16Manager2.SetByte2(uInt16Manager.GetByte2());
		uInt16Manager2.SetByte3(uInt16Manager.GetByte3());
		uInt16Manager2.SetBoolean(uInt16Manager.GetNullable());
		uInt16Manager2.SetUInt64(uInt16Manager.GetNullable2());
		uInt16Manager2.SetUInt642(uInt16Manager.GetNullable3());
		uInt16Manager2.SetDouble3(errorRecord.GetNullable());
		uInt16Manager2.SetDouble4(errorRecord.GetNullable2());
		uInt16Manager2.SetFlag(errorRecord.GetFlag());
		uInt16Manager2.SetText(errorRecord.GetFlag() ? null : errorRecord.Error);
		uInt16Manager2.SetUInt643(uInt16Manager.GetNullable8());
		uInt16Manager2.SetUInt644(uInt16Manager.GetNullable9());
		uInt16Manager2.SetUInt645(uInt16Manager.GetNullable10());
		uInt16Manager2.SetUInt646(uInt16Manager.GetNullable11());
		uInt16Manager2.SetUInt647(uInt16Manager.GetNullable12());
		return uInt16Manager2;
	}

	internal static double? ResolveDouble(ref Entry? entry)
	{
		if (!BoosterXWin32.GetSystemTimes(out var idleTime, out var kernelTime, out var userTime))
		{
			return null;
		}
		Entry entry2 = new Entry(CalculateValue(idleTime), CalculateValue(kernelTime), CalculateValue(userTime));
		if (!entry.HasValue)
		{
			entry = entry2;
			return null;
		}
		Entry value = entry.Value;
		entry = entry2;
		return ResolveDoubleEntry(value, entry2);
	}

	internal static double? ResolveDoubleEntry(Entry entry, Entry entry2)
	{
		if (entry2.GetUInt64() >= entry.GetUInt64() && entry2.GetUInt642() >= entry.GetUInt642() && entry2.GetUInt643() >= entry.GetUInt643())
		{
			ulong num = entry2.GetUInt64() - entry.GetUInt64();
			ulong num2 = entry2.GetUInt642() - entry.GetUInt642() + (entry2.GetUInt643() - entry.GetUInt643());
			if (num2 != 0L && num <= num2)
			{
				return Math.Max(0.0, Math.Min(100.0, 100.0 * (double)(num2 - num) / (double)num2));
			}
			return null;
		}
		return null;
	}

	private static ReasonModel11 GetReasonModel11()
	{
		ReasonModel11 reasonModel = new ReasonModel11();
		reasonModel.Id = "windows-runtime";
		reasonModel.Name = "Windows runtime telemetry";
		reasonModel.SetAvailableMode(AvailableMode.Available);
		reasonModel.Reason = "GetSystemTimes, GetSystemCpuSetInformation and PowrProf read APIs.";
		reasonModel.SetLowMode(LowMode.High);
		return reasonModel;
	}

	private static ReasonModel11 GetReasonModel112()
	{
		ReasonModel11 reasonModel = new ReasonModel11();
		reasonModel.Id = "deep-idle-residency";
		reasonModel.Name = "Deep idle residency counters";
		reasonModel.SetAvailableMode(AvailableMode.Unavailable);
		reasonModel.Reason = LocalizedText.Create("CpuStackTelemetryDeepIdleUnavailableReason", Array.Empty<object>()).GetText3();
		reasonModel.SetLowMode(LowMode.High);
		return reasonModel;
	}

	private static ReasonModel11 ResolveReasonModel11(ErrorModel2 errorModel2, ReasonModel11 reasonModel11)
	{
		bool flag = string.Equals(errorModel2.GetText(), "GenuineIntel", StringComparison.Ordinal);
		bool flag2 = string.Equals(errorModel2.GetText(), "AuthenticAMD", StringComparison.Ordinal);
		bool flag3;
		switch (errorModel2.GetNullable())
		{
		case 23:
		case 25:
		case 26:
			flag3 = true;
			break;
		default:
			flag3 = false;
			break;
		}
		bool flag4 = flag3;
		if (flag)
		{
			ReasonModel11 reasonModel12 = new ReasonModel11();
			reasonModel12.Id = "intel-hwp-state";
			reasonModel12.Name = "Intel HWP hardware state";
			reasonModel12.SetAvailableMode(errorModel2.GetNullable5().GetValueOrDefault() ? AvailableMode.Unavailable : AvailableMode.Unsupported);
			reasonModel12.Reason = "The signed IntelMSR 0.1.6 allowlist does not expose IA32_PM_ENABLE or IA32_HWP_REQUEST.";
			reasonModel12.SetLowMode(LowMode.High);
			return reasonModel12;
		}
		ReasonModel11 obj = new ReasonModel11
		{
			Id = "amd-cppc-msr",
			Name = "AMD CPPC MSR state"
		};
		int availableMode;
		if (flag2)
		{
			bool? nullable = errorModel2.GetNullable11();
			flag3 = false;
			if (nullable != false)
			{
				availableMode = (int)((!flag4) ? AvailableMode.Unavailable : reasonModel11.GetAvailableMode());
				goto IL_00eb;
			}
		}
		availableMode = 3;
		goto IL_00eb;
		IL_00eb:
		obj.SetAvailableMode((AvailableMode)availableMode);
		object reason;
		if (flag2)
		{
			bool? nullable = errorModel2.GetNullable11();
			flag3 = false;
			reason = ((nullable == false) ? "CPUID does not report AMD CPPC." : ((!flag4) ? "CPPC MSR decoding is not enabled for this AMD family." : "CPPC state uses the existing signed AMDFamily17 module when PawnIO is available."));
		}
		else
		{
			reason = "Not an AMD processor.";
		}
		obj.Reason = (string)reason;
		obj.SetLowMode(LowMode.High);
		return obj;
	}

	internal static string FormatTextAvailableMode(AvailableMode availableMode)
	{
		return LocalizedText.Create(availableMode switch
		{
			AvailableMode.Available => "CpuStackAvailable", 
			AvailableMode.Unavailable => "CpuStackUnavailable", 
			AvailableMode.Unsupported => "CpuStackNotSupported", 
			_ => "CpuStackUnknown", 
		}, Array.Empty<object>()).GetText3();
	}

	private static ulong CalculateValue(BoosterXWin32.FileTime fileTime)
	{
		return ((ulong)fileTime.HighDateTime << 32) | fileTime.LowDateTime;
	}
}
