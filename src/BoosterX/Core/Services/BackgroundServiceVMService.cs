using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class BackgroundServiceVMService : ObservableViewModelBase, IDisposable
{
	private readonly WinServiceWrapperViewModelService _key;

	private readonly ServiceNameModel _processId;

	private readonly bool _isSystemService;

	private bool _toDelete;

	private BitmapSource _icon;

	public string Key => _key.ServiceName;

	public string DeleteTweakKey => "BackgroundActivityServiceDelete:" + Key;

	public string ServiceViewName => _key.ServiceViewName;

	public string DisplayName => _key.DisplayName;

	public string ServiceName => _key.ServiceName;

	public string Description => _key.Description ?? string.Empty;

	public string ExecutablePath { get; }

	public string StatusText => _key.Service.Status.ToString();

	public string StartupTypeText => _key.NewStartMode.ToString();

	public int ProcessId => _processId.ProcessId;

	public ulong CpuCycles => _processId.GetUInt64();

	public long MemoryBytes => _processId.GetNumber();

	public string CpuCyclesText => UInt64Helper3.FormatText(_processId.GetUInt64());

	public string MemoryText => FormatText(_processId.GetNumber());

	public BitmapSource Icon
	{
		get
		{
			return _icon;
		}
		private set
		{
			SetProperty(ref _icon, value, "Icon", null, Array.Empty<string>());
		}
	}

	public Visibility CpuCyclesVisibility { get; private set; }

	public Visibility MemoryVisibility { get; private set; } = Visibility.Collapsed;

	public bool IsCatalogManaged => _key.WinServiceViewModel.IsCatalogManaged;

	public bool IsSharedHost => _processId.Validate();

	public string SharedHostText => string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("BackgroundActivitySharedHost"), _processId.GetNumber2());

	public bool IsSystemService => !_isSystemService;

	public bool IsTweakerModeEnabled
	{
		get
		{
			if (AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
			{
				return LicenseStateStore.IsProActive();
			}
			return false;
		}
	}

	public bool CanToggle
	{
		get
		{
			if (_isSystemService && _key.CheckBoxEnabled)
			{
				return LicenseStateStore.IsProActive();
			}
			return false;
		}
	}

	public bool HasPendingChange
	{
		get
		{
			if (!_key.HasChanges)
			{
				return ToDelete;
			}
			return true;
		}
	}

	public bool CanDelete
	{
		get
		{
			if (!ToDelete)
			{
				if (IsTweakerModeEnabled && !_key.IsBlocked)
				{
					return !IsSystemService;
				}
				return false;
			}
			return true;
		}
	}

	public string ToggleToolTip
	{
		get
		{
			if (!CanToggle)
			{
				if (LicenseStateStore.IsProActive())
				{
					return LocalizationService.GetString("BackgroundActivityServiceCannotChange");
				}
				return LocalizationService.GetString("ActivatePROToUse");
			}
			return string.Empty;
		}
	}

	public string DeleteToolTip
	{
		get
		{
			if (CanDelete)
			{
				return string.Empty;
			}
			if (!IsTweakerModeEnabled)
			{
				return LocalizationService.GetString("BackgroundActivityTweakerModeRequired");
			}
			if (!_key.IsBlocked)
			{
				return LocalizationService.GetString("BackgroundActivitySystemServiceDeleteNotAllowed");
			}
			return LocalizationService.GetString("BackgroundActivityServiceRequired");
		}
	}

	public string DeleteButtonText
	{
		get
		{
			if (!ToDelete)
			{
				return LocalizationService.GetString("BackgroundActivityDeleteService");
			}
			return LocalizationService.GetString("BackgroundProcessesCancel");
		}
	}

	public Visibility DescriptionVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Description))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ExecutablePathVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ExecutablePath))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ProcessIdVisibility
	{
		get
		{
			if (ProcessId <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility SharedHostVisibility
	{
		get
		{
			if (!IsSharedHost)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public RelayCommand OpenRegistryLocationCommand { get; }

	public RelayCommand OpenFileLocationCommand { get; }

	public bool IsDisabled
	{
		get
		{
			return _key.IsDisabled;
		}
		set
		{
			if (value != IsDisabled && CanToggle && BackgroundProcessSafetyHelper.ReadRegistryValue(ServiceName))
			{
				_key.RunActionBoolean(value);
				RunAction3();
			}
		}
	}

	public bool IsEnabledSwitch
	{
		get
		{
			return !IsDisabled;
		}
		set
		{
			IsDisabled = !value;
		}
	}

	public Style CheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, IsEnabledSwitch));

	public bool ToDelete
	{
		get
		{
			return _toDelete;
		}
		set
		{
			if ((!value || CanDelete) && SetProperty(ref _toDelete, value, "ToDelete", null, new string[1] { "DeleteButtonText" }))
			{
				RunAction2();
				OnPropertyChanged("CanDelete");
				OnPropertyChanged("DeleteToolTip");
				OnPropertyChanged("HasPendingChange");
			}
		}
	}

	public BackgroundServiceVMService(WinServiceWrapperViewModelService input, ServiceNameModel serviceNameModel)
	{
		_key = input ?? throw new ArgumentNullException("service");
		_processId = serviceNameModel ?? new ServiceNameModel
		{
			ServiceName = _key.ServiceName
		};
		ExecutablePath = _processId.ExecutablePath;
		_isSystemService = BackgroundProcessSafetyHelper.ReadRegistryValue(_key.ServiceName);
		_toDelete = TweakQueueManager.GetInstance().Compute4<BackgroundServiceDeleteTweakService>(DeleteTweakKey) != null;
		OpenRegistryLocationCommand = new RelayCommand(ExecuteOpenRegistryLocation);
		OpenFileLocationCommand = new RelayCommand(ExecuteOpenFileLocation);
		_key.PropertyChanged += OnPropertyChanged;
		UpdateAsync3().ApplyTask(flag: false);
	}

	public void RunActionBoolean(bool enabled)
	{
		_key.ShowDisplayName = enabled;
	}

	public void ApplyTweakingStateKind2(TweakingStateKind2 tweakingStateKind2)
	{
		CpuCyclesVisibility = ((tweakingStateKind2 != 0) ? Visibility.Collapsed : Visibility.Visible);
		MemoryVisibility = ((tweakingStateKind2 != (TweakingStateKind2)1) ? Visibility.Collapsed : Visibility.Visible);
		OnPropertyChanged("CpuCyclesVisibility");
		OnPropertyChanged("MemoryVisibility");
	}

	public void Dispose()
	{
		_key.PropertyChanged -= OnPropertyChanged;
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private void RunAction2()
	{
		if (ToDelete)
		{
			TweakQueueManager.GetInstance().ComputeString(DeleteTweakKey, () => new BackgroundServiceDeleteTweakService(), ServiceName, flag3: true, IsTweakerModeEnabled);
		}
		else
		{
			TweakQueueManager.GetInstance().ValidateString<BackgroundServiceDeleteTweakService>(DeleteTweakKey);
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		case "Service":
		case "IsChecked":
		case "HasChanges":
		case "IsDisabled":
		case "NewStartMode":
		case "CheckBoxEnabled":
		case "ServiceViewName":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			RunAction3();
		}
	}

	private void RunAction3()
	{
		OnPropertyChanged("ServiceViewName");
		OnPropertyChanged("StatusText");
		OnPropertyChanged("StartupTypeText");
		OnPropertyChanged("IsDisabled");
		OnPropertyChanged("IsEnabledSwitch");
		OnPropertyChanged("CanToggle");
		OnPropertyChanged("ToggleToolTip");
		OnPropertyChanged("HasPendingChange");
	}

	private async Task UpdateAsync3()
	{
		try
		{
			Icon = await WindowsServiceHelper.ResolveBitmapSourceAsync(ServiceName);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundServiceVM] Failed to load icon for " + ServiceName, exception);
		}
	}

	private void OpenRegistryLocation()
	{
		try
		{
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM regedit.exe");
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit", "LastKey", "HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + ServiceName);
			ProcessUtilsHelper.LaunchProcess6("regedit");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundServiceVM] Failed to open registry location for " + ServiceName, exception);
		}
	}

	private void OpenFileLocation()
	{
		try
		{
			string text = WindowsPathHelper.FormatText(ExecutablePath);
			if (File.Exists(text))
			{
				Process.Start("explorer.exe", "/select,\"" + text + "\"");
				return;
			}
			string text2 = WindowsPathHelper.FormatTextString(ExecutablePath);
			if (Directory.Exists(text2))
			{
				Process.Start("explorer.exe", "\"" + text2 + "\"");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundServiceVM] Failed to open executable location for " + ServiceName, exception);
		}
	}

	private static string FormatText(long value)
	{
		if ((double)value < 1024.0)
		{
			return $"{value} B";
		}
		if ((double)value < 1048576.0)
		{
			return $"{(double)value / 1024.0:F1} KB";
		}
		if ((double)value < 1073741824.0)
		{
			return $"{(double)value / 1024.0 / 1024.0:F1} MB";
		}
		return $"{(double)value / 1024.0 / 1024.0 / 1024.0:F1} GB";
	}

	private void ExecuteOpenRegistryLocation(object value)
	{
		OpenRegistryLocation();
	}

	private void ExecuteOpenFileLocation(object value)
	{
		OpenFileLocation();
	}
}
