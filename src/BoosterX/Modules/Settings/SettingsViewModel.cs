using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.ParentalControl;
using Material.Icons;

namespace BoosterX.Modules.Settings;

public sealed class SettingsViewModel : ObservableViewModelBase
{
	public sealed class KeyItem : ObservableViewModelBase
	{
		private readonly Action<string> _callback;

		private bool _isSelected;

		private bool _isEnabled;

		public string Key { get; }

		public string DisplayName { get; }

		public MaterialIconKind Icon { get; }

		public bool IsSelected
		{
			get
			{
				return _isSelected;
			}
			set
			{
				if (_isSelected != value)
				{
					_isSelected = value;
					OnPropertyChanged("IsSelected");
					if (_isSelected && !_isEnabled)
					{
						_callback?.Invoke(Key);
					}
				}
			}
		}

		public KeyItem(string value, string text, MaterialIconKind materialIconKind, Action<string> callback)
		{
			Key = value;
			DisplayName = text;
			Icon = materialIconKind;
			_callback = callback;
		}

		public void SetIsSelected(bool enabled, bool flag)
		{
			_isEnabled = flag;
			try
			{
				IsSelected = enabled;
			}
			finally
			{
				_isEnabled = false;
			}
		}
	}

	private readonly ObservableCollection<KeyItem> _categories = new ObservableCollection<KeyItem>();

	private string _selectedCategoryKey = string.Empty;

	private NameRawModel2 _nameRawModel2;

	private NameRawModel2 _nameRawModel22;

	public ObservableCollection<NameRawModel2> SettingsVMs { get; }

	public ICollectionView SettingItemsCollectionView { get; }

	public ObservableCollection<KeyItem> Categories => _categories;

	public string SelectedCategoryKey
	{
		get
		{
			return _selectedCategoryKey;
		}
		set
		{
			string text = (string.IsNullOrWhiteSpace(value) ? GetText() : value);
			if (!string.Equals(_selectedCategoryKey, text, StringComparison.OrdinalIgnoreCase))
			{
				_selectedCategoryKey = text;
				OnPropertyChanged("SelectedCategoryKey");
				CleanupResources2();
				RunAction3();
			}
		}
	}

	public SettingsViewModel()
	{
		SettingsVMs = GetNameRawModel2();
		SettingItemsCollectionView = CollectionViewSource.GetDefaultView(SettingsVMs);
		SettingItemsCollectionView.GroupDescriptions.Add(new PropertyGroupDescription("Group"));
		SettingItemsCollectionView.Filter = Matches;
		BoosterX.Core.LicenseManager.LicenseChecked += CleanupResources;
		ParentalControlPinService.SubscribePinChanged(UpdateUi);
		ClientConfigManifestService.GetInstance().Subscribe(UpdateUi2);
		SetSelectedCategoryKey();
		RunAction2();
	}

	private void CleanupResources(SuccessModel successModel)
	{
		foreach (NameRawModel2 settingsVM in SettingsVMs)
		{
			settingsVM.RunAction2();
		}
		CommandManager.InvalidateRequerySuggested();
	}

