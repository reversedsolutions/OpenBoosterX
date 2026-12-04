using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXWARNService2 : ObservableViewModelBase
{
	internal sealed class SubEntry
	{
		private readonly CancellationTokenSource _cancellationTokenSource;

		private Task _task;

		internal SubEntry(CancellationTokenSource cancellationTokenSource)
		{
			_cancellationTokenSource = cancellationTokenSource;
		}

		internal CancellationTokenSource GetCancellationTokenSource()
		{
			return _cancellationTokenSource;
		}

		internal Task GetTask()
		{
			return _task;
		}

		internal void SetTask(Task task)
		{
			_task = task;
		}
	}

	private readonly IStoreXWARN _storeXWARN;

	private readonly IStoreX _storeX;

	private readonly IBoosterXService10 _boosterXService10;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(6, 6);

	private readonly Dictionary<string, StoreXWARNViewModel> _cache = new Dictionary<string, StoreXWARNViewModel>(StringComparer.OrdinalIgnoreCase);

	private bool _isEnabled = true;

	private readonly object _syncRoot = new object();

	private SubEntry _subEntry;

	private CancellationTokenSource _cts;

	private CancellationTokenSource _cts2;

	private CancellationTokenSource _cts3;

	private CancellationTokenSource _cts4;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	private readonly string _name;

	private readonly string _name2;

	private readonly string _name3;

	private List<AppXPackage> _list = new List<AppXPackage>();

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Microsoft.SecHealthUI_8wekyb3d8bbwe", "Microsoft.Winget.Source_8wekyb3d8bbwe", "Microsoft.Winget.Fonts.Source_8wekyb3d8bbwe" };

	private ObservableCollection<StoreXWARNViewModel> _appXVMs = new ObservableCollection<StoreXWARNViewModel>();

	private ObservableCollection<StoreXWARNViewModel> _installQueue = new ObservableCollection<StoreXWARNViewModel>();

	private ObservableCollection<AppXPackage> _searchSuggestions = new ObservableCollection<AppXPackage>();

	private bool _appXListIsEnabled = true;

	private bool _isSearchInProgress;

	private bool _isInstallationInProgress;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = Brushes.White;

	private double _statusOpacity;

	private string _installButtonContent = LocalizationService.GetString("install");

	private bool _installButtonIsChecked;

	private string _installStatusText = string.Empty;

	private SolidColorBrush _installStatusColor = Brushes.White;

	private double _installStatusOpacity;

	private double _progressValue;

	private string _progressText = string.Empty;

	private double _progressOpacity;

	private Visibility _progressVisibility = Visibility.Collapsed;

	private string _selectedStoreSection;

	private string _searchText = LocalizationService.GetString("SearchAllStore");

	private bool _isSearchSuggestionsOpen;

	private RelayCommand _searchCommand;

	private RelayCommand _selectSuggestionCommand;

	private RelayCommand _goBackCommand;

	public ObservableCollection<StoreXWARNViewModel> AppXVMs
	{
		get
		{
			return _appXVMs;
		}
		set
		{
			_appXVMs = value;
			OnPropertyChanged("AppXVMs");
		}
	}

	public ObservableCollection<StoreXWARNViewModel> InstallQueue
	{
		get
		{
			return _installQueue;
		}
		set
		{
			_installQueue = value;
			OnPropertyChanged("InstallQueue");
		}
	}

	public ObservableCollection<AppXPackage> SearchSuggestions
	{
		get
		{
			return _searchSuggestions;
		}
		set
		{
			_searchSuggestions = value;
			OnPropertyChanged("SearchSuggestions");
		}
	}

	public ObservableCollection<string> StoreSections { get; } = new ObservableCollection<string>();


	public bool AppXListIsEnabled
	{
		get
		{
			return _appXListIsEnabled;
		}
		set
		{
			_appXListIsEnabled = value;
			OnPropertyChanged("AppXListIsEnabled");
		}
	}

	public bool IsSearchInProgress
	{
		get
		{
			return _isSearchInProgress;
		}
		set
		{
			_isSearchInProgress = value;
			OnPropertyChanged("IsSearchInProgress");
		}
	}

	public bool IsInstallationInProgress
	{
		get
		{
			return _isInstallationInProgress;
		}
		set
		{
			_isInstallationInProgress = value;
			OnPropertyChanged("IsInstallationInProgress");
		}
	}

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

	public string InstallButtonContent
	{
		get
		{
			return _installButtonContent;
		}
		set
		{
			_installButtonContent = value;
			OnPropertyChanged("InstallButtonContent");
		}
	}

	public bool InstallButtonIsChecked
	{
		get
		{
			return _installButtonIsChecked;
		}
		set
		{
			_installButtonIsChecked = value;
			OnPropertyChanged("InstallButtonIsChecked");
			if (!_isEnabled3)
			{
				UpdateAsyncBoolean(value);
			}
		}
	}

	public string InstallStatusText
	{
		get
		{
			return _installStatusText;
		}
		set
		{
			_installStatusText = value;
			OnPropertyChanged("InstallStatusText");
		}
	}

	public SolidColorBrush InstallStatusColor
	{
		get
		{
			return _installStatusColor;
		}
		set
		{
			_installStatusColor = value;
			OnPropertyChanged("InstallStatusColor");
		}
	}

	public double InstallStatusOpacity
	{
		get
		{
			return _installStatusOpacity;
		}
		set
		{
			_installStatusOpacity = value;
			OnPropertyChanged("InstallStatusOpacity");
		}
	}

	public double ProgressValue
	{
		get
		{
			return _progressValue;
		}
		set
		{
			_progressValue = value;
			OnPropertyChanged("ProgressValue");
		}
	}

	public string ProgressText
	{
		get
		{
			return _progressText;
		}
		set
		{
			_progressText = value;
			OnPropertyChanged("ProgressText");
		}
	}

	public double ProgressOpacity
	{
		get
		{
			return _progressOpacity;
		}
		set
		{
			_progressOpacity = value;
			OnPropertyChanged("ProgressOpacity");
		}
	}

	public Visibility ProgressVisibility
	{
		get
		{
			return _progressVisibility;
		}
		set
		{
			_progressVisibility = value;
			OnPropertyChanged("ProgressVisibility");
		}
	}

	public string SelectedStoreSection
	{
		get
		{
			return _selectedStoreSection;
		}
		set
		{
			if (!string.Equals(_selectedStoreSection, value, StringComparison.Ordinal))
			{
				_selectedStoreSection = value;
				OnPropertyChanged("SelectedStoreSection");
				if (!_isEnabled4)
				{
					CancelOperationAsync(value);
				}
			}
		}
	}

	public string SearchText
	{
		get
		{
			return _searchText;
		}
		set
		{
			if (!string.Equals(_searchText, value, StringComparison.Ordinal))
			{
				_searchText = value;
				OnPropertyChanged("SearchText");
				if (!_isEnabled2)
				{
					UpdateUiAsync(value);
				}
			}
		}
	}

	public bool IsSearchSuggestionsOpen
	{
		get
		{
			return _isSearchSuggestionsOpen;
		}
		set
		{
			_isSearchSuggestionsOpen = value;
			OnPropertyChanged("IsSearchSuggestionsOpen");
		}
	}

	public ICommand SearchCommand => _searchCommand ?? (_searchCommand = new RelayCommand(ExecuteSearch));

	public ICommand SelectSuggestionCommand => _selectSuggestionCommand ?? (_selectSuggestionCommand = new RelayCommand(ExecuteSelectSuggestion));

	public ICommand GoBackCommand => _goBackCommand ?? (_goBackCommand = new RelayCommand(delegate
	{
		NavigationService.GetInstance().Navigate<AppfeaturesPage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}));

	public StoreXWARNService2()
		: this(IStoreXWARN2Helper.GetIStoreXWARN(), IStoreXWARN2Helper.GetIStoreX(), IStoreXWARN2Helper.GetIBoosterXService10())
	{
	}

	public StoreXWARNService2(IStoreXWARN storeXWARN, IStoreX storeX, IBoosterXService10 boosterXService10)
		: this(storeXWARN, storeX, boosterXService10, flag3: true)
	{
	}

	internal StoreXWARNService2(IStoreXWARN storeXWARN, IStoreX storeX, IBoosterXService10 boosterXService10, bool flag3)
	{
		_storeXWARN = storeXWARN ?? throw new ArgumentNullException("searchService");
		_storeX = storeX ?? throw new ArgumentNullException("installationCoordinator");
		_boosterXService10 = boosterXService10 ?? throw new ArgumentNullException("serviceManager");
		InstallButtonContent = LocalizationService.GetString("install");
		_name = LocalizationService.GetString("StoreXInstalledSection");
		_name2 = LocalizationService.GetString("FromMicrosoft");
		_name3 = LocalizationService.GetString("StoreXSearchResultsSection");
		StoreSections.Add(_name);
		StoreSections.Add(_name2);
		_selectedStoreSection = _name;
		if (flag3)
		{
			CancelOperationAsync2();
		}
	}

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text23, "installed-store-apps-v2.json");
	}

	private async Task SearchAsync()
	{
		string text = SearchText?.Trim();
		if (text == LocalizationService.GetString("SearchAllStore") || string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		CancelOperation();
		_cts4?.Cancel();
		CancellationTokenSource cancellationTokenSource = CancelOperationCancellationTokenSource(ref _cts2);
		IsSearchInProgress = true;
		RunActionString(LocalizationService.GetString("Searching"), VisualUtils.mainColor, 1.0);
		try
		{
			PackagesModel2 packagesModel = await _storeXWARN.ResolvePackagesModel2Async(text, null, cancellationTokenSource.Token);
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			_list = packagesModel.Packages.ToList();
			await UpdateUiAsyncAppXPackage(_list, flag: false, flag2: true, flag3: true);
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			SetSelectedStoreSection(_name3);
			RunActionString(packagesModel.HasResults ? LocalizationService.GetString("FoundFromQuery") : LocalizationService.GetString("notfoundapp"), packagesModel.HasResults ? Brushes.White : VisualUtils.mainColor, 1.0);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] SearchAsync failed", exception);
			RunActionString(LocalizationService.GetString("storexerror2"), VisualUtils.redColor, 1.0);
		}
		finally
		{
			if (_cts2 == cancellationTokenSource)
			{
				IsSearchInProgress = false;
			}
		}
	}

	private async Task UpdateUiAsync(string value)
	{
		CancellationTokenSource cancellationTokenSource = CancelOperationCancellationTokenSource(ref _cts);
		string text = value?.Trim();
		if (string.IsNullOrWhiteSpace(text) || text == LocalizationService.GetString("SearchAllStore") || text.Length < 4)
		{
			CancelOperation();
			return;
		}
		try
		{
			await Task.Delay(200, cancellationTokenSource.Token);
			PackagesModel2 packagesModel2 = await _storeXWARN.ResolvePackagesModel2Async2(text, 8, cancellationTokenSource.Token);
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				SearchSuggestions.Clear();
				foreach (AppXPackage package in packagesModel2.Packages)
				{
					SearchSuggestions.Add(package);
				}
				IsSearchSuggestionsOpen = SearchSuggestions.Count > 0;
			});
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Autocomplete search failed", exception);
			CancelOperation();
		}
	}

	private async Task SelectSuggestionAsync(AppXPackage appXPackage)
	{
		if (appXPackage != null)
		{
			_cts2?.Cancel();
			_isEnabled2 = true;
			try
			{
				SearchText = appXPackage.Name;
			}
			finally
			{
				_isEnabled2 = false;
			}
			CancelOperation();
			_cts4?.Cancel();
			RunActionString(LocalizationService.GetString("FoundFromQuery"), Brushes.White, 1.0);
			_list = new List<AppXPackage> { appXPackage };
			await UpdateUiAsyncAppXPackage(_list, flag: true, flag2: true, flag3: true);
			SetSelectedStoreSection(_name3);
		}
	}

	private void CancelOperation()
	{
		_cts?.Cancel();
		IsSearchSuggestionsOpen = false;
		SearchSuggestions.Clear();
	}

	private async Task CancelOperationAsync(string value)
	{
		if (string.Equals(value, _name, StringComparison.Ordinal))
		{
			await CancelOperationAsync2();
		}
		else if (string.Equals(value, _name2, StringComparison.Ordinal))
		{
			await CancelOperationAsync3();
		}
		else if (string.Equals(value, _name3, StringComparison.Ordinal))
		{
			_cts4?.Cancel();
			RunActionString((_list.Count > 0) ? LocalizationService.GetString("FoundFromQuery") : LocalizationService.GetString("notfoundapp"), (_list.Count > 0) ? Brushes.White : VisualUtils.mainColor, 1.0);
			await UpdateUiAsyncAppXPackage(_list, flag: false, flag2: true, flag3: true);
		}
	}

	private void SetSelectedStoreSection(string value)
	{
		if (!StoreSections.Contains(value))
		{
			StoreSections.Add(value);
		}
		_isEnabled4 = true;
		try
		{
			SelectedStoreSection = value;
		}
		finally
		{
			_isEnabled4 = false;
		}
	}

	private async Task CancelOperationAsync2()
	{
		_cts2?.Cancel();
		CancelOperation();
		CancellationTokenSource cancellationTokenSource = CancelOperationCancellationTokenSource(ref _cts4);
		RunActionString(_name, Brushes.White, 1.0);
		try
		{
			List<AppXPackage> items = await Task.Run((Func<List<AppXPackage>>)ReadFile, cancellationTokenSource.Token);
			cancellationTokenSource.Token.ThrowIfCancellationRequested();
			await UpdateUiAsyncAppXPackage(items, flag: false, flag2: false, flag3: true);
			await UpdateUiAsyncReadOnlyCollection(items, cancellationTokenSource.Token);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to load installed applications", exception);
			RunActionString(LocalizationService.GetString("storexerror2"), VisualUtils.redColor, 1.0);
		}
	}

	private async Task UpdateUiAsyncReadOnlyCollection(IReadOnlyCollection<AppXPackage> items, CancellationToken cancellationToken)
	{
		await TaskManager.GetInstance().UpdateAsync(enabled: false);
		cancellationToken.ThrowIfCancellationRequested();
		List<PowerShellUtilsHelper.NameItem> list3 = ResolveNameItem(TaskManager.GetInstance().GetNameItem3());
		if (list3.Count == 0)
		{
			ApplyStoreXWARNViewModel(AppXVMs, Array.Empty<StoreXWARNViewModel>());
			await Task.Run(delegate
			{
				WriteFile((IReadOnlyCollection<AppXPackage>)(object)Array.Empty<AppXPackage>());
			}, cancellationToken);
			return;
		}
		Dictionary<string, AppXPackage> dictionary = items.Where((AppXPackage appXPackage44) => !string.IsNullOrWhiteSpace(appXPackage44.PackageFamilyName)).GroupBy((AppXPackage appXPackage45) => appXPackage45.PackageFamilyName, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, AppXPackage> grouping46) => grouping46.Key, (IGrouping<string, AppXPackage> grouping47) => grouping47.First(), StringComparer.OrdinalIgnoreCase);
		Dictionary<string, AppXPackage> cache = new Dictionary<string, AppXPackage>(StringComparer.OrdinalIgnoreCase);
		List<StoreXWARNViewModel> list = new List<StoreXWARNViewModel>();
		List<(PowerShellUtilsHelper.NameItem, StoreXWARNViewModel)> list4 = new List<(PowerShellUtilsHelper.NameItem, StoreXWARNViewModel)>();
		foreach (PowerShellUtilsHelper.NameItem item in list3)
		{
			if (dictionary.TryGetValue(item.GetText4(), out var value) && value.HasCatalogDetails)
			{
				ApplyAppXPackage(value, item);
				cache[item.GetText4()] = value;
				list.Add(ResolveStoreXWARNViewModel(value));
				continue;
			}
			AppXPackage appXPackage51 = ResolveAppXPackage(item);
			cache[item.GetText4()] = appXPackage51;
			StoreXWARNViewModel storeXWARNViewModel = ResolveStoreXWARNViewModel(appXPackage51);
			storeXWARNViewModel.Information = LocalizationService.GetString("Installed");
			list.Add(storeXWARNViewModel);
			list4.Add((item, storeXWARNViewModel));
		}
		if (string.Equals(SelectedStoreSection, _name, StringComparison.Ordinal))
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				cancellationToken.ThrowIfCancellationRequested();
				ApplyStoreXWARNViewModel(AppXVMs, list);
			});
			foreach (StoreXWARNViewModel item2 in list.Except(list4.Select(((PowerShellUtilsHelper.NameItem, StoreXWARNViewModel) valueTuple48) => valueTuple48.Item2)))
			{
				RunSynchronizedAsyncStoreXWARNViewModel(item2, cancellationToken);
			}
		}
		foreach (AppXPackage item3 in (await Task.WhenAll(list4.Select(((PowerShellUtilsHelper.NameItem, StoreXWARNViewModel) valueTuple25) => UpdateUiAsyncNameItem(valueTuple25.Item1, valueTuple25.Item2, cancellationToken)))).Where((AppXPackage appXPackage49) => appXPackage49 != null))
		{
			cache[item3.PackageFamilyName] = item3;
		}
		AppXPackage value2;
		List<AppXPackage> list2 = list3.Select((PowerShellUtilsHelper.NameItem nameItem26) => (!cache.TryGetValue(nameItem26.GetText4(), out value2)) ? null : value2).Where((AppXPackage appXPackage50) => appXPackage50 != null).ToList();
		await Task.Run(delegate
		{
			WriteFile(list2);
		}, cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		string.Equals(SelectedStoreSection, _name, StringComparison.Ordinal);
	}

	private async Task<AppXPackage> UpdateUiAsyncNameItem(PowerShellUtilsHelper.NameItem nameItem, StoreXWARNViewModel storeXWARNViewModel, CancellationToken cancellationToken)
	{
		AppXPackage appXPackage = await RunSynchronizedAsync(nameItem, cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			if (!cancellationToken.IsCancellationRequested && string.Equals(SelectedStoreSection, _name, StringComparison.Ordinal))
			{
				if (appXPackage == null)
				{
					storeXWARNViewModel.Information = LocalizationService.GetString("StoreXUpdateCheckUnavailable");
				}
				else
				{
					storeXWARNViewModel.ApplyAppXPackage(appXPackage);
					_cache[appXPackage.ProductId] = storeXWARNViewModel;
					RunSynchronizedAsyncStoreXWARNViewModel(storeXWARNViewModel, cancellationToken);
				}
			}
		});
		return appXPackage;
	}

	private async Task<AppXPackage> RunSynchronizedAsync(PowerShellUtilsHelper.NameItem nameItem, CancellationToken cancellationToken)
	{
		await _semaphore.WaitAsync(cancellationToken);
		try
		{
			AppXPackage appXPackage = await _storeXWARN.ResolveAppXPackageAsync2(nameItem.GetText4(), cancellationToken);
			if (appXPackage != null)
			{
				ApplyAppXPackage(appXPackage, nameItem);
			}
			return appXPackage;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			AppLogger.Info("[StoreX-INFO] Failed to resolve installed package " + nameItem.GetText4() + ": " + ex2.Message);
			return null;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal static List<PowerShellUtilsHelper.NameItem> ResolveNameItem(IEnumerable<PowerShellUtilsHelper.NameItem> items)
	{
		List<PowerShellUtilsHelper.NameItem> list;
		if (items != null)
		{
			list = items.Where((PowerShellUtilsHelper.NameItem nameItem51) => nameItem51 != null && !nameItem51.GetFlag() && !nameItem51.GetFlag2() && string.Equals(nameItem51.GetText6(), "Store", StringComparison.OrdinalIgnoreCase) && ContainsItem(nameItem51.GetText4())).GroupBy((PowerShellUtilsHelper.NameItem nameItem52) => nameItem52.GetText4(), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, PowerShellUtilsHelper.NameItem> grouping53) => grouping53.OrderByDescending((PowerShellUtilsHelper.NameItem nameItem54) => (!Version.TryParse(nameItem54.Version, out var result)) ? new Version(0, 0, 0, 0) : result).First())
				.OrderBy((PowerShellUtilsHelper.NameItem nameItem55) => (!string.IsNullOrWhiteSpace(nameItem55.DisplayName)) ? nameItem55.DisplayName : nameItem55.Name, StringComparer.CurrentCultureIgnoreCase)
				.ToList();
			if (list != null)
			{
				goto IL_00b2;
			}
		}
		list = new List<PowerShellUtilsHelper.NameItem>();
		goto IL_00b2;
		IL_00b2:
		return list;
	}

	private static bool ContainsItem(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return !__set.Contains(value);
		}
		return false;
	}

	private static void ApplyAppXPackage(AppXPackage appXPackage, PowerShellUtilsHelper.NameItem nameItem)
	{
		if (appXPackage.PackageIdentityName == null)
		{
			appXPackage.PackageIdentityName = nameItem.Name;
		}
		appXPackage.PackageFamilyName = nameItem.GetText4();
		appXPackage.IsInstalled = true;
	}

	internal static AppXPackage ResolveAppXPackage(PowerShellUtilsHelper.NameItem nameItem)
	{
		return new AppXPackage
		{
			ProductId = nameItem.GetText4(),
			Name = (string.IsNullOrWhiteSpace(nameItem.DisplayName) ? nameItem.Name : nameItem.DisplayName),
			PackageIdentityName = nameItem.Name,
			PackageFamilyName = nameItem.GetText4(),
			Version = nameItem.Version,
			Architecture = nameItem.GetText(),
			IsInstalled = true
		};
	}

	private static List<AppXPackage> ReadFile()
	{
		try
		{
			if (!File.Exists(GetText()))
			{
				return new List<AppXPackage>();
			}
			return ResolveAppXPackageString(File.ReadAllText(GetText()));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to read installed applications cache", exception);
			return new List<AppXPackage>();
		}
	}

	internal static List<AppXPackage> ResolveAppXPackageString(string value)
	{
		List<AppXPackage> list = JsonConvert.DeserializeObject<List<AppXPackage>>(value);
		List<AppXPackage> list2;
		if (list != null)
		{
			list2 = list.Where((AppXPackage appXPackage56) => appXPackage56 != null && ContainsItem(appXPackage56.PackageFamilyName)).ToList();
			if (list2 != null)
			{
				goto IL_003f;
			}
		}
		list2 = new List<AppXPackage>();
		goto IL_003f;
		IL_003f:
		return list2;
	}

	private static void WriteFile(IReadOnlyCollection<AppXPackage> items)
	{
		try
		{
			EnsureDirectory();
			File.WriteAllText(GetText(), JsonConvert.FormatText13(items, (JsonSerializerResult3)1));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to save installed applications cache", exception);
		}
	}

	private async Task CancelOperationAsync3()
	{
		_cts2?.Cancel();
		CancelOperation();
		CancelOperationCancellationTokenSource(ref _cts4);
		RunActionString(_name2, Brushes.White, 1.0);
		await UpdateUiAsyncAppXPackage(CoreItem31.List.Select((string value57) => new AppXPackage
		{
			ProductId = value57
		}), flag: false, flag2: true, flag3: true);
	}

	private async Task UpdateUiAsyncAppXPackage(IEnumerable<AppXPackage> items, bool flag, bool flag2, bool flag3)
	{
		CancellationTokenSource cts = CancelOperationCancellationTokenSource(ref _cts3);
		List<StoreXWARNViewModel> list = items.Where((AppXPackage appXPackage58) => appXPackage58 != null && !string.IsNullOrWhiteSpace(appXPackage58.ProductId)).GroupBy((AppXPackage appXPackage59) => appXPackage59.ProductId, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, AppXPackage> grouping86) => ResolveStoreXWARNViewModel(grouping86.First()))
			.ToList();
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			cts.Token.ThrowIfCancellationRequested();
			ApplyStoreXWARNViewModel(AppXVMs, list);
			if (_cache.Count > 200)
			{
				HashSet<StoreXWARNViewModel> _set = new HashSet<StoreXWARNViewModel>(list.Concat(InstallQueue));
				foreach (string item in _cache.Where((KeyValuePair<string, StoreXWARNViewModel> keyValuePair18) => !_set.Contains(keyValuePair18.Value)).Select((KeyValuePair<string, StoreXWARNViewModel> keyValuePair60) => keyValuePair60.Key).Take(_cache.Count - 200)
					.ToList())
				{
					_cache.Remove(item);
				}
			}
		});
		if (flag2)
		{
			CleanupResourcesAsync(list, cts.Token, flag3, flag);
			return;
		}
		foreach (StoreXWARNViewModel item2 in list)
		{
			ApplyStoreXWARNViewModelAsync(item2, cts.Token);
		}
	}

	private StoreXWARNViewModel ResolveStoreXWARNViewModel(AppXPackage appXPackage)
	{
		if (_cache.TryGetValue(appXPackage.ProductId, out var value))
		{
			return value;
		}
		value = new StoreXWARNViewModel(this, _storeXWARN, IStoreXWARN2Helper.GetIStoreXWARN2());
		value.ApplyAppXPackage(appXPackage);
		_cache[appXPackage.ProductId] = value;
		return value;
	}

	internal static void ApplyStoreXWARNViewModel(ObservableCollection<StoreXWARNViewModel> observableCollection, IReadOnlyList<StoreXWARNViewModel> items)
	{
		HashSet<StoreXWARNViewModel> hashSet = new HashSet<StoreXWARNViewModel>(items);
		for (int num = observableCollection.Count - 1; num >= 0; num--)
		{
			if (!hashSet.Contains(observableCollection[num]))
			{
				observableCollection.RemoveAt(num);
			}
		}
		for (int i = 0; i < items.Count; i++)
		{
			if (i >= observableCollection.Count || observableCollection[i] != items[i])
			{
				int num2 = observableCollection.IndexOf(items[i]);
				if (num2 >= 0)
				{
					observableCollection.Move(num2, i);
				}
				else
				{
					observableCollection.Insert(i, items[i]);
				}
			}
		}
	}

	internal void CancelOperation2()
	{
		_isEnabled = false;
		_cts4?.Cancel();
		_cts3?.Cancel();
		_cts2?.Cancel();
		_cts?.Cancel();
	}

	internal async Task UpdateAsync3()
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			await CancelOperationAsync(SelectedStoreSection);
		}
	}

	private static async Task ApplyStoreXWARNViewModelAsync(StoreXWARNViewModel storeXWARNViewModel, CancellationToken cancellationToken)
	{
		try
		{
			await storeXWARNViewModel.ApplyCancellationTokenAsync(cancellationToken);
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
	}

	private async Task CleanupResourcesAsync(IEnumerable<StoreXWARNViewModel> items, CancellationToken cancellationToken, bool flag2, bool flag3)
	{
		try
		{
			Task task = (flag2 ? UpdateAsync5(enabled: false) : Task.CompletedTask);
			cancellationToken.ThrowIfCancellationRequested();
			await Task.WhenAll(items.Select((StoreXWARNViewModel storeXWARNView12) => RunSynchronizedAsyncStoreXWARNViewModel(storeXWARNView12, cancellationToken)));
			await task;
			cancellationToken.ThrowIfCancellationRequested();
			foreach (StoreXWARNViewModel item in items)
			{
				item.RunAction2();
			}
			if (flag3)
			{
				StoreXWARNViewModel storeXWARNViewModel = items.FirstOrDefault();
				if (storeXWARNViewModel != null)
				{
					storeXWARNViewModel.IsSelected = true;
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to refresh installed packages", exception);
		}
	}

	private async Task RunSynchronizedAsyncStoreXWARNViewModel(StoreXWARNViewModel storeXWARNViewModel, CancellationToken cancellationToken)
	{
		try
		{
			await _semaphore.WaitAsync(cancellationToken);
			try
			{
				await storeXWARNViewModel.RunSynchronizedAsync(cancellationToken);
			}
			finally
			{
				_semaphore.Release();
			}
			cancellationToken.ThrowIfCancellationRequested();
			await storeXWARNViewModel.ApplyCancellationTokenAsync(cancellationToken);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to hydrate card " + storeXWARNViewModel?.ProductId, exception);
		}
	}

	private static CancellationTokenSource CancelOperationCancellationTokenSource(ref CancellationTokenSource cancellationTokenSource)
	{
		Interlocked.Exchange(ref cancellationTokenSource, new CancellationTokenSource())?.Cancel();
		return cancellationTokenSource;
	}

	public void AddEntry(StoreXWARNViewModel storeXWARNViewModel)
	{
		if (!InstallQueue.Contains(storeXWARNViewModel))
		{
			InstallQueue.Add(storeXWARNViewModel);
		}
	}

	public void RemoveEntry(StoreXWARNViewModel storeXWARNViewModel)
	{
		InstallQueue.Remove(storeXWARNViewModel);
	}

	private async Task UpdateAsyncBoolean(bool enabled)
	{
		if (!enabled)
		{
			await CancelOperationAsync4();
		}
		else if (InstallQueue.Count == 0)
		{
			_isEnabled3 = true;
			InstallButtonIsChecked = false;
			_isEnabled3 = false;
		}
		else
		{
			await UpdateAsync4();
		}
	}

	private async Task UpdateAsync4()
	{
		SubEntry subEntry;
		lock (_syncRoot)
		{
			if (_subEntry != null)
			{
				subEntry = null;
			}
			else
			{
				subEntry = (_subEntry = new SubEntry(new CancellationTokenSource()));
				subEntry.SetTask(StartInstallationAsync(subEntry));
			}
		}
		if (subEntry == null)
		{
			SetInstallButtonIsChecked(enabled: false);
		}
		else
		{
			await subEntry.GetTask();
		}
	}

	private async Task StartInstallationAsync(SubEntry subEntry)
	{
		CancellationToken token = subEntry.GetCancellationTokenSource().Token;
		bool flag = false;
		bool isEnabled = true;
		string text = null;
		SolidColorBrush brush = VisualUtils.redColor;
		List<StoreXWARNViewModel> list = InstallQueue.ToList();
		Progress<StatusMessageModel> progress = null;
		InstallButtonContent = LocalizationService.GetString("cancel");
		IsInstallationInProgress = true;
		AppXListIsEnabled = false;
		await UpdateAsyncString(LocalizationService.GetString("storexins1"), Brushes.White);
		ProgressValue = 0.0;
		ProgressText = string.Empty;
		RunActionBoolean(enabled: false);
		try
		{
			EnsureDirectory();
			await UpdateAsync5(enabled: true);
			List<AppXPackage> list2 = new List<AppXPackage>();
			for (int i = 0; i < list.Count; i++)
			{
				token.ThrowIfCancellationRequested();
				StoreXWARNViewModel storeXWARNViewModel = list[i];
				InstallStatusText = string.Format("{0} ({1}/{2})", FormatTextString("storexins2", "Searching for suitable version"), i + 1, list.Count);
				if (!string.Equals(storeXWARNViewModel.ProductId, "9WZDNCRFJBMP", StringComparison.OrdinalIgnoreCase))
				{
					IReadOnlyList<AppXPackage> readOnlyList;
					try
					{
						readOnlyList = await _storeXWARN.ResolveReadOnlyListAsync(storeXWARNViewModel.ProductId, token);
					}
					catch (InvalidDataException ex) when (storeXWARNViewModel.IsPaid && storeXWARNViewModel.CanUpdate)
					{
						AppLogger.Info("[StoreX-INFO] Paid update " + storeXWARNViewModel.ProductId + " requires Microsoft Store: " + ex.Message);
						storeXWARNViewModel.RunAction4();
						continue;
					}
					if (readOnlyList.Count > 0)
					{
						list2.AddRange(readOnlyList);
						storeXWARNViewModel.IsInstalling = true;
						storeXWARNViewModel.RunActionString(LocalizationService.GetString("Downloading"), Brushes.White);
						continue;
					}
					if (!storeXWARNViewModel.IsPaid || !storeXWARNViewModel.CanUpdate)
					{
						throw new InvalidDataException(storeXWARNViewModel.Name + ": " + LocalizationService.GetString("StoreXCardUnavailable"));
					}
					storeXWARNViewModel.RunAction4();
				}
				else
				{
					list2.Add(new AppXPackage
					{
						ProductId = storeXWARNViewModel.ProductId,
						Name = storeXWARNViewModel.Name
					});
					storeXWARNViewModel.IsInstalling = true;
					storeXWARNViewModel.RunActionString(LocalizationService.GetString("storexins5"), Brushes.White);
				}
			}
			list2 = list2.GroupBy((AppXPackage appXPackage61) => appXPackage61.FullName, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, AppXPackage> grouping62) => grouping62.First()).ToList();
			progress = new Progress<StatusMessageModel>(delegate(StatusMessageModel statusMessageM74)
			{
				if (statusMessageM74 != null && isEnabled && IsValidSubEntry(subEntry))
				{
					RunActionBoolean(statusMessageM74.Validate());
					if (statusMessageM74.Validate())
					{
						ProgressValue = statusMessageM74.CalculateValue();
						ProgressText = $"{Math.Max(0.0, statusMessageM74.GetAmount()):0}%";
					}
					string text2 = FormatText(statusMessageM74);
					if (!string.IsNullOrWhiteSpace(text2))
					{
						InstallStatusText = text2;
					}
				}
			});
			flag = true;
			ErrorMessageModel6 errorMessageModel = await _storeX.ResolveErrorMessageModel6Async(list2.ToList().AsReadOnly(), progress, token, flag3: false);
			if (errorMessageModel.GetReadOnlyList().Count > 0)
			{
				await UpdateAsync5(enabled: true);
				foreach (StoreXWARNViewModel item in _cache.Values.Distinct())
				{
					item.RunAction2();
				}
				if (!token.IsCancellationRequested)
				{
					await AddEntryAsync(errorMessageModel);
				}
			}
			text = (errorMessageModel.GetFlag() ? LocalizationService.GetString("storexins6") : FormatTextErrorMessageModel6(errorMessageModel));
			brush = (errorMessageModel.GetFlag() ? VisualUtils.mainColor : ((errorMessageModel.GetCancelledMode() == CancelledMode.Cancelled) ? VisualUtils.orangeColor : VisualUtils.redColor));
			foreach (StoreXWARNViewModel item2 in list)
			{
				if (errorMessageModel.GetFlag() || errorMessageModel.GetReadOnlyList().Contains(item2.Name))
				{
					item2.IsSelected = false;
				}
				else
				{
					item2.RunActionString(text, brush);
				}
				item2.IsInstalling = false;
			}
		}
		catch (OperationCanceledException)
		{
			text = LocalizationService.GetString("cancelappxinstall");
			brush = VisualUtils.orangeColor;
		}
		catch (Exception ex3)
		{
			AppLogger.WarnString("[StoreX-WARN] StartInstallationAsync failed", ex3);
			text = LocalizationService.GetString("storexerror2") + ": " + ex3.Message;
		}
		finally
		{
			try
			{
				if (flag)
				{
					try
					{
						await _storeX.ApplyProgressAsync(progress);
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[StoreX-WARN] Installation environment requires attention", exception);
						text = (text ?? LocalizationService.GetString("storexerror2")) + ". " + LocalizationService.GetString("StoreXEnvironmentRestoreFailed");
						brush = VisualUtils.redColor;
					}
				}
				isEnabled = false;
				await UpdateAsyncString(text ?? LocalizationService.GetString("storexerror2"), brush);
				foreach (StoreXWARNViewModel item3 in list)
				{
					item3.IsInstalling = false;
				}
				if (IsValidSubEntry(subEntry))
				{
					IsInstallationInProgress = false;
					AppXListIsEnabled = true;
					InstallButtonContent = LocalizationService.GetString("install");
					SetInstallButtonIsChecked(enabled: false);
					RunActionBoolean(enabled: false);
					DeleteLeftOvers();
				}
			}
			finally
			{
				lock (_syncRoot)
				{
					if (_subEntry == subEntry)
					{
						_subEntry = null;
					}
					subEntry.GetCancellationTokenSource().Dispose();
				}
			}
		}
	}

	private async Task CancelOperationAsync4()
	{
		SubEntry subEntry;
		lock (_syncRoot)
		{
			subEntry = _subEntry;
			subEntry?.GetCancellationTokenSource().Cancel();
		}
		if (subEntry != null)
		{
			await UpdateAsyncString(LocalizationService.GetString("StoreXStoppingInstallation"), VisualUtils.orangeColor);
			await _storeX.UpdateAsync();
			await subEntry.GetTask();
		}
	}

	private bool IsValidSubEntry(SubEntry subEntry)
	{
		lock (_syncRoot)
		{
			return _subEntry == subEntry;
		}
	}

	private void SetInstallButtonIsChecked(bool enabled)
	{
		_isEnabled3 = true;
		InstallButtonIsChecked = enabled;
		_isEnabled3 = false;
	}

	private void DeleteLeftOvers()
	{
		try
		{
			if (Directory.Exists(DisabledDevicesService.Text25))
			{
				string[] files = Directory.GetFiles(DisabledDevicesService.Text25);
				for (int i = 0; i < files.Length; i++)
				{
					File.Delete(files[i]);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] DeleteLeftOvers failed", exception);
		}
	}

	private void RunActionString(string value, SolidColorBrush brush, double amount2)
	{
		StatusText = value;
		StatusColor = brush;
		StatusOpacity = amount2;
	}

	private Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		InstallStatusColor = brush;
		InstallStatusText = value;
		InstallStatusOpacity = 1.0;
		return Task.CompletedTask;
	}

	private void RunActionBoolean(bool enabled)
	{
		if (enabled)
		{
			ProgressVisibility = Visibility.Visible;
			ProgressOpacity = 1.0;
			return;
		}
		ProgressValue = 0.0;
		ProgressText = string.Empty;
		ProgressOpacity = 0.0;
		ProgressVisibility = Visibility.Collapsed;
	}

	private static string FormatText(StatusMessageModel statusMessageModel)
	{
		if (statusMessageModel == null)
		{
			return string.Empty;
		}
		if (statusMessageModel.GetCoreController37() != null)
		{
			return FormatTextCoreController37(statusMessageModel.GetCoreController37());
		}
		if (!string.IsNullOrWhiteSpace(statusMessageModel.StatusMessage))
		{
			return statusMessageModel.StatusMessage;
		}
		string text = FormatTextPreparingMode(statusMessageModel.GetPreparingMode());
		if (string.IsNullOrWhiteSpace(statusMessageModel.GetText()))
		{
			return text;
		}
		if (statusMessageModel.GetPreparingMode() != PreparingMode.Downloading && statusMessageModel.GetPreparingMode() != PreparingMode.Installing)
		{
			return text;
		}
		return text + Environment.NewLine + statusMessageModel.GetText();
	}

	private static string FormatTextCoreController37(CoreController37 coreController37)
	{
		if (coreController37 == null)
		{
			return string.Empty;
		}
		return coreController37.GetBoosterXOptionKind38() switch
		{
			(BoosterXOptionKind38)0 => (coreController37.GetNumber5() > 0) ? string.Format(FormatTextString("storexsvc1", "Disabled services found: {0}. Temporarily enabling."), coreController37.GetNumber5()) : FormatTextString("storexins4", "Temporarily enabling required services"), 
			(BoosterXOptionKind38)1 => string.Format(FormatTextString("storexsvc2", "Enabling required services ({0}/{1})"), coreController37.GetNumber(), coreController37.GetNumber2()), 
			(BoosterXOptionKind38)2 => string.Format(FormatTextString("storexsvc3", "Waiting for service dependencies ({0}s/{1}s)"), coreController37.GetNumber3(), coreController37.GetNumber4()), 
			(BoosterXOptionKind38)3 => FormatTextString("storexsvc4", "Required services are ready."), 
			(BoosterXOptionKind38)4 => FormatTextString("storexsvc5", "Restoring service states."), 
			(BoosterXOptionKind38)5 => FormatTextString("storexsvc6", "Service states restored."), 
			(BoosterXOptionKind38)6 => FormatText2(coreController37), 
			_ => string.Empty, 
		};
	}

	private static string FormatText2(CoreController37 coreController37)
	{
		string text = FormatTextString("storexsvc7", "Some services did not reach the expected state.");
		List<string> list = coreController37.GetReadOnlyList()?.Where((string value63) => !string.IsNullOrWhiteSpace(value63)).Distinct(StringComparer.OrdinalIgnoreCase).Take(4)
			.ToList();
		if (list != null && list.Count != 0)
		{
			return text + Environment.NewLine + string.Join(", ", list);
		}
		return text;
	}

	private async Task AddEntryAsync(ErrorMessageModel6 errorMessageModel6)
	{
		RunActionBoolean(enabled: false);
		List<string> list;
		if (errorMessageModel6 != null)
		{
			IReadOnlyList<string> readOnlyList = errorMessageModel6.GetReadOnlyList4();
			if (readOnlyList != null)
			{
				list = readOnlyList.Where((string value64) => !string.IsNullOrWhiteSpace(value64)).Select((string value65) => value65.Trim()).Where(ContainsItemString)
					.Distinct(StringComparer.OrdinalIgnoreCase)
					.ToList();
				if (list != null)
				{
					goto IL_00c4;
				}
			}
		}
		list = new List<string>();
		goto IL_00c4;
		IL_00c4:
		List<string> list2 = list;
		if (list2.Count == 0)
		{
			AppLogger.Warn("[StoreX-WARN] No valid launch candidates found after installation.");
			return;
		}
		await UpdateAsyncString(LocalizationService.GetString("storexins8"), Brushes.White);
		await Task.Delay(500);
		int num = 0;
		List<string> list3 = new List<string>();
		for (int i = 0; i < list2.Count; i++)
		{
			string text = list2[i];
			InstallStatusText = string.Format("{0} ({1}/{2}){3}{4}", FormatTextString("storexins8", "Opening installed app before stopping services"), i + 1, list2.Count, Environment.NewLine, text);
			bool flag;
			if (!(flag = ProcessUtilsHelper.ValidateString(text)))
			{
				await Task.Delay(1000);
				flag = ProcessUtilsHelper.ValidateString(text);
			}
			if (!flag)
			{
				list3.Add(text);
				AppLogger.Warn("[StoreX-WARN] Failed to launch installed package: " + text);
			}
			else
			{
				num++;
				AppLogger.Info("[StoreX] Successfully requested launch for installed package: " + text);
			}
		}
		AppLogger.Info($"[StoreX] Launch attempts completed. Success={num}, Failed={list3.Count}, Total={list2.Count}.");
		if (list3.Count > 0)
		{
			AppLogger.Warn("[StoreX-WARN] Launch failures: " + string.Join(", ", list3));
		}
	}

	private static bool ContainsItemString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.IndexOf('.') > 0 && !value.Contains(" ") && !value.Contains("\\"))
		{
			return !value.Contains("/");
		}
		return false;
	}

	private static string FormatTextPreparingMode(PreparingMode preparingMode)
	{
		return preparingMode switch
		{
			PreparingMode.Preparing => FormatTextString("storexins1", "Preparing for installation"), 
			PreparingMode.ServicesSetup => FormatTextString("storexins4", "Temporarily enabling required services"), 
			PreparingMode.Downloading => FormatTextString("Downloading", "Downloading"), 
			PreparingMode.Installing => FormatTextString("Installing", "Installing"), 
			PreparingMode.ServicesRestore => FormatTextString("storexsvc5", "Restoring service states"), 
			PreparingMode.Completed => FormatTextString("finished", "Finished"), 
			PreparingMode.Cancelled => FormatTextString("cancelappxinstall", "Cancel installation"), 
			PreparingMode.Error => FormatTextString("storexerror2", "Error"), 
			_ => preparingMode.ToString(), 
		};
	}

	private static string FormatTextString(string value, string text)
	{
		string @string = LocalizationService.GetString(value);
		if (!string.IsNullOrWhiteSpace(@string) && !string.Equals(@string, value, StringComparison.OrdinalIgnoreCase))
		{
			return @string;
		}
		return text;
	}

	internal static string FormatTextErrorMessageModel6(ErrorMessageModel6 errorMessageModel6)
	{
		if (errorMessageModel6 == null)
		{
			return LocalizationService.GetString("storexerror2");
		}
		if (errorMessageModel6.GetCancelledMode() == CancelledMode.Cancelled)
		{
			return LocalizationService.GetString("cancelappxinstall");
		}
		if (errorMessageModel6.GetCancelledMode() == CancelledMode.NoPackagesSelected)
		{
			return LocalizationService.GetString("ChooseAppsToInstall");
		}
		if (errorMessageModel6.GetCancelledMode() == CancelledMode.PrerequisitesFailed)
		{
			return LocalizationService.GetString("storexerror2") + ": " + LocalizationService.GetString("storexins1");
		}
		if (errorMessageModel6.GetCancelledMode() != CancelledMode.NoPackagesDownloaded && errorMessageModel6.GetCancelledMode() != CancelledMode.DownloadFailed && errorMessageModel6.GetCancelledMode() != CancelledMode.MissingDownloadUrl)
		{
			List<string> list = errorMessageModel6.GetReadOnlyList2()?.Where((string value66) => !string.IsNullOrWhiteSpace(value66)).Distinct().Take(3)
				.ToList();
			List<string> list2 = errorMessageModel6.GetReadOnlyList3()?.Select((MessageModel5 messageModel567) => messageModel567?.GetText2()).Where((string value68) => !string.IsNullOrWhiteSpace(value68)).Distinct()
				.Take(3)
				.ToList();
			IReadOnlyList<string> readOnlyList = errorMessageModel6.GetReadOnlyList();
			string text = ((readOnlyList != null && readOnlyList.Count > 0) ? LocalizationService.GetString("StoreXPartialInstallation") : LocalizationService.GetString("storexerror2"));
			if (list != null && list.Count > 0)
			{
				text = text + ": " + string.Join(", ", list);
			}
			if (list2 != null && list2.Count > 0)
			{
				text = text + " (" + string.Join(", ", list2) + ")";
			}
			return text;
		}
		return LocalizationService.GetString("storexerror2") + ": " + LocalizationService.GetString("Downloading");
	}

	private static void EnsureDirectory()
	{
		Directory.CreateDirectory(DisabledDevicesService.Text25);
		Directory.CreateDirectory(DisabledDevicesService.Text23);
	}

	private static async Task UpdateAsync5(bool enabled)
	{
		try
		{
			await TaskManager.GetInstance().UpdateAsync(enabled).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to refresh installed AppX packages snapshot", exception);
		}
	}

	private async void ExecuteSearch(object value)
	{
		await SearchAsync();
	}

	private async void ExecuteSelectSuggestion(object value)
	{
		await SelectSuggestionAsync(value as AppXPackage);
	}
}
