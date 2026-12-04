using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.Tweaking;
using BoosterX.Modules.Tweaking.Modules.Winfeatures;

namespace BoosterX.Core;

internal sealed class WinFeaturesService : ObservableViewModelBase
{
	private bool _featuresLoaded;

	public Exception Exception;

	private ObservableCollection<NameBModel> _tweaks = new ObservableCollection<NameBModel>();

	private readonly List<string> _list = new List<string>();

	private readonly ConcurrentDictionary<string, NameBModel> _cache = new ConcurrentDictionary<string, NameBModel>();

	private readonly ConcurrentDictionary<string, NameBModel> _cache2 = new ConcurrentDictionary<string, NameBModel>();

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public bool FeaturesLoaded
	{
		get
		{
			return _featuresLoaded;
		}
		private set
		{
			_featuresLoaded = value;
			OnPropertyChanged("FeaturesLoaded");
		}
	}

	public ObservableCollection<NameBModel> Tweaks
	{
		get
		{
			return _tweaks;
		}
		set
		{
			_tweaks = value;
			OnPropertyChanged("Tweaks");
		}
	}

	public Task LoadTask { get; private set; }

	public WinFeaturesService()
	{
		Tweaks.CollectionChanged += OnNotifyCollectionChanged;
		LoadTask = UpdateUiAsync(enabled: false);
	}

	public Task UpdateAsyncBoolean(bool enabled)
	{
		LoadTask = UpdateUiAsync(enabled);
		return LoadTask;
	}