	private ObservableCollection<NameRawModel2> GetNameRawModel2()
	{
		ObservableCollection<NameRawModel2> observableCollection = new ObservableCollection<NameRawModel2>();
		NameRawModel2 nameRawModel = new NameRawModel2();
		nameRawModel.Group = "InterfaceModules";
		nameRawModel.NameRaw = "SlowPCMode";
		nameRawModel.RunActionBoolean(enabled: false);
		nameRawModel.RegistryValue = "SlowPCMode";
		nameRawModel.IconString = "FanChevronDown";
		observableCollection.Add(nameRawModel);
		NameRawModel2 nameRawModel2 = new NameRawModel2();
		nameRawModel2.Group = "InterfaceModules";
		nameRawModel2.NameRaw = "ShowOptimizationProfiles";
		nameRawModel2.RunActionBoolean(enabled: false);
		nameRawModel2.RegistryValue = "ShowOptimizationProfiles";
		nameRawModel2.IconString = "CardAccountDetailsOutline";
		observableCollection.Add(nameRawModel2);
		NameRawModel2 nameRawModel3 = new NameRawModel2();
		nameRawModel3.Group = "InterfaceModules";
		nameRawModel3.NameRaw = "AlwaysShowFullDescription";
		nameRawModel3.RunActionBoolean(enabled: false);
		nameRawModel3.RegistryValue = "AlwaysShowFullDescription";
		nameRawModel3.IconString = "TextBoxPlusOutline";
		observableCollection.Add(nameRawModel3);
		NameRawModel2 nameRawModel4 = new NameRawModel2();
		nameRawModel4.Group = "AdvancedUser";
		nameRawModel4.NameRaw = "ShowGroupServices";
		nameRawModel4.RunActionBoolean(enabled: false);
		nameRawModel4.RegistryValue = "ShowServicesPage";
		nameRawModel4.IconString = "Cogs";
		observableCollection.Add(nameRawModel4);
		NameRawModel2 nameRawModel5 = new NameRawModel2();
		nameRawModel5.Group = "AdvancedUser";
		nameRawModel5.NameRaw = "ShowServicesManagerPage";
		nameRawModel5.RunActionBoolean(enabled: false);
		nameRawModel5.RegistryValue = "ShowServicesManagerPage";
		nameRawModel5.IconString = "TableCog";
		observableCollection.Add(nameRawModel5);
		NameRawModel2 nameRawModel6 = new NameRawModel2();
		nameRawModel6.Group = "AdvancedUser";
		nameRawModel6.NameRaw = "ShowAffinityPage";
		nameRawModel6.RunActionBoolean(enabled: false);
		nameRawModel6.RegistryValue = "ShowAffinityPage";
		nameRawModel6.IconString = "Counter";
		observableCollection.Add(nameRawModel6);
		NameRawModel2 nameRawModel7 = new NameRawModel2();
		nameRawModel7.Group = "AdvancedUser";
		nameRawModel7.NameRaw = "NvidiaHardmode";
		nameRawModel7.RunActionBoolean(enabled: false);
		nameRawModel7.RegistryValue = "IsNvidiaHardMode";
		nameRawModel7.IconString = "EyeLockOpen";
		observableCollection.Add(nameRawModel7);
		NameRawModel2 nameRawModel8 = new NameRawModel2();
		nameRawModel8.Group = "AdvancedUser";
		nameRawModel8.NameRaw = "ShowHiddenTweaks2";
		nameRawModel8.RunActionBoolean(enabled: false);
		nameRawModel8.RegistryValue = "ShowHiddenTweaks";
		nameRawModel8.IconString = "FileHidden";
		observableCollection.Add(nameRawModel8);
		NameRawModel2 nameRawModel9 = new NameRawModel2();
		nameRawModel9.Group = "AdvancedUser";
		nameRawModel9.NameRaw = "ShowExperimentalTweaks";
		nameRawModel9.RunActionBoolean(enabled: true);
		nameRawModel9.RegistryValue = "ShowExperimentalTweaks";
		nameRawModel9.IconString = "TestTube";
		observableCollection.Add(nameRawModel9);
		NameRawModel2 nameRawModel10 = new NameRawModel2();
		nameRawModel10.Group = "AdvancedUser";
		nameRawModel10.NameRaw = "TweakerMode4";
		nameRawModel10.RunActionBoolean(enabled: true);
		nameRawModel10.RegistryValue = "TweakerMode";
		nameRawModel10.IconString = "HeadSnowflakeOutline";
		observableCollection.Add(nameRawModel10);
		NameRawModel2 nameRawModel11 = new NameRawModel2();
		nameRawModel11.Group = "AdvancedUser";
		nameRawModel11.NameRaw = "ShowIFEOPage";
		nameRawModel11.RunActionBoolean(enabled: false);
		nameRawModel11.RegistryValue = "ShowIFEOPage";
		nameRawModel11.IconString = "TestTube";
		observableCollection.Add(nameRawModel11);
		NameRawModel2 nameRawModel12 = new NameRawModel2();
		nameRawModel12.Group = "InterfaceModules";
		nameRawModel12.NameRaw = "ShowMetrics";
		nameRawModel12.RunActionBoolean(enabled: false);
		nameRawModel12.RegistryValue = "ShowMetrics";
		nameRawModel12.IconString = "CarSpeedLimiter";
		observableCollection.Add(nameRawModel12);
		NameRawModel2 nameRawModel13 = new NameRawModel2();
		nameRawModel13.Group = "InterfaceModules";
		nameRawModel13.NameRaw = "ShowRAMMetrics";
		nameRawModel13.RunActionBoolean(enabled: false);
		nameRawModel13.RegistryValue = "ShowRAMMetrics";
		nameRawModel13.IconString = "Memory";
		observableCollection.Add(nameRawModel13);
		NameRawModel2 nameRawModel14 = new NameRawModel2();
		nameRawModel14.Group = "InterfaceModules";
		nameRawModel14.NameRaw = "ShowDISKMetrics";
		nameRawModel14.RunActionBoolean(enabled: false);
		nameRawModel14.RegistryValue = "ShowDISKMetrics";
		nameRawModel14.IconString = "Harddisk";
		observableCollection.Add(nameRawModel14);
		NameRawModel2 nameRawModel15 = new NameRawModel2();
		nameRawModel15.Group = "InterfaceModules";
		nameRawModel15.NameRaw = "ForceEnableDrivers2";
		nameRawModel15.RunActionBoolean(enabled: false);
		nameRawModel15.RegistryValue = "ForceEnableDrivers";
		nameRawModel15.IconString = "Security";
		observableCollection.Add(nameRawModel15);
		NameRawModel2 nameRawModel16 = new NameRawModel2();
		nameRawModel16.Group = "SkipPagesSettings";
		nameRawModel16.NameRaw = "DoNotShowStoreXFirstPage";
		nameRawModel16.RunActionBoolean(enabled: false);
		nameRawModel16.RegistryValue = "DoNotShowStoreXFirstPage";
		nameRawModel16.IconString = "ImageOffOutline";
		observableCollection.Add(nameRawModel16);
		NameRawModel2 nameRawModel17 = new NameRawModel2();
		nameRawModel17.Group = "SkipPagesSettings";
		nameRawModel17.NameRaw = "DoNotShowIFEOFirstPage";
		nameRawModel17.RunActionBoolean(enabled: false);
		nameRawModel17.RegistryValue = "DoNotShowIFEOFirstPage";
		nameRawModel17.IconString = "ImageOffOutline";
		observableCollection.Add(nameRawModel17);
		NameRawModel2 nameRawModel18 = new NameRawModel2();
		nameRawModel18.Group = "SkipPagesSettings";
		nameRawModel18.NameRaw = "DoNotShowProcessXFirstPage";
		nameRawModel18.RunActionBoolean(enabled: false);
		nameRawModel18.RegistryValue = "DoNotShowProcessXFirstPage";
		nameRawModel18.IconString = "ImageOffOutline";
		observableCollection.Add(nameRawModel18);
		NameRawModel2 nameRawModel19 = new NameRawModel2();
		nameRawModel19.Group = "SkipPagesSettings";
		nameRawModel19.NameRaw = "DoNotShowInternetTFirstPage";
		nameRawModel19.RunActionBoolean(enabled: false);
		nameRawModel19.RegistryValue = "DoNotShowInternetTFirstPage";
		nameRawModel19.IconString = "ImageOffOutline";
		observableCollection.Add(nameRawModel19);
		NameRawModel2 nameRawModel20 = new NameRawModel2();
		nameRawModel20.Group = "SkipPagesSettings";
		nameRawModel20.NameRaw = "DoNotShowPcBenchmarkFirstPage";
		nameRawModel20.RunActionBoolean(enabled: false);
		nameRawModel20.RegistryValue = "DoNotShowPcBenchmarkFirstPage";
		nameRawModel20.IconString = "ImageOffOutline";
		observableCollection.Add(nameRawModel20);
		NameRawModel2 nameRawModel21 = new NameRawModel2();
		nameRawModel21.Group = "BoosterX";
		nameRawModel21.NameRaw = "ShowWelcomeTodoFirstSteps";
		nameRawModel21.RunActionBoolean(enabled: false);
		nameRawModel21.RegistryValue = "WelcomeTodoShowFirstSteps";
		nameRawModel21.IconString = "CheckboxMarkedCircleAutoOutline";
		observableCollection.Add(nameRawModel21);
		NameRawModel2 nameRawModel22 = new NameRawModel2();
		nameRawModel22.Group = "BoosterX";
		nameRawModel22.NameRaw = "ShowDiscordRPC";
		nameRawModel22.RunActionBoolean(enabled: false);
		nameRawModel22.RegistryValue = "ShowDiscordRPC";
		nameRawModel22.IconString = "HumanMaleBoard";
		observableCollection.Add(nameRawModel22);
		NameRawModel2 nameRawModel23 = new NameRawModel2();
		nameRawModel23.Group = "BoosterX";
		nameRawModel23.NameRaw = "ShowErrors";
		nameRawModel23.RunActionBoolean(enabled: false);
		nameRawModel23.RegistryValue = "ShowErrors";
		nameRawModel23.IconString = "AlertCircle";
		observableCollection.Add(nameRawModel23);
		NameRawModel2 nameRawModel24 = new NameRawModel2();
		nameRawModel24.Group = "BoosterX";
		nameRawModel24.NameRaw = "AutoUpdate";
		nameRawModel24.RunActionBoolean(enabled: false);
		nameRawModel24.RegistryValue = "AutoUpdate";
		nameRawModel24.IconString = "ProgressDownload";
		observableCollection.Add(nameRawModel24);
		ObservableCollection<NameRawModel2> observableCollection2 = observableCollection;
		foreach (WindowsModeEntry item in HistoryCaptureWindowsHelper._list)
		{
			NameRawModel2 nameRawModel25 = new NameRawModel2();
			nameRawModel25.Group = "History";
			nameRawModel25.NameRaw = item.GetText2();
			nameRawModel25.RunActionBoolean(enabled: false);
			nameRawModel25.RegistryValue = item.GetText();
			nameRawModel25.IconString = item.GetText3();
			observableCollection2.Add(nameRawModel25);
		}
		_nameRawModel2 = GetNameRawModel22();
		observableCollection2.Add(_nameRawModel2);
		_nameRawModel22 = GetNameRawModel23();
		observableCollection2.Insert(observableCollection2.Count - 4, _nameRawModel22);
		NameRawModel2 nameRawModel26 = new NameRawModel2();
		nameRawModel26.Group = "AdvancedUser";
		nameRawModel26.NameRaw = "InstantTweaksApply";
		nameRawModel26.RunActionBoolean(enabled: true);
		nameRawModel26.RegistryValue = "InstantTweaksApply";
		nameRawModel26.IconString = "CheckboxMarkedCircleAutoOutline";
		observableCollection2.Add(nameRawModel26);
		return observableCollection2;
	}

