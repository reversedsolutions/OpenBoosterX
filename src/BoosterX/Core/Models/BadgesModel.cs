using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Online.Contracts;

namespace BoosterX.Core;

internal sealed class BadgesModel : ObservableViewModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public List<SecondValueModel> List;
	}

	[CompilerGenerated]
	private sealed class ClosureScope_2_0
	{
		public int count;

		internal bool IsValidPhaseDto(PhaseDto phaseDto4)
		{
			if (phaseDto4 != null && phaseDto4.BlockIndex == 0)
			{
				return phaseDto4.Workload == count;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class LocalClosure2
	{
		public IEnumerable<PhaseDto> Enumerable;

		public BadgesModel BadgesModel;

		public CpuThroughputFpsDto CpuThroughputFpsDto;

		internal PhaseDto CreatePhaseDto(int value12)
		{
			ClosureScope_2_0 closure0 = new ClosureScope_2_0
			{
				count = value12
			};
			return Enumerable.Where((PhaseDto phaseDto4) => phaseDto4 != null && phaseDto4.BlockIndex == 0 && phaseDto4.Workload == closure0.count).FirstOrDefault();
		}

		internal CountModelManager3 ResolveCountModelManager3(int value13, Func<CountModelManager3> selector13P1)
		{
			return PcBenchmarkHelper3.ResolveCountModelManager3(CreatePhaseDto(value13)) ?? selector13P1();
		}

		internal bool Matches(NameModel18 nameModel1814)
		{
			if (nameModel1814 != null)
			{
				return string.Equals(nameModel1814.Name, BadgesModel.GetCpuScoreDto().Name2, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		internal CountModelManager3 GetCountModelManager3()
		{
			return BadgesModel.ResolveCountModelManager3(CpuThroughputFpsDto?.CpuThroughputFps, (double?)null, (double?)null, CpuThroughputFpsDto?.CpuFrameP50Ms, CpuThroughputFpsDto?.CpuFrameP99Ms);
		}

		internal CountModelManager3 GetCountModelManager32()
		{
			return BadgesModel.ResolveCountModelManager3(CpuThroughputFpsDto?.CombinedThroughputFps, (double?)null, (double?)null, CpuThroughputFpsDto?.CombinedFrameP50Ms, CpuThroughputFpsDto?.CombinedFrameP99Ms);
		}

		internal CountModelManager3 GetCountModelManager33()
		{
			return BadgesModel.ResolveCountModelManager3(CpuThroughputFpsDto?.GpuGeometryThroughputFps, (double?)null, (double?)null, (double?)null, (double?)null);
		}

		internal CountModelManager3 GetCountModelManager34()
		{
			return BadgesModel.ResolveCountModelManager3(CpuThroughputFpsDto?.GpuShaderThroughputFps, (double?)null, (double?)null, CpuThroughputFpsDto?.GpuShaderFrameP50Ms, CpuThroughputFpsDto?.GpuShaderFrameP99Ms);
		}

		internal CountModelManager3 GetCountModelManager35()
		{
			return BadgesModel.ResolveCountModelManager3(CpuThroughputFpsDto?.GpuComputeThroughputFps, (double?)null, (double?)null, (double?)null, (double?)null);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LocalClosure3
	{
		public BadgesModel BadgesModel;

		public List<SecondValueModel> List;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LocalClosure4
	{
		public VersionDto2 VersionDto2;

		public BadgesModel BadgesModel;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure5
	{
		public List<SecondValueModel> List;
	}

	private string _contactsText = string.Empty;

	private readonly Func<string, string> _topLabel;

	private long? _position;

	private DisplayNameDto _displayNameDto;

	private IReadOnlyList<TitleModel14> _profileSections = Array.Empty<TitleModel14>();

	private string _profileStatus;

	private string _reportStatus;

	private bool _profileLoaded;

	private bool _profileLoading;

	private SchemaVersionDto _schemaVersionDto;

	private CanonicalScoreInputsDto _canonicalScoreInputsDto;

	private readonly CpuScoreDto _cpuScoreDto;

	public ObservableCollection<DescriptionModel7> Badges { get; } = new ObservableCollection<DescriptionModel7>();


	public string ContactsText
	{
		get
		{
			return _contactsText;
		}
		set
		{
			if (SetProperty(ref _contactsText, value, "ContactsText", null, Array.Empty<string>()))
			{
				OnPropertyChanged("HasContacts");
			}
		}
	}

	public bool HasContacts => !string.IsNullOrWhiteSpace(ContactsText);

	public bool IsFiltered { get; set; }

	public string Rank => "#" + GetCpuScoreDto().Rank.ToString(CultureInfo.CurrentCulture);

	public string RankNumber => GetCpuScoreDto().Rank.ToString(CultureInfo.CurrentCulture);

	public string TopLabel => string.Format(CultureInfo.CurrentCulture, _topLabel(IsFiltered ? "PcBenchmarkCommunityFilteredRank" : "PcBenchmarkLeaderboardTopFormat"), GetCpuScoreDto().Rank);

	public int PodiumPlace
	{
		get
		{
			if (!IsFiltered)
			{
				long rank = GetCpuScoreDto().Rank;
				if (rank >= 1L && rank <= 3L)
				{
					return (int)GetCpuScoreDto().Rank;
				}
			}
			return 0;
		}
	}

	public string Windows => PcBenchmarkRuntimeUnknownHelper.FormatText(GetSchemaVersionDto3(), GetText(), _topLabel) ?? _topLabel("PcBenchmarkUnavailable");

	public string Alias
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(GetCpuScoreDto().Name3))
			{
				return GetCpuScoreDto().Name3;
			}
			return _topLabel("PcBenchmarkAnonymous");
		}
	}

	public string Score => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuScoreDto().Amount, _topLabel);

	public string Cpu => GetCpuScoreDto().Name ?? _topLabel("PcBenchmarkUnavailable");

	public string Gpu => PcBenchmarkRuntimeUnknownHelper.FormatText2(GetSchemaVersionDto3(), GetCpuScoreDto().Name2, _topLabel) ?? _topLabel("PcBenchmarkUnavailable");

	public string ShortCpu => PcBenchmarkWarningBatterySaverHelper.MatchPattern(Cpu);

	public string ShortGpu => PcBenchmarkWarningBatterySaverHelper.MatchPatternString(Gpu);

	public string Position
	{
		get
		{
			if (_position >= GetCpuScoreDto().Rank && GetCpuScoreDto().Rank > 0L)
			{
				return string.Format(CultureInfo.CurrentCulture, _topLabel("PcBenchmarkRankPositionFormat"), RankNumber, _position.Value.ToString("N0", CultureInfo.CurrentCulture));
			}
			if (GetCpuScoreDto().Rank <= 0L)
			{
				return _topLabel("PcBenchmarkUnavailable");
			}
			return RankNumber;
		}
	}

	public string Ram => GetCpuScoreDto().RamTier ?? _topLabel("PcBenchmarkUnavailable");

	public string RankingClass => GetCpuScoreDto().RankingClass.ToString().ToUpperInvariant();

	public string Quality
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(GetCpuScoreDto().Name4))
			{
				return GetCpuScoreDto().Name4;
			}
			return _topLabel("PcBenchmarkQualityGood");
		}
	}

	public string Verification => GetCpuScoreDto().VerificationLevel switch
	{
		PcBenchmarkVerificationLevel.BundleValidated => _topLabel("PcBenchmarkVerificationBundle"), 
		PcBenchmarkVerificationLevel.ServerRecomputed => _topLabel("PcBenchmarkVerificationServer"), 
		PcBenchmarkVerificationLevel.ServerChallengeRawAudit => _topLabel("PcBenchmarkVerificationRaw"), 
		_ => _topLabel("PcBenchmarkVerificationLocal"), 
	};

	public string Date
	{
		get
		{
			string text;
			if (!DateTime.TryParseExact(GetCpuScoreDto().Name5, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				text = GetCpuScoreDto().Name5;
				if (text == null)
				{
					return _topLabel("PcBenchmarkUnavailable");
				}
			}
			else
			{
				text = result.ToString("d", CultureInfo.CurrentCulture);
			}
			return text;
		}
	}

	public bool HasCpuGpuScore
	{
		get
		{
			if (GetCpuScoreDto().CpuScore.HasValue)
			{
				return GetCpuScoreDto().GpuScore.HasValue;
			}
			return false;
		}
	}

	public string FirstComponentLabel => _topLabel(HasCpuGpuScore ? "PcBenchmarkCpuScore" : "PcBenchmarkPerformance");

	public string SecondComponentLabel => _topLabel(HasCpuGpuScore ? "PcBenchmarkGpuScore" : "PcBenchmarkCoreLatencyScore");

	public string ThirdComponentLabel => _topLabel(HasCpuGpuScore ? "PcBenchmarkCoreLatencyScore" : "PcBenchmarkConsistency");

	public string FirstComponentScore => PcBenchmarkWarningBatterySaverHelper.FormatText(HasCpuGpuScore ? GetCpuScoreDto().CpuScore : GetCpuScoreDto().Performance, _topLabel);

	public string SecondComponentScore => PcBenchmarkWarningBatterySaverHelper.FormatText(HasCpuGpuScore ? GetCpuScoreDto().GpuScore : GetCpuScoreDto().CoreLatency, _topLabel);

	public string ThirdComponentScore => PcBenchmarkWarningBatterySaverHelper.FormatText(HasCpuGpuScore ? GetCpuScoreDto().CoreLatency : GetCpuScoreDto().Consistency, _topLabel);

	public string Performance => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuScoreDto().Performance, _topLabel);

	public string CoreLatency => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuScoreDto().CoreLatency, _topLabel);

	public string Consistency => PcBenchmarkWarningBatterySaverHelper.FormatText(GetCpuScoreDto().Consistency, _topLabel);

	public string Percentile
	{
		get
		{
			if (!GetCpuScoreDto().Percentile.HasValue)
			{
				return _topLabel("PcBenchmarkUnavailable");
			}
			return GetCpuScoreDto().Percentile.Value.ToString("0.0", CultureInfo.CurrentCulture) + "%";
		}
	}

	public string OptimizationIndex
	{
		get
		{
			if (GetCpuScoreDto().OptimizationIndex.HasValue)
			{
				return GetCpuScoreDto().OptimizationIndex.Value.ToString("0.0", CultureInfo.CurrentCulture);
			}
			return _topLabel("PcBenchmarkNotPublished");
		}
	}

	public bool HasOptimizationIndex
	{
		get
		{
			double? optimizationIndex = GetCpuScoreDto().OptimizationIndex;
			if (optimizationIndex.HasValue)
			{
				double valueOrDefault = optimizationIndex.GetValueOrDefault();
				if (valueOrDefault >= 0.0)
				{
					return valueOrDefault <= 100.0;
				}
			}
			return false;
		}
	}

	public double OptimizationAngle
	{
		get
		{
			if (!HasOptimizationIndex)
			{
				return 0.0;
			}
			return GetCpuScoreDto().OptimizationIndex.Value * 3.6;
		}
	}

	public string OptimizationPercent
	{
		get
		{
			if (!HasOptimizationIndex)
			{
				return _topLabel("PcBenchmarkNotPublished");
			}
			return GetCpuScoreDto().OptimizationIndex.Value.ToString("0.#", CultureInfo.CurrentCulture) + "%";
		}
	}

	public bool CanReport => !string.IsNullOrWhiteSpace(GetCpuScoreDto().Name6);

	public IReadOnlyList<KeyModel15> BenchmarkSections { get; private set; } = Array.Empty<KeyModel15>();


	public IReadOnlyList<KeyModel15> DiagnosticSections { get; private set; } = Array.Empty<KeyModel15>();


	public bool HasHardwareDetails
	{
		get
		{
			if (!HasProfileSections)
			{
				return DiagnosticSections.Count > 0;
			}
			return true;
		}
	}

	public IReadOnlyList<SecondValueModel> BenchmarkMetrics { get; private set; } = Array.Empty<SecondValueModel>();


	public bool HasBenchmarkMetrics => BenchmarkSections.Count > 0;

	public string ReportStatus
	{
		get
		{
			return _reportStatus;
		}
		set
		{
			SetProperty(ref _reportStatus, value, "ReportStatus", null, new string[1] { "HasReportStatus" });
		}
	}

	public bool HasReportStatus => !string.IsNullOrWhiteSpace(ReportStatus);

	public IReadOnlyList<TitleModel14> ProfileSections
	{
		get
		{
			return _profileSections;
		}
		private set
		{
			SetProperty(ref _profileSections, value, "ProfileSections", null, new string[2] { "HasProfileSections", "HasHardwareDetails" });
		}
	}

	public string ProfileStatus
	{
		get
		{
			return _profileStatus;
		}
		private set
		{
			SetProperty(ref _profileStatus, value, "ProfileStatus", null, new string[1] { "HasProfileStatus" });
		}
	}

	public bool ProfileLoaded
	{
		get
		{
			return _profileLoaded;
		}
		private set
		{
			SetProperty(ref _profileLoaded, value, "ProfileLoaded", null, Array.Empty<string>());
		}
	}

	public bool ProfileLoading
	{
		get
		{
			return _profileLoading;
		}
		private set
		{
			SetProperty(ref _profileLoading, value, "ProfileLoading", null, Array.Empty<string>());
		}
	}

	public bool HasProfileSections => ProfileSections.Count > 0;

	public bool HasProfileStatus => !string.IsNullOrWhiteSpace(ProfileStatus);

	internal BadgesModel(CpuScoreDto cpuScoreDto, Func<string, string> selector, long? count2 = null)
	{
		_position = count2;
		_cpuScoreDto = cpuScoreDto ?? throw new ArgumentNullException("entry");
		_topLabel = selector ?? throw new ArgumentNullException("text");
	}

	internal CpuScoreDto GetCpuScoreDto()
	{
		return _cpuScoreDto;
	}

	private SchemaVersionDto3 GetSchemaVersionDto3()
	{
		DisplayNameDto displayNameDto = _displayNameDto;
		SchemaVersionDto3 runtimeEnvironment;
		if (displayNameDto != null)
		{
			runtimeEnvironment = displayNameDto.RuntimeEnvironment;
			if (runtimeEnvironment != null)
			{
				goto IL_0052;
			}
		}
		DisplayNameDto operatingSystem = GetCpuScoreDto().OperatingSystem;
		if (operatingSystem != null)
		{
			runtimeEnvironment = operatingSystem.RuntimeEnvironment;
			if (runtimeEnvironment != null)
			{
				goto IL_0052;
			}
		}
		CpuDto hardware = GetCpuScoreDto().Hardware;
		if (hardware == null)
		{
			return null;
		}
		DisplayNameDto operatingSystem2 = hardware.OperatingSystem;
		if (operatingSystem2 == null)
		{
			return null;
		}
		runtimeEnvironment = operatingSystem2.RuntimeEnvironment;
		goto IL_0052;
		IL_0052:
		return runtimeEnvironment;
	}

	private string GetText()
	{
		string text = string.Join(" ", new string[2]
		{
			_schemaVersionDto?.Windows?.Product,
			_schemaVersionDto?.Windows?.Version
		}.Where((string value7) => !string.IsNullOrWhiteSpace(value7)));
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		DisplayNameDto displayNameDto = _displayNameDto ?? GetCpuScoreDto().OperatingSystem ?? GetCpuScoreDto().Hardware?.OperatingSystem;
		if (displayNameDto == null)
		{
			return null;
		}
		string build = displayNameDto.Build;
		int result;
		int? count = (int.TryParse((build != null) ? build.Split('.')[0] : null, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? new int?(result) : null);
		string text2 = PcBenchmarkService3.FormatText(displayNameDto.Product, displayNameDto.DisplayName, count);
		string text3 = string.Join(" ", new string[2] { text2, displayNameDto.DisplayVersion }.Where((string value8) => !string.IsNullOrWhiteSpace(value8)));
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		return null;
	}

	internal void AddEntry(CanonicalScoreInputsDto canonicalScoreInputsDto)
	{
		LocalClosure3 localClosure = default(LocalClosure3);
		localClosure.BadgesModel = this;
		_canonicalScoreInputsDto = canonicalScoreInputsDto;
		List<KeyModel15> list = new List<KeyModel15>();
		List<SecondValueModel> list2 = new List<SecondValueModel>();
		localClosure.List = new List<SecondValueModel>();
		List<KeyModel16> list3 = new List<KeyModel16>();
		List<KeyModel16> list4 = new List<KeyModel16>();
		List<SecondValueModel> list5 = new List<SecondValueModel>();
		IReadOnlyList<KeyModel8> readOnlyList = ResolveKeyModel8(canonicalScoreInputsDto);
		CpuThroughputFpsDto cpuThroughputFpsDto = canonicalScoreInputsDto?.CanonicalScoreInputs;
		if (cpuThroughputFpsDto != null)
		{
			AddEntry3(list2, _topLabel("PcBenchmarkResultCpuThroughput"), cpuThroughputFpsDto.CpuThroughputFps, flag3: true, null, ref localClosure);
			AddEntry3(list2, _topLabel("PcBenchmarkResultCombined"), cpuThroughputFpsDto.CombinedThroughputFps, flag3: true, null, ref localClosure);
			AddEntry3(list2, _topLabel("PcBenchmarkResultGpuGeometry"), cpuThroughputFpsDto.GpuGeometryThroughputFps, flag3: true, null, ref localClosure);
			AddEntry3(list2, _topLabel("PcBenchmarkResultGpuShader"), cpuThroughputFpsDto.GpuShaderThroughputFps, flag3: true, null, ref localClosure);
			AddEntry3(list2, _topLabel("PcBenchmarkResultGpuCompute"), cpuThroughputFpsDto.GpuComputeThroughputFps, flag3: true, null, ref localClosure);
			AddEntry3(list2, _topLabel("PcBenchmarkFrameTimeP99"), cpuThroughputFpsDto.CombinedFrameP99Ms, flag3: false, null, ref localClosure);
			AddEntryString(_topLabel("PcBenchmarkResultCoreLatency"), cpuThroughputFpsDto.CoreBaselineP50Ms, cpuThroughputFpsDto.CoreLoadedP50Ms, cpuThroughputFpsDto.CoreLoadedP95Ms, cpuThroughputFpsDto.CoreLoadedP99Ms, ref localClosure);
			AddEntrySecondValueModel(list5, _topLabel("PcBenchmarkResultCoreLatency") + " / " + _topLabel("PcBenchmarkResultBaseline"), cpuThroughputFpsDto.CoreBaselineP95Ms, cpuThroughputFpsDto.CoreBaselineP99Ms);
			AddEntrySecondValueModel(list5, _topLabel("PcBenchmarkResultCoreLatency") + " / " + _topLabel("PcBenchmarkResultLoaded"), cpuThroughputFpsDto.CoreLoadedP95Ms, cpuThroughputFpsDto.CoreLoadedP99Ms);
		}
		if (canonicalScoreInputsDto != null && (canonicalScoreInputsDto.OptionalDisplayLatency?.Available).GetValueOrDefault())
		{
			AvailableDto optionalDisplayLatency = canonicalScoreInputsDto.OptionalDisplayLatency;
			AddEntryString(_topLabel("PcBenchmarkResultPcLatency"), optionalDisplayLatency.BaselineP50Ms, optionalDisplayLatency.LoadedP50Ms, null, null, ref localClosure);
			AddEntrySecondValueModel(list5, _topLabel("PcBenchmarkResultPcLatency") + " / " + _topLabel("PcBenchmarkResultBaseline"), optionalDisplayLatency.BaselineP95Ms, optionalDisplayLatency.BaselineP99Ms);
			AddEntrySecondValueModel(list5, _topLabel("PcBenchmarkResultPcLatency") + " / " + _topLabel("PcBenchmarkResultLoaded"), optionalDisplayLatency.LoadedP95Ms, optionalDisplayLatency.LoadedP99Ms);
		}
		KeyModel15 keyModel = ResolveKeyModel15(canonicalScoreInputsDto?.Diagnostics, list3, list4);
		if (list2.Count > 0 || readOnlyList.Count > 0)
		{
			list.Add(new KeyModel15("performance", _topLabel("PcBenchmarkResultPerformanceSection"), "LightningBoltOutline", list2, list3, readOnlyList));
		}
		if (localClosure.List.Count > 0 || list4.Count > 0)
		{
			list.Add(new KeyModel15("latency", _topLabel("PcBenchmarkLatencyTitle"), "TimerStart", localClosure.List, list4));
		}
		DiagnosticSections = ((keyModel == null) ? Array.Empty<KeyModel15>() : new KeyModel15[1] { keyModel });
		BenchmarkSections = list;
		BenchmarkMetrics = list2.Concat(localClosure.List).Concat(list5).ToArray();
		OnPropertyChanged("BenchmarkSections");
		OnPropertyChanged("DiagnosticSections");
		OnPropertyChanged("HasHardwareDetails");
		OnPropertyChanged("BenchmarkMetrics");
		OnPropertyChanged("HasBenchmarkMetrics");
	}

	private IReadOnlyList<KeyModel8> ResolveKeyModel8(CanonicalScoreInputsDto canonicalScoreInputsDto)
	{
		return BaselineLatencyPathModel.ResolveKeyModel8(ResolveSummaryModel(canonicalScoreInputsDto), _topLabel);
	}

	internal SummaryModel GetSummaryModel()
	{
		return ResolveSummaryModel(_canonicalScoreInputsDto);
	}

	private SummaryModel ResolveSummaryModel(CanonicalScoreInputsDto canonicalScoreInputsDto)
	{
		LocalClosure2 closure0 = new LocalClosure2();
		closure0.BadgesModel = this;
		closure0.CpuThroughputFpsDto = canonicalScoreInputsDto?.CanonicalScoreInputs;
		List<PhaseDto> list;
		if (canonicalScoreInputsDto != null)
		{
			SchemaVersionDto4 diagnostics = canonicalScoreInputsDto.Diagnostics;
			if (diagnostics != null)
			{
				list = diagnostics.Statistics;
				if (list != null)
				{
					goto IL_0041;
				}
			}
		}
		list = new List<PhaseDto>();
		goto IL_0041;
		IL_0041:
		closure0.Enumerable = list;
		DateTimeOffset.TryParse(GetCpuScoreDto().Name5, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result);
		SchemaVersionDto4 schemaVersionDto = canonicalScoreInputsDto?.Diagnostics;
		ApiDto apiDto = schemaVersionDto?.Presentation;
		AvailableDto availableDto = canonicalScoreInputsDto?.OptionalDisplayLatency;
		NameModel18 nameModel1815 = _schemaVersionDto?.Gpus?.FirstOrDefault((NameModel18 nameModel1814) => nameModel1814 != null && string.Equals(nameModel1814.Name, closure0.BadgesModel.GetCpuScoreDto().Name2, StringComparison.OrdinalIgnoreCase));
		SummaryModel summaryModel = new SummaryModel();
		RunIdModel runIdModel = new RunIdModel();
		runIdModel.RunId = GetCpuScoreDto().SubmissionId ?? GetCpuScoreDto().Name6;
		runIdModel.SetDateTimeOffset(result);
		summaryModel.Summary = runIdModel;
		object obj;
		if (!string.IsNullOrWhiteSpace(GetCpuScoreDto().OriginalScoreModel ?? GetCpuScoreDto().ScoreModel))
		{
			obj = new TransitionModelManager();
			((TransitionModelManager)obj).SetText10(GetCpuScoreDto().OriginalScoreModel ?? GetCpuScoreDto().ScoreModel);
		}
		else
		{
			obj = null;
		}
		summaryModel.SetTransitionModelManager((TransitionModelManager)obj);
		summaryModel.SetSchemaVersionDto(_schemaVersionDto);
		OperatingSystemModel obj2 = new OperatingSystemModel
		{
			RuntimeEnvironment = GetSchemaVersionDto3(),
			CpuModel = GetCpuScoreDto().Name,
			GpuAdapterName = GetCpuScoreDto().Name2,
			PhysicalCores = (_schemaVersionDto?.Cpu?.PhysicalCores ?? GetCpuScoreDto().Hardware?.Cpu?.PhysicalCores),
			LogicalProcessors = (_schemaVersionDto?.Cpu?.LogicalProcessors ?? GetCpuScoreDto().Hardware?.Cpu?.LogicalProcessors),
			RamBytes = (_schemaVersionDto?.Memory?.GetInt64() ?? GetCpuScoreDto().Hardware?.Memory?.TotalInstalledBytes ?? _schemaVersionDto?.Memory?.TotalBytes),
			VramBytes = (nameModel1815?.VramBytes ?? GetCpuScoreDto().Hardware?.Gpu?.VramBytes)
		};
		object obj3;
		if (nameModel1815 != null)
		{
			obj3 = nameModel1815.DriverVersion;
			if (obj3 != null)
			{
				goto IL_03be;
			}
		}
		obj3 = GetCpuScoreDto().Hardware?.Gpu?.Driver;
		goto IL_03be;
		IL_03be:
		obj2.DriverVersion = (string)obj3;
		obj2.OperatingSystem = GetText();
		summaryModel.SetOperatingSystemModel(obj2);
		CpuModel3 cpuModel = new CpuModel3();
		cpuModel.SetFlag(enabled: true);
		cpuModel.SetDouble(GetCpuScoreDto().TotalScore ?? GetCpuScoreDto().Amount);
		cpuModel.Cpu = GetCpuScoreDto().CpuScore;
		cpuModel.Gpu = GetCpuScoreDto().GpuScore;
		cpuModel.SetDouble2(GetCpuScoreDto().Performance);
		cpuModel.SetDouble3(GetCpuScoreDto().CoreLatency);
		cpuModel.SetDouble4(GetCpuScoreDto().Consistency);
		summaryModel.Score = cpuModel;
		ScoreModel scoreModel = new ScoreModel();
		scoreModel.SetCountModel(ResolveCountModel(closure0.CpuThroughputFpsDto?.CoreBaselineP50Ms, closure0.CpuThroughputFpsDto?.CoreBaselineP95Ms, closure0.CpuThroughputFpsDto?.CoreBaselineP99Ms));
		scoreModel.SetCountModel2(ResolveCountModel(closure0.CpuThroughputFpsDto?.CoreLoadedP50Ms, closure0.CpuThroughputFpsDto?.CoreLoadedP95Ms, closure0.CpuThroughputFpsDto?.CoreLoadedP99Ms));
		summaryModel.SetScoreModel(scoreModel);
		object obj4;
		if (availableDto != null && availableDto.Available)
		{
			obj4 = new CountModelManager();
			((CountModelManager)obj4).SetFlag(enabled: true);
			((CountModelManager)obj4).SetCountModel(ResolveCountModel(availableDto.BaselineP50Ms, availableDto.BaselineP95Ms, availableDto.BaselineP99Ms));
			((CountModelManager)obj4).SetCountModel2(ResolveCountModel(availableDto.LoadedP50Ms, availableDto.LoadedP95Ms, availableDto.LoadedP99Ms));
		}
		else
		{
			obj4 = null;
		}
		summaryModel.Display = (CountModelManager)obj4;
		summaryModel.SetVersionModel3(PcBenchmarkHelper3.ResolveVersionModel3(schemaVersionDto?.LatencyPath));
		summaryModel.SetDebuggerModel(PcBenchmarkHelper3.ResolveDebuggerModel(new PolicyRevisionDto2
		{
			Quality = schemaVersionDto?.Quality,
			Warnings = schemaVersionDto?.EngineWarnings
		}) ?? new DebuggerModel
		{
			Status = GetCpuScoreDto().Name4
		});
		object obj5;
		if (apiDto == null && schemaVersionDto?.PresentData == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = new BaselineModel2();
			((BaselineModel2)obj5).SetText2(apiDto?.Api);
			((BaselineModel2)obj5).SetText3(apiDto?.SwapEffect);
			((BaselineModel2)obj5).Mode = apiDto?.Mode;
			((BaselineModel2)obj5).Width = apiDto?.Width;
			((BaselineModel2)obj5).Height = apiDto?.Height;
			((BaselineModel2)obj5).SetBoolean(apiDto?.Tearing);
			((BaselineModel2)obj5).SetBoolean2(apiDto?.WaitableSwapChain);
			((BaselineModel2)obj5).SetText4(apiDto?.HudMode);
			((BaselineModel2)obj5).Baseline = PcBenchmarkHelper3.ResolveReasonModel2(schemaVersionDto?.PresentData?.Baseline);
			((BaselineModel2)obj5).Loaded = PcBenchmarkHelper3.ResolveReasonModel2(schemaVersionDto?.PresentData?.Loaded);
		}
		summaryModel.SetBaselineModel2((BaselineModel2)obj5);
		summaryModel.Cpu = closure0.ResolveCountModelManager3(1, () => ResolveCountModelManager3(closure0.CpuThroughputFpsDto?.CpuThroughputFps, null, null, closure0.CpuThroughputFpsDto?.CpuFrameP50Ms, closure0.CpuThroughputFpsDto?.CpuFrameP99Ms));
		summaryModel.SetCountModelManager3(closure0.ResolveCountModelManager3(5, () => ResolveCountModelManager3(closure0.CpuThroughputFpsDto?.CombinedThroughputFps, null, null, closure0.CpuThroughputFpsDto?.CombinedFrameP50Ms, closure0.CpuThroughputFpsDto?.CombinedFrameP99Ms)));
		CountModelManager3Manager countModelManager3Manager = new CountModelManager3Manager();
		countModelManager3Manager.SetCountModelManager3(closure0.ResolveCountModelManager3(2, () => ResolveCountModelManager3(closure0.CpuThroughputFpsDto?.GpuGeometryThroughputFps, null, null, null, null)));
		countModelManager3Manager.SetCountModelManager32(closure0.ResolveCountModelManager3(3, () => ResolveCountModelManager3(closure0.CpuThroughputFpsDto?.GpuShaderThroughputFps, null, null, closure0.CpuThroughputFpsDto?.GpuShaderFrameP50Ms, closure0.CpuThroughputFpsDto?.GpuShaderFrameP99Ms)));
		countModelManager3Manager.SetCountModelManager33(closure0.ResolveCountModelManager3(4, () => ResolveCountModelManager3(closure0.CpuThroughputFpsDto?.GpuComputeThroughputFps, null, null, null, null)));
		summaryModel.Gpu = countModelManager3Manager;
		return summaryModel;
	}

	private static bool IsValidDouble(double? value)
	{
		if (value.HasValue && value.Value >= 0.0 && !double.IsNaN(value.Value))
		{
			return !double.IsInfinity(value.Value);
		}
		return false;
	}

	private KeyModel15 ResolveKeyModel15(SchemaVersionDto4 schemaVersionDto4, List<KeyModel16> items, List<KeyModel16> items2)
	{
		if (schemaVersionDto4 == null)
		{
			return null;
		}
		LocalClosure5 localClosure = default(LocalClosure5);
		localClosure.List = new List<SecondValueModel>();
		List<KeyModel16> list = new List<KeyModel16>();
		AddEntryKeyModel16(items2, schemaVersionDto4.LatencyPath);
		AddEntry2(list, schemaVersionDto4.PresentData);
		if (schemaVersionDto4.Presentation != null)
		{
			AddEntry4(_topLabel("PcBenchmarkDiagnosticsPresentationApi"), schemaVersionDto4.Presentation.Api, ref localClosure);
			AddEntry4(_topLabel("PcBenchmarkDiagnosticsSwapEffect"), schemaVersionDto4.Presentation.SwapEffect, ref localClosure);
			AddEntry4(_topLabel("PcBenchmarkDiagnosticsPresentationMode"), schemaVersionDto4.Presentation.Mode, ref localClosure);
			AddEntry4(_topLabel("PcBenchmarkDiagnosticsHudMode"), schemaVersionDto4.Presentation.HudMode, ref localClosure);
			if (schemaVersionDto4.Presentation.Width.HasValue && schemaVersionDto4.Presentation.Height.HasValue)
			{
				AddEntry4(_topLabel("PcBenchmarkDiagnosticsResolution"), schemaVersionDto4.Presentation.Width + " × " + schemaVersionDto4.Presentation.Height, ref localClosure);
			}
		}
		if (schemaVersionDto4.Quality != null)
		{
			AddEntry4(_topLabel("PcBenchmarkDiagnosticsScreenTime"), schemaVersionDto4.Quality.DisplayDiagnosticComplete ? _topLabel("finished") : _topLabel("PcBenchmarkDiagnosticsIncomplete"), ref localClosure);
			AddEntry4(_topLabel("PcBenchmarkDiagnosticsEtwLosses"), schemaVersionDto4.Quality.EtwCriticalLosses.ToString("N0", CultureInfo.CurrentCulture), ref localClosure);
		}
		if (localClosure.List.Count <= 0 && list.Count <= 0)
		{
			return null;
		}
		return new KeyModel15("diagnostics", _topLabel("PcBenchmarkRunDiagnostics"), "InformationOutline", localClosure.List, list);
	}

	private void AddEntrySecondValueModel(List<SecondValueModel> items, string text, double? amount2, double? amount3)
	{
		if (IsValidDouble(amount2))
		{
			items.Add(new SecondValueModel(text + " · P95", PcBenchmarkWarningBatterySaverHelper.FormatText2(amount2, _topLabel)));
		}
		if (IsValidDouble(amount3))
		{
			items.Add(new SecondValueModel(text + " · P99", PcBenchmarkWarningBatterySaverHelper.FormatText2(amount3, _topLabel)));
		}
	}

	private void AddEntryKeyModel16(List<KeyModel16> items, VersionDto2 versionDto2)
	{
		LocalClosure4 localClosure = default(LocalClosure4);
		localClosure.VersionDto2 = versionDto2;
		localClosure.BadgesModel = this;
		if (localClosure.VersionDto2 != null)
		{
			List<NumberModel> list = new List<NumberModel>();
			AddEntryNumberModel(list, "1", "PcBenchmarkLatencyWake", "signal_to_consumer_wake", "consumer_wake", null, ref localClosure);
			AddEntryNumberModel(list, "2", "PcBenchmarkLatencyCpu", "cpu_processing", "cpu_end", null, ref localClosure);
			AddEntryNumberModel(list, "3", "PcBenchmarkLatencyBeforeSubmit", "cpu_end_to_submit_start", "workload_submit_start", null, ref localClosure);
			AddEntryNumberModel(list, "4", "PcBenchmarkLatencyToGpu", "submit_start_to_gpu_begin", "gpu_begin", null, ref localClosure);
			AddEntryNumberModel(list, "5", "PcBenchmarkLatencyGpu", "gpu_execution", "gpu_complete", null, ref localClosure);
			AddEntryNumberModel(list, "6", "PcBenchmarkLatencyToDisplay", "gpu_complete_to_screen_time", "screen_time", null, ref localClosure);
			List<NumberModel> list2 = new List<NumberModel>();
			AddEntryNumberModel(list2, string.Empty, "PcBenchmarkLatencyTimer", null, null, (ZeroPointDto zeroPointDto9) => zeroPointDto9?.PreSignal?.TimerLatenessMs, ref localClosure);
			AddEntryNumberModel(list2, string.Empty, "PcBenchmarkLatencySubmit", "workload_submit_cpu_span", "workload_submit_end", null, ref localClosure);
			AddEntryNumberModel(list2, string.Empty, "PcBenchmarkLatencyPresentStart", null, "presentation_start", null, ref localClosure);
			AddEntryNumberModel(list2, string.Empty, "PcBenchmarkLatencyPresent", "presentation_cpu_span", "presentation_end", null, ref localClosure);
			AddEntryNumberModel(list2, string.Empty, "PcBenchmarkLatencyPresentToDisplay", "presentation_start_to_screen_time", "screen_time", null, ref localClosure);
			if (list.Count > 0 || list2.Count > 0)
			{
				items.Add(new KeyModel16("latency-path", _topLabel("PcBenchmarkLatencyDetails"), _topLabel("PcBenchmarkResultBaseline"), _topLabel("PcBenchmarkResultLoaded"), Array.Empty<SecondValueModel>(), list, list2));
			}
		}
	}

	private void AddEntry2(List<KeyModel16> items, LatencyBaselineDto latencyBaselineDto)
	{
		if (latencyBaselineDto != null)
		{
			LocalClosure localClosure = default(LocalClosure);
			localClosure.List = new List<SecondValueModel>();
			AddEntry6(_topLabel("PcBenchmarkPresentSubmitted"), latencyBaselineDto.Baseline?.Submitted, latencyBaselineDto.Loaded?.Submitted, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkPresentCaptured"), latencyBaselineDto.Baseline?.Captured, latencyBaselineDto.Loaded?.Captured, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkPresentMatched"), latencyBaselineDto.Baseline?.Matched, latencyBaselineDto.Loaded?.Matched, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkPresentDisplayed"), latencyBaselineDto.Baseline?.Displayed, latencyBaselineDto.Loaded?.Displayed, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkPresentDiscarded"), latencyBaselineDto.Baseline?.Dropped, latencyBaselineDto.Loaded?.Dropped, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkPresentUnmatched"), latencyBaselineDto.Baseline?.Unmatched, latencyBaselineDto.Loaded?.Unmatched, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkPresentIncomplete"), latencyBaselineDto.Baseline?.Incomplete, latencyBaselineDto.Loaded?.Incomplete, ref localClosure);
			AddEntry7(_topLabel("PcBenchmarkCorrelationCoverage"), latencyBaselineDto.Baseline?.CorrelationCoverage, latencyBaselineDto.Loaded?.CorrelationCoverage, ref localClosure);
			AddEntry7(_topLabel("PcBenchmarkDisplayCoverage"), latencyBaselineDto.Baseline?.DisplayCoverage, latencyBaselineDto.Loaded?.DisplayCoverage, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkEtwEvents"), latencyBaselineDto.Baseline?.EtwLosses?.Events, latencyBaselineDto.Loaded?.EtwLosses?.Events, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkEtwBuffers"), latencyBaselineDto.Baseline?.EtwLosses?.Buffers, latencyBaselineDto.Loaded?.EtwLosses?.Buffers, ref localClosure);
			AddEntry6(_topLabel("PcBenchmarkEtwOverflow"), latencyBaselineDto.Baseline?.EtwLosses?.OverflowedPresents, latencyBaselineDto.Loaded?.EtwLosses?.OverflowedPresents, ref localClosure);
			AddEntry5(_topLabel("PcBenchmarkCaptureStatus"), latencyBaselineDto.Baseline?.CaptureStatus, latencyBaselineDto.Loaded?.CaptureStatus, ref localClosure);
			AddEntry5(_topLabel("PcBenchmarkCaptureReason"), latencyBaselineDto.Baseline?.Reason, latencyBaselineDto.Loaded?.Reason, ref localClosure);
			IEnumerable<string> enumerable = latencyBaselineDto.Baseline?.PresentModeCounts?.Keys;
			IEnumerable<string> first = enumerable ?? Enumerable.Empty<string>();
			enumerable = latencyBaselineDto.Loaded?.PresentModeCounts?.Keys;
			string[] array = first.Concat(enumerable ?? Enumerable.Empty<string>()).Distinct(StringComparer.Ordinal).OrderBy((string value10) => value10, StringComparer.Ordinal)
				.ToArray();
			long value11 = default(long);
			long value12 = default(long);
			foreach (string text in array)
			{
				SubmittedDto baseline = latencyBaselineDto.Baseline;
				long? count = ((baseline != null && (baseline.PresentModeCounts?.TryGetValue(text, out value11)).GetValueOrDefault()) ? new long?(value11) : null);
				SubmittedDto loaded = latencyBaselineDto.Loaded;
				long? count2 = ((loaded != null && (loaded.PresentModeCounts?.TryGetValue(text, out value12)).GetValueOrDefault()) ? new long?(value12) : null);
				AddEntry6(text, count, count2, ref localClosure);
			}
			if (localClosure.List.Count > 0)
			{
				items.Add(new KeyModel16("present", _topLabel("PcBenchmarkDiagnosticsPresentMon"), _topLabel("PcBenchmarkResultBaseline"), _topLabel("PcBenchmarkResultLoaded"), localClosure.List));
			}
		}
	}

	internal void RunAction2()
	{
		ProfileLoading = true;
		ProfileStatus = _topLabel("PcBenchmarkProfileLoading");
	}

	internal void ApplySchemaVersionDto(SchemaVersionDto schemaVersionDto, DisplayNameDto displayNameDto)
	{
		_schemaVersionDto = schemaVersionDto;
		_displayNameDto = displayNameDto;
		OnPropertyChanged("Windows");
		OnPropertyChanged("Gpu");
		OnPropertyChanged("ShortGpu");
		ProfileSections = PcBenchmarkProfileCpuHelper.ResolveTitleModel14(schemaVersionDto, _topLabel, flag2: true, GetSchemaVersionDto3());
		ProfileStatus = ((ProfileSections.Count == 0) ? _topLabel("PcBenchmarkProfileNotShared") : null);
		ProfileLoading = false;
		ProfileLoaded = true;
	}

	internal void RunAction3()
	{
		ProfileStatus = _topLabel("PcBenchmarkProfileUnavailable");
		ProfileLoading = false;
	}

	private void AddEntry3(List<SecondValueModel> items, string text, double? amount2, bool flag3, string text4, ref LocalClosure3 localClosure3)
	{
		if (IsValidDouble(amount2))
		{
			items.Add(new SecondValueModel(text, flag3 ? PcBenchmarkWarningBatterySaverHelper.FormatTextDouble(amount2, _topLabel) : PcBenchmarkWarningBatterySaverHelper.FormatText2(amount2, _topLabel))
			{
				SecondaryText = text4
			});
		}
	}

	private void AddEntryString(string value, double? amount, double? amount2, double? amount3, double? amount4, ref LocalClosure3 localClosure3)
	{
		AddEntry3(localClosure3.List, value + " / " + _topLabel("PcBenchmarkResultBaseline"), amount, flag3: false, null, ref localClosure3);
		List<string> list = new List<string>();
		if (IsValidDouble(amount3))
		{
			list.Add(_topLabel("PcBenchmarkResultP95") + ": " + PcBenchmarkWarningBatterySaverHelper.FormatText2(amount3, _topLabel));
		}
		if (IsValidDouble(amount4))
		{
			list.Add(_topLabel("PcBenchmarkResultP99") + ": " + PcBenchmarkWarningBatterySaverHelper.FormatText2(amount4, _topLabel));
		}
		AddEntry3(localClosure3.List, value + " / " + _topLabel("PcBenchmarkResultLoaded"), amount2, flag3: false, string.Join(Environment.NewLine, list), ref localClosure3);
	}

	internal static CountModelManager3 ResolveCountModelManager3(double? value, double? amount, double? amount2, double? amount3, double? amount4)
	{
		if (!value.HasValue && !amount.HasValue && !amount2.HasValue && !amount3.HasValue && !amount4.HasValue)
		{
			return null;
		}
		CountModelManager3 countModelManager = new CountModelManager3();
		countModelManager.SetDouble(value);
		countModelManager.SetDouble2(amount);
		countModelManager.SetDouble3(amount2);
		object obj;
		if (!amount3.HasValue && !amount4.HasValue)
		{
			obj = null;
		}
		else
		{
			obj = new CountModel();
			((CountModel)obj).SetDouble4(amount3);
			((CountModel)obj).SetDouble7(amount4);
		}
		countModelManager.SetCountModel((CountModel)obj);
		return countModelManager;
	}

	internal static CountModel ResolveCountModel(double? value, double? amount, double? amount2)
	{
		if (!value.HasValue && !amount.HasValue && !amount2.HasValue)
		{
			return null;
		}
		CountModel countModel = new CountModel();
		countModel.SetDouble4(value);
		countModel.SetDouble6(amount);
		countModel.SetDouble7(amount2);
		return countModel;
	}

	internal static void AddEntry4(string value, string text, ref LocalClosure5 localClosure5)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			localClosure5.List.Add(new SecondValueModel(value, text));
		}
	}

	private void AddEntryNumberModel(List<NumberModel> items, string text, string text2, string text3, string text4, Func<ZeroPointDto, CountDto> selector, ref LocalClosure4 localClosure4)
	{
		ZeroPointDto baseline = localClosure4.VersionDto2.Baseline;
		ZeroPointDto loaded = localClosure4.VersionDto2.Loaded;
		CountDto countDto;
		if (selector != null)
		{
			countDto = selector(baseline);
			if (countDto != null)
			{
				goto IL_0035;
			}
		}
		countDto = ResolveCountDtoZeroPointDto(baseline, text3);
		goto IL_0035;
		IL_0051:
		CountDto countDto2;
		CountDto countDto3 = (CountDto)countDto2;
		CountDto countDto4 = ResolveCountDto(baseline, text4);
		CountDto countDto5 = ResolveCountDto(loaded, text4);
		CountDto countDto6;
		if (countDto6 != null || countDto3 != null || countDto4 != null || countDto5 != null)
		{
			items.Add(new NumberModel(text, _topLabel(text2), FormatText(countDto6, ref localClosure4), FormatTextCountDto(countDto4, ref localClosure4), FormatText(countDto3, ref localClosure4), FormatTextCountDto(countDto5, ref localClosure4), FormatText2(countDto6, ref localClosure4), FormatText2(countDto3, ref localClosure4)));
		}
		return;
		IL_0035:
		countDto6 = countDto;
		if (selector != null)
		{
			countDto2 = selector(loaded);
			if (countDto2 != null)
			{
				goto IL_0051;
			}
		}
		countDto2 = ResolveCountDtoZeroPointDto(loaded, text3);
		goto IL_0051;
	}

	internal static CountDto ResolveCountDto(ZeroPointDto zeroPointDto, string text)
	{
		if (zeroPointDto != null && !string.IsNullOrWhiteSpace(text))
		{
			return zeroPointDto.Stages?.FirstOrDefault((CumulativeMsDto cumulativeMsDt21) => cumulativeMsDt21?.Id == text)?.CumulativeMs;
		}
		return null;
	}

	internal static CountDto ResolveCountDtoZeroPointDto(ZeroPointDto zeroPointDto, string text)
	{
		if (zeroPointDto != null && !string.IsNullOrWhiteSpace(text))
		{
			return zeroPointDto.Segments?.FirstOrDefault((DurationMsDto durationMsDto2) => durationMsDto2?.Id == text)?.DurationMs;
		}
		return null;
	}

	private string FormatText(CountDto countDto, ref LocalClosure4 localClosure4)
	{
		string text = FormatTextCountDto(countDto, ref localClosure4);
		if (text != null)
		{
			return "+ " + text;
		}
		return null;
	}

	private string FormatTextCountDto(CountDto countDto, ref LocalClosure4 localClosure4)
	{
		if (!IsValidDouble(countDto?.Median))
		{
			return null;
		}
		return PcBenchmarkWarningBatterySaverHelper.FormatText2(countDto.Median, _topLabel);
	}

	private string FormatText2(CountDto countDto, ref LocalClosure4 localClosure4)
	{
		if (countDto != null)
		{
			return string.Format(CultureInfo.CurrentCulture, "P95: {0}   P99: {1}", PcBenchmarkWarningBatterySaverHelper.FormatText2(countDto.P95, _topLabel), PcBenchmarkWarningBatterySaverHelper.FormatText2(countDto.P99, _topLabel));
		}
		return null;
	}

	internal static void AddEntry5(string value, string text, string text2, ref LocalClosure localClosure)
	{
		if (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(text2))
		{
			localClosure.List.Add(new SecondValueModel(value, text, text2));
		}
	}

	internal static void AddEntry6(string value, long? count, long? count2, ref LocalClosure localClosure)
	{
		if (count.HasValue || count2.HasValue)
		{
			localClosure.List.Add(new SecondValueModel(value, count?.ToString("N0", CultureInfo.CurrentCulture), count2?.ToString("N0", CultureInfo.CurrentCulture)));
		}
	}

	internal static void AddEntry7(string value, double? amount, double? amount2, ref LocalClosure localClosure)
	{
		if (amount.HasValue || amount2.HasValue)
		{
			localClosure.List.Add(new SecondValueModel(value, FormatTextDouble(amount), FormatTextDouble(amount2)));
		}
	}

	internal static string FormatTextDouble(double? value)
	{
		if (value.HasValue)
		{
			return (value.Value * 100.0).ToString("0.0", CultureInfo.CurrentCulture) + "%";
		}
		return null;
	}
}
