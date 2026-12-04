using BoosterX.Modules.Tweaking;

namespace BoosterX.Core;

internal static class DisplayNameModelHelper
{
	public static DisplayNameModel3 ResolveDisplayNameModel3(PowerShellUtilsHelper.NameItem nameItem)
	{
		if (nameItem == null)
		{
			return null;
		}
		DisplayNameModel3 displayNameModel = new DisplayNameModel3();
		displayNameModel.Name = nameItem.Name;
		displayNameModel.DisplayName = nameItem.DisplayName;
		displayNameModel.InstallLocation = nameItem.InstallLocation;
		displayNameModel.SetText(nameItem.GetText3());
		displayNameModel.SetFlag(nameItem.GetFlag());
		displayNameModel.SetFlagBoolean(nameItem.GetFlag5());
		return displayNameModel;
	}

	public static DebloatService ResolveDebloatService(DisplayNameModel3 displayNameModel3)
	{
		if (displayNameModel3 == null)
		{
			return null;
		}
		return new DebloatService
		{
			AppxFriendlyName = (string.IsNullOrWhiteSpace(displayNameModel3.DisplayName) ? displayNameModel3.Name : displayNameModel3.DisplayName),
			AppxPackageName = displayNameModel3.Name,
			AppxLocation = displayNameModel3.InstallLocation,
			AppxFullName = displayNameModel3.GetText(),
			IsNonRemovable = displayNameModel3.GetFlag2()
		};
	}
}
