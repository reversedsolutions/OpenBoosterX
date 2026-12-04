using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class CpuSetTopologyService : IDisposable
{
	private readonly CpuPerformanceStackService _cpuPerformanceStackService;

	private readonly IReadOnlyDictionary<string, IdModel3> _readOnlyDictionary;

	private readonly Dictionary<string, UInt16Manager> _cache = new Dictionary<string, UInt16Manager>();

	private readonly string _text;

	private CpuSetTopologyService(CpuPerformanceStackService cpuPerformanceStackService, IReadOnlyDictionary<string, IdModel3> map, string text2)
	{
		_cpuPerformanceStackService = cpuPerformanceStackService;
		_readOnlyDictionary = map ?? new Dictionary<string, IdModel3>();
		_text = text2;
	}

	internal bool Validate()
	{
		return _cpuPerformanceStackService?.Validate() ?? false;
	}

	internal string GetText()
	{
		return _text;
	}

	internal static CpuSetTopologyService Create(NormalizedCoreIndexModelManager input)
	{
		try
		{
			ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
			if (!SystemManagerHelper9.TryGetValue(out var items, out var text))
			{
				return new CpuSetTopologyService(null, null, "CpuSets:" + (text ?? "Unavailable"));
			}
			CpuPerformanceStackService cpuPerformanceStackService = CpuPerformanceStackService.Create(errorModel);
			return new CpuSetTopologyService(cpuPerformanceStackService, items.ToDictionary((IdModel3 idModel33) => idModel33.GetText()), cpuPerformanceStackService.Validate() ? null : (cpuPerformanceStackService.Status.Reason ?? cpuPerformanceStackService.Status.GetAvailableMode().ToString()));
		}
		catch (Exception ex)
		{
			return new CpuSetTopologyService(null, null, ex.GetType().Name);
		}
	}

	internal DateTimeManager5 ResolveDateTimeManager5(GroupModel groupModel)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (groupModel != null && Validate() && _readOnlyDictionary.TryGetValue(groupModel.Label, out var value))
		{
			int count;
			UInt16Manager uInt16Manager = _cpuPerformanceStackService.TryResolve(value, flag: false, out count, flag3: true);
			_cache.TryGetValue(uInt16Manager.GetText(), out var value2);
			_cache[uInt16Manager.GetText()] = uInt16Manager;
			return ResolveDateTimeManager5UInt16Manager(value2, uInt16Manager, utcNow);
		}
		return ResolveDateTimeManager5DateTime(utcNow, (groupModel == null) ? "TargetUnavailable" : (GetText() ?? "CpuSetUnavailable"));
	}

	internal IReadOnlyDictionary<int, DateTimeManager5> ResolveReadOnlyDictionary(NormalizedCoreIndexModelManager input)
	{
		return input.GetReadOnlyList().ToDictionary((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.NormalizedCoreIndex, CreateDateTimeManager5);
	}

	internal static DateTimeManager5 ResolveDateTimeManager52(IEnumerable<DateTimeManager5> items)
	{
		return items.Where((DateTimeManager5 dateTimeManage5) => dateTimeManage5?.GetNullable().HasValue ?? false).OrderByDescending((DateTimeManager5 dateTimeManage6) => dateTimeManage6.GetNullable()).FirstOrDefault();
	}

	internal static DateTimeManager5 ResolveDateTimeManager5UInt16Manager(UInt16Manager uInt16Manager, UInt16Manager uInt16Manager2, DateTime timestamp)
	{
		double num;
		ErrorRecord errorRecord;
		double? num2;
		double? @double;
		int num4;
		if (uInt16Manager != null && uInt16Manager2 != null && !(uInt16Manager.GetText() != uInt16Manager2.GetText()) && uInt16Manager.GetNullable2().HasValue && uInt16Manager.GetNullable3().HasValue && uInt16Manager2.GetNullable2().HasValue && uInt16Manager2.GetNullable3().HasValue)
		{
			num = (double)(uInt16Manager2.GetNumber() - uInt16Manager.GetNumber()) * 1000.0 / (double)Stopwatch.Frequency;
			if (!(num < 10.0) && !(num > 2000.0) && Math.Max(uInt16Manager.GetAmount(), uInt16Manager2.GetAmount()) <= Math.Min(5.0, num * 0.01))
			{
				errorRecord = SystemManagerService.ResolveErrorRecord(uInt16Manager.GetNullable2().Value, uInt16Manager.GetNullable3().Value, TimeSpan.Zero, uInt16Manager2.GetNullable2().Value, uInt16Manager2.GetNullable3().Value, TimeSpan.FromMilliseconds(num));
				if (!errorRecord.GetFlag())
				{
					return ResolveDateTimeManager5DateTime(timestamp, errorRecord.Error);
				}
				num2 = null;
				@double = null;
				double? nullable = uInt16Manager2.GetNullable4();
				if (nullable.HasValue && nullable.GetValueOrDefault() > 0.0 && uInt16Manager.GetNullable4() == uInt16Manager2.GetNullable4())
				{
					double num3 = (double)(uInt16Manager2.GetNullable3().Value - uInt16Manager.GetNullable3().Value) / (num * 1000.0 * uInt16Manager2.GetNullable4().Value);
					if (num3 > 0.0 && num3 <= 1.02)
					{
						@double = Math.Min(1.0, num3);
						num2 = errorRecord.GetNullable() / num3;
					}
				}
				double? nullable2 = uInt16Manager.GetNullable5();
				if (nullable2.HasValue && nullable2.GetValueOrDefault() > 0.0)
				{
					nullable2 = uInt16Manager2.GetNullable5();
					if (nullable2.HasValue && nullable2.GetValueOrDefault() > 0.0)
					{
						num4 = ((Math.Abs(uInt16Manager2.GetNullable5().Value / uInt16Manager.GetNullable5().Value - 1.0) <= 0.01) ? 1 : 0);
						goto IL_02c5;
					}
				}
				num4 = 0;
				goto IL_02c5;
			}
			return ResolveDateTimeManager5DateTime(timestamp, "CounterIntervalOrReadSkewInvalid");
		}
		return ResolveDateTimeManager5DateTime(timestamp, "CounterPairUnavailable");
		IL_02c5:
		bool flag = (byte)num4 != 0;
		DateTimeManager5 dateTimeManager = new DateTimeManager5();
		dateTimeManager.SetDateTime(timestamp);
		dateTimeManager.SetSingle((float?)errorRecord.GetNullable());
		dateTimeManager.SetSingle2((float?)num2);
		dateTimeManager.SetDouble(@double);
		dateTimeManager.SetDouble2(num);
		dateTimeManager.SetText(uInt16Manager2.GetText());
		dateTimeManager.SetSingle3((float?)uInt16Manager2.GetNullable5());
		dateTimeManager.SetFlag(flag && num2.HasValue);
		dateTimeManager.SetSingle4(null);
		dateTimeManager.SetBoolean(null);
		dateTimeManager.SetText2("PawnIOReadOnlyAperf");
		dateTimeManager.SetText3(uInt16Manager2.GetNullable5().HasValue ? "HardwarePstateStatusNominal" : "Unavailable");
		dateTimeManager.SetTextString(num2.HasValue ? "AperfMperfPState0Nominal" : "Unavailable");
		dateTimeManager.SetText4("Unavailable");
		dateTimeManager.SetText5("AwaitingVerifiedWorkProgress");
		dateTimeManager.SetText6(num2.HasValue ? null : "ActiveFrequencyReferenceUnavailable");
		return dateTimeManager;
	}

	public void Dispose()
	{
		_cpuPerformanceStackService?.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private static DateTimeManager5 ResolveDateTimeManager5DateTime(DateTime timestamp, string text)
	{
		DateTimeManager5 dateTimeManager = new DateTimeManager5();
		dateTimeManager.SetDateTime(timestamp);
		dateTimeManager.SetText2("Unavailable");
		dateTimeManager.SetText4("Unavailable");
		dateTimeManager.SetText5("Unavailable");
		dateTimeManager.SetText6(text);
		return dateTimeManager;
	}

	private DateTimeManager5 CreateDateTimeManager5(NormalizedCoreIndexModel normalizedCoreIndexModel)
	{
		return ResolveDateTimeManager52(normalizedCoreIndexModel.LogicalProcessors.Select(ResolveDateTimeManager5));
	}
}