	private async Task UpdateUiAsync(bool enabled)
	{
		await _semaphore.WaitAsync();
		try
		{
			Exception = null;
			FeaturesLoaded = false;
			List<string> list2 = _list.ToList();
			List<EnableModel> list = new List<EnableModel>();
			string text = typeof(FeaturesPage).FullName + "|";
			foreach (KeyValuePair<string, TweakQueueManager.RequiresProEntry> item in TweakQueueManager.GetInstance().GetDictionary().Values.SelectMany((Dictionary<string, TweakQueueManager.RequiresProEntry> map13) => map13).Where((KeyValuePair<string, TweakQueueManager.RequiresProEntry> keyValuePair2) => keyValuePair2.Key.StartsWith(text, StringComparison.Ordinal)))
			{
				TweakQueueManager.RequiresProEntry value = item.Value;
				if (value.GetBoosterXService4() is JsonTweakService jsonTweakService && jsonTweakService.Validate() && value.GetValue() is CustomValueModel2 customValueModel)
				{
					try
					{
						list.AddRange(jsonTweakService.ResolveEnableModel(customValueModel));
					}
					catch (Exception exception)
					{
						AppLogger.WarnString("[WinFeatures] Could not project pending selection during refresh", exception);
					}
				}
			}
			Application.Current.Dispatcher.Invoke(delegate
			{
				Tweaks.Clear();
			});
			await Task.Run(async delegate
			{
				_list.Clear();
				_cache.Clear();
				_cache2.Clear();
				HashSet<string> hashSet = new HashSet<string>();
				List<EnableModel> list4 = WinFeaturesService2.GetEnableModel().Where((EnableModel enableModel4) => enableModel4.ConfigKey?.StartsWith(text, StringComparison.Ordinal) ?? false).Concat(list)
					.GroupBy((EnableModel enableModel14) => enableModel14.Name, StringComparer.OrdinalIgnoreCase)
					.Select((IGrouping<string, EnableModel> grouping15) => grouping15.Last())
					.ToList();
				FeaturesModel featuresModel = WinFeaturesService2.CreateFeaturesModel(enabled);
				foreach (StateModel feature in featuresModel.Features)
				{
					ResolveNameBModel(feature, flag: false);
				}
				foreach (KeyValuePair<string, NameBModel> item2 in _cache.ToList())
				{
					string key = item2.Key;
					NameBModel value2 = item2.Value;
					List<StateModel> list5 = featuresModel.ResolveStateModel(key);
					if (list5 != null && ByteHelper.CreateBoolean(list5))
					{
						foreach (StateModel item3 in list5)
						{
							if (!string.IsNullOrEmpty(item3.GetText()))
							{
								if (!_cache.TryGetValue(item3.GetText(), out var value3))
								{
									StateModel stateModel = new StateModel();
									stateModel.SetText(item3.GetText());
									stateModel.State = item3.State.ToString();
									StateModel stateModel2 = stateModel;
									value3 = ResolveNameBModel(stateModel2, flag: true);
								}
								value2.List.Add(value3);
								value3.Childs.Add(value2);
							}
						}
						hashSet.Add(key);
					}
				}
				Dictionary<string, NameBModel> cache = _cache.Concat(_cache2).ToDictionary((KeyValuePair<string, NameBModel> keyValuePair16) => keyValuePair16.Key, (KeyValuePair<string, NameBModel> keyValuePair17) => keyValuePair17.Value);
				foreach (string item4 in hashSet)
				{
					if (item4 != null)
					{
						cache.Remove(item4);
					}
				}
				await Task.WhenAll(_cache.Values.Concat(_cache2.Values).Select((NameBModel nameBModel18) => nameBModel18.GetTask())).ConfigureAwait(continueOnCapturedContext: false);
				List<NameBModel> list3 = new List<NameBModel>();
				foreach (string item5 in NetFx3Service.List3)
				{
					if (cache.TryGetValue(item5, out var value4))
					{
						list3.Add(value4);
						cache.Remove(item5);
					}
				}
				list3.AddRange(cache.Values);
				_list.AddRange(_cache.Values.Concat(_cache2.Values).Select((NameBModel nameBModel19) => nameBModel19.GetText()).Distinct());
				Application.Current.Dispatcher.Invoke(delegate
				{
					TweakQueueManager.GetInstance().RemoveEntry(list2);
					Tweaks = new ObservableCollection<NameBModel>(list3);
					foreach (EnableModel item6 in list4)
					{
						if ((cache.TryGetValue(item6.Name, out var value5) || _cache.TryGetValue(item6.Name, out value5) || _cache2.TryGetValue(item6.Name, out value5)) && !value5.TryGetValueString(item6.Enable ? "ON" : "OFF", out var text2))
						{
							AppLogger.Warn("[WinFeatures] Cannot restore retry selection for " + item6.Name + ": " + text2);
						}
					}
				});
				OnPropertyChanged("Tweaks");
			});
			FeaturesLoaded = true;
		}
		catch (Exception exception2)
		{
			AppLogger.LogError(Exception = exception2);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private NameBModel ResolveNameBModel(StateModel stateModel, bool flag)
	{
		if (stateModel == null)
		{
			return null;
		}
		NetFx3Service.Cache.TryGetValue(stateModel.GetText(), out var value11);
		NetFx3Service.Cache4.TryGetValue(stateModel.GetText(), out var value12);
		bool isBlocked = NetFx3Service.List2.Any((string value10) => value10 == stateModel.GetText());
		NameBModel nameBModel = new NameBModel(new IsEditableDto
		{
			Name = stateModel.GetText(),
			IconPath = value11,
			IsEditable = false,
			Level = 1,
			IsBlocked = isBlocked,
			WillBrake = ((value12 == null) ? new List<string>() : value12),
			Arguments = new List<string> { "LEVEL", "NOINSTANTAPPLY" },
			Type = "DOUBLE",
			Tweaks = new List<TweakTypeDto>
			{
				new TweakTypeDto
				{
					TweakType = "DISM",
					Path = stateModel.GetText(),
					Values = WinFeaturesService2.ResolveValueTypesDto(stateModel.GetText())
				}
			}
		}, typeof(FeaturesPage));
		if (!flag)
		{
			_cache[stateModel.GetText()] = nameBModel;
		}
		else
		{
			_cache2[stateModel.GetText()] = nameBModel;
		}
		return nameBModel;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("Tweaks");
	}
}
