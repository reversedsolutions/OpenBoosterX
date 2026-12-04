using System.Collections.Generic;
using BoosterX.Core;
using Material.Icons;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal static class SteamLauncherOptionsCatalog
{
	private static readonly IReadOnlyList<MaterialIconKindManager2> _list = new MaterialIconKindManager2[7]
	{
		new MaterialIconKindManager2("startup-ui", "SteamLauncherOptionStartupUi", "SteamLauncherCategoryStartup", MaterialIconKind.ViewCompactOutline, null, flag5: false, flag6: false, new CoreItem13[4]
		{
			new CoreItem13(string.Empty, "SteamLauncherStartupDefault"),
			new CoreItem13("-nobigpicture", "SteamLauncherStartupDesktop"),
			new CoreItem13("-bigpicture", "SteamLauncherStartupBigPicture"),
			new CoreItem13("-gamepadui", "SteamLauncherStartupGamepadUi")
		}),
		new MaterialIconKindManager2("silent", "SteamLauncherOptionSilent", "SteamLauncherCategoryStartup", MaterialIconKind.SpeedometerSlow, "-silent", flag5: true, flag6: true, null, (BoosterXOptionKind13)0, 1785799196L, 1785799196L, (BoosterXOptionKind24)2),
		new MaterialIconKindManager2("account-chooser", "SteamLauncherOptionAccountChooser", "SteamLauncherCategoryStartup", MaterialIconKind.AccountArrowRightOutline, "-userchooser"),
		new MaterialIconKindManager2("offline", "SteamLauncherOptionOffline", "SteamLauncherCategoryCompatibility", MaterialIconKind.DownloadNetworkOutline, "-offlinemode"),
		new MaterialIconKindManager2("vr-mode", "SteamLauncherOptionSkipVrInitialization", "SteamLauncherCategoryFeatures", MaterialIconKind.GamepadVariant, "-vrskip", flag5: false, flag6: false, null, (BoosterXOptionKind13)1, 1788652215L, 1788652215L, (BoosterXOptionKind24)2),
		new MaterialIconKindManager2("skip-streaming-drivers", "SteamLauncherOptionSkipStreamingDrivers", "SteamLauncherCategoryFeatures", MaterialIconKind.CastConnected, "-skipstreamingdrivers", flag5: false, flag6: false, null, (BoosterXOptionKind13)1, 1788652215L, 1788652215L, (BoosterXOptionKind24)2),
		new MaterialIconKindManager2("no-controller", "SteamLauncherOptionNoController", "SteamLauncherCategoryCompatibility", MaterialIconKind.ControllerOff, "-nojoy", flag5: false, flag6: false, null, (BoosterXOptionKind13)1, 1788652215L, 1788652215L, (BoosterXOptionKind24)3)
	};

	internal static IReadOnlyList<MaterialIconKindManager2> GetMaterialIconKindManager2()
	{
		return _list;
	}
}
