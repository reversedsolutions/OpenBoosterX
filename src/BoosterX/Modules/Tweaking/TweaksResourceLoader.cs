using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Domain.Tweaks;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.Modules.Tweaking.Modules.CleanUp;
using BoosterX.Modules.Tweaking.Modules.Debloat;
using BoosterX.Modules.Tweaking.Modules.Interrupts;
using BoosterX.UI;

namespace BoosterX.Modules.Tweaking;

internal sealed class TweaksResourceLoader
{
	private sealed class SubEntry : ObservableCollection<NameBModel>
	{
		public SubEntry()
		{
		}

		public SubEntry(IEnumerable<NameBModel> items)
			: base(items)
		{
		}

		public void ResetState(IEnumerable<NameBModel> items)
		{
			CheckReentrancy();
			base.Items.Clear();
			foreach (NameBModel item in items)
			{
				base.Items.Add(item);
			}
			OnPropertyChanged(new PropertyChangedEventArgs("Count"));
			OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}

	public sealed class DataContextItem : ObservableViewModelBase
	{
		private ObservableCollection<NameBModel> _dataContext = new SubEntry();

		private List<JsonTweakModel> _models = new List<JsonTweakModel>();

		public ObservableCollection<NameBModel> DataContext
		{
			get
			{
				return _dataContext;
			}
			set
			{
				if (value == null)
				{
					value = new SubEntry();
				}
				if (_dataContext != value)
				{
					_dataContext.CollectionChanged -= OnNotifyCollectionChanged;
					if (SetProperty(ref _dataContext, value, "DataContext", null, Array.Empty<string>()))
					{
						_dataContext.CollectionChanged += OnNotifyCollectionChanged;
					}
				}
			}
		}

		public List<JsonTweakModel> Models
		{
			get
			{
				return _models;
			}
			set
			{
				SetProperty(ref _models, value, "Models", null, Array.Empty<string>());
			}
		}

		public Type Type { get; set; }

		public string JsonPath { get; set; }

		public bool ModelsReady { get; set; }

		public bool DataContextReady { get; set; }

		public List<string> Settings { get; set; } = new List<string>();


		public DataContextItem(Type type, string text)
		{
			_dataContext.CollectionChanged += OnNotifyCollectionChanged;
			Type = type;
			JsonPath = text;
		}

		private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("DataContext");
		}
	}

	public delegate void EventCallback();

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private static readonly HashSet<Type> __set = new HashSet<Type>
	{
		typeof(BasicSettings),
		typeof(TelemetryPage),
		typeof(TasksPage),
		typeof(CustomizationPage),
		typeof(SecurityPage),
		typeof(RegistryTweaksPage),
		typeof(PowerSettings)
	};

	private static readonly HashSet<Type> __set2 = new HashSet<Type> { typeof(InterruptsPage) };

	private static EventCallback _eventCallback;

	private static readonly CoreItem25 _coreItem25 = new CoreItem25();

	public static readonly List<DataContextItem> List = new List<DataContextItem>(11)
	{
		new DataContextItem(typeof(BasicSettings), "BoosterX.Resources.Data.Json.BasicSettingsTweaks.json"),
		new DataContextItem(typeof(PowerSettings), "BoosterX.Resources.Data.Json.PowerSettings.json"),
		new DataContextItem(typeof(RegistryTweaksPage), "BoosterX.Resources.Data.Json.RegistryTweaks.json"),
		new DataContextItem(typeof(CleanupPage), "BoosterX.Resources.Data.Json.CleanUp.json"),
		new DataContextItem(typeof(DebloatPage), "BoosterX.Resources.Data.Json.Debloat.json"),
		new DataContextItem(typeof(TelemetryPage), "BoosterX.Resources.Data.Json.WindowsTelemetry.json"),
		new DataContextItem(typeof(TasksPage), "BoosterX.Resources.Data.Json.Tasks.json"),
		new DataContextItem(typeof(CustomizationPage), "BoosterX.Resources.Data.Json.Customization.json"),
		new DataContextItem(typeof(SecurityPage), "BoosterX.Resources.Data.Json.Security.json"),
		new DataContextItem(typeof(InterruptsPage), "BoosterX.Resources.Data.Json.Interrupts.json"),
		new DataContextItem(typeof(PlaceboPage), "BoosterX.Resources.Data.Json.Placebo.json")
	};