	private void SetSelectedCategoryKey()
	{
		_categories.Clear();
		IOrderedEnumerable<IGrouping<string, NameRawModel2>> orderedEnumerable = SettingsVMs.Where((NameRawModel2 nameRawModel210) => ClientConfigManifestService.GetInstance().Validate("setting", nameRawModel210.NameRaw)).Where((NameRawModel2 nameRawModel211) => !nameRawModel211.GroupKey.IsNullOrEmptyOrLiteralNull()).GroupBy((NameRawModel2 nameRawModel212) => nameRawModel212.GroupKey, StringComparer.OrdinalIgnoreCase)
			.ToList()
			.OrderBy((IGrouping<string, NameRawModel2> grouping13) => CalculateValue(grouping13.Key))
			.ThenBy((IGrouping<string, NameRawModel2> grouping14) => grouping14.First().Group, StringComparer.CurrentCultureIgnoreCase);
		using (IEnumerator<IGrouping<string, NameRawModel2>> enumerator = orderedEnumerable.GetEnumerator())
		{
			MaterialIconKind materialIconKind;
			ObservableCollection<KeyItem> categories;
			string key;
			string text;
			for (; enumerator.MoveNext(); categories.Add(new KeyItem(key, text, materialIconKind, SetSelectedCategoryKeyString)))
			{
				IGrouping<string, NameRawModel2> current = enumerator.Current;
				NameRawModel2 nameRawModel213 = current.FirstOrDefault();
				materialIconKind = nameRawModel213?.Icon ?? MaterialIconKind.Cog;
				categories = _categories;
				key = current.Key;
				if (nameRawModel213 != null)
				{
					text = nameRawModel213.Group;
					if (text != null)
					{
						continue;
					}
				}
				text = current.Key;
			}
		}
		IGrouping<string, NameRawModel2> grouping15 = orderedEnumerable.FirstOrDefault();
		string text2;
		if (grouping15 != null)
		{
			text2 = grouping15.Key;
			if (text2 != null)
			{
				goto IL_0169;
			}
		}
		text2 = string.Empty;
		goto IL_0169;
		IL_0169:
		SelectedCategoryKey = text2;
		CleanupResources2();
	}

