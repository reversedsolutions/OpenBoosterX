using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading.Tasks;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class GroupServicesModel : ObservableViewModelBase
{
	public ObservableCollection<ServicesViewGroupModelsModel> GroupServices2 = new ObservableCollection<ServicesViewGroupModelsModel>();

	public ObservableCollection<WinServiceWrapperViewModelService> AllServices2 = new ObservableCollection<WinServiceWrapperViewModelService>();

	private string _hideManualServicesStatusText = string.Empty;

	private SolidColorBrush _hideManualServicesStatusColor = VisualUtils.mainColor;

	private double _hideManualServicesStatusOpacity;

	public ObservableCollection<ServicesViewGroupModelsModel> GroupServices
	{
		get
		{
			return GroupServices2;
		}
		set
		{
			if (GroupServices2 != null)
			{
				GroupServices2.CollectionChanged -= OnNotifyCollectionChanged;
			}
			GroupServices2 = value;
			if (GroupServices2 != null)
			{
				GroupServices2.CollectionChanged += OnNotifyCollectionChanged;
			}
			OnPropertyChanged("GroupServices");
		}
	}

	public ObservableCollection<WinServiceWrapperViewModelService> AllServices
	{
		get
		{
			return AllServices2;
		}
		set
		{
			AllServices2 = value;
			OnPropertyChanged("AllServices");
		}
	}

	public bool HideManualServicesIsChecked
	{
		get
		{
			bool valueOrDefault = AppSettings.Stored.GetHideManualServices().GetValueOrDefault();
			RunActionBoolean(valueOrDefault);
			return valueOrDefault;
		}
		set
		{
			AppSettings.Stored.SetHideManualServices(value);
			WinServicesTotalControllerService.ResolveGroupServicesModel(enabled: true);
			OnPropertyChanged("HideManualServicesIsChecked");
		}
	}

	public string HideManualServicesStatusText
	{
		get
		{
			return _hideManualServicesStatusText;
		}
		set
		{
			_hideManualServicesStatusText = value;
			OnPropertyChanged("HideManualServicesStatusText");
		}
	}

	public SolidColorBrush HideManualServicesStatusColor
	{
		get
		{
			return _hideManualServicesStatusColor;
		}
		set
		{
			_hideManualServicesStatusColor = value;
			OnPropertyChanged("HideManualServicesStatusColor");
		}
	}

	public double HideManualServicesStatusOpacity
	{
		get
		{
			return _hideManualServicesStatusOpacity;
		}
		set
		{
			_hideManualServicesStatusOpacity = value;
			OnPropertyChanged("HideManualServicesStatusOpacity");
		}
	}

	public GroupServicesModel()
	{
		GroupServices2.CollectionChanged += OnNotifyCollectionChanged;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChanged");
	}

	public void ResetState()
	{
		AllServices.Clear();
		GroupServices.Clear();
	}

	private async void RunActionBoolean(bool enabled)
	{
		while (HideManualServicesStatusOpacity != 0.0)
		{
			HideManualServicesStatusOpacity -= 0.1;
			if (HideManualServicesStatusOpacity < 0.05)
			{
				HideManualServicesStatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		HideManualServicesStatusColor = (enabled ? VisualUtils.mainColor : VisualUtils.redColor);
		HideManualServicesStatusText = (enabled ? LocalizationService.GetString("enabled") : LocalizationService.GetString("disabled"));
		while (HideManualServicesStatusOpacity != 1.0)
		{
			HideManualServicesStatusOpacity += 2.0 / 15.0;
			if (HideManualServicesStatusOpacity > 0.95)
			{
				HideManualServicesStatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}
}
