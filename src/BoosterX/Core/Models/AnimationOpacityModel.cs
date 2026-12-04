using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace BoosterX.Core;

internal sealed class AnimationOpacityModel : ObservableViewModelBase
{
	private readonly AnimationOpacityModel2 _animationOpacity;

	private DescriptionModel _registryCleanModel;

	private DescriptionModel9 _privacySection;

	private DescriptionModel9 _uwpSection;

	private DescriptionModel9 _devicesSection;

	private RelayCommand _cleanOptimalCommand;

	private RelayCommand _cleanFilesCommand;

	private RelayCommand _cleanHeaderCommand;

	private RelayCommand _cleanUWPCommand;

	private RelayCommand _cleanDevicesCommand;

	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public DescriptionModel RegistryCleanModel
	{
		get
		{
			return _registryCleanModel;
		}
		set
		{
			_registryCleanModel = value;
			OnPropertyChanged("RegistryCleanModel");
		}
	}

	public ObservableCollection<PathDetailsModel> CleanUpModels { get; }

	public ICollectionView CleanUpModelsView { get; }

	public ObservableCollection<SizeModel> DeletedUwpCleanModels { get; }

	public ObservableCollection<IconModel4> DisconnectedDevicesModels { get; }

	public BoosterX.Core.ToDeleteModel<SizeModel> UwpGroup { get; }

	public BoosterX.Core.ToDeleteModel<IconModel4> DevicesGroup { get; }

	public DescriptionModel9 PrivacySection
	{
		get
		{
			return _privacySection;
		}
		set
		{
			_privacySection = value;
			OnPropertyChanged("PrivacySection");
		}
	}

	public DescriptionModel9 UwpSection
	{
		get
		{
			return _uwpSection;
		}
		set
		{
			_uwpSection = value;
			OnPropertyChanged("UwpSection");
		}
	}

	public DescriptionModel9 DevicesSection
	{
		get
		{
			return _devicesSection;
		}
		set
		{
			_devicesSection = value;
			OnPropertyChanged("DevicesSection");
		}
	}

	public RelayCommand CleanOptimalCommand => _cleanOptimalCommand ?? (_cleanOptimalCommand = new RelayCommand(async delegate
	{
		await AnimationOpacityModelHandler.CleanupResourcesAsync3();
	}));

	public RelayCommand CleanFilesCommand => _cleanFilesCommand ?? (_cleanFilesCommand = new RelayCommand(async delegate
	{
		await AnimationOpacityModelHandler.CleanupResourcesAsyncString(null);
	}));

	public RelayCommand CleanHeaderCommand => _cleanHeaderCommand ?? (_cleanHeaderCommand = new RelayCommand(async delegate(object value6)
	{
		await AnimationOpacityModelHandler.CleanupResourcesAsyncString(value6 as string);
	}));

	public RelayCommand CleanUWPCommand => _cleanUWPCommand ?? (_cleanUWPCommand = new RelayCommand(async delegate
	{
		await AnimationOpacityModelHandler.CleanupResourcesAsync5();
	}));

	public RelayCommand CleanDevicesCommand => _cleanDevicesCommand ?? (_cleanDevicesCommand = new RelayCommand(async delegate
	{
		await AnimationOpacityModelHandler.CleanupResourcesAsync4();
	}));

	public AnimationOpacityModel()
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged, flag: false);
		_animationOpacity.RunAction3();
		CleanUpModels = new ObservableCollection<PathDetailsModel>();
		DeletedUwpCleanModels = new ObservableCollection<SizeModel>();
		DisconnectedDevicesModels = new ObservableCollection<IconModel4>();
		CleanUpModelsView = CollectionViewSource.GetDefaultView(CleanUpModels);
		CleanUpModelsView.GroupDescriptions.Add(new PropertyGroupDescription("HeaderKey"));
		UwpGroup = new BoosterX.Core.ToDeleteModel<SizeModel>(DeletedUwpCleanModels, GetText);
		DevicesGroup = new BoosterX.Core.ToDeleteModel<IconModel4>(DisconnectedDevicesModels, GetText2);
		DeletedUwpCleanModels.CollectionChanged += OnNotifyCollectionChanged;
		DisconnectedDevicesModels.CollectionChanged += OnNotifyCollectionChanged2;
	}

	internal void RunAction2()
	{
		_animationOpacity.RunAction();
	}

	internal void RunAction3()
	{
		_animationOpacity.RunAction2();
	}

	public void ResetState()
	{
		RegistryCleanModel = null;
		PrivacySection = null;
		UwpSection = null;
		DevicesSection = null;
		DeletedUwpCleanModels.Clear();
		CleanUpModels.Clear();
		DisconnectedDevicesModels.Clear();
		RunActionString("All");
	}

	public void ApplyNameDto2(IEnumerable<NameDto2> items)
	{
		PrivacySection = ResolveDescriptionModel9(items, "Registry");
		UwpSection = ResolveDescriptionModel9(items, "UwpLeftovers");
		DevicesSection = ResolveDescriptionModel9(items, "DisconnectedDevices");
	}

	public void RunActionString(string value)
	{
		CleanUpModelsView.Filter = (object value22) => value == "All" || (value22 is PathDetailsModel pathDetailsModel && pathDetailsModel.HeaderKey == value);
		CleanUpModelsView.Refresh();
	}

	private static DescriptionModel9 ResolveDescriptionModel9(IEnumerable<NameDto2> items, string text)
	{
		NameDto2 nameDto221 = items.FirstOrDefault((NameDto2 nameDto220) => nameDto220.Type == text);
		if (nameDto221 != null)
		{
			return new DescriptionModel9(nameDto221);
		}
		return null;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (SizeModel oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= OnPropertyChanged;
			}
		}
		if (e.NewItems != null)
		{
			foreach (SizeModel newItem in e.NewItems)
			{
				newItem.PropertyChanged += OnPropertyChanged;
				if (UwpGroup.ToDelete)
				{
					newItem.ToDelete = true;
				}
			}
		}
		UwpGroup.RunAction2();
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Size")
		{
			UwpGroup.RunAction2();
		}
	}

	private void OnNotifyCollectionChanged2(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null && DevicesGroup.ToDelete)
		{
			foreach (IconModel4 newItem in e.NewItems)
			{
				newItem.ToDelete = true;
			}
		}
		DevicesGroup.RunAction2();
	}

	private string GetText()
	{
		double value = DeletedUwpCleanModels.Sum((SizeModel sizeModel3) => sizeModel3.Size);
		return string.Format("{0} {1} · {2}", LocalizationService.GetString("FoundWithD"), DeletedUwpCleanModels.Count, FormatText(value));
	}

	private string GetText2()
	{
		return string.Format("{0} {1}", LocalizationService.GetString("FoundWithD"), DisconnectedDevicesModels.Count);
	}

	private static string FormatText(double value)
	{
		if (value >= 1024.0)
		{
			return $"{value / 1024.0:F2} GB";
		}
		return $"{value:F2} MB";
	}
}