	private void SetSelectedCategoryKeyString(string value)
	{
		SelectedCategoryKey = value;
	}

	private void CleanupResources2()
	{
		foreach (KeyItem category in _categories)
		{
			category.SetIsSelected(string.Equals(category.Key, _selectedCategoryKey, StringComparison.OrdinalIgnoreCase), flag: true);
		}
	}

	private NameRawModel2 GetNameRawModel22()
	{
		NameRawModel2 nameRawModel3 = new NameRawModel2();
		nameRawModel3.Group = "BoosterX";
		nameRawModel3.NameRaw = "RemoveBoosterX";
		nameRawModel3.Identifier = "RemoveBoosterX";
		nameRawModel3.IconString = "DeleteAlertOutline";
		nameRawModel3.RunActionBoolean(enabled: false);
		nameRawModel3.ActionTextRaw = "RemoveBoosterXAction";
		NameRawModel2 nameRawModel2 = nameRawModel3;
		nameRawModel2.ActionIconString = "TrashCanOutline";
		nameRawModel2.ActionCommand = new RelayCommand(async delegate
		{
			await UpdateUiAsync(nameRawModel2);
		}, (object value20) => nameRawModel2.IsActionEnabled);
		return nameRawModel2;
	}

	private NameRawModel2 GetNameRawModel23()
	{
		NameRawModel2 nameRawModel3 = new NameRawModel2();
		nameRawModel3.Group = "BoosterX";
		nameRawModel3.NameRaw = "SetPinCode";
		nameRawModel3.Identifier = "ParentalControlPin";
		nameRawModel3.IconString = "ShieldLockOutline";
		nameRawModel3.RunActionBoolean(enabled: true);
		nameRawModel3.ActionTextRaw = "SetPinCodeAction";
		NameRawModel2 nameRawModel2 = nameRawModel3;
		nameRawModel2.ActionIconString = "ShieldKeyOutline";
		nameRawModel2.ActionCommand = new RelayCommand(async delegate
		{
			await NavigateToParentalControlPageAsync(nameRawModel2);
		}, (object value5) => nameRawModel2.IsActionEnabled);
		return nameRawModel2;
	}

