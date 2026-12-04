using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class MsiSupportedDevicesModelHandler
{
	private static MsiSupportedDevicesModel _msiSupportedDevicesModel = new MsiSupportedDevicesModel();

	private static bool _isEnabled = false;

	private static Task _task = Task.CompletedTask;

	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public static MsiSupportedDevicesModel ResolveMsiSupportedDevicesModel(bool enabled)
	{
		if (!_isEnabled || enabled)
		{
			TweakQueueManager.GetInstance().RemoveEntry2<ChangingMsiService>();
			_isEnabled = true;
			_task = UpdateUiAsync(enabled);
		}
		return _msiSupportedDevicesModel;
	}

	private static async Task UpdateUiAsync(bool enabled)
	{
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				_msiSupportedDevicesModel.ResetState();
			});
			List<ManufacturerModel2> collection = PnpUtilsService.ResolveManufacturerModel22(await ReadOnlyListHelper.ResolveReadOnlyListAsync((BoosterXOptionKind12)1, enabled).ConfigureAwait(continueOnCapturedContext: false), PnpUtilsService.GetClassNameModel());
			_msiSupportedDevicesModel.List.AddRange(collection);
			if (_msiSupportedDevicesModel.List.Count == 0)
			{
				return;
			}
			List<DeviceVMService> list = _msiSupportedDevicesModel.List.Where((ManufacturerModel2 manufacturerMo14) => manufacturerMo14?.GetFlag() ?? false).Where((ManufacturerModel2 manufacturerMo15) => !string.IsNullOrEmpty(manufacturerMo15.Name) && !manufacturerMo15.Name.Validate("audio")).Select((ManufacturerModel2 manufacturerMo16) => new DeviceVMService(manufacturerMo16, flag: true, string.Empty))
				.ToList();
			List<DeviceVMService> list2 = ManufacturerModelHelper.ResolveManufacturerModel2(_msiSupportedDevicesModel.List).Select((ManufacturerModel2 manufacturerMo17) => new DeviceVMService(manufacturerMo17, flag: false, string.Empty)).ToList();
			KindModel6[] array = ManufacturerModelHelper.ResolveKindModel6(_msiSupportedDevicesModel.List);
			List<IconModel3> list3 = new List<IconModel3>(array.Length);
			KindModel6[] array2 = array;
			foreach (KindModel6 kindModel in array2)
			{
				IconModel3 iconModel = new IconModel3
				{
					Devices = new ObservableCollection<DeviceVMService>(kindModel.Devices.Select((ManufacturerModel2 manufacturerMo18) => new DeviceVMService(manufacturerMo18, flag: false, string.Empty)))
				};
				switch (kindModel.Kind)
				{
				case BluetoothMode.Bluetooth:
					iconModel.Name = "Bluetooth";
					iconModel.Description = LocalizationService.GetString("BlutoothDevicesDesc");
					break;
				case BluetoothMode.PrintQueue:
					iconModel.Name = LocalizationService.GetString("Print");
					iconModel.Description = LocalizationService.GetString("PrintDesc");
					break;
				case BluetoothMode.WanMiniports:
					iconModel.Name = "WAN Miniports";
					iconModel.Description = LocalizationService.GetString("WanMiniPortsDesc");
					break;
				case BluetoothMode.NoDriverDevices:
					iconModel.Name = LocalizationService.GetString("NoDriverDevices");
					iconModel.Description = LocalizationService.GetString("NoDriverDevicesDesc");
					break;
				}
				list3.Add(iconModel);
			}
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				foreach (DeviceVMService item in list)
				{
					_msiSupportedDevicesModel.MsiSupportedDevices.Add(item);
				}
				foreach (DeviceVMService item2 in list2)
				{
					_msiSupportedDevicesModel.CanBeDisabled.Add(item2);
				}
				foreach (IconModel3 item3 in list3)
				{
					_msiSupportedDevicesModel.CustomDisableDevices.Add(item3);
				}
			});
		}
		catch
		{
		}
		finally
		{
			_semaphore.Release();
		}
	}

	public static async Task CleanupResourcesAsync()
	{
		if (!_isEnabled)
		{
			ResolveMsiSupportedDevicesModel(enabled: false);
		}
		await UpdateAsync();
		bool flag = TweakingModeControllerService.GetInstance().Validate();
		foreach (DeviceVMService msiSupportedDevice in _msiSupportedDevicesModel.MsiSupportedDevices)
		{
			msiSupportedDevice.MsiStatus = false;
		}
		if (!flag)
		{
			return;
		}
		foreach (DeviceVMService item in _msiSupportedDevicesModel.CanBeDisabled)
		{
			item.IsEnabled = false;
		}
	}

	public static async Task CleanupResourcesAsync2()
	{
		if (!_isEnabled)
		{
			ResolveMsiSupportedDevicesModel(enabled: false);
		}
		await UpdateAsync();
		bool flag = TweakingModeControllerService.GetInstance().Validate();
		foreach (DeviceVMService msiSupportedDevice in _msiSupportedDevicesModel.MsiSupportedDevices)
		{
			msiSupportedDevice.MsiStatus = false;
		}
		if (!flag)
		{
			return;
		}
		foreach (DeviceVMService item in _msiSupportedDevicesModel.CanBeDisabled)
		{
			item.IsEnabled = false;
		}
		foreach (IconModel3 customDisableDevice in _msiSupportedDevicesModel.CustomDisableDevices)
		{
			customDisableDevice.IsDisabled = true;
		}
	}

	public static async Task CleanupResourcesAsync3()
	{
		if (!_isEnabled)
		{
			ResolveMsiSupportedDevicesModel(enabled: false);
		}
		await UpdateAsync();
		foreach (DeviceVMService item in _msiSupportedDevicesModel.CanBeDisabled)
		{
			item.IsEnabled = true;
		}
		foreach (IconModel3 customDisableDevice in _msiSupportedDevicesModel.CustomDisableDevices)
		{
			customDisableDevice.IsDisabled = false;
		}
	}

	public static async Task UpdateAsync()
	{
		Task task = _task ?? Task.CompletedTask;
		await Task.WhenAny(task, Task.Delay(10000)).ConfigureAwait(continueOnCapturedContext: false);
	}
}
