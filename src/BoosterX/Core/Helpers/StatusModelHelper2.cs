using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class StatusModelHelper2
{
	internal static BoosterXOptionKind28 ResolveBoosterXOptionKind28(StatusModel2 statusModel2)
	{
		return statusModel2?.Status switch
		{
			BoosterX.UI.BlockedMode.Blocked => (BoosterXOptionKind28)0, 
			BoosterX.UI.BlockedMode.Accepted => (BoosterXOptionKind28)3, 
			BoosterX.UI.BlockedMode.Failed => (BoosterXOptionKind28)1, 
			BoosterX.UI.BlockedMode.NotAttempted => (BoosterXOptionKind28)0, 
			_ => (BoosterXOptionKind28)1, 
		};
	}

	internal static IReadOnlyList<CoreController10> ResolveCoreController10(IReadOnlyList<StatusModel2> items)
	{
		return (items ?? Array.Empty<StatusModel2>()).Select(delegate(StatusModel2 statusModel23)
		{
			CoreController10 coreController = new CoreController10();
			coreController.SetText(FormatText(statusModel23.GetControlModel()));
			coreController.SetBoosterXOptionKind28(ResolveBoosterXOptionKind28(statusModel23));
			return coreController;
		}).ToArray();
	}

	internal static string FormatText(ControlModel controlModel)
	{
		if (controlModel != null && controlModel.Control == (MarginKind)0)
		{
			return "all";
		}
		return $"{controlModel?.CcdIndex}:{controlModel?.CoreWithinCcd}";
	}
}
