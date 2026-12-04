using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Community;
using BoosterX.Modules.PcBenchmark.Domain;
using BoosterX.UI;
using Material.Icons;
using PcBenchmark.Policy;

namespace BoosterX.Core;

internal sealed class PcBenchmarkService : ObservableViewModelBase
{
	private sealed class DisposableScope : IDisposable
	{
		private PcBenchmarkService _pcBenchmarkService;

		internal DisposableScope(PcBenchmarkService pcBenchmarkService)
		{
			_pcBenchmarkService = pcBenchmarkService;
		}

		public void Dispose()
		{
			PcBenchmarkService pcBenchmarkService = _pcBenchmarkService;
			_pcBenchmarkService = null;
			if (pcBenchmarkService != null && --pcBenchmarkService._isBusy <= 0)
			{
				pcBenchmarkService.RunActionString(new string[6] { "IsBusy", "IsBusyOverlayVisible", "CanStart", "CanCompare", "CanSubmit", "CanRequestRawTicket" });
				Start();
			}
		}

		void IDisposable.Dispose()
		{

			this.Dispose();
		}
	}

	private readonly BoosterX.Modules.PcBenchmark.PcBenchmarkService _pcBenchmarkService;

	private CancellationTokenSource _cts;

	private Task _task = Task.CompletedTask;

	private long _length;

	private readonly StateModel12 _stateModel12;

	private readonly StateModel15 _stateModel15;

	private readonly IPcBenchmark3 _pcBenchmark3;

	private readonly PcBenchmarkService4 _pcBenchmarkService4;

	private readonly PcBenchmarkService7 _pcBenchmarkService7;

	private readonly Func<BoosterXOptionKind10, CapturePolicyRevisionModel, bool> _factory;

	private readonly Action<string> _callback;

	private readonly Func<string, string> _comparisonSelectionStatus;

	private readonly string _name;

	private CancellationTokenSource _cts2;

	private Task _isRunActive;

	private CancellationTokenSource _cts3;

	private CapturePolicyRevisionModel _isSubmissionQualityReady;

	private RunIdDto _isSubmissionUploaded;

	private string _text;

	private bool _isEnabled;

	private int _isBusy;

	private bool _canStart;

	private State18 _state;

	private string _engineStatus;

	private string _engineDetail;

	private string _hardwareSummary;

	private string _operationStatus;

	private string _errorTitle;

	private string _errorMessage;

	private string _technicalDetails;

	private BaselineLatencyPathModel _currentResult;

	private BeforeModel _comparison;

	private TechnicalDetailsModel _diagnostics;

	private DateModel _selectedBefore;

	private DateModel _selectedAfter;

	private SecondaryTextModel _selectedTest;

	private SecondaryTextModel _secondaryTextModel;

	private readonly Dictionary<string, string> _cache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private bool _compactSubmissionConsent;

	private bool _publishAlias;

	private string _publicAlias;

	private bool _publishProBadge;

	private bool _publishOptimizationIndex;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private string _nicknameStatus;

	private bool _shareSystemProfile;

	private bool _shareSystemProfile2;

	private bool _shareMotherboardAndBios;

	private bool _shareDisplay;

	private bool _shareBenchmarkEnvironment;

	private bool _shareAdvancedDiagnostics;

	private bool _rawUploadConsent;

	private string _submissionStatus;

	private bool _isSubmissionProgressVisible;

	private bool _showSubmissionDetails;

	private string _leaderboardStatus;

	private bool _leaderboardAvailable;

	private bool _isLeaderboardLoading;

	private bool _isMyRankVisible;

	private GlobalMode _leaderboardScope;

	private IconModel2 _selectedLeaderboardView;

	private int _leaderboardPage = 1;

	private int _count = 25;

	private string _leaderboardPageInput = "1";

	private long _length2;

	private long _leaderboardTotal;

	private DisplayModel _selectedReportReason;

	private string _reportDetails;

	private DescriptionModel3 _selectedProfile;

	private string _customOnly = "all";

	private TransitionModel _customDurations = new TransitionModel();

	private int _count2;

	private DateTime _timestamp;

	private bool _isEnabled4;

	private readonly CryptoServiceManager _cryptoServiceManager = new CryptoServiceManager();

	private readonly PcBenchmarkService2 _pcBenchmarkService2 = new PcBenchmarkService2();

	private CommunityState _communityFormVisible;

	private Task _task2 = Task.CompletedTask;

	private CancellationTokenSource _cts4;

	private CommunitySearch _communitySearch;

	private Guid _id = Guid.NewGuid();

	private bool _communityBusy;

	private bool _filtersOpen;

	private bool _isEnabled5;

	private string _communityStatus;

	private string _communityRequestCode;

	private bool _shareCommunityContacts;

	private string _communityContactsText = string.Empty;

	public ICommand StartCommand { get; }

	public ICommand RestartCommand { get; }

	public ICommand CancelCommand { get; }

	public ICommand ShowReadyCommand { get; }

	public ICommand NewTestCommand { get; }

	public ICommand ShowHistoryCommand { get; }

	public ICommand RunDiagnosticsCommand { get; }

	public ICommand OpenHistoryResultCommand { get; }

	public ICommand DeleteRunCommand { get; }

	public ICommand OpenTestCommand { get; }

	public ICommand DeleteTestCommand { get; }

	public ICommand ToggleComparisonCommand { get; }

	public ICommand CompareCommand { get; }

	public ICommand AddLeaderboardComparisonCommand { get; }

	public ICommand RemoveComparisonCommand { get; }

	public ICommand RebuildHistoryCommand { get; }

	public ICommand CopyTechnicalDetailsCommand { get; }

	public ICommand CopyDiagnosticsCommand { get; }

	public ICommand ShowLeaderboardCommand { get; }

	public ICommand RefreshLeaderboardCommand { get; }

	public ICommand SelectLeaderboardScopeCommand { get; }

	public ICommand ShowMyRankCommand { get; }

	public ICommand PreviousLeaderboardPageCommand { get; }

	public ICommand NextLeaderboardPageCommand { get; }

	public ICommand GoToLeaderboardPageCommand { get; }

	public ICommand FindMeLeaderboardCommand { get; }

	public ICommand SubmitCommand { get; }

	public ICommand CheckNicknameCommand { get; }

	public ICommand ToggleSubmissionDetailsCommand { get; }

	public ICommand RefreshSubmissionStatusCommand { get; }

	public ICommand ReportResultCommand { get; }

	public ICommand RequestRawTicketCommand { get; }

	public ICommand PublishResultCommand { get; }

	public ICommand ActivatePublicationCommand { get; }

	public ICommand ActivateCurrentPublicationCommand { get; }

	public ObservableCollection<DateModel> History { get; } = new ObservableCollection<DateModel>();

	public ObservableCollection<SecondaryTextModel> Tests { get; } = new ObservableCollection<SecondaryTextModel>();

	public ObservableCollection<BadgesModel> LeaderboardEntries { get; } = new ObservableCollection<BadgesModel>();

	public ObservableCollection<ScopeModel3> MyRanks { get; } = new ObservableCollection<ScopeModel3>();

	public ObservableCollection<SubmissionIdModel> Publications { get; } = new ObservableCollection<SubmissionIdModel>();

	public bool HasPublications => Publications.Count > 0;

	public ObservableCollection<IconModel2> LeaderboardViews { get; } = new ObservableCollection<IconModel2>();

	public ObservableCollection<DescriptionModel3> Profiles { get; } = new ObservableCollection<DescriptionModel3>();

	public IReadOnlyList<DescriptionModel10> CustomTestSelections { get; }

	public IReadOnlyList<DisplayModel> ReportReasons { get; }

	public State18 State
	{
		get
		{
			return _state;
		}
		private set
		{
			SetProperty(ref _state, value, "State", null, new string[20]
			{
				"IsLoadingVisible", "IsReadyVisible", "IsTestHeaderVisible", "IsOperationVisible", "IsResultVisible", "IsHistoryVisible", "IsLeaderboardVisible", "IsCompareVisible", "IsErrorVisible", "IsTestingSectionSelected",
				"IsComparisonSectionSelected", "IsRatingSectionSelected", "IsTestListInteractionEnabled", "IsRunActive", "IsBusyOverlayVisible", "CanStart", "CanCompare", "OperationTitle", "OperationSubtitle", "CanCancel"
			});
		}
	}

	public bool IsBusy => _isBusy > 0;

	public bool IsBusyOverlayVisible
	{
		get
		{
			bool result;
			if (result = _isBusy > 0 && !_isSubmissionProgressVisible)
			{
				bool flag;
				switch (State)
				{
				default:
					flag = false;
					break;
				case (State18)1:
				case (State18)5:
				case (State18)6:
				case (State18)8:
				case (State18)9:
					flag = true;
					break;
				}
				result = flag;
			}
			return result;
		}
	}

	public bool IsSubmissionProgressVisible => _isSubmissionProgressVisible;

	public bool IsLoadingVisible => State == (State18)0;

	public bool IsReadyVisible => State == (State18)1;

