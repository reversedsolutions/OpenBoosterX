using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Modules.MainPage.Modules.BeginOptimization.Analisis;
using BoosterX.UI;

namespace BoosterX.Modules.MainPage;

internal sealed class MainViewModel : ObservableViewModelBase, IDisposable
{
	private readonly UpdaterService _updaterService;

	private readonly string _name;

	private readonly bool? _isEnabled;

	private CancellationTokenSource _cts;

	private VersionModel18 _versionModel18;

	private MetadataMode _metadataMode;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private string _text;

	private string _text2;

	private State _state;

	private string _headerStatusText;

	private string _displayVersion;

	private string _descriptionText;

	private string _primaryActionText;

	private string _progressText;

	private string _progressPercentText;

	private double _updateProgress;

	private bool _isProgressIndeterminate;

	private Visibility _primaryActionVisibility;

	private Visibility _updateIconVisibility;

	private Visibility _updateProgressVisibility;

	private Visibility _skipUpdateVisibility;

	private Visibility _interactionBlockerVisibility;

	public RelayCommand PrimaryActionCommand { get; }

	public RelayCommand SkipUpdateCommand { get; }

	public State State
	{
		get
		{
			return _state;
		}
		private set
		{
			SetProperty(ref _state, value, "State", null, Array.Empty<string>());
			RunAction4();
		}
	}

	public string HeaderStatusText
	{
		get
		{
			return _headerStatusText;
		}
		private set
		{
			SetProperty(ref _headerStatusText, value, "HeaderStatusText", null, Array.Empty<string>());
		}
	}

	public string DisplayVersion
	{
		get
		{
			return _displayVersion;
		}
		private set
		{
			SetProperty(ref _displayVersion, value, "DisplayVersion", null, Array.Empty<string>());
		}
	}

	public string DescriptionText
	{
		get
		{
			return _descriptionText;
		}
		private set
		{
			SetProperty(ref _descriptionText, value, "DescriptionText", null, Array.Empty<string>());
		}
	}

	public string PrimaryActionText
	{
		get
		{
			return _primaryActionText;
		}
		private set
		{
			SetProperty(ref _primaryActionText, value, "PrimaryActionText", null, Array.Empty<string>());
		}
	}

	public string ProgressText
	{
		get
		{
			return _progressText;
		}
		private set
		{
			SetProperty(ref _progressText, value, "ProgressText", null, Array.Empty<string>());
		}
	}

	public string ProgressPercentText
	{
		get
		{
			return _progressPercentText;
		}
		private set
		{
			SetProperty(ref _progressPercentText, value, "ProgressPercentText", null, Array.Empty<string>());
		}
	}

	public double UpdateProgress
	{
		get
		{
			return _updateProgress;
		}
		private set
		{
			SetProperty(ref _updateProgress, value, "UpdateProgress", null, Array.Empty<string>());
		}
	}

	public bool IsProgressIndeterminate
	{
		get
		{
			return _isProgressIndeterminate;
		}
		private set
		{
			SetProperty(ref _isProgressIndeterminate, value, "IsProgressIndeterminate", null, Array.Empty<string>());
		}
	}

	public Visibility PrimaryActionVisibility
	{
		get
		{
			return _primaryActionVisibility;
		}
		private set
		{
			SetProperty(ref _primaryActionVisibility, value, "PrimaryActionVisibility", null, Array.Empty<string>());
		}
	}

	public Visibility UpdateIconVisibility
	{
		get
		{
			return _updateIconVisibility;
		}
		private set
		{
			SetProperty(ref _updateIconVisibility, value, "UpdateIconVisibility", null, Array.Empty<string>());
		}
	}

	public Visibility UpdateProgressVisibility
	{
		get
		{
			return _updateProgressVisibility;
		}
		private set
		{
			SetProperty(ref _updateProgressVisibility, value, "UpdateProgressVisibility", null, Array.Empty<string>());
		}
	}

	public Visibility SkipUpdateVisibility
	{
		get
		{
			return _skipUpdateVisibility;
		}
		private set
		{
			SetProperty(ref _skipUpdateVisibility, value, "SkipUpdateVisibility", null, Array.Empty<string>());
		}
	}

	public Visibility InteractionBlockerVisibility
	{
		get
		{
			return _interactionBlockerVisibility;
		}
		private set
		{
			SetProperty(ref _interactionBlockerVisibility, value, "InteractionBlockerVisibility", null, Array.Empty<string>());
		}
	}

