using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class AutoCoTelemetryService : IDisposable
{
	private readonly NormalizedCoreIndexModelManager __value;

	private readonly XmlService3 _xmlService3;

	private readonly ActiveSessionService _activeSessionService;

	private readonly Func<DateTimeManager2> _selector;

	private readonly Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> _factory2;

	private readonly Func<GroupModel, DateTimeManager5> _factory3;

	private readonly Func<SingleManager3> _factory4;

	private readonly TimeSpanManager4 _timeSpanManager4;

	private readonly Func<string> _factory5;

	private readonly Action _callback;

	private readonly Func<CancellationToken, Task> _factory6;

	private readonly Func<long> _factory7;

	private readonly ExceptionHandler _exceptionHandler;

	private string _text;

	internal AutoCoTelemetryService(NormalizedCoreIndexModelManager input, XmlService3 xmlService3 = null, ActiveSessionService activeSessionService = null, Func<DateTimeManager2> selector = null, Func<IReadOnlyList<GroupModel>, TimeSpanManager, CancellationToken, CancellationTokenSourceManager> selector2 = null, Func<GroupModel, DateTimeManager5> selector3 = null, Func<SingleManager3> selector4 = null, TimeSpanManager4 timeSpanManager4 = null, Func<string> selector5 = null, Action callback = null, ExceptionHandler exceptionHandler = null, Func<CancellationToken, Task> selector6 = null, Func<long> selector7 = null)
	{
		__value = input ?? throw new ArgumentNullException("topology");
		_xmlService3 = xmlService3;
		_activeSessionService = activeSessionService;
		_selector = selector;
		_factory2 = selector2;
		_factory3 = selector3;
		_factory4 = selector4;
		_timeSpanManager4 = timeSpanManager4;
		_factory5 = selector5;
		_callback = callback;
		_factory6 = selector6;
		_factory7 = selector7 ?? ((Func<long>)(() => SystemManagerService6.CalculateValue() * 1024L));
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
	}

	public void Dispose()
	{
		_callback?.Invoke();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	internal async Task<string> FormatTextAsync(CoreModel2 coreModel2, string text, CancellationToken cancellationToken)
	{
		_text = text;
		cancellationToken.ThrowIfCancellationRequested();
		if (_factory6 != null)
		{
			try
			{
				await _factory6(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (TimeoutException exception)
			{
				_exceptionHandler.RunActionString("[AmdAutoCo] Fresh telemetry unavailable before preflight", exception);
				return "FreshCpuTelemetryTimeout";
			}
		}
		string text2 = _factory5?.Invoke();
		if (text2 != null)
		{
			_exceptionHandler.RunActionString("[AmdCoFirstWrite] SessionId=" + coreModel2.GetGuid().ToString() + "; BootIdentity=" + text + "; phase=Preflight; workload_backend=Unavailable; reason=" + text2, null);
			return text2;
		}
		GroupModel groupModel = AmdTopologyHelper.ResolveGroupModel(__value, KindModel7.Create(coreModel2.Core.NormalizedCoreIndex, (ThreadMode)0)).First();
		_factory3?.Invoke(groupModel);
		await Task.Delay(new TimeSpanManager().GetTimeSpan2(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		DateTimeManager5 dateTimeManager = ResolveDateTimeManager5(groupModel);
		DateTimeManager2 dateTimeManager2 = WorkerStopTimeoutService.ResolveDateTimeManager22(_selector?.Invoke(), TimeSpanManager._duration);
		SingleManager3 singleManager = _factory4?.Invoke();
		object obj;
		if (dateTimeManager2 != null && !dateTimeManager2.GetFlag() && dateTimeManager2.GetNullable2().HasValue && dateTimeManager2.GetNullable().HasValue && dateTimeManager2.GetNullable3().HasValue)
		{
			int num;
			if (singleManager == null)
			{
				num = 1;
			}
			else
			{
				singleManager.GetSingle2();
				num = 0;
			}
			obj = ((num != 0) ? "ThermalLimitUnavailable" : ((dateTimeManager2.GetNullable2().Value >= singleManager.GetSingle2()) ? "TemperatureAlreadyAboveHardAbort" : ((dateTimeManager == null || !dateTimeManager.GetNullable().HasValue) ? "RequiredTargetTelemetryUnavailable" : null)));
		}
		else
		{
			obj = "RequiredAggregateTelemetryUnavailableOrStale";
		}
		string text3 = (string)obj;
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj2 = new string[10]
		{
			$"[AmdCoFirstWrite] SessionId={coreModel2.GetGuid()}; BootIdentity={text}; phase=Preflight; ",
			"required=temperature,load,clock,target_clock,target_activity; reason=",
			text3 ?? "Ready",
			"; ",
			null,
			null,
			null,
			null,
			null,
			null
		};
		object arg = dateTimeManager2?.GetNullable2().HasValue ?? false;
		object obj3;
		if (dateTimeManager2 != null)
		{
			obj3 = dateTimeManager2.GetText2();
			if (obj3 != null)
			{
				goto IL_0378;
			}
		}
		obj3 = "Unavailable";
		goto IL_0378;
		IL_03b3:
		object arg2;
		object obj4;
		obj2[5] = $"load_valid={arg2}; load_source={obj4}; ";
		object arg3 = dateTimeManager2?.GetNullable3().HasValue ?? false;
		object obj5;
		if (dateTimeManager2 != null)
		{
			obj5 = dateTimeManager2.GetText3();
			if (obj5 != null)
			{
				goto IL_03ee;
			}
		}
		obj5 = "Unavailable";
		goto IL_03ee;
		IL_0433:
		object obj6;
		obj2[7] = $"age_ms={obj6}; generation={dateTimeManager2?.GetNullable9()}; ";
		object arg4 = dateTimeManager?.GetNullable().HasValue ?? false;
		object obj7;
		if (dateTimeManager != null)
		{
			obj7 = dateTimeManager.GetText3();
			if (obj7 != null)
			{
				goto IL_0488;
			}
		}
		obj7 = "Unavailable";
		goto IL_0488;
		IL_0378:
		obj2[4] = $"temperature_valid={arg}; temperature_source={obj3}; ";
		arg2 = dateTimeManager2?.GetNullable().HasValue ?? false;
		if (dateTimeManager2 != null)
		{
			obj4 = dateTimeManager2.GetText();
			if (obj4 != null)
			{
				goto IL_03b3;
			}
		}
		obj4 = "Unavailable";
		goto IL_03b3;
		IL_04c5:
		object arg5;
		object obj8;
		obj2[9] = $"target_activity_valid={arg5}; target_reason={obj8}; hard_c={singleManager?.GetSingle2()}";
		exceptionHandler.RunAction(string.Concat(obj2));
		return text3;
		IL_0488:
		obj2[8] = $"target_clock_valid={arg4}; target_source={obj7}; ";
		arg5 = dateTimeManager?.GetNullable7().HasValue ?? false;
		if (dateTimeManager != null)
		{
			obj8 = dateTimeManager.GetText7();
			if (obj8 != null)
			{
				goto IL_04c5;
			}
		}
		obj8 = "none";
		goto IL_04c5;
		IL_03ee:
		obj2[6] = $"clock_valid={arg3}; clock_source={obj5}; ";
		if (dateTimeManager2 != null)
		{
			double? nullable = dateTimeManager2.GetNullable11();
			if (nullable.HasValue)
			{
				obj6 = nullable.GetValueOrDefault().ToString("F0");
				if (obj6 != null)
				{
					goto IL_0433;
				}
			}
		}
		obj6 = "unknown";
		goto IL_0433;
	}

	internal async Task<UnknownFirmwareOrRuntimeStateModeManager> ResolveUnknownFirmwareOrRuntimeStateModeManagerAsync(CoreModel2 coreModel2, CancellationToken cancellationToken)
	{
		ClassificationModel classificationModel = await ResolveClassificationModelAsync(coreModel2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		UnknownFirmwareOrRuntimeStateModeManager unknownFirmwareOrRuntimeStateModeManager = new UnknownFirmwareOrRuntimeStateModeManager();
		unknownFirmwareOrRuntimeStateModeManager.SetUnknownFirmwareOrRuntimeStateMode(UnknownFirmwareOrRuntimeStateMode.RuntimeValidationOnly);
		unknownFirmwareOrRuntimeStateModeManager.SetFlag(enabled: false);
		unknownFirmwareOrRuntimeStateModeManager.SetText($"RuntimeValidation={classificationModel.Status}; {classificationModel.Reason}; AbsoluteCoEffectUnverified");
		return unknownFirmwareOrRuntimeStateModeManager;
	}

	internal static int CalculateValue(int value, int count, string text2, bool flag3)
	{
		uint num = (uint)value ^ (flag3 ? 2776578349u : 380898435u);
		num = (num ^ (uint)count) * 16777619;
		string text3 = text2 ?? string.Empty;
		foreach (char c in text3)
		{
			num = (num ^ c) * 16777619;
		}
		return (int)(num | 1);
	}

	private DateTimeManager5 ResolveDateTimeManager5(GroupModel groupModel)
	{
		DateTimeManager5 dateTimeManager = _factory3?.Invoke(groupModel);
		if (dateTimeManager != null && !(DateTime.UtcNow - dateTimeManager.GetDateTime() > TimeSpanManager._duration))
		{
			return dateTimeManager;
		}
		return null;
	}

	private async Task<WorkloadPerformanceModel> ResolveWorkloadPerformanceModelAsync(CoreModel2 coreModel2, NameModel9 nameModel9, CancellationToken cancellationToken, NormalizedCoreIndexModelManager input3)
	{
		bool isEnabled2 = coreModel2.GetLegacyMode() != 0 && !nameModel9.GetTimeSpanManager().GetFlag() && nameModel9.GetKindModel7().Kind != WholeCpuMode.WholeCpu;
		int val = __value.GetReadOnlyList().Sum((NormalizedCoreIndexModel normalizedCore18) => normalizedCore18.LogicalProcessors.Count);
		IReadOnlyList<GroupModel> readOnlyList = AmdTopologyHelper.ResolveGroupModel(input3 ?? __value, nameModel9.GetKindModel7());
		int count5 = readOnlyList.Count;
		float num = coreModel2.GetAlgorithmVersionModel()?.Amount2 ?? 15f;
		double amount2 = 100.0 * (double)count5 / (double)Math.Max(1, val) + (double)num;
		int num2 = coreModel2.GetAlgorithmVersionModel()?.Count3 ?? 2;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		while (true)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = $"session={coreModel2.GetGuid()}; stage={nameModel9.Name}; attempt={num5}; " + "targets=" + string.Join(",", readOnlyList.Select((GroupModel groupModel19) => groupModel19.Label));
			if (isEnabled2 && _selector != null)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				while (true)
				{
					DateTimeManager2 dateTimeManager = _selector();
					if (dateTimeManager == null || !(dateTimeManager.GetNullable() > num) || !(stopwatch.Elapsed < TimeSpan.FromSeconds(3.0)))
					{
						break;
					}
					coreModel2.GetAction()?.Invoke("WaitingQuiet");
					await Task.Delay(250, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				float? num6 = _selector()?.GetNullable();
				if (num6 > num)
				{
					bool flag = num4 < num2;
					_exceptionHandler.RunAction($"[AutoCoInterference] {text}; phase=WaitingQuiet; load_percent={num6}; " + $"limit_percent={num}; waited_ms={stopwatch.Elapsed.TotalMilliseconds:F0}; " + $"retries_used={num4}; retry_limit={num2}; retry={flag}; process_attribution=Unavailable");
					if (!flag)
					{
						break;
					}
					num4++;
					goto IL_0a7c;
				}
			}
			if (_factory6 != null)
			{
				try
				{
					await _factory6(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (TimeoutException exception)
				{
					_exceptionHandler.RunActionString("[AutoCoTelemetry] No fresh sample before stage=" + nameModel9.Name, exception);
					return new WorkloadPerformanceModel
					{
						Status = PassedMode2.TelemetryInsufficient,
						Failure = "FreshCpuTelemetryTimeout",
						WorkloadStage = nameModel9.Name
					};
				}
			}
			if (_text != null && nameModel9.GetKindModel7().Kind != 0 && _factory3 != null && readOnlyList.Count > 0)
			{
				try
				{
					DateTimeManager5 dateTimeManager2 = _factory3(readOnlyList[0]);
					ExceptionHandler exceptionHandler = _exceptionHandler;
					string[] obj = new string[7] { "[AutoCoTelemetry] ", text, "; phase=Prime; reason=", null, null, null, null };
					object obj2;
					if (dateTimeManager2 != null)
					{
						obj2 = dateTimeManager2.GetText7();
						if (obj2 != null)
						{
							goto IL_0c3e;
						}
					}
					obj2 = ((dateTimeManager2 == null) ? "NullSample" : "Ready");
					goto IL_0c3e;
					IL_0c3e:
					obj[3] = (string)obj2;
					obj[4] = "; ";
					obj[5] = $"source={dateTimeManager2?.GetText3()}; interval_ms={dateTimeManager2?.GetNullable4()}; ";
					obj[6] = $"wait_ms={nameModel9.GetTimeSpanManager().GetTimeSpan2().TotalMilliseconds}; counted_as_evidence=false";
					exceptionHandler.RunAction(string.Concat(obj));
					await Task.Delay(nameModel9.GetTimeSpanManager().GetTimeSpan2(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception ex2)
				{
					_exceptionHandler.RunActionString("[AutoCoTelemetry] " + text + "; phase=Prime; result=Failed; reason=" + ex2.GetType().Name, ex2);
					return new WorkloadPerformanceModel
					{
						Status = PassedMode2.TelemetryInsufficient,
						Failure = "TargetTelemetryPrime:" + ex2.GetType().Name,
						WorkloadStage = nameModel9.Name
					};
				}
			}
			bool isEnabled = false;
			int count2 = 0;
			int count = 0;
			float amount = 0f;
			int count3 = 0;
			int count4 = 0;
			CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			try
			{
				coreModel2.GetAction()?.Invoke(nameModel9.Name);
				WorkloadPerformanceModel workloadPerformanceModel = await new WorkerStopTimeoutService(input3 ?? __value, _xmlService3, (_selector != null || _text != null) ? ((Func<DateTimeManager2>)delegate
				{
					DateTimeManager2 dateTimeManager4 = _selector?.Invoke();
					amount = Math.Max(amount, (dateTimeManager4?.GetNullable()).GetValueOrDefault());
					if (isEnabled2 && (double?)dateTimeManager4?.GetNullable() > amount2 && !dateTimeManager4.GetFlag())
					{
						count = Math.Max(count, ++count2);
						if (count2 >= 3 && !isEnabled)
						{
							isEnabled = true;
							_exceptionHandler.RunAction($"[AutoCoInterference] {text}; phase=Active; load_percent={dateTimeManager4.GetNullable()}; " + $"limit_percent={amount2}; consecutive_samples={count2}; " + $"snapshot_age_ms={dateTimeManager4.GetNullable11()}; action=CancelStage; process_attribution=Unavailable");
							cts.Cancel();
						}
					}
					else
					{
						count2 = 0;
					}
					object obj3 = dateTimeManager4;
					if (obj3 == null)
					{
						if (_text != null)
						{
							DateTimeManager2 dateTimeManager5 = new DateTimeManager2();
							dateTimeManager5.SetDateTime(DateTime.UtcNow);
							return dateTimeManager5;
						}
						obj3 = null;
					}
					return (DateTimeManager2)obj3;
				}) : null, _factory2, null, _activeSessionService, null, (_factory3 == null) ? null : ((Func<GroupModel, DateTimeManager5>)delegate(GroupModel groupModel5)
				{
					count3++;
					DateTimeManager5 dateTimeManager3 = _factory3?.Invoke(groupModel5);
					double? num7 = ((dateTimeManager3 == null) ? null : new double?((DateTime.UtcNow - dateTimeManager3.GetDateTime()).TotalMilliseconds));
					bool flag4 = _text != null && num7 > TimeSpanManager._duration.TotalMilliseconds;
					string text2 = ((dateTimeManager3 == null) ? "NullSample" : (flag4 ? "StaleTargetSample" : ((!dateTimeManager3.GetNullable().HasValue) ? (dateTimeManager3.GetText7() ?? "TargetClockMissing") : ((dateTimeManager3.GetNullable7().HasValue || !(dateTimeManager3.GetText3() != "PawnIOReadOnlyAperf")) ? null : (dateTimeManager3.GetText7() ?? "TargetActivityMissing")))));
					if (text2 != null)
					{
						count4++;
						if (count4 <= 3)
						{
							_exceptionHandler.RunAction($"[AutoCoTelemetry] {text}; phase=SampleGap; sample_index={count3}; " + "target=" + groupModel5.Label + "; reason=" + text2 + "; source=" + dateTimeManager3?.GetText3() + "; " + $"age_ms={num7}; interval_ms={dateTimeManager3?.GetNullable4()}; " + $"effective_mhz={dateTimeManager3?.GetNullable()}; activity={dateTimeManager3?.GetNullable7()}");
						}
					}
					return (!flag4) ? dateTimeManager3 : null;
				}), delegate(IReadOnlyList<GroupModel> items14)
				{
					coreModel2.GetAction2()?.Invoke(nameModel9.Name, __value.GetReadOnlyList().Where((NormalizedCoreIndexModel normalizedCore7) => normalizedCore7.LogicalProcessors.Any((GroupModel groupModel8) => items14.Any((GroupModel groupModel2) => groupModel2.Group == groupModel8.Group && groupModel2.Index == groupModel8.Index))).Select((NormalizedCoreIndexModel normalizedCore20) => normalizedCore20.NormalizedCoreIndex)
						.ToArray());
				}).RunSynchronizedAsync(nameModel9.GetKindModel7(), nameModel9.GetTimeSpanManager(), cts.Token, null).ConfigureAwait(continueOnCapturedContext: false);
				_exceptionHandler.RunAction($"[AutoCoTelemetry] {text}; phase=Summary; engine_result={workloadPerformanceModel.Status}; " + string.Format("reason={0}; target_reads={1}; target_gaps={2}; ", workloadPerformanceModel.Failure ?? "none", count3, count4) + "verification=" + (FormatText(nameModel9, workloadPerformanceModel.Telemetry) ?? "Complete") + "; " + $"peak_load_percent={amount}; active_limit_percent={amount2}; max_noisy_samples={count}; " + $"telemetry_retries={num3}; interference_retries={num4}; retry_limit={num2}");
				if (_text == null || workloadPerformanceModel.Status != 0 || IsValidNameModel9(nameModel9, workloadPerformanceModel.Telemetry) || cancellationToken.IsCancellationRequested)
				{
					goto IL_06b6;
				}
				ExpectedSamplesModel telemetry = workloadPerformanceModel.Telemetry;
				_exceptionHandler.RunAction($"[AutoCoTelemetry] stage={nameModel9.Name}; attempt={num5}; result=Inconclusive; " + $"samples={telemetry?.CapturedSamples}; temperature_good={telemetry?.TemperatureSamples}; " + $"load_good={telemetry?.LoadSamples}; clock_good={telemetry?.ClockSamples}; " + $"target_clock_good={telemetry?.TargetClockSamples}; target_activity_available={telemetry?.TargetActivityMeasurementSamples}; " + $"target_activity_observed={telemetry?.TargetActivitySamples}; " + $"session={coreModel2.GetGuid()}; reason={FormatText(nameModel9, telemetry)}; " + $"retries_used={num3}; retry_limit={num2}; retry={num3 < num2}");
				if (num3 >= num2)
				{
					goto IL_06b6;
				}
				num3++;
				goto end_IL_01ce;
				IL_06b6:
				bool flag2;
				if (!(flag2 = !isEnabled || cancellationToken.IsCancellationRequested))
				{
					PassedMode2 status = workloadPerformanceModel.Status;
					bool flag3 = ((status == PassedMode2.Passed || status == PassedMode2.Cancelled) ? true : false);
					flag2 = !flag3;
				}
				if (flag2)
				{
					return workloadPerformanceModel;
				}
				_exceptionHandler.RunAction($"[AutoCoInterference] {text}; result=Inconclusive; retries_used={num4}; " + $"retry_limit={num2}; retry={num4 < num2}");
				if (num4 >= num2)
				{
					return new WorkloadPerformanceModel
					{
						Status = PassedMode2.EvidenceInsufficient,
						Failure = "ExternalInterference",
						WorkloadStage = nameModel9.Name
					};
				}
				num4++;
				end_IL_01ce:;
			}
			finally
			{
				if (cts != null)
				{
					((IDisposable)cts).Dispose();
				}
			}
			goto IL_0a7c;
			IL_0a7c:
			num5++;
		}
		return new WorkloadPerformanceModel
		{
			Status = PassedMode2.EvidenceInsufficient,
			Failure = "ExternalInterference",
			WorkloadStage = nameModel9.Name
		};
	}

	internal async Task<ClassificationModel> ResolveClassificationModelAsync(CoreModel2 coreModel2, CancellationToken cancellationToken)
	{
		if (coreModel2?.Core == null)
		{
			throw new ArgumentNullException("request");
		}
		if (coreModel2.GetLegacyMode() != LegacyMode.Probation)
		{
			XmlService3 xmlService = _xmlService3 ?? new XmlService3();
			if (coreModel2.GetCoreItem16() != null)
			{
				CoreItem16 coreItem = coreModel2.GetCoreItem16();
				if (coreItem.GetDateTimeEntry() == null)
				{
					coreItem.SetDateTimeEntry(xmlService.GetDateTimeEntry());
				}
			}
			SingleManager3 singleManager = _factory4?.Invoke();
			AmdAutoCoOptionManager amdAutoCoOptionManager = HighBoostHelper.ResolveAmdAutoCoOptionManager(coreModel2.GetFlag2() ? ((AmdAutoCoOption)3) : coreModel2.GetAmdAutoCoOption(), coreModel2.Core.NormalizedCoreIndex, singleManager?.GetSingle(), singleManager?.GetSingle2(), _timeSpanManager4, coreModel2.GetAlgorithmVersionModel(), coreModel2.GetAlgorithmVersionModel() != null && coreModel2.GetFlag(), coreModel2.GetLegacyMode(), coreModel2.GetNumber2());
			Dictionary<NameModel9, NormalizedCoreIndexModelManager> dictionary = new Dictionary<NameModel9, NormalizedCoreIndexModelManager>();
			LegacyMode legacyMode = coreModel2.GetLegacyMode();
			if ((legacyMode == LegacyMode.RangeFloorValidation || (uint)(legacyMode - 15) <= 2u || (uint)(legacyMode - 19) <= 1u) ? true : false)
			{
				amdAutoCoOptionManager = HighBoostHelper.ResolveAmdAutoCoOptionManager2(__value, coreModel2, singleManager?.GetSingle(), singleManager?.GetSingle2(), _timeSpanManager4, _factory7());
			}
			legacyMode = coreModel2.GetLegacyMode();
			if ((uint)(legacyMode - 10) <= 3u)
			{
				amdAutoCoOptionManager = HighBoostHelper.ResolveAmdAutoCoOptionManagerNormalizedCoreIndexModelManager(__value, coreModel2, singleManager?.GetSingle(), singleManager?.GetSingle2(), _timeSpanManager4, (coreModel2.GetLegacyMode() == LegacyMode.MemoryValidation) ? new long?(_factory7()) : null);
			}
			MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService = amdAutoCoOptionManager.GetMemoryCacheMappingIncompleteService();
			if (memoryCacheMappingIncompleteService != null)
			{
				_exceptionHandler.RunAction($"[AutoCoMemory] phase={coreModel2.GetLegacyMode()}; small_kib={memoryCacheMappingIncompleteService.GetNumber()}; medium_kib={memoryCacheMappingIncompleteService.GetNumber2()}; " + $"beyond_cache_kib={memoryCacheMappingIncompleteService.GetNumber3()}; peak_buffer_kib={memoryCacheMappingIncompleteService.GetNumber4()}; " + string.Format("available_kib={0}; budget_kib={1}; reason={2}", memoryCacheMappingIncompleteService.GetNumber5(), memoryCacheMappingIncompleteService.GetNumber6(), memoryCacheMappingIncompleteService.GetText() ?? "Ready"));
				if (memoryCacheMappingIncompleteService.GetText() != null)
				{
					return new ClassificationModel
					{
						Classification = PassedMode.InfrastructureFailure,
						Status = PassedMode2.TelemetryInsufficient,
						Reason = memoryCacheMappingIncompleteService.GetText()
					};
				}
			}
			foreach (NameModel9 nameModel922 in amdAutoCoOptionManager.GetReadOnlyList().Where((NameModel9 nameModel921) => nameModel921.GetReadOnlyList() != null))
			{
				NameModel9 key = nameModel922;
				NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = new NormalizedCoreIndexModelManager();
				normalizedCoreIndexModelManager.SetFlag(__value.GetFlag());
				normalizedCoreIndexModelManager.SetTextString(__value.GetText2());
				normalizedCoreIndexModelManager.SetNormalizedCoreIndexModel(__value.GetReadOnlyList().Where((NormalizedCoreIndexModel normalizedCore31) => nameModel922.GetReadOnlyList().Contains(normalizedCore31.NormalizedCoreIndex)).ToArray());
				dictionary[key] = normalizedCoreIndexModelManager;
			}
			if (coreModel2.GetLegacyMode() == LegacyMode.FinalVectorValidation && (coreModel2.GetAlgorithmVersionModel()?.ConservativeRepeat ?? false) && __value.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore22) => normalizedCore22.CcdIndex).Distinct()
				.Count() > 1)
			{
				List<NameModel9> list = amdAutoCoOptionManager.GetReadOnlyList().ToList();
				foreach (IGrouping<int?, NormalizedCoreIndexModel> item in __value.GetReadOnlyList().GroupBy((NormalizedCoreIndexModel normalizedCore23) => normalizedCore23.CcdIndex))
				{
					NameModel9 nameModel923 = new NameModel9();
					nameModel923.Name = "FinalCcdMixed";
					nameModel923.SetKindModel7(KindModel7.GetInstance());
					TimeSpanManager timeSpanManager = new TimeSpanManager();
					timeSpanManager.SetText("FinalCcdMixed");
					timeSpanManager.SetIntegerMode(IntegerMode.Mixed);
					timeSpanManager.SetTimeSpan(TimeSpan.FromSeconds(coreModel2.GetAlgorithmVersionModel().FinalPerCoreSeconds));
					timeSpanManager.SetSingle2(amdAutoCoOptionManager.GetReadOnlyList()[0].GetTimeSpanManager().GetNullable2());
					timeSpanManager.SetSingle(amdAutoCoOptionManager.GetReadOnlyList()[0].GetTimeSpanManager().GetNullable());
					nameModel923.SetTimeSpanManager(timeSpanManager);
					NameModel9 nameModel924 = nameModel923;
					list.Add(nameModel924);
					NormalizedCoreIndexModelManager normalizedCoreIndexModelManager2 = new NormalizedCoreIndexModelManager();
					normalizedCoreIndexModelManager2.SetFlag(__value.GetFlag());
					normalizedCoreIndexModelManager2.SetTextString(__value.GetText2());
					normalizedCoreIndexModelManager2.SetNormalizedCoreIndexModel(item.ToArray());
					dictionary[nameModel924] = normalizedCoreIndexModelManager2;
				}
				AmdAutoCoOptionManager amdAutoCoOptionManager2 = new AmdAutoCoOptionManager();
				amdAutoCoOptionManager2.SetAmdAutoCoOption(amdAutoCoOptionManager.GetAmdAutoCoOption());
				amdAutoCoOptionManager2.SetNameModel9(list);
				amdAutoCoOptionManager2.SetText(AmdAutoCoOptionManager.FormatText(list));
				amdAutoCoOptionManager = amdAutoCoOptionManager2;
			}
			bool flag;
			if (!(flag = coreModel2.GetFlag() || coreModel2.GetFlag2()))
			{
				legacyMode = coreModel2.GetLegacyMode();
				bool flag2 = (((uint)(legacyMode - 7) <= 1u || (uint)(legacyMode - 11) <= 2u) ? true : false);
				flag = flag2;
			}
			bool flag3 = flag;
			foreach (NameModel9 readOnly in amdAutoCoOptionManager.GetReadOnlyList())
			{
				readOnly.GetTimeSpanManager().SetNumberInt32(CalculateValue(coreModel2.GetNumber(), coreModel2.GetNumber2(), readOnly.Name, flag3));
			}
			AmdAutoCoOptionManager amdAutoCoOptionManager3 = new AmdAutoCoOptionManager();
			amdAutoCoOptionManager3.SetAmdAutoCoOption(amdAutoCoOptionManager.GetAmdAutoCoOption());
			amdAutoCoOptionManager3.SetNameModel9(amdAutoCoOptionManager.GetReadOnlyList());
			amdAutoCoOptionManager3.SetText(AmdAutoCoOptionManager.FormatText(amdAutoCoOptionManager.GetReadOnlyList()));
			amdAutoCoOptionManager = amdAutoCoOptionManager3;
			List<WorkloadPerformanceModel> list2 = new List<WorkloadPerformanceModel>();
			foreach (NameModel9 readOnly2 in amdAutoCoOptionManager.GetReadOnlyList())
			{
				if (cancellationToken.IsCancellationRequested)
				{
					break;
				}
				if (readOnly2.GetTimeSpan() > TimeSpan.Zero)
				{
					coreModel2.GetAction()?.Invoke("LoadToIdle");
					await Task.Delay(readOnly2.GetTimeSpan(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				NormalizedCoreIndexModelManager value;
				WorkloadPerformanceModel workloadPerformanceModel = await ResolveWorkloadPerformanceModelAsync(coreModel2, readOnly2, cancellationToken, dictionary.TryGetValue(readOnly2, out value) ? value : null);
				if (coreModel2.Validate() || coreModel2.GetLegacyMode() == LegacyMode.RangeFloorValidation)
				{
					_exceptionHandler.RunAction($"[AutoCoValidation] phase={coreModel2.GetLegacyMode()}; stage={readOnly2.Name}; seed={readOnly2.GetTimeSpanManager().GetSeed()}; " + string.Format("physical_cores={0}; scheduler={1}; ", string.Join(",", readOnly2.GetReadOnlyList() ?? Array.Empty<int>()), readOnly2.GetTimeSpanManager().GetFlag()) + $"working_set_kib={readOnly2.GetTimeSpanManager().GetWorkingSetKib()}; result={workloadPerformanceModel.Status}; errors={workloadPerformanceModel.CalculationErrorCount}");
				}
				UInt32Entry2 uInt32Entry = coreModel2.GetUInt32Entry2();
				if (uInt32Entry == null || uInt32Entry.Validate())
				{
					if (coreModel2.GetCoreItem16()?.GetDateTimeEntry() == null || xmlService.ResolveEventIdModel(coreModel2.GetCoreItem16().GetDateTimeEntry(), DateTime.UtcNow, __value).Count <= 0)
					{
						list2.Add(workloadPerformanceModel);
						if (_text != null)
						{
							ExpectedSamplesModel telemetry = workloadPerformanceModel.Telemetry;
							_exceptionHandler.RunAction($"[AmdCoFirstWrite] SessionId={coreModel2.GetGuid()}; BootIdentity={_text}; phase=VerificationStage; " + string.Format("stage={0}; engine_result={1}; reason={2}; ", workloadPerformanceModel.WorkloadStage, workloadPerformanceModel.Status, workloadPerformanceModel.Failure ?? "none") + $"samples={telemetry?.CapturedSamples}; temperature_good={telemetry?.TemperatureSamples}; load_good={telemetry?.LoadSamples}; clock_good={telemetry?.ClockSamples}; " + "temperature_source=" + telemetry?.AggregateTemperatureSource + "; load_source=" + telemetry?.AggregateLoadSource + "; clock_source=" + telemetry?.AggregateEffectiveClockSource + "; " + $"target_clock_good={telemetry?.TargetClockSamples}; target_activity_available={telemetry?.TargetActivityMeasurementSamples}; " + $"target_activity_observed={telemetry?.TargetActivitySamples}; target_source={telemetry?.TargetEffectiveClockSource}; " + $"max_age_ms={telemetry?.MaximumAggregateSnapshotAgeMilliseconds}; generations={telemetry?.UniqueAggregateSnapshotGenerations}; " + $"stale={telemetry?.StaleAggregateSnapshotSamples}; unavailable={telemetry?.UnavailableAggregateSnapshotSamples}; " + $"temp_max={telemetry?.MaximumTemperatureCelsius}; soft_reached={telemetry?.SoftTemperatureThresholdReached}; hard_c={singleManager?.GetSingle2()}; " + $"blocks={workloadPerformanceModel.CalculationBlocksCompleted}; calculation_errors={workloadPerformanceModel.CalculationErrorCount}; " + string.Format("whea_available={0}; whea_new={1}; whea_failure={2}", workloadPerformanceModel.WheaMonitoringAvailable, workloadPerformanceModel.WheaEvents.Count, workloadPerformanceModel.WheaMonitoringFailure ?? "none"));
							if (workloadPerformanceModel.Status == PassedMode2.Passed && !IsValidNameModel9(readOnly2, telemetry))
							{
								return new ClassificationModel
								{
									Status = PassedMode2.TelemetryInsufficient,
									Classification = PassedMode.InfrastructureFailure,
									Reason = "Required aggregate or target telemetry lost during verification: " + FormatText(readOnly2, telemetry),
									WorkloadStage = readOnly2.Name
								};
							}
						}
						if (workloadPerformanceModel.Status != 0)
						{
							break;
						}
						continue;
					}
					return new ClassificationModel
					{
						Classification = PassedMode.SystemInstabilityAmbiguous,
						Status = PassedMode2.WheaError,
						Reason = "WholeVectorWhea",
						WorkloadStage = readOnly2.Name
					};
				}
				return new ClassificationModel
				{
					Classification = PassedMode.CandidateInstability,
					Status = PassedMode2.CalculationMismatch,
					Reason = "DataCorruptionDetected:PersistentCanary",
					WorkloadStage = readOnly2.Name
				};
			}
			return ClassificationModelHelper.ResolveClassificationModel(amdAutoCoOptionManager, list2, coreModel2, cancellationToken.IsCancellationRequested, __value);
		}
		return await ResolveClassificationModelAsyncCoreModel2(coreModel2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static bool IsValidNameModel9(NameModel9 nameModel9, ExpectedSamplesModel expectedSamplesModel)
	{
		return FormatText(nameModel9, expectedSamplesModel) == null;
	}

	private static string FormatText(NameModel9 nameModel9, ExpectedSamplesModel expectedSamplesModel)
	{
		if (expectedSamplesModel != null && expectedSamplesModel.CapturedSamples > 0)
		{
			int capturedSamples = expectedSamplesModel.CapturedSamples;
			List<string> list = new List<string>();
			if (expectedSamplesModel.TemperatureSamples != capturedSamples)
			{
				list.Add($"Temperature={expectedSamplesModel.TemperatureSamples}/{capturedSamples}");
			}
			if (expectedSamplesModel.LoadSamples != capturedSamples)
			{
				list.Add($"Load={expectedSamplesModel.LoadSamples}/{capturedSamples}");
			}
			if (expectedSamplesModel.ClockSamples != capturedSamples)
			{
				list.Add($"Clock={expectedSamplesModel.ClockSamples}/{capturedSamples}");
			}
			if (nameModel9.GetKindModel7().Kind != 0)
			{
				if (expectedSamplesModel.TargetClockSamples != capturedSamples)
				{
					list.Add($"TargetClock={expectedSamplesModel.TargetClockSamples}/{capturedSamples}");
				}
				if (expectedSamplesModel.TargetActivityMeasurementSamples != capturedSamples)
				{
					list.Add($"TargetActivityMeasurement={expectedSamplesModel.TargetActivityMeasurementSamples}/{capturedSamples}");
				}
				if (expectedSamplesModel.TargetActivitySamples <= 0)
				{
					list.Add("NoObservedTargetActivity");
				}
			}
			if (list.Count != 0)
			{
				return string.Join(",", list);
			}
			return null;
		}
		return "NoSamples";
	}

	private async Task<ClassificationModel> ResolveClassificationModelAsyncCoreModel2(CoreModel2 coreModel2, CancellationToken cancellationToken)
	{
		XmlService3 xmlService = _xmlService3 ?? new XmlService3();
		BaselineModel baselineModel = xmlService.GetBaselineModel();
		if (!baselineModel.Validate())
		{
			return new ClassificationModel
			{
				Classification = PassedMode.InfrastructureFailure,
				Reason = "ProbationTelemetryUnavailable"
			};
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		string text = AmdCpuStabilityHelper.QueryWmi();
		while (stopwatch.Elapsed < (_timeSpanManager4?.GetTimeSpan3() ?? TimeSpan.FromSeconds((coreModel2.GetAlgorithmVersionModel() ?? new AlgorithmVersionModel()).Count6)))
		{
			cancellationToken.ThrowIfCancellationRequested();
			DateTimeManager2 dateTimeManager = WorkerStopTimeoutService.ResolveDateTimeManager22(_selector?.Invoke(), TimeSpanManager._duration);
			DateTimeEntry dateTimeEntry;
			if (dateTimeManager != null && !dateTimeManager.GetFlag() && dateTimeManager.GetNullable2().HasValue && !(AmdCpuStabilityHelper.QueryWmi() != text))
			{
				CoreItem16 coreItem = coreModel2.GetCoreItem16();
				if (coreItem != null)
				{
					dateTimeEntry = coreItem.GetDateTimeEntry();
					if (dateTimeEntry != null)
					{
						goto IL_0170;
					}
				}
				dateTimeEntry = baselineModel.Baseline;
				goto IL_0170;
			}
			return new ClassificationModel
			{
				Classification = PassedMode.InfrastructureFailure,
				Reason = "ProbationObservationLost"
			};
			IL_0170:
			if (xmlService.ResolveEventIdModel(dateTimeEntry, DateTime.UtcNow, __value).Count <= 0)
			{
				UInt32Entry2 uInt32Entry = coreModel2.GetUInt32Entry2();
				if (uInt32Entry == null || uInt32Entry.Validate())
				{
					coreModel2.GetAction()?.Invoke("Probation");
					await Task.Delay(TimeSpan.FromSeconds(2.0), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					continue;
				}
			}
			return new ClassificationModel
			{
				Classification = PassedMode.SystemInstabilityAmbiguous,
				Reason = "PostValidationFailure"
			};
		}
		CoreItem16 coreItem2 = coreModel2.GetCoreItem16();
		DateTimeEntry dateTimeEntry2;
		if (coreItem2 != null)
		{
			dateTimeEntry2 = coreItem2.GetDateTimeEntry();
			if (dateTimeEntry2 != null)
			{
				goto IL_028b;
			}
		}
		dateTimeEntry2 = baselineModel.Baseline;
		goto IL_028b;
		IL_028b:
		if (xmlService.ResolveEventIdModel(dateTimeEntry2, DateTime.UtcNow, __value).Count <= 0)
		{
			UInt32Entry2 uInt32Entry2 = coreModel2.GetUInt32Entry2();
			if (uInt32Entry2 == null || uInt32Entry2.Validate())
			{
				return new ClassificationModel
				{
					Classification = PassedMode.Passed,
					Status = PassedMode2.Passed,
					Reason = "ProbationValidated"
				};
			}
		}
		return new ClassificationModel
		{
			Classification = PassedMode.SystemInstabilityAmbiguous,
			Reason = "PostValidationFailure"
		};
	}
}
