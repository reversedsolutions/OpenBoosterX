using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class WinServiceWrapperViewModelService : ObservableViewModelBase
{
	private ServiceModel _winServiceViewModel;

	private List<WinServiceWrapperViewModelService> _dependenciesTree = new List<WinServiceWrapperViewModelService>();

	private bool _showDescription;

	private bool _showChildList;

	private bool _loaded;

	private bool _enableParents = true;

	private bool _disableChildren = true;

	private Visibility _visibility;

	private RelayCommand _revertCommand;

	private RelayCommand _revertTreeCommand;

	private bool _isClickable = true;

	public ServiceModel WinServiceViewModel
	{
		get
		{
			return _winServiceViewModel;
		}
		set
		{
			_winServiceViewModel = value;
		}
	}

	public Visibility Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
			OnPropertyChanged("Visibility");
		}
	}

	public bool Loaded
	{
		get
		{
			return _loaded;
		}
		set
		{
			if (value != _loaded)
			{
				_loaded = value;
				OnPropertyChanged("Loaded");
			}
		}
	}

	public bool ShowDescription
	{
		get
		{
			return _showDescription;
		}
		set
		{
			if (value != _showDescription)
			{
				_showDescription = value;
				OnPropertyChanged("ShowDescription");
			}
		}
	}

	public bool ShowChildList
	{
		get
		{
			return _showChildList;
		}
		set
		{
			if (value != _showChildList)
			{
				_showChildList = value;
				OnPropertyChanged("ShowChildList");
			}
		}
	}

	public bool EnableParents
	{
		get
		{
			return _enableParents;
		}
		set
		{
			if (value != _enableParents)
			{
				_enableParents = value;
				OnPropertyChanged("EnableParents");
			}
		}
	}

	public bool DisableChildren
	{
		get
		{
			return _disableChildren;
		}
		set
		{
			if (value != _disableChildren)
			{
				_disableChildren = value;
				OnPropertyChanged("DisableChildren");
			}
		}
	}

	public RelayCommand RevertCommand => _revertCommand ?? (_revertCommand = new RelayCommand(ExecuteRevert));

	public RelayCommand RevertTreeCommand => _revertTreeCommand ?? (_revertTreeCommand = new RelayCommand(ExecuteRevertTree));

	public ServiceNameModel3 Service
	{
		get
		{
			return WinServiceViewModel.Service;
		}
		set
		{
			WinServiceViewModel.Service = value;
		}
	}

	public string DisplayName => WinServiceViewModel.DisplayName;

	public string CurrentLocalization => LocalizationService.GetString("CurrentLocalization");

	public string WillBrake
	{
		get
		{
			if (WinServiceViewModel.WillBrake == null)
			{
				return LocalizationService.GetString("Unknown");
			}
			if (WinServiceViewModel.WillBrake[0] == string.Empty)
			{
				return LocalizationService.GetString("Unknown");
			}
			List<string> list = new List<string>();
			WinServiceViewModel.WillBrake.ForEach(delegate(string value12)
			{
				list.Add(LocalizationService.GetString(value12));
			});
			return string.Join(", ", list);
		}
	}

	public bool IsService => WinServiceViewModel.IsService;

	public string ServiceName => WinServiceViewModel.ServiceName;

	public BitmapSource Icon => WinServiceViewModel.Icon;

	public string Description
	{
		get
		{
			return WinServiceViewModel.Description;
		}
		set
		{
			WinServiceViewModel.Description = value;
		}
	}

	public List<ServiceModel> DependenciesLinear => WinServiceViewModel.DependenciesLinear;

	public List<WinServiceWrapperViewModelService> DependenciesTree
	{
		get
		{
			return _dependenciesTree;
		}
		set
		{
			if (!object.Equals(value, _dependenciesTree))
			{
				_dependenciesTree.ForEach(ApplyWinServiceWrapperViewModelService2);
				_dependenciesTree = value;
				_dependenciesTree.ForEach(ApplyWinServiceWrapperViewModelService3);
				OnPropertyChanged("DependenciesTree");
				OnPropertyChanged("DependenciesTreeHasChanges");
			}
		}
	}

	public bool DependenciesTreeHasValue => WinServiceViewModel.DependenciesTreeHasValue;

	public bool DependenciesTreeHasChanges => CreateBoolean(DependenciesTree);

	public List<ServiceModel> DependOn => WinServiceViewModel.DependOn;

	public bool ShowDisplayName
	{
		set
		{
			WinServiceViewModel.ShowDisplayName = value;
		}
	}

	public ServiceStartMode NewStartMode
	{
		get
		{
			return WinServiceViewModel.NewStartMode;
		}
		set
		{
			if (LicenseStateStore.IsProActive())
			{
				WinServiceViewModel.NewStartMode = value;
			}
		}
	}

	public bool NewStartModeChanged => WinServiceViewModel.NewStartModeChanged;

	public ServiceControllerStatus NewStatus
	{
		get
		{
			return WinServiceViewModel.NewStatus;
		}
		set
		{
			if (LicenseStateStore.IsProActive())
			{
				WinServiceViewModel.NewStatus = value;
			}
		}
	}

	public bool NewStatusChanged => WinServiceViewModel.NewStatusChanged;

	public bool HasChanges => WinServiceViewModel.HasChanges;

	public string ServiceViewName
	{
		get
		{
			return WinServiceViewModel.ServiceViewName;
		}
		set
		{
			WinServiceViewModel.ServiceViewName = value;
		}
	}

	public ServiceStartMode? DefaultStartMode => WinServiceViewModel.DefaultStartMode;

	public bool DefaultStartNodeExists => WinServiceViewModel.DefaultStartNodeExists;

	public string DependOnString => WinServiceViewModel.DependOnString;

	public string ServiceDependencies => WinServiceViewModel.ServiceDependencies;

	public bool IsBlocked => WinServiceViewModel.IsBlocked;

	public bool CheckBoxEnabled => WinServiceViewModel.CheckBoxEnabled;

	public Style CheckBoxStyle => LocalizationService.GetStyle(FormatText(IsChecked, CheckBoxEnabled));

	public bool SwitchIsChecked
	{
		get
		{
			return !IsChecked;
		}
		set
		{
			IsChecked = !value;
		}
	}

	public bool IsChecked
	{
		get
		{
			return WinServiceViewModel.IsChecked;
		}
		set
		{
			if (LicenseStateStore.IsProActive())
			{
				WinServiceViewModel.IsChecked = value;
				OnPropertyChanged("SwitchIsChecked");
			}
		}
	}

	public bool IsDefault => WinServiceViewModel.IsDefault;

	public bool IsDisabled => WinServiceViewModel.IsDisabled;

	public bool IsClickable
	{
		get
		{
			return _isClickable;
		}
		set
		{
			if (value != _isClickable)
			{
				_isClickable = value;
				OnPropertyChanged("IsClickable");
			}
		}
	}

	public bool IsUserChecked { get; set; }

	public WinServiceWrapperViewModelService(ServiceModel serviceModel)
	{
		_winServiceViewModel = serviceModel;
		_winServiceViewModel.PropertyChanged += OnPropertyChanged3;
		DependenciesTree = _winServiceViewModel.DependenciesTree.Select((ServiceModel serviceModel3) => new WinServiceWrapperViewModelService(serviceModel3)).ToList();
		base.PropertyChanged += OnPropertyChanged;
	}

	internal void RunActionBoolean(bool enabled)
	{
		bool flag = WinServiceViewModel.GetFlag();
		try
		{
			WinServiceViewModel.SetFlag(enabled: true);
			IsUserChecked = true;
			IsChecked = enabled;
		}
		finally
		{
			WinServiceViewModel.SetFlag(flag);
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if ((propertyName == "NewStatus" || propertyName == "NewStartMode") ? true : false)
		{
			RunAction2();
		}
	}

	private void RunAction2()
	{
		if (!WinServiceViewModel.GetFlag() && DisableChildren && NewStartMode == ServiceStartMode.Disabled && Service.DefaultStartMode.GetValueOrDefault() != ServiceStartMode.Disabled)
		{
			if (IsUserChecked)
			{
				ApplyWinServiceWrapperViewModelService(this);
			}
			DependenciesTree.ForEach(delegate(WinServiceWrapperViewModelService input4)
			{
				input4.WinServiceViewModel.SetNewStartMode();
			});
		}
		bool flag;
		if (flag = !WinServiceViewModel.GetFlag() && EnableParents)
		{
			ServiceStartMode newStartMode = NewStartMode;
			bool flag2 = (uint)(newStartMode - 2) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			DependOn.ForEach(delegate(ServiceModel serviceModel5)
			{
				serviceModel5.SetNewStartMode2();
			});
		}
		if (!HasChanges)
		{
			RunAction6();
		}
		else
		{
			RunAction3();
		}
	}

	private void RunAction3()
	{
		AddTweakAsync().ApplyTask(flag: false);
	}

	private async Task AddTweakAsync()
	{
		ServiceNameModel2 serviceNameModel2 = (WinServiceViewModel.GetFlag() ? new ServiceNameModel2(Service, flag: true) : WinServiceViewModel.GetServiceNameModel2());
		string text = WinServiceViewModel.GetText();
		try
		{
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				await Task.Run(delegate
				{
					serviceNameModel2?.RunAction(text);
				});
				await BackEndService.UpdateAsync3();
				RunAction4();
			}
			else
			{
				TweakQueueManager.GetInstance().ComputeString(serviceNameModel2.ServiceName, () => serviceNameModel2, text, flag3: false, flag4: true);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[WinServiceWrapperViewModel] AddTweakAsync failed to add service tweak", exception);
		}
	}

	private void RunAction4()
	{
		_winServiceViewModel.RunAction2();
		OnPropertyChanged("HasChanges");
		OnPropertyChanged("IsDefault");
		OnPropertyChanged("IsChecked");
		OnPropertyChanged("SwitchIsChecked");
	}

	public void RunAction5()
	{
		_winServiceViewModel.RunAction2();
		OnPropertyChanged("Service");
		OnPropertyChanged("HasChanges");
		OnPropertyChanged("IsDefault");
		OnPropertyChanged("IsChecked");
		OnPropertyChanged("SwitchIsChecked");
		OnPropertyChanged("IsDisabled");
		OnPropertyChanged("CheckBoxEnabled");
	}

	public async Task UpdateAsync3()
	{
		await Task.Run((Action)RunAction7);
		await BackEndService.UpdateAsync3();
	}

	private void RunAction6()
	{
		TweakQueueManager.GetInstance().ValidateString<ServiceNameModel2>(WinServiceViewModel.GetServiceNameModel2().ServiceName);
	}

	private void ApplyWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input)
	{
		input.SetShowChildList();
		input.DependenciesTree.ForEach(ApplyWinServiceWrapperViewModelService);
	}

	public void SetShowChildList()
	{
		if (DependenciesTreeHasValue)
		{
			ShowChildList = true;
		}
	}

	private void RevertTree(WinServiceWrapperViewModelService input)
	{
		input.WinServiceViewModel.RunAction4();
		input.DependenciesTree.ForEach(RevertTree);
	}

	private void OnPropertyChanged2(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if ((propertyName == "DependenciesTreeHasChanges" || propertyName == "HasChanges") ? true : false)
		{
			OnPropertyChanged("DependenciesTreeHasChanges");
		}
	}

	private bool CreateBoolean(List<WinServiceWrapperViewModelService> items)
	{
		return items.Any(CreateBooleanWinServiceWrapperViewModelService);
	}

	private bool CreateBooleanWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input)
	{
		if (!input.HasChanges)
		{
			return input.DependenciesTree.Any(CreateBooleanWinServiceWrapperViewModelService);
		}
		return true;
	}

	internal static string FormatText(bool enabled, bool flag)
	{
		return StoredIsReversedHelper.FormatText(enabled: true, flag ? new bool?(!enabled) : null);
	}

	private void OnPropertyChanged3(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(e.PropertyName);
	}

	private void RunAction7()
	{
		WinServiceViewModel.GetServiceNameModel2()?.RunAction(WinServiceViewModel.GetText());
	}

	private void ExecuteRevert(object value)
	{
		WinServiceViewModel.RunAction4();
	}

	private void ExecuteRevertTree(object value)
	{
		RevertTree(this);
	}

	private void ApplyWinServiceWrapperViewModelService2(WinServiceWrapperViewModelService input)
	{
		input.PropertyChanged -= OnPropertyChanged2;
	}

	private void ApplyWinServiceWrapperViewModelService3(WinServiceWrapperViewModelService input)
	{
		input.PropertyChanged += OnPropertyChanged2;
	}
}
