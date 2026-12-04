using System.Collections.Generic;
using BoosterX.Core;
using Material.Icons;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal static class SteamLibrarySettingsCatalog
{
	private static readonly IReadOnlyList<MaterialIconKindManager> _materialIconKindManager = new MaterialIconKindManager[19]
	{
		new MaterialIconKindManager("library-low-performance", "SteamSettingLibraryLowPerformance", "SteamCategoryLibrary", MaterialIconKind.SpeedometerSlow, new string[2] { "UserLocalConfigStore", "LibraryLowPerfMode" }, flag5: false, true, true, LocalMode.Local, null, null, false),
		new MaterialIconKindManager("library-low-bandwidth", "SteamSettingLibraryLowBandwidth", "SteamCategoryLibrary", MaterialIconKind.DownloadNetworkOutline, new string[2] { "UserLocalConfigStore", "LibraryLowBandwidthMode" }, flag5: false, true, true, LocalMode.Local, null, null, false),
		new MaterialIconKindManager("community-content", "SteamSettingCommunityContent", "SteamCategoryLibrary", MaterialIconKind.AccountGroupOutline, new string[2] { "UserLocalConfigStore", "LibraryDisableCommunityContent" }, flag5: true, false, false, LocalMode.Local, null, null, true),
		new MaterialIconKindManager("small-mode", "SteamSettingSmallMode", "SteamCategoryLibrary", MaterialIconKind.ViewCompactOutline, new string[5] { "UserLocalConfigStore", "Software", "Valve", "steam", "SmallMode" }, flag5: false, null, true, LocalMode.Local, null, null, false),
		new MaterialIconKindManager("steam-overlay", "SteamSettingOverlay", "SteamCategoryGaming", MaterialIconKind.LayersOutline, new string[3] { "UserLocalConfigStore", "system", "EnableGameOverlay" }, flag5: false, null, false, LocalMode.Local, null, null, true),
		new MaterialIconKindManager("game-recording", "SteamSettingGameRecording", "SteamCategoryGaming", MaterialIconKind.CogPlay, new string[6] { "InstallConfigStore", "Software", "Valve", "steam", "GameRecording", "BackgroundRecordMode" }, flag5: false, null, null, LocalMode.Global, null, new CoreItem2[3]
		{
			new CoreItem2("0", "SteamGameRecordingOff"),
			new CoreItem2("2", "SteamGameRecordingManual"),
			new CoreItem2("1", "SteamGameRecordingBackground")
		}, null, "0", "0", "0", (BoosterXOptionKind31)1),
		new MaterialIconKindManager("downloads-during-gameplay", "SteamSettingDownloadsDuringGameplay", "SteamCategoryGaming", MaterialIconKind.DownloadNetworkOutline, new string[5] { "InstallConfigStore", "Software", "Valve", "steam", "AllowDownloadsDuringGameplay" }, flag5: false, false, false, LocalMode.Global, null, null, false, null, null, null, (BoosterXOptionKind31)1),
		new MaterialIconKindManager("friends-auto-sign-in", "SteamSettingFriendsAutoSignIn", "SteamCategoryAccount", MaterialIconKind.AccountArrowRightOutline, new string[3] { "UserLocalConfigStore", "friends", "SignIntoFriends" }, flag5: false, null, false, LocalMode.Local, null, null, true),
		new MaterialIconKindManager("smooth-scrolling", "SteamSettingSmoothScrolling", "SteamCategoryInterface", MaterialIconKind.Mouse, null, flag5: false, false, false, LocalMode.Local, null, null, true, null, null, null, (BoosterXOptionKind31)2, "Software\\Valve\\Steam", "SmoothScrollWebViews", (BoosterXOptionKind39)0, flag19: true),
		new MaterialIconKindManager("gpu-web-views", "SteamSettingGpuWebViews", "SteamCategoryInterface", MaterialIconKind.Monitor, null, flag5: false, null, null, LocalMode.Local, null, null, true, null, null, null, (BoosterXOptionKind31)2, "Software\\Valve\\Steam", "GPUAccelWebViewsV3", (BoosterXOptionKind39)0, flag19: true),
		new MaterialIconKindManager("hardware-video-decoding", "SteamSettingHardwareVideoDecoding", "SteamCategoryInterface", MaterialIconKind.MovieEditOutline, null, flag5: false, null, null, LocalMode.Local, null, null, true, null, null, null, (BoosterXOptionKind31)2, "Software\\Valve\\Steam", "H264HWAccel", (BoosterXOptionKind39)0, flag19: true),
		new MaterialIconKindManager("animated-avatars", "SteamSettingAnimatedAvatars", "SteamCategoryInterface", MaterialIconKind.AccountGroupOutline, new string[6] { "UserRoamingConfigStore", "Software", "Valve", "Steam", "FriendsUI", "FriendsUIJSON" }, flag5: false, false, false, LocalMode.Shared, "bAnimatedAvatars", null, true),
		new MaterialIconKindManager("friends-room-effects", "SteamSettingFriendsRoomEffects", "SteamCategoryInterface", MaterialIconKind.LayersOutline, new string[6] { "UserRoamingConfigStore", "Software", "Valve", "Steam", "FriendsUI", "FriendsUIJSON" }, flag5: true, false, false, LocalMode.Shared, "bDisableRoomEffects", null, true),
		new MaterialIconKindManager("remote-play", "SteamSettingRemotePlay", "SteamCategoryGaming", MaterialIconKind.CastConnected, new string[3] { "UserLocalConfigStore", "streaming_v2", "EnableStreaming" }, flag5: false, null, false, LocalMode.Local, null, null, true),
		new MaterialIconKindManager("run-at-startup", "SteamSettingRunAtStartup", "SteamCategoryAccount", MaterialIconKind.MicrosoftWindows, null, flag5: false, null, false, LocalMode.Local, null, null, true, null, null, null, (BoosterXOptionKind31)2, "Software\\Microsoft\\Windows\\CurrentVersion\\Run", "Steam", (BoosterXOptionKind39)1),
		new MaterialIconKindManager("ask-account-on-startup", "SteamSettingAskAccountOnStartup", "SteamCategoryAccount", MaterialIconKind.AccountArrowRightOutline, new string[4] { "InstallConfigStore", "WebStorage", "Auth", "AlwaysShowUserChooser" }, flag5: false, null, null, LocalMode.Global, null, null, false, null, null, null, (BoosterXOptionKind31)1),
		new MaterialIconKindManager("startup-destination", "SteamSettingStartupDestination", "SteamCategoryAccount", MaterialIconKind.ViewDashboardOutline, new string[5] { "UserRoamingConfigStore", "Software", "Valve", "Steam", "SteamDefaultDialog" }, flag5: false, null, null, LocalMode.Shared, null, new CoreItem2[2]
		{
			new CoreItem2("#app_store", "SteamStartupStore"),
			new CoreItem2("#app_games", "SteamStartupLibrary")
		}, null, "#app_store"),
		new MaterialIconKindManager("shader-pre-caching", "SteamSettingShaderPreCaching", "SteamCategoryAdvanced", MaterialIconKind.Chip, new string[6] { "InstallConfigStore", "Software", "Valve", "steam", "ShaderCacheManager", "DisableShaderCache" }, flag5: true, null, null, LocalMode.Global, null, null, true, null, null, null, (BoosterXOptionKind31)1),
		new MaterialIconKindManager("shader-background-processing", "SteamSettingShaderBackgroundProcessing", "SteamCategoryAdvanced", MaterialIconKind.Database, new string[6] { "InstallConfigStore", "Software", "Valve", "steam", "ShaderCacheManager", "EnableShaderBackgroundProcessing" }, flag5: false, null, null, LocalMode.Global, null, null, false, null, null, null, (BoosterXOptionKind31)1)
	};

	internal static IReadOnlyList<MaterialIconKindManager> GetMaterialIconKindManager()
	{
		return _materialIconKindManager;
	}
}
