using System;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class ChangingMsiService : NameModel16
{
	private DeviceVMService _deviceVMService;

	public ChangingMsiService(DeviceVMService deviceVMService)
	{
		_deviceVMService = deviceVMService;
	}

	public DeviceVMService GetDeviceVMService()
	{
		return _deviceVMService;
	}

	protected override void DeletePath(object value)
	{
		if (!(value is DeviceVMService deviceVMService))
		{
			throw new ArgumentException("A device change is required.");
		}
		if (deviceVMService.HasChangesMSI)
		{
			RunAction2("ChangingMsi");
			RegistryService3.WriteRegistryValue("HKLM\\SYSTEM\\CurrentControlSet\\Enum\\" + deviceVMService.Id + "\\Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties", "MSISupported", deviceVMService.MsiStatus ? "0" : "1", RegistryValueKind.DWord, flag4: true);
		}
		if (!deviceVMService.HasChangesEnabled)
		{
			return;
		}
		RunAction2("ChangingDeviceStatus");
		if (!deviceVMService.IsEnabled && !PnpUtilsService.Validate(deviceVMService.Id, deviceVMService.Name, deviceVMService.ClassName))
		{
			throw new InvalidOperationException("Failed to disable device: " + deviceVMService.Id);
		}
		if (deviceVMService.IsEnabled)
		{
			if (!string.IsNullOrEmpty(deviceVMService?.Name) && deviceVMService.Name.StartsWith("WAN Miniport", StringComparison.OrdinalIgnoreCase))
			{
				PnpUtilsService.CleanupResourcesString(deviceVMService.Id);
			}
			if (!PnpUtilsService.ValidateString(deviceVMService.Id, deviceVMService.ClassName))
			{
				throw new InvalidOperationException("Failed to enable device: " + deviceVMService.Id);
			}
		}
	}
}
