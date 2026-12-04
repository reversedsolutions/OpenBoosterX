using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace BoosterX.Core;

public sealed class MsiSupportedDevicesModel : ObservableViewModelBase
{
	public List<ManufacturerModel2> List = new List<ManufacturerModel2>();

	private ObservableCollection<DeviceVMService> _msiSupportedDevices = new ObservableCollection<DeviceVMService>();

	private ObservableCollection<IconModel3> _customDisableDevices = new ObservableCollection<IconModel3>();

	private ObservableCollection<DeviceVMService> _canBeDisabled = new ObservableCollection<DeviceVMService>();

	public ObservableCollection<DeviceVMService> MsiSupportedDevices
	{
		get
		{
			return _msiSupportedDevices;
		}
		set
		{
			_msiSupportedDevices = value;
			OnPropertyChanged("MsiSupportedDevices");
		}
	}

	public ObservableCollection<IconModel3> CustomDisableDevices
	{
		get
		{
			return _customDisableDevices;
		}
		set
		{
			_customDisableDevices = value;
			OnPropertyChanged("CustomDisableDevices");
		}
	}

	public ObservableCollection<DeviceVMService> CanBeDisabled
	{
		get
		{
			return _canBeDisabled;
		}
		set
		{
			_canBeDisabled = value;
			OnPropertyChanged("CanBeDisabled");
		}
	}

	public MsiSupportedDevicesModel()
	{
		_msiSupportedDevices.CollectionChanged += OnNotifyCollectionChanged;
		_customDisableDevices.CollectionChanged += OnNotifyCollectionChanged;
		_canBeDisabled.CollectionChanged += OnNotifyCollectionChanged;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("CollectionChanged");
	}

	public void ResetState()
	{
		CanBeDisabled.Clear();
		MsiSupportedDevices.Clear();
		CustomDisableDevices.Clear();
		List.Clear();
	}
}
