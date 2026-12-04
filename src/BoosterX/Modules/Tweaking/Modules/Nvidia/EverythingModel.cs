using System.Windows;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal sealed class EverythingModel : ObservableViewModelBase
{
	private Visibility _everything = Visibility.Collapsed;

	private string _basicSettings;

	private string _customization;

	private string _myTweaks;

	private string _devices;

	private string _powerSettings;

	private string _debloat;

	private string _services;

	private string _servicesManager;

	private string _cleanUp;

	private string _privacy;

	private string _registryTweaks;

	private string _autoruns;

	private string _backgroundProcesses;

	private string _affinity;

	private string _tasks;

	private string _nvidiaSettings;

	private string _features;

	private string _security;

	private string _depreciated;

	private string _networkAdapter;

	private string _audio;

	private string _bios;

	public Visibility Everything
	{
		get
		{
			return _everything;
		}
		set
		{
			_everything = value;
			OnPropertyChanged("Everything");
		}
	}

	public string BasicSettings
	{
		get
		{
			return _basicSettings;
		}
		set
		{
			_basicSettings = value;
			OnPropertyChanged("BasicSettings");
		}
	}

	public string Customization
	{
		get
		{
			return _customization;
		}
		set
		{
			_customization = value;
			OnPropertyChanged("Customization");
		}
	}

	public string MyTweaks
	{
		get
		{
			return _myTweaks;
		}
		set
		{
			_myTweaks = value;
			OnPropertyChanged("MyTweaks");
		}
	}

	public string Devices
	{
		get
		{
			return _devices;
		}
		set
		{
			_devices = value;
			OnPropertyChanged("Devices");
		}
	}

	public string PowerSettings
	{
		get
		{
			return _powerSettings;
		}
		set
		{
			_powerSettings = value;
			OnPropertyChanged("PowerSettings");
		}
	}

	public string Debloat
	{
		get
		{
			return _debloat;
		}
		set
		{
			_debloat = value;
			OnPropertyChanged("Debloat");
		}
	}

	public string Services
	{
		get
		{
			return _services;
		}
		set
		{
			_services = value;
			OnPropertyChanged("Services");
		}
	}

	public string ServicesManager
	{
		get
		{
			return _servicesManager;
		}
		set
		{
			_servicesManager = value;
			OnPropertyChanged("ServicesManager");
		}
	}

	public string CleanUp
	{
		get
		{
			return _cleanUp;
		}
		set
		{
			_cleanUp = value;
			OnPropertyChanged("CleanUp");
		}
	}

	public string Privacy
	{
		get
		{
			return _privacy;
		}
		set
		{
			_privacy = value;
			OnPropertyChanged("Privacy");
		}
	}

	public string RegistryTweaks
	{
		get
		{
			return _registryTweaks;
		}
		set
		{
			_registryTweaks = value;
			OnPropertyChanged("RegistryTweaks");
		}
	}

	public string Autoruns
	{
		get
		{
			return _autoruns;
		}
		set
		{
			_autoruns = value;
			OnPropertyChanged("Autoruns");
		}
	}

	public string BackgroundProcesses
	{
		get
		{
			return _backgroundProcesses;
		}
		set
		{
			_backgroundProcesses = value;
			OnPropertyChanged("BackgroundProcesses");
		}
	}

	public string Affinity
	{
		get
		{
			return _affinity;
		}
		set
		{
			_affinity = value;
			OnPropertyChanged("Affinity");
		}
	}

	public string Tasks
	{
		get
		{
			return _tasks;
		}
		set
		{
			_tasks = value;
			OnPropertyChanged("Tasks");
		}
	}

	public string NvidiaSettings
	{
		get
		{
			return _nvidiaSettings;
		}
		set
		{
			_nvidiaSettings = value;
			OnPropertyChanged("NvidiaSettings");
		}
	}

	public string Features
	{
		get
		{
			return _features;
		}
		set
		{
			_features = value;
			OnPropertyChanged("Features");
		}
	}

	public string Security
	{
		get
		{
			return _security;
		}
		set
		{
			_security = value;
			OnPropertyChanged("Security");
		}
	}

	public string Depreciated
	{
		get
		{
			return _depreciated;
		}
		set
		{
			_depreciated = value;
			OnPropertyChanged("Depreciated");
		}
	}

	public string NetworkAdapter
	{
		get
		{
			return _networkAdapter;
		}
		set
		{
			_networkAdapter = value;
			OnPropertyChanged("NetworkAdapter");
		}
	}

	public string Audio
	{
		get
		{
			return _audio;
		}
		set
		{
			_audio = value;
			OnPropertyChanged("Audio");
		}
	}

	public string Bios
	{
		get
		{
			return _bios;
		}
		set
		{
			_bios = value;
			OnPropertyChanged("Bios");
		}
	}

	public void RunAction2()
	{
		BasicSettings = "0";
		Customization = "0";
		PowerSettings = "0";
		Debloat = "0";
		Services = "0";
		ServicesManager = "0";
		CleanUp = "0";
		Privacy = "0";
		RegistryTweaks = "0";
		Autoruns = "0";
		BackgroundProcesses = "0";
		Affinity = "0";
		Devices = "0";
		Tasks = "0";
		NvidiaSettings = "0";
		MyTweaks = "0";
		Features = "0";
		Security = "0";
		Depreciated = "0";
		NetworkAdapter = "0";
		Audio = "0";
		Bios = "0";
	}
}
