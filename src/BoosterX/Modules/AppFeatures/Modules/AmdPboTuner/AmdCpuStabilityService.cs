using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCpuStabilityService
{
	internal CanRunSmokeModel ResolveCanRunSmokeModel(CpuNameModel cpuNameModel)
	{
		Guid guid = Guid.NewGuid();
		ManufacturerModel manufacturerModel = CpuPerformanceStackHelper2.ReadRegistryValue();
		ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
		NameModel19 nameModel = new NameModel19();
		nameModel.Name = manufacturerModel.Name;
		nameModel.SetText(errorModel.GetText());
		nameModel.SetInt32(errorModel.GetNullable());
		nameModel.SetInt322(errorModel.GetNullable2());
		nameModel.SetInt323(errorModel.GetNullable3());
		nameModel.SetInt324(errorModel.GetNullable4());
		nameModel.SetNumber(manufacturerModel.GetNumber());
		nameModel.SetNumberInt32(manufacturerModel.GetNumber2());
		NameModel19 nameModel2 = nameModel;
		BaselineModel baselineModel = new XmlService3().GetBaselineModel();
		try
		{
			if (!string.Equals(nameModel2.GetText(), "AuthenticAMD", StringComparison.Ordinal))
			{
				throw new InvalidOperationException("The CPU is not identified as AMD by CPUID.");
			}
			NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = BoosterX.Core.AmdTopologyHelper.GetNormalizedCoreIndexModelManager();
			CanRunSmokeModel canRunSmokeModel = ResolveCanRunSmokeModelNameModel19(nameModel2, normalizedCoreIndexModelManager, baselineModel, cpuNameModel, guid);
			CleanupResources(canRunSmokeModel);
			return canRunSmokeModel;
		}
		catch (Exception ex)
		{
			CanRunSmokeModel canRunSmokeModel2 = new CanRunSmokeModel();
			canRunSmokeModel2.SetGuid(guid);
			canRunSmokeModel2.Status = BoosterX.UI.PassedMode.Rejected;
			canRunSmokeModel2.SetNameModel19(nameModel2);
			canRunSmokeModel2.SetBaselineModel(baselineModel);
			canRunSmokeModel2.SetSingleManager3(ResolveSingleManager3(nameModel2));
			canRunSmokeModel2.SetText(ex.GetType().Name + ":" + ex.Message);
			CleanupResources(canRunSmokeModel2);
			return canRunSmokeModel2;
		}
	}

	internal static CanRunSmokeModel ResolveCanRunSmokeModelNameModel19(NameModel19 nameModel19, NormalizedCoreIndexModelManager input1, BaselineModel baselineModel, CpuNameModel cpuNameModel, Guid? id)
	{
		ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(nameModel19?.GetNullable(), nameModel19?.GetNullable2(), nameModel19?.GetNullable4());
		bool flag = IsAmdCpu(nameModel19, reasonModel);
		bool flag2 = cpuNameModel == null || (cpuNameModel.GetFlag() && cpuNameModel.GetCSummitCPUMode2() == reasonModel.GetCSummitCPUMode() && cpuNameModel.GetNullable() == nameModel19?.GetNullable() && cpuNameModel.GetNullable2() == nameModel19?.GetNullable2() && cpuNameModel.GetNullable4() == nameModel19?.GetNullable4());
		SourceModel5 sourceModel = cpuNameModel?.GetUInt32Manager2()?.ResolveSourceModel5(327690u);
		IReadOnlyList<CommandModelManager> readOnlyList2;
		if (!(flag && flag2))
		{
			IReadOnlyList<CommandModelManager> readOnlyList = Array.Empty<CommandModelManager>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = ResolveCommandModelManager(input1, reasonModel.GetCSummitCPUMode(), sourceModel);
		}
		IReadOnlyList<CommandModelManager> readOnlyList3 = readOnlyList2;
		bool flag3 = nameModel19 != null && input1 != null && (nameModel19.GetNumber() == 0 || nameModel19.GetNumber() == input1.GetReadOnlyList().Count) && (nameModel19.GetNumber2() == 0 || nameModel19.GetNumber2() == input1.CreateGroupModel().Count);
		bool flag4 = (input1?.GetFlag() ?? false) && flag3 && input1.GetReadOnlyList().Count > 0 && readOnlyList3.Count == input1.GetReadOnlyList().Count;
		CanRunSmokeModel canRunSmokeModel = new CanRunSmokeModel();
		canRunSmokeModel.SetGuid(id ?? Guid.NewGuid());
		canRunSmokeModel.Status = ((!flag4) ? BoosterX.UI.PassedMode.Partial : BoosterX.UI.PassedMode.Passed);
		canRunSmokeModel.SetNameModel19(nameModel19);
		canRunSmokeModel.SetNormalizedCoreIndexModelManager(input1);
		canRunSmokeModel.SetBaselineModel(baselineModel);
		canRunSmokeModel.SetSingleManager3(ResolveSingleManager3(nameModel19));
		canRunSmokeModel.SetCommandModelManager(readOnlyList3);
		object obj;
		if (!flag4)
		{
			if (flag)
			{
				if (flag2)
				{
					if (input1 != null)
					{
						obj = input1.GetText2();
						if (obj != null)
						{
							goto IL_028f;
						}
					}
					obj = ((!flag3) ? "ReportedTopologyCountMismatch" : "IncompleteSelectorCoverage");
				}
				else
				{
					obj = "RuntimeTargetChanged";
				}
			}
			else
			{
				obj = "UnsupportedDryRunProtocol";
			}
		}
		else
		{
			obj = null;
		}
		goto IL_028f;
		IL_028f:
		canRunSmokeModel.SetText((string)obj);
		return canRunSmokeModel;
	}

	internal async Task<StatusModel3> ResolveStatusModel3Async(CanRunSmokeModel canRunSmokeModel, CancellationToken cancellationToken, string text2)
	{
		using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCore0Smoke", null);
		AppLogger.Info($"[AmdCpuStability] source={text2}; profile=Core0Smoke; accepted={disposable != null}; busy={AmdOperationHelper.GetText()}");
		if (disposable == null)
		{
			return ResolveStatusModel3(PassedMode2.EvidenceInsufficient, DateTime.UtcNow, "AnotherAmdOperationIsRunning");
		}
		DateTime utcNow = DateTime.UtcNow;
		if (canRunSmokeModel == null || !canRunSmokeModel.CanRunSmoke)
		{
			return ResolveStatusModel3(PassedMode2.EvidenceInsufficient, utcNow, "TopologyOrEvidenceUnavailable");
		}
		BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel = NameModelHelper.GetNameModel();
		string text3 = nameModel.GetText();
		if (text3 != null)
		{
			AppLogger.InfoInternal("[AmdCpuStability] profile=Core0Smoke; workload_backend=" + nameModel.Name + "; accepted=False; reason=" + text3 + "; detail=" + (nameModel.GetText2() ?? "-"));
			return ResolveStatusModel3(PassedMode2.EvidenceInsufficient, utcNow, text3);
		}
		DateTimeManager2 dateTimeManager = WorkerStopTimeoutService.ResolveDateTimeManager2(TimeSpanManager._duration, null);
		if (!dateTimeManager.GetNullable2().HasValue)
		{
			return ResolveStatusModel3(PassedMode2.TelemetryInsufficient, utcNow, "ReliableTemperatureUnavailable");
		}
		if (dateTimeManager.GetNullable2().Value < canRunSmokeModel.GetSingleManager3().GetSingle2())
		{
			NormalizedCoreIndexModel normalizedCoreIndexModel = canRunSmokeModel.GetNormalizedCoreIndexModelManager().GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore11) => normalizedCore11.NormalizedCoreIndex)
				.First();
			NameModelEntry2 nameModelEntry = HighBoostSingleSmtHelper.ResolveNameModelEntry2(normalizedCoreIndexModel.NormalizedCoreIndex, canRunSmokeModel.GetSingleManager3());
			List<WorkloadPerformanceModel> list = new List<WorkloadPerformanceModel>();
			using CpuSetTopologyService cpuSetTopologyService = CpuSetTopologyService.Create(null);
			AppLogger.InfoInternal("[AmdCpuStability] profile=Core0Smoke; target_clock_source=" + (cpuSetTopologyService.Validate() ? "PawnIOReadOnlyAperf" : "Unavailable") + "; target_utilization_source=Unavailable; reason=" + (cpuSetTopologyService.GetText() ?? "-") + "; hardware_writes=0");
			foreach (NameModel9 readOnly in nameModelEntry.GetReadOnlyList())
			{
				if (cancellationToken.IsCancellationRequested)
				{
					break;
				}
				string arg = string.Join(",", BoosterX.Core.AmdTopologyHelper.ResolveGroupModel(canRunSmokeModel.GetNormalizedCoreIndexModelManager(), readOnly.GetKindModel7()).Select((GroupModel groupModel12) => groupModel12.Label));
				AppLogger.InfoInternal($"[AmdCpuStability] stage={readOnly.Name}; target=core{normalizedCoreIndexModel.NormalizedCoreIndex}; processors={arg}; " + $"pattern={readOnly.GetTimeSpanManager().GetIntegerMode()}; duration_ms={readOnly.GetTimeSpanManager().GetTimeSpan().TotalMilliseconds:F0}; " + $"soft_c={readOnly.GetTimeSpanManager().GetNullable():F1}; hard_c={readOnly.GetTimeSpanManager().GetNullable2():F1}; hardware_writes=0");
				WorkloadPerformanceModel workloadPerformanceModel = await new WorkerStopTimeoutService(canRunSmokeModel.GetNormalizedCoreIndexModelManager(), null, null, selector5: cpuSetTopologyService.ResolveDateTimeManager5, selector2: nameModel.GetFunc()).RunSynchronizedAsync(readOnly.GetKindModel7(), readOnly.GetTimeSpanManager(), cancellationToken, null);
				list.Add(workloadPerformanceModel);
				string[] obj = new string[36]
				{
					$"[AmdCpuStability] session={workloadPerformanceModel.SessionId}; stage={readOnly.Name}; result={workloadPerformanceModel.Status}; ",
					$"samples={workloadPerformanceModel.Telemetry.CapturedSamples}; load={FormatTextSingle(workloadPerformanceModel.Telemetry.AverageLoadPercent)}; ",
					"temp_max=",
					FormatTextSingle(workloadPerformanceModel.Telemetry.MaximumTemperatureCelsius),
					"; clock=",
					FormatTextSingle(workloadPerformanceModel.Telemetry.AverageEffectiveClockMhz),
					"; target_clock=",
					FormatTextSingle(workloadPerformanceModel.Telemetry.AverageTargetEffectiveClockMhz),
					"; target_clock_source=",
					workloadPerformanceModel.Telemetry.TargetEffectiveClockSource,
					"; ",
					$"target_activity_samples={workloadPerformanceModel.Telemetry.TargetActivitySamples}; target_activity_source={workloadPerformanceModel.Telemetry.TargetActivitySource}; ",
					"target_utilization_source=",
					workloadPerformanceModel.Telemetry.TargetUtilizationSource,
					"; aggregate_temp_source=",
					workloadPerformanceModel.Telemetry.AggregateTemperatureSource,
					"; aggregate_load_source=",
					workloadPerformanceModel.Telemetry.AggregateLoadSource,
					"; aggregate_clock_source=",
					workloadPerformanceModel.Telemetry.AggregateEffectiveClockSource,
					"; ",
					$"telemetry_generations={workloadPerformanceModel.Telemetry.UniqueAggregateSnapshotGenerations}; ",
					$"aggregate_snapshot_samples={workloadPerformanceModel.Telemetry.AggregateSnapshotSamples}; ",
					"max_age_ms=",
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
				double? maximumAggregateSnapshotAgeMilliseconds = workloadPerformanceModel.Telemetry.MaximumAggregateSnapshotAgeMilliseconds;
				object obj2;
				if (maximumAggregateSnapshotAgeMilliseconds.HasValue)
				{
					obj2 = maximumAggregateSnapshotAgeMilliseconds.GetValueOrDefault().ToString("F0");
					if (obj2 != null)
					{
						goto IL_0613;
					}
				}
				obj2 = "-";
				goto IL_0613;
				IL_0613:
				obj[24] = (string)obj2;
				obj[25] = "; ";
				obj[26] = $"stale_samples={workloadPerformanceModel.Telemetry.StaleAggregateSnapshotSamples}; ";
				obj[27] = $"unavailable_samples={workloadPerformanceModel.Telemetry.UnavailableAggregateSnapshotSamples}; ";
				obj[28] = "cadence_ms=";
				obj[29] = FormatTextDouble(workloadPerformanceModel.Telemetry.AverageSampleIntervalMilliseconds);
				obj[30] = "; max_gap_ms=";
				obj[31] = FormatTextDouble(workloadPerformanceModel.Telemetry.MaximumSampleGapMilliseconds);
				obj[32] = "; ";
				obj[33] = $"blocks={workloadPerformanceModel.CalculationBlocksCompleted}; mismatches={workloadPerformanceModel.CalculationErrorCount}; ";
				obj[34] = $"transitions={workloadPerformanceModel.TransitionCount}; load_phases={workloadPerformanceModel.LoadPhaseCount}; idle_phases={workloadPerformanceModel.IdlePhaseCount}; ";
				obj[35] = $"whea_new={workloadPerformanceModel.WheaEvents.Count}; hardware_writes=0";
				AppLogger.InfoInternal(string.Concat(obj));
				if (workloadPerformanceModel.Status != 0)
				{
					break;
				}
			}
			PassedMode2 status = ((cancellationToken.IsCancellationRequested && list.Count < nameModelEntry.GetReadOnlyList().Count) ? PassedMode2.Cancelled : (list.LastOrDefault()?.Status ?? PassedMode2.EvidenceInsufficient));
			if (list.Count == nameModelEntry.GetReadOnlyList().Count && list.All((WorkloadPerformanceModel workloadPerfor13) => workloadPerfor13.Status == PassedMode2.Passed))
			{
				status = PassedMode2.Passed;
			}
			StatusModel3 statusModel = new StatusModel3();
			statusModel.SetDateTime(utcNow);
			statusModel.SetDateTime2(DateTime.UtcNow);
			statusModel.Status = status;
			statusModel.SetWorkloadPerformanceModel(list);
			statusModel.SetText(list.LastOrDefault((WorkloadPerformanceModel workloadPerfor14) => workloadPerfor14.Status != PassedMode2.Passed)?.Failure);
			statusModel.SetTextString(list.FirstOrDefault((WorkloadPerformanceModel workloadPerfor15) => workloadPerfor15.Status != PassedMode2.Passed)?.WorkloadStage);
			statusModel.SetFlag(!File.Exists(new ActiveSessionService().GetText()));
			StatusModel3 statusModel2 = statusModel;
			AppLogger.InfoInternal($"[AmdCpuStability] result={statusModel2.Status}; stages={statusModel2.GetReadOnlyList().Count}/{nameModelEntry.GetReadOnlyList().Count}; " + $"duration_ms={statusModel2.GetTimeSpan().TotalMilliseconds:F0}; blocks={statusModel2.CreateInt64()}; " + $"mismatches={statusModel2.CreateInt32()}; whea_new={statusModel2.CreateInt322()}; " + $"journal_cleared={statusModel2.GetFlag()}; hardware_writes=0");
			return statusModel2;
		}
		return ResolveStatusModel3(PassedMode2.ThermalAbort, utcNow, "TemperatureAlreadyAboveHardAbort");
	}

	internal async Task<CoresModel2> ResolveCoresModel2Async(CanRunSmokeModel canRunSmokeModel, CancellationToken cancellationToken, string text2)
	{
		using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionAllCore", null);
		AppLogger.Info($"[AmdCpuStability] source={text2}; profile=AllCore; accepted={disposable != null}; busy={AmdOperationHelper.GetText()}");
		if (disposable != null)
		{
			XmlService3 xmlService3 = new XmlService3();
			ActiveSessionService activeSessionService = new ActiveSessionService();
			CpuSetTopologyService cpuSetTopologyService = CpuSetTopologyService.Create(null);
			try
			{
				AppLogger.InfoInternal("[AmdCpuStability] profile=AllCoreReadOnlyValidation; target_clock_source=" + (cpuSetTopologyService.Validate() ? "PawnIOReadOnlyAperf" : "Unavailable") + "; target_utilization_source=Unavailable; reason=" + (cpuSetTopologyService.GetText() ?? "-") + "; hardware_writes=0");
				BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel93 = NameModelHelper.GetNameModel();
				string text3 = nameModel93.GetText();
				if (text3 != null)
				{
					AppLogger.InfoInternal("[AmdCpuStability] profile=AllCoreReadOnlyValidation; workload_backend=" + nameModel93.Name + "; accepted=False; reason=" + text3);
					CoresModel2 coresModel = new CoresModel2();
					coresModel.Status = PassedMode2.EvidenceInsufficient;
					coresModel.SetText3(text3);
					return coresModel;
				}
				return await new BoosterX.Core.AmdCpuStabilityService(async (NameModel9 nameModel92, WindowsRuntimeValidatedService input12P1, CancellationToken cancellationTo2P2) => await new WorkerStopTimeoutService(canRunSmokeModel.GetNormalizedCoreIndexModelManager(), xmlService3, null, activeSessionService: activeSessionService, selector5: cpuSetTopologyService.ResolveDateTimeManager5, selector2: nameModel93.GetFunc()).RunSynchronizedAsync(nameModel92.GetKindModel7(), nameModel92.GetTimeSpanManager(), cancellationTo2P2, input12P1), () => WorkerStopTimeoutService.ResolveDateTimeManager2(TimeSpanManager._duration, null), xmlService3, activeSessionService, WmiQueryHelper12.ResolveValidationEnvironmentModel).ResolveCoresModel2Async(canRunSmokeModel, cancellationToken);
			}
			finally
			{
				if (cpuSetTopologyService != null)
				{
					((IDisposable)cpuSetTopologyService).Dispose();
				}
			}
		}
		CoresModel2 coresModel2 = new CoresModel2();
		coresModel2.Status = PassedMode2.EvidenceInsufficient;
		coresModel2.SetText3("AnotherAmdOperationIsRunning");
		return coresModel2;
	}

	internal async Task<PassedModeManager> ResolvePassedModeManagerAsync(CanRunSmokeModel canRunSmokeModel, CancellationToken cancellationToken, IntegerMode integerMode, TimeSpan? timeout, string text4)
	{
		if (canRunSmokeModel == null || !canRunSmokeModel.CanRunSmoke)
		{
			AppLogger.InfoInternal("[StresserX] diagnostic refused; source=" + text4 + "; reason=TopologyOrEvidenceUnavailable");
			PassedModeManager passedModeManager = new PassedModeManager();
			passedModeManager.SetFlag(enabled: false);
			passedModeManager.SetText("TopologyOrEvidenceUnavailable");
			return passedModeManager;
		}
		NormalizedCoreIndexModel normalizedCoreIndexModel = canRunSmokeModel.GetNormalizedCoreIndexModelManager().GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore17) => normalizedCore17.NormalizedCoreIndex)
			.First();
		AppLogger.InfoInternal("[StresserX] diagnostic requested; source=" + text4 + "; core=" + normalizedCoreIndexModel.NormalizedCoreIndex + "; workload=" + integerMode.ToString() + "; hardware_writes=0; co_writes=0");
		return await StresserXHelper.ResolvePassedModeManagerAsync(canRunSmokeModel.GetNormalizedCoreIndexModelManager(), KindModel7.Create(normalizedCoreIndexModel.NormalizedCoreIndex, (ThreadMode)0), integerMode, timeout ?? TimeSpan.FromSeconds(10.0), cancellationToken, null, null, null, null, null, flag10: false).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static IReadOnlyList<CommandModelManager> ResolveCommandModelManager(NormalizedCoreIndexModelManager input, CSummitCPUMode cSummitCPUMode, SourceModel5 sourceModel5)
	{
		if (input == null || !input.GetFlag())
		{
			return Array.Empty<CommandModelManager>();
		}
		List<CommandModelManager> list = new List<CommandModelManager>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (NormalizedCoreIndexModel item in input.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore18) => normalizedCore18.NormalizedCoreIndex))
		{
			bool flag;
			if (!(flag = !AmdCoD5ReadOnlyService.TryGetValueCSummitCPUMode(cSummitCPUMode, item, out var _, out var _)))
			{
				bool flag2 = ((cSummitCPUMode == CSummitCPUMode.CVermeerCPU || cSummitCPUMode == CSummitCPUMode.CStormPeakCPU) ? true : false);
				flag = flag2 && item.SelectorEvidence != FullCcdContiguousMode.ApicAndSmuFuse;
			}
			if (flag)
			{
				continue;
			}
			int count2 = ((sourceModel5 == null || !sourceModel5.GetFlag() || sourceModel5.IsValidUInt32(10u)) ? (-10) : ((int)(0 - sourceModel5.Minimum.GetValueOrDefault())));
			if (CcdIndexHelper.TryGetValue(cSummitCPUMode, (MarginKind)1, count2, item.CcdIndex.Value, item.CoreIndexWithinCcd.Value, sourceModel5, out var commandModel))
			{
				if (!hashSet.Add(commandModel.GetUInt32()))
				{
					return Array.Empty<CommandModelManager>();
				}
				if (commandModel.Validate())
				{
					throw new InvalidOperationException("The read-only CO diagnostic received a write-capable encoding.");
				}
				CommandModelManager commandModelManager = new CommandModelManager();
				commandModelManager.SetNumber(item.NormalizedCoreIndex);
				commandModelManager.SetNumberInt32(item.CcdIndex.Value);
				commandModelManager.SetNumber2(item.CoreIndexWithinCcd.Value);
				commandModelManager.SetText(PackageTypeNotInClassTableHelper.ResolveRsmuG1Mode(cSummitCPUMode).ToString());
				commandModelManager.SetCommandModel4(commandModel);
				list.Add(commandModelManager);
			}
		}
		return list;
	}

	internal static SingleManager3 ResolveSingleManager3(NameModel19 nameModel19)
	{
		ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(nameModel19?.GetNullable(), nameModel19?.GetNullable2(), nameModel19?.GetNullable4());
		if (!IsAmdCpu(nameModel19, reasonModel))
		{
			return null;
		}
		if (nameModel19 != null && nameModel19.GetNullable().GetValueOrDefault() == 25 && nameModel19.GetNullable2().GetValueOrDefault() == 97)
		{
			string name = nameModel19.Name;
			if (name != null && name.IndexOf("7800X3D", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				SingleManager3 singleManager = new SingleManager3();
				singleManager.SetSingle(89f);
				singleManager.SetAmount(80f);
				singleManager.SetAmountSingle(85f);
				singleManager.SetText("Ryzen7800X3D_TjMax89");
				return singleManager;
			}
		}
		int num;
		if (reasonModel.GetCSummitCPUMode() == CSummitCPUMode.CGraniteCPU)
		{
			string name2 = nameModel19.Name;
			num = ((name2 != null && name2.IndexOf("9800X3D", StringComparison.OrdinalIgnoreCase) >= 0) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag = (byte)num != 0;
		SingleManager3 singleManager2 = new SingleManager3();
		singleManager2.SetSingle(flag ? new float?(95f) : null);
		singleManager2.SetAmount(80f);
		singleManager2.SetAmountSingle(85f);
		singleManager2.SetText(flag ? "Ryzen9800X3D_TjMax95_Conservative85" : "RuntimeCoConservative80_85");
		return singleManager2;
	}

	private static bool IsAmdCpu(NameModel19 nameModel19, ReasonModel21 reasonModel21)
	{
		if (string.Equals(nameModel19?.GetText(), "AuthenticAMD", StringComparison.Ordinal) && reasonModel21.GetFlag2() && FamilyContractsHelper.CreateBoolean(reasonModel21.GetCSummitCPUMode(), PptMode.CurveOptimizerPerCore, out var pptModeManager) && pptModeManager.GetFlag() && pptModeManager.GetNullable().HasValue && pptModeManager.GetRsmuMode() == RsmuMode.Rsmu && FamilyContractsHelper.CreateBoolean(reasonModel21.GetCSummitCPUMode(), PptMode.CurveOptimizerReadback, out var pptModeManager2) && pptModeManager2.GetNullable2().HasValue)
		{
			return pptModeManager2.GetRsmuMode() == RsmuMode.Rsmu;
		}
		return false;
	}

	private static StatusModel3 ResolveStatusModel3(PassedMode2 passedMode2, DateTime timestamp, string text2)
	{
		StatusModel3 statusModel = new StatusModel3();
		statusModel.Status = passedMode2;
		statusModel.SetDateTime(timestamp);
		statusModel.SetDateTime2(DateTime.UtcNow);
		statusModel.SetText(text2);
		statusModel.SetFlag(!File.Exists(new ActiveSessionService().GetText()));
		StatusModel3 statusModel2 = statusModel;
		AppLogger.InfoInternal($"[AmdCpuStability] result={statusModel2.Status}; reason={text2}; journal_cleared={statusModel2.GetFlag()}; hardware_writes=0");
		return statusModel2;
	}

	private static void CleanupResources(CanRunSmokeModel canRunSmokeModel)
	{
		NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = canRunSmokeModel.GetNormalizedCoreIndexModelManager();
		string arg = ((normalizedCoreIndexModelManager == null) ? "none" : string.Join(",", normalizedCoreIndexModelManager.CreateGroupModel().Where((GroupModel groupModel19) => groupModel19.ApicSource.HasValue).Select((GroupModel groupModel20) => groupModel20.ApicSource.Value)
			.Distinct()));
		string arg2 = ((normalizedCoreIndexModelManager == null || !normalizedCoreIndexModelManager.GetReadOnlyList().All((NormalizedCoreIndexModel normalizedCore21) => normalizedCore21.CcdIndex.HasValue)) ? "unknown" : string.Join(",", normalizedCoreIndexModelManager.GetReadOnlyList().GroupBy((NormalizedCoreIndexModel normalizedCore22) => normalizedCore22.CcdIndex.Value).OrderBy((IGrouping<int, NormalizedCoreIndexModel> grouping23) => grouping23.Key)
			.Select((IGrouping<int, NormalizedCoreIndexModel> grouping24) => $"CCD{grouping24.Key}:{grouping24.Count()}")));
		string arg3 = ((normalizedCoreIndexModelManager == null) ? "unknown" : string.Join(",", normalizedCoreIndexModelManager.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore25) => normalizedCore25.LogicalProcessors.Count).Distinct()));
		string[] obj = new string[12]
		{
			$"[AmdCpuTopology] transaction={canRunSmokeModel.GetGuid()}; cpu={FormatTextString(canRunSmokeModel.GetNameModel19()?.Name)}; ",
			"family=",
			FormatText(canRunSmokeModel.GetNameModel19()?.GetNullable()),
			"; model=",
			FormatText(canRunSmokeModel.GetNameModel19()?.GetNullable2()),
			"; stepping=",
			null,
			null,
			null,
			null,
			null,
			null
		};
		NameModel19 nameModel = canRunSmokeModel.GetNameModel19();
		object obj2;
		if (nameModel != null)
		{
			int? nullable = nameModel.GetNullable3();
			if (nullable.HasValue)
			{
				obj2 = nullable.GetValueOrDefault().ToString();
				if (obj2 != null)
				{
					goto IL_0238;
				}
			}
		}
		obj2 = "-";
		goto IL_0238;
		IL_03c2:
		object obj3;
		object obj4;
		((object[])obj3)[2] = obj4;
		((object[])obj3)[3] = "; baseline_utc=";
		BaselineModel baselineModel = canRunSmokeModel.GetBaselineModel();
		object obj5;
		if (baselineModel != null)
		{
			DateTimeEntry baseline = baselineModel.Baseline;
			if (baseline != null)
			{
				obj5 = baseline.GetDateTime().ToString("O");
				if (obj5 != null)
				{
					goto IL_0402;
				}
			}
		}
		obj5 = "-";
		goto IL_0402;
		IL_0238:
		obj[6] = (string)obj2;
		obj[7] = "; ";
		obj[8] = $"groups={canRunSmokeModel.CalculateValue()}; cores={normalizedCoreIndexModelManager?.GetReadOnlyList().Count ?? 0}; threads={normalizedCoreIndexModelManager?.CreateGroupModel().Count ?? 0}; ";
		obj[9] = $"smt_threads_per_core={arg3}; ccd={canRunSmokeModel.CalculateValue2()}; cores_per_ccd={arg2}; ";
		obj[10] = $"apic_mapping={normalizedCoreIndexModelManager?.GetFlag()}; cpuid_source={arg}; ";
		obj[11] = $"selector_coverage={canRunSmokeModel.CalculateValue3()}/{normalizedCoreIndexModelManager?.GetReadOnlyList().Count ?? 0}; whea={canRunSmokeModel.GetBaselineModel()?.Status}; hardware_writes=0";
		AppLogger.InfoInternal(string.Concat(obj));
		obj3 = new string[10]
		{
			$"[AmdCpuTopology] transaction={canRunSmokeModel.GetGuid()}; whea={canRunSmokeModel.GetBaselineModel()?.Status}; ",
			"baseline_record=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		BaselineModel baselineModel2 = canRunSmokeModel.GetBaselineModel();
		if (baselineModel2 != null)
		{
			DateTimeEntry baseline2 = baselineModel2.Baseline;
			if (baseline2 != null)
			{
				long? nullable2 = baseline2.GetNullable();
				if (nullable2.HasValue)
				{
					obj4 = nullable2.GetValueOrDefault().ToString();
					if (obj4 != null)
					{
						goto IL_03c2;
					}
				}
			}
		}
		obj4 = "-";
		goto IL_03c2;
		IL_0402:
		((object[])obj3)[4] = obj5;
		((object[])obj3)[5] = "; ";
		((object[])obj3)[6] = $"historical={canRunSmokeModel.GetBaselineModel()?.GetNumber() ?? 0}; parsed={canRunSmokeModel.GetBaselineModel()?.GetNumber3() ?? 0}; ";
		((object[])obj3)[7] = "failure=";
		((object[])obj3)[8] = FormatTextString(canRunSmokeModel.GetBaselineModel()?.GetText());
		((object[])obj3)[9] = "; hardware_writes=0";
		AppLogger.InfoInternal(string.Concat((string[])obj3));
		if (normalizedCoreIndexModelManager != null)
		{
			using IEnumerator<NormalizedCoreIndexModel> enumerator = normalizedCoreIndexModelManager.GetReadOnlyList().GetEnumerator();
			NormalizedCoreIndexModel current;
			string[] obj6;
			object obj9;
			for (; enumerator.MoveNext(); obj6[5] = (string)obj9, obj6[6] = "; lps=", obj6[7] = string.Join(",", current.LogicalProcessors.Select((GroupModel groupModel26) => groupModel26.Index)), obj6[8] = "; apics=", obj6[9] = string.Join(",", current.LogicalProcessors.Select(delegate(GroupModel groupModel27)
			{
				uint? apicId = groupModel27.ApicId;
				object obj13;
				if (apicId.HasValue)
				{
					obj13 = apicId.GetValueOrDefault().ToString();
					if (obj13 != null)
					{
						goto IL_002c;
					}
				}
				obj13 = "-";
				goto IL_002c;
				IL_002c:
				return (string)obj13;
			})), obj6[10] = "; cpuid_source=", obj6[11] = string.Join(",", current.LogicalProcessors.Select(delegate(GroupModel groupModel28)
			{
				CpuidLeaf1FMode? apicSource = groupModel28.ApicSource;
				object obj12;
				if (apicSource.HasValue)
				{
					obj12 = apicSource.GetValueOrDefault().ToString();
					if (obj12 != null)
					{
						goto IL_0032;
					}
				}
				obj12 = "-";
				goto IL_0032;
				IL_0032:
				return (string)obj12;
			})), obj6[12] = "; smt_shift=", obj6[13] = string.Join(",", current.LogicalProcessors.Select(delegate(GroupModel groupModel29)
			{
				byte? apicSmtShift = groupModel29.ApicSmtShift;
				object obj11;
				if (apicSmtShift.HasValue)
				{
					obj11 = apicSmtShift.GetValueOrDefault().ToString();
					if (obj11 != null)
					{
						goto IL_002c;
					}
				}
				obj11 = "-";
				goto IL_002c;
				IL_002c:
				return (string)obj11;
			})), obj6[14] = "; core_shift=", obj6[15] = string.Join(",", current.LogicalProcessors.Select(delegate(GroupModel groupModel30)
			{
				byte? apicCoreShift = groupModel30.ApicCoreShift;
				object obj10;
				if (apicCoreShift.HasValue)
				{
					obj10 = apicCoreShift.GetValueOrDefault().ToString();
					if (obj10 != null)
					{
						goto IL_002c;
					}
				}
				obj10 = "-";
				goto IL_002c;
				IL_002c:
				return (string)obj10;
			})), obj6[16] = "; ", obj6[17] = $"confidence={(normalizedCoreIndexModelManager.GetFlag() ? current.SelectorEvidence : FullCcdContiguousMode.None)}", AppLogger.InfoInternal(string.Concat(obj6)))
			{
				current = enumerator.Current;
				obj6 = new string[18]
				{
					$"[AmdCpuTopology] transaction={canRunSmokeModel.GetGuid()}; core={current.NormalizedCoreIndex}; ",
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
					null,
					null,
					null
				};
				object arg4 = current.WindowsGroup;
				object arg5 = current.WindowsCoreIndex;
				int? nullable = current.CcdIndex;
				object obj7;
				if (nullable.HasValue)
				{
					obj7 = nullable.GetValueOrDefault().ToString();
					if (obj7 != null)
					{
						goto IL_050f;
					}
				}
				obj7 = "-";
				goto IL_050f;
				IL_050f:
				obj6[1] = $"windows_group={arg4}; cpu_set_core={arg5}; ccd={obj7}; ";
				obj6[2] = "core_in_ccd=";
				nullable = current.CoreIndexWithinCcd;
				object obj8;
				if (nullable.HasValue)
				{
					obj8 = nullable.GetValueOrDefault().ToString();
					if (obj8 != null)
					{
						goto IL_054b;
					}
				}
				obj8 = "-";
				goto IL_054b;
				IL_054b:
				obj6[3] = (string)obj8;
				obj6[4] = "; smu_core=";
				nullable = current.SmuCoreSelector;
				if (nullable.HasValue)
				{
					obj9 = nullable.GetValueOrDefault().ToString();
					if (obj9 != null)
					{
						continue;
					}
				}
				obj9 = "-";
			}
		}
		foreach (CommandModelManager readOnly in canRunSmokeModel.GetReadOnlyList())
		{
			AppLogger.InfoInternal($"[AmdCpuTopology] transaction={canRunSmokeModel.GetGuid()}; dry_run=core{readOnly.GetNumber()}; " + $"normalized=CCD{readOnly.GetNumber2()}/Core{readOnly.GetNumber3()}; protocol={readOnly.GetText()}; " + $"mailbox={readOnly.GetCommandModel4().GetMp1Mode()}; command=0x{readOnly.GetCommandModel4().Command:X2}; selector=0x{readOnly.GetCommandModel4().GetUInt32():X8}; " + $"margin=-10; encoded_margin=0x{readOnly.GetCommandModel4().GetUInt322():X4}; args0=0x{readOnly.GetCommandModel4().GetReadOnlyList()[0]:X8}; hardware_writes=0");
		}
		AppLogger.InfoInternal($"[AmdCpuTopology] transaction={canRunSmokeModel.GetGuid()}; result={canRunSmokeModel.Status}; reason={FormatTextString(canRunSmokeModel.GetText())}; hardware_writes=0");
	}

	private static string FormatText(int? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return $"0x{value.Value:X}";
	}

	private static string FormatTextSingle(float? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString("F1");
	}

	private static string FormatTextDouble(double? value)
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
		return "-";
	}
}
