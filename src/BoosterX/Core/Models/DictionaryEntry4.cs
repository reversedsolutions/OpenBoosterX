using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class DictionaryEntry4
{
	private readonly Dictionary<string, int> _cache = new Dictionary<string, int>();

	private bool _isEnabled;

	private bool _isEnabled2;

	internal void ResetState(bool enabled)
	{
		_isEnabled = enabled;
		_cache.Clear();
		_isEnabled2 = false;
	}

	internal void RunAction()
	{
		_isEnabled2 = true;
	}

	internal void CleanupResources(GuidManager guidManager)
	{
		if (guidManager == null)
		{
			return;
		}
		foreach (StatusModel2 readOnly in guidManager.GetReadOnlyList())
		{
			if (readOnly.Status == BoosterX.UI.BlockedMode.Accepted && readOnly.GetControlModel() != null)
			{
				_cache[FormatText(readOnly.GetControlModel())] = readOnly.GetControlModel().Margin;
			}
		}
	}

	internal BootIdentityModel2 GetBootIdentityModel2()
	{
		return new BootIdentityModel2
		{
			PendingTransaction = _isEnabled2,
			Values = new Dictionary<string, int>(_cache),
			Source = (_isEnabled ? BoosterX.UI.UnavailableMode.Simulation : BoosterX.UI.UnavailableMode.ApplyResultObservation)
		};
	}

	private static string FormatText(ControlModel controlModel)
	{
		if (controlModel.Control != 0)
		{
			return BootIdentityModel2.FormatTextInt32(controlModel.CcdIndex, controlModel.CoreWithinCcd);
		}
		return "all";
	}
}
