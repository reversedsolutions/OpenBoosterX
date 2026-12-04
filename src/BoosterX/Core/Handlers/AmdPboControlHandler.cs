using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class AmdPboControlHandler
{
	internal static readonly AmdPboControlHandler _amdPboControlHandler = new AmdPboControlHandler();

	private static readonly IReadOnlyDictionary<AmdPboControl, PptMode> _readOnlyDictionary = new Dictionary<AmdPboControl, PptMode>
	{
		[AmdPboControl.Ppt] = PptMode.Ppt,
		[AmdPboControl.Tdc] = PptMode.Tdc,
		[AmdPboControl.Edc] = PptMode.Edc,
		[AmdPboControl.ThermalLimit] = PptMode.PboThermalLimit,
		[AmdPboControl.Scalar] = PptMode.PboScalarMultiplier,
		[AmdPboControl.BoostOverride] = PptMode.PboBoostOverride,
		[AmdPboControl.CurveOptimizerAllCore] = PptMode.CurveOptimizerAllCore,
		[AmdPboControl.CurveOptimizerPerCore] = PptMode.CurveOptimizerPerCore
	};

	internal bool TryGetValue(AmdPboControl amdPboControl, out PptMode pptMode)
	{
		return _readOnlyDictionary.TryGetValue(amdPboControl, out pptMode);
	}

	internal bool TryGetValuePptMode(PptMode pptMode, out AmdPboControl amdPboControl)
	{
		foreach (KeyValuePair<AmdPboControl, PptMode> item in _readOnlyDictionary)
		{
			if (item.Value == pptMode)
			{
				amdPboControl = item.Key;
				return true;
			}
		}
		amdPboControl = AmdPboControl.Ppt;
		return false;
	}
}
