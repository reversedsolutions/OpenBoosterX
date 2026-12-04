using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules.Backgroundprocesses;

namespace BoosterX.Modules.Tweaking;

internal sealed class TweakingStateViewModel4 : ObservableViewModelBase
{
	private readonly AnimationOpacityModel2 _animationOpacity;

	private readonly BackgroundProcessesService _backgroundProcessesService = new BackgroundProcessesService();

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim _semaphore2 = new SemaphoreSlim(1, 1);

	private readonly object _syncRoot = new object();

	private readonly object _syncRoot2 = new object();

	private CancellationTokenSource _cts;

	private long _length;

	private bool _isEnabled;

	private readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private string _text = string.Empty;

	private List<StableIdModelManager> _list = new List<StableIdModelManager>();

	private List<StableIdModelManager> _list2 = new List<StableIdModelManager>();

	private List<BackgroundServiceVMService> _list3 = new List<BackgroundServiceVMService>();

	private SortMode _selectedSortText = (SortMode)2;

	private TweakingStateKind2 _selectedServiceSortText;

	private TweakingStateKind _selectedServiceScopeText;

	private TweakingStateKind3 _processesVisibility;

	private bool _selectedServiceNameText = true;

	public ObservableCollection<TweakingStateViewModel> Apps { get; } = new ObservableCollection<TweakingStateViewModel>();


	public ObservableCollection<BackgroundServiceVMService> Services { get; } = new ObservableCollection<BackgroundServiceVMService>();


	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public double MainOpacity => _animationOpacity.MainOpacity;

	public string SelectedSortText => FormatText(_selectedSortText);

	public string SelectedServiceSortText => FormatTextTweakingStateKind2(_selectedServiceSortText);

	public string SelectedServiceNameText
	{
		get
		{
			if (!_selectedServiceNameText)
			{
				return LocalizationService.GetString("BackgroundActivityServiceName");
			}
			return LocalizationService.GetString("DisplayName");
		}
	}

	public string SelectedServiceScopeText
	{
		get
		{
			if (_selectedServiceScopeText != 0)
			{
				return LocalizationService.GetString("BackgroundActivityAllServices");
			}
			return LocalizationService.GetString("BackgroundActivityCanDisable");
		}
	}

