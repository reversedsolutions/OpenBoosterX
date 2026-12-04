using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using System.Windows.Media.Imaging;

namespace BoosterX.Core;

public sealed class ServiceModel : ObservableViewModelBase
{
	private ServiceNameModel3 _service;

	private string _description;

	private bool _showDisplayName;

	private ServiceStartMode _newStartMode;

	private ServiceControllerStatus _newStatus;

	private string _serviceViewName;

	private ServiceNameModel2 _serviceNameModel2;

	private bool _flag;

	private BitmapSource _bitmapSource;

	private int _count;

	public ServiceNameModel3 Service
	{
		get
		{
			return _service;
		}
		set
		{
			if (!object.Equals(value, _service))
			{
				_service = value;
				OnPropertyChanged("Service");
			}
		}
	}

	public BitmapSource Icon
	{
		get
		{
			if (Interlocked.CompareExchange(ref _count, 1, 0) == 0)
			{
				RunAction3();
			}
			return _bitmapSource;
		}
	}

	public string DisplayName => _service.DisplayName;

	public List<string> WillBrake => _service.WillBrake;

	public bool IsService => _service.Validate2();

	public string ServiceName => _service.ServiceName;

	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			if (!(value == _description))
			{
				_description = value;
				OnPropertyChanged("Description");
			}
		}
	}

	public List<ServiceModel> DependenciesLinear { get; } = new List<ServiceModel>();


	public List<ServiceModel> DependenciesTree { get; } = new List<ServiceModel>();


	public bool DependenciesTreeHasValue => DependenciesTree.Count > 0;

	public List<ServiceModel> DependOn { get; } = new List<ServiceModel>();


	public bool ShowDisplayName
	{
		set
		{
			if (value != _showDisplayName)
			{
				_showDisplayName = value;
				ServiceViewName = (value ? DisplayName : ServiceName);
			}
		}
	}

	public ServiceStartMode NewStartMode
	{
		get
		{
			return _newStartMode;
		}
		set
		{
			if (value != _newStartMode)
			{
				_newStartMode = value;
				OnPropertyChanged("NewStartMode");
				OnPropertyChanged("IsChecked");
				OnPropertyChanged("NewStartModeChanged");
				OnPropertyChanged("HasChanges");
				OnPropertyChanged("IsDefault");
				OnPropertyChanged("IsDisabled");
			}
		}
	}

	public bool NewStartModeChanged => NewStartMode != Service.CurrentStartMode;

	public ServiceControllerStatus NewStatus
	{
		get
		{
			return _newStatus;
		}
		set
		{
			if (value != _newStatus)
			{
				_newStatus = value;
				OnPropertyChanged("NewStatus");
				OnPropertyChanged("NewStatusChanged");
				OnPropertyChanged("HasChanges");
			}
		}
	}

	public bool NewStatusChanged => NewStatus != Service.Status;

	public bool HasChanges
	{
		get
		{
			if (!NewStatusChanged)
			{
				return NewStartModeChanged;
			}
			return true;
		}
	}

	public string ServiceViewName
	{
		get
		{
			return _serviceViewName;
		}
		set
		{
			if (!(value == _serviceViewName))
			{
				_serviceViewName = value;
				OnPropertyChanged("ServiceViewName");
			}
		}
	}

	public ServiceStartMode? DefaultStartMode => _service.DefaultStartMode;

	public bool DefaultStartNodeExists => DefaultStartMode.HasValue;

	public string DependOnString
	{
		get
		{
			if (DependOn.Count == 0)
			{
				return LocalizationService.GetString("NoDependOn");
			}
			return string.Join(", ", DependOn.Select((ServiceModel serviceModel5) => serviceModel5.ServiceName).ToList());
		}
	}

	public string ServiceDependencies
	{
		get
		{
			if (DependenciesLinear.Count == 0)
			{
				return LocalizationService.GetString("NoDependencies");
			}
			return string.Join(", ", DependenciesLinear.Select((ServiceModel serviceModel6) => serviceModel6.ServiceName).ToList());
		}
	}

	public bool IsBlocked => Service.IsBlocked;

	public bool IsChecked
	{
		get
		{
			if (NewStartMode == ServiceStartMode.Disabled)
			{
				return !IsDefault;
			}
			return false;
		}
		set
		{
			RunActionBoolean(!value);
			OnPropertyChanged("IsChecked");
		}
	}

	public bool IsDefault
	{
		get
		{
			if (Service.DefaultStartMode.HasValue)
			{
				return Service.DefaultStartMode == NewStartMode;
			}
			return false;
		}
	}

	public bool IsDisabled
	{
		get
		{
			if (NewStartModeChanged)
			{
				return NewStartMode == ServiceStartMode.Disabled;
			}
			return Service.CurrentStartMode == ServiceStartMode.Disabled;
		}
	}

	public bool CheckBoxEnabled
	{
		get
		{
			if (DefaultStartNodeExists)
			{
				return !IsBlocked;
			}
			return false;
		}
	}

	public bool IsCatalogManaged
	{
		get
		{
			if (DefaultStartNodeExists)
			{
				return !IsBlocked;
			}
			return false;
		}
	}

	public ServiceModel(ServiceNameModel3 serviceNameModel3)
	{
		Service = serviceNameModel3;
		ShowDisplayName = true;
		NewStartMode = serviceNameModel3.CurrentStartMode;
		NewStatus = serviceNameModel3.Status;
		SetServiceNameModel2(new ServiceNameModel2(serviceNameModel3));
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal void RunAction2()
	{
		Service.RunAction2();
		OnPropertyChanged("NewStatusChanged");
		OnPropertyChanged("NewStartModeChanged");
	}

	internal ServiceNameModel2 GetServiceNameModel2()
	{
		return _serviceNameModel2;
	}

	internal void SetServiceNameModel2(ServiceNameModel2 serviceNameModel2)
	{
		_serviceNameModel2 = serviceNameModel2;
	}

	private async void RunAction3()
	{
		_bitmapSource = await WindowsServiceHelper.ResolveBitmapSourceAsync(ServiceName);
		OnPropertyChanged("Icon");
	}

	public void RunActionBoolean(bool enabled)
	{
		if (CheckBoxEnabled)
		{
			if (enabled)
			{
				NewStartMode = Service.DefaultStartMode ?? ((Service.CurrentStartMode == ServiceStartMode.Disabled) ? ServiceStartMode.Manual : Service.CurrentStartMode);
			}
			else
			{
				NewStartMode = ServiceStartMode.Disabled;
			}
		}
	}

	public void SetNewStartMode()
	{
		NewStartMode = ServiceStartMode.Disabled;
	}

	public void SetNewStartMode2()
	{
		if (Service.DefaultStartMode.HasValue && NewStartMode != Service.DefaultStartMode)
		{
			NewStartMode = Service.DefaultStartMode.Value;
		}
	}

	public void RunAction4()
	{
		if (NewStartModeChanged)
		{
			NewStartMode = Service.CurrentStartMode;
		}
		if (NewStatusChanged)
		{
			NewStatus = Service.Status;
		}
	}

	public string GetText()
	{
		string text = string.Empty;
		if (NewStartModeChanged)
		{
			text += NewStartMode;
		}
		if (NewStatusChanged)
		{
			text = text + "|" + NewStatus;
		}
		return text;
	}
}