	public static readonly List<DataContextItem> List2 = new List<DataContextItem>(10)
	{
		new DataContextItem(typeof(BasicSettings), "BoosterX.Resources.Data.Json.BasicSettingsTweaks.json"),
		new DataContextItem(typeof(PowerSettings), "BoosterX.Resources.Data.Json.PowerSettings.json"),
		new DataContextItem(typeof(RegistryTweaksPage), "BoosterX.Resources.Data.Json.RegistryTweaks.json"),
		new DataContextItem(typeof(DebloatPage), "BoosterX.Resources.Data.Json.Debloat.json"),
		new DataContextItem(typeof(TelemetryPage), "BoosterX.Resources.Data.Json.WindowsTelemetry.json"),
		new DataContextItem(typeof(TasksPage), "BoosterX.Resources.Data.Json.Tasks.json"),
		new DataContextItem(typeof(CustomizationPage), "BoosterX.Resources.Data.Json.Customization.json"),
		new DataContextItem(typeof(SecurityPage), "BoosterX.Resources.Data.Json.Security.json"),
		new DataContextItem(typeof(InterruptsPage), "BoosterX.Resources.Data.Json.Interrupts.json"),
		new DataContextItem(typeof(PlaceboPage), "BoosterX.Resources.Data.Json.Placebo.json")
	};

	public static void Subscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Combine(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void Unsubscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Remove(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	private static List<NameBModel> ResolveNameBModel(Type type, List<NameBModel> items)
	{
		if (!__set.Contains(type) || items.Count == 0)
		{
			return items;
		}
		List<NameBModel> list = new List<NameBModel>(items.Count);
		Dictionary<string, List<NameBModel>> dictionary = new Dictionary<string, List<NameBModel>>();
		List<string> list2 = new List<string>();
		foreach (NameBModel item in items)
		{
			string text = FormatText(type, item);
			if (string.IsNullOrWhiteSpace(text))
			{
				list.Add(item);
				continue;
			}
			if (!dictionary.TryGetValue(text, out var value))
			{
				value = (dictionary[text] = new List<NameBModel>());
				list2.Add(text);
			}
			value.Add(item);
		}
		foreach (string item2 in list2)
		{
			list.AddRange(dictionary[item2]);
		}
		CleanupResources(type, list);
		return list;
	}

	private static void CleanupResources(Type type, IEnumerable<NameBModel> items)
	{
		if (!__set.Contains(type))
		{
			return;
		}
		List<NameBModel> list = items.ToList();
		foreach (NameBModel item in list)
		{
			item.CategoryHeader = string.Empty;
		}
		string text = null;
		foreach (NameBModel item2 in list.Where((NameBModel nameBModel32) => nameBModel32.ModeVisibility == Visibility.Visible))
		{
			string text2 = FormatText(type, item2);
			if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text, text2))
			{
				text = text2;
				item2.CategoryHeader = LocalizationService.GetString(text);
			}
		}
	}

	private static string FormatText(Type type, NameBModel nameBModel)
	{
		if (!(type == typeof(PowerSettings)))
		{
			return nameBModel.CategoryGroupKey;
		}
		return nameBModel.GetText3();
	}

	private static List<JsonTweakModel> ResolveJsonTweakModel(DataContextItem dataContextItem, bool flag)
	{
		if (dataContextItem.ModelsReady && !flag)
		{
			return dataContextItem.Models;
		}
		if (flag && dataContextItem.Type == typeof(CustomizationPage))
		{
			WmiQueryHelper.RunAction();
		}
		List<JsonTweakModel> list = (ClientConfigManifestService.GetInstance().Compute<List<IsEditableDto>>(dataContextItem.JsonPath) ?? new List<IsEditableDto>()).Where(TweakCheckerService.ContainsItem).Select((IsEditableDto isEditableDto88) => new JsonTweakModel(isEditableDto88, dataContextItem.Type, $"{dataContextItem.Type.FullName}|{isEditableDto88.Id:N}")).ToList();
		dataContextItem.Models = list;
		dataContextItem.ModelsReady = true;
		dataContextItem.Settings = list.Select((JsonTweakModel jsonTweakModel33) => jsonTweakModel33.GetText()).ToList();
		if (flag)
		{
			dataContextItem.DataContextReady = false;
		}
		return list;
	}

