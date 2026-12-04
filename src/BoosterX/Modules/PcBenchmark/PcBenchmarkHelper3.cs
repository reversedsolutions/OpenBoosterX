using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.PcBenchmark;

internal static class PcBenchmarkHelper3
{
	internal static SummaryModel ResolveSummaryModel(PolicyRevisionDto2 policyRevisionDto2, ManifestVersionDto2 manifestVersionDto2, string text2, string text3)
	{
		if (policyRevisionDto2 == null)
		{
			throw new ArgumentNullException("source");
		}
		RawSchemaVersionDto2 measurement = policyRevisionDto2.Measurement;
		List<PhaseDto> list;
		if (measurement != null)
		{
			StatisticsModelVersionDto statistics = measurement.Statistics;
			if (statistics != null)
			{
				list = statistics.Phases;
				if (list != null)
				{
					goto IL_004d;
				}
			}
		}
		list = new List<PhaseDto>();
		goto IL_004d;
		IL_0585:
		object transitionModelManager;
		object obj;
		((TransitionModelManager)transitionModelManager).SetText13((string)obj);
		VersionDto3 protocolIdentity = policyRevisionDto2.ProtocolIdentity;
		object obj2;
		if (protocolIdentity != null)
		{
			obj2 = protocolIdentity.ReferenceProfileHash;
			if (obj2 != null)
			{
				goto IL_05b8;
			}
		}
		obj2 = manifestVersionDto2.Identity?.ReferenceProfileHash;
		goto IL_05b8;
		IL_06a6:
		object obj3;
		((TransitionModelManager)transitionModelManager).SetText19((string)obj3);
		VersionDto5 executionProfile = policyRevisionDto2.ExecutionProfile;
		object obj4;
		if (executionProfile != null)
		{
			obj4 = executionProfile.Hash;
			if (obj4 != null)
			{
				goto IL_06d9;
			}
		}
		obj4 = manifestVersionDto2.Identity?.ExecutionProfileHash;
		goto IL_06d9;
		IL_0537:
		object obj5;
		((TransitionModelManager)transitionModelManager).SetText12((string)obj5);
		VersionDto3 protocolIdentity2 = policyRevisionDto2.ProtocolIdentity;
		if (protocolIdentity2 != null)
		{
			obj = protocolIdentity2.ReferenceProfileId;
			if (obj != null)
			{
				goto IL_0585;
			}
		}
		PolicyRevisionDto identity = manifestVersionDto2.Identity;
		if (identity != null)
		{
			obj = identity.ReferenceProfileId;
			if (obj != null)
			{
				goto IL_0585;
			}
		}
		obj = policyRevisionDto2.Score?.ReferenceProfile;
		goto IL_0585;
		IL_05f0:
		object obj6;
		((TransitionModelManager)transitionModelManager).SetText15((string)obj6);
		VersionDto3 protocolIdentity3 = policyRevisionDto2.ProtocolIdentity;
		object obj7;
		if (protocolIdentity3 != null)
		{
			obj7 = protocolIdentity3.DurationProfileId;
			if (obj7 != null)
			{
				goto IL_0623;
			}
		}
		obj7 = manifestVersionDto2.Identity?.DurationProfileId;
		goto IL_0623;
		IL_05b8:
		((TransitionModelManager)transitionModelManager).SetText14((string)obj2);
		VersionDto3 protocolIdentity4 = policyRevisionDto2.ProtocolIdentity;
		if (protocolIdentity4 != null)
		{
			obj6 = protocolIdentity4.RunQualityModel;
			if (obj6 != null)
			{
				goto IL_05f0;
			}
		}
		obj6 = policyRevisionDto2.Quality?.ClassificationVersion;
		goto IL_05f0;
		IL_004d:
		Dictionary<int, PhaseDto> map = list.Where((PhaseDto phaseDto3) => phaseDto3.BlockIndex == 0).GroupBy((PhaseDto phaseDto4) => phaseDto4.Workload).ToDictionary((IGrouping<int, PhaseDto> grouping5) => grouping5.Key, (IGrouping<int, PhaseDto> grouping6) => grouping6.First());
		PhaseDto phaseDto5 = ResolvePhaseDto(map, 1);
		PhaseDto phaseDto6 = ResolvePhaseDto(map, 2);
		PhaseDto phaseDto7 = ResolvePhaseDto(map, 3);
		PhaseDto phaseDto8 = ResolvePhaseDto(map, 4);
		PhaseDto phaseDto9 = ResolvePhaseDto(map, 5);
		PhaseDto phaseDto10 = ResolvePhaseDto(map, 6);
		PhaseDto phaseDto11 = ResolvePhaseDto(map, 7);
		IndexDto indexDto26 = policyRevisionDto2.Adapters?.FirstOrDefault((IndexDto indexDto25) => indexDto25.Index == policyRevisionDto2.Selection?.AdapterIndex);
		CoreController13 coreController = (string.IsNullOrWhiteSpace(indexDto26?.Driver) ? FastHWUtilsService.QueryWmi(indexDto26?.VendorId, indexDto26?.DeviceId, indexDto26?.Name, flag3: true) : null);
		CpuModel3 cpuModel = ResolveCpuModel3(policyRevisionDto2.Score, policyRevisionDto2.ScoreModelVersion);
		bool flag = phaseDto10?.SoftwareStimulusToDisplayMs != null || phaseDto11?.SoftwareStimulusToDisplayMs != null;
		SummaryModel summaryModel = new SummaryModel();
		BaselineModel2 baselineModel = new BaselineModel2();
		baselineModel.SetText2(policyRevisionDto2.Presentation?.Api);
		baselineModel.SetText3(policyRevisionDto2.Presentation?.SwapEffect);
		baselineModel.Mode = policyRevisionDto2.Presentation?.Mode;
		baselineModel.Width = policyRevisionDto2.Presentation?.Width;
		baselineModel.Height = policyRevisionDto2.Presentation?.Height;
		baselineModel.SetBoolean(policyRevisionDto2.Presentation?.Tearing);
		baselineModel.SetBoolean2(policyRevisionDto2.Presentation?.WaitableSwapChain);
		baselineModel.SetText4(policyRevisionDto2.Presentation?.HudMode);
		baselineModel.SetText(FormatText(policyRevisionDto2.PresentData?.Baseline?.PresentModeCounts));
		baselineModel.SetTextString(FormatText(policyRevisionDto2.PresentData?.Loaded?.PresentModeCounts));
		baselineModel.Baseline = ResolveReasonModel2(policyRevisionDto2.PresentData?.Baseline);
		baselineModel.Loaded = ResolveReasonModel2(policyRevisionDto2.PresentData?.Loaded);
		summaryModel.SetBaselineModel2(baselineModel);
		RunIdModel runIdModel = new RunIdModel();
		runIdModel.RunId = policyRevisionDto2.RunId;
		runIdModel.SetDateTimeOffset(policyRevisionDto2.TimestampUtc);
		runIdModel.SetNumber(policyRevisionDto2.DurationMs);
		runIdModel.Status = policyRevisionDto2.Status;
		summaryModel.Summary = runIdModel;
		transitionModelManager = new TransitionModelManager();
		((TransitionModelManager)transitionModelManager).SetTextString(text3);
		((TransitionModelManager)transitionModelManager).SetNumber(policyRevisionDto2.PolicyRevision);
		((TransitionModelManager)transitionModelManager).SetText(policyRevisionDto2.PolicySha256);
		((TransitionModelManager)transitionModelManager).SetText2(policyRevisionDto2.EngineVersion);
		((TransitionModelManager)transitionModelManager).SetText3(manifestVersionDto2.EngineContractVersion);
		((TransitionModelManager)transitionModelManager).SetText4(policyRevisionDto2.BenchmarkProtocolVersion);
		((TransitionModelManager)transitionModelManager).SetText5(policyRevisionDto2.WorkloadVersion);
		((TransitionModelManager)transitionModelManager).SetText6(policyRevisionDto2.SchemaVersion);
		((TransitionModelManager)transitionModelManager).SetText7(manifestVersionDto2.ManifestVersion);
		((TransitionModelManager)transitionModelManager).SetText8(policyRevisionDto2.WorkloadFingerprint);
		VersionDto3 protocolIdentity5 = policyRevisionDto2.ProtocolIdentity;
		object obj8;
		if (protocolIdentity5 != null)
		{
			obj8 = protocolIdentity5.StatisticsVersion;
			if (obj8 != null)
			{
				goto IL_04a5;
			}
		}
		obj8 = policyRevisionDto2.Measurement?.StatisticsModelVersion;
		goto IL_04a5;
		IL_0715:
		List<string> list2;
		((TransitionModelManager)transitionModelManager).SetString((IReadOnlyList<string>)list2);
		((TransitionModelManager)transitionModelManager).SetTransitionModel(ResolveTransitionModel(policyRevisionDto2.ExecutionProfile?.EffectiveDurationsMs, manifestVersionDto2.Identity?.ExecutionProfileDurationsMs));
		summaryModel.SetTransitionModelManager((TransitionModelManager)transitionModelManager);
		summaryModel.Cpu = ResolveCountModelManager3(phaseDto5);
		CountModelManager3Manager countModelManager3Manager = new CountModelManager3Manager();
		countModelManager3Manager.SetCountModelManager3(ResolveCountModelManager3(phaseDto6));
		countModelManager3Manager.SetCountModelManager32(ResolveCountModelManager3(phaseDto7));
		countModelManager3Manager.SetCountModelManager33(ResolveCountModelManager3(phaseDto8));
		summaryModel.Gpu = countModelManager3Manager;
		summaryModel.SetCountModelManager3(ResolveCountModelManager3(phaseDto9));
		ScoreModel2 obj9 = new ScoreModel2
		{
			Score = cpuModel.GetNullable3(),
			Cpu = ResolveCountModelManager3(phaseDto5)
		};
		CountModelManager3Manager countModelManager3Manager2 = new CountModelManager3Manager();
		countModelManager3Manager2.SetCountModelManager3(ResolveCountModelManager3(phaseDto6));
		countModelManager3Manager2.SetCountModelManager32(ResolveCountModelManager3(phaseDto7));
		countModelManager3Manager2.SetCountModelManager33(ResolveCountModelManager3(phaseDto8));
		obj9.Gpu = countModelManager3Manager2;
		obj9.SetCountModelManager3(ResolveCountModelManager3(phaseDto9));
		summaryModel.SetScoreModel2(obj9);
		ScoreModel scoreModel = new ScoreModel();
		scoreModel.Score = cpuModel.GetNullable4();
		scoreModel.SetCountModel(ResolveCountModel(phaseDto10?.CoreLatencyMs));
		scoreModel.SetCountModel2(ResolveCountModel(phaseDto11?.CoreLatencyMs));
		scoreModel.SetCountModel3(ResolveCountModel(phaseDto10?.StimulusToPresentMs));
		scoreModel.SetCountModel4(ResolveCountModel(phaseDto11?.StimulusToPresentMs));
		summaryModel.SetScoreModel(scoreModel);
		summaryModel.SetVersionModel3(ResolveVersionModel3(policyRevisionDto2.LatencyPath));
		CountModelManager countModelManager = new CountModelManager();
		countModelManager.SetFlag(flag);
		countModelManager.SetText(flag ? null : policyRevisionDto2.PresentData?.Status);
		countModelManager.SetCountModel(ResolveCountModel(phaseDto10?.SoftwareStimulusToDisplayMs));
		countModelManager.SetCountModel2(ResolveCountModel(phaseDto11?.SoftwareStimulusToDisplayMs));
		summaryModel.Display = countModelManager;
		ScoreModel3 scoreModel2 = new ScoreModel3();
		scoreModel2.Score = cpuModel.GetNullable5();
		scoreModel2.Cpu = ResolveDoubleHandler3(phaseDto5?.Consistency);
		scoreModel2.SetDoubleHandler3(ResolveDoubleHandler3(phaseDto6?.Consistency));
		scoreModel2.SetDoubleHandler32(ResolveDoubleHandler3(phaseDto7?.Consistency));
		scoreModel2.SetDoubleHandler33(ResolveDoubleHandler3(phaseDto8?.Consistency));
		scoreModel2.SetDoubleHandler34(ResolveDoubleHandler3(phaseDto9?.Consistency));
		scoreModel2.BaselineLatency = ResolveDoubleHandler3(phaseDto10?.Consistency);
		scoreModel2.LoadedLatency = ResolveDoubleHandler3(phaseDto11?.Consistency);
		summaryModel.SetScoreModel3(scoreModel2);
		summaryModel.SetDebuggerModel(ResolveDebuggerModel(policyRevisionDto2));
		summaryModel.SetOperatingSystemModel(new OperatingSystemModel
		{
			RuntimeEnvironment = policyRevisionDto2.System?.RuntimeEnvironment,
			OperatingSystem = policyRevisionDto2.System?.Os,
			CpuModel = policyRevisionDto2.System?.Cpu,
			LogicalProcessors = policyRevisionDto2.System?.LogicalProcessors,
			PhysicalCores = policyRevisionDto2.System?.PhysicalCores,
			GpuAdapterName = indexDto26?.Name,
			GpuVendorId = indexDto26?.VendorId,
			GpuDeviceId = indexDto26?.DeviceId,
			VramBytes = indexDto26?.DedicatedBytes,
			DriverVersion = (FastHWUtilsService.FormatText(indexDto26?.VendorId, indexDto26?.Driver) ?? coreController?.GetText4()),
			RamBytes = GetInt64(),
			OutputName = policyRevisionDto2.Selection?.Output
		});
		summaryModel.Score = cpuModel;
		summaryModel.SetCpuModel3(CpuModelHelper.ResolveCpuModel3(policyRevisionDto2, cpuModel));
		summaryModel.SetText(text2);
		return summaryModel;
		IL_06d9:
		((TransitionModelManager)transitionModelManager).SetText20((string)obj4);
		VersionDto5 executionProfile2 = policyRevisionDto2.ExecutionProfile;
		if (executionProfile2 != null)
		{
			list2 = executionProfile2.EnabledTests;
			if (list2 != null)
			{
				goto IL_0715;
			}
		}
		PolicyRevisionDto identity2 = manifestVersionDto2.Identity;
		if (identity2 != null)
		{
			list2 = identity2.EnabledTests;
			if (list2 != null)
			{
				goto IL_0715;
			}
		}
		list2 = new List<string>();
		goto IL_0715;
		IL_0673:
		object obj10;
		((TransitionModelManager)transitionModelManager).SetText18((string)obj10);
		VersionDto5 executionProfile3 = policyRevisionDto2.ExecutionProfile;
		if (executionProfile3 != null)
		{
			obj3 = executionProfile3.Kind;
			if (obj3 != null)
			{
				goto IL_06a6;
			}
		}
		obj3 = manifestVersionDto2.Identity?.ExecutionProfileKind;
		goto IL_06a6;
		IL_0623:
		((TransitionModelManager)transitionModelManager).SetText16((string)obj7);
		((TransitionModelManager)transitionModelManager).SetText17(policyRevisionDto2.ProtocolIdentity?.CalibrationContractId);
		VersionDto5 executionProfile4 = policyRevisionDto2.ExecutionProfile;
		if (executionProfile4 != null)
		{
			obj10 = executionProfile4.Version;
			if (obj10 != null)
			{
				goto IL_0673;
			}
		}
		obj10 = manifestVersionDto2.Identity?.ExecutionProfileVersion;
		goto IL_0673;
		IL_04d1:
		string text4;
		((TransitionModelManager)transitionModelManager).SetText10((string)text4);
		VersionDto3 protocolIdentity6 = policyRevisionDto2.ProtocolIdentity;
		object obj11;
		if (protocolIdentity6 != null)
		{
			obj11 = protocolIdentity6.Version;
			if (obj11 != null)
			{
				goto IL_0504;
			}
		}
		obj11 = manifestVersionDto2.Identity?.ProtocolIdentityVersion;
		goto IL_0504;
		IL_0504:
		((TransitionModelManager)transitionModelManager).SetText11((string)obj11);
		VersionDto3 protocolIdentity7 = policyRevisionDto2.ProtocolIdentity;
		if (protocolIdentity7 != null)
		{
			obj5 = protocolIdentity7.Hash;
			if (obj5 != null)
			{
				goto IL_0537;
			}
		}
		obj5 = manifestVersionDto2.Identity?.ProtocolIdentityHash;
		goto IL_0537;
		IL_04a5:
		((TransitionModelManager)transitionModelManager).SetText9((string)obj8);
		VersionDto3 protocolIdentity8 = policyRevisionDto2.ProtocolIdentity;
		if (protocolIdentity8 != null)
		{
			text4 = protocolIdentity8.ScoreModelId;
			if (text4 != null)
			{
				goto IL_04d1;
			}
		}
		text4 = policyRevisionDto2.ScoreModelVersion;
		goto IL_04d1;
	}

