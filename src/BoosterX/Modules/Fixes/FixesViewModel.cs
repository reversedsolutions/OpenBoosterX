using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking;
using Material.Icons;
using WinCopies.Util;

namespace BoosterX.Modules.Fixes;

internal sealed class FixesViewModel : ObservableViewModelBase
{
	internal sealed class KeyItem : ObservableViewModelBase
	{
		private readonly Action<string> _callback;

		private bool _isSelected;

		private bool _isEnabled;

		public string Key { get; }

		public string DisplayName { get; }

		public MaterialIconKind Icon { get; }

		public bool IsSelected
		{
			get
			{
				return _isSelected;
			}
			set
			{
				if (_isSelected != value)
				{
					_isSelected = value;
					OnPropertyChanged("IsSelected");
					if (_isSelected && !_isEnabled)
					{
						_callback?.Invoke(Key);
					}
				}
			}
		}

		public KeyItem(string value, string text, MaterialIconKind materialIconKind, Action<string> callback)
		{
			Key = value;
			DisplayName = text;
			Icon = materialIconKind;
			_callback = callback;
		}

		public void SetIsSelected(bool enabled, bool flag)
		{
			_isEnabled = flag;
			try
			{
				IsSelected = enabled;
			}
			finally
			{
				_isEnabled = false;
			}
		}
	}

	private readonly AnimationOpacityModel2 _animationOpacity;

	private readonly Task _task;

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly ObservableCollection<KeyItem> _categories = new ObservableCollection<KeyItem>();

	private string _selectedCategoryKey = "__popular__";

	private bool _isEnabled;

	private RelayCommand _updateCommand;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	private ObservableCollection<NameEngModel> _problemsAll = new ObservableCollection<NameEngModel>();

	private ObservableCollection<LinkIdModel> _items = new ObservableCollection<LinkIdModel>();

	private ObservableCollection<PossibleModel> _items2 = new ObservableCollection<PossibleModel>();

	private ObservableCollection<WinServiceWrapperViewModelService> _items3 = new ObservableCollection<WinServiceWrapperViewModelService>();

	private string _search = LocalizationService.GetString("Search");

	private bool _isAll;

	public ObservableCollection<KeyItem> Categories => _categories;

	public string SelectedCategoryKey
	{
		get
		{
			return _selectedCategoryKey;
		}
		set
		{
			if (!string.Equals(_selectedCategoryKey, value, StringComparison.OrdinalIgnoreCase))
			{
				_selectedCategoryKey = value;
				OnPropertyChanged("SelectedCategoryKey");
				CleanupResources();
				RunAction4();
			}
		}
	}

	public RelayCommand UpdateCommand => _updateCommand ?? (_updateCommand = new RelayCommand(Refresh));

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

	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public double MainOpacity => _animationOpacity.MainOpacity;

	public ObservableCollection<NameEngModel> ProblemsAll
	{
		get
		{
			return _problemsAll;
		}
		set
		{
			_problemsAll = value;
			OnPropertyChanged("ProblemsAll");
		}
	}

	public string Search
	{
		get
		{
			return _search;
		}
		set
		{
			_search = value;
			SelectedCategoryKey = "__all__";
			IsPossible = false;
			OnPropertyChanged("Search");
		}
	}

	public bool IsAll
	{
		get
		{
			return !_isAll;
		}
		set
		{
			_isAll = !value;
			OnPropertyChanged("IsAll");
		}
	}

	public bool IsPossible
	{
		get
		{
			return _isAll;
		}
		set
		{
			_isAll = value;
			OnPropertyChanged("IsPossible");
			OnPropertyChanged("IsAll");
			RunAction4();
		}
	}

