using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Common.Utils.Windows.Shell;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.Nvidia;
using Material.Icons;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class HistoryService2 : ObservableViewModelBase
{
	private EventHandler _eventHandler;

	private Task _task;

	private ObservableCollection<DescriptionModel8> _windowsRestorePoints = new ObservableCollection<DescriptionModel8>();

	private bool _isSystemRestoreReady;

	private bool _isWindowsRestoreLoading;

	private RelayCommand _refreshWindowsRestorePoints;

	private RelayCommand _createWindowsRestorePoint;

	private RelayCommand _enableWindowsSystemRestore;

	private HistoryService _choosenForImport;

	private ObservableCollection<HistoryService> _localProfiles = new ObservableCollection<HistoryService>();

	private ObservableCollection<DeleteVisibilityModel> _cloudProfiles = new ObservableCollection<DeleteVisibilityModel>();

	private ObservableCollection<HistoryService> _profiles = new ObservableCollection<HistoryService>();

	private bool _isEnabled;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = Brushes.White;

	private double _statusOpacity;

	private CancellationTokenSource _cts;

	private RowsModel2 _comparisonAddedCount;

	private bool _isComparisonLoading;

	private bool _isComparisonResultVisible;

	private bool _isComparisonModeActive;

	private bool _showOnlyDifferences;

	private bool _isEnabled2;

	private string _comparisonLoadingText = string.Empty;

	private double _comparisonLoadingProgress;

	private IReadOnlyDictionary<string, MaterialIconKind> _readOnlyDictionary = new Dictionary<string, MaterialIconKind>(StringComparer.OrdinalIgnoreCase);

	private IReadOnlyDictionary<string, string> _readOnlyDictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<SectionKeyModel, BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService> _cache = new Dictionary<SectionKeyModel, BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService>();

	private List<CapturedAtModel> _list;

	private EventHandler _eventHandler2;

	public ObservableCollection<DescriptionModel8> WindowsRestorePoints
	{
		get
		{
			return _windowsRestorePoints;
		}
		set
		{
			_windowsRestorePoints = value;
			OnPropertyChanged("WindowsRestorePoints");
		}
	}

	public bool IsSystemRestoreReady
	{
		get
		{
			return _isSystemRestoreReady;
		}
		set
		{
			_isSystemRestoreReady = value;
			OnPropertyChanged("IsSystemRestoreReady");
		}
	}

	public bool IsWindowsRestoreLoading
	{
		get
		{
			return _isWindowsRestoreLoading;
		}
		set
		{
			_isWindowsRestoreLoading = value;
			OnPropertyChanged("IsWindowsRestoreLoading");
		}
	}

	public RelayCommand RefreshWindowsRestorePoints => _refreshWindowsRestorePoints ?? (_refreshWindowsRestorePoints = new RelayCommand(ExecuteRefreshWindowsRestorePoints));

	public RelayCommand CreateWindowsRestorePoint => _createWindowsRestorePoint ?? (_createWindowsRestorePoint = new RelayCommand(ExecuteCreateWindowsRestorePoint));

	public RelayCommand EnableWindowsSystemRestore => _enableWindowsSystemRestore ?? (_enableWindowsSystemRestore = new RelayCommand(ExecuteEnableWindowsSystemRestore));

	public string LocalCount => LocalProfiles.Count.ToString();

	public string CloudCount => CloudProfiles.Count + "/10";

	public HistoryService ChoosenForImport
	{
		get
		{
			return _choosenForImport;
		}
		set
		{
			_choosenForImport = value;
			OnPropertyChanged("ChoosenForImport");
		}
	}

	public ObservableCollection<HistoryService> LocalProfiles
	{
		get
		{
			return _localProfiles;
		}
		set
		{
			if (_localProfiles != value)
			{
				_localProfiles.CollectionChanged -= OnNotifyCollectionChanged;
				_localProfiles = value ?? new ObservableCollection<HistoryService>();
				_localProfiles.CollectionChanged += OnNotifyCollectionChanged;
				OnPropertyChanged("LocalProfiles");
				OnPropertyChanged("LocalCount");
				ResetState2();
			}
		}
	}

	public ObservableCollection<DeleteVisibilityModel> CloudProfiles
	{
		get
		{
			return _cloudProfiles;
		}
		set
		{
			_cloudProfiles = value;
			OnPropertyChanged("CloudCount");
			OnPropertyChanged("CloudProfiles");
		}
	}

	public ObservableCollection<HistoryService> Profiles
	{
		get
		{
			return _profiles;
		}
		set
		{
			_profiles = value;
			OnPropertyChanged("Profiles");
		}
	}

	public RelayCommand TakeSnapshotCmd => new RelayCommand(ExecuteTakeSnapshotCmd);

	public RelayCommand ImportFileCmd => new RelayCommand(ExecuteImportFileCmd);

	public RelayCommand Update => new RelayCommand(ExecuteUpdate);

	public RelayCommand ImportFromKey => new RelayCommand(ExecuteImportFromKey);

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			OnPropertyChanged("StatusColor");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			OnPropertyChanged("StatusOpacity");
		}
	}

	public ObservableCollection<ProfileModel> ComparisonPoints { get; } = new ObservableCollection<ProfileModel>();


	public ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService> HistoryElements { get; } = new ObservableCollection<BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService>();


	public ObservableCollection<CapturedAtModel> ComparisonHeaders { get; } = new ObservableCollection<CapturedAtModel>();


	public bool IsComparisonLoading
	{
		get
		{
			return _isComparisonLoading;
		}
		private set
		{
			_isComparisonLoading = value;
			OnPropertyChanged("IsComparisonLoading");
			OnPropertyChanged("ComparisonSelectionVisibility");
			OnPropertyChanged("ComparisonLoadingVisibility");
			OnPropertyChanged("ComparisonResultVisibility");
			OnPropertyChanged("ComparisonSelectionToolbarVisibility");
		}
	}

	public bool IsComparisonResultVisible
	{
		get
		{
			return _isComparisonResultVisible;
		}
		private set
		{
			_isComparisonResultVisible = value;
			OnPropertyChanged("IsComparisonResultVisible");
			OnPropertyChanged("ComparisonSelectionVisibility");
			OnPropertyChanged("ComparisonLoadingVisibility");
			OnPropertyChanged("ComparisonResultVisibility");
			OnPropertyChanged("ComparisonSelectionToolbarVisibility");
		}
	}

	public bool IsComparisonModeActive
	{
		get
		{
			return _isComparisonModeActive;
		}
		private set
		{
			if (_isComparisonModeActive != value)
			{
				_isComparisonModeActive = value;
				OnPropertyChanged("IsComparisonModeActive");
				OnPropertyChanged("NormalHistoryVisibility");
				OnPropertyChanged("ComparisonModeVisibility");
				OnPropertyChanged("ComparisonSelectionToolbarVisibility");
			}
		}
	}

	public bool CanEnterComparison => LocalProfiles.Any((HistoryService historyService42) => historyService42.GetFlag());

	public Visibility NormalHistoryVisibility
	{
		get
		{
			if (!IsComparisonModeActive)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ComparisonModeVisibility
	{
		get
		{
			if (!IsComparisonModeActive)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ComparisonSelectionToolbarVisibility
	{
		get
		{
			if (!IsComparisonModeActive || ComparisonSelectionVisibility != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ComparisonSelectionVisibility
	{
		get
		{
			if (IsComparisonLoading || IsComparisonResultVisible)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ComparisonLoadingVisibility
	{
		get
		{
			if (!IsComparisonLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ComparisonResultVisibility
	{
		get
		{
			if (!IsComparisonResultVisible || IsComparisonLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string ComparisonLoadingText
	{
		get
		{
			return _comparisonLoadingText;
		}
		private set
		{
			_comparisonLoadingText = value;
			OnPropertyChanged("ComparisonLoadingText");
		}
	}

	public double ComparisonLoadingProgress
	{
		get
		{
			return _comparisonLoadingProgress;
		}
		private set
		{
			_comparisonLoadingProgress = value;
			OnPropertyChanged("ComparisonLoadingProgress");
		}
	}

	public bool ShowOnlyDifferences
	{
		get
		{
			return _showOnlyDifferences;
		}
		set
		{
			if (_showOnlyDifferences != value)
			{
				_showOnlyDifferences = value;
				OnPropertyChanged("ShowOnlyDifferences");
				if (value)
				{
					CleanupResources3();
				}
				ResetState4();
			}
		}
	}

	public bool CanStartComparison
	{
		get
		{
			int selectedComparisonCount = SelectedComparisonCount;
			if (selectedComparisonCount >= 2 && selectedComparisonCount <= 3)
			{
				return !IsComparisonLoading;
			}
			return false;
		}
	}

	public int SelectedComparisonCount => ComparisonPoints.Count((ProfileModel profileModel43) => profileModel43.IsSelected);

	public string ComparisonSelectionCount => $"{SelectedComparisonCount}/{3}";

	public int ComparisonAddedCount => _comparisonAddedCount?.GetNumber() ?? 0;

	public int ComparisonRemovedCount => _comparisonAddedCount?.GetNumber2() ?? 0;

	public int ComparisonChangedCount => _comparisonAddedCount?.ChangedCount ?? 0;

	public RelayCommand EnterComparisonCommand => new RelayCommand(ExecuteEnterComparison, CanExecuteEnterComparison);

	public RelayCommand ExitComparisonCommand => new RelayCommand(ExecuteExitComparison);

	public RelayCommand StartComparisonCommand => new RelayCommand(ExecuteStartComparison, CanExecuteStartComparison);

	public RelayCommand SelectComparisonBaselineCommand => new RelayCommand(ExecuteSelectComparisonBaseline, CanExecuteSelectComparisonBaseline);

	public RelayCommand BackFromComparisonCommand => new RelayCommand(ExecuteBackFromComparison);

	public HistoryService2()
	{
		_localProfiles.CollectionChanged += OnNotifyCollectionChanged;
		_cloudProfiles.CollectionChanged += OnNotifyCollectionChanged;
		RunAction4();
	}

	public void Subscribe(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public void Unsubscribe(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	internal Task UpdateAsync3()
	{
		return UpdateAsync4();
	}

	private async Task UpdateAsync4()
	{
		Task task = RefreshWindowsRestorePointsAsync();
		await UpdateUiAsync();
		await DeserializeJsonAsync();
		await task;
	}

	public Task RefreshWindowsRestorePointsAsync()
	{
		if (_task == null || _task.IsCompleted)
		{
			_task = ResetStateAsync();
		}
		return _task;
	}

	private async Task ResetStateAsync()
	{
		IsWindowsRestoreLoading = true;
		try
		{
			CoreItem9 coreItem = await Task.Run(() => BackupHelper.GetCoreItem9());
			List<DescriptionModel2> list = ((!coreItem.GetFlag()) ? new List<DescriptionModel2>() : (await Task.Run(() => BackupHelper.QueryWmi())));
			IsSystemRestoreReady = coreItem.GetFlag();
			WindowsRestorePoints.Clear();
			foreach (DescriptionModel2 item in list)
			{
				WindowsRestorePoints.Add(new DescriptionModel8(item, this));
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to refresh Windows restore points", exception);
			IsSystemRestoreReady = false;
		}
		finally
		{
			IsWindowsRestoreLoading = false;
		}
	}

	internal async Task LaunchProcessAsync(uint value)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("WindowsRestoreConfirmText"), LocalizationService.GetString("WindowsRestoreConfirmTitle")))
		{
			RunActionString(LocalizationService.GetString("WindowsRestorePreparing"), Brushes.White);
			if (!(await Task.Run(() => BackupHelper.IsValidUInt32(value))))
			{
				RunActionString(LocalizationService.GetString("WindowsRestoreFailed"), VisualUtils.redColor);
				return;
			}
			Process.Start(new ProcessStartInfo("shutdown.exe", "/r /t 0")
			{
				UseShellExecute = false,
				CreateNoWindow = true
			});
		}
	}

	internal async Task ApplyUInt32Async(uint value)
	{
		if (ContextMenuSelectionWindow.Validate(LocalizationService.GetString("WindowsRestoreDeleteConfirmText"), LocalizationService.GetString("WindowsRestoreDeleteConfirmTitle")))
		{
			await UpdateAsyncString(LocalizationService.GetString("WindowsRestoreDeleting"), Brushes.White);
			bool flag = await Task.Run(() => BackupHelper.IsValidUInt322(value));
			await RefreshWindowsRestorePointsAsync();
			await UpdateAsyncString(LocalizationService.GetString(flag ? "WindowsRestoreDeleted" : "WindowsRestoreDeleteFailed"), flag ? VisualUtils.mainColor : VisualUtils.redColor);
			await Task.Delay(1500);
			await UpdateAsyncString(string.Empty, VisualUtils.mainColor);
		}
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("LocalCount");
		OnPropertyChanged("CloudCount");
		ResetState2();
	}

	public async Task<bool> ValidateAsync()
	{
		if (_isEnabled)
		{
			return false;
		}
		_isEnabled = true;
		int count = LocalProfiles.Count;
		try
		{
			if (!(await Task.Run(() => BackupService2.EnsureDirectoryAsync("BackUp"))))
			{
				return false;
			}
			await UpdateUiAsync();
			if (LocalProfiles.Count > count)
			{
				_eventHandler?.Invoke(this, EventArgs.Empty);
			}
			return true;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to create snapshot", exception);
			return false;
		}
		finally
		{
			_isEnabled = false;
		}
	}

	internal bool Validate2()
	{
		return LicenseStateStore.IsProActive();
	}

	public async void RunAction2()
	{
		await UpdateUiAsync();
	}

	internal async Task UpdateUiAsync()
	{
		List<HistoryService> list = await Task.Run(delegate
		{
			List<HistoryService> list2 = new List<HistoryService>();
			if (Directory.Exists(DisabledDevicesService.Text20))
			{
				string[] files = Directory.GetFiles(DisabledDevicesService.Text20, "*.buxz");
				for (int i = 0; i < files.Length; i++)
				{
					HistoryService item = new HistoryService(files[i], this);
					list2.Add(item);
				}
				list2 = list2.OrderByDescending((HistoryService historyService39) => DateTime.ParseExact(historyService39.DateCreated, "dd.MM.yyyy HH:mm", null)).ToList();
			}
			return list2;
		});
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			LocalProfiles = new ObservableCollection<HistoryService>(list);
			ResetState();
		});
	}

	public async void RunAction3()
	{
		await DeserializeJsonAsync();
	}

	internal async Task DeserializeJsonAsync()
	{
		if (!Validate2())
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				CloudProfiles.Clear();
				ResetState();
			});
			return;
		}
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpGetList", AppSettings.Stored.Key);
		if (!successModel.Success)
		{
			return;
		}
		List<KeyModel19> list = JsonConvert.DeserializeObject<List<KeyModel19>>(successModel.Message) ?? new List<KeyModel19>();
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			CloudProfiles.Clear();
			foreach (KeyModel19 item in list)
			{
				CloudProfiles.Add(new DeleteVisibilityModel(item, this));
			}
			ResetState();
		});
	}

	private void ResetState()
	{
		List<KeyModel19> list = CloudProfiles.Select((DeleteVisibilityModel deleteVisibili40) => deleteVisibili40.GetKeyModel19()).ToList();
		List<HistoryService> list2 = new List<HistoryService>();
		foreach (HistoryService historyService42 in LocalProfiles)
		{
			KeyModel19 keyModel1987 = list.FirstOrDefault((KeyModel19 keyModel1986) => Math.Abs((historyService42.GetDateTime().ToUniversalTime() - keyModel1986.CreationDate.ToUniversalTime()).TotalSeconds) < 1.0);
			historyService42.ApplyKeyModel19(keyModel1987);
			list2.Add(historyService42);
			if (keyModel1987 != null)
			{
				list.Remove(keyModel1987);
			}
		}
		list2.AddRange(list.Select(CreateHistoryService));
		list2 = list2.OrderByDescending((HistoryService historyService41) => historyService41.GetDateTime()).ToList();
		Profiles.Clear();
		foreach (HistoryService item in list2)
		{
			Profiles.Add(item);
		}
		OnPropertyChanged("Profiles");
		OnPropertyChanged("LocalCount");
		OnPropertyChanged("CloudCount");
	}

	private void RunActionString(string value, SolidColorBrush brush)
	{
		UpdateAsyncString(value, brush);
	}

	private Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			StatusText = string.Empty;
			StatusOpacity = 0.0;
			return Task.CompletedTask;
		}
		StatusColor = brush ?? Brushes.White;
		StatusText = value;
		StatusOpacity = 1.0;
		return Task.CompletedTask;
	}

	internal void SubscribeEventHandler(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler2;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler2, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	internal void UnsubscribeEventHandler(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler2;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler2, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	private void RunAction4()
	{
		ResetState2();
	}

	internal void EnterComparison()
	{
		if (CanEnterComparison)
		{
			ResetState2();
			CleanupResources();
			IsComparisonModeActive = true;
		}
	}

	internal void ExitComparison()
	{
		_cts?.Cancel();
		IsComparisonLoading = false;
		IsComparisonResultVisible = false;
		CleanupResources();
		IsComparisonModeActive = false;
	}

	private void CleanupResources()
	{
		foreach (ProfileModel comparisonPoint in ComparisonPoints)
		{
			comparisonPoint.SetIsSelected(enabled: false);
		}
		CleanupResources2();
	}

	internal void ResetState2()
	{
		Dictionary<string, bool> dictionary = ComparisonPoints.ToDictionary((ProfileModel profileModel44) => profileModel44.Identity, (ProfileModel profileModel45) => profileModel45.IsSelected, StringComparer.OrdinalIgnoreCase);
		ComparisonPoints.Clear();
		ProfileModel profileModel46 = new ProfileModel(this, null, flag2: true);
		if (dictionary.TryGetValue(profileModel46.Identity, out var value))
		{
			profileModel46.SetIsSelected(value);
		}
		ComparisonPoints.Add(profileModel46);
		foreach (HistoryService item in LocalProfiles.OrderBy((HistoryService historyService46) => historyService46.GetDateTime()))
		{
			ProfileModel profileModel47 = new ProfileModel(this, item, flag2: false);
			if (dictionary.TryGetValue(profileModel47.Identity, out var value2))
			{
				profileModel47.SetIsSelected(value2);
			}
			ComparisonPoints.Add(profileModel47);
		}
		CleanupResources2();
		OnPropertyChanged("CanEnterComparison");
		OnPropertyChanged("EnterComparisonCommand");
	}

	internal void ApplyProfileModel(ProfileModel profileModel)
	{
		if (profileModel == null || !profileModel.CanSelect || IsComparisonLoading)
		{
			return;
		}
		if (profileModel.IsSelected)
		{
			profileModel.SetIsSelected(enabled: false);
		}
		else
		{
			if (SelectedComparisonCount >= 3)
			{
				return;
			}
			profileModel.SetIsSelected(enabled: true);
		}
		CleanupResources2();
	}

	private void CleanupResources2()
	{
		OnPropertyChanged("SelectedComparisonCount");
		OnPropertyChanged("ComparisonSelectionCount");
		OnPropertyChanged("CanStartComparison");
		foreach (ProfileModel comparisonPoint in ComparisonPoints)
		{
			comparisonPoint.RunAction2();
		}
		CommandManager.InvalidateRequerySuggested();
	}

	internal int CalculateValue(ProfileModel profileModel)
	{
		return ComparisonPoints.Where((ProfileModel profileModel47) => profileModel47.IsSelected).OrderBy((ProfileModel profileModel48) => (!profileModel48.IsCurrent) ? profileModel48.CreationDate : DateTime.MaxValue).ToList()
			.IndexOf(profileModel) + 1;
	}

	private async Task StartComparisonAsync()
	{
		List<ProfileModel> list2 = ComparisonPoints.Where((ProfileModel profileModel49) => profileModel49.IsSelected).ToList();
		int count = list2.Count;
		bool flag = ((count < 2 || count > 3) ? true : false);
		if (flag || IsComparisonLoading)
		{
			return;
		}
		_cts?.Cancel();
		_cts?.Dispose();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		IsComparisonResultVisible = false;
		IsComparisonLoading = true;
		ComparisonLoadingProgress = 0.0;
		ComparisonLoadingText = LocalizationService.GetString("HistoryPreparingComparison");
		try
		{
			List<CapturedAtModel> list = list2.Where((ProfileModel profileModel50) => !profileModel50.IsCurrent).Select((ProfileModel profileModel51) => profileModel51.Profile?.GetCapturedAtModel()).Where((CapturedAtModel capturedAtMode52) => capturedAtMode52 != null)
				.ToList();
			if (list2.Any((ProfileModel profileModel53) => profileModel53.IsCurrent))
			{
				CapturedAtModel capturedAtModel = await BackupService2.ResolveCapturedAtModelAsync(new Progress<TotalRecord>(ApplyTotalRecord), token);
				capturedAtModel.Name = LocalizationService.GetString("HistoryCurrent");
				list.Add(capturedAtModel);
			}
			token.ThrowIfCancellationRequested();
			ComparisonLoadingText = LocalizationService.GetString("HistoryBuildingTable");
			_readOnlyDictionary = await ResolveReadOnlyDictionaryAsync(token);
			_list = list;
			_comparisonAddedCount = await Task.Run(() => BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryHelper.ResolveRowsModel2(list), token);
			_readOnlyDictionary2 = await ResolveReadOnlyDictionaryAsyncRowsModel2(_comparisonAddedCount, list.Any((CapturedAtModel capturedAtMode54) => capturedAtMode54.IsCurrent), token);
			ResetState3();
			OnPropertyChanged("ComparisonAddedCount");
			OnPropertyChanged("ComparisonRemovedCount");
			OnPropertyChanged("ComparisonChangedCount");
			_cache.Clear();
			ResetState4();
			ComparisonLoadingProgress = 100.0;
			IsComparisonLoading = false;
			IsComparisonResultVisible = true;
			_eventHandler2?.Invoke(this, EventArgs.Empty);
		}
		catch (OperationCanceledException)
		{
			IsComparisonLoading = false;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[History] Failed to build snapshot comparison", exception);
			ComparisonLoadingText = LocalizationService.GetString("HistoryComparisonFailed");
			await Task.Delay(1500);
			IsComparisonLoading = false;
		}
	}

	private async Task SelectComparisonBaselineAsync(CapturedAtModel capturedAtModel)
	{
		if (capturedAtModel == null || _list == null || _isEnabled2)
		{
			return;
		}
		_isEnabled2 = true;
		try
		{
			foreach (CapturedAtModel item in _list)
			{
				item.IsBaseline = item == capturedAtModel;
			}
			_comparisonAddedCount = await Task.Run((Func<RowsModel2>)GetRowsModel2, _cts?.Token ?? CancellationToken.None);
			OnPropertyChanged("ComparisonAddedCount");
			OnPropertyChanged("ComparisonRemovedCount");
			OnPropertyChanged("ComparisonChangedCount");
			_cache.Clear();
			ResetState4();
			OnPropertyChanged("SelectComparisonBaselineCommand");
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.Error("[History] Failed to change comparison baseline", exception);
		}
		finally
		{
			_isEnabled2 = false;
			OnPropertyChanged("SelectComparisonBaselineCommand");
		}
	}

	private void ResetState3()
	{
		ComparisonHeaders.Clear();
		IEnumerable<CapturedAtModel> enumerable = _comparisonAddedCount?.GetList();
		foreach (CapturedAtModel item in enumerable ?? Enumerable.Empty<CapturedAtModel>())
		{
			ComparisonHeaders.Add(item);
		}
	}

	private void ResetState4()
	{
		if (_comparisonAddedCount?.Rows == null)
		{
			HistoryElements.Clear();
			return;
		}
		List<BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService> list = BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryHelper.ResolveSectionKeyModel(_comparisonAddedCount.Rows, ShowOnlyDifferences).Select(ResolveHistoryService).ToList();
		ApplyHistoryService(list);
		HashSet<BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService> hashSet = new HashSet<BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService>(list);
		for (int num = HistoryElements.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(HistoryElements[num]))
			{
				HistoryElements.RemoveAt(num);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService historyService = list[i];
			if (i >= HistoryElements.Count || HistoryElements[i] != historyService)
			{
				int num2 = HistoryElements.IndexOf(historyService);
				if (num2 >= 0)
				{
					HistoryElements.Move(num2, i);
				}
				else
				{
					HistoryElements.Insert(i, historyService);
				}
			}
		}
	}

	private void CleanupResources3()
	{
		foreach (SectionKeyModel item in _comparisonAddedCount?.Rows.Where((SectionKeyModel sectionKeyMode55) => sectionKeyMode55.IsHeader) ?? Enumerable.Empty<SectionKeyModel>())
		{
			item.IsExpanded = true;
			if (_cache.TryGetValue(item, out var value))
			{
				value.RunAction2();
			}
		}
	}

	internal static void ApplyHistoryService(IReadOnlyList<BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService> items)
	{
		if (items == null)
		{
			return;
		}
		for (int i = 0; i < items.Count; i++)
		{
			BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService historyService = items[i];
			if (historyService == null || historyService.IsHeader)
			{
				historyService?.RunActionBoolean(enabled: false, flag: false);
				continue;
			}
			BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService historyService2 = ((i > 0) ? items[i - 1] : null);
			BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService historyService3 = ((i + 1 < items.Count) ? items[i + 1] : null);
			bool enabled = historyService2 == null || historyService2.IsHeader || !string.Equals(historyService2.GetText(), historyService.GetText(), StringComparison.Ordinal);
			bool flag = historyService3 == null || historyService3.IsHeader || !string.Equals(historyService3.GetText(), historyService.GetText(), StringComparison.Ordinal);
			historyService.RunActionBoolean(enabled, flag);
		}
	}

	private BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService ResolveHistoryService(SectionKeyModel sectionKeyModel)
	{
		if (_cache.TryGetValue(sectionKeyModel, out var value))
		{
			return value;
		}
		value = new BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService(sectionKeyModel, ApplySectionKeyModel, _readOnlyDictionary, _readOnlyDictionary2);
		_cache.Add(sectionKeyModel, value);
		return value;
	}

	private static async Task<IReadOnlyDictionary<string, MaterialIconKind>> ResolveReadOnlyDictionaryAsync(CancellationToken cancellationToken)
	{
		try
		{
			List<JsonTweakModel> source = await TweaksResourceLoader.ResolveListAsync(enabled: false);
			cancellationToken.ThrowIfCancellationRequested();
			return source.Where((JsonTweakModel jsonTweakModel56) => !string.IsNullOrWhiteSpace(jsonTweakModel56.GetText2())).GroupBy((JsonTweakModel jsonTweakModel57) => jsonTweakModel57.GetText2(), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, JsonTweakModel> grouping58) => grouping58.Key, (IGrouping<string, JsonTweakModel> grouping59) => NotRecommendedForYourPCService.GetInstance().ResolveMaterialIconKind(grouping59.First().GetText3()), StringComparer.OrdinalIgnoreCase);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[History] Failed to load JSON tweak icons", exception);
			return new Dictionary<string, MaterialIconKind>(StringComparer.OrdinalIgnoreCase);
		}
	}

	private static async Task<IReadOnlyDictionary<string, string>> ResolveReadOnlyDictionaryAsyncRowsModel2(RowsModel2 rowsModel2, bool flag, CancellationToken cancellationToken)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = rowsModel2.Rows.Where((SectionKeyModel sectionKeyMode60) => !sectionKeyMode60.IsHeader && sectionKeyMode60.SectionKey == "InstalledPrograms").Select((SectionKeyModel sectionKeyMode61) => sectionKeyMode61.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
		try
		{
			foreach (StableIdModel item in await Task.Run((Func<List<StableIdModel>>)BackgroundProcessesService.GetStableIdModel, cancellationToken))
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (hashSet.Contains(item.DisplayName) && !ValidateString(item.DisplayIcon))
				{
					string text = WindowsPathHelper.FormatText(item.DisplayIcon);
					if (File.Exists(text) && BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService.ValidateString(text))
					{
						dictionary[BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService.FormatText2("InstalledPrograms", item.DisplayName)] = text;
					}
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[History] Failed to resolve installed program icons", exception);
		}
		try
		{
			List<PowerShellUtilsHelper.NameItem> items = await Task.Run((Func<List<PowerShellUtilsHelper.NameItem>>)TaskManager.GetInstance().GetNameItem2, cancellationToken);
			foreach (SectionKeyModel item2 in rowsModel2.Rows.Where((SectionKeyModel sectionKeyMode62) => !sectionKeyMode62.IsHeader && (sectionKeyMode62.SectionKey == "InstalledPrograms" || sectionKeyMode62.SectionKey == "BoosterX.Appx") && !string.IsNullOrWhiteSpace(sectionKeyMode62.IconKey)))
			{
				cancellationToken.ThrowIfCancellationRequested();
				string[] source = item2.IconKey.Split('|');
				string text2 = CoreUtility8.FormatTextNameItem(CoreUtility8.ResolveNameItem(items, source.ElementAtOrDefault(0), source.ElementAtOrDefault(1), source.ElementAtOrDefault(2)));
				if (File.Exists(text2) && BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService.ValidateString(text2))
				{
					dictionary[BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService.FormatText2(item2.SectionKey, item2.Name)] = text2;
				}
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("[History] Failed to resolve AppX icons", exception2);
		}
		if (flag)
		{
			HashSet<string> _set = rowsModel2.Rows.Where((SectionKeyModel sectionKeyMode63) => !sectionKeyMode63.IsHeader && sectionKeyMode63.SectionKey == "RunningProcesses").Select((SectionKeyModel sectionKeyMode64) => sectionKeyMode64.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, string> item3 in await Task.Run(() => ResolveDictionary(_set), cancellationToken))
			{
				dictionary[BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService.FormatText2("RunningProcesses", item3.Key)] = item3.Value;
			}
		}
		return dictionary;
	}

	private static bool ValidateString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.IndexOf("%1", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return value.IndexOf("%*", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static Dictionary<string, string> ResolveDictionary(ISet<string> set)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		int num = 0;
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				try
				{
					string text = (process.ProcessName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? process.ProcessName : (process.ProcessName + ".exe"));
					if (set.Contains(text))
					{
						string text2 = process.MainModule?.FileName;
						if (File.Exists(text2) && BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryService.ValidateString(text2))
						{
							dictionary[text] = text2;
						}
					}
				}
				catch (Win32Exception)
				{
					num++;
				}
				catch (InvalidOperationException)
				{
					num++;
				}
			}
		}
		if (num > 0)
		{
			AppLogger.Debug($"[History] Skipped {num} protected or exited processes while resolving icons");
		}
		return dictionary;
	}

	private void ApplySectionKeyModel(SectionKeyModel sectionKeyModel)
	{
		if (sectionKeyModel != null && sectionKeyModel.IsHeader)
		{
			sectionKeyModel.IsExpanded = !sectionKeyModel.IsExpanded;
			ResetState4();
		}
	}

	private async void ExecuteRefreshWindowsRestorePoints(object value)
	{
		await RefreshWindowsRestorePointsAsync();
	}

	private async void ExecuteCreateWindowsRestorePoint(object value)
	{
		if (IsWindowsRestoreLoading || !IsSystemRestoreReady)
		{
			return;
		}
		IsWindowsRestoreLoading = true;
		bool flag = false;
		try
		{
			await UpdateAsyncString(LocalizationService.GetString("WindowsRestorePointCreating"), Brushes.White);
			flag = await Task.Run(() => BackupService2.WriteRegistryValue("BoosterX_Recovery"));
			if (flag)
			{
				AppLogger.Info("[BackUp] Windows restore point BoosterX_Recovery was created");
			}
			else
			{
				AppLogger.Warn("[BackUp] Windows restore point BoosterX_Recovery was not created");
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to create a Windows restore point", exception);
		}
		finally
		{
			IsWindowsRestoreLoading = false;
		}
		await RefreshWindowsRestorePointsAsync();
		await UpdateAsyncString(LocalizationService.GetString(flag ? "WindowsRestorePointCreated" : "WindowsRestorePointCreateFailed"), flag ? VisualUtils.mainColor : VisualUtils.redColor);
		await Task.Delay(1500);
		await UpdateAsyncString(string.Empty, VisualUtils.mainColor);
	}

	private async void ExecuteEnableWindowsSystemRestore(object value)
	{
		if (IsWindowsRestoreLoading)
		{
			return;
		}
		IsWindowsRestoreLoading = true;
		try
		{
			await UpdateAsyncString(LocalizationService.GetString("WindowsRestoreConfiguring"), Brushes.White);
			bool flag = await Task.Run(() => BackupHelper.Enable());
			RunActionString(LocalizationService.GetString(flag ? "WindowsRestoreEnabled" : "WindowsRestoreEnableFailed"), flag ? VisualUtils.mainColor : VisualUtils.redColor);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to enable Windows System Restore", exception);
			RunActionString(LocalizationService.GetString("WindowsRestoreEnableFailed"), VisualUtils.redColor);
		}
		finally
		{
			IsWindowsRestoreLoading = false;
		}
		await RefreshWindowsRestorePointsAsync();
		await Task.Delay(1500);
		await UpdateAsyncString(string.Empty, VisualUtils.mainColor);
	}

	private async void ExecuteTakeSnapshotCmd(object value)
	{
		if (!_isEnabled)
		{
			RunActionString(LocalizationService.GetString("CreatingProfile"), Brushes.White);
			bool flag = await ValidateAsync();
			RunActionString(LocalizationService.GetString(flag ? "storexins7" : "unknownerror"), flag ? VisualUtils.mainColor : VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
	}

	private void ExecuteImportFileCmd(object value)
	{
		Task.Run((Func<Task>)DeletePathAsync);
	}

	private async Task DeletePathAsync()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "BoosterX Profiles (*.buxz) | *.buxz",
			CheckFileExists = true,
			CheckPathExists = true
		};
		if (!openFileDialog.ShowDialog().Value || !openFileDialog.FileName.EndsWith(".buxz"))
		{
			return;
		}
		string text = Path.Combine(DisabledDevicesService.Text20, Path.GetFileName(openFileDialog.FileName));
		string text2 = ByteHelper2.FormatText(openFileDialog.FileName);
		string text3 = ByteHelper2.FormatText(text);
		if (!File.Exists(text) && !File.Exists(text3))
		{
			try
			{
				if (!ByteHelper2.ResolveDictionary(openFileDialog.FileName).TryGetValue("BOOSTER.bux", out var value))
				{
					throw new InvalidDataException("Backup entry BOOSTER.bux is missing.");
				}
				BackupService.ResolveDateTimeManager3(value);
				if (File.Exists(text2))
				{
					ByteHelper2.ResolveDictionary(text2);
				}
				File.Copy(openFileDialog.FileName, text);
				if (File.Exists(text2))
				{
					File.Copy(text2, text3);
				}
			}
			catch (Exception ex)
			{
				File.Delete(text);
				File.Delete(text3);
				AppLogger.LogError(ex.Message);
				RunActionString(LocalizationService.GetString("unknownerror"), VisualUtils.redColor);
				await Task.Delay(1500);
				RunActionString(string.Empty, VisualUtils.mainColor);
				return;
			}
			RunAction2();
			RunActionString(LocalizationService.GetString("storexins7"), VisualUtils.mainColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
		else
		{
			RunActionString(LocalizationService.GetString("FileExists"), VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
	}

	private async void ExecuteUpdate(object value)
	{
		await UpdateUiAsync();
		await DeserializeJsonAsync();
	}

	private async void ExecuteImportFromKey(object value)
	{
		if (!Validate2())
		{
			RunActionString(LocalizationService.GetString("prorequired"), VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
		else
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				NavigationService.GetInstance().Navigate<ImportFromKeyPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			});
		}
	}

	private HistoryService CreateHistoryService(KeyModel19 keyModel19)
	{
		return new HistoryService(keyModel19, this);
	}

	private void ExecuteEnterComparison(object value)
	{
		EnterComparison();
	}

	private bool CanExecuteEnterComparison(object value)
	{
		return CanEnterComparison;
	}

	private void ExecuteExitComparison(object value)
	{
		ExitComparison();
	}

	private async void ExecuteStartComparison(object value)
	{
		await StartComparisonAsync();
	}

	private bool CanExecuteStartComparison(object value)
	{
		return CanStartComparison;
	}

	private async void ExecuteSelectComparisonBaseline(object value)
	{
		await SelectComparisonBaselineAsync(value as CapturedAtModel);
	}

	private bool CanExecuteSelectComparisonBaseline(object value)
	{
		if (!_isEnabled2)
		{
			return !IsComparisonLoading;
		}
		return false;
	}

	private void ApplyTotalRecord(TotalRecord totalRecord)
	{
		ComparisonLoadingText = LocalizationService.GetString("HistoryCollecting") + " " + totalRecord.GetText();
		ComparisonLoadingProgress = ((totalRecord.Total <= 0) ? 0.0 : ((double)totalRecord.GetNumber() * 100.0 / (double)totalRecord.Total));
	}

	private RowsModel2 GetRowsModel2()
	{
		return BoosterX.Modules.Tweaking.Modules.Nvidia.HistoryHelper.ResolveRowsModel2(_list);
	}

	private void ExecuteBackFromComparison(object value)
	{
		_cts?.Cancel();
		IsComparisonLoading = false;
		IsComparisonResultVisible = false;
	}
}
