using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.UI;
using PIManagerX.Audio;

namespace BoosterX.Core;

internal sealed class AudioService2 : ObservableViewModelBase
{
	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(3.0);

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly object _syncRoot = new object();

	private readonly Dictionary<string, DateTime> _cache = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private int _count;

	private bool _isEnabled;

	private bool _isLoading;

	private bool _isRefreshing;

	private bool _hideUnavailableEndpoints;

	private string _errorText;

	public ObservableCollection<FriendlyNameModel> OutputEndpoints { get; } = new ObservableCollection<FriendlyNameModel>();

	public ObservableCollection<FriendlyNameModel> InputEndpoints { get; } = new ObservableCollection<FriendlyNameModel>();

	public IEnumerable<FriendlyNameModel> VisibleOutputEndpoints => ResolveFriendlyNameModel(OutputEndpoints);

	public IEnumerable<FriendlyNameModel> VisibleInputEndpoints => ResolveFriendlyNameModel(InputEndpoints);

	public ICommand RefreshCommand { get; }

	public ICommand DefaultCommand { get; }

	public ICommand OptimalCommand { get; }

	public ICommand MaximumCommand { get; }

	public bool HideUnavailableEndpoints
	{
		get
		{
			return _hideUnavailableEndpoints;
		}
		set
		{
			SetProperty(ref _hideUnavailableEndpoints, value, "HideUnavailableEndpoints", delegate
			{
				AppSettings.Stored.SetHideUnavailableAudioEndpoints(value);
				AppLogger.Info($"[Audio][TempDiag][Page] Hide unavailable endpoints changed; enabled={value}.");
			}, new string[6] { "HideUnavailableStatusText", "HideUnavailableStatusColor", "VisibleOutputEndpoints", "VisibleInputEndpoints", "OutputEmptyVisibility", "InputEmptyVisibility" });
		}
	}

	public string HideUnavailableStatusText
	{
		get
		{
			if (!HideUnavailableEndpoints)
			{
				return LocalizationService.GetString("disabled");
			}
			return LocalizationService.GetString("enabled");
		}
	}

	public SolidColorBrush HideUnavailableStatusColor
	{
		get
		{
			if (!HideUnavailableEndpoints)
			{
				return VisualUtils.redColor;
			}
			return VisualUtils.mainColor;
		}
	}

