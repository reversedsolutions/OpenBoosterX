using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.PcBenchmark;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class BaselineLatencyPathModel : ObservableViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public bool IsEnabled;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure2
	{
		public string Text;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LocalClosure3
	{
		public BaselineLatencyPathModel BaselineLatencyPathModel;

		public List<KeyModel6> List;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure4
	{
		public Func<string, string> Factory;

		public List<KeyModel8> List;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure5
	{
		public CountModelManager3 CountModelManager3;

		public List<KeyModel13> List;
	}

	private readonly Func<string, string> _firstComponentLabel;

	private bool _isLoadedLatencySelected;

	private readonly SummaryModel _summaryModel;

	public RowsModel BaselineLatencyPath { get; }

	public RowsModel LoadedLatencyPath { get; }

	public IReadOnlyList<NumberModel4> LatencyComparisonRows { get; }

	public IReadOnlyList<NumberModel4> LatencyDiagnosticRows { get; }

	public bool HasLatencyBreakdown
	{
		get
		{
			if (!BaselineLatencyPath.GetFlag())
			{
				return LoadedLatencyPath.GetFlag();
			}
			return true;
		}
	}

	public RowsModel SelectedLatencyPath
	{
		get
		{
			if (!IsLoadedLatencySelected)
			{
				return BaselineLatencyPath;
			}
			return LoadedLatencyPath;
		}
	}

	public bool IsLoadedLatencySelected
	{
		get
		{
			return _isLoadedLatencySelected;
		}
		set
		{
			SetProperty(ref _isLoadedLatencySelected, value, "IsLoadedLatencySelected", null, new string[2] { "IsBaselineLatencySelected", "SelectedLatencyPath" });
		}
	}

	public bool IsBaselineLatencySelected
	{
		get
		{
			return !IsLoadedLatencySelected;
		}
		set
		{
			if (value)
			{
				IsLoadedLatencySelected = false;
			}
		}
	}

	public bool IsOld
	{
		get
		{
			Int64Handler3 int64Handler = BoosterX.Modules.PcBenchmark.PcBenchmarkService.GetInstance().GetInt64Handler3();
			if (int64Handler == null)
			{
				return GetSummaryModel().GetTransitionModelManager()?.GetText12() == "score-model-1.2-candidate-1";
			}
			return GetSummaryModel().GetTransitionModelManager()?.GetText2() != int64Handler.GetText3();
		}
	}

	public string ScoreValue => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuModel3()?.GetNullable2(), _firstComponentLabel);

	public string ScoreLabel
	{
		get
		{
			CpuModel3 score = GetSummaryModel().Score;
			if (score == null || score.Kind != BoosterX.UI.CandidateMode.Official)
			{
				CpuModel3 score2 = GetSummaryModel().Score;
				if (score2 != null && score2.GetFlag() && GetSummaryModel().Score.GetNullable() == false)
				{
					return _firstComponentLabel("PcBenchmarkDiagnosticScore");
				}
				return _firstComponentLabel("PcBenchmarkCandidateScore");
			}
			return _firstComponentLabel("PcBenchmarkOfficialScore");
		}
	}

	public string ScoreBadge
	{
		get
		{
			CpuModel3 score = GetSummaryModel().Score;
			if (score == null || score.Kind != BoosterX.UI.CandidateMode.Official)
			{
				if (!IsOld)
				{
					CpuModel3 score2 = GetSummaryModel().Score;
					if (score2 == null || score2.GetNullable() != false)
					{
						return _firstComponentLabel("PcBenchmarkCandidateBadge");
					}
					return _firstComponentLabel("PcBenchmarkUnrankedBadge");
				}
				return "Old";
			}
			return _firstComponentLabel("PcBenchmarkOfficialBadge");
		}
	}

	public string Type => PcBenchmarkWarningBatterySaverHelper.FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText21(), _firstComponentLabel);

	public MaterialIconKind ProfileIcon => PcBenchmarkWarningBatterySaverHelper.ResolveMaterialIconKind(GetSummaryModel().GetTransitionModelManager()?.GetText21());

	public bool IsScoreAvailable
	{
		get
		{
			CpuModel3 cpuModel = GetCpuModel3();
			if (cpuModel != null && cpuModel.GetFlag())
			{
				return GetCpuModel3().GetNullable2().HasValue;
			}
			return false;
		}
	}

	public bool IsScoreIneligible
	{
		get
		{
			CpuModel3 score = GetSummaryModel().Score;
			if (score == null)
			{
				return false;
			}
			return score.GetNullable() == false;
		}
	}

	public bool HasScoreNotice
	{
		get
		{
			if (!IsOld && IsScoreAvailable)
			{
				return IsScoreIneligible;
			}
			return true;
		}
	}

	public bool IsCandidatePublicationAvailable => string.Equals(GetSummaryModel().GetTransitionModelManager()?.GetText21(), "candidate", StringComparison.Ordinal);

	public string ScoreNotice
	{
		get
		{
			if (IsScoreAvailable)
			{
				if (!IsScoreIneligible)
				{
					if (!IsOld)
					{
						return string.Empty;
					}
					return _firstComponentLabel("PcBenchmarkOldScoreNotice");
				}
				return _firstComponentLabel("PcBenchmarkScoreIneligible") + ": " + GetText();
			}
			return _firstComponentLabel("PcBenchmarkScoreUnavailable") + FormatText2(GetCpuModel3()?.GetText3());
		}
	}

	public bool HasCpuGpuScore
	{
		get
		{
			CpuModel3 cpuModel = GetCpuModel3();
			if (cpuModel != null && cpuModel.Cpu.HasValue)
			{
				return GetCpuModel3()?.Gpu.HasValue ?? false;
			}
			return false;
		}
	}

	public string FirstComponentLabel => _firstComponentLabel(HasCpuGpuScore ? "PcBenchmarkCpuScore" : "PcBenchmarkResultPerformanceScore");

	public string SecondComponentLabel => _firstComponentLabel(HasCpuGpuScore ? "PcBenchmarkGpuScore" : "PcBenchmarkResultCoreLatencyScore");

	public string ThirdComponentLabel => _firstComponentLabel(HasCpuGpuScore ? "PcBenchmarkResultCoreLatencyScore" : "PcBenchmarkResultConsistencyScore");

	public string FirstComponentTooltip => _firstComponentLabel(HasCpuGpuScore ? "PcBenchmarkCpuScoreTooltip" : "PcBenchmarkResultPerformanceScoreTooltip");

	public string SecondComponentTooltip => _firstComponentLabel(HasCpuGpuScore ? "PcBenchmarkGpuScoreTooltip" : "PcBenchmarkResultCoreLatencyScoreTooltip");

	public string ThirdComponentTooltip => _firstComponentLabel(HasCpuGpuScore ? "PcBenchmarkResultCoreLatencyScoreTooltip" : "PcBenchmarkResultConsistencyScoreTooltip");

	public string FirstComponentScore => PcBenchmarkWarningBatterySaverHelper.FormatText(HasCpuGpuScore ? GetCpuModel3().Cpu : GetCpuModel3()?.GetNullable3(), _firstComponentLabel);

	public string SecondComponentScore => PcBenchmarkWarningBatterySaverHelper.FormatText(HasCpuGpuScore ? GetCpuModel3().Gpu : GetCpuModel3()?.GetNullable4(), _firstComponentLabel);

	public string ThirdComponentScore => PcBenchmarkWarningBatterySaverHelper.FormatText(HasCpuGpuScore ? GetCpuModel3().GetNullable4() : GetCpuModel3()?.GetNullable5(), _firstComponentLabel);

	public string PerformanceScore => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuModel3()?.GetNullable3(), _firstComponentLabel);

	public string CpuFps => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().Cpu?.GetNullable(), _firstComponentLabel);

	public string CpuOnePercentLow => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().Cpu?.GetNullable2(), _firstComponentLabel);

	public string GeometryFps => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().Gpu?.GetCountModelManager3()?.GetNullable(), _firstComponentLabel);

	public string ShaderFps => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().Gpu?.GetCountModelManager32()?.GetNullable(), _firstComponentLabel);

	public string ComputeFps => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().Gpu?.GetCountModelManager33()?.GetNullable(), _firstComponentLabel);

	public string GamingFps => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().GetCountModelManager3()?.GetNullable(), _firstComponentLabel);

	public string GamingOnePercentLow => PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(GetSummaryModel().GetCountModelManager3()?.GetNullable2(), _firstComponentLabel);

	public string BaselineLatency => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().GetScoreModel()?.GetCountModel()?.GetNullable4(), _firstComponentLabel);

	public string LoadedLatency => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().GetScoreModel()?.GetCountModel2()?.GetNullable4(), _firstComponentLabel);

	public string LoadedLatencyP95 => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().GetScoreModel()?.GetCountModel2()?.GetNullable6(), _firstComponentLabel);

	public string LoadedLatencyP99 => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().GetScoreModel()?.GetCountModel2()?.GetNullable7(), _firstComponentLabel);

	public string CoreLatencyScore => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuModel3()?.GetNullable4(), _firstComponentLabel);

	public bool DisplayAvailable => GetSummaryModel().Display?.GetFlag() ?? false;

	public string DisplayBaseline => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().Display?.GetCountModel()?.GetNullable4(), _firstComponentLabel);

	public string DisplayLoaded => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().Display?.GetCountModel2()?.GetNullable4(), _firstComponentLabel);

	public string DisplayReason
	{
		get
		{
			if (!string.Equals(GetSummaryModel().Display?.GetText(), "completed", StringComparison.OrdinalIgnoreCase))
			{
				return FormatText2(GetSummaryModel().Display?.GetText()).TrimStart(' ', ':');
			}
			return string.Empty;
		}
	}

	public string PresentationPath => FormatTextString((!string.IsNullOrWhiteSpace(GetSummaryModel().GetBaselineModel2()?.Path)) ? GetSummaryModel().GetBaselineModel2().Path : GetSummaryModel().GetSchemaVersionDto()?.BenchmarkEnvironment?.PresentationPath);

	public bool HasPresentation
	{
		get
		{
			if (string.IsNullOrWhiteSpace(GetSummaryModel().GetBaselineModel2()?.Path) && string.IsNullOrWhiteSpace(GetSummaryModel().GetSchemaVersionDto()?.BenchmarkEnvironment?.PresentationPath))
			{
				return HasPresentMonDetails;
			}
			return true;
		}
	}

	public string PresentationOptions => string.Join(" · ", new string[3]
	{
		FormatText4("PcBenchmarkTearing", GetSummaryModel().GetBaselineModel2()?.GetNullable()),
		FormatText4("PcBenchmarkWaitableSwapChain", GetSummaryModel().GetBaselineModel2()?.GetNullable2()),
		string.IsNullOrWhiteSpace(GetSummaryModel().GetBaselineModel2()?.GetText5()) ? null : ("HUD: " + GetSummaryModel().GetBaselineModel2().GetText5())
	}.Where((string value8) => value8 != null));

	public string BaselinePresentationSummary => FormatTextReasonModel2(GetSummaryModel().GetBaselineModel2()?.Baseline);

	public string LoadedPresentationSummary => FormatTextReasonModel2(GetSummaryModel().GetBaselineModel2()?.Loaded);

	public bool HasPresentMonDetails
	{
		get
		{
			if (GetSummaryModel().GetBaselineModel2()?.Baseline == null)
			{
				return GetSummaryModel().GetBaselineModel2()?.Loaded != null;
			}
			return true;
		}
	}

	public IReadOnlyList<KeyModel6> PresentMonRows { get; }

	public IReadOnlyList<KeyModel8> PerformanceSections { get; }

	public bool HasPerformanceDetails => PerformanceSections.Count > 0;

	public string ConsistencyScore => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuModel3()?.GetNullable5(), _firstComponentLabel);

	public string FrameTimeP99 => PcBenchmarkWarningBatterySaverHelper.FormatText2(GetSummaryModel().GetCountModelManager3()?.GetCountModel()?.GetNullable7(), _firstComponentLabel);

	public string QualityStatus
	{
		get
		{
			DebuggerModel debuggerModel = GetSummaryModel().GetDebuggerModel();
			if (debuggerModel == null || !debuggerModel.GetFlag())
			{
				if (QualityIssues.Count == 0)
				{
					return _firstComponentLabel("PcBenchmarkQualityGood");
				}
				return _firstComponentLabel("PcBenchmarkQualityWarning");
			}
			return _firstComponentLabel("PcBenchmarkQualityInvalid");
		}
	}

	public bool QualityInvalid => GetSummaryModel().GetDebuggerModel()?.GetFlag() ?? false;

	public IReadOnlyList<string> QualityIssues { get; }

	public bool HasQualityIssues => QualityIssues.Count != 0;

	public bool HasQualityDiagnostics
	{
		get
		{
			DebuggerModel debuggerModel = GetSummaryModel().GetDebuggerModel();
			object obj;
			if (debuggerModel != null)
			{
				obj = debuggerModel.GetReadOnlyList();
				if (obj != null)
				{
					goto IL_0020;
				}
			}
			obj = Array.Empty<string>();
			goto IL_0020;
			IL_0020:
			return ((IEnumerable<string>)obj).Any(PcBenchmarkWarningBatterySaverHelper.Matches);
		}
	}

	public string QualityDiagnostics
	{
		get
		{
			if (!HasQualityDiagnostics)
			{
				return string.Empty;
			}
			return _firstComponentLabel("PcBenchmarkCpuBackgroundDiagnostic");
		}
	}

	public string EngineWarnings
	{
		get
		{
			string newLine = Environment.NewLine;
			DebuggerModel debuggerModel = GetSummaryModel().GetDebuggerModel();
			object obj;
			if (debuggerModel != null)
			{
				obj = debuggerModel.GetReadOnlyList();
				if (obj != null)
				{
					goto IL_0025;
				}
			}
			obj = Array.Empty<string>();
			goto IL_0025;
			IL_0025:
			return string.Join(newLine, PcBenchmarkWarningBatterySaverHelper.ResolveString((IEnumerable<string>)obj, _firstComponentLabel));
		}
	}

	public bool HasEngineWarnings => !string.IsNullOrWhiteSpace(EngineWarnings);

	public string CpuName => FormatTextString(GetSummaryModel().GetOperatingSystemModel()?.CpuModel);

	public string GpuName => FormatTextString(PcBenchmarkRuntimeUnknownHelper.FormatText2(GetSummaryModel().GetOperatingSystemModel()?.RuntimeEnvironment, GetSummaryModel().GetOperatingSystemModel()?.GpuAdapterName, _firstComponentLabel));

	public string Ram
	{
		get
		{
			long? num = GetSummaryModel().GetSchemaVersionDto()?.Memory?.GetInt64() ?? GetSummaryModel().GetOperatingSystemModel()?.RamBytes;
			if (num.HasValue)
			{
				long valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault > 0L)
				{
					return PcBenchmarkWarningBatterySaverHelper.FormatTextInt64(valueOrDefault, _firstComponentLabel);
				}
			}
			return _firstComponentLabel("PcBenchmarkUnavailable");
		}
	}

	public string Driver => FormatTextString(GetSummaryModel().GetOperatingSystemModel()?.DriverVersion);

	public string OperatingSystem
	{
		get
		{
			SchemaVersionDto3 schemaVersionDto = GetSummaryModel().GetOperatingSystemModel()?.RuntimeEnvironment;
			SchemaVersionDto schemaVersionDto2 = GetSummaryModel().GetSchemaVersionDto();
			object obj;
			if (schemaVersionDto2 != null)
			{
				ProductModel windows = schemaVersionDto2.Windows;
				if (windows != null)
				{
					obj = windows.Product;
					if (obj != null)
					{
						goto IL_0056;
					}
				}
			}
			obj = GetSummaryModel().GetOperatingSystemModel()?.OperatingSystem;
			goto IL_0056;
			IL_0056:
			return FormatTextString(PcBenchmarkRuntimeUnknownHelper.FormatText(schemaVersionDto, (string)obj, _firstComponentLabel));
		}
	}

	public string Vram
	{
		get
		{
			long? num = GetSummaryModel().GetOperatingSystemModel()?.VramBytes;
			if (num.HasValue && num.GetValueOrDefault() > 0L)
			{
				return PcBenchmarkWarningBatterySaverHelper.FormatTextInt64(GetSummaryModel().GetOperatingSystemModel().VramBytes.Value, _firstComponentLabel);
			}
			return _firstComponentLabel("PcBenchmarkUnavailable");
		}
	}

	public IReadOnlyList<TitleModel14> DetailedProfileSections { get; }

	public bool HasDetailedProfile
	{
		get
		{
			if (DetailedProfileSections.Count <= 0)
			{
				return HasPresentation;
			}
			return true;
		}
	}

	public string RunDate
	{
		get
		{
			if (GetSummaryModel().Summary != null && !(GetSummaryModel().Summary.GetDateTimeOffset() == default(DateTimeOffset)))
			{
				return GetSummaryModel().Summary.GetDateTimeOffset().ToLocalTime().ToString("g", CultureInfo.CurrentCulture);
			}
			return _firstComponentLabel("PcBenchmarkUnavailable");
		}
	}

	public string RunId => GetSummaryModel().Summary.RunId;

	public string TechnicalIdentity => string.Join(Environment.NewLine, _firstComponentLabel("PcBenchmarkEngine") + ": " + FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText4()), _firstComponentLabel("PcBenchmarkContract") + ": " + FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText5()), _firstComponentLabel("PcBenchmarkProtocol") + ": " + FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText6()), _firstComponentLabel("PcBenchmarkTechnicalWorkload") + ": " + FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText7()), _firstComponentLabel("PcBenchmarkTechnicalFingerprint") + ": " + FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText10()), _firstComponentLabel("PcBenchmarkProfile") + ": " + FormatTextString(GetSummaryModel().GetTransitionModelManager()?.GetText21()), _firstComponentLabel("PcBenchmarkTechnicalProfileId") + ": " + FormatText(GetSummaryModel().GetTransitionModelManager()?.GetText22()), _firstComponentLabel("PcBenchmarkTechnicalRunId") + ": " + FormatTextString(GetSummaryModel().Summary?.RunId));

	internal BaselineLatencyPathModel(SummaryModel summaryModel, Func<string, string> selector)
	{
		_summaryModel = summaryModel ?? throw new ArgumentNullException("result");
		_firstComponentLabel = selector ?? throw new ArgumentNullException("text");
		DebuggerModel debuggerModel = summaryModel.GetDebuggerModel();
		object obj;
		if (debuggerModel != null)
		{
			obj = debuggerModel.Issues;
			if (obj != null)
			{
				goto IL_0067;
			}
		}
		obj = Array.Empty<BoosterX.UI.HighBackgroundCpuMode>();
		goto IL_0067;
		IL_00a9:
		object first;
		object obj2;
		QualityIssues = ((IEnumerable<string>)first).Concat(PcBenchmarkWarningBatterySaverHelper.ResolveString(((IEnumerable<string>)obj2).Where((string value6) => !PcBenchmarkWarningBatterySaverHelper.Matches(value6)), _firstComponentLabel)).Where((string value7) => !string.IsNullOrWhiteSpace(value7)).Distinct(StringComparer.Ordinal)
			.ToArray();
		DetailedProfileSections = PcBenchmarkProfileCpuHelper.ResolveTitleModel14(summaryModel.GetSchemaVersionDto(), _firstComponentLabel, flag2: false, summaryModel.GetOperatingSystemModel()?.RuntimeEnvironment);
		PerformanceSections = ResolveKeyModel8(summaryModel, selector);
		PresentMonRows = GetKeyModel6();
		BaselineLatencyPath = new RowsModel(summaryModel.GetVersionModel3()?.Baseline, summaryModel.GetScoreModel()?.GetCountModel(), summaryModel.Display?.GetCountModel(), _firstComponentLabel);
		LoadedLatencyPath = new RowsModel(summaryModel.GetVersionModel3()?.Loaded, summaryModel.GetScoreModel()?.GetCountModel2(), summaryModel.Display?.GetCountModel2(), _firstComponentLabel);
		LatencyComparisonRows = ResolveNumberModel4(BaselineLatencyPath.Rows, LoadedLatencyPath.Rows);
		LatencyDiagnosticRows = ResolveNumberModel4(BaselineLatencyPath.Details, LoadedLatencyPath.Details);
		return;
		IL_0067:
		first = ((IEnumerable<BoosterX.UI.HighBackgroundCpuMode>)obj).Where(delegate(BoosterX.UI.HighBackgroundCpuMode highBackground2)
		{
			if (highBackground2 != 0)
			{
				return true;
			}
			DebuggerModel debuggerModel3 = summaryModel.GetDebuggerModel();
			object obj3;
			if (debuggerModel3 != null)
			{
				obj3 = debuggerModel3.GetReadOnlyList();
				if (obj3 != null)
				{
					goto IL_0023;
				}
			}
			obj3 = Array.Empty<string>();
			goto IL_0023;
			IL_0023:
			double amount;
			return !((IEnumerable<string>)obj3).Any((string value5) => PcBenchmarkWarningBatterySaverHelper.TryGetValue(value5, out amount));
		}).Select(FormatTextHighBackgroundCpuMode);
		DebuggerModel debuggerModel2 = summaryModel.GetDebuggerModel();
		if (debuggerModel2 != null)
		{
			obj2 = debuggerModel2.GetReadOnlyList();
			if (obj2 != null)
			{
				goto IL_00a9;
			}
		}
		obj2 = Array.Empty<string>();
		goto IL_00a9;
	}

	internal SummaryModel GetSummaryModel()
	{
		return _summaryModel;
	}

	internal CpuModel3 GetCpuModel3()
	{
		return GetSummaryModel().GetCpuModel3() ?? GetSummaryModel().Score;
	}

	private static IReadOnlyList<NumberModel4> ResolveNumberModel4(IReadOnlyList<NumberModel3> items, IReadOnlyList<NumberModel3> items2)
	{
		return Enumerable.Range(0, Math.Max(items.Count, items2.Count)).Select((int value25) => new NumberModel4((value25 < items.Count) ? items[value25] : null, (value25 < items2.Count) ? items2[value25] : null)).ToArray();
	}

	private string FormatText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Substring(0, Math.Min(12, value.Length));
		}
		return _firstComponentLabel("PcBenchmarkUnavailable");
	}

	private string FormatTextHighBackgroundCpuMode(BoosterX.UI.HighBackgroundCpuMode highBackgroundCpuMode)
	{
		return highBackgroundCpuMode switch
		{
			BoosterX.UI.HighBackgroundCpuMode.HighBackgroundCpu => _firstComponentLabel("PcBenchmarkQualityBackgroundCpu"), 
			BoosterX.UI.HighBackgroundCpuMode.FocusLost => _firstComponentLabel("PcBenchmarkWarningFocus"), 
			BoosterX.UI.HighBackgroundCpuMode.DisplayChanged => _firstComponentLabel("PcBenchmarkWarningDisplayChanged"), 
			BoosterX.UI.HighBackgroundCpuMode.DebuggerAttached => _firstComponentLabel("PcBenchmarkWarningDebugger"), 
			BoosterX.UI.HighBackgroundCpuMode.RemoteSession => _firstComponentLabel("PcBenchmarkWarningRemote"), 
			BoosterX.UI.HighBackgroundCpuMode.OnBattery => _firstComponentLabel("PcBenchmarkWarningBattery"), 
			BoosterX.UI.HighBackgroundCpuMode.BatterySaver => _firstComponentLabel("PcBenchmarkWarningBatterySaver"), 
			BoosterX.UI.HighBackgroundCpuMode.CollectionIssue => _firstComponentLabel("PcBenchmarkQualityCollection"), 
			_ => highBackgroundCpuMode.ToString(), 
		};
	}

	private string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return _firstComponentLabel("PcBenchmarkUnavailable");
	}

	private string FormatText2(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return ": " + FormatText3(value);
		}
		return string.Empty;
	}

	private string FormatText3(string value)
	{
		switch (value)
		{
		default:
		{
			if (value.StartsWith("unavailable_win32_", StringComparison.Ordinal) && uint.TryParse(value.Substring(18), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				return string.Format(CultureInfo.CurrentCulture, _firstComponentLabel("PcBenchmarkDisplayWindowsError"), result);
			}
			switch (value)
			{
			case "calibration_failed":
				return _firstComponentLabel("PcBenchmarkIneligibleCalibration");
			case "run_quality_invalid":
				return _firstComponentLabel("PcBenchmarkIneligibleRunQuality");
			case "raw_incomplete":
			case "raw_samples_dropped":
				return _firstComponentLabel("PcBenchmarkIneligibleRaw");
			case "noncanonical_duration":
				return _firstComponentLabel("PcBenchmarkIneligibleDuration");
			case "gpu_validation_failed":
				return _firstComponentLabel("PcBenchmarkIneligibleGpuValidation");
			case "raw_provenance_missing":
				return _firstComponentLabel("PcBenchmarkIneligibleProvenance");
			case "statistics_incompatible":
				return _firstComponentLabel("PcBenchmarkIneligibleStatistics");
			case "required_metric_invalid":
			case "required_metric_missing":
				return _firstComponentLabel("PcBenchmarkIneligibleMetric");
			case "diagnostic_configuration":
				return _firstComponentLabel("PcBenchmarkIneligibleDiagnostic");
			case "protocol_identity_mismatch":
				return _firstComponentLabel("PcBenchmarkIneligibleProtocolIdentity");
			case "original_capture_ineligible":
				return _firstComponentLabel("PcBenchmarkIneligibleOriginalCapture");
			case "noncanonical_reference":
			case "external_reference_override":
				return _firstComponentLabel("PcBenchmarkIneligibleReference");
			default:
				return string.Format(CultureInfo.CurrentCulture, _firstComponentLabel("PcBenchmarkResultUnknownReason"), value);
			}
		}
		case "active":
			return _firstComponentLabel("PcBenchmarkDisplayCollecting");
		case "partial_lost_events":
			return _firstComponentLabel("PcBenchmarkDisplayDataLost");
		case "not_enabled_phase2":
			return _firstComponentLabel("PcBenchmarkDisplayNotEnabled");
		case "display_metrics_unavailable":
			return _firstComponentLabel("PcBenchmarkDisplayUnavailable");
		case "score_unavailable":
			return _firstComponentLabel("PcBenchmarkScoreUnavailable");
		}
	}

	internal static IReadOnlyList<KeyModel8> ResolveKeyModel8(SummaryModel summaryModel, Func<string, string> selector)
	{
		LocalClosure4 localClosure = default(LocalClosure4);
		localClosure.Factory = selector;
		localClosure.List = new List<KeyModel8>();
		AddEntry("PcBenchmarkResultCpuThroughput", summaryModel.Cpu, 1, ref localClosure);
		AddEntry("PcBenchmarkResultCombined", summaryModel.GetCountModelManager3(), 2, ref localClosure);
		AddEntry("PcBenchmarkResultGpuGeometry", summaryModel.Gpu?.GetCountModelManager3(), 3, ref localClosure);
		AddEntry("PcBenchmarkResultGpuShader", summaryModel.Gpu?.GetCountModelManager32(), 4, ref localClosure);
		AddEntry("PcBenchmarkResultGpuCompute", summaryModel.Gpu?.GetCountModelManager33(), 5, ref localClosure);
		return localClosure.List;
	}

	private string FormatText4(string value, bool? flag)
	{
		if (!flag.HasValue)
		{
			return null;
		}
		return _firstComponentLabel(value) + ": " + _firstComponentLabel(flag.Value ? "PcBenchmarkFlagOn" : "PcBenchmarkFlagOff");
	}

	private string FormatTextDouble(double? value)
	{
		if (!value.HasValue)
		{
			return _firstComponentLabel("PcBenchmarkUnavailable");
		}
		return (value.Value * 100.0).ToString("0.##", CultureInfo.CurrentCulture) + "%";
	}

	private string FormatTextReasonModel2(ReasonModel2 reasonModel2)
	{
		if (reasonModel2 == null)
		{
			return _firstComponentLabel("PcBenchmarkUnavailable");
		}
		string value = string.Join(", ", (reasonModel2.GetReadOnlyDictionary() ?? new Dictionary<string, long>()).Where((KeyValuePair<string, long> keyValuePair20) => keyValuePair20.Value > 0L).OrderByDescending((KeyValuePair<string, long> keyValuePair21) => keyValuePair21.Value).ThenBy((KeyValuePair<string, long> keyValuePair22) => keyValuePair22.Key)
			.Select(FormatTextKeyValuePair));
		return FormatTextString(value) + " · " + _firstComponentLabel("PcBenchmarkDisplayCoverage") + ": " + FormatTextDouble(reasonModel2.GetNullable9());
	}

	private string FormatText5(string value)
	{
		return value switch
		{
			"0" => _firstComponentLabel("PcBenchmarkPresentUnknown"), 
			"1" => "Hardware Legacy Flip", 
			"2" => "Hardware Legacy Copy To Front Buffer", 
			"3" => "Hardware Independent Flip", 
			"4" => "Composed Flip", 
			"5" => "Composed Copy GPU GDI", 
			"6" => "Composed Copy CPU GDI", 
			"8" => "Hardware Composed Independent Flip", 
			_ => value, 
		};
	}

	private IReadOnlyList<KeyModel6> GetKeyModel6()
	{
		LocalClosure3 localClosure = default(LocalClosure3);
		localClosure.BaselineLatencyPathModel = this;
		ReasonModel2 reasonModel = GetSummaryModel().GetBaselineModel2()?.Baseline;
		ReasonModel2 reasonModel2 = GetSummaryModel().GetBaselineModel2()?.Loaded;
		localClosure.List = new List<KeyModel6>();
		if (reasonModel == null && reasonModel2 == null)
		{
			return localClosure.List;
		}
		object obj;
		if (reasonModel != null)
		{
			IReadOnlyDictionary<string, long> readOnlyDictionary = reasonModel.GetReadOnlyDictionary();
			if (readOnlyDictionary != null)
			{
				obj = readOnlyDictionary.Keys;
				if (obj != null)
				{
					goto IL_0072;
				}
			}
		}
		obj = Array.Empty<string>();
		goto IL_0072;
		IL_0072:
		object obj2;
		if (reasonModel2 != null)
		{
			IReadOnlyDictionary<string, long> readOnlyDictionary2 = reasonModel2.GetReadOnlyDictionary();
			if (readOnlyDictionary2 != null)
			{
				obj2 = readOnlyDictionary2.Keys;
				if (obj2 != null)
				{
					goto IL_0093;
				}
			}
		}
		obj2 = Array.Empty<string>();
		goto IL_0093;
		IL_0093:
		LocalClosure2 localClosure2 = default(LocalClosure2);
		foreach (string item in ((IEnumerable<string>)obj).Concat((IEnumerable<string>)obj2).Distinct().OrderBy((string value23) => value23))
		{
			localClosure2.Text = item;
			long? num = ResolveInt64(reasonModel, ref localClosure2);
			long? num2 = ResolveInt64(reasonModel2, ref localClosure2);
			if (num > 0L || num2 > 0L)
			{
				localClosure.List.Add(new KeyModel6(FormatText5(localClosure2.Text), FormatText7(num, ref localClosure), FormatText7(num2, ref localClosure))
				{
					Key = "mode/" + localClosure2.Text
				});
			}
		}
		AddEntry2("PcBenchmarkPresentSubmitted", reasonModel?.GetNullable(), reasonModel2?.GetNullable(), ref localClosure);
		AddEntry2("PcBenchmarkPresentCaptured", reasonModel?.GetNullable2(), reasonModel2?.GetNullable2(), ref localClosure);
		AddEntry2("PcBenchmarkPresentMatched", reasonModel?.GetNullable3(), reasonModel2?.GetNullable3(), ref localClosure);
		AddEntry2("PcBenchmarkPresentDisplayed", reasonModel?.GetNullable4(), reasonModel2?.GetNullable4(), ref localClosure);
		AddEntry2("PcBenchmarkPresentDiscarded", reasonModel?.GetNullable5(), reasonModel2?.GetNullable5(), ref localClosure);
		AddEntry2("PcBenchmarkPresentUnmatched", reasonModel?.GetNullable6(), reasonModel2?.GetNullable6(), ref localClosure);
		AddEntry2("PcBenchmarkPresentIncomplete", reasonModel?.GetNullable7(), reasonModel2?.GetNullable7(), ref localClosure);
		localClosure.List.Add(new KeyModel6(_firstComponentLabel("PcBenchmarkCorrelationCoverage"), FormatTextDouble(reasonModel?.GetNullable8()), FormatTextDouble(reasonModel2?.GetNullable8()))
		{
			Key = "correlation_coverage"
		});
		localClosure.List.Add(new KeyModel6(_firstComponentLabel("PcBenchmarkDisplayCoverage"), FormatTextDouble(reasonModel?.GetNullable9()), FormatTextDouble(reasonModel2?.GetNullable9()))
		{
			Key = "display_coverage"
		});
		localClosure.List.Add(new KeyModel6(_firstComponentLabel("PcBenchmarkCaptureStatus"), FormatTextString(reasonModel?.GetText()), FormatTextString(reasonModel2?.GetText()))
		{
			Key = "capture_status"
		});
		if (!string.IsNullOrWhiteSpace(reasonModel?.Reason) || !string.IsNullOrWhiteSpace(reasonModel2?.Reason))
		{
			localClosure.List.Add(new KeyModel6(_firstComponentLabel("PcBenchmarkCaptureReason"), FormatTextString(reasonModel?.Reason), FormatTextString(reasonModel2?.Reason))
			{
				Key = "capture_reason"
			});
		}
		AddEntry2("PcBenchmarkEtwEvents", reasonModel?.GetNullable10(), reasonModel2?.GetNullable10(), ref localClosure);
		AddEntry2("PcBenchmarkEtwBuffers", reasonModel?.GetNullable11(), reasonModel2?.GetNullable11(), ref localClosure);
		AddEntry2("PcBenchmarkEtwOverflow", reasonModel?.GetNullable12(), reasonModel2?.GetNullable12(), ref localClosure);
		return localClosure.List;
	}

	private string GetText()
	{
		switch ((GetSummaryModel().Score?.GetReadOnlyList()?.FirstOrDefault()).GetValueOrDefault())
		{
		default:
			return _firstComponentLabel("PcBenchmarkIneligibleUnknown");
		case (PcBenchmarkResult)1:
			return _firstComponentLabel("PcBenchmarkIneligibleDiagnostic");
		case (PcBenchmarkResult)2:
			return _firstComponentLabel("PcBenchmarkIneligibleRunQuality");
		case (PcBenchmarkResult)3:
		case (PcBenchmarkResult)4:
			return _firstComponentLabel("PcBenchmarkIneligibleRaw");
		case (PcBenchmarkResult)5:
			return _firstComponentLabel("PcBenchmarkIneligibleCalibration");
		case (PcBenchmarkResult)6:
			return _firstComponentLabel("PcBenchmarkIneligibleGpuValidation");
		case (PcBenchmarkResult)7:
		case (PcBenchmarkResult)8:
			return _firstComponentLabel("PcBenchmarkIneligibleReference");
		case (PcBenchmarkResult)9:
			return _firstComponentLabel("PcBenchmarkIneligibleDuration");
		case (PcBenchmarkResult)10:
			return _firstComponentLabel("PcBenchmarkIneligibleStatistics");
		case (PcBenchmarkResult)11:
			return _firstComponentLabel("PcBenchmarkIneligibleOriginalCapture");
		case (PcBenchmarkResult)12:
		case (PcBenchmarkResult)13:
			return _firstComponentLabel("PcBenchmarkIneligibleMetric");
		case (PcBenchmarkResult)14:
			return _firstComponentLabel("PcBenchmarkIneligibleProvenance");
		case (PcBenchmarkResult)15:
			return _firstComponentLabel("PcBenchmarkIneligibleProtocolIdentity");
		case (PcBenchmarkResult)16:
			return _firstComponentLabel("PcBenchmarkProfileLocalUnranked");
		}
	}

	internal static void AddEntry(string value, CountModelManager3 countModelManager3, int count2, ref LocalClosure4 localClosure4)
	{
		LocalClosure5 localClosure5 = default(LocalClosure5);
		localClosure5.CountModelManager3 = countModelManager3;
		if (localClosure5.CountModelManager3 == null)
		{
			return;
		}
		List<string> list = new List<string>();
		if (localClosure5.CountModelManager3.GetNullable2().HasValue)
		{
			list.Add(localClosure4.Factory("PcBenchmarkOnePercentLow") + ": " + PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(localClosure5.CountModelManager3.GetNullable2(), localClosure4.Factory));
		}
		if (localClosure5.CountModelManager3.GetNullable3().HasValue)
		{
			list.Add(localClosure4.Factory("PcBenchmarkPointOnePercentLow") + ": " + PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(localClosure5.CountModelManager3.GetNullable3(), localClosure4.Factory));
		}
		localClosure5.List = new List<KeyModel13>();
		AddEntryString("P50", (CountModel countModel9) => countModel9.GetNullable4(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("P90", (CountModel countModel10) => countModel10.GetNullable5(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("P95", (CountModel countModel11) => countModel11.GetNullable6(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("P99", (CountModel countModel12) => countModel12.GetNullable7(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("P99.9", (CountModel countModel13) => countModel13.GetNullable8(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("PcBenchmarkStatMin", (CountModel countModel14) => countModel14.GetNullable(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("PcBenchmarkStatMean", (CountModel countModel15) => countModel15.GetNullable3(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("PcBenchmarkStatMax", (CountModel countModel16) => countModel16.GetNullable2(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("PcBenchmarkStatStdDev", (CountModel countModel17) => countModel17.GetNullable9(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("MAD", (CountModel countModel18) => countModel18.GetNullable10(), flag2: true, ref localClosure4, ref localClosure5);
		AddEntryString("CV", (CountModel countModel19) => countModel19.GetNullable11(), flag2: false, ref localClosure4, ref localClosure5);
		CountModel countModel20 = localClosure5.CountModelManager3.GetCountModel();
		if (countModel20 == null || !countModel20.Count.HasValue)
		{
			CountModel countModel21 = localClosure5.CountModelManager3.GetCountModel2();
			if (countModel21 == null || !countModel21.Count.HasValue)
			{
				CountModel countModel22 = localClosure5.CountModelManager3.GetCountModel3();
				if (countModel22 == null || !countModel22.Count.HasValue)
				{
					goto IL_03a5;
				}
			}
		}
		localClosure5.List.Add(new KeyModel13(localClosure4.Factory("PcBenchmarkStatSamples"), FormatTextInt64(localClosure5.CountModelManager3.GetCountModel()?.Count), FormatTextInt64(localClosure5.CountModelManager3.GetCountModel2()?.Count), FormatTextInt64(localClosure5.CountModelManager3.GetCountModel3()?.Count))
		{
			Key = "PcBenchmarkStatSamples"
		});
		goto IL_03a5;
		IL_03a5:
		if (localClosure5.List.Count > 0 || list.Count > 0)
		{
			localClosure4.List.Add(new KeyModel8(localClosure4.Factory(value), string.Join(" · ", list), localClosure5.List, count2)
			{
				Key = value
			});
		}
	}

	internal static void AddEntryString(string value, Func<CountModel, double?> selector, bool flag2, ref LocalClosure4 localClosure4, ref LocalClosure5 localClosure5)
	{
		LocalClosure localClosure6 = default(LocalClosure);
		localClosure6.IsEnabled = flag2;
		double? num = ((localClosure5.CountModelManager3.GetCountModel() == null) ? null : selector(localClosure5.CountModelManager3.GetCountModel()));
		double? num2 = ((localClosure5.CountModelManager3.GetCountModel2() == null) ? null : selector(localClosure5.CountModelManager3.GetCountModel2()));
		double? num3 = ((localClosure5.CountModelManager3.GetCountModel3() == null) ? null : selector(localClosure5.CountModelManager3.GetCountModel3()));
		if (num.HasValue || num2.HasValue || num3.HasValue)
		{
			List<KeyModel13> list = localClosure5.List;
			KeyModel13 keyModel = new KeyModel13(value.StartsWith("PcBenchmark", StringComparison.Ordinal) ? localClosure4.Factory(value) : value, FormatText6(num, ref localClosure4, ref localClosure6), FormatText6(num2, ref localClosure4, ref localClosure6), FormatText6(num3, ref localClosure4, ref localClosure6));
			keyModel.Key = value;
			keyModel.SetDouble(num);
			keyModel.SetDouble2(num2);
			keyModel.SetDouble3(num3);
			list.Add(keyModel);
		}
	}

	internal static string FormatText6(double? value, ref LocalClosure4 localClosure4, ref LocalClosure localClosure)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		if (!localClosure.IsEnabled)
		{
			return value.Value.ToString("0.####", CultureInfo.CurrentCulture);
		}
		return PcBenchmarkWarningBatterySaverHelper.FormatText2(value, localClosure4.Factory);
	}

	internal static string FormatTextInt64(long? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("N0", CultureInfo.CurrentCulture);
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

	private string FormatTextKeyValuePair(KeyValuePair<string, long> keyValuePair)
	{
		return FormatText5(keyValuePair.Key);
	}

	private string FormatText7(long? value, ref LocalClosure3 localClosure3)
	{
		string text;
		if (value.HasValue)
		{
			text = value.GetValueOrDefault().ToString("N0", CultureInfo.CurrentCulture);
			if (text != null)
			{
				goto IL_003b;
			}
		}
		text = _firstComponentLabel("PcBenchmarkUnavailable");
		goto IL_003b;
		IL_003b:
		return text;
	}

	private void AddEntry2(string value, long? count, long? count2, ref LocalClosure3 localClosure3)
	{
		localClosure3.List.Add(new KeyModel6(_firstComponentLabel(value), FormatText7(count, ref localClosure3), FormatText7(count2, ref localClosure3))
		{
			Key = value
		});
	}

	internal static long? ResolveInt64(ReasonModel2 reasonModel2, ref LocalClosure2 localClosure2)
	{
		long value = default(long);
		if (reasonModel2 != null && (reasonModel2.GetReadOnlyDictionary()?.TryGetValue(localClosure2.Text, out value)).GetValueOrDefault())
		{
			return value;
		}
		return null;
	}
}
