using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.UI;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class WorkerStopTimeoutService
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public DateTimeManager2[] DateTimeManager2Array;

		public double? Amount;

		internal float? ResolveSingle(Func<DateTimeManager2, float?> selector2)
		{
			float[] array = DateTimeManager2Array.Select(selector2).Where((float? value22) => value22.HasValue && value22.GetValueOrDefault() > 0f).Select((float? value23) => value23.Value)
				.ToArray();
			if (array.Length == 0)
			{
				return null;
			}
			return array.Max();
		}

		internal double CalculateValue(double value3)
		{
			return Math.Abs(value3 - Amount.Value);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure2
	{
		public SensorTypeManager[] SensorTypeManagerArray;
	}

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly NormalizedCoreIndexModelManager __value;

	private readonly XmlService3 _xmlService3;

	private readonly Func<DateTimeManager2> _factory;

	private readonly Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> _factory2;

	private readonly Func<DateTime> _factory3;

	private readonly ActiveSessionService _activeSessionService;

	private readonly Func<string> _factory4;

	private readonly Func<GroupModel, DateTimeManager5> _factory5;

	private readonly Action<IReadOnlyList<GroupModel>> _callback;

	private readonly DoubleHandler4 _doubleHandler4;

	internal WorkerStopTimeoutService(NormalizedCoreIndexModelManager input, XmlService3 xmlService3 = null, Func<DateTimeManager2> selector = null, Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> selector2 = null, Func<DateTime> selector3 = null, ActiveSessionService activeSessionService = null, Func<string> selector4 = null, Func<GroupModel, DateTimeManager5> selector5 = null, Action<IReadOnlyList<GroupModel>> callback = null, bool flag9 = false)
	{
		__value = input ?? throw new ArgumentNullException("topology");
		_xmlService3 = xmlService3 ?? new XmlService3();
		_factory = selector ?? ((Func<DateTimeManager2>)(() => ResolveDateTimeManager2(null, null)));
		_factory2 = selector2;
		_factory3 = selector3 ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		_activeSessionService = activeSessionService ?? new ActiveSessionService();
		_factory4 = selector4 ?? new Func<string>(AmdCpuStabilityHelper.QueryWmi);
		_factory5 = selector5;
		_callback = callback;
		_doubleHandler4 = (flag9 ? new DoubleHandler4() : null);
	}

	internal DoubleHandler4 GetDoubleHandler4()
	{
		return _doubleHandler4;
	}

	internal async Task<WorkloadPerformanceModel> RunSynchronizedAsync(KindModel7 kindModel7, TimeSpanManager timeSpanManager, CancellationToken cancellationToken, WindowsRuntimeValidatedService input3)
	{
		ApplyKindModel7(kindModel7, timeSpanManager);
		Guid guid = Guid.NewGuid();
		DateTime startedUtc = _factory3();
		try
		{
			await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			return new WorkloadPerformanceModel
			{
				SessionId = guid,
				StartedUtc = startedUtc,
				FinishedUtc = _factory3(),
				Target = kindModel7,
				Status = PassedMode2.Cancelled,
				Telemetry = ResolveExpectedSamplesModel(timeSpanManager),
				WheaMonitoringAvailable = false
			};
		}
		try
		{
			return await ResolveWorkloadPerformanceModelAsync(guid, kindModel7, timeSpanManager, cancellationToken, input3).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private async Task<WorkloadPerformanceModel> ResolveWorkloadPerformanceModelAsync(Guid id, KindModel7 kindModel7, TimeSpanManager timeSpanManager, CancellationToken cancellationToken, WindowsRuntimeValidatedService input4)
	{
		DateTime dateTime = _factory3();
		IReadOnlyList<GroupModel> readOnlyList = AmdTopologyHelper.ResolveGroupModel(__value, kindModel7);
		List<DateTimeManager2> list = new List<DateTimeManager2>();
		List<DateTimeManager5> list2 = new List<DateTimeManager5>();
		Dictionary<string, EventIdModel> dictionary = new Dictionary<string, EventIdModel>();
		bool flag = false;
		bool flag2 = true;
		string text = null;
		DateTimeEntry dateTimeEntry = input4?.GetDateTimeEntry();
		long value = ((GetDoubleHandler4() == null) ? 0L : Stopwatch.GetTimestamp());
		try
		{
			if (dateTimeEntry == null)
			{
				dateTimeEntry = _xmlService3.GetDateTimeEntry();
			}
		}
		catch (Exception ex)
		{
			flag2 = false;
			text = ex.GetType().Name;
		}
		finally
		{
			GetDoubleHandler4()?.ApplyInt64(value);
		}
		PassedMode2 passedMode = PassedMode2.Passed;
		string text2 = null;
		string text3 = (string.IsNullOrWhiteSpace(timeSpanManager.GetText()) ? timeSpanManager.GetIntegerMode().ToString() : timeSpanManager.GetText());
		NormalizedCoreIndexModel normalizedCoreIndexModel = ((kindModel7.Kind == WholeCpuMode.PhysicalCore) ? __value.GetReadOnlyList().First((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.NormalizedCoreIndex == kindModel7.PhysicalCoreIndex) : null);
		try
		{
			if (_activeSessionService.GetFlag())
			{
				string text4 = _factory4();
				if (string.IsNullOrWhiteSpace(text4) || string.Equals(text4, "unknown", StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException("Boot identity is unavailable.");
				}
				_activeSessionService.ApplyVersionModel8(new VersionModel8
				{
					SessionId = id,
					BootIdentity = text4,
					TargetKind = kindModel7.Kind,
					PhysicalCoreIndex = kindModel7.PhysicalCoreIndex,
					ThreadMode = kindModel7.ThreadMode,
					Workload = timeSpanManager.GetIntegerMode(),
					StartedUtc = dateTime,
					Stage = text3,
					IntendedDurationMilliseconds = timeSpanManager.GetTimeSpan().TotalMilliseconds,
					ProfileSessionId = input4?.GetGuid(),
					Profile = input4?.GetText(),
					ValidationScope = input4?.GetText3(),
					CcdIndex = normalizedCoreIndexModel?.CcdIndex,
					CoreIndexWithinCcd = normalizedCoreIndexModel?.CoreIndexWithinCcd,
					SmuCoreSelector = normalizedCoreIndexModel?.SmuCoreSelector,
					PhysicalCoreOrdinal = input4?.GetNumber(),
					TotalCores = input4?.GetNumber2(),
					StageIndex = input4?.GetNumber3(),
					TotalStages = input4?.GetNumber4(),
					Active = true
				});
			}
		}
		catch (Exception ex2)
		{
			return ResolveWorkloadPerformanceModel(id, dateTime, _factory3(), kindModel7, PassedMode2.EvidenceInsufficient, 0, "JournalStart:" + ex2.GetType().Name, list, timeSpanManager, flag, dictionary.Values, flag2, text);
		}
		CancellationTokenSourceManager _value;
		try
		{
			_value = ((_factory2 != null) ? _factory2(readOnlyList, timeSpanManager, cancellationToken) : CancellationTokenSourceManager.Create(readOnlyList, timeSpanManager, cancellationToken));
		}
		catch (Exception ex3)
		{
			return ResolveWorkloadPerformanceModel2(ResolveWorkloadPerformanceModel(id, dateTime, _factory3(), kindModel7, PassedMode2.WorkerFailure, 0, ex3.GetType().Name, list, timeSpanManager, flag, dictionary.Values, flag2, text));
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		long num = _value.CalculateValue();
		long num2 = ((GetDoubleHandler4() == null) ? 0L : Stopwatch.GetTimestamp());
		long num3 = GetDoubleHandler4()?._length2 ?? 0L;
		try
		{
			while (_value.Validate2() || stopwatch.Elapsed < timeSpanManager.GetTimeSpan())
			{
				if (GetDoubleHandler4() != null)
				{
					DoubleHandler4 doubleHandler = GetDoubleHandler4();
					int number = doubleHandler.GetNumber();
					doubleHandler.SetNumber(number + 1);
				}
				_callback?.Invoke(_value.GetGroupModel());
				if (!cancellationToken.IsCancellationRequested)
				{
					if (_value.CalculateValue2() <= 0)
					{
						if (_value.GetException() == null)
						{
							if (_value.Validate4())
							{
								if (!_value.Validate2() || !(stopwatch.Elapsed >= timeSpanManager.GetTimeSpan() + timeSpanManager.GetTimeSpan3()))
								{
									try
									{
										DateTimeManager2 dateTimeManager = ResolveDateTimeManager22(_factory(), timeSpanManager.GetTimeSpan7());
										if (dateTimeManager != null && !dateTimeManager.GetFlag() && dateTimeManager.GetNullable2().HasValue && dateTimeManager.GetNullable().HasValue && dateTimeManager.GetNullable3().HasValue)
										{
											if (dateTimeManager == null)
											{
												goto IL_0812;
											}
											list.Add(dateTimeManager);
											if (!dateTimeManager.GetNullable2().HasValue)
											{
												goto IL_0812;
											}
											flag |= timeSpanManager.GetNullable().HasValue && dateTimeManager.GetNullable2().Value >= timeSpanManager.GetNullable().Value;
											if (!timeSpanManager.GetNullable2().HasValue || !(dateTimeManager.GetNullable2().Value >= timeSpanManager.GetNullable2().Value))
											{
												goto IL_0812;
											}
											passedMode = PassedMode2.ThermalAbort;
											text2 = $"CPU temperature reached {dateTimeManager.GetNullable2().Value:F1} C.";
										}
										else
										{
											if (dateTimeManager != null)
											{
												list.Add(dateTimeManager);
											}
											passedMode = PassedMode2.TelemetryInsufficient;
											text2 = "Required aggregate telemetry became unavailable or stale.";
										}
										goto end_IL_06b1;
										IL_0812:
										if (_factory5 != null && readOnlyList.Count > 0)
										{
											DateTimeManager5 dateTimeManager2 = _factory5(readOnlyList[0]);
											if (dateTimeManager2 != null)
											{
												if (!dateTimeManager2.GetNullable7().HasValue && dateTimeManager2.GetText3() == "PawnIOReadOnlyAperf")
												{
													long num4 = _value.CalculateValue();
													DateTimeManager5 dateTimeManager3 = new DateTimeManager5();
													dateTimeManager3.SetDateTime(dateTimeManager2.GetDateTime());
													dateTimeManager3.SetSingle(dateTimeManager2.GetNullable());
													dateTimeManager3.SetSingle2(dateTimeManager2.GetNullable2());
													dateTimeManager3.SetDouble(dateTimeManager2.GetNullable3());
													dateTimeManager3.SetDouble2(dateTimeManager2.GetNullable4());
													dateTimeManager3.SetText(dateTimeManager2.GetText());
													dateTimeManager3.SetFlag(dateTimeManager2.GetFlag());
													dateTimeManager3.SetTextString(dateTimeManager2.GetText2());
													dateTimeManager3.SetSingle3(dateTimeManager2.GetNullable5());
													dateTimeManager3.SetSingle4(dateTimeManager2.GetNullable6());
													dateTimeManager3.SetBoolean(num4 > num);
													dateTimeManager3.SetText2(dateTimeManager2.GetText3());
													dateTimeManager3.SetText3(dateTimeManager2.GetText4());
													dateTimeManager3.SetText4(dateTimeManager2.GetText5());
													dateTimeManager3.SetText5("StresserXVerifiedBlockProgress");
													dateTimeManager3.SetText6(dateTimeManager2.GetText7());
													dateTimeManager2 = dateTimeManager3;
													num = num4;
												}
												list2.Add(dateTimeManager2);
											}
										}
										goto IL_09e4;
										end_IL_06b1:;
									}
									catch (Exception ex4)
									{
										DateTimeManager2 dateTimeManager4 = new DateTimeManager2();
										dateTimeManager4.SetDateTime(_factory3());
										list.Add(dateTimeManager4);
										if (text2 == null)
										{
											text2 = "Telemetry:" + ex4.GetType().Name;
										}
										passedMode = PassedMode2.TelemetryInsufficient;
									}
								}
								else
								{
									passedMode = PassedMode2.Timeout;
									text2 = "The native stage did not publish its final result within the completion grace period.";
								}
							}
							else if (!_value.Validate2() || !_value.Validate3())
							{
								passedMode = PassedMode2.WorkloadStoppedUnexpectedly;
								text2 = "A workload worker stopped without successful completion evidence.";
							}
						}
						else
						{
							passedMode = PassedMode2.WorkerFailure;
							text2 = _value.GetException().GetType().Name;
						}
					}
					else
					{
						passedMode = PassedMode2.CalculationMismatch;
						text2 = "A deterministic calculation block produced an unexpected result.";
					}
				}
				else
				{
					passedMode = PassedMode2.Cancelled;
				}
				break;
				IL_09e4:
				if (dateTimeEntry != null)
				{
					value = ((GetDoubleHandler4() == null) ? 0L : Stopwatch.GetTimestamp());
					try
					{
						CleanupResources(dictionary, ResolveEventIdModel(input4, normalizedCoreIndexModel, text3, _xmlService3.ResolveEventIdModel(dateTimeEntry, _factory3(), __value)));
						if (CreateBoolean(dictionary.Values))
						{
							passedMode = PassedMode2.WheaError;
							break;
						}
					}
					catch (Exception ex5)
					{
						flag2 = false;
						text = ex5.GetType().Name;
						dateTimeEntry = null;
					}
					finally
					{
						GetDoubleHandler4()?.ApplyInt64(value);
					}
				}
				TimeSpan timeSpan = (_value.Validate2() ? (timeSpanManager.GetTimeSpan() + timeSpanManager.GetTimeSpan3()) : timeSpanManager.GetTimeSpan()) - stopwatch.Elapsed;
				TimeSpan timeSpan2 = ((timeSpan < timeSpanManager.GetTimeSpan2()) ? timeSpan : timeSpanManager.GetTimeSpan2());
				if (timeSpan2 <= TimeSpan.Zero)
				{
					break;
				}
				long num5 = ((GetDoubleHandler4() == null) ? 0L : Stopwatch.GetTimestamp());
				try
				{
					await Task.Delay(timeSpan2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException)
				{
					passedMode = PassedMode2.Cancelled;
					break;
				}
				finally
				{
					if (GetDoubleHandler4() != null)
					{
						GetDoubleHandler4()._length2 += Stopwatch.GetTimestamp() - num5;
						DoubleHandler4 doubleHandler2 = GetDoubleHandler4();
						doubleHandler2.SetAmount(doubleHandler2.GetAmount() + timeSpan2.TotalMilliseconds);
						DoubleHandler4 doubleHandler3 = GetDoubleHandler4();
						int number = doubleHandler3.GetNumber2();
						doubleHandler3.SetNumberInt32(number + 1);
					}
				}
			}
		}
		finally
		{
			if (GetDoubleHandler4() != null)
			{
				GetDoubleHandler4()._length += Stopwatch.GetTimestamp() - num2 - (GetDoubleHandler4()._length2 - num3);
			}
			try
			{
				if (!(await Task.Run(() => _value.CancelOperation(timeSpanManager.GetTimeSpan3())).ConfigureAwait(continueOnCapturedContext: false)))
				{
					passedMode = PassedMode2.Timeout;
					text2 = "One or more workload workers did not stop within the configured timeout.";
				}
			}
			catch (Exception ex7)
			{
				passedMode = PassedMode2.WorkerFailure;
				text2 = "WorkerCleanup:" + ex7.GetType().Name;
			}
			finally
			{
				_callback?.Invoke(Array.Empty<GroupModel>());
			}
		}
		if (passedMode == PassedMode2.Passed && _value.CalculateValue2() > 0)
		{
			passedMode = PassedMode2.CalculationMismatch;
			text2 = "The worker reported a calculation error while stopping.";
		}
		else if (passedMode == PassedMode2.Passed && _value.GetException() != null)
		{
			passedMode = PassedMode2.WorkerFailure;
			text2 = _value.GetException().GetType().Name;
		}
		else if (passedMode == PassedMode2.Passed && _value.Validate2() && !_value.Validate3())
		{
			passedMode = PassedMode2.WorkerFailure;
			text2 = "Missing successful native terminal result.";
		}
		if (passedMode == PassedMode2.Passed && cancellationToken.IsCancellationRequested)
		{
			passedMode = PassedMode2.Cancelled;
			text2 = "Host cancellation requested before the final validation decision.";
		}
		DateTime dateTime2 = _factory3();
		if (dateTimeEntry != null)
		{
			value = ((GetDoubleHandler4() == null) ? 0L : Stopwatch.GetTimestamp());
			try
			{
				CleanupResources(dictionary, ResolveEventIdModel(input4, normalizedCoreIndexModel, text3, _xmlService3.ResolveEventIdModel(dateTimeEntry, dateTime2, __value)));
				if (CreateBoolean(dictionary.Values) && passedMode == PassedMode2.Passed)
				{
					passedMode = PassedMode2.WheaError;
				}
			}
			catch (Exception ex8)
			{
				flag2 = false;
				text = ex8.GetType().Name;
			}
			finally
			{
				GetDoubleHandler4()?.ApplyInt64(value);
			}
		}
		ExpectedSamplesModel expectedSamplesModel = ResolveExpectedSamplesModelDateTimeManager2(list, list2, timeSpanManager, flag);
		bool flag3 = timeSpanManager.GetNullable().HasValue || timeSpanManager.GetNullable2().HasValue;
		bool flag4 = expectedSamplesModel.LoadSamples == 0 || expectedSamplesModel.TemperatureSamples == 0 || expectedSamplesModel.ClockSamples == 0;
		bool flag5 = expectedSamplesModel.SamplingCoverage < 0.5 || (expectedSamplesModel.MaximumSampleGapMilliseconds.HasValue && expectedSamplesModel.MaximumSampleGapMilliseconds.Value > timeSpanManager.GetTimeSpan2().TotalMilliseconds * 3.0);
		if (passedMode == PassedMode2.Passed && (flag4 || flag5 || (flag3 && !expectedSamplesModel.TemperatureTelemetryAvailable)))
		{
			passedMode = PassedMode2.TelemetryInsufficient;
			if (text2 == null)
			{
				text2 = (flag5 ? "Telemetry sampling cadence was insufficient." : (flag4 ? "Required aggregate telemetry was unavailable." : null));
			}
		}
		else if (passedMode == PassedMode2.Passed && !flag2)
		{
			passedMode = PassedMode2.EvidenceInsufficient;
		}
		else if (passedMode == PassedMode2.Passed && IsValidIntegerMode(timeSpanManager.GetIntegerMode()) && _value.CalculateValue() == 0L)
		{
			passedMode = PassedMode2.EvidenceInsufficient;
			text2 = "No verified calculation block completed.";
		}
		return ResolveWorkloadPerformanceModel2(new WorkloadPerformanceModel
		{
			SessionId = id,
			StartedUtc = dateTime,
			FinishedUtc = dateTime2,
			Target = kindModel7,
			Status = passedMode,
			WorkerCount = _value.GetNumber(),
			WorkloadPerformance = ((passedMode == PassedMode2.Passed) ? _value.GetStageModel2() : null),
			Failure = text2,
			Telemetry = expectedSamplesModel,
			WheaEvents = dictionary.Values.OrderBy((EventIdModel eventIdModel11) => eventIdModel11.TimestampUtc).ToArray(),
			WheaMonitoringAvailable = flag2,
			WheaMonitoringFailure = text,
			WorkloadStage = text3,
			FirstFailingStage = ((passedMode == PassedMode2.Passed) ? null : text3),
			CalculationBlocksCompleted = _value.CalculateValue(),
			CalculationErrorCount = _value.CalculateValue2(),
			FirstCalculationMismatch = _value.GetWorkerIndexModel(),
			TargetCoreEvidence = normalizedCoreIndexModel,
			TargetedLogicalProcessors = readOnlyList,
			ProfileSessionId = input4?.GetGuid(),
			ValidationProfile = input4?.GetText(),
			ValidationEnvironment = input4?.GetText2(),
			ValidationScope = input4?.GetText3(),
			AppliedCurveOptimizer = input4?.GetNullable(),
			TransitionCount = _value.CalculateValue3(),
			LoadPhaseCount = _value.CalculateValue4(),
			IdlePhaseCount = _value.CalculateValue5()
		});
	}

	private static void ApplyKindModel7(KindModel7 kindModel7, TimeSpanManager timeSpanManager)
	{
		if (kindModel7 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (timeSpanManager == null)
		{
			throw new ArgumentNullException("policy");
		}
		if (timeSpanManager.GetTimeSpan() <= TimeSpan.Zero)
		{
			throw new ArgumentOutOfRangeException("Duration");
		}
		if (!(timeSpanManager.GetTimeSpan2() <= TimeSpan.Zero) && !(timeSpanManager.GetTimeSpan2() > timeSpanManager.GetTimeSpan()))
		{
			if (timeSpanManager.GetTimeSpan3() <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("WorkerStopTimeout");
			}
			if (timeSpanManager.GetTimeSpan4() <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("BurstCycle");
			}
			if (timeSpanManager.GetTimeSpan5() <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("IdleWakeLoad");
			}
			if (timeSpanManager.GetTimeSpan6() <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("IdleWakePause");
			}
			if (timeSpanManager.GetTimeSpan7() <= TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("MaximumAggregateTelemetryAge");
			}
			if (timeSpanManager.GetNullable().HasValue && timeSpanManager.GetNullable().Value <= 0f)
			{
				throw new ArgumentOutOfRangeException("SoftTemperatureCelsius");
			}
			if (timeSpanManager.GetNullable2().HasValue && timeSpanManager.GetNullable2().Value <= 0f)
			{
				throw new ArgumentOutOfRangeException("HardTemperatureCelsius");
			}
			if (timeSpanManager.GetNullable().HasValue && timeSpanManager.GetNullable2().HasValue && timeSpanManager.GetNullable().Value >= timeSpanManager.GetNullable2().Value)
			{
				throw new ArgumentException("The soft temperature threshold must be lower than the hard threshold.", "policy");
			}
			if (timeSpanManager.GetIntegerMode() == IntegerMode.HighBoost && (kindModel7.Kind != WholeCpuMode.PhysicalCore || kindModel7.ThreadMode != 0))
			{
				throw new ArgumentException("HighBoost requires one logical processor on an explicit physical core.", "target");
			}
			return;
		}
		throw new ArgumentOutOfRangeException("SamplingInterval");
	}

	internal static DateTimeManager2 ResolveDateTimeManager2(TimeSpan? timeout, DateTime? timestamp)
	{
		DateTime timestamp2 = timestamp ?? DateTime.UtcNow;
		DateTimeManager2 dateTimeManager = ResolveDateTimeManager2DateTimeManager4(LibreHardwareService.GetDateTimeManager4(), timestamp2);
		if (!timeout.HasValue)
		{
			return dateTimeManager;
		}
		return ResolveDateTimeManager22(dateTimeManager, timeout.Value);
	}

	internal static DateTimeManager2 ResolveDateTimeManager2DateTimeManager4(DateTimeManager4 dateTimeManager4, DateTime timestamp)
	{
		if (dateTimeManager4 == null)
		{
			return null;
		}
		LocalClosure2 localClosure = default(LocalClosure2);
		localClosure.SensorTypeManagerArray = LibreHardwareService.GetSensorTypeManager().Where((SensorTypeManager sensorTypeMana12) => sensorTypeMana12.GetText3() == "Cpu").ToArray();
		DateTimeManager2 dateTimeManager5 = new DateTimeManager2();
		dateTimeManager5.SetDateTime(timestamp);
		dateTimeManager5.SetSingle(dateTimeManager4.GetNullable3());
		dateTimeManager5.SetSingle2(dateTimeManager4.GetNullable2());
		dateTimeManager5.SetSingle3(dateTimeManager4.GetNullable5());
		dateTimeManager5.SetSingle4(ResolveSingle("CPU PPT", SensorType.Power, ref localClosure));
		dateTimeManager5.SetSingle5(ResolveSingle("TDC", SensorType.Current, ref localClosure));
		dateTimeManager5.SetSingle6(ResolveSingle("EDC", SensorType.Current, ref localClosure));
		dateTimeManager5.SetSingle7(dateTimeManager4.GetNullable4());
		dateTimeManager5.SetText(dateTimeManager4.GetNullable3().HasValue ? "LibreHardwareMonitor" : "Unavailable");
		dateTimeManager5.SetTextString(dateTimeManager4.GetNullable2().HasValue ? "LibreHardwareMonitor" : "Unavailable");
		dateTimeManager5.SetText2(dateTimeManager4.GetNullable5().HasValue ? "LibreHardwareMonitor" : "Unavailable");
		dateTimeManager5.SetInt64(dateTimeManager4.GetNumber());
		dateTimeManager5.SetInt642(dateTimeManager4.GetNumber2());
		dateTimeManager5.SetDateTime2(dateTimeManager4.GetNullable());
		dateTimeManager5.SetDouble(dateTimeManager4.ResolveDouble(timestamp));
		dateTimeManager5.SetText3(dateTimeManager4.GetUnavailableMode().ToString());
		return dateTimeManager5;
	}

	internal static DateTimeManager2 ResolveDateTimeManager22(DateTimeManager2 dateTimeManager2, TimeSpan timeout)
	{
		if (dateTimeManager2 != null && dateTimeManager2.GetNullable9().HasValue)
		{
			if (dateTimeManager2.GetNullable11().HasValue && dateTimeManager2.GetNullable11().Value > timeout.TotalMilliseconds)
			{
				DateTimeManager2 dateTimeManager3 = new DateTimeManager2();
				dateTimeManager3.SetDateTime(dateTimeManager2.GetDateTime());
				dateTimeManager3.SetText("Stale");
				dateTimeManager3.SetTextString("Stale");
				dateTimeManager3.SetText2("Stale");
				dateTimeManager3.SetInt64(dateTimeManager2.GetNullable8());
				dateTimeManager3.SetInt642(dateTimeManager2.GetNullable9());
				dateTimeManager3.SetDateTime2(dateTimeManager2.GetNullable10());
				dateTimeManager3.SetDouble(dateTimeManager2.GetNullable11());
				dateTimeManager3.SetText3(dateTimeManager2.GetText4());
				dateTimeManager3.SetFlag(enabled: true);
				return dateTimeManager3;
			}
			return dateTimeManager2;
		}
		return dateTimeManager2;
	}

	private static WorkloadPerformanceModel ResolveWorkloadPerformanceModel(Guid id, DateTime timestamp, DateTime timestamp2, KindModel7 kindModel7, PassedMode2 passedMode2, int count5, string text6, IReadOnlyList<DateTimeManager2> items, TimeSpanManager timeSpanManager, bool flag9, IEnumerable<EventIdModel> items2, bool flag11, string text12)
	{
		return new WorkloadPerformanceModel
		{
			SessionId = id,
			StartedUtc = timestamp,
			FinishedUtc = timestamp2,
			Target = kindModel7,
			Status = passedMode2,
			WorkerCount = count5,
			Failure = text6,
			Telemetry = ResolveExpectedSamplesModelDateTimeManager2(items, Array.Empty<DateTimeManager5>(), timeSpanManager, flag9),
			WheaEvents = items2.ToArray(),
			WheaMonitoringAvailable = flag11,
			WheaMonitoringFailure = text12,
			WorkloadStage = (string.IsNullOrWhiteSpace(timeSpanManager.GetText()) ? timeSpanManager.GetIntegerMode().ToString() : timeSpanManager.GetText()),
			FirstFailingStage = (string.IsNullOrWhiteSpace(timeSpanManager.GetText()) ? timeSpanManager.GetIntegerMode().ToString() : timeSpanManager.GetText())
		};
	}

	private static ExpectedSamplesModel ResolveExpectedSamplesModel(TimeSpanManager timeSpanManager)
	{
		return ResolveExpectedSamplesModelDateTimeManager2(Array.Empty<DateTimeManager2>(), Array.Empty<DateTimeManager5>(), timeSpanManager, flag3: false);
	}

	private static ExpectedSamplesModel ResolveExpectedSamplesModelDateTimeManager2(IEnumerable<DateTimeManager2> items, IEnumerable<DateTimeManager5> items2, TimeSpanManager timeSpanManager, bool flag3)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.DateTimeManager2Array = items.OrderBy((DateTimeManager2 dateTimeManage13) => dateTimeManage13.GetDateTime()).ToArray();
		DateTimeManager5[] array = items2.Where((DateTimeManager5 dateTimeManage14) => dateTimeManage14 != null).OrderBy((DateTimeManager5 dateTimeManage15) => dateTimeManage15.GetDateTime()).ToArray();
		float[] array2 = closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage16) => dateTimeManage16.GetNullable2().HasValue).Select((DateTimeManager2 dateTimeManage17) => dateTimeManage17.GetNullable2().Value).ToArray();
		float[] array3 = closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage18) => dateTimeManage18.GetNullable().HasValue).Select((DateTimeManager2 dateTimeManage19) => dateTimeManage19.GetNullable().Value).ToArray();
		float[] array4 = closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage20) => dateTimeManage20.GetNullable3().HasValue).Select((DateTimeManager2 dateTimeManage21) => dateTimeManage21.GetNullable3().Value).ToArray();
		float[] array5 = array.Where((DateTimeManager5 dateTimeManage24) => dateTimeManage24.GetNullable().HasValue).Select((DateTimeManager5 dateTimeManage25) => dateTimeManage25.GetNullable().Value).ToArray();
		DateTimeManager5[] array6 = array.Skip(1).Take(Math.Max(0, array.Length - 2)).Where(delegate(DateTimeManager5 dateTimeManage26)
		{
			if (dateTimeManage26.GetNullable7().GetValueOrDefault() && dateTimeManage26.GetFlag() && dateTimeManage26.GetNullable3() >= 0.95)
			{
				float? nullable = dateTimeManage26.GetNullable2();
				if (nullable.HasValue)
				{
					float valueOrDefault = nullable.GetValueOrDefault();
					if (valueOrDefault > 0f && valueOrDefault < 10000f)
					{
						nullable = dateTimeManage26.GetNullable5();
						if (nullable.HasValue)
						{
							valueOrDefault = nullable.GetValueOrDefault();
							if (valueOrDefault > 0f && valueOrDefault < 10000f)
							{
								nullable = dateTimeManage26.GetNullable();
								if (nullable.HasValue)
								{
									valueOrDefault = nullable.GetValueOrDefault();
									if (valueOrDefault > 0f)
									{
										return valueOrDefault < 10000f;
									}
								}
								return false;
							}
						}
					}
				}
			}
			return false;
		})
			.ToArray();
		double[] array7 = array6.Select((DateTimeManager5 dateTimeManage27) => 100.0 * (1.0 - (double)(dateTimeManage27.GetNullable2().Value / dateTimeManage27.GetNullable5().Value))).ToArray();
		closure0.Amount = ((array7.Length != 0) ? new double?(CalculateValue(array7)) : null);
		float[] array8 = array.Where((DateTimeManager5 dateTimeManage28) => dateTimeManage28.GetNullable6().HasValue).Select((DateTimeManager5 dateTimeManage29) => dateTimeManage29.GetNullable6().Value).ToArray();
		double[] array9 = closure0.DateTimeManager2Array.Zip(closure0.DateTimeManager2Array.Skip(1), (DateTimeManager2 dateTimeManage30, DateTimeManager2 dateTimeManage30P1) => (dateTimeManage30P1.GetDateTime() - dateTimeManage30.GetDateTime()).TotalMilliseconds).Where((double value31) => value31 >= 0.0).ToArray();
		DateTimeManager2[] array10 = closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage32) => dateTimeManage32.GetNullable9().HasValue).ToArray();
		double[] array11 = array10.Where((DateTimeManager2 dateTimeManage33) => dateTimeManage33.GetNullable11().HasValue).Select((DateTimeManager2 dateTimeManage34) => dateTimeManage34.GetNullable11().Value).ToArray();
		ExpectedSamplesModel expectedSamplesModel = new ExpectedSamplesModel();
		expectedSamplesModel.ExpectedSamples = Math.Max(1, (int)Math.Ceiling(timeSpanManager.GetTimeSpan().TotalMilliseconds / timeSpanManager.GetTimeSpan2().TotalMilliseconds));
		expectedSamplesModel.CapturedSamples = closure0.DateTimeManager2Array.Length;
		expectedSamplesModel.TemperatureSamples = array2.Length;
		expectedSamplesModel.LoadSamples = array3.Length;
		expectedSamplesModel.ClockSamples = array4.Length;
		expectedSamplesModel.MaximumTemperatureCelsius = ((array2.Length != 0) ? new float?(array2.Max()) : null);
		expectedSamplesModel.AverageLoadPercent = ((array3.Length != 0) ? new float?(array3.Average()) : null);
		expectedSamplesModel.AverageEffectiveClockMhz = ((array4.Length != 0) ? new float?(array4.Average()) : null);
		expectedSamplesModel.MaximumObservedPptWatts = closure0.ResolveSingle((DateTimeManager2 dateTimeManage35) => dateTimeManage35.GetNullable4());
		expectedSamplesModel.MaximumObservedTdcAmps = closure0.ResolveSingle((DateTimeManager2 dateTimeManage36) => dateTimeManage36.GetNullable5());
		expectedSamplesModel.MaximumObservedEdcAmps = closure0.ResolveSingle((DateTimeManager2 dateTimeManage37) => dateTimeManage37.GetNullable6());
		expectedSamplesModel.MaximumPackagePowerWatts = closure0.ResolveSingle((DateTimeManager2 dateTimeManage38) => dateTimeManage38.GetNullable7());
		expectedSamplesModel.AverageSampleIntervalMilliseconds = ((array9.Length != 0) ? new double?(array9.Average()) : null);
		expectedSamplesModel.MaximumSampleGapMilliseconds = ((array9.Length != 0) ? new double?(array9.Max()) : null);
		expectedSamplesModel.SoftTemperatureThresholdReached = flag3;
		expectedSamplesModel.TargetClockSamples = array5.Length;
		expectedSamplesModel.TargetUtilizationSamples = array8.Length;
		expectedSamplesModel.TargetActivityMeasurementSamples = array.Count((DateTimeManager5 dateTimeManage39) => dateTimeManage39.GetNullable7().HasValue);
		expectedSamplesModel.TargetActivitySamples = array.Count((DateTimeManager5 dateTimeManage40) => dateTimeManage40.GetNullable7().GetValueOrDefault());
		expectedSamplesModel.AverageTargetEffectiveClockMhz = ((array5.Length != 0) ? new float?(array5.Average()) : null);
		expectedSamplesModel.StableReportedCoreClockMhz = ((array6.Length != 0) ? new float?((float)CalculateValue(((IEnumerable<DateTimeManager5>)array6).Select((Func<DateTimeManager5, double>)((DateTimeManager5 dateTimeManage41) => dateTimeManage41.GetNullable5().Value)).ToArray())) : null);
		expectedSamplesModel.StableTargetEffectiveClockMhz = ((array6.Length != 0) ? new float?((float)CalculateValue(((IEnumerable<DateTimeManager5>)array6).Select((Func<DateTimeManager5, double>)((DateTimeManager5 dateTimeManage42) => dateTimeManage42.GetNullable().Value)).ToArray())) : null);
		expectedSamplesModel.StableTargetActiveClockMhz = ((array6.Length != 0) ? new float?((float)CalculateValue(((IEnumerable<DateTimeManager5>)array6).Select((Func<DateTimeManager5, double>)((DateTimeManager5 dateTimeManage43) => dateTimeManage43.GetNullable2().Value)).ToArray())) : null);
		expectedSamplesModel.MinimumTargetActiveResidencyFraction = ((array6.Length != 0) ? array6.Min((DateTimeManager5 dateTimeManage44) => dateTimeManage44.GetNullable3()) : null);
		expectedSamplesModel.StableClockStretchPercent = closure0.Amount;
		expectedSamplesModel.StableClockStretchVariationPercent = (closure0.Amount.HasValue ? new double?(CalculateValue(array7.Select((double value3) => Math.Abs(value3 - closure0.Amount.Value)).ToArray())) : null);
		expectedSamplesModel.StableClockStretchSamples = array6.Length;
		expectedSamplesModel.StableClockStretchWindows = ((array6.Length < 4) ? Array.Empty<double>() : new double[2]
		{
			CalculateValue(array7.Take(array7.Length / 2).ToArray()),
			CalculateValue(array7.Skip(array7.Length / 2).ToArray())
		});
		expectedSamplesModel.AverageTargetUtilizationPercent = ((array8.Length != 0) ? new float?(array8.Average()) : null);
		expectedSamplesModel.AggregateTemperatureSource = FormatText(closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage45) => dateTimeManage45.GetNullable2().HasValue).Select((DateTimeManager2 dateTimeManage46) => dateTimeManage46.GetText2()), array2.Length);
		expectedSamplesModel.AggregateLoadSource = FormatText(closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage47) => dateTimeManage47.GetNullable().HasValue).Select((DateTimeManager2 dateTimeManage48) => dateTimeManage48.GetText()), array3.Length);
		expectedSamplesModel.AggregateEffectiveClockSource = FormatText(closure0.DateTimeManager2Array.Where((DateTimeManager2 dateTimeManage49) => dateTimeManage49.GetNullable3().HasValue).Select((DateTimeManager2 dateTimeManage50) => dateTimeManage50.GetText3()), array4.Length);
		expectedSamplesModel.TargetEffectiveClockSource = FormatText(array.Where((DateTimeManager5 dateTimeManage51) => dateTimeManage51.GetNullable().HasValue).Select((DateTimeManager5 dateTimeManage52) => dateTimeManage52.GetText3()), array5.Length);
		expectedSamplesModel.TargetUtilizationSource = FormatText(array.Where((DateTimeManager5 dateTimeManage53) => dateTimeManage53.GetNullable6().HasValue).Select((DateTimeManager5 dateTimeManage54) => dateTimeManage54.GetText5()), array8.Length);
		expectedSamplesModel.TargetActivitySource = FormatText(array.Where((DateTimeManager5 dateTimeManage55) => dateTimeManage55.GetNullable7().HasValue).Select((DateTimeManager5 dateTimeManage56) => dateTimeManage56.GetText6()), array.Count((DateTimeManager5 dateTimeManage57) => dateTimeManage57.GetNullable7().HasValue));
		expectedSamplesModel.AggregateSnapshotSamples = array10.Length;
		expectedSamplesModel.UniqueAggregateSnapshotGenerations = array10.Select((DateTimeManager2 dateTimeManage58) => $"{dateTimeManage58.GetNullable8()}:{dateTimeManage58.GetNullable9()}").Distinct().Count();
		expectedSamplesModel.MaximumAggregateSnapshotAgeMilliseconds = ((array11.Length != 0) ? new double?(array11.Max()) : null);
		expectedSamplesModel.StaleAggregateSnapshotSamples = array10.Count((DateTimeManager2 dateTimeManage59) => dateTimeManage59.GetFlag());
		expectedSamplesModel.UnavailableAggregateSnapshotSamples = array10.Count((DateTimeManager2 dateTimeManage60) => !dateTimeManage60.GetNullable2().HasValue || !dateTimeManage60.GetNullable().HasValue || !dateTimeManage60.GetNullable3().HasValue);
		return expectedSamplesModel;
	}

	private static string FormatText(IEnumerable<string> items, int count)
	{
		string[] array = items.Where((string value61) => !string.IsNullOrWhiteSpace(value61)).Distinct().ToArray();
		if (count > 0 && array.Length != 0)
		{
			return string.Join(",", array);
		}
		return "Unavailable";
	}

	private static double CalculateValue(double[] doubleArray)
	{
		Array.Sort(doubleArray);
		int num = doubleArray.Length / 2;
		if (doubleArray.Length % 2 != 0)
		{
			return doubleArray[num];
		}
		return (doubleArray[num - 1] + doubleArray[num]) / 2.0;
	}

	private static IEnumerable<EventIdModel> ResolveEventIdModel(WindowsRuntimeValidatedService input, NormalizedCoreIndexModel normalizedCoreIndexModel, string text2, IEnumerable<EventIdModel> items)
	{
		IEnumerable<EventIdModel> enumerable = input?.GetDictionaryEntry2()?.ResolveEventIdModel(items, normalizedCoreIndexModel, text2);
		return enumerable ?? items;
	}

	private static void CleanupResources(IDictionary<string, EventIdModel> map, IEnumerable<EventIdModel> items)
	{
		foreach (EventIdModel item in items)
		{
			string key = (item.RecordId.HasValue ? $"record:{item.RecordId.Value}" : $"event:{item.EventId}:{item.TimestampUtc:O}:{item.ApicId}");
			map[key] = item;
		}
	}

	private static bool CreateBoolean(IEnumerable<EventIdModel> items)
	{
		return items.Any((EventIdModel eventIdModel62) => eventIdModel62.IsProcessorRelated);
	}

	private static bool IsValidIntegerMode(IntegerMode integerMode)
	{
		if ((uint)(integerMode - 3) <= 4u)
		{
			return true;
		}
		return false;
	}

	private WorkloadPerformanceModel ResolveWorkloadPerformanceModel2(WorkloadPerformanceModel workloadPerformanceModel)
	{
		try
		{
			_activeSessionService.ApplyWorkloadPerformanceModel(workloadPerformanceModel);
			return workloadPerformanceModel;
		}
		catch (Exception ex)
		{
			return new WorkloadPerformanceModel
			{
				SessionId = workloadPerformanceModel.SessionId,
				StartedUtc = workloadPerformanceModel.StartedUtc,
				FinishedUtc = workloadPerformanceModel.FinishedUtc,
				Target = workloadPerformanceModel.Target,
				Status = PassedMode2.EvidenceInsufficient,
				WorkerCount = workloadPerformanceModel.WorkerCount,
				Failure = "JournalCompletion:" + ex.GetType().Name,
				Telemetry = workloadPerformanceModel.Telemetry,
				WheaEvents = workloadPerformanceModel.WheaEvents,
				WheaMonitoringAvailable = workloadPerformanceModel.WheaMonitoringAvailable,
				WheaMonitoringFailure = workloadPerformanceModel.WheaMonitoringFailure,
				WorkloadStage = workloadPerformanceModel.WorkloadStage,
				FirstFailingStage = workloadPerformanceModel.WorkloadStage,
				CalculationBlocksCompleted = workloadPerformanceModel.CalculationBlocksCompleted,
				CalculationErrorCount = workloadPerformanceModel.CalculationErrorCount,
				FirstCalculationMismatch = workloadPerformanceModel.FirstCalculationMismatch,
				TargetCoreEvidence = workloadPerformanceModel.TargetCoreEvidence,
				TargetedLogicalProcessors = workloadPerformanceModel.TargetedLogicalProcessors,
				ProfileSessionId = workloadPerformanceModel.ProfileSessionId,
				ValidationProfile = workloadPerformanceModel.ValidationProfile,
				ValidationEnvironment = workloadPerformanceModel.ValidationEnvironment,
				ValidationScope = workloadPerformanceModel.ValidationScope,
				AppliedCurveOptimizer = workloadPerformanceModel.AppliedCurveOptimizer,
				TransitionCount = workloadPerformanceModel.TransitionCount,
				LoadPhaseCount = workloadPerformanceModel.LoadPhaseCount,
				IdlePhaseCount = workloadPerformanceModel.IdlePhaseCount
			};
		}
	}

	internal static float? ResolveSingle(string value, SensorType sensorType, ref LocalClosure2 localClosure2)
	{
		SensorTypeManager[] array = localClosure2.SensorTypeManagerArray.Where((SensorTypeManager sensorTypeMana68) => sensorTypeMana68.GetText7() == value && sensorTypeMana68.GetSensorType() == sensorType).Take(2).ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0].GetNullable();
	}
}
