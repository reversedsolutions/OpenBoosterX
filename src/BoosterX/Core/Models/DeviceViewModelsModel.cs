using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;

namespace BoosterX.Core;

internal sealed class DeviceViewModelsModel : ObservableViewModelBase
{
	private ObservableCollection<AffinityModelModel> _deviceViewModels = new ObservableCollection<AffinityModelModel>();

	private ObservableCollection<CoreModel3> _choosenDevThreads = new ObservableCollection<CoreModel3>();

	private ObservableCollection<NameBModel> _jsonTweaks = new ObservableCollection<NameBModel>();

	public ObservableCollection<AffinityModelModel> DeviceViewModels
	{
		get
		{
			return _deviceViewModels;
		}
		set
		{
			if (_deviceViewModels != value)
			{
				_deviceViewModels.CollectionChanged -= OnNotifyCollectionChanged;
				_deviceViewModels = value ?? new ObservableCollection<AffinityModelModel>();
				_deviceViewModels.CollectionChanged += OnNotifyCollectionChanged;
				OnPropertyChanged("DeviceViewModels");
			}
		}
	}

	public ObservableCollection<CoreModel3> ChoosenDevThreads
	{
		get
		{
			return _choosenDevThreads;
		}
		set
		{
			if (_choosenDevThreads != value)
			{
				_choosenDevThreads.CollectionChanged -= OnNotifyCollectionChanged;
				_choosenDevThreads = value ?? new ObservableCollection<CoreModel3>();
				_choosenDevThreads.CollectionChanged += OnNotifyCollectionChanged;
				OnPropertyChanged("ChoosenDevThreads");
			}
		}
	}

	public ObservableCollection<NameBModel> JsonTweaks
	{
		get
		{
			return _jsonTweaks;
		}
		set
		{
			if (_jsonTweaks != value)
			{
				_jsonTweaks.CollectionChanged -= OnNotifyCollectionChanged;
				_jsonTweaks = value ?? new ObservableCollection<NameBModel>();
				_jsonTweaks.CollectionChanged += OnNotifyCollectionChanged;
				OnPropertyChanged("JsonTweaks");
				OnPropertyChanged("SettingsVisibility");
			}
		}
	}

	public Visibility SettingsVisibility
	{
		get
		{
			if (_jsonTweaks.Count() <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public DeviceViewModelsModel()
	{
		_deviceViewModels.CollectionChanged += OnNotifyCollectionChanged;
		_choosenDevThreads.CollectionChanged += OnNotifyCollectionChanged;
		_jsonTweaks.CollectionChanged += OnNotifyCollectionChanged;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChanged");
		OnPropertyChanged("SettingsVisibility");
	}
}
