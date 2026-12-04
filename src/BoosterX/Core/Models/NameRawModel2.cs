using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Core;

public sealed class NameRawModel2 : ObservableViewModelBase
{
	private string _nameRaw;

	private string _identifier;

	private string _group;

	private string _group2;

	private string _registryValue;

	private bool _flag;

	private MaterialIconKind _materialIconKind;

	private RelayCommand _actionCommand;

	private string _actionTextRaw;

	private MaterialIconKind _actionIcon;

	private bool _actionInProgress;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusForeground = VisualUtils.mainColor;

	private double _statusOpacity;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	public string NameRaw
	{
		get
		{
			return _nameRaw;
		}
		set
		{
			_nameRaw = value;
			Name = LocalizationService.GetString(value);
			Description = LocalizationService.GetString(value + "Desc");
			OnPropertyChanged("Name");
			OnPropertyChanged("Description");
			OnPropertyChanged("NameRaw");
		}
	}

	public string Identifier
	{
		get
		{
			return _identifier;
		}
		set
		{
			_identifier = value;
			OnPropertyChanged("Identifier");
		}
	}

	public string Name { get; set; }

	public string Description { get; set; }

	public string Group
	{
		get
		{
			return _group2;
		}
		set
		{
			_group = value;
			_group2 = LocalizationService.GetString(value);
			OnPropertyChanged("Group");
			OnPropertyChanged("GroupKey");
		}
	}

	public string GroupKey => _group;

	public string RegistryValue
	{
		get
		{
			return _registryValue;
		}
		set
		{
			_registryValue = value;
			OnPropertyChanged("IsEnabled");
			OnPropertyChanged("IsToggleChecked");
			OnPropertyChanged("CheckBoxStyle");
			OnPropertyChanged("HasToggle");
			OnPropertyChanged("ToggleVisibility");
			RunAction3();
		}
	}

