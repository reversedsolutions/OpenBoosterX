using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class AffinityModelModel : ObservableViewModelBase
{
	private DeviceViewModelsModel _deviceViewModelsModel;

	private ChangingAffinityService _changingAffinityService;

	private ObservableCollection<CoreModel3> _affinityModel = new ObservableCollection<CoreModel3>();

	private string _text;

	private bool _flag;

	public bool IsEnabled2;

	private bool _isEnabled = true;

	public bool IsEnabled3;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	public ObservableCollection<CoreModel3> AffinityModel
	{
		get
		{
			return _affinityModel;
		}
		set
		{
			if (_affinityModel != value)
			{
				_affinityModel.CollectionChanged -= OnNotifyCollectionChanged;
				_affinityModel = value ?? new ObservableCollection<CoreModel3>();
				_affinityModel.CollectionChanged += OnNotifyCollectionChanged;
				OnPropertyChanged("AffinityModel");
			}
		}
	}

	public string Name
	{
		get
		{
			return GetText();
		}
		set
		{
			SetText(value);
			OnPropertyChanged("Name");
		}
	}

	public string DeviceTypeName { get; set; }

	public DrawingImage Icon { get; set; }

	public string Path { get; set; }

	public bool IsChecked
	{
		get
		{
			return GetFlag();
		}
		set
		{
			SetFlag(value);
			if (GetFlag() && _deviceViewModelsModel != null)
			{
				_deviceViewModelsModel.ChoosenDevThreads = AffinityModel;
			}
			OnPropertyChanged("IsChecked");
		}
	}

	public string Affinity { get; set; }

	public string _NewAffinity { get; set; }

	public string NewAffinity
	{
		get
		{
			return _NewAffinity;
		}
		set
		{
			if (Affinity == null)
			{
				Affinity = value;
			}
			_NewAffinity = value;
			UpdateUi();
			OnPropertyChanged("NewAffinity");
			OnPropertyChanged("HasChanges");
			RunAction2();
		}
	}

	public bool HasChanges => _NewAffinity != Affinity;

	internal bool IsEnabled => LicenseStateStore.IsProActive();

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

	public AffinityModelModel(DeviceViewModelsModel deviceViewModelsModel)
	{
		_affinityModel.CollectionChanged += OnNotifyCollectionChanged;
		_deviceViewModelsModel = deviceViewModelsModel;
		SetChangingAffinityService(new ChangingAffinityService(this));
	}

	private ChangingAffinityService GetChangingAffinityService()
	{
		return _changingAffinityService;
	}

	private void SetChangingAffinityService(ChangingAffinityService changingAffinityService)
	{
		_changingAffinityService = changingAffinityService;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChanged");
	}

	private string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	private bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private void RunAction2()
	{
		if (!_isEnabled)
		{
			if (!HasChanges)
			{
				RunActionString((NewAffinity == "default") ? LocalizationService.GetString("DefaultAffinity") : (LocalizationService.GetString("BindedTo") + " " + NewAffinity), VisualUtils.mainColor);
				RunAction4();
			}
			else
			{
				RunActionString((NewAffinity == "default") ? LocalizationService.GetString("WillBeDefault") : (LocalizationService.GetString("WillBeBindedTo") + " " + NewAffinity), VisualUtils.mainColor);
				RunAction3();
			}
		}
	}

	public void UpdateUi()
	{
		if (IsEnabled2)
		{
			return;
		}
		IsEnabled2 = true;
		_isEnabled = true;
		string[] entries = NewAffinity.Replace(" ", string.Empty).Split(',');
		ObservableCollection<CoreModel3> items = new ObservableCollection<CoreModel3>(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List.Select((CoreModel4 coreModel42) => new CoreModel3(this)
		{
			Core = coreModel42.Core,
			IsChosen = entries.Any((string value7) => value7 == coreModel42.Thread.ToString()),
			Thread = coreModel42.Thread,
			IsECore = coreModel42.IsECore,
			ShowCoreType = !string.IsNullOrWhiteSpace(coreModel42.TopologyLabel),
			TopologyLabel = coreModel42.TopologyLabel,
			IsCcdTopology = coreModel42.GetNullable().HasValue
		}));
		Application.Current.Dispatcher.Invoke(delegate
		{
			AffinityModel = items;
		});
		CleanupResources();
		_isEnabled = false;
		OnPropertyChanged("AffinityModel");
	}

	public void CleanupResources()
	{
		string text = string.Empty;
		bool flag = true;
		foreach (CoreModel3 item in AffinityModel)
		{
			if (item.IsChosen)
			{
				if (flag)
				{
					text = item.Thread.ToString();
					flag = false;
				}
				else
				{
					text = text + ", " + item.Thread;
				}
			}
		}
		if (text == string.Empty)
		{
			NewAffinity = "default";
		}
		else
		{
			NewAffinity = text;
		}
	}

	public void SetNewAffinity()
	{
		string text = string.Empty;
		foreach (CoreModel3 item in AffinityModel)
		{
			if (item.IsChosen)
			{
				text = text + item.Thread + ", ";
			}
		}
		NewAffinity = text.Remove(text.Length, 2);
	}

	private void RunAction3()
	{
		TweakQueueManager.GetInstance().ComputeString(Name, GetChangingAffinityService2, _NewAffinity, flag3: true, IsEnabled);
	}

	private void RunAction4()
	{
		TweakQueueManager.GetInstance().ValidateString<ChangingAffinityService>(Name);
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

	private ChangingAffinityService GetChangingAffinityService2()
	{
		return GetChangingAffinityService();
	}
}