	public Style HideUnavailableCheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, HideUnavailableEndpoints));

	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		private set
		{
			SetProperty(ref _isLoading, value, "IsLoading", null, new string[4] { "LoadingVisibility", "EndpointListsVisibility", "OutputEmptyVisibility", "InputEmptyVisibility" });
		}
	}

	public Visibility LoadingVisibility
	{
		get
		{
			if (!IsLoading)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility EndpointListsVisibility
	{
		get
		{
			if (!IsLoading)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool IsRefreshing
	{
		get
		{
			return _isRefreshing;
		}
		private set
		{
			SetProperty(ref _isRefreshing, value, "IsRefreshing", null, Array.Empty<string>());
		}
	}

	public Visibility OutputEmptyVisibility
	{
		get
		{
			if (!IsLoading && !VisibleOutputEndpoints.Any())
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility InputEmptyVisibility
	{
		get
		{
			if (!IsLoading && !VisibleInputEndpoints.Any())
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public string ErrorText
	{
		get
		{
			return _errorText;
		}
		private set
		{
			SetProperty(ref _errorText, value, "ErrorText", null, new string[1] { "ErrorVisibility" });
		}
	}

	public Visibility ErrorVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ErrorText))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	internal AudioService2()
	{
		_hideUnavailableEndpoints = AppSettings.Stored.GetHideUnavailableAudioEndpoints();
		DefaultCommand = new RelayCommand(ExecuteDefault);
		OptimalCommand = new RelayCommand(ExecuteOptimal);
		MaximumCommand = new RelayCommand(ExecuteMaximum);
		RefreshCommand = new RelayCommand(ExecuteRefresh);
		AudioService3.GetInstance().Subscribe(OnAudioEndpointChanged);
		TweakQueueManager.GetInstance().SubscribeEventCallback(RunAction2);
	}

	internal Task UpdateAsync3()
	{
		return RefreshAsync("initial-load", flag: false);
	}

	private async Task RefreshAsync(string value, bool flag)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		AppLogger.Info("[Audio][TempDiag][Page] Refresh requested; source=" + value + ".");
		if (!((!flag) ? (await RunSynchronizedAsync()) : (await _semaphore.WaitAsync(0))))
		{
			AppLogger.Info("[Audio][TempDiag][Page] Refresh skipped because another refresh is active; source=" + value + ".");
			return;
		}
		bool flag2 = !_isEnabled && OutputEndpoints.Count == 0 && InputEndpoints.Count == 0;
		try
		{
			if (flag2)
			{
				IsLoading = true;
			}
			else
			{
				IsRefreshing = true;
			}
			ErrorText = null;
			if (value == "manual")
			{
				await Application.Current.Dispatcher.InvokeAsync(CleanupResources);
			}
			IReadOnlyList<AudioEndpointInfo> list = await AudioService3.GetInstance().ResolveReadOnlyListAsync(value == "manual");
			AppLogger.Info("[Audio][TempDiag][Page] Enumeration received; source=" + value + "; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}; endpoints={list.Count}.");
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				ResetState(list);
			});
			_isEnabled = true;
			AppLogger.Info("[Audio][TempDiag][Page] Endpoint list rendered; source=" + value + "; " + $"output={OutputEndpoints.Count}; input={InputEndpoints.Count}; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}.");
		}
		catch (ObjectDisposedException ex) when (((Func<bool>)delegate
		{

			Application current = Application.Current;
			return current != null && (current.Dispatcher?.HasShutdownStarted).GetValueOrDefault();
		}).Invoke())
		{
			AppLogger.Info("[Audio][TempDiag][Page] Refresh stopped during application shutdown; source=" + value + "; object=" + (ex.ObjectName ?? "<unknown>") + ".");
		}
		catch (Exception exception)
		{
			AppLogger.Error("[Audio][TempDiag][Page] Enumeration failed; source=" + value + "; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}.", exception);
			ErrorText = LocalizationService.GetString("AudioLoadFailed");
		}
		finally
		{
			if (flag2)
			{
				IsLoading = false;
			}
			IsRefreshing = false;
			_semaphore.Release();
			AppLogger.Info("[Audio][TempDiag][Page] Refresh finished; source=" + value + "; " + $"elapsed_ms={stopwatch.ElapsedMilliseconds}.");
		}
	}

	private void ResetState(IEnumerable<AudioEndpointInfo> items)
	{
		OutputEndpoints.Clear();
		InputEndpoints.Clear();
		int num = 0;
		int num2 = 0;
		foreach (AudioEndpointInfo item in items.Where((AudioEndpointInfo audioEndpointI7) => !string.IsNullOrWhiteSpace(audioEndpointI7.Id)))
		{
			AppLogger.Info("[Audio][TempDiag][Page] Creating endpoint VM; endpoint_id=" + item.Id + "; " + string.Format("name={0}; flow={1}; state={2}; ", item.FriendlyName ?? "<none>", item.Flow, item.State) + $"formats={item.SupportedFormats?.Count ?? 0}.");
			try
			{
				FriendlyNameModel friendlyNameModel = new FriendlyNameModel(item);
				friendlyNameModel.Subscribe(CleanupResourcesFriendlyNameModel);
				friendlyNameModel.SubscribeFriendlyNameModel(CleanupResources2);
				if (item.Flow == AudioDataFlow.Render)
				{
					OutputEndpoints.Add(friendlyNameModel);
				}
				else
				{
					InputEndpoints.Add(friendlyNameModel);
				}
				num++;
				AppLogger.Info("[Audio][TempDiag][Page] Endpoint VM created; endpoint_id=" + item.Id + "; " + $"ui_formats={friendlyNameModel.Formats.Count}; permanently_hidden={friendlyNameModel.IsPermanentlyHidden}; " + $"disabled_for_filter={friendlyNameModel.IsDisabledForFilter}.");
			}
			catch (Exception exception)
			{
				num2++;
				AppLogger.WarnString("[Audio][TempDiag][Page] Endpoint VM creation failed; endpoint_id=" + item.Id + "; name=" + (item.FriendlyName ?? "<none>") + ".", exception);
			}
		}
		AppLogger.Info($"[Audio][TempDiag][Page] Endpoint VM batch finished; rendered={num}; failed={num2}; " + $"output={OutputEndpoints.Count}; input={InputEndpoints.Count}.");
		RunActionString(new string[4] { "VisibleOutputEndpoints", "VisibleInputEndpoints", "OutputEmptyVisibility", "InputEmptyVisibility" });
		foreach (FriendlyNameModel item2 in OutputEndpoints.Concat(InputEndpoints).Where((FriendlyNameModel friendlyNameMo8) => friendlyNameMo8.Validate2()).ToList())
		{
			CleanupResourcesFriendlyNameModel(item2);
		}
	}

	private IEnumerable<FriendlyNameModel> ResolveFriendlyNameModel(IEnumerable<FriendlyNameModel> items)
	{
		IEnumerable<FriendlyNameModel> enumerable = items.Where((FriendlyNameModel friendlyNameMo9) => !friendlyNameMo9.IsPermanentlyHidden);
		if (!HideUnavailableEndpoints)
		{
			return enumerable;
		}
		return enumerable.Where((FriendlyNameModel friendlyNameMo10) => !friendlyNameMo10.IsDisabledForFilter);
	}

	private void CleanupResources()
	{
		foreach (FriendlyNameModel item in OutputEndpoints.Concat(InputEndpoints).ToList())
		{
			item.RunAction2();
		}
	}

	private void CleanupResourcesFriendlyNameModel(FriendlyNameModel friendlyNameModel)
	{
		foreach (FriendlyNameModel item in OutputEndpoints.Concat(InputEndpoints))
		{
			if (item != friendlyNameModel && item.Flow == friendlyNameModel.Flow)
			{
				item.RunAction3();
			}
		}
	}

	private void CleanupResources2(FriendlyNameModel friendlyNameModel)
	{
		if (OutputEndpoints.Concat(InputEndpoints).Any((FriendlyNameModel friendlyNameMo11) => friendlyNameMo11.Validate2()))
		{
			return;
		}
		foreach (FriendlyNameModel item in OutputEndpoints.Concat(InputEndpoints))
		{
			item.RunAction4();
		}
	}

	private void Default()
	{
		AppLogger.Info("[Audio][TempDiag][Page] Applying default preset (restore enumerated endpoint values).");
		foreach (FriendlyNameModel item in GetFriendlyNameModel())
		{
			item.CleanupResources();
		}
	}

	private void Optimal(bool enabled)
	{
		AppLogger.Info("[Audio][TempDiag][Page] Applying " + (enabled ? "maximum" : "optimal") + " format preset.");
		foreach (FriendlyNameModel item in GetFriendlyNameModel())
		{
			if (enabled)
			{
				item.SetSystemEffectsEnabled();
			}
			else
			{
				item.RunAction5();
			}
		}
	}

	private List<FriendlyNameModel> GetFriendlyNameModel()
	{
		return VisibleOutputEndpoints.Concat(VisibleInputEndpoints).ToList();
	}

	private void RunAction2()
	{
		AppLogger.Info("[Audio][TempDiag][Page] Global tweak config updated; scheduling refresh.");
		RefreshAsync("global-config-update", flag: false).ApplyTask(flag: false);
	}

	private async void OnAudioEndpointChanged(object sender, AudioEndpointChangedEventArgs e)
	{
		if (Matches(e))
		{
			AppLogger.Info("[Audio][TempDiag][Page] Duplicate property notification suppressed; endpoint_id=" + (e.EndpointId ?? "<none>") + "; property_key=" + FormatText(e) + ".");
			return;
		}
		int num = Interlocked.Increment(ref _count);
		AppLogger.Info($"[Audio][TempDiag][Page] Endpoint notification received; version={num}; " + "reason=" + e.Reason + "; endpoint_id=" + (e.EndpointId ?? "<none>") + "; property_key=" + FormatText(e) + ".");
		try
		{
			await Task.Delay(600);
			if (num == Volatile.Read(ref _count))
			{
				if ((!(e.Reason == "PropertyChanged") && !(e.Reason == "StateChanged")) || string.IsNullOrWhiteSpace(e.EndpointId))
				{
					await RefreshAsync("endpoint-notification", flag: true);
				}
				else
				{
					await UpdateUiAsync(e.EndpointId);
				}
			}
			else
			{
				AppLogger.Info($"[Audio][TempDiag][Page] Endpoint notification refresh coalesced; version={num}.");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Audio][TempDiag][Page] Failed to refresh after an endpoint notification", exception);
		}
	}

	private async Task UpdateUiAsync(string value)
	{
		if (!(await _semaphore.WaitAsync(0)))
		{
			AppLogger.Info("[Audio][TempDiag][Page] Targeted refresh skipped while another refresh is active; endpoint_id=" + value + ".");
			return;
		}
		bool flag = false;
		try
		{
			AudioEndpointInfo audioEndpointInfo = await AudioService3.GetInstance().ResolveAudioEndpointInfoAsync(value);
			if (audioEndpointInfo == null)
			{
				flag = true;
			}
			else
			{
				await Application.Current.Dispatcher.InvokeAsync(delegate
				{
					RemoveEntry(audioEndpointInfo);
				});
				AppLogger.Info("[Audio][TempDiag][Page] Targeted endpoint refresh rendered; endpoint_id=" + value + ".");
			}
		}
		finally
		{
			_semaphore.Release();
		}
		if (flag)
		{
			await RefreshAsync("targeted-endpoint-missing", flag: true);
		}
	}

	private void RemoveEntry(AudioEndpointInfo audioEndpointInfo)
	{
		ObservableCollection<FriendlyNameModel> observableCollection = ((audioEndpointInfo.Flow == AudioDataFlow.Render) ? OutputEndpoints : InputEndpoints);
		FriendlyNameModel friendlyNameModel = OutputEndpoints.Concat(InputEndpoints).FirstOrDefault((FriendlyNameModel friendlyNameMo23) => string.Equals(friendlyNameMo23.Id, audioEndpointInfo.Id, StringComparison.OrdinalIgnoreCase));
		if (friendlyNameModel != null && friendlyNameModel.Matches(audioEndpointInfo))
		{
			AppLogger.Info("[Audio][TempDiag][Page] Targeted endpoint snapshot unchanged; endpoint_id=" + audioEndpointInfo.Id + "; existing card preserved.");
			return;
		}
		int num = ((friendlyNameModel == null) ? observableCollection.Count : observableCollection.IndexOf(friendlyNameModel));
		OutputEndpoints.Remove(friendlyNameModel);
		InputEndpoints.Remove(friendlyNameModel);
		FriendlyNameModel friendlyNameModel2 = new FriendlyNameModel(audioEndpointInfo);
		friendlyNameModel2.Subscribe(CleanupResourcesFriendlyNameModel);
		friendlyNameModel2.SubscribeFriendlyNameModel(CleanupResources2);
		observableCollection.Insert((num < 0 || num > observableCollection.Count) ? observableCollection.Count : num, friendlyNameModel2);
		if (friendlyNameModel2.Validate2())
		{
			CleanupResourcesFriendlyNameModel(friendlyNameModel2);
		}
		RunActionString(new string[4] { "VisibleOutputEndpoints", "VisibleInputEndpoints", "OutputEmptyVisibility", "InputEmptyVisibility" });
	}

	private bool Matches(AudioEndpointChangedEventArgs e)
	{
		if (string.Equals(e.Reason, "PropertyChanged", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(e.EndpointId))
		{
			string key = e.EndpointId + "|" + FormatText(e);
			DateTime utcNow = DateTime.UtcNow;
			lock (_syncRoot)
			{
				if (_cache.TryGetValue(key, out var value) && utcNow - value < _duration)
				{
					return true;
				}
				_cache[key] = utcNow;
				return false;
			}
		}
		return false;
	}

	private static string FormatText(AudioEndpointChangedEventArgs e)
	{
		if (e.PropertyFormatId.HasValue && e.PropertyId.HasValue)
		{
			return $"{e.PropertyFormatId.Value:D}/{e.PropertyId.Value}";
		}
		return "<none>";
	}

	private async Task<bool> RunSynchronizedAsync()
	{
		await _semaphore.WaitAsync();
		return true;
	}

	private void ExecuteDefault(object value)
	{
		Default();
	}

	private void ExecuteOptimal(object value)
	{
		Optimal(enabled: false);
	}

	private void ExecuteMaximum(object value)
	{
		Optimal(enabled: true);
	}

	private void ExecuteRefresh(object value)
	{
		RefreshAsync("manual", flag: false).ApplyTask(flag: false);
	}
}
