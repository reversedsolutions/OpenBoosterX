using System;
using System.Threading.Tasks;

namespace BoosterX.Core;

public sealed class NetworkAdapterControllerService
{
	private static NetworkAdaptersVMService _networkAdaptersVMService;

	private static bool _isEnabled;

	public static NetworkAdaptersVMService ResolveNetworkAdaptersVMService(bool enabled)
	{
		if (!_isEnabled || enabled)
		{
			_isEnabled = true;
			if (_networkAdaptersVMService == null)
			{
				_networkAdaptersVMService = new NetworkAdaptersVMService();
			}
			_networkAdaptersVMService.RunAction2();
		}
		return _networkAdaptersVMService;
	}

	public static async Task UpdateAsync()
	{
		try
		{
			ResolveNetworkAdaptersVMService(enabled: false);
			await UpdateAsync2();
			_networkAdaptersVMService.MaximumClickCommand.Execute(null);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[NetworkAdapterController] Failed to apply maximum network adapter settings", exception);
		}
	}

	public static async Task UpdateAsync2()
	{
		int num = 0;
		while (!_networkAdaptersVMService.IsEnabled)
		{
			await Task.Delay(20);
			if (num <= 500)
			{
				num++;
				continue;
			}
			break;
		}
	}
}