	private void UpdateUi(object sender, EventArgs e)
	{
		Application.Current?.Dispatcher.Invoke(RunAction2);
	}

	private void RunAction2()
	{
		if (_nameRawModel22 != null)
		{
			if (ParentalControlPinService.HasPin())
			{
				_nameRawModel22.NameRaw = "RemovePinCode";
				_nameRawModel22.ActionTextRaw = "RemovePinCodeAction";
				_nameRawModel22.ActionIconString = "ShieldRemoveOutline";
			}
			else
			{
				_nameRawModel22.NameRaw = "SetPinCode";
				_nameRawModel22.ActionTextRaw = "SetPinCodeAction";
				_nameRawModel22.ActionIconString = "ShieldKeyOutline";
			}
			_nameRawModel22.RunAction2();
		}
	}

	private async Task UpdateUiAsync(NameRawModel2 nameRawModel2)
	{
		if (nameRawModel2.ActionInProgress || MessageBox.Show(LocalizationService.GetString("RemoveBoosterXConfirm"), LocalizationService.GetString("RemoveBoosterX"), MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			return;
		}
		nameRawModel2.ActionInProgress = true;
		try
		{
			int num = 0;
			try
			{
				await nameRawModel2.CancelOperationAsync(LocalizationService.GetString("Running"), VisualUtils.mainColor);
				if (!(await RemoveBoosterXHelper.CreateBooleanAsync()))
				{
					await nameRawModel2.CancelOperationAsync(LocalizationService.GetString("unknowserror"), VisualUtils.redColor);
				}
				else
				{
					await nameRawModel2.CancelOperationAsync(LocalizationService.GetString("RemoveBoosterXStarted"), VisualUtils.mainColor);
					await Task.Delay(1000);
					Application.Current.Dispatcher.Invoke(delegate
					{
						Application.Current.Shutdown();
					});
				}
			}
			catch
			{
				num = 1;
			}
			if (num == 1)
			{
				await nameRawModel2.CancelOperationAsync(LocalizationService.GetString("unknowserror"), VisualUtils.redColor);
			}
		}
		finally
		{
			nameRawModel2.ActionInProgress = false;
		}
	}

	private async Task NavigateToParentalControlPageAsync(NameRawModel2 nameRawModel2)
	{
		if (nameRawModel2.GetFlag() && !LicenseStateStore.IsProActive())
		{
			await nameRawModel2.CancelOperationAsync(LocalizationService.GetString("prorequired"), VisualUtils.redColor);
		}
		else if (!nameRawModel2.ActionInProgress)
		{
			nameRawModel2.ActionInProgress = true;
			try
			{
				CoreUtility15.SetParentalControlOption(ParentalControlPinService.HasPin() ? ((ParentalControlOption)1) : ((ParentalControlOption)0));
				NavigationService.GetInstance().Navigate<ParentalControlPage>(NavigationService.GetInstance().GetFrame(), flag: false);
			}
			finally
			{
				nameRawModel2.ActionInProgress = false;
			}
		}
	}

	private bool Matches(object value)
	{
		if (!(value is NameRawModel2 nameRawModel))
		{
			return false;
		}
		if (!ClientConfigManifestService.GetInstance().Validate("setting", nameRawModel.NameRaw))
		{
			return false;
		}
		if (_selectedCategoryKey.IsNullOrEmptyOrLiteralNull())
		{
			return true;
		}
		return string.Equals(nameRawModel.GroupKey, _selectedCategoryKey, StringComparison.OrdinalIgnoreCase);
	}

	private void RunAction3()
	{
		SettingItemsCollectionView?.Refresh();
	}

	private void UpdateUi2()
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.BeginInvoke(new Action(CleanupResources3));
		}
		else
		{
			CleanupResources3();
		}
	}

	private string GetText()
	{
		KeyItem keyItem = _categories.FirstOrDefault();
		string text;
		if (keyItem != null)
		{
			text = keyItem.Key;
			if (text != null)
			{
				goto IL_0020;
			}
		}
		text = string.Empty;
		goto IL_0020;
		IL_0020:
		return text;
	}

	private static int CalculateValue(string value)
	{
		if (value.Equals("AdvancedUser", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}
		if (value.Equals("InterfaceModules", StringComparison.OrdinalIgnoreCase))
		{
			return 1;
		}
		if (value.Equals("SkipPagesSettings", StringComparison.OrdinalIgnoreCase))
		{
			return 2;
		}
		if (value.Equals("BoosterX", StringComparison.OrdinalIgnoreCase))
		{
			return 4;
		}
		if (value.Equals("History", StringComparison.OrdinalIgnoreCase))
		{
			return 3;
		}
		return 100;
	}

	private void CleanupResources3()
	{
		foreach (NameRawModel2 settingsVM in SettingsVMs)
		{
			settingsVM.RunAction2();
		}
		SetSelectedCategoryKey();
		RunAction3();
	}
}
