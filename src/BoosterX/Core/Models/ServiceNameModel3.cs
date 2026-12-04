using System;
using System.Collections.Generic;
using System.ServiceProcess;

namespace BoosterX.Core;

public sealed class ServiceNameModel3 : ObservableViewModelBase
{
	private string _serviceName;

	private string _displayName;

	private List<string> _willBrake;

	private bool _isBlocked;

	private ServiceStartMode? _defaultStartMode;

	private ServiceStartMode _currentStartMode;

	private ServiceControllerStatus _status;

	private ServiceType? _serviceType;

	public string ServiceName
	{
		get
		{
			return _serviceName;
		}
		set
		{
			SetProperty(ref _serviceName, value, "ServiceName", null, Array.Empty<string>());
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			SetProperty(ref _displayName, value, "DisplayName", null, Array.Empty<string>());
		}
	}

	public List<string> WillBrake
	{
		get
		{
			return _willBrake;
		}
		set
		{
			SetProperty(ref _willBrake, value, "WillBrake", null, Array.Empty<string>());
		}
	}

	public bool IsBlocked
	{
		get
		{
			return _isBlocked;
		}
		set
		{
			SetProperty(ref _isBlocked, value, "IsBlocked", null, Array.Empty<string>());
		}
	}

	public ServiceStartMode? DefaultStartMode
	{
		get
		{
			return _defaultStartMode;
		}
		set
		{
			SetProperty(ref _defaultStartMode, value, "DefaultStartMode", null, Array.Empty<string>());
		}
	}

	public ServiceStartMode CurrentStartMode
	{
		get
		{
			return _currentStartMode;
		}
		set
		{
			SetProperty(ref _currentStartMode, value, "CurrentStartMode", null, Array.Empty<string>());
		}
	}

	public ServiceControllerStatus Status
	{
		get
		{
			return _status;
		}
		set
		{
			SetProperty(ref _status, value, "Status", null, Array.Empty<string>());
		}
	}

	public ServiceType? ServiceType
	{
		get
		{
			return _serviceType;
		}
		set
		{
			SetProperty(ref _serviceType, value, "ServiceType", null, Array.Empty<string>());
		}
	}

	public ServiceNameModel3(ServiceController serviceController)
	{
		ServiceName = serviceController.ServiceName;
		DisplayName = serviceController.DisplayName;
		DefaultStartMode = WindowsServiceHelper.ResolveServiceStartModeString(serviceController.ServiceName);
		if (DefaultStartMode.GetValueOrDefault() == ServiceStartMode.Disabled)
		{
			DefaultStartMode = null;
		}
		IsBlocked = WindowsServiceHelper.Validate(serviceController.ServiceName);
		WillBrake = WindowsServiceHelper.ResolveString(serviceController.ServiceName);
		try
		{
			CurrentStartMode = serviceController.StartType;
		}
		catch
		{
			CurrentStartMode = WindowsServiceHelper.ReadRegistryValue(serviceController.ServiceName);
		}
		try
		{
			Status = serviceController.Status;
		}
		catch
		{
			Status = SvchostService.ConfigureWindowsService7(serviceController.ServiceName);
		}
		try
		{
			ServiceType = serviceController.ServiceType;
		}
		catch
		{
			ServiceType = null;
		}
	}

	internal void RunAction2()
	{
		try
		{
			CurrentStartMode = WindowsServiceHelper.ReadRegistryValue(ServiceName);
		}
		catch
		{
		}
		try
		{
			Status = SvchostService.ConfigureWindowsService7(ServiceName);
		}
		catch
		{
		}
	}

	public bool Validate2()
	{
		return !Validate3();
	}

	public bool Validate3()
	{
		switch (ServiceType)
		{
		case System.ServiceProcess.ServiceType.KernelDriver:
		case System.ServiceProcess.ServiceType.FileSystemDriver:
		case System.ServiceProcess.ServiceType.RecognizerDriver:
			return true;
		default:
			return false;
		}
	}

	internal bool ContainsItem(string value)
	{
		return _willBrake?.Contains(value) ?? false;
	}
}