	public bool IsOperationVisible
	{
		get
		{
			State18 state = State;
			if ((uint)(state - 2) <= 2u)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsResultVisible => State == (State18)5;

	public bool IsTestHeaderVisible
	{
		get
		{
			if (SelectedTest != null)
			{
				if (!IsReadyVisible)
				{
					if (IsResultVisible && SelectedTest.IsCompleted)
					{
						return string.Equals(SelectedTest.GetDateModel().GetCapturePolicyRevisionModel().RunId, CurrentResult?.RunId, StringComparison.OrdinalIgnoreCase);
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanRestart
	{
		get
		{
			if (!IsBusy && !IsRunActive && IsResultVisible)
			{
				return IsTestHeaderVisible;
			}
			return false;
		}
	}

	public bool IsHistoryVisible => State == (State18)6;

	public bool IsLeaderboardVisible => State == (State18)7;

	public bool IsCompareVisible => State == (State18)8;

	public bool IsErrorVisible => State == (State18)9;

	public bool IsTestingSectionSelected
	{
		get
		{
			State18 state = State;
			if ((uint)state > 5u && state != (State18)9)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsComparisonSectionSelected
	{
		get
		{
			State18 state = State;
			if (state != (State18)6 && state != (State18)8)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsRatingSectionSelected => State == (State18)7;

	public bool IsTestListInteractionEnabled => !IsRatingSectionSelected;

	public bool IsRunActive
	{
		get
		{
			if (_isRunActive != null)
			{
				return !_isRunActive.IsCompleted;
			}
			return false;
		}
	}

	public bool CanCancel
	{
		get
		{
			if (IsRunActive)
			{
				return State != (State18)4;
			}
			return false;
		}
	}

	public bool HasHistory => History.Count != 0;

	public bool IsHistoryEmpty => History.Count == 0;

	public bool CanStart
	{
		get
		{
			if (_canStart && !IsBusy && !IsRunActive && Validate5())
			{
				return Validate3();
			}
			return false;
		}
	}

	public DescriptionModel3 SelectedProfile
	{
		get
		{
			return _selectedProfile;
		}
		set
		{
			SetProperty(ref _selectedProfile, value, "SelectedProfile", RunAction2, new string[4] { "IsCustomProfile", "ProfileStatus", "EstimatedDuration", "CanStart" });
		}
	}

	public bool IsCustomProfile
	{
		get
		{
			DescriptionModel3 selectedProfile = SelectedProfile;
			if (selectedProfile == null)
			{
				return false;
			}
			return selectedProfile.Kind == PcBenchmarkExecutionProfileKind.Custom;
		}
	}

	public string CustomOnly
	{
		get
		{
			return _customOnly;
		}
		set
		{
			bool flag;
			switch (value)
			{
			default:
				flag = false;
				break;
			case "cpu":
			case "gpu":
			case "combined":
				flag = true;
				break;
			}
			string item = (flag ? value : "all");
			SetProperty(ref _customOnly, item, "CustomOnly", RunAction5, new string[7] { "SelectedCustomTestSelection", "IsCpuDurationVisible", "IsGpuDurationVisible", "IsCombinedDurationVisible", "AreLatencyDurationsVisible", "EstimatedDuration", "CanStart" });
		}
	}

	public DescriptionModel10 SelectedCustomTestSelection
	{
		get
		{
			return CustomTestSelections.First(IsValidDescriptionModel10);
		}
		set
		{
			if (value != null)
			{
				CustomOnly = value.Value;
			}
		}
	}

	public bool IsCpuDurationVisible
	{
		get
		{
			string customOnly = CustomOnly;
			if (!(customOnly == "all") && !(customOnly == "cpu"))
			{
				return false;
			}
			return true;
		}
	}

	public bool IsGpuDurationVisible
	{
		get
		{
			string customOnly = CustomOnly;
			if (!(customOnly == "all") && !(customOnly == "gpu"))
			{
				return false;
			}
			return true;
		}
	}

	public bool IsCombinedDurationVisible
	{
		get
		{
			string customOnly = CustomOnly;
			if (!(customOnly == "all") && !(customOnly == "combined"))
			{
				return false;
			}
			return true;
		}
	}

	public bool AreLatencyDurationsVisible => CustomOnly == "all";

	public TransitionModel CustomDurations
	{
		get
		{
			return _customDurations;
		}
		private set
		{
			SetProperty(ref _customDurations, value, "CustomDurations", null, new string[11]
			{
				"EstimatedDuration", "CanStart", "CustomTransition", "CustomWarmup", "CustomCpu", "CustomGpu", "CustomCombined", "CustomCalibration", "CustomLatencyWarmup", "CustomLatencyBaseline",
				"CustomLatencyLoaded"
			});
		}
	}

	public double CustomTransition
	{
		get
		{
			return CalculateValue(CustomDurations.Transition);
		}
		set
		{
			RunActionString("CustomTransition", value, 100, (TransitionModel transitionMode148) => transitionMode148.Transition, delegate(TransitionModel transitionMode149, int count149P1)
			{
				transitionMode149.Transition = count149P1;
			});
		}
	}

	public double CustomWarmup
	{
		get
		{
			return CalculateValue(CustomDurations.Warmup);
		}
		set
		{
			RunActionString("CustomWarmup", value, 1000, (TransitionModel transitionMode150) => transitionMode150.Warmup, delegate(TransitionModel transitionMode151, int count151P1)
			{
				transitionMode151.Warmup = count151P1;
			});
		}
	}

	public double CustomCpu
	{
		get
		{
			return CalculateValue(CustomDurations.Cpu);
		}
		set
		{
			RunActionString("CustomCpu", value, 1000, (TransitionModel transitionMode152) => transitionMode152.Cpu, delegate(TransitionModel transitionMode153, int count153P1)
			{
				transitionMode153.Cpu = count153P1;
			});
		}
	}

	public double CustomGpu
	{
		get
		{
			return CalculateValue(CustomDurations.Gpu);
		}
		set
		{
			RunActionString("CustomGpu", value, 1000, (TransitionModel transitionMode154) => transitionMode154.Gpu, delegate(TransitionModel transitionMode155, int count155P1)
			{
				transitionMode155.Gpu = count155P1;
			});
		}
	}

	public double CustomCombined
	{
		get
		{
			return CalculateValue(CustomDurations.Combined);
		}
		set
		{
			RunActionString("CustomCombined", value, 1000, (TransitionModel transitionMode156) => transitionMode156.Combined, delegate(TransitionModel transitionMode157, int count157P1)
			{
				transitionMode157.Combined = count157P1;
			});
		}
	}

	public double CustomCalibration
	{
		get
		{
			return CalculateValue(CustomDurations.Calibration);
		}
		set
		{
			RunActionString("CustomCalibration", value, 1000, (TransitionModel transitionMode158) => transitionMode158.Calibration, delegate(TransitionModel transitionMode159, int count159P1)
			{
				transitionMode159.Calibration = count159P1;
			});
		}
	}

	public double CustomLatencyWarmup
	{
		get
		{
			return CalculateValue(CustomDurations.LatencyWarmup);
		}
		set
		{
			RunActionString("CustomLatencyWarmup", value, 500, (TransitionModel transitionMode160) => transitionMode160.LatencyWarmup, delegate(TransitionModel transitionMode161, int count161P1)
			{
				transitionMode161.LatencyWarmup = count161P1;
			});
		}
	}

	public double CustomLatencyBaseline
	{
		get
		{
			return CalculateValue(CustomDurations.LatencyBaseline);
		}
		set
		{
			RunActionString("CustomLatencyBaseline", value, 1000, (TransitionModel transitionMode162) => transitionMode162.LatencyBaseline, delegate(TransitionModel transitionMode163, int count163P1)
			{
				transitionMode163.LatencyBaseline = count163P1;
			});
		}
	}

	public double CustomLatencyLoaded
	{
		get
		{
			return CalculateValue(CustomDurations.LatencyLoaded);
		}
		set
		{
			RunActionString("CustomLatencyLoaded", value, 1000, (TransitionModel transitionMode164) => transitionMode164.LatencyLoaded, delegate(TransitionModel transitionMode165, int count165P1)
			{
				transitionMode165.LatencyLoaded = count165P1;
			});
		}
	}

	public string ProfileStatus
	{
		get
		{
			DescriptionModel3 selectedProfile = SelectedProfile;
			return ((selectedProfile != null && selectedProfile.Kind == PcBenchmarkExecutionProfileKind.Candidate) ? _comparisonSelectionStatus("PcBenchmarkProfileLeaderboardEligible") : _comparisonSelectionStatus("PcBenchmarkProfileLocalUnranked")) + (string.IsNullOrEmpty(GetText2()) ? string.Empty : (" · " + GetText2()));
		}
	}

	public string EstimatedDuration
	{
		get
		{
			TransitionModel transitionModel = ResolveTransitionModel(SelectedProfile?.Kind switch
			{
				PcBenchmarkExecutionProfileKind.Quick => new TransitionModel
				{
					Transition = 250,
					Warmup = 7500,
					Cpu = 10000,
					Gpu = 15000,
					Combined = 15000,
					Calibration = 5000,
					LatencyWarmup = 1000,
					LatencyBaseline = 2500,
					LatencyLoaded = 10000
				},
				PcBenchmarkExecutionProfileKind.Extended => new TransitionModel
				{
					Transition = 1000,
					Warmup = 30000,
					Cpu = 40000,
					Gpu = 60000,
					Combined = 60000,
					Calibration = 20000,
					LatencyWarmup = 4000,
					LatencyBaseline = 40000,
					LatencyLoaded = 40000
				},
				PcBenchmarkExecutionProfileKind.Custom => CustomDurations,
				_ => new TransitionModel(),
			});
			long num = transitionModel.Transition + transitionModel.Warmup + transitionModel.Calibration;
			long num2 = num;
			DescriptionModel3 selectedProfile = SelectedProfile;
			long num3 = ((selectedProfile == null || selectedProfile.Kind != PcBenchmarkExecutionProfileKind.Custom) ? (transitionModel.Cpu + 3L * transitionModel.Gpu + transitionModel.Combined + transitionModel.LatencyWarmup + transitionModel.LatencyBaseline + transitionModel.LatencyLoaded) : (CustomOnly switch
			{
				"combined" => transitionModel.Combined,
				"gpu" => transitionModel.Gpu,
				"cpu" => transitionModel.Cpu,
				_ => transitionModel.Cpu + 3L * transitionModel.Gpu + transitionModel.Combined + transitionModel.LatencyWarmup + transitionModel.LatencyBaseline + transitionModel.LatencyLoaded,
			}));
			num = num2 + num3;
			return string.Format(_comparisonSelectionStatus("PcBenchmarkEstimatedDurationFormat"), Math.Max(0.1, Math.Round((double)num / 60000.0, 1)));
		}
	}

	public bool CanCompare
	{
		get
		{
			if ((ComparisonSelection.Count >= 2 || (SelectedBefore != null && SelectedAfter != null && SelectedBefore != SelectedAfter)) && !IsBusy)
			{
				return !IsRunActive;
			}
			return false;
		}
	}

	public string ComparisonSelectionStatus => string.Format(_comparisonSelectionStatus("PcBenchmarkComparisonSelectionCountThree"), ComparisonCount);

	public bool CompactSubmissionConsent
	{
		get
		{
			return _compactSubmissionConsent;
		}
		set
		{
			SetProperty(ref _compactSubmissionConsent, value, "CompactSubmissionConsent", null, new string[2] { "CanSubmit", "SubmissionConsentStatus" });
		}
	}

	public bool PublishAlias
	{
		get
		{
			return _publishAlias;
		}
		set
		{
			SetProperty(ref _publishAlias, value, "PublishAlias", RunAction9, new string[7] { "CanSubmit", "PublishButtonText", "SubmissionDetails", "CanCheckNickname", "IsNicknameCheckVisible", "IsSubmissionNicknameReady", "SubmissionNicknameStatus" });
		}
	}

	public string PublicAlias
	{
		get
		{
			return _publicAlias;
		}
		set
		{
			SetProperty(ref _publicAlias, value, "PublicAlias", delegate
			{
				_isEnabled2 = false;
				string text = AZHelper.MatchPattern(value);
				_nicknameStatus = ((text == null) ? null : _comparisonSelectionStatus("PcBenchmarkNicknameCategory_" + text));
				RunAction9();
			}, new string[8] { "CanSubmit", "PublishButtonText", "SubmissionDetails", "CanCheckNickname", "IsNicknameCheckVisible", "NicknameStatus", "IsSubmissionNicknameReady", "SubmissionNicknameStatus" });
		}
	}

	public bool PublishProBadge
	{
		get
		{
			return _publishProBadge;
		}
		set
		{
			SetProperty(ref _publishProBadge, value, "PublishProBadge", RunAction9, Array.Empty<string>());
		}
	}

	public bool PublishOptimizationIndex
	{
		get
		{
			return _publishOptimizationIndex;
		}
		set
		{
			SetProperty(ref _publishOptimizationIndex, value, "PublishOptimizationIndex", RunAction9, Array.Empty<string>());
		}
	}

	public bool ShareSystemProfile
	{
		get
		{
			return _shareSystemProfile;
		}
		set
		{
			if (SetProperty(ref _shareSystemProfile, value, "ShareSystemProfile", null, new string[6] { "ShareWindowsAndDrivers", "ShareMotherboardAndBios", "ShareDisplay", "ShareBenchmarkEnvironment", "ShareAdvancedDiagnostics", "SubmissionDetails" }))
			{
				_shareSystemProfile2 = value;
				_shareMotherboardAndBios = value;
				_shareDisplay = value;
				_shareBenchmarkEnvironment = value;
				_shareAdvancedDiagnostics = value;
				RunAction9();
				RunActionString(new string[5] { "ShareWindowsAndDrivers", "ShareMotherboardAndBios", "ShareDisplay", "ShareBenchmarkEnvironment", "ShareAdvancedDiagnostics" });
			}
		}
	}

	public bool RawUploadConsent
	{
		get
		{
			return _rawUploadConsent;
		}
		set
		{
			SetProperty(ref _rawUploadConsent, value, "RawUploadConsent", null, new string[1] { "CanRequestRawTicket" });
		}
	}

	public string SubmissionStatus
	{
		get
		{
			return _submissionStatus;
		}
		private set
		{
			SetProperty(ref _submissionStatus, value, "SubmissionStatus", null, new string[4] { "IsSubmissionPublished", "IsSubmissionUploaded", "IsPublicationActionVisible", "IsSubmissionStatusVisible" });
		}
	}

	public bool ShowSubmissionDetails
	{
		get
		{
			return _showSubmissionDetails;
		}
		set
		{
			SetProperty(ref _showSubmissionDetails, value, "ShowSubmissionDetails", null, new string[1] { "SubmissionDetailsToggleText" });
		}
	}

	public string SubmissionDetailsToggleText => _comparisonSelectionStatus(ShowSubmissionDetails ? "PcBenchmarkHideSubmissionDetails" : "PcBenchmarkShowSubmissionDetails");

	public string PublishButtonText
	{
		get
		{
			string text = AZHelper.NormalizeText(PublicAlias);
			if (!string.IsNullOrWhiteSpace(text))
			{
				return string.Format(_comparisonSelectionStatus("PcBenchmarkPublishAsFormat"), text);
			}
			return _comparisonSelectionStatus("PcBenchmarkPublishAnonymously");
		}
	}

	public string OptimizationIndexValue
	{
		get
		{
			if (BackEndService.Count2 <= 0)
			{
				return _comparisonSelectionStatus("PcBenchmarkUnavailable");
			}
			return BackEndService.Amount.ToString("0", CultureInfo.CurrentCulture) + "%";
		}
	}

	public bool IsSubmissionPublished
	{
		get
		{
			if (!Publications.Any(IsValidSubmissionIdModel))
			{
				if (!string.IsNullOrWhiteSpace(_text))
				{
					return string.Equals(_text, _isSubmissionQualityReady?.RunId, StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
			return true;
		}
	}

	public bool IsSubmissionUploaded
	{
		get
		{
			RunIdDto isSubmissionUploaded = _isSubmissionUploaded;
			if (isSubmissionUploaded == null)
			{
				return false;
			}
			return isSubmissionUploaded.Status == NotSubmittedMode.Submitted;
		}
	}

	public bool IsPublicationActionVisible
	{
		get
		{
			if (IsSubmissionUploaded)
			{
				return !IsSubmissionPublished;
			}
			return false;
		}
	}

	public bool IsSubmissionStatusVisible
	{
		get
		{
			if (!IsSubmissionPublished && !string.IsNullOrWhiteSpace(SubmissionStatus))
			{
				return SubmissionStatus != _comparisonSelectionStatus("PcBenchmarkNotSubmitted");
			}
			return false;
		}
	}

	public string SubmissionDetails => GetText3();

	public bool IsSubmissionQualityReady
	{
		get
		{
			if (_isSubmissionQualityReady != null)
			{
				BaselineLatencyPathModel currentResult = CurrentResult;
				if (currentResult != null && currentResult.IsScoreAvailable && !CurrentResult.IsScoreIneligible && !CurrentResult.QualityInvalid)
				{
					return CurrentResult.IsCandidatePublicationAvailable;
				}
			}
			return false;
		}
	}

	public bool IsSubmissionNicknameReady
	{
		get
		{
			if ((!string.IsNullOrWhiteSpace(PublicAlias) && AZHelper.NormalizeText(PublicAlias) == null) || (!string.IsNullOrWhiteSpace(PublicAlias) && !_isEnabled2))
			{
				return false;
			}
			return !_isEnabled3;
		}
	}

	public string SubmissionConsentStatus => _comparisonSelectionStatus(CompactSubmissionConsent ? "PcBenchmarkPublishConsentReady" : "PcBenchmarkPublishConsentRequired");

	public string SubmissionNicknameStatus
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(PublicAlias))
			{
				if (string.IsNullOrWhiteSpace(NicknameStatus))
				{
					return _comparisonSelectionStatus("PcBenchmarkPublishNicknameRequired");
				}
				return NicknameStatus;
			}
			return _comparisonSelectionStatus("PcBenchmarkPublishNicknameAnonymous");
		}
	}

	public string SubmissionQualityStatus
	{
		get
		{
			if (!IsSubmissionQualityReady)
			{
				BaselineLatencyPathModel currentResult = CurrentResult;
				if (currentResult != null && currentResult.IsCandidatePublicationAvailable)
				{
					if (!CurrentResult.QualityInvalid)
					{
						return CurrentResult.ScoreNotice;
					}
					return _comparisonSelectionStatus("PcBenchmarkPublishQualityInvalid");
				}
				return _comparisonSelectionStatus("PcBenchmarkPublishCandidateOnly");
			}
			return _comparisonSelectionStatus("PcBenchmarkPublishQualityReady");
		}
	}

	public bool CanSubmit
	{
		get
		{
			if (IsSubmissionQualityReady && CompactSubmissionConsent && IsSubmissionNicknameReady && !IsSubmissionUploaded && !IsSubmissionPublished && !IsBusy)
			{
				return !IsRunActive;
			}
			return false;
		}
	}

	public bool CanCheckNickname
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(PublicAlias) && AZHelper.MatchPattern(PublicAlias) == null && !_isEnabled3)
			{
				return !IsBusy;
			}
			return false;
		}
	}

	public bool IsNicknameCheckVisible => !string.IsNullOrWhiteSpace(PublicAlias);

	public string NicknameStatus => _nicknameStatus;

	public bool CanRefreshSubmissionStatus
	{
		get
		{
			if (_isSubmissionQualityReady != null)
			{
				return !string.IsNullOrWhiteSpace(_isSubmissionUploaded?.SubmissionId);
			}
			return false;
		}
	}

	public bool HasRawRequest => (_isSubmissionUploaded?.RequiredArtifacts?.Count).GetValueOrDefault() > 0;

	public bool IsRawUploadFeatureAvailable => false;

	public bool CanRequestRawTicket
	{
		get
		{
			if (IsRawUploadFeatureAvailable && HasRawRequest && RawUploadConsent && !IsBusy)
			{
				return !IsRunActive;
			}
			return false;
		}
	}

	public string LeaderboardStatus
	{
		get
		{
			return _leaderboardStatus;
		}
		private set
		{
			SetProperty(ref _leaderboardStatus, value, "LeaderboardStatus", null, Array.Empty<string>());
		}
	}

	public bool LeaderboardAvailable
	{
		get
		{
			return _leaderboardAvailable;
		}
		private set
		{
			SetProperty(ref _leaderboardAvailable, value, "LeaderboardAvailable", null, new string[3] { "IsLeaderboardUnavailable", "IsLeaderboardMessageVisible", "IsLeaderboardContentVisible" });
		}
	}

	public bool IsLeaderboardUnavailable => !LeaderboardAvailable;

	public bool IsLeaderboardMessageVisible
	{
		get
		{
			if (!IsLeaderboardLoading)
			{
				return IsLeaderboardUnavailable;
			}
			return false;
		}
	}

	public bool IsLeaderboardLoading
	{
		get
		{
			return _isLeaderboardLoading;
		}
		private set
		{
			SetProperty(ref _isLeaderboardLoading, value, "IsLeaderboardLoading", null, new string[3] { "IsLeaderboardMessageVisible", "IsLeaderboardContentVisible", "IsMyRankContentVisible" });
		}
	}

	public bool IsMyRankVisible
	{
		get
		{
			return _isMyRankVisible;
		}
		private set
		{
			SetProperty(ref _isMyRankVisible, value, "IsMyRankVisible", null, new string[4] { "IsLeaderboardRowsVisible", "IsLeaderboardContentVisible", "IsMyRankContentVisible", "LeaderboardScopeLabel" });
		}
	}

	public bool IsLeaderboardRowsVisible => !IsMyRankVisible;

	public bool IsLeaderboardContentVisible
	{
		get
		{
			if (!IsLeaderboardLoading && IsLeaderboardRowsVisible)
			{
				return LeaderboardAvailable;
			}
			return false;
		}
	}

	public bool IsMyRankContentVisible
	{
		get
		{
			if (IsMyRankVisible)
			{
				return !IsLeaderboardLoading;
			}
			return false;
		}
	}

	public GlobalMode LeaderboardScope
	{
		get
		{
			return _leaderboardScope;
		}
		private set
		{
			SetProperty(ref _leaderboardScope, value, "LeaderboardScope", null, new string[1] { "LeaderboardScopeLabel" });
		}
	}

	public string LeaderboardScopeLabel
	{
		get
		{
			if (IsMyRankVisible)
			{
				return _comparisonSelectionStatus("PcBenchmarkMyRank");
			}
			return LeaderboardScope switch
			{
				GlobalMode.SameCpu => _comparisonSelectionStatus("PcBenchmarkSameCpu"),
				GlobalMode.SameGpu => _comparisonSelectionStatus("PcBenchmarkSameGpu"),
				GlobalMode.SameCpuAndGpu => _comparisonSelectionStatus("PcBenchmarkSameCpuGpu"),
				GlobalMode.Similar => _comparisonSelectionStatus("PcBenchmarkSimilarPc"),
				GlobalMode.GlobalCpu => _comparisonSelectionStatus("PcBenchmarkGlobalCpu"),
				GlobalMode.GlobalGpu => _comparisonSelectionStatus("PcBenchmarkGlobalGpu"),
				_ => _comparisonSelectionStatus("PcBenchmarkGlobal"),
			};
		}
	}

	public int LeaderboardPage
	{
		get
		{
			return _leaderboardPage;
		}
		private set
		{
			SetProperty(ref _leaderboardPage, value, "LeaderboardPage", null, Array.Empty<string>());
		}
	}

	public string LeaderboardPageInput
	{
		get
		{
			return _leaderboardPageInput;
		}
		set
		{
			SetProperty(ref _leaderboardPageInput, value, "LeaderboardPageInput", null, Array.Empty<string>());
		}
	}

	public long LeaderboardTotal
	{
		get
		{
			return _leaderboardTotal;
		}
		private set
		{
			SetProperty(ref _leaderboardTotal, value, "LeaderboardTotal", null, Array.Empty<string>());
		}
	}

	public long LeaderboardTotalPages
	{
		get
		{
			if (LeaderboardTotal > 0L)
			{
				return (LeaderboardTotal - 1L) / _count + 1L;
			}
			return 0L;
		}
	}

	public bool HasNextLeaderboardPage => LeaderboardPage < LeaderboardTotalPages;

	public string LeaderboardPageCountLabel => string.Format(_comparisonSelectionStatus("PcBenchmarkLeaderboardOfPagesFormat"), LeaderboardTotalPages);

	public string LeaderboardResultRangeLabel => string.Format(_comparisonSelectionStatus("PcBenchmarkLeaderboardResultRangeFormat"), (LeaderboardEntries.Count == 0) ? 0L : ((LeaderboardPage - 1L) * _count + 1L), (LeaderboardEntries.Count == 0) ? 0L : Math.Min(LeaderboardTotal, (LeaderboardPage - 1L) * _count + LeaderboardEntries.Count), LeaderboardTotal);

	public DisplayModel SelectedReportReason
	{
		get
		{
			return _selectedReportReason;
		}
		set
		{
			SetProperty(ref _selectedReportReason, value, "SelectedReportReason", null, Array.Empty<string>());
		}
	}

	public string ReportDetails
	{
		get
		{
			return _reportDetails;
		}
		set
		{
			SetProperty(ref _reportDetails, value, "ReportDetails", null, Array.Empty<string>());
		}
	}

	public string EngineStatus
	{
		get
		{
			return _engineStatus;
		}
		private set
		{
			SetProperty(ref _engineStatus, value, "EngineStatus", null, Array.Empty<string>());
		}
	}

	public string EngineDetail
	{
		get
		{
			return _engineDetail;
		}
		private set
		{
			SetProperty(ref _engineDetail, value, "EngineDetail", null, Array.Empty<string>());
		}
	}

	public string HardwareSummary
	{
		get
		{
			return _hardwareSummary;
		}
		private set
		{
			SetProperty(ref _hardwareSummary, value, "HardwareSummary", null, Array.Empty<string>());
		}
	}

	public string OperationStatus
	{
		get
		{
			return _operationStatus;
		}
		private set
		{
			SetProperty(ref _operationStatus, value, "OperationStatus", null, Array.Empty<string>());
		}
	}

	public string OperationTitle => State switch
	{
		(State18)4 => _comparisonSelectionStatus("PcBenchmarkCancellingTitle"),
		(State18)2 => _comparisonSelectionStatus("PcBenchmarkCheckingTitle"),
		_ => _comparisonSelectionStatus("PcBenchmarkRunningTitle"),
	};

	public string OperationSubtitle => State switch
	{
		(State18)4 => _comparisonSelectionStatus("PcBenchmarkCancellingDescription"),
		(State18)2 => _comparisonSelectionStatus("PcBenchmarkCheckingDescription"),
		_ => string.IsNullOrWhiteSpace(OperationStatus) ? _comparisonSelectionStatus("PcBenchmarkRunningDescription") : OperationStatus,
	};

	public string ErrorTitle
	{
		get
		{
			return _errorTitle;
		}
		private set
		{
			SetProperty(ref _errorTitle, value, "ErrorTitle", null, Array.Empty<string>());
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		private set
		{
			SetProperty(ref _errorMessage, value, "ErrorMessage", null, Array.Empty<string>());
		}
	}

	public string TechnicalDetails
	{
		get
		{
			return _technicalDetails;
		}
		private set
		{
			SetProperty(ref _technicalDetails, value, "TechnicalDetails", null, Array.Empty<string>());
		}
	}

	public BaselineLatencyPathModel CurrentResult
	{
		get
		{
			return _currentResult;
		}
		private set
		{
			SetProperty(ref _currentResult, value, "CurrentResult", null, new string[5] { "CanSubmit", "SubmissionDetails", "IsSubmissionQualityReady", "SubmissionQualityStatus", "IsTestHeaderVisible" });
		}
	}

	public BeforeModel Comparison
	{
		get
		{
			return _comparison;
		}
		private set
		{
			SetProperty(ref _comparison, value, "Comparison", null, Array.Empty<string>());
		}
	}

	public TechnicalDetailsModel Diagnostics
	{
		get
		{
			return _diagnostics;
		}
		private set
		{
			SetProperty(ref _diagnostics, value, "Diagnostics", null, Array.Empty<string>());
		}
	}

	public bool HasDiagnostics => Diagnostics != null;

	public DateModel SelectedBefore
	{
		get
		{
			return _selectedBefore;
		}
		set
		{
			SetProperty(ref _selectedBefore, value, "SelectedBefore", null, new string[1] { "CanCompare" });
		}
	}

	public DateModel SelectedAfter
	{
		get
		{
			return _selectedAfter;
		}
		set
		{
			SetProperty(ref _selectedAfter, value, "SelectedAfter", null, new string[1] { "CanCompare" });
		}
	}

	public SecondaryTextModel SelectedTest
	{
		get
		{
			return _selectedTest;
		}
		private set
		{
			if (_selectedTest == value)
			{
				value?.SetIsSelected();
				return;
			}
			if (_selectedTest != null)
			{
				if (Tests.Contains(_selectedTest))
				{
					RunAction3();
				}
				_selectedTest.IsSelected = false;
			}
			SetProperty(ref _selectedTest, value, "SelectedTest", null, new string[1] { "IsTestHeaderVisible" });
			if (_selectedTest != null)
			{
				_selectedTest.IsSelected = true;
			}
		}
	}

	public bool ShareMemory
	{
		get
		{
			return _shareSystemProfile;
		}
		set
		{
			ShareSystemProfile = value;
		}
	}

	public bool ShareWindowsAndDrivers
	{
		get
		{
			return _shareSystemProfile2;
		}
		set
		{
			SetProperty(ref _shareSystemProfile2, value, "ShareWindowsAndDrivers", RunAction9, Array.Empty<string>());
		}
	}

	public bool ShareMotherboardAndBios
	{
		get
		{
			return _shareMotherboardAndBios;
		}
		set
		{
			SetProperty(ref _shareMotherboardAndBios, value, "ShareMotherboardAndBios", RunAction9, Array.Empty<string>());
		}
	}

	public bool ShareDisplay
	{
		get
		{
			return _shareDisplay;
		}
		set
		{
			SetProperty(ref _shareDisplay, value, "ShareDisplay", RunAction9, Array.Empty<string>());
		}
	}

	public bool ShareBenchmarkEnvironment
	{
		get
		{
			return _shareBenchmarkEnvironment;
		}
		set
		{
			SetProperty(ref _shareBenchmarkEnvironment, value, "ShareBenchmarkEnvironment", RunAction9, Array.Empty<string>());
		}
	}

	public bool ShareAdvancedDiagnostics
	{
		get
		{
			return _shareAdvancedDiagnostics;
		}
		set
		{
			SetProperty(ref _shareAdvancedDiagnostics, value, "ShareAdvancedDiagnostics", RunAction9, Array.Empty<string>());
		}
	}

	public IconModel2 SelectedLeaderboardView
	{
		get
		{
			return _selectedLeaderboardView;
		}
		set
		{
			SetProperty(ref _selectedLeaderboardView, value, "SelectedLeaderboardView", null, Array.Empty<string>());
		}
	}

	public ObservableCollection<KeyModel9> ComparisonSelection { get; } = new ObservableCollection<KeyModel9>();

	public int ComparisonCount => ComparisonSelection.Count;

	public string ComparisonButtonText => _comparisonSelectionStatus("PcBenchmarkComparison") + " (" + ComparisonCount + "/3)";

	public bool CommunityBusy
	{
		get
		{
			return _communityBusy;
		}
		private set
		{
			SetProperty(ref _communityBusy, value, "CommunityBusy", null, Array.Empty<string>());
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string CommunityStatus
	{
		get
		{
			return _communityStatus;
		}
		private set
		{
			SetProperty(ref _communityStatus, value, "CommunityStatus", null, Array.Empty<string>());
		}
	}

	public string CommunityRequestCode
	{
		get
		{
			return _communityRequestCode;
		}
		private set
		{
			SetProperty(ref _communityRequestCode, value, "CommunityRequestCode", null, Array.Empty<string>());
		}
	}

	public bool CommunityFormVisible
	{
		get
		{
			if (IsSubmissionPublished)
			{
				CommunityState communityFormVisible = _communityFormVisible;
				if (communityFormVisible == null || !communityFormVisible.Settings.RequestsEnabled)
				{
					CommunityState communityFormVisible2 = _communityFormVisible;
					if (communityFormVisible2 == null || !communityFormVisible2.Settings.ContactsEditingEnabled)
					{
						return _communityFormVisible?.Settings.ContactsVisible ?? false;
					}
				}
				return true;
			}
			return false;
		}
	}

	public bool CommunityRequestsEnabled => _communityFormVisible?.Settings.RequestsEnabled ?? false;

	public bool CommunityContactsEditable => _communityFormVisible?.Settings.ContactsEditingEnabled ?? false;

	public bool CommunityContactsVisible => _communityFormVisible?.Settings.ContactsVisible ?? false;

	public bool CommunityBadgesVisible => _communityFormVisible?.Settings.BadgesVisible ?? false;

	public bool CommunityBadgeFiltersVisible => CommunityBadgesVisible;

	public bool CommunityFiltersEnabled => _communityFormVisible?.Settings.FiltersEnabled ?? false;

	public bool FiltersOpen
	{
		get
		{
			return _filtersOpen;
		}
		set
		{
			SetProperty(ref _filtersOpen, value, "FiltersOpen", null, Array.Empty<string>());
		}
	}

	public ObservableCollection<DescriptionModel7> RequestBadges { get; } = new ObservableCollection<DescriptionModel7>();

	public ObservableCollection<DescriptionModel7> FilterBadges { get; } = new ObservableCollection<DescriptionModel7>();

	public ObservableCollection<CommunityFacet> FilterCpus { get; } = new ObservableCollection<CommunityFacet>();

	public ObservableCollection<CommunityFacet> FilterGpus { get; } = new ObservableCollection<CommunityFacet>();

	public ObservableCollection<CommunityFacet> FilterRamTiers { get; } = new ObservableCollection<CommunityFacet>();

	public CommunityFacet FilterCpu { get; set; }

	public CommunityFacet FilterGpu { get; set; }

	public CommunityFacet FilterRamTier { get; set; }

	public string FilterNickname { get; set; } = string.Empty;

	public bool FilterExactNickname { get; set; }

	public bool FilterRamTimings { get; set; }

	public bool FilterContacts { get; set; }

	public bool FilterAnyBadge { get; set; }

	public bool ShareCommunityContacts
	{
		get
		{
			return _shareCommunityContacts;
		}
		set
		{
			SetProperty(ref _shareCommunityContacts, value, "ShareCommunityContacts", null, Array.Empty<string>());
		}
	}

	public string CommunityContactsText
	{
		get
		{
			return _communityContactsText;
		}
		set
		{
			SetProperty(ref _communityContactsText, value, "CommunityContactsText", null, Array.Empty<string>());
		}
	}

	public ICommand ToggleCommunityFiltersCommand { get; private set; }

	public ICommand ApplyCommunityFiltersCommand { get; private set; }

	public ICommand ResetCommunityFiltersCommand { get; private set; }

	public ICommand SubmitBadgeRequestCommand { get; private set; }

	public ICommand RefreshBadgeRequestCommand { get; private set; }

	public ICommand HideCommunityContactsCommand { get; private set; }

	public ICommand CopyCommunityCodeCommand { get; private set; }

	public ICommand CopyCommunityContactCommand { get; private set; }

	internal PcBenchmarkService(StateModel12 stateModel12 = null, Func<BoosterXOptionKind10, CapturePolicyRevisionModel, bool> selector = null, Action<string> callback = null, Func<string, string> selector2 = null, StateModel15 stateModel15 = null, IPcBenchmark3 pcBenchmark3 = null, PcBenchmarkService4 pcBenchmarkService4 = null, OnlyModelHandler onlyModelHandler = null, string text8 = null, PcBenchmarkService7 pcBenchmarkService7 = null, BoosterX.Modules.PcBenchmark.PcBenchmarkService pcBenchmarkService = null)
	{
		_pcBenchmarkService = pcBenchmarkService ?? BoosterX.Modules.PcBenchmark.PcBenchmarkService.GetInstance();
		_stateModel12 = stateModel12 ?? new BoosterX.Modules.PcBenchmark.PcBenchmarkService2();
		_pcBenchmark3 = pcBenchmark3 ?? new PcBenchmarkService9();
		_stateModel15 = stateModel15 ?? new StateModel4(null, null, null, _pcBenchmark3);
		_pcBenchmarkService4 = pcBenchmarkService4 ?? new PcBenchmarkService4();
		_pcBenchmarkService7 = pcBenchmarkService7 ?? new PcBenchmarkService7();
		_factory = selector ?? ((Func<BoosterXOptionKind10, CapturePolicyRevisionModel, bool>)((BoosterXOptionKind10 boosterXOption146, CapturePolicyRevisionModel capturePolicyR146P1) => true));
		_callback = callback ?? ((Action<string>)delegate(string value147)
		{
			Clipboard.SetText(value147 ?? string.Empty);
		});
		_comparisonSelectionStatus = selector2 ?? new Func<string, string>(LocalizationService.GetString);
		RunAction11();
		_name = text8;
		_stateModel12.Subscribe(ExecuteStart);
		StartCommand = new RelayCommand(RunAction13, CanExecuteStart);
		RestartCommand = new RelayCommand(ExecuteRestart, CanExecuteRestart);
		CancelCommand = new RelayCommand(ExecuteCancel, CanExecuteCancel);
		ShowReadyCommand = new RelayCommand(ExecuteShowReady, CanExecuteShowReady);
		NewTestCommand = new RelayCommand(ExecuteNewTest, CanExecuteNewTest);
		ShowHistoryCommand = new RelayCommand(ExecuteShowHistory, CanExecuteShowHistory);
		RunDiagnosticsCommand = new RelayCommand(ExecuteRunDiagnostics, CanExecuteRunDiagnostics);
		OpenHistoryResultCommand = new RelayCommand(ExecuteOpenHistoryResult, CanExecuteOpenHistoryResult);
		DeleteRunCommand = new RelayCommand(ExecuteDeleteRun, CanExecuteDeleteRun);
		OpenTestCommand = new RelayCommand(ExecuteOpenTest, CanExecuteOpenTest);
		DeleteTestCommand = new RelayCommand(ExecuteDeleteTest, CanExecuteDeleteTest);
		ToggleComparisonCommand = new RelayCommand(ExecuteToggleComparison, CanExecuteToggleComparison);
		CompareCommand = new RelayCommand(ExecuteCompare, CanExecuteCompare);
		AddLeaderboardComparisonCommand = new RelayCommand(ExecuteAddLeaderboardComparison, CanExecuteAddLeaderboardComparison);
		RemoveComparisonCommand = new RelayCommand(ExecuteRemoveComparison, CanExecuteRemoveComparison);
		RebuildHistoryCommand = new RelayCommand(ExecuteRebuildHistory, CanExecuteRebuildHistory);
		CopyTechnicalDetailsCommand = new RelayCommand(ExecuteCopyTechnicalDetails, CanExecuteCopyTechnicalDetails);
		CopyDiagnosticsCommand = new RelayCommand(ExecuteCopyDiagnostics, CanExecuteCopyDiagnostics);
		ShowLeaderboardCommand = new RelayCommand(ExecuteShowLeaderboard, CanExecuteShowLeaderboard);
		RefreshLeaderboardCommand = new RelayCommand(ExecuteRefreshLeaderboard, CanExecuteRefreshLeaderboard);
		SelectLeaderboardScopeCommand = new RelayCommand(ExecuteSelectLeaderboardScope, CanExecuteSelectLeaderboardScope);
		ShowMyRankCommand = new RelayCommand(ExecuteShowMyRank, CanExecuteShowMyRank);
		PreviousLeaderboardPageCommand = new RelayCommand(ExecutePreviousLeaderboardPage, CanExecutePreviousLeaderboardPage);
		NextLeaderboardPageCommand = new RelayCommand(ExecuteNextLeaderboardPage, CanExecuteNextLeaderboardPage);
		GoToLeaderboardPageCommand = new RelayCommand(ExecuteGoToLeaderboardPage, CanExecuteGoToLeaderboardPage);
		FindMeLeaderboardCommand = new RelayCommand(ExecuteFindMeLeaderboard, CanExecuteFindMeLeaderboard);
		SubmitCommand = new RelayCommand(ExecuteSubmit, CanExecuteSubmit);
		CheckNicknameCommand = new RelayCommand(ExecuteCheckNickname, CanExecuteCheckNickname);
		ToggleSubmissionDetailsCommand = new RelayCommand(ExecuteToggleSubmissionDetails, CanExecuteToggleSubmissionDetails);
		RefreshSubmissionStatusCommand = new RelayCommand(ExecuteRefreshSubmissionStatus, CanExecuteRefreshSubmissionStatus);
		ReportResultCommand = new RelayCommand(ExecuteReportResult, CanExecuteReportResult);
		RequestRawTicketCommand = new RelayCommand(ExecuteRequestRawTicket, CanExecuteRequestRawTicket);
		PublishResultCommand = new RelayCommand(ExecutePublishResult, CanExecutePublishResult);
		ActivatePublicationCommand = new RelayCommand(ExecuteActivatePublication, CanExecuteActivatePublication);
		ActivateCurrentPublicationCommand = new RelayCommand(ExecuteActivateCurrentPublication, CanExecuteActivateCurrentPublication);
		CustomTestSelections = new BoosterX.Core.ArrayReadOnlyList<DescriptionModel10>(new DescriptionModel10[4]
		{
			new DescriptionModel10
			{
				Value = "all",
				Name = _comparisonSelectionStatus("PcBenchmarkTestSetAll"),
				Description = _comparisonSelectionStatus("PcBenchmarkTestSetAllTooltip"),
				Icon = MaterialIconKind.TuneVariant
			},
			new DescriptionModel10
			{
				Value = "cpu",
				Name = _comparisonSelectionStatus("PcBenchmarkTestSetCpu"),
				Description = _comparisonSelectionStatus("PcBenchmarkTestSetCpuTooltip"),
				Icon = MaterialIconKind.Cpu64Bit
			},
			new DescriptionModel10
			{
				Value = "gpu",
				Name = _comparisonSelectionStatus("PcBenchmarkTestSetGpu"),
				Description = _comparisonSelectionStatus("PcBenchmarkTestSetGpuTooltip"),
				Icon = MaterialIconKind.Chip
			},
			new DescriptionModel10
			{
				Value = "combined",
				Name = _comparisonSelectionStatus("PcBenchmarkTestSetCombined"),
				Description = _comparisonSelectionStatus("PcBenchmarkTestSetCombinedTooltip"),
				Icon = MaterialIconKind.ChartBoxPlusOutline
			}
		});
		RunAction4();
		SetSelectedProfile();
		VersionDto versionDto = _pcBenchmarkService4.ReadFile();
		_publishAlias = versionDto.PublishAlias;
		_publicAlias = versionDto.PublicAlias;
		string text9 = AZHelper.MatchPattern(_publicAlias);
		_nicknameStatus = ((text9 == null) ? null : _comparisonSelectionStatus("PcBenchmarkNicknameCategory_" + text9));
		_publishProBadge = versionDto.PublishProBadge;
		_publishOptimizationIndex = false;
		_shareSystemProfile = versionDto.ShareMemory || versionDto.ShareWindowsAndDrivers || versionDto.ShareMotherboardAndBios || versionDto.ShareDisplay || versionDto.ShareBenchmarkEnvironment || versionDto.ShareAdvancedDiagnostics;
		_shareSystemProfile2 = versionDto.ShareWindowsAndDrivers;
		_shareMotherboardAndBios = versionDto.ShareMotherboardAndBios;
		_shareDisplay = versionDto.ShareDisplay;
		_shareBenchmarkEnvironment = versionDto.ShareBenchmarkEnvironment;
		_shareAdvancedDiagnostics = versionDto.ShareAdvancedDiagnostics;
		ReportReasons = new BoosterX.Core.ArrayReadOnlyList<DisplayModel>(new DisplayModel[5]
		{
			new DisplayModel(ImpossibleScoreMode.ImpossibleScore, _comparisonSelectionStatus("PcBenchmarkReportImpossibleScore")),
			new DisplayModel(ImpossibleScoreMode.WrongHardware, _comparisonSelectionStatus("PcBenchmarkReportWrongHardware")),
			new DisplayModel(ImpossibleScoreMode.Duplicate, _comparisonSelectionStatus("PcBenchmarkReportDuplicate")),
			new DisplayModel(ImpossibleScoreMode.OffensiveIdentity, _comparisonSelectionStatus("PcBenchmarkReportOffensiveIdentity")),
			new DisplayModel(ImpossibleScoreMode.Other, _comparisonSelectionStatus("PcBenchmarkReportOther"))
		});
		_selectedReportReason = ReportReasons[0];
		LeaderboardViews.Add(new IconModel2
		{
			Name = _comparisonSelectionStatus("PcBenchmarkGlobal"),
			Icon = MaterialIconKind.Web,
			Scope = GlobalMode.Global
		});
		LeaderboardViews.Add(new IconModel2
		{
			Name = _comparisonSelectionStatus("PcBenchmarkGlobalCpu"),
			Icon = MaterialIconKind.Cpu64Bit,
			Scope = GlobalMode.GlobalCpu
		});
		LeaderboardViews.Add(new IconModel2
		{
			Name = _comparisonSelectionStatus("PcBenchmarkGlobalGpu"),
			Icon = MaterialIconKind.Chip,
			Scope = GlobalMode.GlobalGpu
		});
		LeaderboardViews.Add(new IconModel2
		{
			Name = _comparisonSelectionStatus("PcBenchmarkSameCpu"),
			Icon = MaterialIconKind.Cpu64Bit,
			Scope = GlobalMode.SameCpu
		});
		LeaderboardViews.Add(new IconModel2
		{
			Name = _comparisonSelectionStatus("PcBenchmarkSameGpu"),
			Icon = MaterialIconKind.Chip,
			Scope = GlobalMode.SameGpu
		});
		LeaderboardViews.Add(new IconModel2
		{
			Name = _comparisonSelectionStatus("PcBenchmarkSameCpuGpu"),
			Icon = MaterialIconKind.ChartBoxPlusOutline,
			Scope = GlobalMode.SameCpuAndGpu
		});
		ObservableCollection<IconModel2> leaderboardViews = LeaderboardViews;
		IconModel2 iconModel = new IconModel2();
		iconModel.Name = _comparisonSelectionStatus("PcBenchmarkMyRank");
		iconModel.Icon = MaterialIconKind.AccountHeartOutline;
		iconModel.SetFlag(enabled: true);
		leaderboardViews.Add(iconModel);
		_selectedLeaderboardView = LeaderboardViews[0];
	}

	internal Task GetTask()
	{
		return _task;
	}

	private void SetTask(Task task)
	{
		_task = task;
	}

	private void CleanupResources()
	{
		if (!IsRunActive && GetTask().IsCompleted)
		{
			_cts?.Dispose();
			_cts = new CancellationTokenSource();
			SetTask(ApplyCancellationTokenAsync(_cts.Token));
		}
	}

	private void CancelOperation()
	{
		_cts?.Cancel();
	}

	private string GetText()
	{
		return "unified|" + _length + "|" + _communityFormVisible?.Revision;
	}

	private bool Validate2()
	{
		return true;
	}

	private bool Validate3()
	{
		if (Validate2() && !IsCustomProfile)
		{
			return _pcBenchmarkService.CreateBenchmarkPolicyDocument().Profiles.Single(IsValidBenchmarkMeasurementProfile).Enabled;
		}
		return true;
	}

	private string GetText2()
	{
		if (Validate2())
		{
			Int64Handler3 int64Handler = _pcBenchmarkService.GetInt64Handler3();
			if (int64Handler != null)
			{
				if (Validate3())
				{
					return string.Format(_comparisonSelectionStatus(_pcBenchmarkService.GetFlag() ? "PcBenchmarkPolicyCachedFormat" : "PcBenchmarkPolicyVersionFormat"), int64Handler.GetNumber());
				}
				return _comparisonSelectionStatus("PcBenchmarkPolicyProfileDisabled");
			}
			return _comparisonSelectionStatus("PcBenchmarkPolicyBuiltIn");
		}
		return string.Empty;
	}

	private async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (IsRunActive || !(_pcBenchmark3 is PcBenchmarkService9))
		{
			return;
		}
		Task task = CleanupResourcesAsyncBoolean(enabled: false, cancellationToken);
		try
		{
			try
			{
				Int64Handler3 int64Handler = await _pcBenchmarkService.RunSynchronizedAsync(cancellationToken);
				cancellationToken.ThrowIfCancellationRequested();
				if (IsRunActive)
				{
					goto end_IL_00da;
				}
				if (int64Handler?.GetNumber() != _length && int64Handler != null)
				{
					_length = int64Handler.GetNumber();
					_pcBenchmarkService7.ResetState();
				}
				RunActionString(new string[3] { "ProfileStatus", "EstimatedDuration", "CanStart" });
				Start();
				goto end_IL_0075;
				end_IL_00da:;
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				goto end_IL_0075;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Optional online refresh failed; local benchmark remains available.", exception);
				goto end_IL_0075;
			}
			end_IL_0075:;
		}
		finally
		{
			await task;
		}
	}

	private TransitionModel ResolveTransitionModel(TransitionModel transitionModel)
	{
		if (Validate2() && !IsCustomProfile)
		{
			int[] durationsMs = _pcBenchmarkService.CreateBenchmarkPolicyDocument().Profiles.Single(IsValidBenchmarkMeasurementProfile2).DurationsMs;
			return new TransitionModel
			{
				Transition = durationsMs[0],
				Warmup = durationsMs[1],
				Cpu = durationsMs[2],
				Gpu = durationsMs[3],
				Combined = durationsMs[4],
				Calibration = durationsMs[5],
				LatencyWarmup = durationsMs[6],
				LatencyBaseline = durationsMs[7],
				LatencyLoaded = durationsMs[8]
			};
		}
		return transitionModel;
	}

	internal bool Validate4()
	{
		return !string.IsNullOrWhiteSpace(_name);
	}

	private bool Validate5()
	{
		try
		{
			GetKindModel5().RunAction();
			return SelectedProfile != null;
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	private KindModel5 GetKindModel5()
	{
		KindModel5 kindModel = new KindModel5();
		kindModel.Kind = SelectedProfile?.Kind ?? PcBenchmarkExecutionProfileKind.Candidate;
		kindModel.SetText2(IsCustomProfile ? CustomOnly : "all");
		kindModel.SetTransitionModel(IsCustomProfile ? CustomDurations.GetTransitionModel() : new TransitionModel());
		return kindModel;
	}

	private void SetSelectedProfile()
	{
		Profiles.Clear();
		AddEntry("PcBenchmarkProfileCandidateName", "PcBenchmarkProfileCandidateDescription", PcBenchmarkExecutionProfileKind.Candidate, MaterialIconKind.TrophyOutline);
		AddEntry("PcBenchmarkProfileQuickName", "PcBenchmarkProfileQuickDescription", PcBenchmarkExecutionProfileKind.Quick, MaterialIconKind.LightningBoltOutline);
		AddEntry("PcBenchmarkProfileExtendedName", "PcBenchmarkProfileExtendedDescription", PcBenchmarkExecutionProfileKind.Extended, MaterialIconKind.TimerSandFull);
		AddEntry("PcBenchmarkProfileCustomName", "PcBenchmarkProfileCustomDescription", PcBenchmarkExecutionProfileKind.Custom, MaterialIconKind.TuneVariant);
		SelectedProfile = Profiles[0];
	}

	private void AddEntry(string value, string text, PcBenchmarkExecutionProfileKind input2, MaterialIconKind materialIconKind)
	{
		DescriptionModel3 item = new DescriptionModel3
		{
			Name = _comparisonSelectionStatus(value),
			Description = _comparisonSelectionStatus(text),
			Kind = input2,
			Icon = materialIconKind
		};
		Profiles.Add(item);
	}

	private void RunAction2()
	{
		RunActionString(new string[4] { "IsCustomProfile", "ProfileStatus", "EstimatedDuration", "CanStart" });
		Start();
	}

	internal void RunAction3()
	{
		if (SelectedTest != null)
		{
			string text = SelectedTest.Name?.Trim();
			SelectedTest.Name = (string.IsNullOrWhiteSpace(text) ? _comparisonSelectionStatus("PcBenchmarkNewTest") : text);
			if (SelectedTest.IsCompleted)
			{
				_cache[SelectedTest.GetDateModel().GetCapturePolicyRevisionModel().RunId] = SelectedTest.Name;
			}
		}
	}

	private void RunActionString(string value, double amount, int count2, Func<TransitionModel, int> selector, Action<TransitionModel, int> callback)
	{
		int val = ((double.IsNaN(amount) || double.IsInfinity(amount)) ? count2 : ((int)Math.Round(amount * 1000.0, MidpointRounding.AwayFromZero)));
		val = Math.Max(count2, Math.Min(180000, val));
		if (selector(CustomDurations) != val)
		{
			callback(CustomDurations, val);
			OnPropertyChanged(value);
			RunActionString(new string[2] { "EstimatedDuration", "CanStart" });
			RunAction5();
			Start();
		}
	}

	private static double CalculateValue(int value)
	{
		return (double)value / 1000.0;
	}

	private void RunAction4()
	{
		string pcBenchmarkCustomOnly = AppSettings.Stored.GetPcBenchmarkCustomOnly();
		bool flag;
		switch (pcBenchmarkCustomOnly)
		{
		default:
			flag = false;
			break;
		case "cpu":
		case "gpu":
		case "combined":
			flag = true;
			break;
		}
		_customOnly = (flag ? pcBenchmarkCustomOnly : "all");
		_customDurations = new TransitionModel
		{
			Transition = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomTransition(), 100),
			Warmup = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomWarmup(), 1000),
			Cpu = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomCpu(), 1000),
			Gpu = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomGpu(), 1000),
			Combined = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomCombined(), 1000),
			Calibration = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomCalibration(), 1000),
			LatencyWarmup = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomLatencyWarmup(), 500),
			LatencyBaseline = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomLatencyBaseline(), 1000),
			LatencyLoaded = CalculateValueInt32(AppSettings.Stored.GetPcBenchmarkCustomLatencyLoaded(), 1000)
		};
	}

	private void RunAction5()
	{
		AppSettings.Stored.SetPcBenchmarkCustomOnly(CustomOnly);
		AppSettings.Stored.SetPcBenchmarkCustomTransition(CustomDurations.Transition);
		AppSettings.Stored.SetPcBenchmarkCustomWarmup(CustomDurations.Warmup);
		AppSettings.Stored.SetPcBenchmarkCustomCpu(CustomDurations.Cpu);
		AppSettings.Stored.SetPcBenchmarkCustomGpu(CustomDurations.Gpu);
		AppSettings.Stored.SetPcBenchmarkCustomCombined(CustomDurations.Combined);
		AppSettings.Stored.SetPcBenchmarkCustomCalibration(CustomDurations.Calibration);
		AppSettings.Stored.SetPcBenchmarkCustomLatencyWarmup(CustomDurations.LatencyWarmup);
		AppSettings.Stored.SetPcBenchmarkCustomLatencyBaseline(CustomDurations.LatencyBaseline);
		AppSettings.Stored.SetPcBenchmarkCustomLatencyLoaded(CustomDurations.LatencyLoaded);
	}

	private static int CalculateValueInt32(int value, int count)
	{
		return Math.Max(count, Math.Min(180000, value));
	}

	private int CalculateValue2()
	{
		HashSet<string> hashSet = new HashSet<string>(Tests.Where((SecondaryTextModel secondaryTextM166) => !secondaryTextM166.IsCompleted).Select((SecondaryTextModel secondaryTextM167) => secondaryTextM167.Name), StringComparer.OrdinalIgnoreCase);
		hashSet.UnionWith(_cache.Values);
		int num = 1;
		while (true)
		{
			string item = string.Format(_comparisonSelectionStatus("PcBenchmarkTestNameFormat"), num);
			if (!hashSet.Contains(item))
			{
				break;
			}
			num++;
		}
		return num;
	}

	private bool Validate6()
	{
		if (State == (State18)7 && LeaderboardAvailable && !IsBusy && !IsRunActive && !IsMyRankVisible)
		{
			return !IsLeaderboardLoading;
		}
		return false;
	}

	private CancellationToken CancelOperationTimeSpan(TimeSpan? timeout)
	{
		CancelOperation3();
		_cts3 = new CancellationTokenSource();
		if (timeout.HasValue)
		{
			_cts3.CancelAfter(timeout.Value);
		}
		return _cts3.Token;
	}

	private static string FormatText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return " " + value;
		}
		return string.Empty;
	}

	private string GetText3()
	{
		if (CurrentResult == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>
		{
			_comparisonSelectionStatus("PcBenchmarkResult") + ": " + CurrentResult.ScoreValue,
			_comparisonSelectionStatus("PcBenchmarkOptimizationIndex") + ": " + OptimizationIndexValue,
			_comparisonSelectionStatus("PcBenchmarkProfile") + ": " + CurrentResult.Type,
			_comparisonSelectionStatus("PcBenchmarkPublishAlias") + ": " + (string.IsNullOrWhiteSpace(AZHelper.NormalizeText(PublicAlias)) ? _comparisonSelectionStatus("PcBenchmarkPublishAnonymously") : AZHelper.NormalizeText(PublicAlias)),
			_comparisonSelectionStatus("PcBenchmarkPublishProBadge") + ": " + (LicenseStateStore.IsProActive() ? _comparisonSelectionStatus("PcBenchmarkIncluded") : _comparisonSelectionStatus("PcBenchmarkNotIncluded"))
		};
		if (ShareSystemProfile)
		{
			foreach (TitleModel14 detailedProfileSection in CurrentResult.DetailedProfileSections)
			{
				list.Add(detailedProfileSection.Title + ": " + string.Join("; ", detailedProfileSection.GetReadOnlyList()));
			}
		}
		return string.Join(Environment.NewLine, list);
	}

	private void RunAction6()
	{
		RunActionString(new string[2] { "OptimizationIndexValue", "SubmissionDetails" });
	}

	private IDisposable GetDisposable()
	{
		if (++_isBusy == 1)
		{
			RunActionString(new string[6] { "IsBusy", "IsBusyOverlayVisible", "CanStart", "CanCompare", "CanSubmit", "CanRequestRawTicket" });
			Start();
		}
		return new DisposableScope(this);
	}

	private static void Start()
	{
		Application.Current?.Dispatcher?.BeginInvoke(new Action(CommandManager.InvalidateRequerySuggested));
	}

	private void SerializeJson(MessageModel2 messageModel2)
	{
		EngineMissingMode engineMissingMode = messageModel2?.GetEngineMissingMode() ?? EngineMissingMode.UnknownEngineFailure;
		ErrorTitle = FormatTextEngineMissingMode(engineMissingMode);
		ErrorMessage = FormatText2(engineMissingMode);
		if (messageModel2?.GetAdapterIndexDto2() != null)
		{
			ErrorMessage = ErrorMessage + Environment.NewLine + Environment.NewLine + FormatTextAdapterIndexDto2(messageModel2.GetAdapterIndexDto2());
		}
		TechnicalDetails = string.Join(Environment.NewLine, new string[9]
		{
			"Category: " + engineMissingMode,
			"Exit code: " + messageModel2?.GetNumber(),
			"Engine code: " + messageModel2?.GetText(),
			"Message: " + messageModel2?.Message,
			"Details: " + messageModel2?.Details,
			"Phase: " + messageModel2?.GetText2(),
			"Win32: " + messageModel2?.GetNumber2(),
			"HRESULT: " + messageModel2?.GetText3(),
			"Capabilities: " + ((messageModel2?.GetAdapterIndexDto2() == null) ? null : JsonConvert.SerializeObject2(messageModel2.GetAdapterIndexDto2()))
		}.Where((string value168) => !value168.EndsWith(": ", StringComparison.Ordinal)));
		State = (State18)9;
	}

	private void ApplyException(Exception exception)
	{
		AppLogger.WarnString("[PCBenchmark] UI operation failed.", exception);
		ErrorTitle = _comparisonSelectionStatus("PcBenchmarkErrorTitle");
		ErrorMessage = ((exception is InvalidDataException) ? _comparisonSelectionStatus("PcBenchmarkErrorCorruptResult") : _comparisonSelectionStatus("PcBenchmarkErrorUnexpected"));
		TechnicalDetails = exception.ToString();
		State = (State18)9;
	}

	private string FormatTextEngineMissingMode(EngineMissingMode engineMissingMode)
	{
		return engineMissingMode switch
		{
			EngineMissingMode.EngineMissing => _comparisonSelectionStatus("PcBenchmarkErrorEngineMissingTitle"),
			EngineMissingMode.UnsupportedGpu => _comparisonSelectionStatus("PcBenchmarkErrorUnsupportedGpuTitle"),
			EngineMissingMode.UnsupportedWindows => _comparisonSelectionStatus("PcBenchmarkErrorUnsupportedWindowsTitle"),
			EngineMissingMode.Canceled => _comparisonSelectionStatus("PcBenchmarkCanceledTitle"),
			EngineMissingMode.CorruptResult => _comparisonSelectionStatus("PcBenchmarkErrorCorruptTitle"),
			EngineMissingMode.ProtocolMismatch => _comparisonSelectionStatus("PcBenchmarkErrorProtocolTitle"),
			_ => _comparisonSelectionStatus("PcBenchmarkErrorTitle"),
		};
	}

	private string FormatText2(EngineMissingMode engineMissingMode)
	{
		return engineMissingMode switch
		{
			EngineMissingMode.EngineMissing => _comparisonSelectionStatus("PcBenchmarkErrorEngineMissing"),
			EngineMissingMode.UnsupportedGpu => _comparisonSelectionStatus("PcBenchmarkErrorUnsupportedGpu"),
			EngineMissingMode.UnsupportedWindows => _comparisonSelectionStatus("PcBenchmarkErrorUnsupportedWindows"),
			EngineMissingMode.InvalidEnvironment => _comparisonSelectionStatus("PcBenchmarkErrorInvalidEnvironment"),
			EngineMissingMode.SelfCheckFailed => _comparisonSelectionStatus("PcBenchmarkErrorSelfCheck"),
			EngineMissingMode.Canceled => _comparisonSelectionStatus("PcBenchmarkCanceledMessage"),
			EngineMissingMode.CorruptResult => _comparisonSelectionStatus("PcBenchmarkErrorCorruptResult"),
			EngineMissingMode.ProtocolMismatch => _comparisonSelectionStatus("PcBenchmarkErrorProtocol"),
			_ => _comparisonSelectionStatus("PcBenchmarkErrorUnexpected"),
		};
	}

	private string FormatTextAdapterIndexDto2(AdapterIndexDto2 adapterIndexDto2)
	{
		List<string> list = new List<string>(adapterIndexDto2.FailureCodes ?? Array.Empty<string>());
		if (list.Count == 0)
		{
			if (!adapterIndexDto2.D3d12)
			{
				list.Add("d3d12_unavailable");
			}
			if (!adapterIndexDto2.HardwareAdapter)
			{
				list.Add("software_adapter");
			}
			if (adapterIndexDto2.D3d12 && !adapterIndexDto2.TimestampQueries)
			{
				list.Add("timestamp_queries_unavailable");
			}
			if (adapterIndexDto2.DisplayAvailable == false)
			{
				list.Add("no_display");
			}
			if (!adapterIndexDto2.DisplayAvailable.HasValue && !adapterIndexDto2.AttachedOutput)
			{
				list.Add("legacy_attached_output_required");
			}
			if (adapterIndexDto2.DebuggerAttached.GetValueOrDefault())
			{
				list.Add("debugger_attached");
			}
			if (adapterIndexDto2.RemoteSession.GetValueOrDefault())
			{
				list.Add("remote_session");
			}
			if (!adapterIndexDto2.GpuValidationInfrastructure)
			{
				list.Add("gpu_validation_unavailable");
			}
			if (!adapterIndexDto2.PresentDataEmbedded)
			{
				list.Add("present_data_unavailable");
			}
		}
		if (list.Count == 0)
		{
			list.Add("unknown_requirement");
		}
		List<string> list2 = new List<string>();
		if (!string.IsNullOrWhiteSpace(adapterIndexDto2.AdapterName))
		{
			list2.Add(string.Format(_comparisonSelectionStatus("PcBenchmarkPreflightAdapter"), adapterIndexDto2.AdapterName));
		}
		list2.AddRange(list.Distinct(StringComparer.Ordinal).Select(FormatTextString).Distinct(StringComparer.Ordinal));
		return string.Join(Environment.NewLine, list2);
	}

	private void CopyTechnicalDetails()
	{
		_callback(TechnicalDetails);
	}

	private void SetComparison()
	{
		foreach (SecondaryTextModel secondaryTextModel in Tests)
		{
			secondaryTextModel.IsSelectedForComparison = ComparisonSelection.Any((KeyModel9 keyModel964) => keyModel964.GetCapturePolicyRevisionModel() != null && string.Equals(keyModel964.GetCapturePolicyRevisionModel().RunId, secondaryTextModel.GetDateModel()?.GetCapturePolicyRevisionModel().RunId, StringComparison.OrdinalIgnoreCase));
		}
		Comparison = null;
		RunActionString(new string[3] { "ComparisonCount", "ComparisonButtonText", "ComparisonSelectionStatus" });
		Start();
	}

	private void AddEntryKeyModel9(KeyModel9 keyModel9)
	{
		if (!ComparisonSelection.Any((KeyModel9 keyModel978) => keyModel978.Key == keyModel9.Key))
		{
			if (ComparisonSelection.Count == 3)
			{
				ComparisonSelection.RemoveAt(0);
			}
			ComparisonSelection.Add(keyModel9);
			SetComparison();
		}
	}

	private bool IsValidBadgesModel(BadgesModel badgesModel)
	{
		if (badgesModel != null && !badgesModel.ProfileLoading && !IsBusy && !IsRunActive)
		{
			return LicenseStateStore.IsProActive();
		}
		return false;
	}

	internal async Task AddLeaderboardComparisonAsync(BadgesModel badgesModel)
	{
		if (!IsValidBadgesModel(badgesModel))
		{
			return;
		}
		string text = "online:" + (badgesModel.GetCpuScoreDto().Name6 ?? badgesModel.GetCpuScoreDto().SubmissionId);
		if (text == "online:" || ComparisonSelection.Any((KeyModel9 keyModel9267) => keyModel9267.Key == text))
		{
			return;
		}
		using (GetDisposable())
		{
			try
			{
				await ApplyBadgesModelAsync(badgesModel);
				AddEntryKeyModel9(new KeyModel9(text, badgesModel.Alias, null, badgesModel.GetSummaryModel()));
			}
			catch (Exception exception)
			{
				ApplyException(exception);
			}
		}
	}

	internal async Task RemoveComparisonAsync(KeyModel9 keyModel9)
	{
		if (keyModel9 != null && !IsBusy && !IsRunActive)
		{
			ComparisonSelection.Remove(keyModel9);
			SetComparison();
			await AddEntryAsync();
		}
	}

	private async Task AddEntryAsync()
	{
		if (ComparisonSelection.Count >= 2)
		{
			using (GetDisposable())
			{
				try
				{
					List<SummaryModel> list = new List<SummaryModel>();
					foreach (KeyModel9 item in ComparisonSelection)
					{
						List<SummaryModel> list2 = list;
						SummaryModel summaryModel = item.GetSummaryModel();
						if (summaryModel == null)
						{
							summaryModel = await _stateModel12.ResolveSummaryModelAsync(item.GetCapturePolicyRevisionModel(), CancellationToken.None);
						}
						list2.Add(summaryModel);
					}
					BeforeModel beforeModel = new BeforeModel(list[0], list[1], _stateModel12.ResolveMetricsModel(list[0], list[1]), _comparisonSelectionStatus)
					{
						FirstName = ComparisonSelection[0].Name,
						SecondName = ComparisonSelection[1].Name
					};
					if (list.Count == 3)
					{
						beforeModel.ApplySummaryModel(list[2], _stateModel12.ResolveMetricsModel(list[0], list[2]));
						beforeModel.ThirdName = ComparisonSelection[2].Name;
					}
					Comparison = beforeModel;
					State = (State18)8;
					return;
				}
				catch (Exception exception)
				{
					ApplyException(exception);
					return;
				}
			}
		}
		Comparison = null;
		State = (State18)6;
	}

	internal void NewTest()
	{
		if (!IsRunActive && !IsBusy)
		{
			SecondaryTextModel secondaryTextModel = new SecondaryTextModel(string.Format(_comparisonSelectionStatus("PcBenchmarkTestNameFormat"), CalculateValue2()), _comparisonSelectionStatus("PcBenchmarkTestReady"));
			Tests.Insert(0, secondaryTextModel);
			SelectedTest = secondaryTextModel;
			SetState();
		}
	}

	internal void ShowHistory()
	{
		if (!IsRunActive && !IsBusy)
		{
			CancelOperation3();
			State = ((Comparison == null || ComparisonCount < 2) ? ((State18)6) : ((State18)8));
			if (Comparison == null && ComparisonCount >= 2)
			{
				AddEntryAsync();
			}
		}
	}

	internal async Task ShowReadyAsync()
	{
		if (!IsRunActive && !IsBusy)
		{
			CancelOperation3();
			SecondaryTextModel secondaryTextModel = SelectedTest ?? Tests.FirstOrDefault();
			if (secondaryTextModel == null)
			{
				NewTest();
			}
			else
			{
				await OpenTestAsync(secondaryTextModel);
			}
		}
	}

	internal async Task OpenHistoryResultAsync(DateModel dateModel)
	{
		if (dateModel == null || IsBusy || IsRunActive)
		{
			return;
		}
		AppLogger.InfoInternal("[PCBenchmark] History result open started; run_id=" + dateModel.GetCapturePolicyRevisionModel().RunId + ".");
		if (CurrentResult != null && _isSubmissionQualityReady != null && string.Equals(CurrentResult.RunId, dateModel.GetCapturePolicyRevisionModel().RunId, StringComparison.OrdinalIgnoreCase) && string.Equals(_isSubmissionQualityReady.RunId, dateModel.GetCapturePolicyRevisionModel().RunId, StringComparison.OrdinalIgnoreCase))
		{
			ApplyCapturePolicyRevisionModel(dateModel.GetCapturePolicyRevisionModel());
			State = (State18)5;
			Start();
			return;
		}
		try
		{
			DateTimeOffset utcNow = DateTimeOffset.UtcNow;
			using (GetDisposable())
			{
				State = (State18)0;
				CurrentResult = new BaselineLatencyPathModel(await _stateModel12.ResolveSummaryModelAsync(dateModel.GetCapturePolicyRevisionModel(), CancellationToken.None), _comparisonSelectionStatus);
				ApplyCapturePolicyRevisionModel(dateModel.GetCapturePolicyRevisionModel());
				TechnicalDetails = CurrentResult.TechnicalIdentity;
				State = (State18)5;
			}
			AppLogger.InfoInternal("[PCBenchmark] History result loaded; run_id=" + dateModel.GetCapturePolicyRevisionModel().RunId + "; elapsed_ms=" + (DateTimeOffset.UtcNow - utcNow).TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture) + ".");
			CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
			await ResetStateAsync2();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] History result open failed; run_id=" + dateModel.GetCapturePolicyRevisionModel().RunId + ".", exception);
			ApplyException(exception);
		}
		finally
		{
			Start();
		}
	}

	private async Task OpenTestAsync(SecondaryTextModel secondaryTextModel)
	{
		if (secondaryTextModel != null)
		{
			SelectedTest = secondaryTextModel;
			if (secondaryTextModel.IsCompleted)
			{
				await OpenHistoryResultAsync(secondaryTextModel.GetDateModel());
			}
			else
			{
				SetState();
			}
		}
	}

	private async Task DeleteTestAsync(SecondaryTextModel secondaryTextModel)
	{
		if (secondaryTextModel == null || !IsTestListInteractionEnabled)
		{
			return;
		}
		bool isComparisonSectionSelected = IsComparisonSectionSelected;
		if (!secondaryTextModel.IsCompleted)
		{
			Tests.Remove(secondaryTextModel);
		}
		else
		{
			await DeleteRunAsync(secondaryTextModel.GetDateModel());
		}
		if (Tests.Count == 0)
		{
			NewTest();
			return;
		}
		if (SelectedTest == secondaryTextModel)
		{
			SelectedTest = Tests[0];
		}
		if (isComparisonSectionSelected)
		{
			ShowHistory();
		}
		else
		{
			await ShowReadyAsync();
		}
	}

	internal async Task ToggleComparisonAsync(SecondaryTextModel secondaryTextModel)
	{
		if (secondaryTextModel != null && secondaryTextModel.IsCompleted && IsTestListInteractionEnabled)
		{
			string text = "local:" + secondaryTextModel.GetDateModel().GetCapturePolicyRevisionModel().RunId;
			KeyModel9 keyModel961 = ComparisonSelection.FirstOrDefault((KeyModel9 keyModel960) => keyModel960.Key == text);
			if (keyModel961 != null)
			{
				ComparisonSelection.Remove(keyModel961);
				SetComparison();
			}
			else
			{
				AddEntryKeyModel9(new KeyModel9(text, secondaryTextModel.Name, secondaryTextModel.GetDateModel().GetCapturePolicyRevisionModel(), null));
			}
			await AddEntryAsync();
		}
	}

	private async Task<bool> MatchesAsync(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text) && !string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
		{
			SecondaryTextModel secondaryTextModel = Tests.FirstOrDefault((SecondaryTextModel secondaryTextM100) => string.Equals(secondaryTextM100.GetDateModel()?.GetCapturePolicyRevisionModel().RunId, value, StringComparison.OrdinalIgnoreCase));
			SecondaryTextModel secondaryTextModel2 = Tests.FirstOrDefault((SecondaryTextModel secondaryTextM101) => string.Equals(secondaryTextM101.GetDateModel()?.GetCapturePolicyRevisionModel().RunId, text, StringComparison.OrdinalIgnoreCase));
			if (secondaryTextModel != null && secondaryTextModel2 != null)
			{
				foreach (SecondaryTextModel test in Tests)
				{
					test.IsSelectedForComparison = test == secondaryTextModel || test == secondaryTextModel2;
				}
				SelectedBefore = secondaryTextModel.GetDateModel();
				SelectedAfter = secondaryTextModel2.GetDateModel();
				ComparisonSelection.Clear();
				AddEntryKeyModel9(new KeyModel9("local:" + value, secondaryTextModel.Name, secondaryTextModel.GetDateModel().GetCapturePolicyRevisionModel(), null));
				AddEntryKeyModel9(new KeyModel9("local:" + text, secondaryTextModel2.Name, secondaryTextModel2.GetDateModel().GetCapturePolicyRevisionModel(), null));
				RunActionString(new string[1] { "ComparisonSelectionStatus" });
				await CompareAsync();
				return State == (State18)8 && Comparison != null;
			}
			return false;
		}
		return false;
	}

