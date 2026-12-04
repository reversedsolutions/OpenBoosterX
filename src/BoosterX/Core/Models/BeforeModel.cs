using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class BeforeModel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LocalClosure
	{
		public (KeyModel8, KeyModel8) ValueTuple;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure2
	{
		public KeyModel8 KeyModel8;

		public List<LabelModel3> List;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LocalClosure3
	{
		public List<LabelModel3> List;
	}

	private readonly Func<string, string> _factory;

	private BeforeKind3 _beforeKind3;

	private string _text;

	private readonly string _text2;

	public BaselineLatencyPathModel Before { get; }

	public BaselineLatencyPathModel After { get; }

	public BaselineLatencyPathModel Third { get; private set; }

	public bool HasThird => Third != null;

	public string FirstName { get; internal set; }

	public string SecondName { get; internal set; }

	public string ThirdName { get; internal set; }

	public IReadOnlyList<LabelModel3> Rows { get; }

	public IReadOnlyList<KeyModel5> Sections { get; private set; }

	internal BeforeModel(SummaryModel summaryModel, SummaryModel summaryModel2, MetricsModel metricsModel, Func<string, string> selector)
	{
		_factory = selector;
		Before = new BaselineLatencyPathModel(summaryModel, selector);
		After = new BaselineLatencyPathModel(summaryModel2, selector);
		SetBeforeKind3(metricsModel.GetBeforeKind3());
		Rows = metricsModel.Metrics.Select((BeforeModel2 beforeModel211) => new LabelModel3(beforeModel211, selector)).ToArray();
		SetText(metricsModel.GetBeforeKind3() switch
		{
			(BeforeKind3)1 => selector("PcBenchmarkCompareProtocolIdentityMismatch"), 
			(BeforeKind3)2 => selector("PcBenchmarkCompareScoreModelMismatch"), 
			(BeforeKind3)3 => selector("PcBenchmarkCompareFingerprintMismatch"), 
			(BeforeKind3)4 => selector("PcBenchmarkCompareHardwareMismatch"), 
			(BeforeKind3)5 => selector("PcBenchmarkCompareExecutionProfileMismatch"), 
			_ => string.Empty, 
		});
		_text2 = selector("PcBenchmarkSignificancePending");
		Sections = GetKeyModel5();
		FirstName = Before.RunDate;
		SecondName = After.RunDate;
	}

	public BeforeKind3 GetBeforeKind3()
	{
		return _beforeKind3;
	}

	private void SetBeforeKind3(BeforeKind3 beforeKind3)
	{
		_beforeKind3 = beforeKind3;
	}

	public bool Validate()
	{
		return GetBeforeKind3() == (BeforeKind3)0;
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	internal void ApplySummaryModel(SummaryModel summaryModel, MetricsModel metricsModel)
	{
		BeforeModel beforeModel = new BeforeModel(Before.GetSummaryModel(), summaryModel, metricsModel, _factory);
		Third = beforeModel.After;
		Sections = ResolveKeyModel5(Sections, beforeModel.Sections);
		if (!beforeModel.Validate())
		{
			SetBeforeKind3(beforeModel.GetBeforeKind3());
			SetText(string.Join("\n", new string[2]
			{
				GetText(),
				beforeModel.GetText()
			}.Where((string value14) => !string.IsNullOrWhiteSpace(value14)).Distinct()));
		}
	}

	private IReadOnlyList<KeyModel5> ResolveKeyModel5(IReadOnlyList<KeyModel5> items, IReadOnlyList<KeyModel5> items2)
	{
		return CreateValueTuple(items, items2, (KeyModel5 keyModel515) => keyModel515.Key).Select(ResolveKeyModel5ValueTuple).ToArray();
	}

	private LabelModel3 CreateLabelModel3(string value, string text, string text2, string text3)
	{
		return new LabelModel3(value, text, text2, text3, _factory);
	}

	private LabelModel3 ResolveLabelModel3(string value, string text, string text2, string text3, double? amount4, double? amount5, bool flag6, string text7, string text8, string text9, string text10, string text11)
	{
		return new LabelModel3(value, text, text2, text3, _factory, MetricsModel.ResolveBeforeModel2(value, ResolveDouble(amount4), ResolveDouble(amount5), flag6), flag6: false)
		{
			BeforeSecondary = text7,
			AfterSecondary = text8,
			Description = text9,
			BeforeTooltip = text10,
			AfterTooltip = text11
		};
	}

	private static double? ResolveDouble(double? value)
	{
		if (value.HasValue && !double.IsNaN(value.Value) && !double.IsInfinity(value.Value))
		{
			return value;
		}
		return null;
	}

	private LabelModel3 CreateLabelModel3String(string value, string text)
	{
		return new LabelModel3(value, text, string.Empty, string.Empty, _factory, null, flag6: false)
		{
			IsHeading = true
		};
	}

	private IReadOnlyList<KeyModel5> GetKeyModel5()
	{
		SummaryModel summaryModel = Before.GetSummaryModel();
		SummaryModel summaryModel2 = After.GetSummaryModel();
		return new BoosterX.Core.ArrayReadOnlyList<KeyModel5>(new KeyModel5[6]
		{
			new KeyModel5("score", _factory("PcBenchmarkResultScoreBadge"), new BoosterX.Core.SingleItemReadOnlyList<LabelModel3>(ResolveLabelModel3("pc_score", _factory("PcBenchmarkResultScoreBadge"), Before.ScoreValue, After.ScoreValue, Before.GetCpuModel3()?.GetNullable2(), After.GetCpuModel3()?.GetNullable2(), flag6: true, null, null, null, null, null)), new BoosterX.Core.SingleItemReadOnlyList<KeyModel5>(new KeyModel5("identity", _factory("PcBenchmarkTechnicalDetails"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[8]
			{
				CreateLabelModel3("engine", _factory("PcBenchmarkEngine"), summaryModel.GetTransitionModelManager()?.GetText4(), summaryModel2.GetTransitionModelManager()?.GetText4()),
				CreateLabelModel3("contract", _factory("PcBenchmarkContract"), summaryModel.GetTransitionModelManager()?.GetText5(), summaryModel2.GetTransitionModelManager()?.GetText5()),
				CreateLabelModel3("protocol", _factory("PcBenchmarkProtocol"), summaryModel.GetTransitionModelManager()?.GetText6(), summaryModel2.GetTransitionModelManager()?.GetText6()),
				CreateLabelModel3("workload", _factory("PcBenchmarkTechnicalWorkload"), summaryModel.GetTransitionModelManager()?.GetText7(), summaryModel2.GetTransitionModelManager()?.GetText7()),
				CreateLabelModel3("fingerprint", _factory("PcBenchmarkTechnicalFingerprint"), summaryModel.GetTransitionModelManager()?.GetText10(), summaryModel2.GetTransitionModelManager()?.GetText10()),
				CreateLabelModel3("profile", _factory("PcBenchmarkProfile"), Before.Type, After.Type),
				CreateLabelModel3("profile_id", _factory("PcBenchmarkTechnicalProfileId"), summaryModel.GetTransitionModelManager()?.GetText22(), summaryModel2.GetTransitionModelManager()?.GetText22()),
				CreateLabelModel3("run_id", _factory("PcBenchmarkTechnicalRunId"), Before.RunId, After.RunId)
			})))),
			new KeyModel5("scores", _factory("PcBenchmarkFinalScores"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[3]
			{
				ResolveLabelModel3("performance_score", _factory("PcBenchmarkResultPerformanceScore"), Before.PerformanceScore, After.PerformanceScore, Before.GetCpuModel3()?.GetNullable3(), After.GetCpuModel3()?.GetNullable3(), flag6: true, null, null, null, null, null),
				ResolveLabelModel3("core_latency_score", _factory("PcBenchmarkResultCoreLatencyScore"), Before.CoreLatencyScore, After.CoreLatencyScore, Before.GetCpuModel3()?.GetNullable4(), After.GetCpuModel3()?.GetNullable4(), flag6: true, null, null, null, null, null),
				ResolveLabelModel3("consistency_score", _factory("PcBenchmarkResultConsistencyScore"), Before.ConsistencyScore, After.ConsistencyScore, Before.GetCpuModel3()?.GetNullable5(), After.GetCpuModel3()?.GetNullable5(), flag6: true, null, null, null, null, null)
			})),
			new KeyModel5("performance", _factory("PcBenchmarkResultPerformanceSection"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[6]
			{
				ResolveLabelModel3("cpu_throughput_fps", _factory("PcBenchmarkResultCpuThroughput"), Before.CpuFps, After.CpuFps, summaryModel.Cpu?.GetNullable(), summaryModel2.Cpu?.GetNullable(), flag6: true, FormatTextString(Before.CpuOnePercentLow), FormatTextString(After.CpuOnePercentLow), null, null, null),
				ResolveLabelModel3("gaming_throughput_fps", _factory("PcBenchmarkResultCombined"), Before.GamingFps, After.GamingFps, summaryModel.GetCountModelManager3()?.GetNullable(), summaryModel2.GetCountModelManager3()?.GetNullable(), flag6: true, FormatTextString(Before.GamingOnePercentLow), FormatTextString(After.GamingOnePercentLow), null, null, null),
				ResolveLabelModel3("gpu_geometry_fps", _factory("PcBenchmarkResultGpuGeometry"), Before.GeometryFps, After.GeometryFps, summaryModel.Gpu?.GetCountModelManager3()?.GetNullable(), summaryModel2.Gpu?.GetCountModelManager3()?.GetNullable(), flag6: true, null, null, null, null, null),
				ResolveLabelModel3("gpu_shader_fps", _factory("PcBenchmarkResultGpuShader"), Before.ShaderFps, After.ShaderFps, summaryModel.Gpu?.GetCountModelManager32()?.GetNullable(), summaryModel2.Gpu?.GetCountModelManager32()?.GetNullable(), flag6: true, null, null, null, null, null),
				ResolveLabelModel3("gpu_compute_fps", _factory("PcBenchmarkResultGpuCompute"), Before.ComputeFps, After.ComputeFps, summaryModel.Gpu?.GetCountModelManager33()?.GetNullable(), summaryModel2.Gpu?.GetCountModelManager33()?.GetNullable(), flag6: true, null, null, null, null, null),
				ResolveLabelModel3("frame_time_p99_ms", _factory("PcBenchmarkFrameTimeP99"), Before.FrameTimeP99, After.FrameTimeP99, summaryModel.GetCountModelManager3()?.GetCountModel()?.GetNullable7(), summaryModel2.GetCountModelManager3()?.GetCountModel()?.GetNullable7(), flag6: false, null, null, null, null, null)
			}), GetKeyModel52()),
			new KeyModel5("latency", _factory("PcBenchmarkLatencyTitle"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[4]
			{
				ResolveLabelModel3("baseline_core_latency_ms", FormatText("PcBenchmarkResultCoreLatency", flag: false), Before.BaselineLatency, After.BaselineLatency, summaryModel.GetScoreModel()?.GetCountModel()?.GetNullable4(), summaryModel2.GetScoreModel()?.GetCountModel()?.GetNullable4(), flag6: false, null, null, null, null, null),
				ResolveLabelModel3("loaded_core_latency_ms", FormatText("PcBenchmarkResultCoreLatency", flag: true), Before.LoadedLatency, After.LoadedLatency, summaryModel.GetScoreModel()?.GetCountModel2()?.GetNullable4(), summaryModel2.GetScoreModel()?.GetCountModel2()?.GetNullable4(), flag6: false, "P95: " + Before.LoadedLatencyP95 + "\nP99: " + Before.LoadedLatencyP99, "P95: " + After.LoadedLatencyP95 + "\nP99: " + After.LoadedLatencyP99, null, null, null),
				ResolveLabelModel3("baseline_pc_latency_ms", FormatText("PcBenchmarkResultPcLatency", flag: false), Before.BaselineLatencyPath.Total, After.BaselineLatencyPath.Total, Before.BaselineLatencyPath.GetNullable(), After.BaselineLatencyPath.GetNullable(), flag6: false, null, null, null, Before.BaselineLatencyPath.GetText2(), After.BaselineLatencyPath.GetText2()),
				ResolveLabelModel3("loaded_pc_latency_ms", FormatText("PcBenchmarkResultPcLatency", flag: true), Before.LoadedLatencyPath.Total, After.LoadedLatencyPath.Total, Before.LoadedLatencyPath.GetNullable(), After.LoadedLatencyPath.GetNullable(), flag6: false, null, null, null, Before.LoadedLatencyPath.GetText2(), After.LoadedLatencyPath.GetText2())
			}), GetKeyModel53()),
			new KeyModel5("hardware", _factory("PcBenchmarkResultHardware"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[6]
			{
				CreateLabelModel3("cpu", _factory("PcBenchmarkResultCpuLabel"), Before.CpuName, After.CpuName),
				CreateLabelModel3("gpu", _factory("PcBenchmarkResultGpuLabel"), Before.GpuName, After.GpuName),
				CreateLabelModel3("ram", _factory("PcBenchmarkResultRamLabel"), Before.Ram, After.Ram),
				CreateLabelModel3("driver", _factory("PcBenchmarkResultDriverLabel"), Before.Driver, After.Driver),
				CreateLabelModel3("windows", _factory("PcBenchmarkRuntimeLabel"), Before.OperatingSystem, After.OperatingSystem),
				CreateLabelModel3("vram", _factory("PcBenchmarkResultVramLabel"), Before.Vram, After.Vram)
			}), GetKeyModel54()),
			new KeyModel5("quality", _factory("PcBenchmarkResultRunQuality"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[2]
			{
				CreateLabelModel3("status", _factory("PcBenchmarkCompareRunStatus"), Before.QualityStatus, After.QualityStatus),
				CreateLabelModel3("conditions", _factory("PcBenchmarkResultQualityDetails"), Before.HasQualityIssues ? string.Join("\n", Before.QualityIssues) : Before.QualityStatus, After.HasQualityIssues ? string.Join("\n", After.QualityIssues) : After.QualityStatus)
			}), new BoosterX.Core.SingleItemReadOnlyList<KeyModel5>(new KeyModel5("score_status", _factory("PcBenchmarkCompareScoreStatus"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[2]
			{
				CreateLabelModel3("kind", _factory("PcBenchmarkCompareScoreStatus"), Before.ScoreLabel, After.ScoreLabel),
				CreateLabelModel3("reason", _factory("PcBenchmarkCaptureReason"), Before.ScoreNotice, After.ScoreNotice)
			}))))
		});
	}

	private IReadOnlyList<KeyModel5> GetKeyModel52()
	{
		List<KeyModel5> list = new List<KeyModel5>();
		LocalClosure localClosure = default(LocalClosure);
		LocalClosure2 localClosure2 = default(LocalClosure2);
		foreach (var item in CreateValueTuple(Before.PerformanceSections, After.PerformanceSections, (KeyModel8 keyModel817) => keyModel817.Key))
		{
			localClosure.ValueTuple = item;
			localClosure2.KeyModel8 = localClosure.ValueTuple.Item1 ?? localClosure.ValueTuple.Item2;
			localClosure2.List = new List<LabelModel3>();
			CountModelManager3 countModelManager = ResolveCountModelManager3(Before.GetSummaryModel(), ref localClosure2);
			CountModelManager3 countModelManager2 = ResolveCountModelManager3(After.GetSummaryModel(), ref localClosure2);
			AddEntry("PcBenchmarkOnePercentLow", countModelManager?.GetNullable2(), countModelManager2?.GetNullable2(), ref localClosure2);
			AddEntry("PcBenchmarkPointOnePercentLow", countModelManager?.GetNullable3(), countModelManager2?.GetNullable3(), ref localClosure2);
			AddEntryString("PcBenchmarkLeaderboardFrameTime", (KeyModel13 keyModel1319) => keyModel1319.Frame, (KeyModel13 keyModel1320) => keyModel1320.GetNullable(), ref localClosure, ref localClosure2);
			AddEntryString("PcBenchmarkCpuInterval", (KeyModel13 keyModel1321) => keyModel1321.Cpu, (KeyModel13 keyModel1322) => keyModel1322.GetNullable2(), ref localClosure, ref localClosure2);
			AddEntryString("PcBenchmarkGpuInterval", (KeyModel13 keyModel1323) => keyModel1323.Gpu, (KeyModel13 keyModel1324) => keyModel1324.GetNullable3(), ref localClosure, ref localClosure2);
			list.Add(new KeyModel5(localClosure2.KeyModel8.Key, localClosure2.KeyModel8.Title, localClosure2.List));
		}
		return list;
	}

	private IReadOnlyList<KeyModel5> GetKeyModel53()
	{
		if (!Before.HasLatencyBreakdown && !After.HasLatencyBreakdown)
		{
			return Array.Empty<KeyModel5>();
		}
		return new BoosterX.Core.ArrayReadOnlyList<KeyModel5>(new KeyModel5[2]
		{
			ResolveKeyModel5String("PcBenchmarkResultBaseline", Before.BaselineLatencyPath, After.BaselineLatencyPath),
			ResolveKeyModel5String("PcBenchmarkResultLoaded", Before.LoadedLatencyPath, After.LoadedLatencyPath)
		});
	}

	private IReadOnlyList<KeyModel5> GetKeyModel54()
	{
		List<KeyModel5> list = new List<KeyModel5>();
		foreach (var item in CreateValueTuple(Before.DetailedProfileSections, After.DetailedProfileSections, (TitleModel14 titleModel1426) => titleModel1426.Key))
		{
			TitleModel14 titleModel1427 = item.Item1 ?? item.Item2;
			list.Add(new KeyModel5(titleModel1427.Key, titleModel1427.Title, CreateValueTuple(item.Item1?.Rows, item.Item2?.Rows, (IsHeadingModel isHeadingModel27) => isHeadingModel27.Key).Select(ResolveLabelModel32).ToArray()));
		}
		if (Before.HasPresentation || After.HasPresentation)
		{
			list.Add(new KeyModel5("presentation", _factory("PcBenchmarkPresentationMode"), new BoosterX.Core.ArrayReadOnlyList<LabelModel3>(new LabelModel3[4]
			{
				CreateLabelModel3("path", _factory("PcBenchmarkProfilePresentationPath"), Before.PresentationPath, After.PresentationPath),
				CreateLabelModel3("options", _factory("PcBenchmarkComparePresentationOptions"), Before.PresentationOptions, After.PresentationOptions),
				CreateLabelModel3("baseline_mode", _factory("PcBenchmarkResultBaseline"), Before.BaselinePresentationSummary, After.BaselinePresentationSummary),
				CreateLabelModel3("loaded_mode", _factory("PcBenchmarkResultLoaded"), Before.LoadedPresentationSummary, After.LoadedPresentationSummary)
			})));
		}
		if (Before.HasPresentMonDetails || After.HasPresentMonDetails)
		{
			(KeyModel6, KeyModel6)[] source = CreateValueTuple(Before.PresentMonRows, After.PresentMonRows, (KeyModel6 keyModel628) => keyModel628.Key).ToArray();
			list.Add(new KeyModel5("presentmon_baseline", _factory("PcBenchmarkPresentMonDetails") + " / " + _factory("PcBenchmarkResultBaseline"), source.Select(ResolveLabelModel33).ToArray()));
			list.Add(new KeyModel5("presentmon_loaded", _factory("PcBenchmarkPresentMonDetails") + " / " + _factory("PcBenchmarkResultLoaded"), source.Select(ResolveLabelModel34).ToArray()));
		}
		return list;
	}

	private static IEnumerable<(T, T)> CreateValueTuple<T>(IEnumerable<T> items, IEnumerable<T> items2, Func<T, string> selector) where T : class
	{
		T[] array = (items ?? Array.Empty<T>()).ToArray();
		T[] array2 = (items2 ?? Array.Empty<T>()).ToArray();
		Dictionary<string, T> dictionary = array.ToDictionary(selector, StringComparer.Ordinal);
		Dictionary<string, T> dictionary2 = array2.ToDictionary(selector, StringComparer.Ordinal);
		foreach (string item in array.Concat(array2).Select(selector).Distinct(StringComparer.Ordinal))
		{
			dictionary.TryGetValue(item, out var value);
			dictionary2.TryGetValue(item, out var value2);
			yield return (value, value2);
		}
	}

	private KeyModel5 ResolveKeyModel5ValueTuple((KeyModel5, KeyModel5) valueTuple)
	{
		KeyModel5 keyModel = valueTuple.Item1 ?? valueTuple.Item2;
		LabelModel3[] items = CreateValueTuple(valueTuple.Item1?.Rows, valueTuple.Item2?.Rows, (LabelModel3 labelModel316) => labelModel316.Key).Select(ResolveLabelModel3ValueTuple).ToArray();
		return new KeyModel5(keyModel.Key, keyModel.Title, items, ResolveKeyModel5(valueTuple.Item1?.Details, valueTuple.Item2?.Details));
	}

	private LabelModel3 ResolveLabelModel3ValueTuple((LabelModel3, LabelModel3) valueTuple)
	{
		LabelModel3 obj = valueTuple.Item1 ?? new LabelModel3(valueTuple.Item2.Key, valueTuple.Item2.Label, valueTuple.Item2.Before, null, _factory)
		{
			IsHeading = valueTuple.Item2.IsHeading,
			Description = valueTuple.Item2.Description,
			BeforeSecondary = valueTuple.Item2.BeforeSecondary,
			BeforeTooltip = valueTuple.Item2.BeforeTooltip
		};
		LabelModel3 item = valueTuple.Item2;
		string text;
		if (item != null)
		{
			text = item.After;
			if (text != null)
			{
				goto IL_00a5;
			}
		}
		text = _factory("PcBenchmarkUnavailable");
		goto IL_00a5;
		IL_00a5:
		obj.Third = text;
		obj.ThirdSecondary = valueTuple.Item2?.AfterSecondary;
		obj.ThirdTooltip = valueTuple.Item2?.AfterTooltip;
		obj.ThirdDelta = valueTuple.Item2?.Delta;
		obj.ThirdDeltaBrush = valueTuple.Item2?.DeltaBrush;
		return obj;
	}

	private string FormatText(string value, bool flag)
	{
		return _factory(value) + " / " + _factory(flag ? "PcBenchmarkResultLoaded" : "PcBenchmarkResultBaseline");
	}

	private string FormatTextString(string value)
	{
		return _factory("PcBenchmarkOnePercentLow") + ": " + value;
	}

	internal static CountModelManager3 ResolveCountModelManager3(SummaryModel summaryModel, ref LocalClosure2 localClosure2)
	{
		return localClosure2.KeyModel8.Key switch
		{
			"PcBenchmarkResultGpuCompute" => summaryModel.Gpu?.GetCountModelManager33(), 
			"PcBenchmarkResultGpuShader" => summaryModel.Gpu?.GetCountModelManager32(), 
			"PcBenchmarkResultGpuGeometry" => summaryModel.Gpu?.GetCountModelManager3(), 
			"PcBenchmarkResultCombined" => summaryModel.GetCountModelManager3(), 
			"PcBenchmarkResultCpuThroughput" => summaryModel.Cpu, 
			_ => null, 
		};
	}

	private void AddEntry(string value, double? amount, double? amount2, ref LocalClosure2 localClosure2)
	{
		if (amount.HasValue || amount2.HasValue)
		{
			localClosure2.List.Add(ResolveLabelModel3(value, _factory(value), PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(amount, _factory), PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(amount2, _factory), amount, amount2, flag6: true, null, null, null, null, null));
		}
	}

	private void AddEntryString(string value, Func<KeyModel13, string> selector, Func<KeyModel13, double?> selector2, ref LocalClosure localClosure, ref LocalClosure2 localClosure2)
	{
		(KeyModel13, KeyModel13)[] array = CreateValueTuple(localClosure.ValueTuple.Item1?.Rows, localClosure.ValueTuple.Item2?.Rows, (KeyModel13 keyModel1318) => keyModel1318.Key).Where(delegate((KeyModel13, KeyModel13) valueTuple30)
		{
			if (valueTuple30.Item1 != null && selector(valueTuple30.Item1) != "-")
			{
				return true;
			}
			return valueTuple30.Item2 != null && selector(valueTuple30.Item2) != "-";
		}).ToArray();
		if (array.Length != 0)
		{
			localClosure2.List.Add(CreateLabelModel3String(value, _factory(value)));
			(KeyModel13, KeyModel13)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(KeyModel13, KeyModel13) tuple = array2[i];
				KeyModel13 keyModel1319 = tuple.Item1 ?? tuple.Item2;
				string text = ((tuple.Item1 == null) ? null : selector(tuple.Item1));
				string text2 = ((tuple.Item2 == null) ? null : selector(tuple.Item2));
				localClosure2.List.Add((keyModel1319.Key == "PcBenchmarkStatSamples") ? CreateLabelModel3(value + "/" + keyModel1319.Key, keyModel1319.Name, text, text2) : ResolveLabelModel3(value + "/" + keyModel1319.Key, keyModel1319.Name, text, text2, (tuple.Item1 == null) ? null : selector2(tuple.Item1), (tuple.Item2 == null) ? null : selector2(tuple.Item2), flag6: false, null, null, null, null, null));
			}
		}
	}

	private KeyModel5 ResolveKeyModel5String(string value, RowsModel rowsModel, RowsModel rowsModel2)
	{
		LocalClosure3 localClosure = default(LocalClosure3);
		localClosure.List = new List<LabelModel3>();
		AddEntryNumberModel3(rowsModel.Rows, rowsModel2.Rows, ref localClosure);
		localClosure.List.Add(CreateLabelModel3String("diagnostic_intervals", _factory("PcBenchmarkLatencyDetails")));
		AddEntryNumberModel3(rowsModel.Details, rowsModel2.Details, ref localClosure);
		return new KeyModel5(value, _factory(value), localClosure.List);
	}

	private void AddEntryNumberModel3(IReadOnlyList<NumberModel3> items, IReadOnlyList<NumberModel3> items2, ref LocalClosure3 localClosure3)
	{
		foreach (var item in CreateValueTuple(items, items2, (NumberModel3 numberModel325) => numberModel325.Key))
		{
			NumberModel3 numberModel326 = item.Item1 ?? item.Item2;
			localClosure3.List.Add(ResolveLabelModel3(numberModel326.Key, (string.IsNullOrEmpty(numberModel326.Number) ? string.Empty : (numberModel326.Number + "  ")) + numberModel326.Label, item.Item1?.Delta, item.Item2?.Delta, item.Item1?.GetNullable(), item.Item2?.GetNullable(), flag6: false, _factory("PcBenchmarkLatencyCumulative") + ": " + item.Item1?.GetText(), _factory("PcBenchmarkLatencyCumulative") + ": " + item.Item2?.GetText(), numberModel326.Description, item.Item1?.GetText2(), item.Item2?.GetText2()));
		}
	}

	private LabelModel3 ResolveLabelModel32((IsHeadingModel, IsHeadingModel) valueTuple)
	{
		return CreateLabelModel3((valueTuple.Item1 ?? valueTuple.Item2).Key, (valueTuple.Item1 ?? valueTuple.Item2).Name, valueTuple.Item1?.Value, valueTuple.Item2?.Value);
	}

	private LabelModel3 ResolveLabelModel33((KeyModel6, KeyModel6) valueTuple)
	{
		return CreateLabelModel3((valueTuple.Item1 ?? valueTuple.Item2).Key, (valueTuple.Item1 ?? valueTuple.Item2).Name, valueTuple.Item1?.Baseline, valueTuple.Item2?.Baseline);
	}

	private LabelModel3 ResolveLabelModel34((KeyModel6, KeyModel6) valueTuple)
	{
		return CreateLabelModel3((valueTuple.Item1 ?? valueTuple.Item2).Key, (valueTuple.Item1 ?? valueTuple.Item2).Name, valueTuple.Item1?.Loaded, valueTuple.Item2?.Loaded);
	}
}