	internal bool? WelcomeTodoShowFirstSteps
	{
		get
		{
			if (_registryValue.IsNullOrEmptyOrLiteralNull())
			{
				return false;
			}
			if (_flag && !LicenseStateStore.IsProActive())
			{
				return null;
			}
			if (_registryValue == "WelcomeTodoShowFirstSteps")
			{
				return StartedOptimizationModel.Validate4();
			}
			if (_registryValue == "ShowIFEOPage")
			{
				return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString(_registryValue, "BoosterX"))).GetValueOrDefault();
			}
			return new bool?(Convert.ToBoolean(RegistryStorageService.ReadString(_registryValue, "BoosterX"))).GetValueOrDefault(true);
		}
		set
		{
			if (_registryValue.IsNullOrEmptyOrLiteralNull() || (_flag && !LicenseStateStore.IsProActive()))
			{
				return;
			}
			if (_registryValue == "WelcomeTodoShowFirstSteps")
			{
				StartedOptimizationModel.RunActionBoolean(value.GetValueOrDefault());
				OnPropertyChanged("IsEnabledCheck");
				RunAction3();
				return;
			}
			RegistryStorageService.WriteString(_registryValue, value.ToString(), "BoosterX");
			if (_registryValue == "ShowIFEOPage")
			{
				InternetTestService.RunAction2();
			}
			if (RegistryValue == "ShowExperimentalTweaks" || RegistryValue == "ShowHiddenTweaks")
			{
				Task.Run(() => TweaksResourceLoader.CleanupResourcesAsync());
			}
			if (RegistryValue == "TweakerMode")
			{
				TweaksResourceLoader.CalculateValueTweakingMode(TweakingModeControllerService.GetInstance().GetTweakingMode());
				TweaksResourceLoader.UpdateUi();
			}
			OnPropertyChanged("IsEnabledCheck");
			RunAction3();
		}
	}

	public bool? IsEnabled
	{
		get
		{
			return WelcomeTodoShowFirstSteps;
		}
		set
		{
			if (IsPolicyEnabled)
			{
				WelcomeTodoShowFirstSteps = value;
				OnPropertyChanged("IsEnabled");
				OnPropertyChanged("IsToggleChecked");
			}
		}
	}

	public bool? IsToggleChecked
	{
		get
		{
			return IsEnabled;
		}
		set
		{
			IsEnabled = value;
		}
	}

	public Style CheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, IsToggleChecked));

	public string ToggleText => string.Empty;

	public Visibility ProVisibility
	{
		get
		{
			if (!GetFlag())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool HasToggle => !_registryValue.IsNullOrEmptyOrLiteralNull();

	public Visibility ToggleVisibility
	{
		get
		{
			if (!HasToggle)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string IconString
	{
		set
		{
			try
			{
				if (Enum.TryParse<MaterialIconKind>(value, out var result))
				{
					Icon = result;
				}
			}
			catch
			{
				Icon = MaterialIconKind.Cog;
			}
		}
	}

	public MaterialIconKind Icon
	{
		get
		{
			return GetMaterialIconKind();
		}
		set
		{
			SetMaterialIconKind(value);
			OnPropertyChanged("Icon");
		}
	}

	public RelayCommand ActionCommand
	{
		get
		{
			return _actionCommand;
		}
		set
		{
			_actionCommand = value;
			OnPropertyChanged("ActionCommand");
			OnPropertyChanged("ActionVisibility");
			CommandManager.InvalidateRequerySuggested();
		}
	}

	public string ActionTextRaw
	{
		get
		{
			return _actionTextRaw;
		}
		set
		{
			_actionTextRaw = value;
			OnPropertyChanged("ActionTextRaw");
			OnPropertyChanged("ActionText");
		}
	}

	public string ActionText => LocalizationService.GetString(ActionTextRaw);

	public MaterialIconKind ActionIcon
	{
		get
		{
			return _actionIcon;
		}
		set
		{
			_actionIcon = value;
			OnPropertyChanged("ActionIcon");
		}
	}

	public string ActionIconString
	{
		set
		{
			try
			{
				if (Enum.TryParse<MaterialIconKind>(value, out var result))
				{
					ActionIcon = result;
				}
			}
			catch
			{
				ActionIcon = MaterialIconKind.Cog;
			}
		}
	}

	public Visibility ActionVisibility
	{
		get
		{
			if (ActionCommand == null)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool ActionInProgress
	{
		get
		{
			return _actionInProgress;
		}
		set
		{
			if (_actionInProgress != value)
			{
				_actionInProgress = value;
				OnPropertyChanged("ActionInProgress");
				OnPropertyChanged("IsActionEnabled");
				CommandManager.InvalidateRequerySuggested();
			}
		}
	}

	public bool IsPolicyEnabled => ClientConfigManifestService.GetInstance().ValidateString("setting", NameRaw);

	public bool IsActionEnabled
	{
		get
		{
			if (IsPolicyEnabled && !ActionInProgress)
			{
				if (_flag)
				{
					return LicenseStateStore.IsProActive();
				}
				return true;
			}
			return false;
		}
	}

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

	public SolidColorBrush StatusForeground
	{
		get
		{
			return _statusForeground;
		}
		set
		{
			_statusForeground = value;
			OnPropertyChanged("StatusForeground");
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

	public void RunAction2()
	{
		OnPropertyChanged("IsEnabled");
		OnPropertyChanged("IsPolicyEnabled");
		OnPropertyChanged("CheckBoxStyle");
		OnPropertyChanged("IsActionEnabled");
		CommandManager.InvalidateRequerySuggested();
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal void RunActionBoolean(bool enabled)
	{
		_flag = enabled;
		OnPropertyChanged("IsPRO");
		OnPropertyChanged("CheckBoxStyle");
	}

	private MaterialIconKind GetMaterialIconKind()
	{
		return _materialIconKind;
	}

	private void SetMaterialIconKind(MaterialIconKind materialIconKind)
	{
		_materialIconKind = materialIconKind;
	}

	private async void RunAction3()
	{
		if (HasToggle)
		{
			await Task.Run((Func<Task>)UpdateAsync3);
		}
	}

	public async Task CancelOperationAsync(string value, SolidColorBrush brush)
	{
		_cts.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			while (StatusOpacity > 0.0)
			{
				StatusOpacity = Math.Max(0.0, StatusOpacity - 0.1);
				await Task.Delay(10, token);
			}
			StatusForeground = brush;
			StatusText = value;
			while (StatusOpacity < 1.0)
			{
				StatusOpacity = Math.Min(1.0, StatusOpacity + 2.0 / 15.0);
				await Task.Delay(10, token);
			}
		}
		catch
		{
		}
	}

	private async Task UpdateAsync3()
	{
		if (IsEnabled.GetValueOrDefault())
		{
			await CancelOperationAsync(LocalizationService.GetString("enabled"), VisualUtils.mainColor);
		}
		else if (!IsEnabled.HasValue)
		{
			await CancelOperationAsync(LocalizationService.GetString("prorequired"), VisualUtils.redColor);
		}
		else
		{
			await CancelOperationAsync(LocalizationService.GetString("disabled"), VisualUtils.redColor);
		}
	}
}