	internal async Task CompareAsync()
	{
		if (ComparisonSelection.Count >= 2 && !IsBusy && !IsRunActive)
		{
			await AddEntryAsync();
		}
		else
		{
			if (!CanCompare)
			{
				return;
			}
			using (GetDisposable())
			{
				try
				{
					SummaryModel summaryModel = await _stateModel12.ResolveSummaryModelAsync(SelectedBefore.GetCapturePolicyRevisionModel(), CancellationToken.None);
					SummaryModel summaryModel2 = await _stateModel12.ResolveSummaryModelAsync(SelectedAfter.GetCapturePolicyRevisionModel(), CancellationToken.None);
					MetricsModel metricsModel = _stateModel12.ResolveMetricsModel(summaryModel, summaryModel2);
					Comparison = new BeforeModel(summaryModel, summaryModel2, metricsModel, _comparisonSelectionStatus);
					State = (State18)8;
				}
				catch (Exception exception)
				{
					ApplyException(exception);
				}
				finally
				{
					Start();
				}
			}
		}
	}

	internal async Task DeleteRunAsync(DateModel dateModel)
	{
		if (dateModel == null || IsBusy || IsRunActive || !_factory((BoosterXOptionKind10)1, dateModel.GetCapturePolicyRevisionModel()))
		{
			return;
		}
		using (GetDisposable())
		{
			try
			{
				await _stateModel12.ApplyCapturePolicyRevisionModelAsync(dateModel.GetCapturePolicyRevisionModel(), CancellationToken.None);
				if (string.Equals(_isSubmissionQualityReady?.RunId, dateModel.GetCapturePolicyRevisionModel().RunId, StringComparison.OrdinalIgnoreCase))
				{
					ApplyCapturePolicyRevisionModel(null);
				}
				ResetState(await Task.Run((Func<IReadOnlyList<CapturePolicyRevisionModel>>)_stateModel12.GetCapturePolicyRevisionModel));
				State = (State18)6;
			}
			catch (Exception exception)
			{
				ApplyException(exception);
			}
			finally
			{
				Start();
			}
		}
	}

