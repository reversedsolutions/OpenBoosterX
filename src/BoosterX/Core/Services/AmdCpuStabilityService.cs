using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class AmdCpuStabilityService
{
	private readonly Func<NameModel9, WindowsRuntimeValidatedService, CancellationToken, Task<WorkloadPerformanceModel>> _factory;

	private readonly Func<DateTimeManager2> _factory2;

	private readonly Func<TimeSpan, CancellationToken, Task> _factory3;

	private readonly XmlService3 _xmlService3;

	private readonly ActiveSessionService _activeSessionService;

	private readonly Func<NormalizedCoreIndexModelManager, ValidationEnvironmentModel> _factory4;

	private readonly Func<DateTime> _factory5;

	internal AmdCpuStabilityService(Func<NameModel9, WindowsRuntimeValidatedService, CancellationToken, Task<WorkloadPerformanceModel>> selector, Func<DateTimeManager2> selector2, XmlService3 xmlService3, ActiveSessionService activeSessionService, Func<NormalizedCoreIndexModelManager, ValidationEnvironmentModel> selector3, Func<TimeSpan, CancellationToken, Task> selector4 = null, Func<DateTime> selector5 = null)
	{
		_factory = selector ?? throw new ArgumentNullException("runStage");
		_factory2 = selector2 ?? throw new ArgumentNullException("readTelemetry");
		_xmlService3 = xmlService3 ?? throw new ArgumentNullException("wheaMonitor");
		_activeSessionService = activeSessionService ?? throw new ArgumentNullException("journalStore");
		_factory4 = selector3 ?? throw new ArgumentNullException("captureEnvironment");
		_factory3 = selector4 ?? new Func<TimeSpan, CancellationToken, Task>(Task.Delay);
		_factory5 = selector5 ?? ((Func<DateTime>)(() => DateTime.UtcNow));
	}

	internal async Task<CoresModel2> ResolveCoresModel2Async(CanRunSmokeModel canRunSmokeModel, CancellationToken cancellationToken)
	{
		DateTime dateTime = _factory5();
		if (canRunSmokeModel == null || !canRunSmokeModel.CanRunSmoke)
		{
			return ResolveCoresModel2(dateTime, PassedMode2.EvidenceInsufficient, "TopologyOrEvidenceUnavailable");
		}
		DateTimeManager2 dateTimeManager = _factory2();
		if (dateTimeManager == null || !dateTimeManager.GetNullable2().HasValue)
		{
			return ResolveCoresModel2(dateTime, PassedMode2.TelemetryInsufficient, "ReliableTemperatureUnavailable");
		}
		if (dateTimeManager.GetNullable2().Value >= canRunSmokeModel.GetSingleManager3().GetSingle2())
		{
			return ResolveCoresModel2(dateTime, PassedMode2.ThermalAbort, "TemperatureAlreadyAboveHardAbort");
		}
		BaselineModel baselineModel = _xmlService3.GetBaselineModel();
		if (!baselineModel.Validate())
		{
			return ResolveCoresModel2(dateTime, PassedMode2.EvidenceInsufficient, "WheaMonitor:" + (baselineModel.GetText() ?? baselineModel.Status.ToString()));
		}
		IReadOnlyList<CoreModel6> readOnlyList = CoreModelHelper.ResolveCoreModel6(canRunSmokeModel.GetNormalizedCoreIndexModelManager(), canRunSmokeModel.GetSingleManager3());
		Guid guid = Guid.NewGuid();
		DictionaryEntry2 dictionaryEntry = new DictionaryEntry2();
		ValidationEnvironmentModel validationEnvironmentModel = _factory4(canRunSmokeModel.GetNormalizedCoreIndexModelManager());
		int num = readOnlyList.Sum((CoreModel6 coreModel68) => coreModel68.GetReadOnlyList().Count);
		int num2 = 0;
		List<CoreModel5> list = new List<CoreModel5>();
		PassedMode2 passedMode = PassedMode2.Passed;
		string text = null;
		AppLogger.InfoInternal($"[AmdCpuStability] session={guid}; profile=AllCoreReadOnlyValidation; environment=Windows; " + $"scope=WindowsRuntimeValidated; cores={readOnlyList.Count}; stages={num}; applied_co=none; hardware_writes=0");
		ApplyGuid2(guid, validationEnvironmentModel, baselineModel.GetNumber2());
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			CoreModel6 coreModel514 = readOnlyList[i];
			List<WorkloadPerformanceModel> list2 = new List<WorkloadPerformanceModel>();
			int num3 = 0;
			for (int j = 0; j < coreModel514.GetReadOnlyList().Count; j++)
			{
				if (cancellationToken.IsCancellationRequested)
				{
					passedMode = PassedMode2.Cancelled;
					break;
				}
				NameModel9 nameModel913 = coreModel514.GetReadOnlyList()[j];
				WindowsRuntimeValidatedService windowsRuntimeValidatedService = new WindowsRuntimeValidatedService();
				windowsRuntimeValidatedService.SetGuid(guid);
				windowsRuntimeValidatedService.SetText("AllCoreReadOnlyValidation");
				windowsRuntimeValidatedService.SetTextString("Windows");
				windowsRuntimeValidatedService.SetText2("WindowsRuntimeValidated");
				windowsRuntimeValidatedService.SetInt32(null);
				windowsRuntimeValidatedService.SetNumber(i + 1);
				windowsRuntimeValidatedService.SetNumberInt32(readOnlyList.Count);
				windowsRuntimeValidatedService.SetNumber2(num2 + 1);
				windowsRuntimeValidatedService.SetNumber3(num);
				windowsRuntimeValidatedService.SetDateTimeEntry(baselineModel.Baseline);
				windowsRuntimeValidatedService.SetDictionaryEntry2(dictionaryEntry);
				WindowsRuntimeValidatedService arg = windowsRuntimeValidatedService;
				WorkloadPerformanceModel workloadPerformanceModel = await _factory(nameModel913, arg, cancellationToken);
				num2++;
				list2.Add(workloadPerformanceModel);
				num3++;
				ApplyGuid(guid, coreModel514.Core, nameModel913, workloadPerformanceModel);
				if (workloadPerformanceModel.Status != 0)
				{
					passedMode = workloadPerformanceModel.Status;
					text = workloadPerformanceModel.Failure;
					break;
				}
			}
			string[] remainingStages = coreModel514.GetReadOnlyList().Skip(num3).Select((NameModel9 nameModel99) => nameModel99.Name)
				.ToArray();
			CoreModel5 coreModel515 = new CoreModel5
			{
				Core = coreModel514.Core,
				State = ((num3 != 0) ? ((num3 != coreModel514.GetReadOnlyList().Count || !list2.All((WorkloadPerformanceModel workloadPerfor10) => workloadPerfor10.Status == PassedMode2.Passed)) ? ((State5)1) : ((State5)2)) : ((State5)0)),
				Status = ((num3 == 0) ? null : new PassedMode2?(list2.Last().Status)),
				Stages = list2,
				RemainingStages = remainingStages,
				AppliedCurveOptimizer = null
			};
			list.Add(coreModel515);
			if (passedMode != 0)
			{
				break;
			}
			if (i < readOnlyList.Count - 1)
			{
				ReadyModel readyModel2 = (coreModel515.Settling = await ResolveReadyModelAsync(_factory2, canRunSmokeModel.GetSingleManager3().GetSingle() - 5f, TimeSpan.FromSeconds(3.0), TimeSpan.FromMilliseconds(500.0), _factory3, cancellationToken));
				if (!readyModel2.Ready)
				{
					passedMode = (readyModel2.Cancelled ? PassedMode2.Cancelled : PassedMode2.EvidenceInsufficient);
					text = readyModel2.Reason;
					coreModel515.State = (State5)1;
					coreModel515.Status = passedMode;
					break;
				}
				IReadOnlyList<EventIdModel> source;
				try
				{
					source = dictionaryEntry.ResolveEventIdModel(_xmlService3.ResolveEventIdModel(baselineModel.Baseline, _factory5(), canRunSmokeModel.GetNormalizedCoreIndexModelManager()), coreModel514.Core, "InterCoreSettling");
				}
				catch (Exception ex)
				{
					AppLogger.WarnString("[AmdCpuStability] WHEA settling read failed", ex);
					passedMode = PassedMode2.EvidenceInsufficient;
					text = "WheaSettlingReadFailed:" + ex.GetType().Name;
					coreModel515.State = (State5)1;
					coreModel515.Status = passedMode;
					break;
				}
				if (source.Any((EventIdModel eventIdModel11) => eventIdModel11.IsProcessorRelated))
				{
					passedMode = PassedMode2.WheaError;
					text = "ProcessorWheaDuringInterCoreSettling";
					coreModel515.State = (State5)1;
					coreModel515.Status = passedMode;
					break;
				}
			}
		}
		foreach (CoreModel6 item in readOnlyList.Skip(list.Count))
		{
			list.Add(new CoreModel5
			{
				Core = item.Core,
				State = (State5)0,
				RemainingStages = item.GetReadOnlyList().Select((NameModel9 nameModel912) => nameModel912.Name).ToArray(),
				AppliedCurveOptimizer = null
			});
		}
		if (passedMode == PassedMode2.Passed && list.Any(delegate(CoreModel5 coreModel513)
		{
			if (coreModel513.State == (State5)2)
			{
				PassedMode2? status = coreModel513.Status;
				return !((status.GetValueOrDefault() == PassedMode2.Passed) & status.HasValue);
			}
			return true;
		}))
		{
			passedMode = (cancellationToken.IsCancellationRequested ? PassedMode2.Cancelled : PassedMode2.EvidenceInsufficient);
		}
		CoresModel2 coresModel = new CoresModel2();
		coresModel.SetGuid(guid);
		coresModel.SetDateTime(dateTime);
		coresModel.SetDateTime2(_factory5());
		coresModel.Status = passedMode;
		coresModel.SetText3(text);
		coresModel.Cores = list;
		coresModel.SetValidationEnvironmentModel(validationEnvironmentModel);
		coresModel.SetNumber(baselineModel.GetNumber2());
		coresModel.SetEventModel3(dictionaryEntry.GetEventModel3());
		coresModel.SetFlag(!File.Exists(_activeSessionService.GetText()));
		CoresModel2 coresModel2 = coresModel;
		try
		{
			_activeSessionService.ApplyCoresModel2(coresModel2);
			coresModel2.SetFlagBoolean(enabled: true);
		}
		catch (Exception ex2)
		{
			coresModel2.Status = PassedMode2.EvidenceInsufficient;
			coresModel2.SetText3("BaselineEvidence:" + ex2.GetType().Name);
		}
		AppLogger.InfoInternal($"[AmdCpuStability] session={guid}; profile=AllCoreReadOnlyValidation; result={coresModel2.Status}; " + $"cores_passed={coresModel2.CreateInt32()}/{readOnlyList.Count}; stages_passed={coresModel2.CalculateValue2()}/{num}; " + $"duration_ms={coresModel2.GetTimeSpan().TotalMilliseconds:F0}; blocks={coresModel2.CreateInt64()}; " + $"mismatches={coresModel2.CreateInt323()}; whea_new={coresModel2.GetReadOnlyList().Count}; " + $"journal_cleared={coresModel2.GetFlag()}; evidence_stored={coresModel2.GetFlag2()}; hardware_writes=0");
		return coresModel2;
	}

	internal static async Task<ReadyModel> ResolveReadyModelAsync(Func<DateTimeManager2> selector, float amount, TimeSpan timeout, TimeSpan timeout2, Func<TimeSpan, CancellationToken, Task> selector2, CancellationToken cancellationToken)
	{
		int num = Math.Max(1, (int)Math.Ceiling(timeout.TotalMilliseconds / timeout2.TotalMilliseconds) + 1);
		float? num2 = null;
		float? num3 = null;
		float? num4 = null;
		int num5 = 0;
		for (int i = 0; i < num; i++)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				num4 = selector()?.GetNullable2();
				float? num6 = num2;
				if (!num6.HasValue)
				{
					num2 = num4;
				}
				if (num4.HasValue)
				{
					if (!(num4.Value > amount))
					{
						return ResolveReadyModel(enabled: true, flag: false, "BelowThreshold", num2, num4, TimeSpan.FromTicks(timeout2.Ticks * i));
					}
					num5 = ((num3.HasValue && num4.Value <= num3.Value + 0.2f) ? (num5 + 1) : 0);
					if (num5 < 2)
					{
						num3 = num4;
						if (i < num - 1)
						{
							try
							{
								await selector2(timeout2, cancellationToken);
							}
							catch (OperationCanceledException)
							{
								return ResolveReadyModel(enabled: false, flag: true, "Cancelled", num2, num4, TimeSpan.FromTicks(timeout2.Ticks * (i + 1)));
							}
						}
						continue;
					}
					return ResolveReadyModel(enabled: true, flag: false, "StableOrDecreasing", num2, num4, TimeSpan.FromTicks(timeout2.Ticks * i));
				}
				return ResolveReadyModel(enabled: false, flag: false, "SettlingTemperatureUnavailable", num2, num4, TimeSpan.FromTicks(timeout2.Ticks * i));
			}
			return ResolveReadyModel(enabled: false, flag: true, "Cancelled", num2, num4, TimeSpan.FromTicks(timeout2.Ticks * i));
		}
		return ResolveReadyModel(enabled: false, flag: false, "SettlingTimeout", num2, num4, timeout);
	}

	private static ReadyModel ResolveReadyModel(bool enabled, bool flag, string text2, float? amount3, float? amount4, TimeSpan timeout)
	{
		return new ReadyModel
		{
			Ready = enabled,
			Cancelled = flag,
			Reason = text2,
			InitialTemperatureCelsius = amount3,
			FinalTemperatureCelsius = amount4,
			Duration = timeout
		};
	}

	private static CoresModel2 ResolveCoresModel2(DateTime timestamp, PassedMode2 passedMode2, string text2)
	{
		CoresModel2 coresModel = new CoresModel2();
		coresModel.SetDateTime(timestamp);
		coresModel.SetDateTime2(DateTime.UtcNow);
		coresModel.Status = passedMode2;
		coresModel.SetText3(text2);
		coresModel.SetFlag(enabled: true);
		return coresModel;
	}

	private static void ApplyGuid(Guid id, NormalizedCoreIndexModel normalizedCoreIndexModel, NameModel9 nameModel9, WorkloadPerformanceModel workloadPerformanceModel)
	{
		int num = workloadPerformanceModel.WheaEvents.Count((EventIdModel eventIdModel18) => eventIdModel18.NormalizedCoreIndex == normalizedCoreIndexModel.NormalizedCoreIndex);
		int num2 = workloadPerformanceModel.WheaEvents.Count((EventIdModel eventIdModel19) => eventIdModel19.NormalizedCoreIndex.HasValue && eventIdModel19.NormalizedCoreIndex != normalizedCoreIndexModel.NormalizedCoreIndex);
		int num3 = workloadPerformanceModel.WheaEvents.Count((EventIdModel eventIdModel14) => !eventIdModel14.NormalizedCoreIndex.HasValue);
		string[] array = new string[46];
		object arg = id;
		object arg2 = normalizedCoreIndexModel.NormalizedCoreIndex;
		int? ccdIndex = normalizedCoreIndexModel.CcdIndex;
		object obj;
		if (ccdIndex.HasValue)
		{
			obj = ccdIndex.GetValueOrDefault().ToString();
			if (obj != null)
			{
				goto IL_00bf;
			}
		}
		obj = "-";
		goto IL_00bf;
		IL_038e:
		object obj2;
		array[27] = (string)obj2;
		array[28] = "; target_utilization=";
		array[29] = FormatTextSingle(workloadPerformanceModel.Telemetry?.AverageTargetUtilizationPercent);
		array[30] = "; target_utilization_source=";
		ExpectedSamplesModel telemetry = workloadPerformanceModel.Telemetry;
		object obj3;
		if (telemetry != null)
		{
			obj3 = telemetry.TargetUtilizationSource;
			if (obj3 != null)
			{
				goto IL_03e2;
			}
		}
		obj3 = "Unavailable";
		goto IL_03e2;
		IL_013a:
		object obj4;
		array[4] = (string)obj4;
		array[5] = "; lps=";
		array[6] = string.Join(",", normalizedCoreIndexModel.LogicalProcessors.Select((GroupModel groupModel15) => groupModel15.Label));
		array[7] = "; apics=";
		array[8] = string.Join(",", normalizedCoreIndexModel.LogicalProcessors.Select(delegate(GroupModel groupModel16)
		{
			uint? apicId = groupModel16.ApicId;
			object obj11;
			if (apicId.HasValue)
			{
				obj11 = apicId.GetValueOrDefault().ToString();
				if (obj11 != null)
				{
					goto IL_002c;
				}
			}
			obj11 = "-";
			goto IL_002c;
			IL_002c:
			return (string)obj11;
		}));
		array[9] = "; ";
		array[10] = $"stage={nameModel9.Name}; result={workloadPerformanceModel.Status}; blocks={workloadPerformanceModel.CalculationBlocksCompleted}; ";
		array[11] = $"mismatches={workloadPerformanceModel.CalculationErrorCount}; transitions={workloadPerformanceModel.TransitionCount}; ";
		array[12] = $"load_phases={workloadPerformanceModel.LoadPhaseCount}; idle_phases={workloadPerformanceModel.IdlePhaseCount}; ";
		array[13] = $"whea_target={num}; whea_other={num2}; whea_unknown={num3}; ";
		array[14] = "temp_max=";
		array[15] = FormatTextSingle(workloadPerformanceModel.Telemetry?.MaximumTemperatureCelsius);
		array[16] = "; load=";
		array[17] = FormatTextSingle(workloadPerformanceModel.Telemetry?.AverageLoadPercent);
		array[18] = "; clock_aggregate=";
		array[19] = FormatTextSingle(workloadPerformanceModel.Telemetry?.AverageEffectiveClockMhz);
		array[20] = "; clock_target=";
		array[21] = FormatTextSingle(workloadPerformanceModel.Telemetry?.AverageTargetEffectiveClockMhz);
		array[22] = "; clock_target_source=";
		ExpectedSamplesModel telemetry2 = workloadPerformanceModel.Telemetry;
		object obj5;
		if (telemetry2 != null)
		{
			obj5 = telemetry2.TargetEffectiveClockSource;
			if (obj5 != null)
			{
				goto IL_0338;
			}
		}
		obj5 = "Unavailable";
		goto IL_0338;
		IL_0338:
		array[23] = (string)obj5;
		array[24] = "; ";
		array[25] = $"target_activity_samples={workloadPerformanceModel.Telemetry?.TargetActivitySamples ?? 0}; ";
		array[26] = "target_activity_source=";
		ExpectedSamplesModel telemetry3 = workloadPerformanceModel.Telemetry;
		if (telemetry3 != null)
		{
			obj2 = telemetry3.TargetActivitySource;
			if (obj2 != null)
			{
				goto IL_038e;
			}
		}
		obj2 = "Unavailable";
		goto IL_038e;
		IL_03e2:
		array[31] = (string)obj3;
		array[32] = "; aggregate_temp_source=";
		ExpectedSamplesModel telemetry4 = workloadPerformanceModel.Telemetry;
		object obj6;
		if (telemetry4 != null)
		{
			obj6 = telemetry4.AggregateTemperatureSource;
			if (obj6 != null)
			{
				goto IL_040a;
			}
		}
		obj6 = "Unavailable";
		goto IL_040a;
		IL_00bf:
		array[0] = $"[AmdCpuStability] session={arg}; core={arg2}; ccd={obj}; ";
		array[1] = "core_in_ccd=";
		ccdIndex = normalizedCoreIndexModel.CoreIndexWithinCcd;
		object obj7;
		if (ccdIndex.HasValue)
		{
			obj7 = ccdIndex.GetValueOrDefault().ToString();
			if (obj7 != null)
			{
				goto IL_00ff;
			}
		}
		obj7 = "-";
		goto IL_00ff;
		IL_045a:
		object obj8;
		array[37] = (string)obj8;
		array[38] = "; ";
		array[39] = $"telemetry_generations={workloadPerformanceModel.Telemetry?.UniqueAggregateSnapshotGenerations ?? 0}; ";
		array[40] = $"aggregate_snapshot_samples={workloadPerformanceModel.Telemetry?.AggregateSnapshotSamples ?? 0}; ";
		array[41] = "max_age_ms=";
		ExpectedSamplesModel telemetry5 = workloadPerformanceModel.Telemetry;
		object obj9;
		if (telemetry5 != null)
		{
			double? maximumAggregateSnapshotAgeMilliseconds = telemetry5.MaximumAggregateSnapshotAgeMilliseconds;
			if (maximumAggregateSnapshotAgeMilliseconds.HasValue)
			{
				obj9 = maximumAggregateSnapshotAgeMilliseconds.GetValueOrDefault().ToString("F0");
				if (obj9 != null)
				{
					goto IL_04f8;
				}
			}
		}
		obj9 = "-";
		goto IL_04f8;
		IL_040a:
		array[33] = (string)obj6;
		array[34] = "; aggregate_load_source=";
		ExpectedSamplesModel telemetry6 = workloadPerformanceModel.Telemetry;
		object obj10;
		if (telemetry6 != null)
		{
			obj10 = telemetry6.AggregateLoadSource;
			if (obj10 != null)
			{
				goto IL_0432;
			}
		}
		obj10 = "Unavailable";
		goto IL_0432;
		IL_00ff:
		array[2] = (string)obj7;
		array[3] = "; smu_core=";
		ccdIndex = normalizedCoreIndexModel.SmuCoreSelector;
		if (ccdIndex.HasValue)
		{
			obj4 = ccdIndex.GetValueOrDefault().ToString();
			if (obj4 != null)
			{
				goto IL_013a;
			}
		}
		obj4 = "-";
		goto IL_013a;
		IL_04f8:
		array[42] = (string)obj9;
		array[43] = "; ";
		array[44] = $"stale_samples={workloadPerformanceModel.Telemetry?.StaleAggregateSnapshotSamples ?? 0}; ";
		array[45] = $"unavailable_samples={workloadPerformanceModel.Telemetry?.UnavailableAggregateSnapshotSamples ?? 0}; hardware_writes=0";
		AppLogger.InfoInternal(string.Concat(array));
		return;
		IL_0432:
		array[35] = (string)obj10;
		array[36] = "; aggregate_clock_source=";
		ExpectedSamplesModel telemetry7 = workloadPerformanceModel.Telemetry;
		if (telemetry7 != null)
		{
			obj8 = telemetry7.AggregateEffectiveClockSource;
			if (obj8 != null)
			{
				goto IL_045a;
			}
		}
		obj8 = "Unavailable";
		goto IL_045a;
	}

	private static void ApplyGuid2(Guid id, ValidationEnvironmentModel validationEnvironmentModel, int count2)
	{
		string[] obj = new string[17]
		{
			$"[AmdCpuStability] session={id}; environment=Windows; ",
			"windows=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		object obj2;
		if (validationEnvironmentModel != null)
		{
			obj2 = validationEnvironmentModel.WindowsProductName;
			if (obj2 != null)
			{
				goto IL_0039;
			}
		}
		obj2 = "Unknown";
		goto IL_0039;
		IL_0079:
		object obj3;
		obj[6] = (string)obj3;
		obj[7] = "; scheme=";
		object obj4;
		if (validationEnvironmentModel != null)
		{
			Guid? activePowerScheme = validationEnvironmentModel.ActivePowerScheme;
			if (activePowerScheme.HasValue)
			{
				obj4 = activePowerScheme.GetValueOrDefault().ToString("D");
				if (obj4 != null)
				{
					goto IL_00ba;
				}
			}
		}
		obj4 = "Unknown";
		goto IL_00ba;
		IL_0160:
		object obj5;
		obj[14] = (string)obj5;
		obj[15] = "; ";
		obj[16] = $"historical_processor_whea_count={count2}; hardware_writes=0";
		AppLogger.InfoInternal(string.Concat(obj));
		string[] obj6 = new string[14]
		{
			$"[AmdCpuStability] session={id}; ppm_min={FormatText(validationEnvironmentModel?.MinimumProcessorState)}; ",
			"ppm_max=",
			FormatText(validationEnvironmentModel?.MaximumProcessorState),
			"; boost_mode=",
			FormatText(validationEnvironmentModel?.BoostMode),
			"; epp=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		object obj7;
		if (validationEnvironmentModel != null)
		{
			obj7 = validationEnvironmentModel.EnergyPerformancePreference.Select(FormatText);
			if (obj7 != null)
			{
				goto IL_022f;
			}
		}
		obj7 = Array.Empty<string>();
		goto IL_022f;
		IL_0039:
		obj[2] = (string)obj2;
		obj[3] = "; version=";
		object obj8;
		if (validationEnvironmentModel != null)
		{
			obj8 = validationEnvironmentModel.WindowsDisplayVersion;
			if (obj8 != null)
			{
				goto IL_0059;
			}
		}
		obj8 = "Unknown";
		goto IL_0059;
		IL_022f:
		obj6[6] = string.Join(",", (IEnumerable<string>)obj7);
		obj6[7] = "; parking_min=";
		obj6[8] = FormatText(validationEnvironmentModel?.CoreParkingMinimum);
		obj6[9] = "; parking_max=";
		obj6[10] = FormatText(validationEnvironmentModel?.CoreParkingMaximum);
		obj6[11] = "; heterogeneous=";
		obj6[12] = FormatText(validationEnvironmentModel?.HeterogeneousPolicy);
		obj6[13] = "; source=PowrProf; hardware_writes=0";
		AppLogger.InfoInternal(string.Concat(obj6));
		return;
		IL_0116:
		object obj9;
		obj[12] = (string)obj9;
		obj[13] = "; process_throttled=";
		if (validationEnvironmentModel != null)
		{
			ExecutionSpeedControlledModel processPowerThrottling = validationEnvironmentModel.ProcessPowerThrottling;
			if (processPowerThrottling != null)
			{
				bool? executionSpeedThrottled = processPowerThrottling.ExecutionSpeedThrottled;
				if (executionSpeedThrottled.HasValue)
				{
					obj5 = executionSpeedThrottled.GetValueOrDefault().ToString();
					if (obj5 != null)
					{
						goto IL_0160;
					}
				}
			}
		}
		obj5 = "Unknown";
		goto IL_0160;
		IL_0059:
		obj[4] = (string)obj8;
		obj[5] = "; build=";
		if (validationEnvironmentModel != null)
		{
			obj3 = validationEnvironmentModel.WindowsBuild;
			if (obj3 != null)
			{
				goto IL_0079;
			}
		}
		obj3 = "Unknown";
		goto IL_0079;
		IL_00ba:
		obj[8] = (string)obj4;
		obj[9] = "; scheme_name=";
		obj[10] = FormatTextString(validationEnvironmentModel?.ActivePowerSchemeName);
		obj[11] = "; ac=";
		if (validationEnvironmentModel != null)
		{
			bool? executionSpeedThrottled = validationEnvironmentModel.IsAcPowered;
			if (executionSpeedThrottled.HasValue)
			{
				obj9 = executionSpeedThrottled.GetValueOrDefault().ToString();
				if (obj9 != null)
				{
					goto IL_0116;
				}
			}
		}
		obj9 = "Unknown";
		goto IL_0116;
	}

	private static string FormatText(StableIdModel2 stableIdModel2)
	{
		object obj;
		uint? acValue;
		if (stableIdModel2 != null)
		{
			if (!stableIdModel2.IsRelevant)
			{
				return "NotRelevant";
			}
			acValue = stableIdModel2.AcValue;
			if (acValue.HasValue)
			{
				obj = acValue.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_003c;
				}
			}
			obj = "Unknown";
			goto IL_003c;
		}
		return "Unknown";
		IL_003c:
		acValue = stableIdModel2.DcValue;
		object obj2;
		if (acValue.HasValue)
		{
			obj2 = acValue.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_006c;
			}
		}
		obj2 = "Unknown";
		goto IL_006c;
		IL_006c:
		return (string)obj + "/" + (string)obj2;
	}

	private static string FormatTextSingle(float? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString("F1");
	}

	private static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Replace(';', ',');
		}
		return "Unknown";
	}
}