	internal static CapturePolicyRevisionModel ResolveCapturePolicyRevisionModel(SummaryModel summaryModel)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(summaryModel.GetText());
		string text = Path.Combine(summaryModel.GetText(), "raw-samples.pcbx");
		CapturePolicyRevisionModel obj = new CapturePolicyRevisionModel
		{
			RunId = summaryModel.Summary.RunId,
			TimestampUtc = summaryModel.Summary.GetDateTimeOffset(),
			EngineVersion = summaryModel.GetTransitionModelManager().GetText4(),
			ProtocolVersion = summaryModel.GetTransitionModelManager().GetText6(),
			WorkloadFingerprint = summaryModel.GetTransitionModelManager().GetText10(),
			ProtocolIdentityVersion = summaryModel.GetTransitionModelManager().GetText13(),
			ProtocolIdentityHash = summaryModel.GetTransitionModelManager().GetText14(),
			ReferenceProfileId = summaryModel.GetTransitionModelManager().GetText15(),
			ReferenceProfileHash = summaryModel.GetTransitionModelManager().GetText16(),
			DurationProfileId = summaryModel.GetTransitionModelManager().GetText18(),
			ExecutionProfileVersion = summaryModel.GetTransitionModelManager().GetText20(),
			ExecutionProfileKind = summaryModel.GetTransitionModelManager().GetText21(),
			ExecutionProfileHash = summaryModel.GetTransitionModelManager().GetText22(),
			Hardware = summaryModel.GetOperatingSystemModel(),
			SystemProfile = summaryModel.GetSchemaVersionDto(),
			CapturePolicyRevision = summaryModel.GetTransitionModelManager().GetNumber(),
			RankingPolicyRevision = (summaryModel.GetCpuModel3()?.GetNumber() ?? 0L),
			MeasurementProfileId = summaryModel.GetTransitionModelManager().GetText2(),
			RankingPerformanceScore = (summaryModel.GetCpuModel3()?.GetNullable3() ?? summaryModel.Score.GetNullable3()),
			RankingCoreLatencyScore = (summaryModel.GetCpuModel3()?.GetNullable4() ?? summaryModel.Score.GetNullable4()),
			RankingPcScore = (summaryModel.GetCpuModel3()?.GetNullable2() ?? summaryModel.Score.GetNullable2()),
			RankingConsistencyScore = (summaryModel.GetCpuModel3()?.GetNullable5() ?? summaryModel.Score.GetNullable5())
		};
		CpuModel3 cpuModel = summaryModel.GetCpuModel3();
		string text2;
		if (cpuModel != null)
		{
			text2 = cpuModel.GetText();
			if (text2 != null)
			{
				goto IL_025c;
			}
		}
		text2 = summaryModel.Score.GetText();
		goto IL_025c;
		IL_025c:
		obj.RankingScoreModel = text2;
		obj.PcScore = summaryModel.Score.GetNullable2();
		obj.PerformanceScore = summaryModel.Score.GetNullable3();
		obj.CoreLatencyScore = summaryModel.Score.GetNullable4();
		obj.ConsistencyScore = summaryModel.Score.GetNullable5();
		obj.RunQuality = summaryModel.GetDebuggerModel()?.Status;
		obj.Eligible = summaryModel.Score.GetNullable();
		obj.ScoreModelId = summaryModel.Score.GetText();
		obj.ScoreAvailable = summaryModel.Score.GetFlag();
		obj.ScoreKind = summaryModel.Score.Kind;
		obj.ScoreUnavailableReason = summaryModel.Score.GetText3();
		obj.BundlePath = summaryModel.GetText();
		obj.BundleSizeBytes = Directory.EnumerateFiles(summaryModel.GetText(), "*", SearchOption.TopDirectoryOnly).Sum((string value7) => new FileInfo(value7).Length);
		obj.RawSizeBytes = (File.Exists(text) ? new FileInfo(text).Length : 0L);
		obj.CreatedUtc = directoryInfo.CreationTimeUtc;
		return obj;
	}

	private static PhaseDto ResolvePhaseDto(IReadOnlyDictionary<int, PhaseDto> map, int count)
	{
		if (!map.TryGetValue(count, out var value))
		{
			return null;
		}
		return value;
	}

	private static TransitionModel ResolveTransitionModel(TransitionDto transitionDto, string text)
	{
		if (transitionDto == null)
		{
			return ResolveTransitionModelString(text);
		}
		return new TransitionModel
		{
			Transition = transitionDto.Transition,
			Warmup = transitionDto.Warmup,
			Cpu = transitionDto.Cpu,
			Gpu = transitionDto.Gpu,
			Combined = transitionDto.Combined,
			Calibration = transitionDto.Calibration,
			LatencyWarmup = transitionDto.LatencyWarmup,
			LatencyBaseline = transitionDto.LatencyBaseline,
			LatencyLoaded = transitionDto.LatencyLoaded
		};
	}

	private static TransitionModel ResolveTransitionModelString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		string[] array = value.Split(',');
		if (array.Length == 9 && !array.Any((string value8) => !int.TryParse(value8, NumberStyles.Integer, CultureInfo.InvariantCulture, out var _)))
		{
			int[] array2 = array.Select((string value9) => int.Parse(value9, NumberStyles.Integer, CultureInfo.InvariantCulture)).ToArray();
			return new TransitionModel
			{
				Transition = array2[0],
				Warmup = array2[1],
				Cpu = array2[2],
				Gpu = array2[3],
				Combined = array2[4],
				Calibration = array2[5],
				LatencyWarmup = array2[6],
				LatencyBaseline = array2[7],
				LatencyLoaded = array2[8]
			};
		}
		return null;
	}

	internal static VersionModel3 ResolveVersionModel3(VersionDto2 versionDto2)
	{
		if (versionDto2 != null)
		{
			return new VersionModel3
			{
				Version = versionDto2.Version,
				Baseline = ResolveCountModelManager2(versionDto2.Baseline),
				Loaded = ResolveCountModelManager2(versionDto2.Loaded)
			};
		}
		return null;
	}

	private static CountModelManager2 ResolveCountModelManager2(ZeroPointDto zeroPointDto)
	{
		if (zeroPointDto != null)
		{
			CountModelManager2 countModelManager = new CountModelManager2();
			countModelManager.SetText(zeroPointDto.ZeroPoint);
			countModelManager.SetTextString(zeroPointDto.CoreEndpoint);
			countModelManager.SetText2(zeroPointDto.DisplayEndpoint);
			countModelManager.SetCountModel(ResolveCountModel(zeroPointDto.PreSignal?.TimerLatenessMs));
			countModelManager.SetIdModel6((zeroPointDto.Stages ?? new List<CumulativeMsDto>()).Select(delegate(CumulativeMsDto cumulativeMsDt10)
			{
				IdModel6 idModel2 = new IdModel6();
				idModel2.Id = cumulativeMsDt10?.Id;
				idModel2.SetCountModel(ResolveCountModel(cumulativeMsDt10?.CumulativeMs));
				return idModel2;
			}).ToArray());
			countModelManager.SetIdModel7((zeroPointDto.Segments ?? new List<DurationMsDto>()).Select(delegate(DurationMsDto durationMsDto11)
			{
				IdModel7 idModel = new IdModel7();
				idModel.Id = durationMsDto11?.Id;
				idModel.SetCountModel(ResolveCountModel(durationMsDto11?.DurationMs));
				return idModel;
			}).ToArray());
			countModelManager.SetText3(zeroPointDto.DisplayAvailability);
			countModelManager.SetText4(zeroPointDto.DisplayReason);
			return countModelManager;
		}
		return null;
	}

	internal static CountModelManager3 ResolveCountModelManager3(PhaseDto phaseDto)
	{
		if (phaseDto != null)
		{
			CountModelManager3 countModelManager = new CountModelManager3();
			countModelManager.SetDouble(phaseDto.ThroughputFps);
			countModelManager.SetDouble2(phaseDto.OnePercentLowFps);
			countModelManager.SetDouble3(phaseDto.PointOnePercentLowFps);
			countModelManager.SetCountModel(ResolveCountModel(phaseDto.FrameTimeMs));
			countModelManager.SetCountModel2(ResolveCountModel(phaseDto.CpuMs));
			countModelManager.SetCountModel3(ResolveCountModel(phaseDto.GpuMs));
			countModelManager.SetDoubleHandler3(ResolveDoubleHandler3(phaseDto.Consistency));
			return countModelManager;
		}
		return null;
	}

	private static CountModel ResolveCountModel(CountDto countDto)
	{
		if (countDto != null)
		{
			CountModel countModel = new CountModel();
			countModel.Count = countDto.Count;
			countModel.SetDouble(countDto.Min);
			countModel.SetDouble2(countDto.Max);
			countModel.SetDouble3(countDto.Mean);
			countModel.SetDouble4(countDto.Median);
			countModel.SetDouble5(countDto.P90);
			countModel.SetDouble6(countDto.P95);
			countModel.SetDouble7(countDto.P99);
			countModel.SetDouble8(countDto.P999);
			countModel.SetDouble9(countDto.Stddev);
			countModel.SetDouble10(countDto.Mad);
			countModel.SetDouble11(countDto.Cv);
			return countModel;
		}
		return null;
	}

	private static DoubleHandler3 ResolveDoubleHandler3(StallRateDto stallRateDto)
	{
		if (stallRateDto != null)
		{
			DoubleHandler3 doubleHandler = new DoubleHandler3();
			doubleHandler.SetDouble(stallRateDto.StallRate);
			doubleHandler.SetDouble2(stallRateDto.WorstFiveMeanMs);
			doubleHandler.SetDouble3(stallRateDto.FirstLastQuartileDrift);
			doubleHandler.SetDouble4(stallRateDto.LocalDeviationP95);
			doubleHandler.SetDouble5(stallRateDto.OscillationRate);
			doubleHandler.SetBoolean(stallRateDto.Bimodal);
			return doubleHandler;
		}
		return null;
	}

	internal static DebuggerModel ResolveDebuggerModel(PolicyRevisionDto2 policyRevisionDto2)
	{
		if (policyRevisionDto2?.Quality != null)
		{
			return ResolveDebuggerModelPolicyRevisionDto2(policyRevisionDto2);
		}
		return null;
	}

	private static DebuggerModel ResolveDebuggerModelPolicyRevisionDto2(PolicyRevisionDto2 policyRevisionDto2)
	{
		ClassificationVersionDto quality = policyRevisionDto2.Quality;
		HashSet<BoosterX.UI.HighBackgroundCpuMode> hashSet = new HashSet<BoosterX.UI.HighBackgroundCpuMode>();
		if (quality.Debugger)
		{
			hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.DebuggerAttached);
		}
		if (quality.RemoteSession)
		{
			hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.RemoteSession);
		}
		if (quality.OnBattery)
		{
			hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.OnBattery);
		}
		if (quality.BatterySaver)
		{
			hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.BatterySaver);
		}
		if (quality.EtwCriticalLosses > 0L)
		{
			hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.CollectionIssue);
		}
		double? num = quality.ThresholdProfile?.BackgroundCpuWarningPercent;
		foreach (BackgroundBusyPercentDto item in (policyRevisionDto2.Phases ?? new List<WarningsDto>()).Where((WarningsDto warningsDto12) => warningsDto12?.Measurement ?? false).Select((WarningsDto warningsDto13) => warningsDto13.RunQuality).Where((BackgroundBusyPercentDto backgroundBusy14) => backgroundBusy14 != null))
		{
			if (num.HasValue && item.BackgroundBusyPercent >= num.Value)
			{
				hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.HighBackgroundCpu);
			}
			if (item.FocusLost)
			{
				hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.FocusLost);
			}
			if (item.DisplayChanged)
			{
				hashSet.Add(BoosterX.UI.HighBackgroundCpuMode.DisplayChanged);
			}
		}
		DebuggerModel debuggerModel = new DebuggerModel();
		debuggerModel.SetText(quality.ClassificationVersion);
		debuggerModel.Status = quality.Status;
		debuggerModel.SetFlag(quality.Invalid);
		debuggerModel.SetFlagBoolean(quality.DiagnosticRun);
		debuggerModel.Debugger = quality.Debugger;
		debuggerModel.SetFlag2(quality.RemoteSession);
		debuggerModel.SetFlag3(quality.OnBattery);
		debuggerModel.SetFlag4(quality.BatterySaver);
		debuggerModel.SetFlag5(quality.Hypervisor);
		debuggerModel.SetFlag6(quality.DisplayDiagnosticComplete);
		debuggerModel.Issues = hashSet.ToArray();
		debuggerModel.SetString((policyRevisionDto2.Warnings ?? new List<string>()).Concat((policyRevisionDto2.Phases ?? new List<WarningsDto>()).Where((WarningsDto warningsDto15) => warningsDto15 != null).SelectMany((WarningsDto warningsDto16) => warningsDto16.Warnings ?? new List<string>())).Where((string value17) => !string.IsNullOrWhiteSpace(value17)).Distinct(StringComparer.Ordinal)
			.ToArray());
		return debuggerModel;
	}

	private static CpuModel3 ResolveCpuModel3(CpuScoreDto2 cpuScoreDto2, string text)
	{
		string text2;
		if (cpuScoreDto2 != null)
		{
			text2 = cpuScoreDto2.ModelVersion;
			if (text2 != null)
			{
				goto IL_0011;
			}
		}
		text2 = text;
		goto IL_0011;
		IL_00bd:
		object obj;
		string text3 = (string)obj;
		CpuModel3 cpuModel = new CpuModel3();
		string text4;
		cpuModel.SetText(text4);
		cpuModel.SetTextString(cpuScoreDto2?.ReferenceProfile);
		bool flag;
		cpuModel.Kind = ((!string.IsNullOrWhiteSpace(text4)) ? (flag ? BoosterX.UI.CandidateMode.Candidate : BoosterX.UI.CandidateMode.Official) : BoosterX.UI.CandidateMode.Unknown);
		bool flag2;
		cpuModel.SetFlag(flag2);
		cpuModel.SetBoolean(cpuScoreDto2?.Eligible);
		cpuModel.SetText2((flag2 && (cpuScoreDto2 == null || cpuScoreDto2.Eligible != false)) ? null : (string.IsNullOrWhiteSpace(text3) ? "score_unavailable" : text3));
		PcBenchmarkResult[] pcBenchmarkResult;
		cpuModel.SetPcBenchmarkResult(pcBenchmarkResult);
		cpuModel.Cpu = (flag2 ? cpuScoreDto2.Cpu : null);
		cpuModel.Gpu = (flag2 ? cpuScoreDto2.Gpu : null);
		cpuModel.SetDouble(flag2 ? cpuScoreDto2.Pc : null);
		cpuModel.SetDouble2(flag2 ? cpuScoreDto2.Performance : null);
		cpuModel.SetDouble3(flag2 ? cpuScoreDto2.CoreLatency : null);
		cpuModel.SetDouble4(flag2 ? cpuScoreDto2.Consistency : null);
		return cpuModel;
		IL_0011:
		text4 = text2;
		flag2 = cpuScoreDto2?.Available ?? false;
		flag = cpuScoreDto2?.Candidate ?? (text4 != null && text4.IndexOf("candidate", StringComparison.OrdinalIgnoreCase) >= 0);
		pcBenchmarkResult = ResolvePcBenchmarkResult(cpuScoreDto2);
		if (cpuScoreDto2 != null)
		{
			List<CodeDto4> ineligibleReasons = cpuScoreDto2.IneligibleReasons;
			if (ineligibleReasons != null)
			{
				CodeDto4 codeDto419 = ineligibleReasons.FirstOrDefault((CodeDto4 codeDto418) => !string.IsNullOrWhiteSpace(codeDto418?.Code));
				if (codeDto419 != null)
				{
					obj = codeDto419.Code;
					if (obj != null)
					{
						goto IL_00bd;
					}
				}
			}
		}
		obj = cpuScoreDto2?.IneligibleReason;
		goto IL_00bd;
	}

	private static PcBenchmarkResult[] ResolvePcBenchmarkResult(CpuScoreDto2 cpuScoreDto2)
	{
		List<CodeDto4> list;
		if (cpuScoreDto2 != null)
		{
			list = cpuScoreDto2.IneligibleReasons;
			if (list != null)
			{
				goto IL_0015;
			}
		}
		list = new List<CodeDto4>();
		goto IL_0015;
		IL_0015:
		IEnumerable<string> first = list.Select((CodeDto4 codeDto419) => codeDto419?.Code);
		IEnumerable<string> second;
		if (!string.IsNullOrWhiteSpace(cpuScoreDto2?.IneligibleReason))
		{
			IEnumerable<string> enumerable = new BoosterX.Core.SingleItemReadOnlyList<string>(cpuScoreDto2.IneligibleReason);
			second = enumerable;
		}
		else
		{
			IEnumerable<string> enumerable = Array.Empty<string>();
			second = enumerable;
		}
		return first.Concat(second).Where((string value20) => !string.IsNullOrWhiteSpace(value20)).Select(ResolvePcBenchmarkResultString)
			.Distinct()
			.ToArray();
	}

	internal static PcBenchmarkResult ResolvePcBenchmarkResultString(string value)
	{
		return value switch
		{
			"raw_incomplete" => (PcBenchmarkResult)3, 
			"calibration_failed" => (PcBenchmarkResult)5, 
			"run_quality_invalid" => (PcBenchmarkResult)2, 
			"raw_samples_dropped" => (PcBenchmarkResult)4, 
			"noncanonical_duration" => (PcBenchmarkResult)9, 
			"gpu_validation_failed" => (PcBenchmarkResult)6, 
			"raw_provenance_missing" => (PcBenchmarkResult)14, 
			"noncanonical_reference" => (PcBenchmarkResult)7, 
			"statistics_incompatible" => (PcBenchmarkResult)10, 
			"required_metric_missing" => (PcBenchmarkResult)12, 
			"required_metric_invalid" => (PcBenchmarkResult)13, 
			"diagnostic_configuration" => (PcBenchmarkResult)1, 
			"protocol_identity_mismatch" => (PcBenchmarkResult)15, 
			"original_capture_ineligible" => (PcBenchmarkResult)11, 
			"external_reference_override" => (PcBenchmarkResult)8, 
			"noncandidate_execution_profile" => (PcBenchmarkResult)16, 
			_ => (PcBenchmarkResult)0, 
		};
	}

	private static long? GetInt64()
	{
		try
		{
			long num = FastHWUtilsService.CalculateValue2();
			return (num <= 0L || num > 8796093022207L) ? null : new long?(num * 1048576L);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Installed RAM capacity is unavailable.", exception);
			return null;
		}
	}

	private static string FormatText(Dictionary<string, long> map)
	{
		if (map != null && map.Count != 0)
		{
			return string.Join(", ", map.Where((KeyValuePair<string, long> keyValuePair21) => keyValuePair21.Value > 0L).OrderByDescending((KeyValuePair<string, long> keyValuePair22) => keyValuePair22.Value).Select((KeyValuePair<string, long> keyValuePair23) => $"{keyValuePair23.Key} ({keyValuePair23.Value})"));
		}
		return null;
	}

	internal static ReasonModel2 ResolveReasonModel2(SubmittedDto submittedDto)
	{
		if (submittedDto != null)
		{
			ReasonModel2 reasonModel = new ReasonModel2();
			reasonModel.SetInt64(submittedDto.Submitted);
			reasonModel.SetInt642(submittedDto.Captured);
			reasonModel.SetInt643(submittedDto.Matched);
			reasonModel.SetInt644(submittedDto.Displayed);
			reasonModel.SetInt645(submittedDto.Dropped);
			reasonModel.SetInt646(submittedDto.Unmatched);
			reasonModel.SetInt647(submittedDto.Incomplete);
			reasonModel.SetDouble(submittedDto.CorrelationCoverage);
			reasonModel.SetDouble2(submittedDto.DisplayCoverage);
			reasonModel.SetText(submittedDto.CaptureStatus);
			reasonModel.Reason = submittedDto.Reason;
			reasonModel.SetReadOnlyDictionary((submittedDto.PresentModeCounts == null) ? null : new Dictionary<string, long>(submittedDto.PresentModeCounts));
			reasonModel.SetInt648(submittedDto.EtwLosses?.Events);
			reasonModel.SetInt649(submittedDto.EtwLosses?.Buffers);
			reasonModel.SetInt6410(submittedDto.EtwLosses?.OverflowedPresents);
			return reasonModel;
		}
		return null;
	}
}