	internal async Task RebuildHistoryAsync()
	{
		if (IsBusy || IsRunActive)
		{
			return;
		}
		using (GetDisposable())
		{
			try
			{
				ResetState(await _stateModel12.ResolveReadOnlyListAsync(CancellationToken.None));
				State = (State18)6;
			}
			catch (Exception exception)
			{
				ApplyException(exception);
			}
			finally
			{
				Start();
			}
		}
	}

	private void ResetState(IEnumerable<CapturePolicyRevisionModel> items)
	{
		RunAction3();
		SecondaryTextModel[] array = Tests.Where((SecondaryTextModel secondaryTextM169) => !secondaryTextM169.IsCompleted).ToArray();
		string text = SelectedTest?.GetDateModel()?.GetCapturePolicyRevisionModel().RunId;
		SecondaryTextModel selectedTest = SelectedTest;
		SecondaryTextModel secondaryTextModel = ((selectedTest != null && !selectedTest.IsCompleted) ? SelectedTest : null);
		HashSet<string> hashSet = new HashSet<string>(Tests.Where((SecondaryTextModel secondaryTextM170) => secondaryTextM170.IsSelectedForComparison).Select((SecondaryTextModel secondaryTextM171) => secondaryTextM171.GetDateModel().GetCapturePolicyRevisionModel().RunId), StringComparer.OrdinalIgnoreCase);
		History.Clear();
		CapturePolicyRevisionModel[] array2 = (items ?? Array.Empty<CapturePolicyRevisionModel>()).OrderBy((CapturePolicyRevisionModel capturePolicyR172) => capturePolicyR172.TimestampUtc).ToArray();
		HashSet<string> _set = new HashSet<string>(array2.Select((CapturePolicyRevisionModel capturePolicyR173) => capturePolicyR173.RunId), StringComparer.OrdinalIgnoreCase);
		string[] array3 = _cache.Keys.Where((string value131) => !_set.Contains(value131)).ToArray();
		foreach (string key in array3)
		{
			_cache.Remove(key);
		}
		CapturePolicyRevisionModel[] array4 = array2;
		foreach (CapturePolicyRevisionModel capturePolicyRevisionModel in array4)
		{
			if (!_cache.ContainsKey(capturePolicyRevisionModel.RunId))
			{
				_cache[capturePolicyRevisionModel.RunId] = string.Format(_comparisonSelectionStatus("PcBenchmarkTestNameFormat"), CalculateValue2());
			}
		}
		foreach (CapturePolicyRevisionModel item4 in array2.Reverse())
		{
			History.Add(new DateModel(item4, _comparisonSelectionStatus));
		}
		Tests.Clear();
		SecondaryTextModel[] array5 = array;
		foreach (SecondaryTextModel item in array5)
		{
			Tests.Add(item);
		}
		foreach (DateModel item5 in History)
		{
			SecondaryTextModel item2 = new SecondaryTextModel(_cache[item5.GetCapturePolicyRevisionModel().RunId], item5.GetText9(), item5)
			{
				IsSelectedForComparison = hashSet.Contains(item5.GetCapturePolicyRevisionModel().RunId)
			};
			Tests.Add(item2);
		}
		SelectedTest = secondaryTextModel ?? Tests.FirstOrDefault((SecondaryTextModel secondaryTextM132) => string.Equals(secondaryTextM132.GetDateModel()?.GetCapturePolicyRevisionModel().RunId, text, StringComparison.OrdinalIgnoreCase)) ?? Tests.FirstOrDefault();
		SecondaryTextModel[] source = Tests.Where((SecondaryTextModel secondaryTextM174) => secondaryTextM174.IsSelectedForComparison).OrderBy((SecondaryTextModel secondaryTextM175) => secondaryTextM175.GetDateModel().GetCapturePolicyRevisionModel().TimestampUtc).ToArray();
		SecondaryTextModel secondaryTextModel2 = source.ElementAtOrDefault(0);
		object obj;
		if (secondaryTextModel2 != null)
		{
			obj = secondaryTextModel2.GetDateModel();
			if (obj != null)
			{
				goto IL_03c8;
			}
		}
		obj = ((History.Count > 1) ? History[1] : null);
		goto IL_03c8;
		IL_0403:
		object obj2;
		SelectedAfter = (DateModel)obj2;
		RunActionString(new string[4] { "HasHistory", "IsHistoryEmpty", "CanCompare", "ComparisonSelectionStatus" });
		SetHardwareSummary();
		KeyModel9[] array6 = ComparisonSelection.Where((KeyModel9 keyModel9133) => keyModel9133.GetCapturePolicyRevisionModel() != null && !_set.Contains(keyModel9133.GetCapturePolicyRevisionModel().RunId)).ToArray();
		foreach (KeyModel9 item3 in array6)
		{
			ComparisonSelection.Remove(item3);
		}
		SetComparison();
		return;
		IL_03c8:
		SelectedBefore = (DateModel)obj;
		SecondaryTextModel secondaryTextModel3 = source.ElementAtOrDefault(1);
		if (secondaryTextModel3 != null)
		{
			obj2 = secondaryTextModel3.GetDateModel();
			if (obj2 != null)
			{
				goto IL_0403;
			}
		}
		obj2 = ((History.Count > 0) ? History[0] : null);
		goto IL_0403;
	}