	public Visibility ProcessesVisibility
	{
		get
		{
			if (_processesVisibility != 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ServicesVisibility
	{
		get
		{
			if (_processesVisibility != (TweakingStateKind3)1)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool IsAllServicesAvailable
	{
		get
		{
			if (AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
			{
				return LicenseStateStore.IsProActive();
			}
			return false;
		}
	}

	public Visibility AllServicesProVisibility
	{
		get
		{
			if (!IsAllServicesAvailable)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string AllServicesToolTip
	{
		get
		{
			if (!IsAllServicesAvailable)
			{
				return LocalizationService.GetString("BackgroundActivityAllServicesProToolTip");
			}
			return string.Empty;
		}
	}

	public TweakingStateViewModel4()
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged);
	}

	internal static async Task UpdateAsync3()
	{
		if (await NavigationService.GetInstance().UpdateUiAsync(typeof(BackgroundprocessesPage)) is TweakingStateViewModel4 tweakingStateViewModel)
		{
			await tweakingStateViewModel.RefreshAsync();
		}
	}

	public async Task RefreshAsync()
	{
		CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken.None);
		long length;
		lock (_syncRoot2)
		{
			_cts?.Cancel();
			_cts = cts;
			length = ++_length;
			_isEnabled = false;
		}
		try
		{
			_animationOpacity.RunAction();
			TweakQueueManager.GetInstance().RemoveEntry2<ProcessService2>();
			CleanupResources2();
			_text = string.Empty;
			lock (_syncRoot)
			{
				__set.Clear();
			}
			await Application.Current.Dispatcher.InvokeAsync(Apps.Clear);
			List<StableIdModelManager> items50 = await _backgroundProcessesService.CancelOperationAsync((IReadOnlyList<StableIdModelManager> items49, string text49P1) => UpdateUiAsync(items49, text49P1, length, cts.Token), cts.Token);
			cts.Token.ThrowIfCancellationRequested();
			await UpdateUiAsync(items50, "Final", length, cts.Token);
			cts.Token.ThrowIfCancellationRequested();
			lock (_syncRoot2)
			{
				if (_cts == cts)
				{
					_isEnabled = true;
				}
			}
		}
		catch (OperationCanceledException) when (cts.IsCancellationRequested)
		{
			AppLogger.Info("[BackgroundProcessesController] RefreshAsync canceled because a newer refresh started.");
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackgroundProcessesController] RefreshAsync failed", exception);
		}
		finally
		{
			bool flag;
			lock (_syncRoot2)
			{
				if (flag = _cts == cts)
				{
					_cts = null;
				}
			}
			if (flag)
			{
				_animationOpacity.RunAction2();
			}
			cts.Dispose();
		}
	}

	public Task UpdateAsync4()
	{
		lock (_syncRoot2)
		{
			if (_isEnabled)
			{
				return Task.CompletedTask;
			}
		}
		return RefreshAsync();
	}

	public void CancelOperation()
	{
		lock (_syncRoot2)
		{
			_cts?.Cancel();
		}
	}

	private Task ApplyStableIdModelManagerAsync(IReadOnlyList<StableIdModelManager> items, string text)
	{
		long length;
		lock (_syncRoot2)
		{
			length = _length;
		}
		return UpdateUiAsync(items, text, length, CancellationToken.None);
	}

	private async Task UpdateUiAsync(IReadOnlyList<StableIdModelManager> items, string text, long count2, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		lock (_syncRoot2)
		{
			if (count2 != _length)
			{
				throw new OperationCanceledException(cancellationToken);
			}
		}
		await _semaphore.WaitAsync();
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			_list = ResolveStableIdModelManager2(items);
			List<StableIdModelManager> list = ResolveStableIdModelManager(_list.Where(IsValidStableIdModelManager).Where(TweakingModeHelper.IsValidStableIdModelManager).ToList());
			_list2 = list;
			string text2 = FormatTextStableIdModelManager(list);
			if (string.Equals(_text, text2, StringComparison.Ordinal))
			{
				foreach (TweakingStateViewModel app in Apps)
				{
					app.SortMode = _selectedSortText;
				}
				AppLogger.Info($"[BackgroundProcessesController] Skipping UI update after {text}; rows={list.Count}; signature unchanged");
				return;
			}
			_text = text2;
			AppLogger.Info($"[BackgroundProcessesController] Updating UI after {text}; rows={list.Count}");
			Stopwatch stopwatch = Stopwatch.StartNew();
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				ApplyStableIdModelManager(list);
			});
			stopwatch.Stop();
			AppLogger.Info($"[BackgroundProcessesController] UI update after {text} completed in {stopwatch.ElapsedMilliseconds}ms; rows={list.Count}");
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public async Task ApplySortModeAsync(SortMode sortMode)
	{
		if (_selectedSortText != sortMode)
		{
			_selectedSortText = sortMode;
			OnPropertyChanged("SelectedSortText");
			_text = string.Empty;
			await ApplyStableIdModelManagerAsync(_list, "SortChanged");
		}
	}

	public async Task CleanupResourcesAsync()
	{
		foreach (TweakingStateViewModel app in Apps)
		{
			app.RunAction7();
		}
		HashSet<string> _set = _list.Where(TweakingModeHelper.IsValidStableIdModelManager).Select((StableIdModelManager stableIdModelM20) => stableIdModelM20.GetStableIdModel().StableId).ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (TweakingStateViewModel item in Apps.Where((TweakingStateViewModel tweakingStateV47) => !_set.Contains(tweakingStateV47.Key)).ToList())
		{
			item.RunAction6();
		}
		_text = string.Empty;
		await ApplyStableIdModelManagerAsync(_list, "ModeChanged");
	}

	public void CleanupResources()
	{
		foreach (TweakingStateViewModel item in Apps.Where((TweakingStateViewModel tweakingStateV21) => tweakingStateV21.IsSavedDisabled && tweakingStateV21.CanToggleSources))
		{
			item.ToDelete = false;
			item.SourcesEnabled = true;
		}
	}

	public void ApplyTweakingStateKind3(TweakingStateKind3 tweakingStateKind3)
	{
		if (_processesVisibility != tweakingStateKind3)
		{
			_processesVisibility = tweakingStateKind3;
			OnPropertyChanged("ProcessesVisibility");
			OnPropertyChanged("ServicesVisibility");
		}
	}

	public void ApplyTweakingStateKind2(TweakingStateKind2 tweakingStateKind2)
	{
		if (_selectedServiceSortText != tweakingStateKind2)
		{
			_selectedServiceSortText = tweakingStateKind2;
			OnPropertyChanged("SelectedServiceSortText");
			ResetState();
		}
	}

	public void ApplyTweakingStateKind(TweakingStateKind tweakingStateKind)
	{
		if ((tweakingStateKind != (TweakingStateKind)1 || IsAllServicesAvailable) && _selectedServiceScopeText != tweakingStateKind)
		{
			_selectedServiceScopeText = tweakingStateKind;
			OnPropertyChanged("SelectedServiceScopeText");
			ResetState();
		}
	}

	public void CleanupResourcesBoolean(bool enabled)
	{
		if (_selectedServiceNameText == enabled)
		{
			return;
		}
		_selectedServiceNameText = enabled;
		OnPropertyChanged("SelectedServiceNameText");
		foreach (BackgroundServiceVMService item in _list3)
		{
			item.RunActionBoolean(enabled);
		}
		ResetState();
	}

	private List<StableIdModelManager> ResolveStableIdModelManager(List<StableIdModelManager> items)
	{
		return (_selectedSortText switch
		{
			(SortMode)0 => items.OrderBy((StableIdModelManager stableIdModelM22) => stableIdModelM22.GetFlag()).ThenBy((StableIdModelManager stableIdModelM23) => stableIdModelM23.GetStableIdModel().DisplayName, StringComparer.CurrentCultureIgnoreCase), 
			(SortMode)1 => items.OrderBy((StableIdModelManager stableIdModelM24) => stableIdModelM24.GetFlag()).ThenByDescending((StableIdModelManager stableIdModelM25) => stableIdModelM25.CreateInt32()), 
			(SortMode)3 => items.OrderBy((StableIdModelManager stableIdModelM26) => stableIdModelM26.GetFlag()).ThenByDescending((StableIdModelManager stableIdModelM27) => stableIdModelM27.CreateInt64()), 
			_ => items.OrderBy((StableIdModelManager stableIdModelM28) => stableIdModelM28.GetFlag()).ThenByDescending((StableIdModelManager stableIdModelM29) => stableIdModelM29.CreateUInt64()), 
		}).ThenBy((StableIdModelManager stableIdModelM30) => stableIdModelM30.GetStableIdModel().DisplayName, StringComparer.CurrentCultureIgnoreCase).ToList();
	}

	private static List<StableIdModelManager> ResolveStableIdModelManager2(IReadOnlyList<StableIdModelManager> items)
	{
		List<StableIdModelManager> list;
		if (items != null)
		{
			list = items.ToList();
			if (list != null)
			{
				goto IL_0015;
			}
		}
		list = new List<StableIdModelManager>();
		goto IL_0015;
		IL_0015:
		List<StableIdModelManager> list2 = list;
		foreach (StableIdModelManager stableIdModelManager in CryptoHelper5.ReadFile().Where((StableIdModelManager stableIdModelM31) => stableIdModelM31?.GetStableIdModel() != null))
		{
			StableIdModelManager stableIdModelManager2 = list2.FirstOrDefault((StableIdModelManager stableIdModelM11) => stableIdModelM11?.GetStableIdModel() != null && string.Equals(stableIdModelM11.GetStableIdModel().StableId, stableIdModelManager.GetStableIdModel().StableId, StringComparison.OrdinalIgnoreCase));
			if (stableIdModelManager2 == null)
			{
				list2.Add(stableIdModelManager);
				continue;
			}
			stableIdModelManager2.SetFlag(enabled: true);
			stableIdModelManager2.GetList3().Clear();
			stableIdModelManager2.GetList3().AddRange(stableIdModelManager.GetList3());
		}
		return list2;
	}

	private static string FormatText(SortMode sortMode)
	{
		return sortMode switch
		{
			(SortMode)0 => LocalizationService.GetString("Name"), 
			(SortMode)1 => LocalizationService.GetString("BackgroundProcessesBackgroundTasks"), 
			(SortMode)3 => LocalizationService.GetString("BackgroundProcessesMemory"), 
			_ => LocalizationService.GetString("BackgroundProcessesCpuCycles"), 
		};
	}

	private static string FormatTextTweakingStateKind2(TweakingStateKind2 tweakingStateKind2)
	{
		if (tweakingStateKind2 == (TweakingStateKind2)1)
		{
			return LocalizationService.GetString("BackgroundProcessesMemory");
		}
		return LocalizationService.GetString("BackgroundProcessesCpuCycles");
	}

	private static string FormatTextStableIdModelManager(IReadOnlyList<StableIdModelManager> items)
	{
		return string.Join("|", items.Select(TweakingStateViewModel.FormatTextStableIdModelManager));
	}

	private void ApplyStableIdModelManager(IReadOnlyList<StableIdModelManager> items)
	{
		Dictionary<string, TweakingStateViewModel> cache = Apps.GroupBy((TweakingStateViewModel tweakingStateV32) => tweakingStateV32.Key, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, TweakingStateViewModel> grouping33) => grouping33.Key, (IGrouping<string, TweakingStateViewModel> grouping34) => grouping34.First(), StringComparer.OrdinalIgnoreCase);
		List<TweakingStateViewModel> list = items.Select(delegate(StableIdModelManager stableIdModelM17)
		{
			string b = TweakingStateViewModel.FormatTextStableIdModelManager(stableIdModelM17);
			if (cache.TryGetValue(stableIdModelM17.GetStableIdModel().StableId, out var value) && string.Equals(value.RowSignature, b, StringComparison.Ordinal))
			{
				value.SortMode = _selectedSortText;
				return value;
			}
			return new TweakingStateViewModel(stableIdModelM17, _selectedSortText, AddEntry);
		}).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			TweakingStateViewModel item = list[i];
			int num = Apps.IndexOf(item);
			if (num != i)
			{
				if (num >= 0)
				{
					Apps.Move(num, i);
				}
				else
				{
					Apps.Insert(i, item);
				}
			}
		}
		while (Apps.Count > list.Count)
		{
			Apps.RemoveAt(Apps.Count - 1);
		}
	}

	private bool ContainsItem(string value)
	{
		lock (_syncRoot)
		{
			return __set.Contains(value ?? string.Empty);
		}
	}

	private void AddEntry(TweakingStateViewModel tweakingStateViewModel)
	{
		if (tweakingStateViewModel != null)
		{
			lock (_syncRoot)
			{
				__set.Add(tweakingStateViewModel.Key);
			}
			Apps.Remove(tweakingStateViewModel);
			_list2 = _list2.Where((StableIdModelManager stableIdModelM13) => !string.Equals(stableIdModelM13?.GetStableIdModel()?.StableId, tweakingStateViewModel.Key, StringComparison.OrdinalIgnoreCase)).ToList();
			_text = FormatTextStableIdModelManager(_list2);
		}
	}

	private async Task RefreshServicesAsync()
	{
		await _semaphore2.WaitAsync();
		try
		{
			if (!IsAllServicesAvailable && _selectedServiceScopeText == (TweakingStateKind)1)
			{
				_selectedServiceScopeText = (TweakingStateKind)0;
				OnPropertyChanged("SelectedServiceScopeText");
			}
			OnPropertyChanged("IsAllServicesAvailable");
			OnPropertyChanged("AllServicesProVisibility");
			OnPropertyChanged("AllServicesToolTip");
			GroupServicesModel groupServicesModel = WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: false);
			await WinServicesTotalControllerService.UpdateAsync();
			List<WinServiceWrapperViewModelService> list = await Application.Current.Dispatcher.InvokeAsync(() => groupServicesModel.AllServices.Where((WinServiceWrapperViewModelService input35) => input35.IsService).ToList());
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				foreach (WinServiceWrapperViewModelService item in list)
				{
					item.RunAction5();
				}
			});
			IReadOnlyDictionary<string, ServiceNameModel> readOnlyDictionary = await WmiQueryHelper9.ResolveReadOnlyDictionaryAsync(list.Select((WinServiceWrapperViewModelService input36) => input36.ServiceName));
			ServiceNameModel value;
			List<BackgroundServiceVMService> list2 = list.Select((WinServiceWrapperViewModelService input6) => new BackgroundServiceVMService(input6, readOnlyDictionary.TryGetValue(input6.ServiceName, out value) ? value : null)).ToList();
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				foreach (BackgroundServiceVMService item2 in _list3)
				{
					item2.Dispose();
				}
				_list3 = list2;
				foreach (BackgroundServiceVMService item3 in _list3)
				{
					item3.RunActionBoolean(_selectedServiceNameText);
					item3.ApplyTweakingStateKind2(_selectedServiceSortText);
				}
				ResetState();
			});
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackgroundProcessesController] RefreshServicesAsync failed", exception);
		}
		finally
		{
			_semaphore2.Release();
		}
	}

	private void ResetState()
	{
		IEnumerable<BackgroundServiceVMService> source = _list3;
		if (_selectedServiceScopeText == (TweakingStateKind)0)
		{
			source = source.Where((BackgroundServiceVMService backgroundServ37) => backgroundServ37.IsCatalogManaged || backgroundServ37.HasPendingChange);
		}
		IOrderedEnumerable<BackgroundServiceVMService> orderedEnumerable = ((_selectedServiceSortText != (TweakingStateKind2)1) ? source.OrderByDescending((BackgroundServiceVMService backgroundServ39) => backgroundServ39.CpuCycles) : source.OrderByDescending((BackgroundServiceVMService backgroundServ38) => backgroundServ38.MemoryBytes));
		IOrderedEnumerable<BackgroundServiceVMService> source2 = orderedEnumerable;
		foreach (BackgroundServiceVMService item in _list3)
		{
			item.ApplyTweakingStateKind2(_selectedServiceSortText);
		}
		List<BackgroundServiceVMService> list = source2.ThenBy((BackgroundServiceVMService backgroundServ40) => backgroundServ40.DisplayName, StringComparer.CurrentCultureIgnoreCase).ToList();
		Services.Clear();
		foreach (BackgroundServiceVMService item2 in list)
		{
			Services.Add(item2);
		}
	}

	private static void CleanupResources2()
	{
		if (!TweakQueueManager.GetInstance().GetDictionary().TryGetValue(typeof(AutorunsTweakService), out var value42))
		{
			return;
		}
		foreach (string item in value42.Keys.Where((string value41) => value41.StartsWith("BackgroundProcessesSource:", StringComparison.Ordinal)).ToList())
		{
			TweakQueueManager.GetInstance().ValidateString<AutorunsTweakService>(item);
		}
	}

	private bool IsValidStableIdModelManager(StableIdModelManager stableIdModelManager)
	{
		if (stableIdModelManager?.GetStableIdModel() != null)
		{
			return !ContainsItem(stableIdModelManager.GetStableIdModel().StableId);
		}
		return false;
	}
}
