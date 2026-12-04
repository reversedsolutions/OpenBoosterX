using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboPmLayoutService
{
	internal sealed class SubEntry
	{
		private readonly RyzenSmu _ryzenSmu;

		private readonly uint _uInt32;

		private readonly ulong _uInt64;

		private ExplicitMode _explicitMode;

		private readonly HashSet<ResolveSuccessMode> _hashSet = new HashSet<ResolveSuccessMode>();

		internal BoosterX.Modules.Common.Utils.Hardware.SystemManagerService.Entry? _entry;

		private byte[] __byte;

		private long _number;

		private ulong _uInt642;

		private int _number2;

		private bool _flag;

		private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

		private double? _nullable;

		private bool _flag2;

		private bool _flag3;

		private bool _flag4;

		private bool _flag5;

		private bool _flag6;

		private bool _flag7;

		private bool _flag8;

		private string _text;

		private int _number3;

		private long? _nullable2;

		private long? _nullable3;

		private ulong? _nullable4;

		private ulong? _nullable5;

		private double? _nullable6;

		private string _text2;

		internal SubEntry(RyzenSmu ryzenSmu, uint count, ulong count2)
		{
			_ryzenSmu = ryzenSmu;
			_uInt32 = count;
			_uInt64 = count2;
		}

		internal RyzenSmu GetRyzenSmu()
		{
			return _ryzenSmu;
		}

		internal uint GetUInt32()
		{
			return _uInt32;
		}

		internal ulong GetUInt64()
		{
			return _uInt64;
		}

		internal ExplicitMode GetExplicitMode()
		{
			return _explicitMode;
		}

		internal void SetExplicitMode(ExplicitMode explicitMode)
		{
			_explicitMode = explicitMode;
		}

		internal HashSet<ResolveSuccessMode> GetHashSet()
		{
			return _hashSet;
		}

		internal byte[] GetByte()
		{
			return __byte;
		}

		internal void SetByte(byte[] bytes)
		{
			__byte = bytes;
		}

		internal long GetNumber()
		{
			return _number;
		}

		internal void SetNumber(long value)
		{
			_number = value;
		}

		internal ulong GetUInt642()
		{
			return _uInt642;
		}

		internal void SetUInt64(ulong value)
		{
			_uInt642 = value;
		}

		internal int GetNumber2()
		{
			return _number2;
		}

		internal void SetNumberInt32(int value)
		{
			_number2 = value;
		}

		internal bool GetFlag()
		{
			return _flag;
		}

		internal void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		internal Stopwatch GetStopwatch()
		{
			return _stopwatch;
		}

		internal double? GetNullable()
		{
			return _nullable;
		}

		internal void SetNullable(double? value)
		{
			_nullable = value;
		}

		internal bool GetFlag2()
		{
			return _flag2;
		}

		internal void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		internal bool GetFlag3()
		{
			return _flag3;
		}

		internal void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		internal bool GetFlag4()
		{
			return _flag4;
		}

		internal void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}

		internal bool GetFlag5()
		{
			return _flag5;
		}

		internal void SetFlag4(bool enabled)
		{
			_flag5 = enabled;
		}

		internal bool GetFlag6()
		{
			return _flag6;
		}

		internal void SetFlag5(bool enabled)
		{
			_flag6 = enabled;
		}

		internal bool GetFlag7()
		{
			return _flag7;
		}

		internal void SetFlag6(bool enabled)
		{
			_flag7 = enabled;
		}

		internal bool GetFlag8()
		{
			return _flag8;
		}

		internal void SetFlag7(bool enabled)
		{
			_flag8 = enabled;
		}

		internal string GetText()
		{
			return _text;
		}

		internal void SetText(string value)
		{
			_text = value;
		}

		internal int GetNumber3()
		{
			return _number3;
		}

		internal void SetNumber2(int value)
		{
			_number3 = value;
		}

		internal long? GetNullable2()
		{
			return _nullable2;
		}

		internal void SetNullableInt64(long? value)
		{
			_nullable2 = value;
		}

		internal long? GetNullable3()
		{
			return _nullable3;
		}

		internal void SetNullable2(long? value)
		{
			_nullable3 = value;
		}

		internal ulong? GetNullable4()
		{
			return _nullable4;
		}

		internal void SetNullableUInt64(ulong? value)
		{
			_nullable4 = value;
		}

		internal ulong? GetNullable5()
		{
			return _nullable5;
		}

		internal void SetNullable3(ulong? value)
		{
			_nullable5 = value;
		}

		internal double? GetNullable6()
		{
			return _nullable6;
		}

		internal void SetNullableDouble(double? value)
		{
			_nullable6 = value;
		}

		internal string GetText2()
		{
			return _text2;
		}

		internal void SetTextString(string value)
		{
			_text2 = value;
		}

		internal void RunAction()
		{
			SetFlagBoolean(enabled: false);
			SetFlag2(enabled: false);
			SetFlag3(enabled: false);
			SetFlag4(enabled: false);
			SetFlag5(enabled: false);
			SetFlag6(enabled: false);
			SetFlag7(enabled: false);
			SetText(null);
			SetNumber2(0);
			SetNullableInt64(null);
			SetNullable2(null);
			SetNullableUInt64(null);
			SetNullable3(null);
			SetNullableDouble(null);
			SetTextString(null);
		}
	}

	private readonly ExceptionHandler _exceptionHandler;

	private readonly Func<string> _factory;

	internal AmdPboPmLayoutService(ExceptionHandler exceptionHandler = null, Func<string> selector = null)
	{
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		_factory = selector ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi);
	}

	internal async Task<SourceModel7> ResolveSourceModel7Async(CpuNameModel cpuNameModel, CancellationToken cancellationToken)
	{
		using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken))
		{
			return await ResolveSourceModel7AsyncCpuNameModel(cpuNameModel, cancellationToken, null, null);
		}
	}

	internal async Task<SourceModel7> ResolveSourceModel7AsyncCpuNameModel(CpuNameModel cpuNameModel, CancellationToken cancellationToken, string text2, string text3)
	{
		if (text2 == null)
		{
			text2 = Guid.NewGuid().ToString("N");
		}
		if (text3 == null)
		{
			text3 = _factory();
		}
		string text4 = MinimumModelManagerHelper.FormatText(cpuNameModel, AmdPboHardwareQualificationService.Validate());
		if (text4 != null)
		{
			throw new InvalidOperationException(text4);
		}
		RyzenSmu ryzenSmu = null;
		try
		{
			await Task.Delay(750, cancellationToken);
			ryzenSmu = new RyzenSmu();
			SourceModel7 sourceModel;
			ExceptionHandler exceptionHandler;
			string[] obj;
			object obj2;
			if (ryzenSmu.GetCodeName() == 16L && ryzenSmu.GetSmuVersion() == 72614912)
			{
				ryzenSmu.ResolvePmTable(out var version, out var tableBase);
				if (!MinimumModelManagerHelper.ValidateBoolean(enabled: true, version, 1704))
				{
					throw new NotSupportedException($"Raw PM table qualification does not support version 0x{version:X8}.");
				}
				_exceptionHandler.RunAction($"[AmdPboPmLayout] transaction={text2}; source=HardwareRuntime; phase=Resolve; pm_version=0x{version:X8}; table_size=0x{1704:X}; " + $"base=0x{tableBase:X16}; mode=DebugReadOnly; canonical_parser=ByteOffsets; historical_host_length=0x{2384:X}; " + "historical_trailing_semantics=UnqualifiedNotRead.");
				SubEntry subEntry = new SubEntry(ryzenSmu, version, tableBase);
				subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.ResolveSuccess);
				MinimumModelManager minimumModelManager;
				MinimumModelManager minimumModelManager2;
				MinimumModelManager minimumModelManager3;
				MinimumModelManager minimumModelManager4;
				try
				{
					(minimumModelManager, minimumModelManager2, minimumModelManager3, minimumModelManager4) = await ResolveValueTupleAsync(subEntry, text2, cancellationToken);
				}
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception ex2)
				{
					_exceptionHandler.RunActionString("[AmdPboPmLayout] transaction=" + text2 + "; source=HardwareRuntime; phase=Telemetry; telemetry blocked; states=" + string.Join(",", subEntry.GetHashSet()) + "; " + $"refresh_mode={subEntry.GetExplicitMode()}; command_attempted=false; reboot_required=false; reason={ex2.Message}", null);
					return ResolveSourceModel7(version, tableBase, text2, text3, subEntry, ex2.Message);
				}
				sourceModel = MinimumModelManagerHelper.ResolveSourceModel7UInt32(version, minimumModelManager, minimumModelManager2, minimumModelManager3, minimumModelManager4, subEntry.GetExplicitMode(), subEntry.GetHashSet(), text2, "HardwareRuntime", text3, tableBase);
				exceptionHandler = _exceptionHandler;
				obj = new string[27]
				{
					$"[AmdPboPmDiagnostic] transaction={text2}; phase=Result; ppt_dynamics={sourceModel.GetObservedExpectedDynamicsMode()}; tdc_dynamics={sourceModel.GetObservedExpectedDynamicsMode2()}; edc_observed={sourceModel.GetObservedExpectedDynamicsMode3()}; ",
					$"telemetry_mode={sourceModel.GetExplicitLiveMode()}; live_validated={sourceModel.GetFlag()}; workload_valid={sourceModel.GetFlag2()}; refresh_responsive={sourceModel.GetFlag3()}; ",
					$"ppt_dynamics_observed={sourceModel.GetFlag4()}; tdc_dynamics_observed={sourceModel.GetFlag5()}; expected_dynamics_observed={sourceModel.GetFlag6()}; ",
					"dynamics_source=ControlledRefreshSnapshot; ppt_stage_values=Idle:",
					FormatTextSingle(sourceModel.GetMinimumModelManager()?.GetNullable2()),
					",SingleCore:",
					FormatTextSingle(sourceModel.GetMinimumModelManager2()?.GetNullable2()),
					",AllCore:",
					FormatTextSingle(sourceModel.GetMinimumModelManager3()?.GetNullable2()),
					",Recovery:",
					FormatTextSingle(sourceModel.GetMinimumModelManager5()?.GetNullable2()),
					"; tdc_stage_values=Idle:",
					FormatTextSingle(sourceModel.GetMinimumModelManager()?.GetNullable4()),
					",SingleCore:",
					FormatTextSingle(sourceModel.GetMinimumModelManager2()?.GetNullable4()),
					",AllCore:",
					FormatTextSingle(sourceModel.GetMinimumModelManager3()?.GetNullable4()),
					",Recovery:",
					FormatTextSingle(sourceModel.GetMinimumModelManager5()?.GetNullable4()),
					"; ",
					$"workload_quality={sourceModel.States.Contains(BoosterX.UI.ResolveSuccessMode.WorkloadQualityValid)}; ",
					string.Format("refresh_mode={0}; states={1}; ", sourceModel.GetExplicitMode(), string.Join(",", sourceModel.States)),
					"first_refresh_recovery=",
					null,
					null,
					null,
					null
				};
				MinimumModelManager minimumModelManager5 = sourceModel.GetMinimumModelManager();
				if (minimumModelManager5 != null)
				{
					obj2 = minimumModelManager5.GetText3();
					if (obj2 != null)
					{
						goto IL_0648;
					}
				}
				obj2 = "-";
				goto IL_0648;
			}
			throw new InvalidOperationException("The runtime RyzenSMU target changed after preflight.");
			IL_0648:
			obj[23] = (string)obj2;
			obj[24] = "; ";
			obj[25] = $"first_refresh_rejected={sourceModel.GetMinimumModelManager()?.GetFlag6()}; first_refresh_retry_succeeded={sourceModel.GetMinimumModelManager()?.GetFlag8()}; ";
			obj[26] = "evidence=ReadOnlyDynamicsOnly; hardware_qualified=false; production_promoted=false; pbo_writes=0; co_writes=0.";
			exceptionHandler.RunAction(string.Concat(obj));
			return sourceModel;
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	private async Task<(MinimumModelManager, MinimumModelManager, MinimumModelManager, MinimumModelManager)> ResolveValueTupleAsync(SubEntry subEntry, string text, CancellationToken cancellationToken)
	{
		MinimumModelManager item = await ResolveMinimumModelManagerAsync("Idle", (AmdPboPmLayoutOption)0, null, 0, null, null, subEntry, text, cancellationToken);
		NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = BoosterX.Core.AmdTopologyHelper.GetNormalizedCoreIndexModelManager();
		CancellationTokenSourceManager2 _value = AmdPboControlQualificationHelper.ResolveCancellationTokenSourceManager2NormalizedCoreIndexModelManager(normalizedCoreIndexModelManager, cancellationToken);
		MinimumModelManager item2;
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			_exceptionHandler.RunAction($"[AmdPboPmDiagnostic] transaction={text}; phase=SingleCoreWorkload; workers={_value.CalculateValue()}; target={_value.GetText()}; " + "scheduler=DedicatedThreadAffinity; pbo_writes=0; co_writes=0.");
			item2 = await ResolveMinimumModelManagerAsync("SingleCore", (AmdPboPmLayoutOption)2, utcNow, _value.CalculateValue(), _value.GetText(), () => !_value.CreateBoolean(), subEntry, text, cancellationToken);
		}
		finally
		{
			if (_value != null)
			{
				((IDisposable)_value).Dispose();
			}
		}
		CancellationTokenSourceManager2 _value2 = AmdPboControlQualificationHelper.ResolveCancellationTokenSourceManager2(cancellationToken, 0);
		MinimumModelManager item3;
		try
		{
			DateTime utcNow2 = DateTime.UtcNow;
			_exceptionHandler.RunAction($"[AmdPboTelemetryQualification] transaction={text}; phase=Workload; workers={_value2.CalculateValue()}; " + "scheduler=DedicatedThread; processor_headroom=2; target_load=80-95; pbo_writes=0.");
			item3 = await ResolveMinimumModelManagerAsync("AllCore", (AmdPboPmLayoutOption)1, utcNow2, _value2.CalculateValue(), _value2.GetText(), () => !_value2.CreateBoolean(), subEntry, text, cancellationToken);
		}
		finally
		{
			if (_value2 != null)
			{
				((IDisposable)_value2).Dispose();
			}
		}
		return (item, item2, item3, await ResolveMinimumModelManagerAsync("Recovery", (AmdPboPmLayoutOption)0, null, 0, null, null, subEntry, text, cancellationToken));
	}

	private async Task<MinimumModelManager> ResolveMinimumModelManagerAsync(string value, AmdPboPmLayoutOption amdPboPmLayoutOption, DateTime? timestamp, int count3, string text4, Func<bool> selector, SubEntry subEntry, string text7, CancellationToken cancellationToken)
	{
		DateTime utcNow = DateTime.UtcNow;
		Stopwatch stopwatch = Stopwatch.StartNew();
		subEntry.RunAction();
		AmdPboPmLayoutOptionManager _value = new AmdPboPmLayoutOptionManager(amdPboPmLayoutOption);
		DoubleHandler doubleHandler = await AmdPboControlQualificationHelper.ResolveDoubleHandlerAsync(() => ResolveDateTimeManager6SubEntry(subEntry, flag: false), MinimumModelManagerHelper._duration3, MinimumModelManagerHelper._duration, TimeSpan.Zero, cancellationToken, (DateTimeManager6 dateTimeManage21, double amount21P1) => _value.IsValidSingle(dateTimeManage21.GetNullable10(), amount21P1));
		DoubleHandler doubleHandler2 = doubleHandler;
		IReadOnlyList<DateTimeManager6> items = Array.Empty<DateTimeManager6>();
		DateTime? nullable = null;
		DateTimeManager6 dateTimeManager = null;
		bool hasValue = timestamp.HasValue;
		bool? nullableBoolean = null;
		bool? nullable2 = null;
		bool flag = selector?.Invoke() ?? (!hasValue);
		if (_value.Validate())
		{
			nullableBoolean = (hasValue ? new bool?(flag) : null);
			if (MinimumModelManagerHelper.Validate(enabled: true, hasValue, flag))
			{
				nullable = DateTime.UtcNow;
				dateTimeManager = ResolveDateTimeManager6(subEntry, text7, value, cancellationToken);
				DoubleHandler doubleHandler3 = await AmdPboControlQualificationHelper.ResolveDoubleHandlerAsync(() => ResolveDateTimeManager6SubEntry(subEntry, flag: false), MinimumModelManagerHelper._duration2, MinimumModelManagerHelper._duration, TimeSpan.Zero, cancellationToken, delegate(DateTimeManager6 dateTimeManage23, double amount23P1)
				{
					_value.IsValidSingle(dateTimeManage23.GetNullable10(), stopwatch.Elapsed.TotalMilliseconds);
					return false;
				});
				nullable2 = (hasValue ? new bool?(selector?.Invoke() ?? false) : null);
				items = doubleHandler3.GetReadOnlyList();
				doubleHandler2 = new DoubleHandler(doubleHandler.GetReadOnlyList().Concat(doubleHandler3.GetReadOnlyList()).ToArray(), doubleHandler.GetReadOnlyList2().Concat(doubleHandler3.GetReadOnlyList2()).ToArray(), stopwatch.Elapsed.TotalMilliseconds, doubleHandler.GetReadOnlyList().Count + doubleHandler3.GetNumber());
			}
			else
			{
				subEntry.SetTextString("WorkloadStoppedBeforeRefresh");
			}
		}
		else
		{
			subEntry.SetTextString("NotAttemptedConditionTimeout");
		}
		stopwatch.Stop();
		MinimumModelManager minimumModelManager = MinimumModelManagerHelper.ResolveMinimumModelManager(value, doubleHandler2.GetReadOnlyList(), doubleHandler2, subEntry.GetFlag2(), subEntry.GetFlag3(), subEntry.GetFlag4(), dateTimeManager, items);
		minimumModelManager.SetFlag8(enabled: true);
		minimumModelManager.SetFlag9(_value.Validate());
		minimumModelManager.SetFlag10(_value.Validate());
		minimumModelManager.SetText3(_value.Validate() ? "Satisfied" : "Timeout");
		minimumModelManager.SetNumber6(_value.GetNumber2());
		minimumModelManager.SetNumber7(_value.GetNumber3());
		minimumModelManager.SetDateTime(utcNow);
		minimumModelManager.SetNullableDateTime(timestamp);
		minimumModelManager.SetNullable3(_value.GetNullable().HasValue ? new DateTime?(utcNow.AddMilliseconds(_value.GetNullable().Value)) : null);
		minimumModelManager.SetNullable4(_value.GetNullable3().HasValue ? new DateTime?(utcNow.AddMilliseconds(_value.GetNullable3().Value)) : null);
		minimumModelManager.SetNullable5(nullable);
		minimumModelManager.SetNullableDouble(_value.GetNullable3());
		minimumModelManager.SetNullable6((!_value.GetNullable3().HasValue || !_value.GetNullable2().HasValue) ? null : new double?(_value.GetNullable3().Value - _value.GetNullable2().Value));
		minimumModelManager.SetNullable7((!nullable.HasValue || !minimumModelManager.GetNullable21().HasValue) ? null : new double?((nullable.Value - minimumModelManager.GetNullable21().Value).TotalMilliseconds));
		minimumModelManager.SetNullable8(subEntry.GetNullable6());
		minimumModelManager.SetText4(subEntry.GetText2() ?? "NotAttempted");
		minimumModelManager.SetNullable(subEntry.GetNullable2());
		minimumModelManager.SetNullableInt64(subEntry.GetNullable3());
		minimumModelManager.SetNullableUInt64(subEntry.GetNullable4());
		minimumModelManager.SetNullable2(subEntry.GetNullable5());
		minimumModelManager.SetFlag4(subEntry.GetFlag5());
		minimumModelManager.SetFlag5(subEntry.GetFlag6());
		minimumModelManager.SetFlag6(subEntry.GetFlag7());
		minimumModelManager.SetFlag7(subEntry.GetFlag8());
		minimumModelManager.SetText2(subEntry.GetText());
		minimumModelManager.SetNumber5(subEntry.GetNumber3());
		minimumModelManager.SetNumber8(_value.GetNumber4());
		minimumModelManager.SetNumber9(_value.GetNumber5());
		minimumModelManager.SetNumber10(_value.GetNumber6());
		minimumModelManager.SetNumber11(_value.GetNumber7());
		minimumModelManager.SetNullableBoolean(nullableBoolean);
		minimumModelManager.SetNullable9(nullable2);
		minimumModelManager.SetNumber12(count3);
		minimumModelManager.SetText5(text4);
		subEntry.SetUInt64(minimumModelManager.GetUInt642());
		ApplyMinimumModelManager(minimumModelManager, text7, subEntry.GetExplicitMode());
		return minimumModelManager;
	}

	private DateTimeManager6 ResolveDateTimeManager6(SubEntry subEntry, string text, string text2, CancellationToken cancellationToken)
	{
		DateTimeManager6 dateTimeManager = ResolveDateTimeManager6SubEntry(subEntry, flag: false);
		subEntry.SetNullableInt64(dateTimeManager.GetNumber());
		subEntry.SetNullableUInt64(dateTimeManager.GetFlag() ? new ulong?(dateTimeManager.GetUInt64()) : null);
		if (!MinimumModelManagerHelper.IsValidUInt64(subEntry.GetUInt642(), dateTimeManager.GetFlag(), dateTimeManager.GetUInt64()))
		{
			subEntry.SetExplicitMode(ExplicitMode.ExternalOrFirmware);
			subEntry.SetNullableDouble(0.0);
			subEntry.SetTextString("SkippedFreshSnapshot");
			subEntry.SetNullable3(dateTimeManager.GetFlag() ? new ulong?(dateTimeManager.GetUInt64()) : null);
			return dateTimeManager;
		}
		subEntry.SetFlagBoolean(enabled: true);
		bool flag = !subEntry.GetFlag();
		subEntry.SetFlag(enabled: true);
		subEntry.SetFlag4(flag);
		SubEntry subEntry2 = subEntry;
		int number = subEntry2.GetNumber2();
		subEntry2.SetNumberInt32(number + 1);
		SubEntry subEntry3 = subEntry;
		number = subEntry3.GetNumber3();
		subEntry3.SetNumber2(number + 1);
		double totalMilliseconds = subEntry.GetStopwatch().Elapsed.TotalMilliseconds;
		double? value = (subEntry.GetNullable().HasValue ? new double?(totalMilliseconds - subEntry.GetNullable().Value) : null);
		subEntry.SetNullable(totalMilliseconds);
		Stopwatch stopwatch = Stopwatch.StartNew();
		RyzenSmuPmTableUpdateResult ryzenSmuPmTableUpdateResult;
		try
		{
			ryzenSmuPmTableUpdateResult = subEntry.GetRyzenSmu().TryUpdatePmTable();
			stopwatch.Stop();
			subEntry.SetNullableDouble(stopwatch.Elapsed.TotalMilliseconds);
			subEntry.SetTextString(ryzenSmuPmTableUpdateResult.Status.ToString());
		}
		catch (Exception ex)
		{
			stopwatch.Stop();
			subEntry.SetNullableDouble(stopwatch.Elapsed.TotalMilliseconds);
			subEntry.SetTextString("Exception");
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.UpdateFailure);
			_exceptionHandler.RunActionString($"[AmdPboPmLayout] transaction={text}; source=HardwareRuntime; phase=Refresh; stage={text2}; attempt={subEntry.GetNumber2()}; " + $"since_previous_ms={FormatTextDouble(value)}; status=Exception; hresult=0x{ex.HResult:X8}; win32_error=unknown; " + $"hash_before=0x{dateTimeManager.GetUInt64():X16}; hash_after=unavailable; ppt_observed_before={FormatTextSingle(dateTimeManager.GetNullable2())}; tdc_observed_before={FormatTextSingle(dateTimeManager.GetNullable4())}; " + "edc_observed_before=" + FormatTextSingle(dateTimeManager.GetNullable6()) + "; package_power_before=" + FormatTextSingle(dateTimeManager.GetNullable9()) + "; cpu_load=" + FormatTextSingle(dateTimeManager.GetNullable10()) + "; strategy=StageRefreshIfStale; pbo_writes=0.", null);
			return dateTimeManager;
		}
		DateTimeManager6 dateTimeManager2 = ResolveDateTimeManager6SubEntry(subEntry, ryzenSmuPmTableUpdateResult.Status == RyzenSmuPmTableUpdateStatus.Success);
		AddEntry(subEntry, dateTimeManager, dateTimeManager2, ryzenSmuPmTableUpdateResult.Status);
		if (!subEntry.GetFlag3() && subEntry.GetFlag4())
		{
			subEntry.SetExplicitMode(ExplicitMode.ExternalOrFirmware);
		}
		RyzenSmuPmTableUpdateResult _value;
		BoosterX.Core.StatusModel statusModel;
		ExceptionHandler exceptionHandler;
		string[] obj;
		object arg;
		object arg2;
		object obj2;
		ExceptionHandler exceptionHandler2;
		string[] obj3;
		object obj4;
		if (flag && ryzenSmuPmTableUpdateResult.Status == RyzenSmuPmTableUpdateStatus.LikelyRejectedPrerequisite && !subEntry.GetFlag3() && !subEntry.GetFlag4() && dateTimeManager.GetFlag() && dateTimeManager2.GetFlag())
		{
			subEntry.SetFlag5(enabled: true);
			_value = null;
			statusModel = StatusModelHelper.ResolveStatusModel(enabled: true, SuccessMode.RejectedPrerequisite, dateTimeManager.GetUInt64(), dateTimeManager2.GetUInt64(), subEntry.GetUInt32(), subEntry.GetUInt64(), delegate
			{
				subEntry.GetRyzenSmu().ResolvePmTable(out var version, out var tableBase);
				return (version, tableBase);
			}, delegate
			{
				DateTimeManager6 dateTimeManager3 = ResolveDateTimeManager6SubEntry(subEntry, flag: false);
				return (!dateTimeManager3.GetFlag()) ? null : new ulong?(dateTimeManager3.GetUInt64());
			}, () => !AmdOperationHelper.Validate(), () => cancellationToken.IsCancellationRequested, delegate
			{
				SubEntry subEntry4 = subEntry;
				int number2 = subEntry4.GetNumber2();
				subEntry4.SetNumberInt32(number2 + 1);
				SubEntry subEntry5 = subEntry;
				number2 = subEntry5.GetNumber3();
				subEntry5.SetNumber2(number2 + 1);
				_value = subEntry.GetRyzenSmu().TryUpdatePmTable();
				return ResolveSuccessMode(_value.Status);
			});
			subEntry.SetText(statusModel.Status.ToString());
			if (statusModel.Validate())
			{
				subEntry.SetFlag6(enabled: true);
				if (statusModel.GetException() != null)
				{
					subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.UpdateFailure);
				}
				else
				{
					ryzenSmuPmTableUpdateResult = _value;
					dateTimeManager2 = ResolveDateTimeManager6SubEntry(subEntry, ryzenSmuPmTableUpdateResult.Status == RyzenSmuPmTableUpdateStatus.Success);
					AddEntry(subEntry, dateTimeManager, dateTimeManager2, ryzenSmuPmTableUpdateResult.Status);
					if (subEntry.GetFlag3() && subEntry.GetFlag4())
					{
						subEntry.SetFlag7(enabled: true);
						subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.FirstRefreshRecovered);
					}
					if (!subEntry.GetFlag3() && subEntry.GetFlag4())
					{
						subEntry.SetExplicitMode(ExplicitMode.ExternalOrFirmware);
					}
				}
				exceptionHandler = _exceptionHandler;
				obj = new string[8]
				{
					$"[AmdPboPmLayout] transaction={text}; source=HardwareRuntime; phase=FirstRefreshRecovery; stage={text2}; attempts={subEntry.GetNumber3()}; ",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				arg = statusModel.Status;
				arg2 = statusModel.GetSuccessMode();
				Exception exception = statusModel.GetException();
				if (exception != null)
				{
					obj2 = exception.GetType().Name;
					if (obj2 != null)
					{
						goto IL_0635;
					}
				}
				obj2 = "-";
				goto IL_0635;
			}
			exceptionHandler2 = _exceptionHandler;
			obj3 = new string[9]
			{
				$"[AmdPboPmLayout] transaction={text}; source=HardwareRuntime; phase=FirstRefreshRecovery; stage={text2}; attempts={subEntry.GetNumber3()}; ",
				$"first_attempt=LikelyRejectedPrerequisite; recovery={statusModel.Status}; retry_attempted=false; ",
				$"re_resolved_version=0x{statusModel.GetUInt32():X8}; re_resolved_base=0x{statusModel.GetUInt64():X16}; ",
				"re_resolve_error=",
				null,
				null,
				null,
				null,
				null
			};
			Exception exception2 = statusModel.GetException2();
			if (exception2 != null)
			{
				obj4 = exception2.GetType().Name;
				if (obj4 != null)
				{
					goto IL_07d3;
				}
			}
			obj4 = "-";
			goto IL_07d3;
		}
		goto IL_0869;
		IL_066c:
		object obj5;
		obj[2] = $"retry_status={obj5}; retry_hresult=0x{_value?.HResult ?? 0:X8}; ";
		obj[3] = $"re_resolved_version=0x{statusModel.GetUInt32():X8}; re_resolved_base=0x{statusModel.GetUInt64():X16}; ";
		obj[4] = "pre_retry_hash=";
		obj[5] = (statusModel.GetNullable().HasValue ? $"0x{statusModel.GetNullable().Value:X16}" : "-");
		obj[6] = "; ";
		obj[7] = $"hash_before=0x{dateTimeManager.GetUInt64():X16}; hash_after=0x{dateTimeManager2.GetUInt64():X16}; snapshot_changed={subEntry.GetFlag4()}; reboot_required=false; pbo_writes=0.";
		exceptionHandler.RunAction(string.Concat(obj));
		goto IL_0869;
		IL_0635:
		obj[1] = $"first_attempt=LikelyRejectedPrerequisite; recovery={arg}; retry_outcome={arg2}; retry_error={obj2}; ";
		RyzenSmuPmTableUpdateResult ryzenSmuPmTableUpdateResult2 = _value;
		if (ryzenSmuPmTableUpdateResult2 != null)
		{
			obj5 = ryzenSmuPmTableUpdateResult2.Status.ToString();
			if (obj5 != null)
			{
				goto IL_066c;
			}
		}
		obj5 = "-";
		goto IL_066c;
		IL_08f6:
		object array;
		object obj6;
		((object[])array)[2] = $"win32_error={obj6}; native_result=unavailable; hash_before=0x{dateTimeManager.GetUInt64():X16}; hash_after=0x{dateTimeManager2.GetUInt64():X16}; ";
		((object[])array)[3] = "ppt_observed_before=";
		((object[])array)[4] = FormatTextSingle(dateTimeManager.GetNullable2());
		((object[])array)[5] = "; ppt_observed_after=";
		((object[])array)[6] = FormatTextSingle(dateTimeManager2.GetNullable2());
		((object[])array)[7] = "; tdc_observed_before=";
		((object[])array)[8] = FormatTextSingle(dateTimeManager.GetNullable4());
		((object[])array)[9] = "; tdc_observed_after=";
		((object[])array)[10] = FormatTextSingle(dateTimeManager2.GetNullable4());
		((object[])array)[11] = "; edc_observed_before=";
		((object[])array)[12] = FormatTextSingle(dateTimeManager.GetNullable6());
		((object[])array)[13] = "; edc_observed_after=";
		((object[])array)[14] = FormatTextSingle(dateTimeManager2.GetNullable6());
		((object[])array)[15] = "; package_power_before=";
		((object[])array)[16] = FormatTextSingle(dateTimeManager.GetNullable9());
		((object[])array)[17] = "; package_power_after=";
		((object[])array)[18] = FormatTextSingle(dateTimeManager2.GetNullable9());
		((object[])array)[19] = "; cpu_load=";
		((object[])array)[20] = FormatTextSingle(dateTimeManager.GetNullable10());
		((object[])array)[21] = "; ";
		((object[])array)[22] = $"snapshot_changed={subEntry.GetFlag4()}; external_change_after_rejection={ryzenSmuPmTableUpdateResult.Status != 0 && subEntry.GetFlag4()}; ";
		((object[])array)[23] = string.Format("first_controlled_refresh={0}; first_refresh_recovery={1}; refresh_attempts={2}; strategy=StageRefreshIfStale; pbo_writes=0.", flag, subEntry.GetText() ?? "-", subEntry.GetNumber3());
		object exceptionHandler3;
		((ExceptionHandler)exceptionHandler3).RunAction(string.Concat((string[])array));
		return dateTimeManager2;
		IL_07d3:
		obj3[4] = (string)obj4;
		obj3[5] = "; canonical_read_error=";
		Exception exception3 = statusModel.GetException3();
		object obj7;
		if (exception3 != null)
		{
			obj7 = exception3.GetType().Name;
			if (obj7 != null)
			{
				goto IL_07fe;
			}
		}
		obj7 = "-";
		goto IL_07fe;
		IL_0869:
		exceptionHandler3 = _exceptionHandler;
		array = new string[24];
		((object[])array)[0] = $"[AmdPboPmLayout] transaction={text}; source=HardwareRuntime; phase=Refresh; stage={text2}; attempt={subEntry.GetNumber2()}; ";
		((object[])array)[1] = $"since_previous_ms={FormatTextDouble(value)}; status={ryzenSmuPmTableUpdateResult.Status}; hresult=0x{ryzenSmuPmTableUpdateResult.HResult:X8}; ";
		int? win32Error = ryzenSmuPmTableUpdateResult.Win32Error;
		if (win32Error.HasValue)
		{
			obj6 = win32Error.GetValueOrDefault().ToString();
			if (obj6 != null)
			{
				goto IL_08f6;
			}
		}
		obj6 = "unknown";
		goto IL_08f6;
		IL_07fe:
		obj3[6] = (string)obj7;
		obj3[7] = "; ";
		obj3[8] = string.Format("pre_retry_hash={0}; snapshot_changed={1}; pbo_writes=0.", statusModel.GetNullable().HasValue ? $"0x{statusModel.GetNullable().Value:X16}" : "-", subEntry.GetFlag4());
		exceptionHandler2.RunAction(string.Concat(obj3));
		goto IL_0869;
	}

	private static void AddEntry(SubEntry subEntry, DateTimeManager6 dateTimeManager6, DateTimeManager6 dateTimeManager62, RyzenSmuPmTableUpdateStatus input3)
	{
		subEntry.SetFlag2(input3 == RyzenSmuPmTableUpdateStatus.Success);
		subEntry.SetFlag3(dateTimeManager6.GetFlag() && dateTimeManager62.GetFlag() && dateTimeManager6.GetUInt64() != dateTimeManager62.GetUInt64());
		subEntry.SetNullable3(dateTimeManager62.GetFlag() ? new ulong?(dateTimeManager62.GetUInt64()) : null);
		if (subEntry.GetFlag3() && subEntry.GetFlag4())
		{
			subEntry.SetNullable2(dateTimeManager62.GetNumber());
		}
		if (subEntry.GetFlag3())
		{
			subEntry.SetExplicitMode(ExplicitMode.StageRefreshIfStale);
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.UpdateSuccess);
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.SnapshotRefreshSuccessful);
		}
		else if (input3 == RyzenSmuPmTableUpdateStatus.LikelyRejectedPrerequisite)
		{
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.UpdateRejectedPrerequisite);
		}
		else
		{
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.UpdateFailure);
		}
	}

	private static SuccessMode ResolveSuccessMode(RyzenSmuPmTableUpdateStatus input)
	{
		return input switch
		{
			RyzenSmuPmTableUpdateStatus.LikelyRejectedPrerequisite => SuccessMode.RejectedPrerequisite, 
			RyzenSmuPmTableUpdateStatus.Success => SuccessMode.Success, 
			_ => SuccessMode.Failed, 
		};
	}

	private DateTimeManager6 ResolveDateTimeManager6SubEntry(SubEntry subEntry, bool flag)
	{
		long[] int64Array;
		try
		{
			int64Array = subEntry.GetRyzenSmu().ReadPmTable(213);
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.ReadSuccess);
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.SnapshotReadable);
		}
		catch
		{
			subEntry.GetHashSet().Add(BoosterX.UI.ResolveSuccessMode.ReadFailure);
			throw;
		}
		bool flag2;
		ValuesModel3 valuesModel;
		int[] array = ((flag2 = MinimumModelManagerHelper.TryGetValueInt64(int64Array, out valuesModel)) ? MinimumModelManagerHelper.ResolveInt32(subEntry.GetByte(), valuesModel.GetByte()) : Array.Empty<int>());
		if (flag2)
		{
			subEntry.SetByte(valuesModel.GetByte());
			subEntry.SetNumber(MinimumModelManagerHelper.CalculateValueInt64(subEntry.GetNumber(), flag, array.Length));
		}
		DateTimeManager6 dateTimeManager = ResolveDateTimeManager62(subEntry);
		DateTimeManager6 dateTimeManager2 = new DateTimeManager6();
		dateTimeManager2.SetNumber(subEntry.GetNumber());
		dateTimeManager2.SetDateTime(DateTime.UtcNow);
		dateTimeManager2.SetSingle(valuesModel?.ResolveSingle(PptLimitMode.PptLimit));
		dateTimeManager2.SetSingle2(valuesModel?.ResolveSingle(PptLimitMode.PptObserved));
		dateTimeManager2.SetSingle3(valuesModel?.ResolveSingle(PptLimitMode.TdcLimit));
		dateTimeManager2.SetSingle4(valuesModel?.ResolveSingle(PptLimitMode.TdcObserved));
		dateTimeManager2.SetSingle5(valuesModel?.ResolveSingle(PptLimitMode.EdcLimit));
		dateTimeManager2.SetSingle6(valuesModel?.ResolveSingle(PptLimitMode.EdcObserved));
		dateTimeManager2.SetSingle7(valuesModel?.ResolveSingle(PptLimitMode.ThermalLimit));
		dateTimeManager2.SetSingle8(valuesModel?.ResolveSingle(PptLimitMode.Tctl));
		dateTimeManager2.SetSingle9(valuesModel?.ResolveSingle(PptLimitMode.PackagePower));
		dateTimeManager2.SetSingle10(dateTimeManager.GetNullable10());
		dateTimeManager2.SetSingle11(valuesModel?.ResolveSingle(PptLimitMode.Tctl));
		dateTimeManager2.SetSingle12(dateTimeManager.GetNullable12());
		dateTimeManager2.SetFlag(flag2);
		dateTimeManager2.SetNumberUInt64(flag2 ? MinimumModelManagerHelper.CalculateValue2(int64Array) : 0uL);
		dateTimeManager2.SetText(valuesModel?.GetText());
		dateTimeManager2.SetInt32(array);
		return dateTimeManager2;
	}

	private static DateTimeManager6 ResolveDateTimeManager62(SubEntry subEntry)
	{
		double? num = BoosterX.Modules.Common.Utils.Hardware.SystemManagerService.ResolveDouble(ref subEntry._entry);
		DateTimeManager6 dateTimeManager = new DateTimeManager6();
		dateTimeManager.SetSingle10(num.HasValue ? new float?((float)num.Value) : null);
		return dateTimeManager;
	}

	private void ApplyMinimumModelManager(MinimumModelManager minimumModelManager, string text, ExplicitMode explicitMode)
	{
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] array = new string[78];
		array[0] = string.Format("[AmdPboPmDiagnostic] transaction={0}; stage={1}; stage_entered_at={2:O}; workload_workers={3}; workload_target={4}; ", text, minimumModelManager.GetText(), minimumModelManager.GetDateTime(), minimumModelManager.GetNumber12(), minimumModelManager.GetText6() ?? "-");
		array[1] = "workload_started_at=";
		array[2] = FormatTextDateTime(minimumModelManager.GetNullable19());
		array[3] = "; condition_first_reached_at=";
		array[4] = FormatTextDateTime(minimumModelManager.GetNullable20());
		array[5] = "; stable_state_at=";
		array[6] = FormatTextDateTime(minimumModelManager.GetNullable21());
		array[7] = "; ";
		array[8] = $"condition_latched={minimumModelManager.GetFlag11()}; condition_latency_ms={FormatTextDouble(minimumModelManager.GetNullable23())}; settle_ms={FormatTextDouble(minimumModelManager.GetNullable24())}; refresh_at={FormatTextDateTime(minimumModelManager.GetNullable22())}; ";
		array[9] = "threshold=";
		array[10] = ((minimumModelManager.GetText() == "AllCore") ? $">={80f:F0}" : ((minimumModelManager.GetText() == "SingleCore") ? $">={3f:F0}" : $"<={25f:F0}"));
		array[11] = "; ";
		array[12] = $"consecutive_required={3}; consecutive_at_latch={minimumModelManager.GetNumber8()}; consecutive_max_observed={minimumModelManager.GetNumber6()}; samples_in_target={minimumModelManager.GetNumber7()}; ";
		array[13] = $"pre_latch_samples={minimumModelManager.GetNumber9()}; post_latch_samples={minimumModelManager.GetNumber10()}; post_latch_outliers={minimumModelManager.GetNumber11()}; ";
		array[14] = $"condition_satisfied={minimumModelManager.GetFlag10()}; stage_condition={minimumModelManager.GetText4()}; timeout_ms={MinimumModelManagerHelper._duration3.TotalMilliseconds:F0}; ";
		array[15] = $"refresh_mode={explicitMode}; update_result={minimumModelManager.GetText5()}; refresh_after_latch_ms={FormatTextDouble(minimumModelManager.GetNullable25())}; refresh_latency_ms={FormatTextDouble(minimumModelManager.GetNullable26())}; ";
		array[16] = "workload_active_at_refresh=";
		bool? nullable = minimumModelManager.GetNullable27();
		object obj;
		if (nullable.HasValue)
		{
			obj = nullable.GetValueOrDefault().ToString();
			if (obj != null)
			{
				goto IL_028b;
			}
		}
		obj = "n/a";
		goto IL_028b;
		IL_0423:
		object obj2;
		array[43] = (string)obj2;
		array[44] = "; pre_refresh_generation_hash=";
		array[45] = FormatTextUInt64(minimumModelManager.GetNullable17());
		array[46] = "; refreshed_generation_hash=";
		array[47] = FormatTextUInt64(minimumModelManager.GetNullable18());
		array[48] = "; edc_limit_0xF4=";
		array[49] = FormatText(minimumModelManager.GetMinimumModel35());
		array[50] = "; edc_observed_0xF8=";
		array[51] = FormatText(minimumModelManager.GetMinimumModel36());
		array[52] = "; thermal_limit_0x28=";
		array[53] = FormatText(minimumModelManager.GetMinimumModel37());
		array[54] = "; tctl_0x2C=";
		array[55] = FormatText(minimumModelManager.GetMinimumModel38());
		array[56] = "; package_power_0x50=";
		array[57] = FormatText(minimumModelManager.GetMinimumModel39());
		array[58] = "; ";
		array[59] = string.Format("snapshot_hash=0x{0:X16}; sha256={1}; ", minimumModelManager.GetUInt642(), minimumModelManager.GetText2() ?? "-");
		array[60] = $"expected_samples={minimumModelManager.GetNumber4()}; actual_samples={minimumModelManager.GetNumber()}; duration_ms={minimumModelManager.GetAmount():F0}; ";
		array[61] = "min_interval_ms=";
		array[62] = FormatTextDouble(minimumModelManager.GetNullable12());
		array[63] = "; max_interval_ms=";
		array[64] = FormatTextDouble(minimumModelManager.GetNullable13());
		array[65] = "; ";
		array[66] = $"largest_gap_ms={FormatTextDouble(minimumModelManager.GetNullable14())}; sampling_quality={MinimumModelManagerHelper.IsValidMinimumModelManager(minimumModelManager)}; ";
		array[67] = "workload_quality=";
		array[68] = ((minimumModelManager.GetText() == "AllCore") ? MinimumModelManagerHelper.IsValidMinimumModelManager2(minimumModelManager).ToString() : "n/a");
		array[69] = "; ";
		array[70] = $"valid_tables={minimumModelManager.GetNumber2()}; hash_changes={minimumModelManager.GetNumber3()}; refresh_attempted={minimumModelManager.GetFlag2()}; ";
		array[71] = $"refresh_succeeded={minimumModelManager.GetFlag3()}; refresh_changed={minimumModelManager.GetFlag4()}; ";
		array[72] = $"first_controlled_refresh={minimumModelManager.GetFlag5()}; first_refresh_rejected={minimumModelManager.GetFlag6()}; ";
		array[73] = $"first_refresh_retry_attempted={minimumModelManager.GetFlag7()}; first_refresh_retry_succeeded={minimumModelManager.GetFlag8()}; ";
		array[74] = string.Format("first_refresh_recovery={0}; refresh_attempt_count={1}; ", minimumModelManager.GetText3() ?? "-", minimumModelManager.GetNumber5());
		array[75] = "changed_byte_offsets=";
		array[76] = string.Join(",", minimumModelManager.GetReadOnlyList().Take(8).Select((int value14) => $"0x{value14:X}"));
		array[77] = ".";
		exceptionHandler.RunAction(string.Concat(array));
		return;
		IL_03eb:
		object obj3;
		array[41] = (string)obj3;
		array[42] = "; refreshed_generation=";
		long? nullable2 = minimumModelManager.GetNullable16();
		if (nullable2.HasValue)
		{
			obj2 = nullable2.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_0423;
			}
		}
		obj2 = "-";
		goto IL_0423;
		IL_02c3:
		object obj4;
		array[19] = (string)obj4;
		array[20] = "; load_source=GetSystemTimes; load_min_avg_max=";
		array[21] = FormatText(minimumModelManager.GetMinimumModel318());
		array[22] = "; temp_source=PMTableTctl; temp_min_avg_max=";
		array[23] = FormatText(minimumModelManager.GetMinimumModel319());
		array[24] = "; ppt_limit_0x08=";
		array[25] = FormatText(minimumModelManager.GetMinimumModel3());
		array[26] = "; all_stage_ppt_observed_0x0C=";
		array[27] = FormatText(minimumModelManager.GetMinimumModel32());
		array[28] = "; tdc_limit_0x20=";
		array[29] = FormatText(minimumModelManager.GetMinimumModel33());
		array[30] = "; all_stage_tdc_observed_0x24=";
		array[31] = FormatText(minimumModelManager.GetMinimumModel34());
		array[32] = "; refreshed_ppt=";
		array[33] = FormatTextSingle(minimumModelManager.GetNullable2());
		array[34] = "; refreshed_tdc=";
		array[35] = FormatTextSingle(minimumModelManager.GetNullable4());
		array[36] = "; post_refresh_ppt=";
		array[37] = FormatText(minimumModelManager.GetMinimumModel311());
		array[38] = "; post_refresh_tdc=";
		array[39] = FormatText(minimumModelManager.GetMinimumModel313());
		array[40] = "; pre_refresh_generation=";
		nullable2 = minimumModelManager.GetNullable15();
		if (nullable2.HasValue)
		{
			obj3 = nullable2.GetValueOrDefault().ToString();
			if (obj3 != null)
			{
				goto IL_03eb;
			}
		}
		obj3 = "-";
		goto IL_03eb;
		IL_028b:
		array[17] = (string)obj;
		array[18] = "; workload_active_after_post_refresh=";
		nullable = minimumModelManager.GetNullable28();
		if (nullable.HasValue)
		{
			obj4 = nullable.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_02c3;
			}
		}
		obj4 = "n/a";
		goto IL_02c3;
	}

	private static SourceModel7 ResolveSourceModel7(uint value, ulong count, string text2, string text3, SubEntry subEntry, string text5)
	{
		SourceModel7 sourceModel = new SourceModel7();
		sourceModel.SetNumber(value);
		sourceModel.SetNumberUInt64(count);
		sourceModel.SetText(text2);
		sourceModel.Source = "HardwareRuntime";
		sourceModel.SetTextString(text3);
		sourceModel.SetObservedExpectedDynamicsMode(ObservedExpectedDynamicsMode.NotObserved);
		sourceModel.SetObservedExpectedDynamicsMode2(ObservedExpectedDynamicsMode.NotObserved);
		sourceModel.SetObservedExpectedDynamicsMode3(ObservedExpectedDynamicsMode.NotObserved);
		sourceModel.SetExplicitMode(subEntry.GetExplicitMode());
		sourceModel.SetExplicitLiveMode(subEntry.GetHashSet().Contains(BoosterX.UI.ResolveSuccessMode.WorkloadQualityInvalid) ? ExplicitLiveMode.WorkloadInvalid : (subEntry.GetHashSet().Contains(BoosterX.UI.ResolveSuccessMode.UpdateFailure) ? ExplicitLiveMode.UpdateFailure : ExplicitLiveMode.StaticFallback));
		sourceModel.SetFlag(enabled: false);
		sourceModel.States = (IReadOnlyCollection<ResolveSuccessMode>)(object)subEntry.GetHashSet().ToArray();
		sourceModel.SetText2(text5);
		return sourceModel;
	}

	private static string FormatText(MinimumModel3 minimumModel3)
	{
		return $"{FormatTextSingle(minimumModel3.Minimum)}/{FormatTextSingle(minimumModel3.Average)}/{FormatTextSingle(minimumModel3.Maximum)}({minimumModel3.GetNumber()})";
	}

	private static string FormatTextSingle(float? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F2", CultureInfo.InvariantCulture);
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

	private static string FormatTextDouble(double? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F2", CultureInfo.InvariantCulture);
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

	private static string FormatTextDateTime(DateTime? timestamp)
	{
		object obj;
		if (timestamp.HasValue)
		{
			obj = timestamp.GetValueOrDefault().ToString("O", CultureInfo.InvariantCulture);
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

	private static string FormatTextUInt64(ulong? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X16}";
	}
}