	private void ApplyCapturePolicyRevisionModel(CapturePolicyRevisionModel capturePolicyRevisionModel)
	{
		_isSubmissionQualityReady = capturePolicyRevisionModel;
		RawUploadConsent = false;
		try
		{
			_isSubmissionUploaded = (string.IsNullOrWhiteSpace(capturePolicyRevisionModel?.RunId) ? null : _stateModel15.ResolveRunIdDto(capturePolicyRevisionModel.RunId));
			string submissionStatus = ((_isSubmissionUploaded != null) ? (_isSubmissionUploaded.Status switch
			{
				NotSubmittedMode.Submitted => _comparisonSelectionStatus("PcBenchmarkUploaded"),
				NotSubmittedMode.Rejected => _comparisonSelectionStatus("PcBenchmarkSubmissionRejected"),
				NotSubmittedMode.NeedsVerification => _comparisonSelectionStatus("PcBenchmarkSubmissionRawRequested"),
				NotSubmittedMode.Failed => _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable"),
				_ => _comparisonSelectionStatus("PcBenchmarkNotSubmitted"),
			}) : _comparisonSelectionStatus("PcBenchmarkNotSubmitted"));
			SubmissionStatus = submissionStatus;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Submission metadata could not be loaded.", exception);
			_isSubmissionUploaded = null;
			SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkSubmissionMetadataUnavailable");
		}
		RunAction10();
	}

	internal async Task UpdateAsync3()
	{
		if (_isEnabled)
		{
			CleanupResources();
			return;
		}
		_isEnabled = true;
		State = (State18)0;
		try
		{
			await Task.Run((Func<Int64Handler3>)_pcBenchmarkService.GetInt64Handler32);
			IReadOnlyList<CapturePolicyRevisionModel> items;
			try
			{
				items = await Task.Run((Func<IReadOnlyList<CapturePolicyRevisionModel>>)_stateModel12.GetCapturePolicyRevisionModel);
			}
			catch (InvalidDataException exception)
			{
				AppLogger.WarnString("[PCBenchmark] History index is corrupt; rebuilding for UI.", exception);
				items = await _stateModel12.ResolveReadOnlyListAsync(CancellationToken.None);
			}
			ResetState(items);
			ApplyReasonModel18(await Task.Run((Func<ReasonModel18>)_stateModel12.GetReasonModel18));
			if (!string.IsNullOrWhiteSpace(_name))
			{
				State = (State18)1;
			}
			else if (Tests.Count == 0)
			{
				NewTest();
			}
			else if (!(SelectedTest?.IsCompleted ?? false))
			{
				State = (State18)1;
			}
			else
			{
				await OpenHistoryResultAsync(SelectedTest.GetDateModel());
			}
			if (!string.IsNullOrWhiteSpace(_name))
			{
				await RemoveEntryAsync();
			}
		}
		catch (Exception exception2)
		{
			ApplyException(exception2);
		}
		finally
		{
			Start();
			CleanupResources();
		}
	}

	private async Task RemoveEntryAsync()
	{
		DescriptionModel3 descriptionModel = Profiles.FirstOrDefault((DescriptionModel3 descriptionMod176) => descriptionMod176.Kind == PcBenchmarkExecutionProfileKind.Quick);
		if (descriptionModel != null && _canStart)
		{
			SelectedProfile = descriptionModel;
			SecondaryTextModel[] array = Tests.Where((SecondaryTextModel secondaryTextM177) => !secondaryTextM177.IsCompleted).ToArray();
			foreach (SecondaryTextModel item in array)
			{
				Tests.Remove(item);
			}
			NewTest();
			await UpdateAsync4();
			string text = CurrentResult?.RunId;
			if (State == (State18)5 && !string.IsNullOrWhiteSpace(text) && await MatchesAsync(_name, text))
			{
				StartedOptimizationModel.RunActionString(text);
			}
		}
	}

	internal async Task UpdateAsync4()
	{
		if (CanStart && _factory((BoosterXOptionKind10)0, null))
		{
			await CleanupResourcesAsync(GetKindModel5());
		}
	}

	internal async Task RestartAsync()
	{
		if (!CanRestart)
		{
			return;
		}
		KindModel5 kindModel5;
		try
		{
			kindModel5 = GetKindModel52();
			kindModel5.RunAction();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Saved profile could not be restored; resetting to the default profile.", exception);
			kindModel5 = new KindModel5();
		}
		try
		{
			using (GetDisposable())
			{
				RunAction3();
				SecondaryTextModel selectedTest = SelectedTest;
				SecondaryTextModel secondaryTextModel = new SecondaryTextModel(selectedTest.Name, _comparisonSelectionStatus("PcBenchmarkTestReady"));
				CancelOperation3();
				await _stateModel12.ApplyCapturePolicyRevisionModelAsync(selectedTest.GetDateModel().GetCapturePolicyRevisionModel(), CancellationToken.None);
				Tests[Tests.IndexOf(selectedTest)] = secondaryTextModel;
				SelectedTest = secondaryTextModel;
				CurrentResult = null;
				ApplyCapturePolicyRevisionModel(null);
				TechnicalDetails = string.Empty;
				ResetState(await Task.Run((Func<IReadOnlyList<CapturePolicyRevisionModel>>)_stateModel12.GetCapturePolicyRevisionModel));
				SelectedProfile = Profiles.First((DescriptionModel3 descriptionMod202) => descriptionMod202.Kind == kindModel5.Kind);
				if (kindModel5.Kind == PcBenchmarkExecutionProfileKind.Custom)
				{
					CustomOnly = kindModel5.GetText3();
					CustomDurations = kindModel5.GetTransitionModel().GetTransitionModel();
				}
				State = (State18)1;
			}
		}
		catch (Exception exception2)
		{
			ApplyException(exception2);
		}
	}

	private KindModel5 GetKindModel52()
	{
		TransitionModelManager transitionModelManager = CurrentResult.GetSummaryModel().GetTransitionModelManager();
		PcBenchmarkExecutionProfileKind result = PcBenchmarkExecutionProfileKind.Candidate;
		if (!string.IsNullOrWhiteSpace(transitionModelManager?.GetText21()) && (!Enum.TryParse<PcBenchmarkExecutionProfileKind>(transitionModelManager.GetText21(), ignoreCase: true, out result) || !Enum.IsDefined(typeof(PcBenchmarkExecutionProfileKind), result)))
		{
			throw new InvalidDataException("Unknown saved benchmark execution profile.");
		}
		if (result != PcBenchmarkExecutionProfileKind.Custom)
		{
			return new KindModel5
			{
				Kind = result
			};
		}
		if (transitionModelManager.GetTransitionModel() != null && transitionModelManager.GetReadOnlyList() != null && transitionModelManager.GetReadOnlyList().Count != 0)
		{
			string[] array = transitionModelManager.GetReadOnlyList().Select((string value178) => (value178 != null && value178.StartsWith("gpu_", StringComparison.Ordinal)) ? "gpu" : value178).Where(delegate(string value179)
			{
				switch (value179)
				{
				default:
					return false;
				case "cpu":
				case "gpu":
				case "combined":
					return true;
				}
			})
				.Distinct()
				.ToArray();
			if (array.Length == 0)
			{
				throw new InvalidDataException("Saved custom benchmark test selection is missing.");
			}
			KindModel5 kindModel = new KindModel5();
			kindModel.Kind = result;
			kindModel.SetText2((array.Length == 1) ? array[0] : "all");
			kindModel.SetTransitionModel(transitionModelManager.GetTransitionModel().GetTransitionModel());
			return kindModel;
		}
		throw new InvalidDataException("Saved custom benchmark settings are missing.");
	}

	private async Task CleanupResourcesAsync(KindModel5 kindModel5)
	{
		CancelOperation();
		if (SelectedTest == null || SelectedTest.IsCompleted)
		{
			NewTest();
		}
		_secondaryTextModel = SelectedTest;
		_cts2?.Dispose();
		_cts2 = new CancellationTokenSource();
		State = (State18)2;
		OperationStatus = _comparisonSelectionStatus("PcBenchmarkCheckingDescription");
		Task task = (_isRunActive = RemoveEntryAsyncKindModel5(kindModel5, _cts2.Token));
		RunAction7();
		try
		{
			await task;
		}
		finally
		{
			_isRunActive = null;
			_cts2.Dispose();
			_cts2 = null;
			_secondaryTextModel = null;
			RunAction7();
		}
	}

	internal void Cancel()
	{
		if (IsRunActive)
		{
			State = (State18)4;
			_stateModel12.CancelOperation();
			Start();
		}
	}

	internal async Task<bool> ValidateAsync()
	{
		if (!IsRunActive)
		{
			return true;
		}
		if (!_factory((BoosterXOptionKind10)2, null))
		{
			return false;
		}
		return await IsValidTimeSpanAsync(TimeSpan.FromSeconds(18.0));
	}

	internal async Task<bool> IsValidTimeSpanAsync(TimeSpan timeout)
	{
		Task isRunActive = _isRunActive;
		if (isRunActive != null && !isRunActive.IsCompleted)
		{
			Cancel();
			return await Task.WhenAny(isRunActive, Task.Delay(timeout)) == isRunActive;
		}
		return true;
	}

	internal void SetState()
	{
		if (!IsRunActive)
		{
			CancelOperation3();
			State = (State18)1;
		}
	}

	internal async Task RunDiagnosticsAsync()
	{
		if (IsBusy || IsRunActive)
		{
			return;
		}
		using (GetDisposable())
		{
			State = (State18)2;
			try
			{
				ReasonModel18 reasonModel = await _stateModel12.ResolveReasonModel18Async(CancellationToken.None);
				ReasonModel15 reasonModel2 = ((!reasonModel.IsSupported) ? null : (await _stateModel12.ResolveReasonModel15Async(CancellationToken.None)));
				ReasonModel15 reasonModel3 = reasonModel2;
				Diagnostics = TechnicalDetailsModel.Create(reasonModel, reasonModel3, _comparisonSelectionStatus);
				RunActionString(new string[1] { "HasDiagnostics" });
				ApplyReasonModel182(reasonModel);
				State = (State18)1;
			}
			catch (Exception exception)
			{
				ApplyException(exception);
			}
			finally
			{
				Start();
			}
		}
	}

	private async Task RemoveEntryAsyncKindModel5(KindModel5 kindModel5, CancellationToken cancellationToken)
	{
		try
		{
			StateModel12 stateModel = _stateModel12;
			KindModelManager kindModelManager = new KindModelManager();
			kindModelManager.SetKindModel5(kindModel5);
			StateModel2 stateModel2 = await stateModel.ResolveStateModel2Async(kindModelManager, cancellationToken);
			if (stateModel2.State == (State10)6 && stateModel2.GetSummaryModel() != null)
			{
				CurrentResult = new BaselineLatencyPathModel(stateModel2.GetSummaryModel(), _comparisonSelectionStatus);
				TechnicalDetails = CurrentResult.TechnicalIdentity;
				string text = stateModel2.GetSummaryModel().Summary.RunId;
				if (_secondaryTextModel != null)
				{
					_cache[text] = _secondaryTextModel.Name;
					Tests.Remove(_secondaryTextModel);
				}
				ResetState(await Task.Run((Func<IReadOnlyList<CapturePolicyRevisionModel>>)_stateModel12.GetCapturePolicyRevisionModel));
				ApplyCapturePolicyRevisionModel(History.FirstOrDefault((DateModel dateModel230) => string.Equals(dateModel230.GetCapturePolicyRevisionModel().RunId, text, StringComparison.OrdinalIgnoreCase))?.GetCapturePolicyRevisionModel());
				SelectedTest = Tests.FirstOrDefault((SecondaryTextModel secondaryTextM231) => string.Equals(secondaryTextM231.GetDateModel()?.GetCapturePolicyRevisionModel().RunId, text, StringComparison.OrdinalIgnoreCase));
				State = (State18)5;
			}
			else if (stateModel2.State == (State10)8)
			{
				OperationStatus = _comparisonSelectionStatus("PcBenchmarkCanceledMessage");
				State = (State18)1;
			}
			else
			{
				SerializeJson(stateModel2.GetMessageModel2());
			}
		}
		catch (Exception exception)
		{
			ApplyException(exception);
		}
	}

	private void ExecuteStart(State10 state10)
	{
		switch (state10)
		{
		case (State10)1:
			State = (State18)2;
			break;
		case (State10)2:
		case (State10)3:
			State = (State18)3;
			OperationStatus = _comparisonSelectionStatus("PcBenchmarkRunningDescription");
			break;
		case (State10)4:
			State = (State18)4;
			break;
		case (State10)5:
			State = (State18)3;
			OperationStatus = _comparisonSelectionStatus("PcBenchmarkFinalizingDescription");
			break;
		}
		Start();
	}

	private void ApplyReasonModel18(ReasonModel18 reasonModel18)
	{
		_canStart = reasonModel18?.IsSupported ?? false;
		string arg = reasonModel18?.GetExecutablePathModel()?.GetManifestVersionDto()?.Identity?.Engine;
		EngineStatus = (_canStart ? _comparisonSelectionStatus("PcBenchmarkEngineReady") : _comparisonSelectionStatus("PcBenchmarkEngineUnavailable"));
		string text;
		if (!_canStart)
		{
			if (reasonModel18 != null)
			{
				text = reasonModel18.Reason;
				if (text != null)
				{
					goto IL_00b4;
				}
			}
			text = _comparisonSelectionStatus("PcBenchmarkEngineMissingMessage");
		}
		else
		{
			text = string.Format(_comparisonSelectionStatus("PcBenchmarkEngineVersionFormat"), arg);
		}
		goto IL_00b4;
		IL_00b4:
		EngineDetail = text;
		RunActionString(new string[1] { "CanStart" });
	}

	private void ApplyReasonModel182(ReasonModel18 reasonModel18)
	{
		_canStart = reasonModel18?.IsSupported ?? false;
		EngineStatus = (_canStart ? _comparisonSelectionStatus("PcBenchmarkEngineReady") : _comparisonSelectionStatus("PcBenchmarkEngineUnavailable"));
		string text;
		if (!_canStart)
		{
			if (reasonModel18 != null)
			{
				text = reasonModel18.Reason;
				if (text != null)
				{
					goto IL_00a6;
				}
			}
			text = _comparisonSelectionStatus("PcBenchmarkEngineMissingMessage");
		}
		else
		{
			text = string.Format(_comparisonSelectionStatus("PcBenchmarkEngineAdapterFormat"), reasonModel18.Version?.EngineVersion, reasonModel18.GetAdapterIndexDto2()?.AdapterName);
		}
		goto IL_00a6;
		IL_00a6:
		EngineDetail = text;
		if (_canStart && !string.IsNullOrWhiteSpace(reasonModel18.GetAdapterIndexDto2()?.AdapterName))
		{
			HardwareSummary = reasonModel18.GetAdapterIndexDto2().AdapterName;
		}
		RunActionString(new string[1] { "CanStart" });
	}

	private void SetHardwareSummary()
	{
		OperatingSystemModel operatingSystemModel = History.FirstOrDefault()?.GetCapturePolicyRevisionModel().Hardware;
		string text = string.Join(" • ", new string[2]
		{
			operatingSystemModel?.CpuModel,
			operatingSystemModel?.GpuAdapterName
		}.Where((string value180) => !string.IsNullOrWhiteSpace(value180)));
		HardwareSummary = (string.IsNullOrWhiteSpace(text) ? _comparisonSelectionStatus("PcBenchmarkHardwarePending") : text);
	}

	private void RunAction7()
	{
		RunActionString(new string[4] { "IsRunActive", "CanStart", "CanCompare", "CanCancel" });
		Start();
	}

	internal async Task ShowLeaderboardAsync()
	{
		if (!IsRunActive && !IsBusy)
		{
			SetSelectedTest();
			_selectedLeaderboardView = LeaderboardViews[0];
			RunActionString(new string[1] { "SelectedLeaderboardView" });
			State = (State18)7;
			CleanupResources();
			await ResetStateAsync(GlobalMode.Global, 1, flag2: false, flag3: false);
		}
	}

	private void SetSelectedTest()
	{
		SelectedTest = null;
		RunActionString(new string[2] { "ComparisonSelectionStatus", "CanCompare" });
	}

	internal async Task ApplyIconModel2Async(IconModel2 iconModel2)
	{
		if (iconModel2 != null && !IsBusy && !IsRunActive && State == (State18)7)
		{
			if (iconModel2.GetFlag2())
			{
				await ValidateAsyncInt32(1, null);
			}
			else if (iconModel2.GetFlag())
			{
				await ShowMyRankAsync(enabled: false);
			}
			else if (iconModel2.Scope.HasValue)
			{
				await ResetStateAsync(iconModel2.Scope.Value, 1, flag2: false, flag3: false);
			}
		}
	}

	private async Task RefreshLeaderboardAsync()
	{
		CleanupResources();
		if (SelectedLeaderboardView?.GetFlag2() ?? false)
		{
			await ValidateAsyncInt32(LeaderboardPage, null);
		}
		else if (IsMyRankVisible)
		{
			_pcBenchmarkService7.RemoveEntryCandidateMode(CandidateMode.Candidate, "Current");
			await ShowMyRankAsync(enabled: true);
		}
		else
		{
			_pcBenchmarkService7.RemoveEntry(LeaderboardScope, CandidateMode.Candidate, LeaderboardPage, 25, "Current");
			await ResetStateAsync(LeaderboardScope, LeaderboardPage, flag2: false, flag3: true);
		}
	}