	public FixesViewModel()
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged);
		_animationOpacity.RunAction3();
		_task = AddEntryAsync();
	}

	private async Task AddEntryAsync()
	{
		try
		{
			await Task.WhenAll(new List<Task>
			{
				UpdateUiAsync2(),
				UpdateUiAsync()
			});
			ObservableCollection<NameEngModel> problemsAll = ProblemsAll;
			IEnumerable<NameEngModel> array = _items;
			problemsAll.AddRange(in array);
			ObservableCollection<NameEngModel> problemsAll2 = ProblemsAll;
			array = _items2;
			problemsAll2.AddRange(in array);
			CleanupResources2();
			SetSelectedCategoryKey2();
			RunAction4();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Fixes] Initial analysis failed.", exception);
		}
		finally
		{
			RunAction3();
		}
	}

	internal async Task RunSynchronizedAsync()
	{
		await _task;
		await _semaphore.WaitAsync();
		_semaphore.Release();
	}

	internal void RunAction2()
	{
		Search = string.Empty;
		IsPossible = false;
		SelectedCategoryKey = "__all__";
		RunAction4();
	}

	internal async Task RunSynchronizedAsync2()
	{
		await _task;
		await _semaphore.WaitAsync();
		try
		{
			List<NameModel13> items = await ResolveListAsync(UpdateAsync3, CreateBoolean, Repair_MicrosoftStoreService.GetListAsync2);
			string text = SelectedCategoryKey;
			AddEntry(_items2, ProblemsAll, items);
			SetSelectedCategoryKey2();
			SelectedCategoryKey = (Categories.Any((KeyItem keyItem39) => keyItem39.Key == text) ? text : "__all__");
			RunAction4();
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal static async Task<List<NameModel13>> ResolveListAsync(Func<Task> selector, Func<bool> selector2, Func<Task<List<NameModel13>>> selector3)
	{
		List<NameModel13> result;
		do
		{
			await selector();
			result = await selector3();
		}
		while (selector2());
		return result;
	}

	internal static void AddEntry(IList<PossibleModel> items, IList<NameEngModel> items2, IEnumerable<NameModel13> items3)
	{
		PossibleModel[] array = items.Where((PossibleModel possibleModel25) => possibleModel25.Validate2()).ToArray();
		foreach (PossibleModel item in array)
		{
			items.Remove(item);
			items2.Remove(item);
		}
		foreach (NameModel13 item3 in items3)
		{
			PossibleModel item2 = new PossibleModel(item3);
			items.Add(item2);
			items2.Add(item2);
		}
	}

	private async void RunActionString(string value, SolidColorBrush brush)
	{
		while (StatusOpacity != 0.0)
		{
			StatusOpacity -= 0.1;
			if (StatusOpacity < 0.05)
			{
				StatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusText = value;
		while (StatusOpacity != 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}

	private void RunAction3()
	{
		_animationOpacity.RunAction2();
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChanged");
	}

	private async Task UpdateUiAsync()
	{
		PossibleModel[] possibleModelArray = (await Repair_MicrosoftStoreService.GetListAsync()).Select((NameModel13 nameModel1326) => new PossibleModel(nameModel1326)).ToArray();
		await Task.WhenAll(possibleModelArray.Select((PossibleModel possibleModel27) => possibleModel27.UpdateAsync3()));
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			PossibleModel[] array = possibleModelArray;
			foreach (PossibleModel item in array)
			{
				_items2.Add(item);
			}
		});
	}

	private async Task UpdateUiAsync2()
	{
		_items3 = WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: true).AllServices;
		await WinServicesTotalControllerService.UpdateAsync();
		Dictionary<string, ServiceNameDto> dictionary = TweaksResourceLoader2.GetInstance().GetDictionary();
		List<ServicesModel> list = new List<ServicesModel>();
		foreach (KeyValuePair<string, ServiceNameDto> keyValuePair in dictionary)
		{
			if (keyValuePair.Value.WillBrakeLoc.Count() == 0 || keyValuePair.Value.WillBrakeLoc[0].IsNullOrEmptyOrLiteralNull())
			{
				continue;
			}
			int count;
			for (count = 0; count < keyValuePair.Value.WillBrakeLoc.Count; count++)
			{
				try
				{
					string @string = LocalizationService.GetString(keyValuePair.Value.WillBrakeLoc[count]);
					if (list.Any((ServicesModel servicesModel9) => servicesModel9.GetText() == keyValuePair.Value.WillBrakeLoc[count]))
					{
						list.Find((ServicesModel servicesModel10) => servicesModel10.GetText() == keyValuePair.Value.WillBrakeLoc[count]).Services.Add(keyValuePair.Key);
						continue;
					}
					List<ServicesModel> list2 = list;
					ServicesModel servicesModel29 = new ServicesModel();
					servicesModel29.Name = @string;
					servicesModel29.SetText(keyValuePair.Value.WillBrakeLoc[count]);
					servicesModel29.Services = new List<string> { keyValuePair.Key };
					servicesModel29.SetObservableCollection(_items3);
					list2.Add(servicesModel29);
				}
				catch (Exception exception)
				{
					AppLogger.LogError(exception);
				}
			}
		}
		list = list.OrderBy((ServicesModel servicesModel28) => servicesModel28.Name).ToList();
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			_items.Clear();
			list.ForEach(delegate(ServicesModel servicesModel3)
			{
				_items.Add(new LinkIdModel(servicesModel3));
			});
		});
	}

	private void CleanupResources()
	{
		foreach (KeyItem category in _categories)
		{
			category.SetIsSelected(string.Equals(category.Key, _selectedCategoryKey, StringComparison.OrdinalIgnoreCase), flag: true);
		}
	}

	private void SetSelectedCategoryKey(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			value = "__all__";
		}
		if (string.Equals(_selectedCategoryKey, value, StringComparison.OrdinalIgnoreCase))
		{
			RunAction4();
		}
		else
		{
			SelectedCategoryKey = value;
		}
	}

	private void SetSelectedCategoryKey2()
	{
		Dictionary<string, KeyItem> dictionary = new Dictionary<string, KeyItem>(StringComparer.OrdinalIgnoreCase);
		foreach (NameEngModel item in ProblemsAll)
		{
			CoreItem19.KeyItem keyItem30 = item.Category ?? CoreItem19.CategoriesItem2.ResolveKeyItemString(item.NameEng, null);
			if (!dictionary.ContainsKey(keyItem30.Key))
			{
				dictionary[keyItem30.Key] = new KeyItem(keyItem30.Key, keyItem30.DisplayName, keyItem30.Icon, SetSelectedCategoryKey);
			}
		}
		_categories.Clear();
		_categories.Add(new KeyItem("__popular__", LocalizationService.GetString("ProblemCategoryPopular"), MaterialIconKind.StarBox, SetSelectedCategoryKey));
		_categories.Add(new KeyItem("__all__", LocalizationService.GetString("AllFixes"), MaterialIconKind.ViewGrid, SetSelectedCategoryKey));
		_categories.Add(new KeyItem("__possible__", GetText(), MaterialIconKind.AlertCircleOutline, SetSelectedCategoryKey));
		foreach (KeyItem item2 in dictionary.Values.OrderBy((KeyItem keyItem29) => keyItem29.DisplayName, StringComparer.CurrentCultureIgnoreCase))
		{
			_categories.Add(item2);
		}
		SelectedCategoryKey = "__popular__";
		CleanupResources();
	}

	private async void RunAction4()
	{
		await Application.Current.Dispatcher.InvokeAsync(CleanupResources3);
	}

	private void CleanupResources2()
	{
		foreach (LinkIdModel item in _items)
		{
			item.RunAction2();
		}
		foreach (PossibleModel item2 in _items2)
		{
			item2.UpdateAsync3();
		}
	}

	private static string GetText()
	{
		return LocalizationService.GetString("possibleproblems").TrimEnd('.', ' ');
	}

	private async void Refresh(object value)
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		try
		{
			await _task;
			foreach (LinkIdModel item in _items)
			{
				item.RunAction2();
				RunActionString(" ", VisualUtils.mainColor);
			}
			PossibleModel[] array = _items2.Where((PossibleModel possibleModel21) => !possibleModel21.Validate2()).ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				await array[i].UpdateAsync3();
				RunActionString(" ", VisualUtils.mainColor);
			}
			await RunSynchronizedAsync2();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[Fixes] Refresh failed.", exception);
		}
		finally
		{
			_isEnabled = false;
		}
	}

	private Task UpdateAsync3()
	{
		return Task.WhenAll(_items2.Where((PossibleModel possibleModel22) => possibleModel22.Validate2()).Select((PossibleModel possibleModel23) => possibleModel23.GetTask()));
	}

	private bool CreateBoolean()
	{
		return _items2.Any((PossibleModel possibleModel24) => possibleModel24.Validate2() && possibleModel24.RunFixOnRun);
	}

	private void CleanupResources3()
	{
		string search = _search;
		bool flag = !search.IsNullOrEmptyOrLiteralNull() && !string.Equals(search, LocalizationService.GetString("Search"), StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(_selectedCategoryKey, "__popular__", StringComparison.OrdinalIgnoreCase);
		bool flag3 = string.Equals(_selectedCategoryKey, "__possible__", StringComparison.OrdinalIgnoreCase);
		bool flag4 = !string.Equals(_selectedCategoryKey, "__all__", StringComparison.OrdinalIgnoreCase) && !flag2 && !flag3;
		bool flag5 = _isAll || flag3;
		foreach (NameEngModel item in ProblemsAll)
		{
			bool flag6 = true;
			if (flag5 && !item.Possible)
			{
				flag6 = false;
			}
			if (flag6 && flag2 && !(item is PossibleModel))
			{
				flag6 = false;
			}
			if (flag6 && flag4 && !string.Equals(item.CategoryKey, _selectedCategoryKey, StringComparison.OrdinalIgnoreCase))
			{
				flag6 = false;
			}
			if (flag6 && flag && !item.Name.Validate(search) && !item.NameEng.Validate(search) && !item.SearchInfo.Validate(search))
			{
				flag6 = false;
			}
			item.Visibility = ((!flag6) ? Visibility.Collapsed : Visibility.Visible);
		}
	}
}
