using System;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboStateService
{
	private readonly Func<ScopeModel> _selector;

	internal AmdPboStateService(Func<ScopeModel> selector = null)
	{
		_selector = selector;
	}

	internal ScopeModel GetScopeModel()
	{
		if (_selector == null)
		{
			return ScopeModel.GetInstance();
		}
		try
		{
			return _selector() ?? ScopeModel.GetInstance();
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[AmdPboState] Firmware configuration reader failed: " + ex.Message);
			ScopeModel scopeModel = new ScopeModel();
			scopeModel.SetTextString("FirmwareReaderFailed:" + ex.GetType().Name);
			return scopeModel;
		}
	}
}
