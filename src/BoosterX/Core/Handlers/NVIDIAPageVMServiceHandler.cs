using System.Windows;

namespace BoosterX.Core;

internal sealed class NVIDIAPageVMServiceHandler
{
	private static NVIDIAPageVMService _nVIDIAPageVMService;

	private static bool _isEnabled;

	public static NVIDIAPageVMService UpdateUi(bool enabled)
	{
		if (!_isEnabled || enabled)
		{
			if (Application.Current.Dispatcher.CheckAccess())
			{
				_nVIDIAPageVMService = new NVIDIAPageVMService();
			}
			else
			{
				Application.Current.Dispatcher.Invoke(delegate
				{
					_nVIDIAPageVMService = new NVIDIAPageVMService();
				});
			}
			_isEnabled = _nVIDIAPageVMService != null;
		}
		if (_nVIDIAPageVMService != null)
		{
			if (Application.Current.Dispatcher.CheckAccess())
			{
				_nVIDIAPageVMService.UpdateAsync3();
			}
			else
			{
				Application.Current.Dispatcher.Invoke(delegate
				{
					_nVIDIAPageVMService.UpdateAsync3();
				});
			}
		}
		return _nVIDIAPageVMService;
	}
}