	public MainViewModel(UpdaterService updaterService = null, bool flag = true, string text2 = null, bool? flag3 = null)
	{
		_updaterService = updaterService ?? new UpdaterService();
		_name = text2;
		_isEnabled = flag3;
		_text = text2 ?? GetText();
		if (flag)
		{
			_isEnabled3 = UpdaterService.ReadFile(out _metadataMode);
		}
		PrimaryActionCommand = new RelayCommand(ExecutePrimaryAction, CanExecutePrimaryAction);
		SkipUpdateCommand = new RelayCommand(ExecuteSkipUpdate, CanExecuteSkipUpdate);
		State = (State)0;
		RunAction3();
	}

	public void RunAction2()
	{
		HeaderStatusText = LocalizationService.GetString("Checkingtext");
		DisplayVersion = _text;
	}

	public void RunActionString(string value)
	{
		HeaderStatusText = (string.IsNullOrWhiteSpace(value) ? LocalizationService.GetString("noconnection") : value);
		DisplayVersion = _text;
	}

	public async Task ApplyUsersModelAsync(UsersModel usersModel, bool flag)
	{
		_text = _name ?? GetText();
		_text2 = usersModel?.Version;
		_isEnabled2 = usersModel != null && ValidateString(_name ?? ProcessService.GetText2(), usersModel.Version);
		if (!_isEnabled2)
		{
			_versionModel18 = null;
			State = (State)0;
			return;
		}
		int num;
		if (string.IsNullOrWhiteSpace(usersModel.NewVersionLink) && string.IsNullOrWhiteSpace(usersModel.NewVersionSha256))
		{
			string[] newVersionLinks = usersModel.NewVersionLinks;
			num = ((newVersionLinks != null && newVersionLinks.Length != 0) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		if (num == 0)
		{
			_isEnabled2 = false;
			_text2 = null;
			_versionModel18 = null;
			State = (State)0;
			return;
		}
		if (!UpdaterService.TryGetValue(usersModel.Version, usersModel.NewVersionLinks, usersModel.NewVersionLink, usersModel.NewVersionSha256, out _versionModel18))
		{
			_metadataMode = MetadataMode.Metadata;
			AppLogger.Warn("[Updater] The server returned invalid update metadata.");
			State = (State)3;
			return;
		}
		if (_isEnabled3)
		{
			_isEnabled3 = false;
			State = (State)3;
			return;
		}
		if (State != (State)4)
		{
			State = (State)1;
		}
		if (flag && (_isEnabled ?? AppSettings.Stored.GetAutoUpdate().GetValueOrDefault()) && State == (State)1)
		{
			await Update();
		}
	}

	public void RunAction3()
	{
		RunAction4();
	}

	public void CancelOperation()
	{
		_cts?.Cancel();
		_updaterService.CancelOperation();
	}

	public void Dispose()
	{
		CancelOperation();
		_cts?.Dispose();
		_updaterService.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private async Task PrimaryActionAsync()
	{
		State state = State;
		if ((state == (State)0 || state == (State)4) ? true : false)
		{
			StartedOptimizationModel.RunAction();
			NavigationService.GetInstance().Navigate<AnalisisPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			return;
		}
		state = State;
		if ((state == (State)1 || state == (State)3) ? true : false)
		{
			await Update();
		}
	}

	internal async Task Update()
	{
		if (_versionModel18 == null)
		{
			_metadataMode = MetadataMode.Metadata;
			State = (State)3;
			return;
		}
		_cts?.Cancel();
		_cts?.Dispose();
		_cts = new CancellationTokenSource();
		State = (State)2;
		Progress<DoubleHandler5> progress = new Progress<DoubleHandler5>(ApplyDoubleHandler5);
		try
		{
			await _updaterService.CleanupResourcesAsync(_versionModel18, progress, _cts.Token);
			ApplicationShutdownService.RunAction();
		}
		catch (OperationCanceledException)
		{
			Application current = Application.Current;
			if (current == null || !(current.Dispatcher?.HasShutdownStarted).GetValueOrDefault())
			{
				State = (State)1;
			}
		}
		catch (BoosterXException6 boosterXException)
		{
			_metadataMode = boosterXException.Kind;
			AppLogger.WarnString("[Updater] Update failed after all configured attempts.", boosterXException);
			State = (State)3;
		}
		catch (Exception exception)
		{
			_metadataMode = MetadataMode.Apply;
			AppLogger.WarnString("[Updater] Unexpected update failure.", exception);
			State = (State)3;
		}
	}

	private void ApplyDoubleHandler5(DoubleHandler5 doubleHandler5)
	{
		switch (doubleHandler5.GetBoosterXOptionKind25())
		{
		case (BoosterXOptionKind25)0:
			ProgressText = LocalizationService.GetString("UpdateDownloading");
			IsProgressIndeterminate = !doubleHandler5.GetNullable().HasValue;
			if (doubleHandler5.GetNullable().HasValue)
			{
				UpdateProgress = doubleHandler5.GetNullable().Value;
				ProgressPercentText = $"{Math.Round(doubleHandler5.GetNullable().Value)}%";
			}
			else
			{
				ProgressPercentText = string.Empty;
			}
			break;
		case (BoosterXOptionKind25)1:
			ProgressText = LocalizationService.GetString("UpdateVerifying");
			ProgressPercentText = string.Empty;
			IsProgressIndeterminate = true;
			break;
		case (BoosterXOptionKind25)2:
			ProgressText = LocalizationService.GetString("UpdateRestarting");
			ProgressPercentText = string.Empty;
			IsProgressIndeterminate = true;
			break;
		}
	}

	private void SkipUpdate()
	{
		State state = State;
		if ((state == (State)1 || state == (State)3) ? true : false)
		{
			State = (State)4;
		}
	}

	private void RunAction4()
	{
		HeaderStatusText = (_isEnabled2 ? LocalizationService.GetString("updavail") : LocalizationService.GetString("uptodate"));
		DisplayVersion = ((!_isEnabled2 || string.IsNullOrWhiteSpace(_text2)) ? _text : _text2);
		bool flag = State == (State)2;
		PrimaryActionVisibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		UpdateProgressVisibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		InteractionBlockerVisibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		State state = State;
		bool flag2 = ((state == (State)1 || state == (State)3) ? true : false);
		SkipUpdateVisibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
		state = State;
		if ((state == (State)0 || state == (State)4) ? true : false)
		{
			DescriptionText = LocalizationService.GetString("MP_descNew");
			PrimaryActionText = LocalizationService.GetString("beginopt");
			UpdateIconVisibility = Visibility.Collapsed;
			return;
		}
		UpdateIconVisibility = Visibility.Visible;
		if (State == (State)3)
		{
			DescriptionText = FormatText(_metadataMode);
			PrimaryActionText = LocalizationService.GetString("UpdateRetry");
			return;
		}
		DescriptionText = LocalizationService.GetString("UpdateAvailableDescription");
		PrimaryActionText = LocalizationService.GetString("update");
		if (flag && string.IsNullOrWhiteSpace(ProgressText))
		{
			ProgressText = LocalizationService.GetString("UpdateDownloading");
			ProgressPercentText = string.Empty;
			IsProgressIndeterminate = true;
		}
	}

	private static string FormatText(MetadataMode metadataMode)
	{
		return metadataMode switch
		{
			MetadataMode.Metadata => LocalizationService.GetString("UpdateMetadataError"),
			MetadataMode.Network => LocalizationService.GetString("UpdateNetworkError"),
			MetadataMode.MirrorsUnavailable => LocalizationService.GetString("UpdateMirrorsError"),
			MetadataMode.Integrity => LocalizationService.GetString("UpdateIntegrityError"),
			_ => LocalizationService.GetString("UpdateApplyError"),
		};
	}

	private static string GetText()
	{
		try
		{
			string text = ProcessService.GetText();
			return string.IsNullOrWhiteSpace(text) ? LocalizationService.GetString("unknownversion") : text;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Updater] Failed to read the local BoosterX version.", exception);
			return LocalizationService.GetString("unknownversion");
		}
	}

	private static bool ValidateString(string value, string text)
	{
		if (Version.TryParse(value?.Replace(',', '.'), out var result) && Version.TryParse(text, out var result2))
		{
			return result.CompareTo(result2) < 0;
		}
		return false;
	}

	private async void ExecutePrimaryAction(object value)
	{
		await PrimaryActionAsync();
	}

	private bool CanExecutePrimaryAction(object value)
	{
		return State != (State)2;
	}

	private void ExecuteSkipUpdate(object value)
	{
		SkipUpdate();
	}

	private bool CanExecuteSkipUpdate(object value)
	{
		State state = State;
		if (state != (State)1 && state != (State)3)
		{
			return false;
		}
		return true;
	}
}
