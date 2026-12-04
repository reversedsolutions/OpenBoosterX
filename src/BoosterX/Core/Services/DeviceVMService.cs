using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class DeviceVMService : ObservableViewModelBase
{
	private ManufacturerModel2 _name;

	private ChangingMsiService _changingMsiService;

	private bool _isEnabled;

	private string _descriptionText = string.Empty;

	private bool _hasChangesEnabled;

	private bool _msiStatus;

	public string Name => _name.Name;

	public string ClassName => _name.GetText();

	public string ClassGuid => _name.GetText2();

	public BitmapSource Icon => SystemManagerService10.ResolveBitmapSource(_name.GetText2());

	public string Id => _name.Id;

	public string Description => DescriptionText;

	public string DescriptionText
	{
		get
		{
			if (_descriptionText == string.Empty)
			{
				if (!_isEnabled)
				{
					return LocalizationService.GetString("DisableDeviceDesc");
				}
				return LocalizationService.GetString("MsiDeviceDesc");
			}
			return _descriptionText;
		}
	}

	public string DriverName => _name.DriverName;

	public string Manufacturer => _name.Manufacturer;

	public string Status => _name.Status;

	public bool? CurrentStatus { get; set; }

	public Style EnabledCheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, !CurrentStatus));

	public bool IsDeviceDisabled
	{
		get
		{
			return !IsEnabled;
		}
		set
		{
			IsEnabled = !value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return _hasChangesEnabled;
		}
		set
		{
			bool num = !CurrentStatus.HasValue;
			if (!CurrentStatus.HasValue)
			{
				CurrentStatus = value;
			}
			_hasChangesEnabled = value;
			OnPropertyChanged("HasChangesEnabled");
			OnPropertyChanged("IsEnabled");
			OnPropertyChanged("IsDeviceDisabled");
			if (num)
			{
				OnPropertyChanged("EnabledCheckBoxStyle");
			}
			RunAction5();
		}
	}

	public bool? MsiCurrentStatus { get; set; }

	public Style MsiCheckBoxStyle => LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, !MsiCurrentStatus));

	public bool IsMsiEnabled
	{
		get
		{
			return !MsiStatus;
		}
		set
		{
			MsiStatus = !value;
		}
	}

	public bool MsiStatus
	{
		get
		{
			return _msiStatus;
		}
		set
		{
			bool num = !MsiCurrentStatus.HasValue;
			bool? msiCurrentStatus = MsiCurrentStatus;
			bool valueOrDefault = msiCurrentStatus.GetValueOrDefault();
			if (!msiCurrentStatus.HasValue)
			{
				valueOrDefault = value;
				bool? msiCurrentStatus2 = valueOrDefault;
				MsiCurrentStatus = msiCurrentStatus2;
			}
			_msiStatus = value;
			OnPropertyChanged("HasChangesMSI");
			OnPropertyChanged("MsiStatus");
			OnPropertyChanged("IsMsiEnabled");
			if (num)
			{
				OnPropertyChanged("MsiCheckBoxStyle");
			}
			RunAction6();
		}
	}

	public bool HasChangesMSI => MsiStatus != MsiCurrentStatus;

	public bool HasChangesEnabled => IsEnabled != CurrentStatus;

	public DeviceVMService(ManufacturerModel2 manufacturerModel2, bool flag = false, string text2 = "")
	{
		_changingMsiService = new ChangingMsiService(this);
		_name = manufacturerModel2;
		_isEnabled = flag;
		_descriptionText = text2;
		RunAction2();
	}

	private void RunAction2()
	{
		CurrentStatus = _name.Status == "Started";
		_hasChangesEnabled = CurrentStatus.GetValueOrDefault();
		OnPropertyChanged("IsEnabled");
		MsiCurrentStatus = _name.GetFlag2();
		_msiStatus = MsiCurrentStatus.GetValueOrDefault();
		OnPropertyChanged("MsiStatus");
	}

	private void RunAction3()
	{
		CheckStatusAsync().ApplyTask(flag: false);
	}

	private async Task CheckStatusAsync()
	{
		try
		{
			await Task.Run((Action)RunAction9);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[DeviceVM] CheckStatusAsync failed to check device status", exception);
		}
	}

	private void RunAction4()
	{
		ForceUpdateStatusAsync().ApplyTask(flag: false);
	}

	private async Task ForceUpdateStatusAsync()
	{
		try
		{
			await Task.Run((Action)RunAction10);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[DeviceVM] ForceUpdateStatusAsync failed during device status refresh", exception);
		}
	}

	private void RunAction5()
	{
		if (!HasChangesEnabled)
		{
			RunAction8();
		}
		else
		{
			RunAction7();
		}
	}

	private void RunAction6()
	{
		if (!HasChangesMSI)
		{
			RunAction8();
		}
		else
		{
			RunAction7();
		}
	}

	private void RunAction7()
	{
		AddTweakAsync().ApplyTask(flag: false);
	}

	private async Task AddTweakAsync()
	{
		try
		{
			if (AppSettings.Stored.GetInstantTweaksApply().GetValueOrDefault() && LicenseStateStore.IsProActive())
			{
				await Task.Run((Func<Task>)UpdateAsync3);
				RunAction4();
			}
			else
			{
				TweakQueueManager.GetInstance().ComputeString(_name.Id, GetChangingMsiService, this, flag3: false, flag4: true);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[DeviceVM] AddTweakAsync failed to add device tweak", exception);
		}
	}

	public async Task UpdateAsync3()
	{
		await Task.Run((Action)RunAction11);
	}

	private void RunAction8()
	{
		TweakQueueManager.GetInstance().ContainsItemType(typeof(ChangingMsiService), _name.Id);
	}

	private void RunAction9()
	{
		IsEnabled = _name.Status == "Started";
		MsiStatus = _name.GetFlag2();
	}

	private void RunAction10()
	{
		if (_isEnabled)
		{
			MsiCurrentStatus = null;
			MsiStatus = !RegistryService2.GetInstance().ReadRegistryValueString(_name.Id);
		}
		else
		{
			CurrentStatus = null;
			IsEnabled = RegistryService2.GetInstance().Validate(_name.Id);
		}
	}

	private ChangingMsiService GetChangingMsiService()
	{
		return _changingMsiService;
	}

	private void RunAction11()
	{
		_changingMsiService?.RunAction(this);
	}
}
