using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class DisplayNameModelEntryHelper
{
	public static DisplayNameModelEntry GetDisplayNameModelEntry()
	{
		List<DisplayNameModel3> source = TaskManager.GetInstance().GetNameItem2().Select(DisplayNameModelHelper.ResolveDisplayNameModel3)
			.Where((DisplayNameModel3 displayNameMod3) => WindowsWebExperiencePackHelper.IsValidDisplayNameModel3(displayNameMod3, TweakingModeControllerService.GetInstance().GetTweakingMode()))
			.ToList();
		DisplayNameModelEntry displayNameModelEntry = new DisplayNameModelEntry();
		displayNameModelEntry.SetDisplayNameModel3(source.Where((DisplayNameModel3 displayNameMod4) => displayNameMod4?.Validate() ?? false).ToList());
		displayNameModelEntry.SetDisplayNameModel32(source.Where((DisplayNameModel3 displayNameMod5) => displayNameMod5?.Validate2() ?? false).ToList());
		return displayNameModelEntry;
	}
}