	internal static List<JsonTweakModel> ResolveJsonTweakModelIsEditableDto(IEnumerable<IsEditableDto> items, Type type)
	{
		return (items ?? Enumerable.Empty<IsEditableDto>()).Select((IsEditableDto isEditableDto66, int count66P1) => new JsonTweakModel(isEditableDto66, type, $"{type.FullName}|{count66P1}|{isEditableDto66.Name}")).Where((JsonTweakModel jsonTweakModel34) => jsonTweakModel34.Validate2()).ToList();
	}

	public static async Task<ObservableCollection<NameBModel>> UpdateUiAsync(Type type, bool flag)
	{
		await _semaphore.WaitAsync();
		try
		{
			DataContextItem dataContextItem = List2.FirstOrDefault((DataContextItem dataContextIte6) => dataContextIte6.Type == type);
			if (dataContextItem == null)
			{
				return null;
			}
			List<string> first = ResolveString(type);
			List<JsonTweakModel> list2 = await Task.Run(() => ResolveJsonTweakModel(dataContextItem, flag));
			if (!dataContextItem.DataContextReady || flag)
			{
				if (type == typeof(PowerSettings))
				{
					_eventCallback?.Invoke();
				}
				TweakQueueManager.GetInstance().RemoveEntry(first.Concat(ResolveString(type)).Distinct().ToList());
				List<NameBModel> list = await Task.Run(() => ResolveNameBModel(type, list2.Select((JsonTweakModel jsonTweakModel7) => new NameBModel(jsonTweakModel7.GetIsEditableDto(), type, flag2: false, jsonTweakModel7.GetText())).ToList()));
				await Application.Current.Dispatcher.InvokeAsync(delegate
				{
					if (dataContextItem.DataContext is SubEntry subEntry)
					{
						subEntry.ResetState(list);
					}
					else
					{
						dataContextItem.DataContext = new SubEntry(list);
					}
				}, DispatcherPriority.Background);
				dataContextItem.DataContextReady = true;
			}
			return dataContextItem.DataContext;
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			return new ObservableCollection<NameBModel>();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task<List<JsonTweakModel>> RunSynchronizedAsync(Type type, bool flag)
	{
		await _semaphore.WaitAsync();
		try
		{
			DataContextItem dataContextItem = List2.FirstOrDefault((DataContextItem dataContextIte13) => dataContextIte13.Type == type);
			if (dataContextItem == null)
			{
				return new List<JsonTweakModel>();
			}
			return await Task.Run(() => ResolveJsonTweakModel(dataContextItem, flag).ToList());
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			return new List<JsonTweakModel>();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task CleanupResourcesAsync()
	{
		foreach (DataContextItem item in List2.Where((DataContextItem dataContextIte35) => dataContextIte35.DataContext.Count > 0))
		{
			await UpdateUiAsync(item.Type, flag: true);
		}
	}

	public static async Task CleanupResourcesAsync2()
	{
		await CleanupResourcesAsync();
		foreach (DataContextItem item in List2.Where((DataContextItem dataContextIte36) => dataContextIte36.DataContextReady))
		{
			foreach (NameBModel item2 in item.DataContext.Where((NameBModel nameBModel37) => nameBModel37.IsEnabled3 || !nameBModel37.Validate2()))
			{
				TweakQueueManager.GetInstance().ValidateString<JsonTweakService>(item2.GetText());
			}
		}
		UpdateUi();
	}

	public static int CalculateValue(Type type)
	{
		return List2.FirstOrDefault((DataContextItem dataContextIte84) => dataContextIte84.Type == type)?.Settings.Count ?? 0;
	}

	public static List<string> ResolveString(Type type)
	{
		return List2.FirstOrDefault((DataContextItem dataContextIte86) => dataContextIte86.Type == type)?.Settings.ToList() ?? new List<string>();
	}

	public static async Task UpdateAsync()
	{
		await Task.WhenAll(List2.Select((DataContextItem dataContextIte38) => UpdateUiAsync(dataContextIte38.Type, flag: true)));
	}

	public static async Task<NameBModel> ResolveNameBModelAsync(string value)
	{
		string text = LocalizationService.GetString(value);
		await Task.WhenAll(List2.Select((DataContextItem dataContextIte39) => UpdateUiAsync(dataContextIte39.Type, flag: false)));
		await ValidateAsync();
		return List2.SelectMany((DataContextItem dataContextIte40) => dataContextIte40.DataContext).FirstOrDefault((NameBModel nameBModel74) => nameBModel74.GetText2() == text);
	}

	public static async Task<List<NameBModel>> GetListAsync()
	{
		await Task.WhenAll(List2.Select((DataContextItem dataContextIte41) => UpdateUiAsync(dataContextIte41.Type, flag: false)));
		await ValidateAsync();
		return List2.SelectMany((DataContextItem dataContextIte42) => dataContextIte42.DataContext).ToList();
	}

	public static async Task<List<JsonTweakModel>> ResolveListAsync(bool enabled)
	{
		return (await Task.WhenAll(List2.Select((DataContextItem dataContextIte64) => RunSynchronizedAsync(dataContextIte64.Type, enabled)))).SelectMany((List<JsonTweakModel> items43) => items43).ToList();
	}

	internal static async Task<List<JsonTweakModel>> RunSynchronizedAsync2()
	{
		await _semaphore.WaitAsync();
		try
		{
			List<JsonTweakModel> list = new List<JsonTweakModel>();
			foreach (DataContextItem item in List2)
			{
				try
				{
					List<IsEditableDto> items = _coreItem25.Compute<List<IsEditableDto>>(item.JsonPath) ?? new List<IsEditableDto>();
					list.AddRange(ResolveJsonTweakModelIsEditableDto(items, item.Type));
				}
				catch (Exception exception)
				{
					AppLogger.LogError(exception);
				}
			}
			return list;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static void UpdateUi()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null || dispatcher.CheckAccess())
		{
			CleanupResources3();
		}
		else
		{
			dispatcher.Invoke(CleanupResources3);
		}
	}

	internal static int CalculateValueTweakingMode(TweakingMode tweakingMode)
	{
		List<NameBModel> list = List2.Where((DataContextItem dataContextIte45) => dataContextIte45.DataContextReady).SelectMany((DataContextItem dataContextIte46) => dataContextIte46.DataContext.Select((NameBModel nameBModel19) => new
		{
			Type = dataContextIte46.Type,
			Tweak = nameBModel19
		})).Where(input47 => input47.Tweak.HasChanges)
			.Where(input76 => (tweakingMode == TweakingMode.Safe && __set2.Contains(input76.Type)) || !input76.Tweak.IsValidTweakingMode(tweakingMode))
			.Select(input48 => input48.Tweak)
			.ToList();
		foreach (NameBModel item in list)
		{
			item.RunAction14();
		}
		return list.Count;
	}

	public static void CleanupResources2()
	{
		try
		{
			foreach (DataContextItem item in List2.Where((DataContextItem dataContextIte49) => dataContextIte49.DataContextReady))
			{
				foreach (NameBModel item2 in item.DataContext)
				{
					item2.RunAction17();
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
		}
	}

	public static async Task<bool> ValidateAsync()
	{
		return await IsValidTypeAsync(List2.Select((DataContextItem dataContextIte50) => dataContextIte50.Type));
	}

	internal static async Task<bool> IsValidTypeAsync(IEnumerable<Type> items)
	{
		HashSet<Type> _set = items.ToHashSet();
		int num = 0;
		while (List2.Where((DataContextItem dataContextIte21) => _set.Contains(dataContextIte21.Type)).Any((DataContextItem dataContextIte51) => !dataContextIte51.DataContextReady || dataContextIte51.DataContext.Any((NameBModel nameBModel52) => !nameBModel52._isEnabled3)))
		{
			await Task.Delay(20);
			if (num++ > 1000)
			{
				return false;
			}
		}
		return true;
	}

	public static async Task ApplyTypeAsync(Type type)
	{
		await CleanupResourcesAsyncType(type, delegate(NameBModel nameBModel53)
		{
			nameBModel53.RunAction10();
		});
	}

	public static async Task ApplyTypeAsyncType(Type type)
	{
		await CleanupResourcesAsyncType(type, delegate(NameBModel nameBModel54)
		{
			nameBModel54.RunAction11();
		});
	}

	public static async Task ApplyTypeAsync2(Type type)
	{
		await CleanupResourcesAsyncType(type, delegate(NameBModel nameBModel55)
		{
			nameBModel55.RunAction12();
		});
	}

	private static async Task CleanupResourcesAsyncType(Type type, Action<NameBModel> callback)
	{
		DataContextItem dataContextItem = List2.FirstOrDefault((DataContextItem dataContextIte80) => dataContextIte80.Type == type);
		if (dataContextItem == null)
		{
			return;
		}
		if (!dataContextItem.DataContextReady)
		{
			await UpdateUiAsync(type, flag: false);
		}
		List<NameBModel> list = dataContextItem.DataContext.Where((NameBModel nameBModel56) => nameBModel56.Validate2() && !nameBModel56.IsEnabled3).ToList();
		await Task.WhenAll(list.Select((NameBModel nameBModel57) => nameBModel57.GetTask()));
		foreach (NameBModel item in list)
		{
			callback(item);
		}
		await Task.WhenAll(list.Select((NameBModel nameBModel58) => nameBModel58.GetTask2()));
	}

	public static async Task<List<TypeDto2>> GetListAsync2()
	{
		List<TypeDto2> list = new List<TypeDto2>();
		foreach (DataContextItem item in List2)
		{
			List<JsonTweakModel> list2;
			try
			{
				list2 = await RunSynchronizedAsync(item.Type, flag: false);
			}
			catch (Exception exception)
			{
				AppLogger.Error("[BackUp] Failed to load JSON tweak models for " + item.Type.Name, exception);
				continue;
			}
			foreach (JsonTweakModel item2 in list2)
			{
				if (!item2.Validate2() || !TweakingModeControllerService.GetInstance().IsValidIsEditableDto(item2.GetIsEditableDto()) || !CryptoHelper.IsValidIsEditableDto(item2.GetIsEditableDto()))
				{
					continue;
				}
				string text;
				try
				{
					text = item2.FormatText(enabled: false);
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "UNAVAILABLE";
					}
				}
				catch (Exception exception2)
				{
					AppLogger.WarnString("[BackUp] Failed to collect JSON tweak state for " + item2.GetText2(), exception2);
					text = "UNAVAILABLE";
				}
				TypeDto2 typeDto = new TypeDto2
				{
					Type = AutorunsMode.Json,
					Name = item2.GetText2(),
					State = text
				};
				string text2;
				string[] obj;
				object obj2;
				if (!string.Equals(text, "UNAVAILABLE", StringComparison.Ordinal))
				{
					ByteManager byteManager;
					switch (CryptoHelper.TryResolve(item2.GetIsEditableDto(), text, out byteManager, out text2))
					{
					case (CryptoResult)0:
						typeDto.Byte = byteManager.GetByte();
						typeDto.Byte2 = byteManager.GetByte2();
						typeDto.Name2 = byteManager.GetText();
						break;
					case (CryptoResult)2:
						typeDto.State = "UNAVAILABLE";
						break;
					}
					if (!string.IsNullOrWhiteSpace(text2))
					{
						obj = new string[6]
						{
							"[BackUp][JsonV2] name=",
							item2.GetText2(),
							"; page=",
							null,
							null,
							null
						};
						Type type = item2.GetType();
						if ((object)type != null)
						{
							obj2 = type.Name;
							if (obj2 != null)
							{
								goto IL_01dd;
							}
						}
						obj2 = "unknown";
						goto IL_01dd;
					}
				}
				goto IL_01f5;
				IL_01f5:
				list.Add(typeDto);
				continue;
				IL_01dd:
				obj[3] = (string)obj2;
				obj[4] = "; ";
				obj[5] = text2;
				AppLogger.Warn(string.Concat(obj));
				goto IL_01f5;
			}
		}
		return list;
	}

	public static void RunAction()
	{
		_eventCallback?.Invoke();
	}

	internal static void CleanupResources3()
	{
		foreach (DataContextItem item in List2.Where((DataContextItem dataContextIte44) => dataContextIte44.DataContextReady))
		{
			foreach (NameBModel item2 in item.DataContext)
			{
				item2.RunAction4();
			}
			CleanupResources(item.Type, item.DataContext);
		}
	}
}
