using System;
using System.Collections.Generic;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper4
{
	internal static IReadOnlyList<CoreController9> GetCoreController9()
	{
		Guid activeSchemeId = PPowerManager.GetActiveSchemeId();
		List<CoreController9> list = new List<CoreController9>();
		foreach (Guid schemeId in PPowerManager.GetSchemeIds())
		{
			CoreController9 coreController = new CoreController9();
			coreController.SetText(schemeId.ToString("D"));
			coreController.SetTextString(PPowerManager.GetSchemeFriendlyName(schemeId));
			coreController.SetFlag(schemeId == activeSchemeId);
			list.Add(coreController);
		}
		return list;
	}

	internal static void ApplyGuid(Guid id)
	{
		PPowerManager.SetActiveScheme(id);
	}
}