	internal async Task ApplyBadgesModelAsync(BadgesModel badgesModel)
	{
		if (badgesModel == null || badgesModel.ProfileLoaded || badgesModel.ProfileLoading)
		{
			return;
		}
		if (!(_pcBenchmark3 is IPcBenchmark pcBenchmark) || string.IsNullOrWhiteSpace(badgesModel.GetCpuScoreDto().Name6))
		{
			badgesModel.RunAction3();
			return;
		}
		if (_pcBenchmarkService7.TryGetValueString(badgesModel.GetCpuScoreDto().Name6, out var protocolVersionDto))
		{
			badgesModel.ApplySchemaVersionDto(protocolVersionDto.SystemProfile, protocolVersionDto.OperatingSystem);
			badgesModel.AddEntry(protocolVersionDto.Metrics);
			return;
		}
		badgesModel.RunAction2();
		CancellationToken cancellationToken = CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
		try
		{
			ProtocolVersionDto2 protocolVersionDto2 = await pcBenchmark.ResolveProtocolVersionDto2Async(badgesModel.GetCpuScoreDto().Name6, cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			_pcBenchmarkService7.RunAction(badgesModel.GetCpuScoreDto().Name6, protocolVersionDto2);
			badgesModel.ApplySchemaVersionDto(protocolVersionDto2?.SystemProfile, protocolVersionDto2?.OperatingSystem);
			badgesModel.AddEntry(protocolVersionDto2?.Metrics);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			badgesModel.RunAction3();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Leaderboard profile details request failed.", exception);
			LeaderboardStatus = FormatTextException(exception);
			badgesModel.RunAction3();
		}
	}

	internal void RunAction8()
	{
		if (!_isEnabled4)
		{
			_isEnabled4 = true;
			BackEndService.SubscribeEventCallback3(RunAction6);
			RunAction6();
		}
	}

	internal void CancelOperation2()
	{
		if (_isEnabled4)
		{
			BackEndService.UnsubscribeEventCallback3(RunAction6);
			_isEnabled4 = false;
		}
		CancelOperation3();
		CancelOperation();
		_cts4?.Cancel();
	}

	private async Task SelectLeaderboardScopeAsync(string value)
	{
		if (Enum.TryParse<GlobalMode>(value, ignoreCase: true, out var result))
		{
			await ResetStateAsync(result, 1, flag2: false, flag3: false);
		}
	}

	private Task PreviousLeaderboardPageAsync(int value)
	{
		return ApplyInt64Async((long)LeaderboardPage + (long)value);
	}

	internal Task GoToLeaderboardPageAsync()
	{
		if (!long.TryParse(LeaderboardPageInput, out var result))
		{
			LeaderboardPageInput = LeaderboardPage.ToString();
			return Task.CompletedTask;
		}
		return ApplyInt64Async(result);
	}

	internal Task FindMeLeaderboardAsync()
	{
		if (_length2 > 0L && _length2 <= LeaderboardTotal)
		{
			return ApplyInt64Async((_length2 - 1L) / _count + 1L);
		}
		return Task.CompletedTask;
	}

	private async Task ApplyInt64Async(long value)
	{
		if (!Validate6())
		{
			return;
		}
		int num = (int)Math.Max(1L, Math.Min(Math.Min(LeaderboardTotalPages, 2147483647L), value));
		LeaderboardPageInput = LeaderboardPage.ToString();
		if (num != LeaderboardPage)
		{
			if (SelectedLeaderboardView?.GetFlag2() ?? false)
			{
				await ValidateAsyncInt32(num, null);
			}
			else
			{
				await ResetStateAsync(LeaderboardScope, num, flag2: false, flag3: false);
			}
		}
	}

	private async Task ResetStateAsync(GlobalMode globalMode, int count, bool flag2, bool flag3)
	{
		if (!flag2 && (IsBusy || IsRunActive))
		{
			return;
		}
		CancellationToken cancellationToken = CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
		int count2 = _count2;
		string text = GetText();
		IsMyRankVisible = false;
		LeaderboardScope = globalMode;
		string textString = "Current";
		if (!flag3 && _pcBenchmarkService7.TryGetValue(globalMode, CandidateMode.Candidate, count, 25, out var filteredDto, GetText()))
		{
			ResetStateFilteredDto(filteredDto, count);
			return;
		}
		IsLeaderboardLoading = true;
		LeaderboardStatus = _comparisonSelectionStatus("PcBenchmarkLeaderboardLoading");
		try
		{
			IPcBenchmark3 pcBenchmark = _pcBenchmark3;
			ScopeModel2 scopeModel = new ScopeModel2();
			scopeModel.Scope = globalMode;
			scopeModel.SetTextString(textString);
			scopeModel.SetText(null);
			scopeModel.SetCandidateMode(CandidateMode.Candidate);
			scopeModel.SetNumber(count);
			scopeModel.SetNumberInt32(25);
			FilteredDto filteredDto2 = await pcBenchmark.ResolveFilteredDtoAsync(scopeModel, cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			_pcBenchmarkService7.ApplyGlobalMode(globalMode, CandidateMode.Candidate, count, 25, filteredDto2, text);
			ResetStateFilteredDto(filteredDto2, count);
			IsLeaderboardLoading = false;
			await ApplyFilteredDtoAsync(filteredDto2);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Leaderboard request failed; local benchmark remains available.", exception);
			if (count2 == _count2)
			{
				LeaderboardEntries.Clear();
				LeaderboardAvailable = false;
				LeaderboardStatus = FormatTextException(exception);
			}
		}
		finally
		{
			if (count2 == _count2)
			{
				IsLeaderboardLoading = false;
			}
			Start();
		}
	}

	private async Task ShowMyRankAsync(bool enabled)
	{
		if (IsBusy || IsRunActive)
		{
			return;
		}
		CancellationToken cancellationToken = CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
		int count = _count2;
		string text = GetText();
		IsMyRankVisible = true;
		string text2 = "Current";
		if (!enabled && _pcBenchmarkService7.TryGetValueCandidateMode(CandidateMode.Candidate, out var protocolVersionDto, GetText()))
		{
			ResetStateProtocolVersionDto(protocolVersionDto);
			return;
		}
		IsLeaderboardLoading = true;
		LeaderboardStatus = _comparisonSelectionStatus("PcBenchmarkLeaderboardLoading");
		try
		{
			ProtocolVersionDto protocolVersionDto2 = await _pcBenchmark3.ResolveProtocolVersionDtoAsync(CandidateMode.Candidate, cancellationToken, text2);
			cancellationToken.ThrowIfCancellationRequested();
			_pcBenchmarkService7.ApplyCandidateMode(CandidateMode.Candidate, protocolVersionDto2, text);
			ResetStateProtocolVersionDto(protocolVersionDto2);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] My Rank request failed.", exception);
			if (count == _count2)
			{
				MyRanks.Clear();
				LeaderboardAvailable = false;
				LeaderboardStatus = FormatTextException(exception);
			}
		}
		finally
		{
			if (count == _count2)
			{
				IsLeaderboardLoading = false;
			}
			Start();
		}
	}

	private async Task SubmitAsync()
	{
		if (!CanSubmit)
		{
			return;
		}
		_isSubmissionProgressVisible = true;
		RunActionString(new string[2] { "IsSubmissionProgressVisible", "IsBusyOverlayVisible" });
		using (GetDisposable())
		{
			SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkSubmissionSending");
			CancellationToken cancellationToken = CancelOperationTimeSpan(null);
			try
			{
				await ApplyCancellationTokenAsyncCancellationToken(cancellationToken);
				RunAction9();
				ProtocolVersionDto3 protocolVersionDto = await _stateModel15.ResolveProtocolVersionDto3Async(_isSubmissionQualityReady, ResolvePublicAliasModel(enabled: true), cancellationToken);
				_isSubmissionUploaded = _stateModel15.ResolveRunIdDto(_isSubmissionQualityReady.RunId);
				SubmissionStatus = FormatTextProtocolVersionDto3(protocolVersionDto);
				if ((protocolVersionDto.Status == AcceptedMode.Accepted || protocolVersionDto.Status == AcceptedMode.Duplicate) && _pcBenchmark3 is IPcBenchmark6 pcBenchmark)
				{
					string value = protocolVersionDto.SubmissionId ?? _isSubmissionUploaded?.SubmissionId;
					if (!string.IsNullOrWhiteSpace(value))
					{
						SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationSending");
						try
						{
							await pcBenchmark.UpdateAsync2(value, cancellationToken);
							_text = _isSubmissionQualityReady.RunId;
							RunActionString(new string[2] { "IsSubmissionPublished", "IsSubmissionStatusVisible" });
							SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublished");
							await CleanupResourcesAsyncBoolean(enabled: false, default(CancellationToken));
						}
						catch (Exception ex) when (!(ex is OperationCanceledException))
						{
							AppLogger.WarnString("[PCBenchmark] Submission uploaded but publication activation failed.", ex);
							SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationActivationFailed");
						}
					}
				}
				CompactSubmissionConsent = false;
				RawUploadConsent = false;
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationInterrupted");
			}
			catch (BoosterXException10 boosterXException) when (boosterXException.GetHttpStatusCode() == (HttpStatusCode)429)
			{
				AppLogger.WarnString("[PCBenchmark] Online submission was rate limited.", boosterXException);
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkSubmissionRateLimited");
			}
			catch (BoosterXException10 boosterXException2)
			{
				AppLogger.WarnString("[PCBenchmark] Server rejected submission; local bundle was not changed.", boosterXException2);
				SubmissionStatus = FormatTextBoosterXException10(boosterXException2);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Online submission failed; local bundle was not changed.", exception);
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable");
			}
			finally
			{
				_isSubmissionProgressVisible = false;
				RunActionString(new string[2] { "IsSubmissionProgressVisible", "IsBusyOverlayVisible" });
				RunAction10();
				Start();
			}
		}
	}

	private async Task CheckNicknameAsync()
	{
		if (!(_pcBenchmark3 is IPcBenchmark5 pcBenchmark) || !CanCheckNickname)
		{
			return;
		}
		if (_timestamp > DateTime.UtcNow)
		{
			_nicknameStatus = GetText4();
			RunActionString(new string[2] { "NicknameStatus", "SubmissionNicknameStatus" });
			return;
		}
		string publicAlias = PublicAlias;
		_isEnabled2 = false;
		_isEnabled3 = true;
		_nicknameStatus = _comparisonSelectionStatus("PcBenchmarkNicknameChecking");
		RunActionString(new string[5] { "CanSubmit", "CanCheckNickname", "NicknameStatus", "IsSubmissionNicknameReady", "SubmissionNicknameStatus" });
		Start();
		CancellationToken cancellationToken = CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
		BoosterXException10 boosterXException2 = default(BoosterXException10);
		try
		{
			AllowedDto allowedDto = await pcBenchmark.CreateAllowedDtoAsync(publicAlias, cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			if (string.Equals(publicAlias, PublicAlias, StringComparison.Ordinal))
			{
				if (allowedDto != null && (allowedDto.Categories?.Contains("daily_limit")).GetValueOrDefault())
				{
					_nicknameStatus = string.Format(_comparisonSelectionStatus("PcBenchmarkNicknameRetryAtFormat"), DateTime.UtcNow.Date.AddDays(1.0).ToLocalTime().ToString("g"));
					return;
				}
				_isEnabled2 = allowedDto?.Allowed ?? false;
				_nicknameStatus = (_isEnabled2 ? _comparisonSelectionStatus("PcBenchmarkNicknameApproved") : string.Join(", ", (allowedDto?.Categories ?? Array.Empty<string>()).Select(FormatText3)));
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			if (string.Equals(publicAlias, PublicAlias, StringComparison.Ordinal))
			{
				_nicknameStatus = _comparisonSelectionStatus("PcBenchmarkNicknameUnavailable");
			}
		}
		catch (BoosterXException10 boosterXException) when (boosterXException.GetHttpStatusCode() == (HttpStatusCode)429)
		{
			_timestamp = DateTime.UtcNow.AddSeconds((boosterXException.GetNumber() > 0) ? boosterXException.GetNumber() : 60);
			if (string.Equals(publicAlias, PublicAlias, StringComparison.Ordinal))
			{
				_nicknameStatus = GetText4();
			}
		}
		catch (Exception obj) when (((Func<bool>)delegate
		{

			BoosterXException10 obj2 = obj as BoosterXException10;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out int result);
			if (obj2 == null)
			{
				result = 0;
			}
			else
			{
				boosterXException2 = obj2;
				HttpStatusCode httpStatusCode = boosterXException2.GetHttpStatusCode();
				result = ((httpStatusCode == HttpStatusCode.Unauthorized || httpStatusCode == HttpStatusCode.Forbidden) ? 1 : 0);
			}
			return (byte)result != 0;
		}).Invoke())
		{
			AppLogger.WarnString("[PCBenchmark] Nickname authentication failed; keeping participant credentials.", boosterXException2);
			if (string.Equals(publicAlias, PublicAlias, StringComparison.Ordinal))
			{
				_nicknameStatus = _comparisonSelectionStatus("PcBenchmarkNicknameAuthenticationRequired");
			}
		}
		catch (BoosterXException10 boosterXException3) when (IsValidBoosterXException10(boosterXException3))
		{
			AppLogger.WarnString("[PCBenchmark] Nickname moderation is unavailable; keeping the alias for retry.", boosterXException3);
			if (string.Equals(publicAlias, PublicAlias, StringComparison.Ordinal))
			{
				_isEnabled2 = false;
				_nicknameStatus = _comparisonSelectionStatus("PcBenchmarkNicknameModerationUnavailable");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Nickname check failed.", exception);
			if (string.Equals(publicAlias, PublicAlias, StringComparison.Ordinal))
			{
				_isEnabled2 = false;
				_nicknameStatus = _comparisonSelectionStatus("PcBenchmarkNicknameUnavailable");
			}
		}
		finally
		{
			_isEnabled3 = false;
			RunActionString(new string[5] { "CanSubmit", "CanCheckNickname", "NicknameStatus", "IsSubmissionNicknameReady", "SubmissionNicknameStatus" });
			Start();
		}
	}

	private void ResetStateFilteredDto(FilteredDto filteredDto, int count)
	{
		LeaderboardEntries.Clear();
		object obj;
		if (filteredDto != null)
		{
			obj = filteredDto.Items2;
			if (obj != null)
			{
				goto IL_0020;
			}
		}
		obj = Array.Empty<CpuScoreDto>();
		goto IL_0020;
		IL_0020:
		foreach (CpuScoreDto item in (IEnumerable<CpuScoreDto>)obj)
		{
			BadgesModel badgesModel = new BadgesModel(item, _comparisonSelectionStatus, (filteredDto.Total > 0L) ? new long?(filteredDto.Total) : null);
			AddEntryBadgesModel(badgesModel, filteredDto.Filtered);
			LeaderboardEntries.Add(badgesModel);
		}
		_count = ((filteredDto == null || filteredDto.PageSize <= 0) ? 25 : filteredDto.PageSize);
		_length2 = (filteredDto?.Self?.Position).GetValueOrDefault();
		LeaderboardPage = ((filteredDto == null || filteredDto.Page <= 0) ? count : filteredDto.Page);
		LeaderboardPageInput = LeaderboardPage.ToString();
		LeaderboardTotal = ((filteredDto == null || filteredDto.Total <= 0L) ? LeaderboardEntries.Count : filteredDto.Total);
		RunActionString(new string[4] { "LeaderboardTotalPages", "HasNextLeaderboardPage", "LeaderboardPageCountLabel", "LeaderboardResultRangeLabel" });
		LeaderboardAvailable = filteredDto != null && filteredDto.Available && LeaderboardEntries.Count > 0;
		LeaderboardStatus = (LeaderboardAvailable ? string.Format(_comparisonSelectionStatus("PcBenchmarkLeaderboardCountFormat"), LeaderboardTotal) : FormatTextBoosterXOptionKind19(filteredDto?.UnavailableReason));
	}

	private void ResetStateProtocolVersionDto(ProtocolVersionDto protocolVersionDto)
	{
		MyRanks.Clear();
		List<ScopeDto> list;
		if (protocolVersionDto != null)
		{
			list = protocolVersionDto.Items;
			if (list != null)
			{
				goto IL_0020;
			}
		}
		list = new List<ScopeDto>();
		goto IL_0020;
		IL_0020:
		foreach (ScopeDto item in list)
		{
			MyRanks.Add(new ScopeModel3(item, _comparisonSelectionStatus));
		}
		LeaderboardAvailable = MyRanks.Count > 0;
		LeaderboardStatus = (LeaderboardAvailable ? _comparisonSelectionStatus("PcBenchmarkMyRank") : FormatTextBoosterXOptionKind19((BoosterXOptionKind19)3));
	}

	private string GetText4()
	{
		int num = Math.Max(1, (int)Math.Ceiling((_timestamp - DateTime.UtcNow).TotalSeconds));
		if (num > 60)
		{
			return string.Format(_comparisonSelectionStatus("PcBenchmarkNicknameRetryAtFormat"), _timestamp.ToLocalTime().ToString("g"));
		}
		return string.Format(_comparisonSelectionStatus("PcBenchmarkNicknameRateLimitedFormat"), num);
	}

	private static bool IsValidBoosterXException10(BoosterXException10 boosterXException10)
	{
		if (boosterXException10.GetHttpStatusCode() == HttpStatusCode.ServiceUnavailable)
		{
			return boosterXException10.GetText().IndexOf("moderation_unavailable", StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	private async Task ResetStateAsync2()
	{
		if (!(_pcBenchmark3 is IPcBenchmark6 pcBenchmark))
		{
			return;
		}
		CancellationToken cancellationToken = _cts3?.Token ?? CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
		try
		{
			IReadOnlyList<SubmissionIdDto> obj = await pcBenchmark.ResolveReadOnlyListAsync(cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			Publications.Clear();
			foreach (SubmissionIdDto item in obj)
			{
				Publications.Add(new SubmissionIdModel(item, _comparisonSelectionStatus));
			}
			_text = Publications.FirstOrDefault(IsValidSubmissionIdModel2)?.RunId;
			foreach (SecondaryTextModel test in Tests)
			{
				string text = test.GetDateModel()?.GetCapturePolicyRevisionModel()?.RunId;
				RunIdDto runIdDto = (string.IsNullOrWhiteSpace(text) ? null : _stateModel15.ResolveRunIdDto(text));
				test.IsUploaded = runIdDto != null && runIdDto.Status == NotSubmittedMode.Submitted;
				test.IsPublished = Publications.Any((SubmissionIdModel submissionIdMo92) => submissionIdMo92.IsActive && string.Equals(submissionIdMo92.RunId, text, StringComparison.OrdinalIgnoreCase));
			}
			RunActionString(new string[4] { "IsSubmissionPublished", "IsSubmissionUploaded", "IsPublicationActionVisible", "IsSubmissionStatusVisible" });
			RunActionString(new string[1] { "HasPublications" });
			RunAction12();
			Start();
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Publication list request failed.", exception);
		}
	}

	private async Task PublishResultAsync(SubmissionIdModel submissionIdModel)
	{
		if (submissionIdModel == null || !(_pcBenchmark3 is IPcBenchmark6 pcBenchmark))
		{
			return;
		}
		_isSubmissionProgressVisible = true;
		RunActionString(new string[2] { "IsSubmissionProgressVisible", "IsBusyOverlayVisible" });
		using (GetDisposable())
		{
			SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationSending");
			CancellationToken cancellationToken = CancelOperationTimeSpan(null);
			try
			{
				await pcBenchmark.UpdateAsync2(submissionIdModel.SubmissionId, cancellationToken);
				_pcBenchmarkService7.ResetState2();
				await ResetStateAsync2();
				await ResetStateAsync(LeaderboardScope, LeaderboardPage, flag2: true, flag3: false);
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Publication activation failed.", exception);
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable");
			}
			finally
			{
				_isSubmissionProgressVisible = false;
				RunActionString(new string[2] { "IsSubmissionProgressVisible", "IsBusyOverlayVisible" });
				Start();
			}
		}
	}

	private async Task ActivatePublicationAsync(SecondaryTextModel secondaryTextModel)
	{
		if (secondaryTextModel?.GetDateModel()?.GetCapturePolicyRevisionModel() != null && _pcBenchmark3 is IPcBenchmark6 && !IsBusy)
		{
			SubmissionIdModel submissionIdModel = Publications.FirstOrDefault((SubmissionIdModel submissionIdMo121) => string.Equals(submissionIdMo121.RunId, secondaryTextModel.GetDateModel().GetCapturePolicyRevisionModel().RunId, StringComparison.OrdinalIgnoreCase));
			if (submissionIdModel != null)
			{
				await PublishResultAsync(submissionIdModel);
			}
		}
	}

	private async Task ActivateCurrentPublicationAsync()
	{
		if (!(_pcBenchmark3 is IPcBenchmark6 pcBenchmark) || string.IsNullOrWhiteSpace(_isSubmissionUploaded?.SubmissionId) || IsBusy)
		{
			return;
		}
		_isSubmissionProgressVisible = true;
		RunActionString(new string[2] { "IsSubmissionProgressVisible", "IsBusyOverlayVisible" });
		using (GetDisposable())
		{
			SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationSending");
			CancellationToken cancellationToken = CancelOperationTimeSpan(null);
			try
			{
				await pcBenchmark.UpdateAsync2(_isSubmissionUploaded.SubmissionId, cancellationToken);
				_pcBenchmarkService7.ResetState2();
				_text = _isSubmissionQualityReady?.RunId;
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublished");
				await ResetStateAsync2();
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationInterrupted");
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Current publication activation failed.", exception);
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkPublicationActivationFailed");
			}
			finally
			{
				_isSubmissionProgressVisible = false;
				RunActionString(new string[2] { "IsSubmissionProgressVisible", "IsBusyOverlayVisible" });
				RunAction10();
				Start();
			}
		}
	}

	private static async Task ApplyCancellationTokenAsyncCancellationToken(CancellationToken cancellationToken)
	{
		if (!BackEndService.IsEnabled22 && BackEndService.Count2 <= 0)
		{
			BackEndService.RunAction6();
		}
		while (BackEndService.IsEnabled22)
		{
			await Task.Delay(100, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (BackEndService.Count2 <= 0)
		{
			throw new InvalidOperationException("Optimization index is unavailable.");
		}
	}

	private async Task RefreshSubmissionStatusAsync()
	{
		if (!CanRefreshSubmissionStatus || IsBusy)
		{
			return;
		}
		using (GetDisposable())
		{
			CancellationToken cancellationToken = CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
			try
			{
				ProtocolVersionDto4 protocolVersionDto = await _pcBenchmark3.ResolveProtocolVersionDto4Async(_isSubmissionUploaded.SubmissionId, cancellationToken);
				_stateModel15.RunAction(_isSubmissionQualityReady.RunId, protocolVersionDto);
				_isSubmissionUploaded = _stateModel15.ResolveRunIdDto(_isSubmissionQualityReady.RunId);
				SubmissionStatus = _isSubmissionUploaded?.Status switch
				{
					NotSubmittedMode.Submitted => _comparisonSelectionStatus("PcBenchmarkUploaded"),
					NotSubmittedMode.NeedsVerification => _comparisonSelectionStatus("PcBenchmarkSubmissionUnderReview"),
					NotSubmittedMode.Rejected => _comparisonSelectionStatus("PcBenchmarkSubmissionRejected"),
					NotSubmittedMode.Failed => _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable"),
					_ => _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable"),
				};
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Submission status refresh failed.", exception);
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable");
			}
			finally
			{
				RunAction10();
				Start();
			}
		}
	}

	private async Task ReportResultAsync(BadgesModel badgesModel)
	{
		if (badgesModel == null || !badgesModel.CanReport || SelectedReportReason == null || IsBusy)
		{
			return;
		}
		using (GetDisposable())
		{
			CancellationToken cancellationToken = CancelOperationTimeSpan(TimeSpan.FromSeconds(8.0));
			try
			{
				string reportStatus = (LeaderboardStatus = ((await _pcBenchmark3.ResolveStatusDtoAsync(badgesModel.GetCpuScoreDto().Name6, new ReasonDto
				{
					Reason = SelectedReportReason.Value,
					Details = AZHelper.FormatTextString(ReportDetails)
				}, cancellationToken)).IsEnabled ? _comparisonSelectionStatus("PcBenchmarkReportAccepted") : _comparisonSelectionStatus("PcBenchmarkReportFailed")));
				badgesModel.ReportStatus = reportStatus;
				ReportDetails = string.Empty;
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Result report failed.", exception);
				string reportStatus = (LeaderboardStatus = _comparisonSelectionStatus("PcBenchmarkReportFailed"));
				badgesModel.ReportStatus = reportStatus;
			}
			finally
			{
				Start();
			}
		}
	}

	private async Task RequestRawTicketAsync()
	{
		if (!CanRequestRawTicket)
		{
			return;
		}
		using (GetDisposable())
		{
			CancellationToken cancellationToken = CancelOperationTimeSpan(null);
			try
			{
				SubmissionIdDto2 submissionIdDto = await _pcBenchmark3.ResolveSubmissionIdDto2Async(_isSubmissionUploaded.SubmissionId, new ConsentDto
				{
					Consent = true
				}, cancellationToken);
				_stateModel15.RunAction2(_isSubmissionQualityReady.RunId, flag: true, submissionIdDto);
				_isSubmissionUploaded = _stateModel15.ResolveRunIdDto(_isSubmissionQualityReady.RunId);
				RawUploadConsent = false;
				SubmissionStatus = (submissionIdDto.UploadAvailable ? _comparisonSelectionStatus("PcBenchmarkRawTicketReady") : _comparisonSelectionStatus("PcBenchmarkRawTicketFailed"));
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[PCBenchmark] Raw upload ticket request failed.", exception);
				SubmissionStatus = _comparisonSelectionStatus("PcBenchmarkRawTicketFailed");
			}
			finally
			{
				RunAction10();
				Start();
			}
		}
	}

	private PublicAliasModel ResolvePublicAliasModel(bool enabled)
	{
		PublicAliasModel publicAliasModel = new PublicAliasModel();
		publicAliasModel.SetFlag(enabled);
		publicAliasModel.SetFlagBoolean(ShareSystemProfile);
		publicAliasModel.SetFlag2(enabled: false);
		publicAliasModel.SetFlag3(!string.IsNullOrWhiteSpace(AZHelper.NormalizeText(PublicAlias)));
		publicAliasModel.PublicAlias = AZHelper.NormalizeText(PublicAlias);
		publicAliasModel.SetFlag4(LicenseStateStore.IsProActive());
		publicAliasModel.SetFlag5(enabled: true);
		publicAliasModel.OptimizationIndex = new VersionDto4
		{
			Version = "optimization-index-v1",
			Value = Math.Max(0, Math.Min(100, (int)Math.Round(BackEndService.Amount)))
		};
		publicAliasModel.SetFlag6(ShareSystemProfile);
		publicAliasModel.SetFlag7(ShareSystemProfile);
		publicAliasModel.SetFlag8(ShareSystemProfile);
		publicAliasModel.SetFlag9(ShareSystemProfile);
		publicAliasModel.SetFlag10(ShareSystemProfile);
		publicAliasModel.SetFlag11(ShareSystemProfile);
		return publicAliasModel;
	}

	private void RunAction9()
	{
		_pcBenchmarkService4.WriteFile(new VersionDto
		{
			PublishAlias = !string.IsNullOrWhiteSpace(AZHelper.NormalizeText(PublicAlias)),
			PublicAlias = AZHelper.NormalizeText(PublicAlias),
			PublishProBadge = LicenseStateStore.IsProActive(),
			PublishOptimizationIndex = true,
			ShareMemory = ShareSystemProfile,
			ShareWindowsAndDrivers = ShareSystemProfile,
			ShareMotherboardAndBios = ShareSystemProfile,
			ShareDisplay = ShareSystemProfile,
			ShareBenchmarkEnvironment = ShareSystemProfile,
			ShareAdvancedDiagnostics = ShareSystemProfile
		});
	}

	private void CancelOperation3()
	{
		_count2++;
		IsLeaderboardLoading = false;
		CancellationTokenSource cts = _cts3;
		_cts3 = null;
		if (cts == null)
		{
			return;
		}
		try
		{
			cts.Cancel();
		}
		finally
		{
			cts.Dispose();
		}
	}

	internal string FormatTextException(Exception exception)
	{
		if (exception is BoosterXException10 boosterXException)
		{
			if (boosterXException.GetHttpStatusCode() == (HttpStatusCode)429)
			{
				if (boosterXException.GetNumber() <= 0)
				{
					return _comparisonSelectionStatus("PcBenchmarkReadLimited");
				}
				return string.Format(_comparisonSelectionStatus("PcBenchmarkReadLimitedUntil"), Math.Max(1, (int)Math.Ceiling((double)boosterXException.GetNumber() / 60.0)));
			}
			if (boosterXException.GetHttpStatusCode() == HttpStatusCode.UpgradeRequired)
			{
				return _comparisonSelectionStatus("PcBenchmarkReadUpdateRequired");
			}
			if (boosterXException.GetHttpStatusCode() == HttpStatusCode.Unauthorized || boosterXException.GetHttpStatusCode() == HttpStatusCode.Forbidden)
			{
				return _comparisonSelectionStatus("PcBenchmarkReadAuthenticationRequired");
			}
		}
		return _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable");
	}

	internal string FormatTextBoosterXException10(BoosterXException10 boosterXException10)
	{
		string[] array = Array.Empty<string>();
		string text = string.Empty;
		try
		{
			if (!string.IsNullOrWhiteSpace(boosterXException10.GetText()))
			{
				JObject jObject = JObject.CreateString(boosterXException10.GetText());
				array = new ParentModel[2]
				{
					jObject["reason_codes"],
					jObject["suspicion_codes"]
				}.OfType<JArray>().SelectMany((JArray jArray181) => jArray181).Concat(new ParentModel[1] { jObject["code"] })
					.Where((ParentModel parentModel182) => parentModel182 != null && parentModel182.Type == BoosterX.UI.ObjectMode.String)
					.Select((ParentModel parentModel183) => (string)parentModel183)
					.Where((string value184) => value184.Length <= 64 && value184.All((char ch185) => (ch185 >= 'A' && ch185 <= 'Z') || (ch185 >= 'a' && ch185 <= 'z') || (ch185 >= '0' && ch185 <= '9') || ch185 == '_'))
					.Distinct()
					.Take(12)
					.ToArray();
				ParentModel parentModel184 = jObject["submission_id"];
				string text2 = ((parentModel184 != null && parentModel184.Type == BoosterX.UI.ObjectMode.String) ? ((string)jObject["submission_id"]) : null);
				if (text2 != null && text2.Length == 69 && text2.StartsWith("pcbx_", StringComparison.Ordinal) && text2.Skip(5).All(Uri.IsHexDigit))
				{
					text = text2;
				}
			}
		}
		catch (BoosterXException3 exception)
		{
			AppLogger.WarnString("[PCBenchmark] Submission error response is not valid JSON.", exception);
		}
		int httpStatusCode = (int)boosterXException10.GetHttpStatusCode();
		string arg = ((httpStatusCode >= 500) ? "PcBenchmarkOnlineUnavailable" : ((httpStatusCode == 401 || httpStatusCode == 403) ? "PcBenchmarkSubmissionAuthenticationFailed" : ((httpStatusCode == 409 || array.Contains("ReplaySuspected")) ? "PcBenchmarkSubmissionConflict" : (array.Contains("UnsupportedProtocol") ? "PcBenchmarkSubmissionProtocolFailed" : (array.Contains("ArtifactHashMismatch") ? "PcBenchmarkSubmissionIntegrityFailed" : "PcBenchmarkSubmissionRejected")))));
		string text3 = string.Format(_comparisonSelectionStatus("PcBenchmarkSubmissionHttpDetailsFormat"), httpStatusCode, (array.Length == 0) ? "-" : string.Join(", ", array), (text.Length == 0) ? "-" : text);
		return _comparisonSelectionStatus(arg) + Environment.NewLine + text3;
	}

	private string FormatTextProtocolVersionDto3(ProtocolVersionDto3 protocolVersionDto3)
	{
		if (protocolVersionDto3 == null)
		{
			return _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable");
		}
		return protocolVersionDto3.Status switch
		{
			AcceptedMode.Accepted => string.Format(_comparisonSelectionStatus("PcBenchmarkSubmissionAcceptedFormat"), PcBenchmarkWarningBatterySaverHelper.FormatText(protocolVersionDto3.RecomputedScore, _comparisonSelectionStatus)),
			AcceptedMode.Rejected => _comparisonSelectionStatus("PcBenchmarkSubmissionRejected"),
			AcceptedMode.PendingVerification => _comparisonSelectionStatus("PcBenchmarkSubmissionUnderReview"),
			AcceptedMode.Duplicate => _comparisonSelectionStatus("PcBenchmarkSubmissionDuplicate"),
			AcceptedMode.RateLimited => _comparisonSelectionStatus("PcBenchmarkSubmissionRateLimited"),
			_ => _comparisonSelectionStatus("PcBenchmarkOnlineUnavailable"),
		};
	}

	private string FormatTextBoosterXOptionKind19(BoosterXOptionKind19? boosterXOptionKind19)
	{
		return boosterXOptionKind19 switch
		{
			(BoosterXOptionKind19)0 => _comparisonSelectionStatus("PcBenchmarkScopeCpuUnresolved"),
			(BoosterXOptionKind19)1 => _comparisonSelectionStatus("PcBenchmarkScopeGpuUnresolved"),
			(BoosterXOptionKind19)2 => _comparisonSelectionStatus("PcBenchmarkScopeCpuGpuUnresolved"),
			(BoosterXOptionKind19)4 => _comparisonSelectionStatus("PcBenchmarkScopeNotAuthenticated"),
			_ => _comparisonSelectionStatus("PcBenchmarkScopeNoEntries"),
		};
	}

	private void RunAction10()
	{
		RunAction12();
		RunActionString(new string[13]
		{
			"CanSubmit", "IsSubmissionPublished", "IsSubmissionUploaded", "IsPublicationActionVisible", "IsSubmissionStatusVisible", "IsSubmissionQualityReady", "SubmissionQualityStatus", "IsSubmissionNicknameReady", "SubmissionNicknameStatus", "SubmissionConsentStatus",
			"CanRefreshSubmissionStatus", "HasRawRequest", "CanRequestRawTicket"
		});
	}

	private CommunityBadge GetCommunityBadge()
	{
		return _communityFormVisible?.Badges.FirstOrDefault((CommunityBadge communityBadge186) => communityBadge186.Id == "pro");
	}

	private void RunAction11()
	{
		ToggleCommunityFiltersCommand = new RelayCommand(ExecuteToggleCommunityFilters, CanExecuteToggleCommunityFilters);
		ApplyCommunityFiltersCommand = new RelayCommand(ExecuteApplyCommunityFilters, CanExecuteApplyCommunityFilters);
		ResetCommunityFiltersCommand = new RelayCommand(ExecuteResetCommunityFilters, CanExecuteResetCommunityFilters);
		SubmitBadgeRequestCommand = new RelayCommand(ExecuteSubmitBadgeRequest, CanExecuteSubmitBadgeRequest);
		RefreshBadgeRequestCommand = new RelayCommand(ExecuteRefreshBadgeRequest, CanExecuteRefreshBadgeRequest);
		HideCommunityContactsCommand = new RelayCommand(ExecuteHideCommunityContacts, CanExecuteHideCommunityContacts);
		CopyCommunityCodeCommand = new RelayCommand(ExecuteCopyCommunityCode, CanExecuteCopyCommunityCode);
		CopyCommunityContactCommand = new RelayCommand(ExecuteCopyCommunityContact);
	}

	private void RunAction12()
	{
		RunActionString(new string[8] { "CommunityFormVisible", "CommunityRequestsEnabled", "CommunityContactsEditable", "CommunityContactsVisible", "CommunityBadgesVisible", "CommunityBadgeFiltersVisible", "CommunityFiltersEnabled", "FiltersOpen" });
	}

	private Task CleanupResourcesAsyncBoolean(bool enabled, CancellationToken cancellationToken)
	{
		if (!_task2.IsCompleted)
		{
			return _task2;
		}
		_cts4?.Dispose();
		_cts4 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		return _task2 = CancelOperationAsync(enabled, _cts4.Token);
	}

	private async Task CancelOperationAsync(bool enabled, CancellationToken cancellationToken)
	{
		if (!(_pcBenchmark3 is PcBenchmarkService9))
		{
			return;
		}
		try
		{
			using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(15.0));
			CommunityState communityState = await _cryptoServiceManager.RunSynchronizedAsync(cancellationTokenSource.Token, enabled);
			cancellationToken.ThrowIfCancellationRequested();
			if (communityState.Settings == null || communityState.Badges == null || communityState.Badges.Length > 65 || string.IsNullOrEmpty(communityState.Revision))
			{
				throw new InvalidDataException("Invalid community configuration.");
			}
			if (_communityFormVisible?.Revision != communityState.Revision)
			{
				_pcBenchmarkService7.ResetState();
			}
			_communityFormVisible = communityState;
			string[] source = FilterBadges.Where((DescriptionModel7 descriptionMod187) => descriptionMod187.Selected).Select((DescriptionModel7 descriptionMod188) => descriptionMod188.GetCommunityBadge().Id).ToArray();
			string[] source2 = RequestBadges.Where((DescriptionModel7 descriptionMod189) => descriptionMod189.Selected).Select((DescriptionModel7 descriptionMod190) => descriptionMod190.GetCommunityBadge().Id).ToArray();
			RequestBadges.Clear();
			FilterBadges.Clear();
			if (!CommunityBadgeFiltersVisible)
			{
				FilterAnyBadge = false;
				if (_communitySearch != null)
				{
					_communitySearch.HasAnyBadge = false;
					_communitySearch.BadgeIds = Array.Empty<string>();
				}
				RunActionString(new string[1] { "FilterAnyBadge" });
			}
			RunAction12();
			foreach (CommunityBadge item in communityState.Badges.Where((CommunityBadge communityBadge191) => communityBadge191.Enabled && !communityBadge191.Deleted))
			{
				try
				{
					await _pcBenchmarkService2.WriteFileAsync(item, _cryptoServiceManager, cancellationTokenSource.Token);
				}
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception)
				{
					AppLogger.Warn("[PCBenchmark] A badge icon is unavailable.");
				}
			}
			foreach (CommunityBadge item2 in communityState.Badges.Where((CommunityBadge communityBadge192) => communityBadge192.Id != "pro" && communityBadge192.Enabled && !communityBadge192.Deleted))
			{
				if (communityState.Settings.RequestsEnabled && item2.Requestable)
				{
					DescriptionModel7 descriptionModel = CreateDescriptionModel7(item2);
					descriptionModel.Selected = source2.Contains(item2.Id);
					RequestBadges.Add(descriptionModel);
				}
				if (communityState.Settings.BadgesVisible)
				{
					DescriptionModel7 descriptionModel2 = CreateDescriptionModel7(item2);
					descriptionModel2.Selected = source.Contains(item2.Id);
					FilterBadges.Add(descriptionModel2);
				}
			}
			if (_communitySearch != null)
			{
				_communitySearch.BadgeIds = _communitySearch.BadgeIds.Where(CreateBoolean).ToArray();
			}
			if (!communityState.Settings.FiltersEnabled)
			{
				_communitySearch = null;
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
			return;
		}
		catch (Exception)
		{
			_communityFormVisible = null;
			_communitySearch = null;
			RequestBadges.Clear();
			FilterBadges.Clear();
			AppLogger.Warn("[PCBenchmark] Community configuration unavailable.");
		}
		ResetState2();
		RunAction12();
		if (_communityFormVisible == null || !IsSubmissionPublished || _isEnabled5)
		{
			return;
		}
		try
		{
			CommunityOwnStatus communityOwnStatus = await _cryptoServiceManager.LoadAsyncString<CommunityOwnStatus>("status", null);
			if (!cancellationToken.IsCancellationRequested)
			{
				CleanupResourcesCommunityOwnStatus(communityOwnStatus);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[PCBenchmark] Own community profile could not be loaded.", exception);
		}
	}

	private void ResetState2()
	{
		foreach (BadgesModel leaderboardEntry in LeaderboardEntries)
		{
			leaderboardEntry.Badges.Clear();
			leaderboardEntry.ContactsText = string.Empty;
			AddEntryBadgesModel(leaderboardEntry, leaderboardEntry.IsFiltered);
		}
		if (CommunityFiltersEnabled)
		{
			return;
		}
		FiltersOpen = false;
		_communitySearch = null;
		IconModel2 selectedLeaderboardView = _selectedLeaderboardView;
		if (selectedLeaderboardView != null && selectedLeaderboardView.GetFlag2())
		{
			_selectedLeaderboardView = LeaderboardViews.FirstOrDefault(delegate(IconModel2 iconModel2193)
			{
				GlobalMode? scope = iconModel2193.Scope;
				return (scope.GetValueOrDefault() == GlobalMode.Global) & scope.HasValue;
			});
			LeaderboardScope = GlobalMode.Global;
			LeaderboardEntries.Clear();
			RunActionString(new string[1] { "SelectedLeaderboardView" });
		}
		IconModel2[] array = LeaderboardViews.Where((IconModel2 iconModel2194) => iconModel2194.GetFlag2()).ToArray();
		foreach (IconModel2 item in array)
		{
			LeaderboardViews.Remove(item);
		}
	}

	private async Task ApplyFilteredDtoAsync(FilteredDto filteredDto)
	{
		if (filteredDto != null && (filteredDto.Items2?.Any(IsValidCpuScoreDto)).GetValueOrDefault())
		{
			await CleanupResourcesAsyncBoolean(enabled: true, default(CancellationToken));
		}
	}

	private DescriptionModel7 CreateDescriptionModel7(CommunityBadge communityBadge)
	{
		DescriptionModel7 descriptionModel = new DescriptionModel7();
		descriptionModel.SetCommunityBadge(communityBadge);
		descriptionModel.Icon = _pcBenchmarkService2.ResolveImageSource(communityBadge);
		return descriptionModel;
	}

	private DescriptionModel7 GetDescriptionModel7()
	{
		return CreateDescriptionModel7(GetCommunityBadge() ?? new CommunityBadge
		{
			Id = "pro",
			Name = "PRO",
			Description = _comparisonSelectionStatus("PcBenchmarkCommunityPro"),
			Color = "#A78BFA",
			Enabled = true
		});
	}

	private void AddEntryBadgesModel(BadgesModel badgesModel, bool flag)
	{
		badgesModel.IsFiltered = flag;
		if (badgesModel.GetCpuScoreDto().ProBadge)
		{
			if (GetCommunityBadge() != null)
			{
				CommunityBadge communityBadge126 = GetCommunityBadge();
				if (communityBadge126 == null || !communityBadge126.Enabled || communityBadge126.Deleted)
				{
					goto IL_0063;
				}
			}
			badgesModel.Badges.Add(GetDescriptionModel7());
		}
		goto IL_0063;
		IL_0063:
		if (_communityFormVisible == null || badgesModel.GetCpuScoreDto().CommunityRevision != _communityFormVisible.Revision)
		{
			return;
		}
		if (_communityFormVisible.Settings.BadgesVisible)
		{
			foreach (CommunityBadge item in _communityFormVisible.Badges.Where((CommunityBadge communityBadge125) => communityBadge125.Id != "pro" && communityBadge125.Enabled && !communityBadge125.Deleted && badgesModel.GetCpuScoreDto().Badges.Any((CommunityBadge communityBadge90) => communityBadge90.Id == communityBadge125.Id)))
			{
				badgesModel.Badges.Add(CreateDescriptionModel7(item));
			}
		}
		if (_communityFormVisible.Settings.ContactsVisible)
		{
			badgesModel.ContactsText = badgesModel.GetCpuScoreDto().ContactsText ?? string.Empty;
		}
	}

	private void RunActionBoolean(bool enabled)
	{
		if (enabled && !LicenseStateStore.IsProActive())
		{
			throw new InvalidDataException("CommunityProRequired");
		}
	}

	private async Task RefreshBadgeRequestAsync(Func<Task> selector, bool flag)
	{
		if (CommunityBusy)
		{
			return;
		}
		CommunityBusy = true;
		CommunityStatus = string.Empty;
		if (flag)
		{
			CancelOperation3();
		}
		int count = _count2;
		if (flag)
		{
			IsMyRankVisible = false;
			IsLeaderboardLoading = true;
			LeaderboardStatus = _comparisonSelectionStatus("PcBenchmarkLeaderboardLoading");
		}
		try
		{
			await selector();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			if (!flag || count == _count2)
			{
				string text;
				switch (ex2.Message)
				{
				case "CommunityPublicationRequired":
					text = "PcBenchmarkCommunityPublicationRequired";
					break;
				case "CommunityContactsInvalid":
					text = "PcBenchmarkCommunityContactsTextInvalid";
					break;
				case "CommunityDisabled":
					text = "PcBenchmarkCommunityDisabled";
					break;
				case "CommunityProRequired":
					text = "PcBenchmarkCommunityProRequired";
					break;
				case "BenchmarkReadLimited":
				case "CommunityRequestLimit":
					text = "PcBenchmarkReadLimited";
					break;
				case "CommunityEmptyRequest":
					text = "PcBenchmarkCommunityEmpty";
					break;
				default:
					text = "PcBenchmarkOnlineUnavailable";
					break;
				}
				string arg = text;
				CommunityStatus = _comparisonSelectionStatus(arg);
				if (flag)
				{
					LeaderboardEntries.Clear();
					LeaderboardAvailable = false;
					LeaderboardStatus = CommunityStatus;
				}
				AppLogger.Warn("[PCBenchmark] Community operation failed.");
			}
		}
		finally
		{
			if (flag && count == _count2)
			{
				IsLeaderboardLoading = false;
				Start();
			}
			CommunityBusy = false;
			RunAction12();
		}
	}

	private async Task ToggleCommunityFiltersAsync()
	{
		if (FiltersOpen)
		{
			FiltersOpen = false;
			return;
		}
		FiltersOpen = true;
		await RefreshBadgeRequestAsync(UpdateAsync7, flag: false);
	}

	private void ResetStateCommunityFacets(CommunityFacets communityFacets)
	{
		string text = FilterCpu?.Id;
		string text2 = FilterGpu?.Id;
		string text3 = FilterRamTier?.Id;
		FilterCpus.Clear();
		FilterGpus.Clear();
		FilterRamTiers.Clear();
		FilterCpus.Add(new CommunityFacet
		{
			Name = _comparisonSelectionStatus("PcBenchmarkCommunityAny")
		});
		FilterGpus.Add(new CommunityFacet
		{
			Name = _comparisonSelectionStatus("PcBenchmarkCommunityAny")
		});
		FilterRamTiers.Add(new CommunityFacet
		{
			Name = _comparisonSelectionStatus("PcBenchmarkCommunityAny")
		});
		foreach (CommunityFacet item in communityFacets.Cpus.Take(500))
		{
			FilterCpus.Add(item);
		}
		foreach (CommunityFacet item2 in communityFacets.Gpus.Take(500))
		{
			FilterGpus.Add(item2);
		}
		foreach (string item3 in communityFacets.RamTiers.Where((string value195) => !string.IsNullOrWhiteSpace(value195)).Take(100))
		{
			FilterRamTiers.Add(new CommunityFacet
			{
				Id = item3,
				Name = item3
			});
		}
		FilterCpu = FilterCpus.FirstOrDefault((CommunityFacet communityFacet72) => communityFacet72.Id == text) ?? FilterCpus[0];
		FilterGpu = FilterGpus.FirstOrDefault((CommunityFacet communityFacet73) => communityFacet73.Id == text2) ?? FilterGpus[0];
		FilterRamTier = FilterRamTiers.FirstOrDefault((CommunityFacet communityFacet74) => communityFacet74.Id == text3) ?? FilterRamTiers[0];
		RunActionString(new string[3] { "FilterCpu", "FilterGpu", "FilterRamTier" });
	}

	private CommunitySearch ResolveCommunitySearch(int value)
	{
		CommunitySearch obj = new CommunitySearch
		{
			Page = value,
			Generation = "Current"
		};
		CommunityFacet filterCpu = FilterCpu;
		string text;
		if (filterCpu != null)
		{
			text = filterCpu.Id;
			if (text != null)
			{
				goto IL_0034;
			}
		}
		text = string.Empty;
		goto IL_0034;
		IL_0055:
		string text2;
		obj.Gpu = (string)text2;
		obj.Nickname = FilterNickname ?? string.Empty;
		obj.ExactNickname = FilterExactNickname;
		CommunityFacet filterRamTier = FilterRamTier;
		string text3;
		if (filterRamTier != null)
		{
			text3 = filterRamTier.Id;
			if (text3 != null)
			{
				goto IL_0097;
			}
		}
		text3 = string.Empty;
		goto IL_0097;
		IL_0097:
		obj.RamTier = text3;
		obj.HasRamTimings = FilterRamTimings;
		obj.HasContacts = CommunityContactsVisible && FilterContacts;
		obj.HasAnyBadge = CommunityBadgeFiltersVisible && FilterAnyBadge;
		obj.BadgeIds = (CommunityBadgeFiltersVisible ? FilterBadges.Where((DescriptionModel7 descriptionMod196) => descriptionMod196.Selected).Select((DescriptionModel7 descriptionMod197) => descriptionMod197.GetCommunityBadge().Id).ToArray() : Array.Empty<string>());
		return obj;
		IL_0034:
		obj.Cpu = text;
		CommunityFacet filterGpu = FilterGpu;
		if (filterGpu != null)
		{
			text2 = filterGpu.Id;
			if (text2 != null)
			{
				goto IL_0055;
			}
		}
		text2 = string.Empty;
		goto IL_0055;
	}

	private async Task ApplyCommunityFiltersAsync()
	{
		if (await ValidateAsyncInt32(1, ResolveCommunitySearch(1)))
		{
			IconModel2 iconModel2199 = LeaderboardViews.FirstOrDefault((IconModel2 iconModel2198) => iconModel2198.GetFlag2());
			if (iconModel2199 == null)
			{
				IconModel2 iconModel2200 = new IconModel2();
				iconModel2200.Name = _comparisonSelectionStatus("PcBenchmarkCommunityFiltered");
				iconModel2200.Icon = MaterialIconKind.Filter;
				iconModel2200.SetFlagBoolean(enabled: true);
				iconModel2199 = iconModel2200;
				LeaderboardViews.Add(iconModel2199);
			}
			_selectedLeaderboardView = iconModel2199;
			RunActionString(new string[1] { "SelectedLeaderboardView" });
			FiltersOpen = false;
		}
	}

	private async Task<bool> ValidateAsyncInt32(int value, CommunitySearch communitySearch)
	{
		bool isEnabled = false;
		await RefreshBadgeRequestAsync(async delegate
		{
			int count = _count2;
			if (!CommunityFiltersEnabled)
			{
				throw new InvalidDataException("CommunityDisabled");
			}
			RunActionBoolean(_communityFormVisible.Settings.RequireProForFilters);
			CommunitySearch communitySearch2 = CryptoServiceManager.ResolveJObject2(communitySearch ?? _communitySearch ?? ResolveCommunitySearch(value)).Compute3<CommunitySearch>();
			communitySearch2.Page = value;
			communitySearch2.MeasurementProfileId = null;
			communitySearch2.Generation = "Current";
			FilteredDto filteredDto = await _cryptoServiceManager.LoadAsyncString<FilteredDto>("search", new JObject { ["search"] = CryptoServiceManager.ResolveJObject2(communitySearch2) });
			if (count == _count2)
			{
				await ApplyFilteredDtoAsync(filteredDto);
				if (count == _count2)
				{
					if (!CommunityFiltersEnabled)
					{
						throw new InvalidDataException("CommunityDisabled");
					}
					ResetStateFilteredDto(filteredDto, value);
					_communitySearch = communitySearch2;
					isEnabled = true;
				}
			}
		}, flag: true);
		return isEnabled;
	}

	private void ResetCommunityFilters()
	{
		FilterCpu = FilterCpus.FirstOrDefault();
		FilterGpu = FilterGpus.FirstOrDefault();
		FilterRamTier = FilterRamTiers.FirstOrDefault();
		FilterNickname = string.Empty;
		FilterAnyBadge = false;
		FilterContacts = false;
		FilterRamTimings = false;
		FilterExactNickname = false;
		foreach (DescriptionModel7 filterBadge in FilterBadges)
		{
			filterBadge.Selected = false;
		}
		RunActionString(new string[8] { "FilterCpu", "FilterGpu", "FilterRamTier", "FilterNickname", "FilterExactNickname", "FilterRamTimings", "FilterContacts", "FilterAnyBadge" });
	}

	private async Task SubmitBadgeRequestAsync()
	{
		await RefreshBadgeRequestAsync(UpdateAsync8, flag: false);
	}

	private void CleanupResourcesCommunityOwnStatus(CommunityOwnStatus communityOwnStatus)
	{
		if (communityOwnStatus == null)
		{
			return;
		}
		CleanupResourcesCommunityRequest(communityOwnStatus.Request);
		bool flag = communityOwnStatus.Request?.Status == "Pending";
		CommunityContactsText = (flag ? (communityOwnStatus.Request.ContactsText ?? string.Empty) : (communityOwnStatus.ContactsHidden ? string.Empty : (communityOwnStatus.ContactsText ?? string.Empty)));
		ShareCommunityContacts = !string.IsNullOrWhiteSpace(CommunityContactsText);
		foreach (DescriptionModel7 requestBadge in RequestBadges)
		{
			requestBadge.Selected = (flag ? (communityOwnStatus.Request.BadgeIds ?? Array.Empty<string>()) : (communityOwnStatus.BadgeIds ?? Array.Empty<string>())).Contains(requestBadge.GetCommunityBadge().Id);
		}
		_isEnabled5 = true;
	}

	private void CleanupResourcesCommunityRequest(CommunityRequest communityRequest)
	{
		CommunityRequestCode = communityRequest?.Code;
		if (communityRequest?.Status == "Pending")
		{
			CommunityContactsText = communityRequest.ContactsText ?? string.Empty;
			ShareCommunityContacts = !string.IsNullOrWhiteSpace(CommunityContactsText);
			foreach (DescriptionModel7 requestBadge in RequestBadges)
			{
				requestBadge.Selected = (communityRequest.BadgeIds ?? Array.Empty<string>()).Contains(requestBadge.GetCommunityBadge().Id);
			}
		}
		CommunityStatus = ((communityRequest == null) ? _comparisonSelectionStatus("PcBenchmarkCommunityNoRequest") : (_comparisonSelectionStatus("PcBenchmarkCommunityStatus_" + communityRequest.Status) + " · " + communityRequest.Code + (string.IsNullOrWhiteSpace(communityRequest.Decision) ? string.Empty : ("\n" + communityRequest.Decision))));
	}

	private bool IsValidBenchmarkMeasurementProfile(BenchmarkMeasurementProfile input)
	{
		return input.Kind == (SelectedProfile?.Kind ?? PcBenchmarkExecutionProfileKind.Candidate).ToString().ToLowerInvariant();
	}

	private bool IsValidBenchmarkMeasurementProfile2(BenchmarkMeasurementProfile input)
	{
		return input.Kind == (SelectedProfile?.Kind ?? PcBenchmarkExecutionProfileKind.Candidate).ToString().ToLowerInvariant();
	}

	private async void RunAction13(object value)
	{
		await UpdateAsync4();
	}

	private bool CanExecuteStart(object value)
	{
		return CanStart;
	}

	private async void ExecuteRestart(object value)
	{
		await RestartAsync();
	}

	private bool CanExecuteRestart(object value)
	{
		return CanRestart;
	}

	private void ExecuteCancel(object value)
	{
		Cancel();
	}

	private bool CanExecuteCancel(object value)
	{
		if (IsRunActive)
		{
			return State != (State18)4;
		}
		return false;
	}

	private async void ExecuteShowReady(object value)
	{
		await ShowReadyAsync();
	}

	private bool CanExecuteShowReady(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private void ExecuteNewTest(object value)
	{
		NewTest();
	}

	private bool CanExecuteNewTest(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private void ExecuteShowHistory(object value)
	{
		ShowHistory();
	}

	private bool CanExecuteShowHistory(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteRunDiagnostics(object value)
	{
		await RunDiagnosticsAsync();
	}

	private bool CanExecuteRunDiagnostics(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteOpenHistoryResult(object value)
	{
		await OpenHistoryResultAsync(value as DateModel);
	}

	private bool CanExecuteOpenHistoryResult(object value)
	{
		if (value is DateModel && !IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteDeleteRun(object value)
	{
		await DeleteRunAsync(value as DateModel);
	}

	private bool CanExecuteDeleteRun(object value)
	{
		if (value is DateModel && !IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteOpenTest(object value)
	{
		await OpenTestAsync(value as SecondaryTextModel);
	}

	private bool CanExecuteOpenTest(object value)
	{
		if (value is SecondaryTextModel && IsTestListInteractionEnabled && !IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteDeleteTest(object value)
	{
		await DeleteTestAsync(value as SecondaryTextModel);
	}

	private bool CanExecuteDeleteTest(object value)
	{
		if (value is SecondaryTextModel && IsTestListInteractionEnabled && !IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteToggleComparison(object value)
	{
		await ToggleComparisonAsync(value as SecondaryTextModel);
	}

	private bool CanExecuteToggleComparison(object value)
	{
		if (value is SecondaryTextModel secondaryTextModel && secondaryTextModel.IsCompleted && IsTestListInteractionEnabled && !IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteCompare(object value)
	{
		await CompareAsync();
	}

	private bool CanExecuteCompare(object value)
	{
		return CanCompare;
	}

	private async void ExecuteAddLeaderboardComparison(object value)
	{
		await AddLeaderboardComparisonAsync(value as BadgesModel);
	}

	private bool CanExecuteAddLeaderboardComparison(object value)
	{
		return IsValidBadgesModel(value as BadgesModel);
	}

	private async void ExecuteRemoveComparison(object value)
	{
		await RemoveComparisonAsync(value as KeyModel9);
	}

	private bool CanExecuteRemoveComparison(object value)
	{
		if (!IsBusy)
		{
			return !IsRunActive;
		}
		return false;
	}

	private async void ExecuteRebuildHistory(object value)
	{
		await RebuildHistoryAsync();
	}

	private bool CanExecuteRebuildHistory(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private void ExecuteCopyTechnicalDetails(object value)
	{
		CopyTechnicalDetails();
	}

	private bool CanExecuteCopyTechnicalDetails(object value)
	{
		return !string.IsNullOrWhiteSpace(TechnicalDetails);
	}

	private void ExecuteCopyDiagnostics(object value)
	{
		_callback(Diagnostics?.TechnicalDetails);
	}

	private bool CanExecuteCopyDiagnostics(object value)
	{
		return Diagnostics != null;
	}

	private async void ExecuteShowLeaderboard(object value)
	{
		await ShowLeaderboardAsync();
	}

	private bool CanExecuteShowLeaderboard(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteRefreshLeaderboard(object value)
	{
		await RefreshLeaderboardAsync();
	}

	private bool CanExecuteRefreshLeaderboard(object value)
	{
		if (State == (State18)7 && !IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteSelectLeaderboardScope(object value)
	{
		await SelectLeaderboardScopeAsync(value?.ToString());
	}

	private bool CanExecuteSelectLeaderboardScope(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteShowMyRank(object value)
	{
		await ShowMyRankAsync(enabled: false);
	}

	private bool CanExecuteShowMyRank(object value)
	{
		if (!IsRunActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecutePreviousLeaderboardPage(object value)
	{
		await PreviousLeaderboardPageAsync(-1);
	}

	private bool CanExecutePreviousLeaderboardPage(object value)
	{
		if (Validate6())
		{
			return LeaderboardPage > 1;
		}
		return false;
	}

	private async void ExecuteNextLeaderboardPage(object value)
	{
		await PreviousLeaderboardPageAsync(1);
	}

	private bool CanExecuteNextLeaderboardPage(object value)
	{
		if (Validate6())
		{
			return HasNextLeaderboardPage;
		}
		return false;
	}

	private async void ExecuteGoToLeaderboardPage(object value)
	{
		await GoToLeaderboardPageAsync();
	}

	private bool CanExecuteGoToLeaderboardPage(object value)
	{
		return Validate6();
	}

	private async void ExecuteFindMeLeaderboard(object value)
	{
		await FindMeLeaderboardAsync();
	}

	private bool CanExecuteFindMeLeaderboard(object value)
	{
		return Validate6();
	}

	private async void ExecuteSubmit(object value)
	{
		await SubmitAsync();
	}

	private bool CanExecuteSubmit(object value)
	{
		return CanSubmit;
	}

	private async void ExecuteCheckNickname(object value)
	{
		await CheckNicknameAsync();
	}

	private bool CanExecuteCheckNickname(object value)
	{
		return CanCheckNickname;
	}

	private void ExecuteToggleSubmissionDetails(object value)
	{
		ShowSubmissionDetails = !ShowSubmissionDetails;
	}

	private bool CanExecuteToggleSubmissionDetails(object value)
	{
		return CurrentResult != null;
	}

	private async void ExecuteRefreshSubmissionStatus(object value)
	{
		await RefreshSubmissionStatusAsync();
	}

	private bool CanExecuteRefreshSubmissionStatus(object value)
	{
		if (CanRefreshSubmissionStatus)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteReportResult(object value)
	{
		await ReportResultAsync(value as BadgesModel);
	}

	private bool CanExecuteReportResult(object value)
	{
		if (value is BadgesModel badgesModel && badgesModel.CanReport)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteRequestRawTicket(object value)
	{
		await RequestRawTicketAsync();
	}

	private bool CanExecuteRequestRawTicket(object value)
	{
		return CanRequestRawTicket;
	}

	private async void ExecutePublishResult(object value)
	{
		await PublishResultAsync(value as SubmissionIdModel);
	}

	private bool CanExecutePublishResult(object value)
	{
		if (value is SubmissionIdModel submissionIdModel && !submissionIdModel.IsActive)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteActivatePublication(object value)
	{
		await ActivatePublicationAsync(value as SecondaryTextModel);
	}

	private bool CanExecuteActivatePublication(object value)
	{
		if (value is SecondaryTextModel secondaryTextModel && secondaryTextModel.IsPublicationActionVisible)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteActivateCurrentPublication(object value)
	{
		await ActivateCurrentPublicationAsync();
	}

	private bool CanExecuteActivateCurrentPublication(object value)
	{
		if (IsSubmissionUploaded && !IsSubmissionPublished)
		{
			return !IsBusy;
		}
		return false;
	}

	private bool IsValidDescriptionModel10(DescriptionModel10 descriptionModel10)
	{
		return descriptionModel10.Value == CustomOnly;
	}

	private bool IsValidSubmissionIdModel(SubmissionIdModel submissionIdModel)
	{
		if (submissionIdModel.IsActive)
		{
			return submissionIdModel.RunId == _isSubmissionQualityReady?.RunId;
		}
		return false;
	}

	private string FormatTextString(string value)
	{
		Func<string, string> comparisonSelectionStatus = _comparisonSelectionStatus;
		string arg;
		switch (value)
		{
		case "simulated_unsupported":
			arg = "PcBenchmarkPreflightSimulated";
			break;
		case "remote_session":
			arg = "PcBenchmarkPreflightRemoteSession";
			break;
		case "software_adapter":
			arg = "PcBenchmarkPreflightSoftwareAdapter";
			break;
		case "dxgi_unavailable":
			arg = "PcBenchmarkPreflightDxgi";
			break;
		case "debugger_attached":
			arg = "PcBenchmarkPreflightDebugger";
			break;
		case "no_d3d12_adapter":
		case "d3d12_unavailable":
			arg = "PcBenchmarkPreflightD3D12";
			break;
		case "no_display":
			arg = "PcBenchmarkPreflightNoDisplay";
			break;
		case "gpu_validation_unavailable":
			arg = "PcBenchmarkPreflightGpuValidation";
			break;
		case "adapter_enumeration_failed":
			arg = "PcBenchmarkPreflightAdapterEnumeration";
			break;
		case "present_data_unavailable":
			arg = "PcBenchmarkPreflightPresentData";
			break;
		case "legacy_attached_output_required":
			arg = "PcBenchmarkPreflightLegacyHybrid";
			break;
		case "timestamp_queries_unavailable":
			arg = "PcBenchmarkPreflightTimestamps";
			break;
		default:
			arg = "PcBenchmarkPreflightUnknown";
			break;
		}
		return "• " + comparisonSelectionStatus(arg);
	}

	private string FormatText3(string value)
	{
		return _comparisonSelectionStatus("PcBenchmarkNicknameCategory_" + value);
	}

	private bool IsValidSubmissionIdModel2(SubmissionIdModel submissionIdModel)
	{
		if (submissionIdModel.IsActive)
		{
			return submissionIdModel.RunId == _isSubmissionQualityReady?.RunId;
		}
		return false;
	}

	private async void ExecuteToggleCommunityFilters(object value)
	{
		await ToggleCommunityFiltersAsync();
	}

	private bool CanExecuteToggleCommunityFilters(object value)
	{
		if (!FiltersOpen)
		{
			if (!CommunityBusy && !IsBusy)
			{
				return !IsRunActive;
			}
			return false;
		}
		return true;
	}

	private async void ExecuteApplyCommunityFilters(object value)
	{
		await ApplyCommunityFiltersAsync();
	}

	private bool CanExecuteApplyCommunityFilters(object value)
	{
		if (CommunityFiltersEnabled && !CommunityBusy)
		{
			return !IsBusy;
		}
		return false;
	}

	private void ExecuteResetCommunityFilters(object value)
	{
		ResetCommunityFilters();
	}

	private bool CanExecuteResetCommunityFilters(object value)
	{
		if (!CommunityBusy)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteSubmitBadgeRequest(object value)
	{
		await SubmitBadgeRequestAsync();
	}

	private bool CanExecuteSubmitBadgeRequest(object value)
	{
		if (CommunityFormVisible && !CommunityBusy)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteRefreshBadgeRequest(object value)
	{
		await RefreshBadgeRequestAsync(UpdateAsync5, flag: false);
	}

	private async Task UpdateAsync5()
	{
		CleanupResourcesCommunityOwnStatus(await _cryptoServiceManager.LoadAsyncString<CommunityOwnStatus>("status", null));
	}

	private bool CanExecuteRefreshBadgeRequest(object value)
	{
		if (!CommunityBusy)
		{
			return !IsBusy;
		}
		return false;
	}

	private async void ExecuteHideCommunityContacts(object value)
	{
		await RefreshBadgeRequestAsync(UpdateAsync6, flag: false);
	}

	private async Task UpdateAsync6()
	{
		await _cryptoServiceManager.LoadAsyncString<ParentModel>("hideContacts", null);
		CommunityContactsText = string.Empty;
		CleanupResourcesCommunityOwnStatus(await _cryptoServiceManager.LoadAsyncString<CommunityOwnStatus>("status", null));
	}

	private bool CanExecuteHideCommunityContacts(object value)
	{
		if (!CommunityBusy)
		{
			return !IsBusy;
		}
		return false;
	}

	private void ExecuteCopyCommunityCode(object value)
	{
		_callback(CommunityRequestCode);
	}

	private bool CanExecuteCopyCommunityCode(object value)
	{
		return !string.IsNullOrEmpty(CommunityRequestCode);
	}

	private void ExecuteCopyCommunityContact(object value)
	{
		if (value is string text && !string.IsNullOrWhiteSpace(text))
		{
			_callback(text);
		}
	}

	private bool CreateBoolean(string value)
	{
		return FilterBadges.Any((DescriptionModel7 descriptionMod241) => descriptionMod241.GetCommunityBadge().Id == value);
	}

	private bool IsValidCpuScoreDto(CpuScoreDto cpuScoreDto)
	{
		if (!string.IsNullOrEmpty(cpuScoreDto.CommunityRevision))
		{
			return cpuScoreDto.CommunityRevision != _communityFormVisible?.Revision;
		}
		return false;
	}

	private async Task UpdateAsync7()
	{
		await CleanupResourcesAsyncBoolean(enabled: true, default(CancellationToken));
		if (!CommunityFiltersEnabled)
		{
			throw new InvalidDataException((_communityFormVisible == null) ? "CommunityUnavailable" : "CommunityDisabled");
		}
		ResetStateCommunityFacets(await _cryptoServiceManager.LoadAsyncString<CommunityFacets>("facets", new JObject { ["search"] = CryptoServiceManager.ResolveJObject2(ResolveCommunitySearch(1)) }));
	}

	private async Task UpdateAsync8()
	{
		string[] array = (CommunityRequestsEnabled ? RequestBadges.Where((DescriptionModel7 descriptionMod199) => descriptionMod199.Selected).Select((DescriptionModel7 descriptionMod200) => descriptionMod200.GetCommunityBadge().Id).ToArray() : Array.Empty<string>());
		string text = ((!ShareCommunityContacts || !CommunityContactsEditable) ? string.Empty : (CommunityContactsText ?? string.Empty));
		if (text.Length > 500)
		{
			throw new InvalidDataException("CommunityContactsInvalid");
		}
		text = text.Trim();
		RunActionBoolean((array.Length != 0 && _communityFormVisible.Settings.RequireProForRequests) || (text.Length > 0 && _communityFormVisible.Settings.RequireProForContacts));
		CryptoServiceManager cryptoServiceManager = _cryptoServiceManager;
		JObject obj = new JObject { ["requestId"] = _id.ToString("D") };
		object[] args = array;
		obj["badgeIds"] = new JArray(args);
		obj["contactsText"] = text;
		CommunityRequest communityRequest = await cryptoServiceManager.LoadAsyncString<CommunityRequest>("apply", obj);
		_id = Guid.NewGuid();
		CleanupResourcesCommunityRequest(communityRequest);
	}
}
