using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media.Imaging;

namespace BoosterX.Core;

public sealed class IconModel3 : ObservableViewModelBase
{
	private string _name;

	private string _description;

	private ObservableCollection<DeviceVMService> _devices = new ObservableCollection<DeviceVMService>();

	private bool _isDisabled = true;

	private bool _isEnabled;

	private bool? _isDisabled2;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public BitmapSource Icon => SystemManagerService10.ResolveBitmapSource(_devices.First().ClassGuid);

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
			OnPropertyChanged("Description");
		}
	}

	public ObservableCollection<DeviceVMService> Devices
	{
		get
		{
			return _devices;
		}
		set
		{
			if (_devices != value)
			{
				_devices.CollectionChanged -= OnNotifyCollectionChanged;
				CleanupResources2(_devices);
				_devices = value ?? new ObservableCollection<DeviceVMService>();
				_devices.CollectionChanged += OnNotifyCollectionChanged;
				CleanupResourcesDeviceVMService(_devices);
				SetCurrentIsDisabled(enabled: true);
				OnPropertyChanged("Devices");
			}
		}
	}

	public bool? CurrentIsDisabled { get; set; }

	public bool? IsDisabled
	{
		get
		{
			return _isDisabled2;
		}
		set
		{
			if (_isDisabled2 != value || _isDisabled)
			{
				if (_isDisabled)
				{
					CurrentIsDisabled = value;
					_isDisabled = false;
				}
				_isDisabled2 = value;
				if (!_isEnabled)
				{
					CleanupResources();
				}
				OnPropertyChanged("IsDisabled");
				OnPropertyChanged("HasChanges");
			}
		}
	}

	public bool HasChanges => _devices.Any((DeviceVMService deviceVMServic3) => deviceVMServic3.HasChangesEnabled);

	public IconModel3()
	{
		_devices.CollectionChanged += OnNotifyCollectionChanged;
		CleanupResourcesDeviceVMService(_devices);
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (DeviceVMService item in e.OldItems.OfType<DeviceVMService>())
			{
				item.PropertyChanged -= OnPropertyChanged;
			}
		}
		if (e.NewItems != null)
		{
			foreach (DeviceVMService item2 in e.NewItems.OfType<DeviceVMService>())
			{
				item2.PropertyChanged += OnPropertyChanged;
			}
		}
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			CleanupResourcesDeviceVMService(_devices);
		}
		SetCurrentIsDisabled(enabled: false);
		OnPropertyChanged("Devices");
	}

	private void CleanupResources()
	{
		if (IsDisabled.GetValueOrDefault())
		{
			foreach (DeviceVMService item in _devices)
			{
				item.IsEnabled = false;
			}
		}
		if (IsDisabled != false)
		{
			return;
		}
		foreach (DeviceVMService item2 in _devices)
		{
			item2.IsEnabled = true;
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsEnabled" || e.PropertyName == "HasChangesEnabled")
		{
			SetCurrentIsDisabled(enabled: false);
		}
	}

	private void SetCurrentIsDisabled(bool enabled)
	{
		bool? boolean = GetBoolean();
		_isEnabled = true;
		try
		{
			if (enabled && _isDisabled)
			{
				CurrentIsDisabled = boolean;
				_isDisabled = false;
			}
			_isDisabled2 = boolean;
		}
		finally
		{
			_isEnabled = false;
		}
		OnPropertyChanged("IsDisabled");
		OnPropertyChanged("HasChanges");
	}

	private bool? GetBoolean()
	{
		if (_devices.Count == 0)
		{
			return false;
		}
		if (_devices.All((DeviceVMService deviceVMServic4) => deviceVMServic4.IsEnabled))
		{
			return false;
		}
		if (_devices.All((DeviceVMService deviceVMServic5) => !deviceVMServic5.IsEnabled))
		{
			return true;
		}
		return null;
	}

	private void CleanupResourcesDeviceVMService(ObservableCollection<DeviceVMService> observableCollection)
	{
		if (observableCollection == null)
		{
			return;
		}
		foreach (DeviceVMService item in observableCollection)
		{
			item.PropertyChanged += OnPropertyChanged;
		}
	}

	private void CleanupResources2(ObservableCollection<DeviceVMService> observableCollection)
	{
		if (observableCollection == null)
		{
			return;
		}
		foreach (DeviceVMService item in observableCollection)
		{
			item.PropertyChanged -= OnPropertyChanged;
		}
	}
}
