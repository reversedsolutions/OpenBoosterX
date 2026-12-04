using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class HistoryCaptureWindowsHelper
{
	internal static readonly IReadOnlyList<WindowsModeEntry> _list = new WindowsModeEntry[15]
	{
		new WindowsModeEntry("HistoryCaptureWindows", "HistorySaveWindows", "MicrosoftWindows", default(WindowsMode)),
		new WindowsModeEntry("HistoryCaptureWindowsUpdates", "HistorySaveWindowsUpdates", "Update", WindowsMode.WindowsUpdates),
		new WindowsModeEntry("HistoryCaptureHardware", "HistorySaveHardware", "DesktopTowerMonitor", WindowsMode.Hardware),
		new WindowsModeEntry("HistoryCaptureDrivers", "HistorySaveDrivers", "ExpansionCard", WindowsMode.Drivers),
		new WindowsModeEntry("HistoryCaptureDeviceManagerMsi", "HistorySaveDeviceManager", "Devices", WindowsMode.DeviceManagerMsi),
		new WindowsModeEntry("HistoryCaptureMonitors", "HistorySaveMonitors", "Monitor", WindowsMode.Monitors),
		new WindowsModeEntry("HistoryCaptureInstalledPrograms", "HistorySavePrograms", "Apps", WindowsMode.InstalledPrograms),
		new WindowsModeEntry("HistoryCaptureRunningProcesses", "HistorySaveProcesses", "CogPlay", WindowsMode.RunningProcesses),
		new WindowsModeEntry("HistoryCaptureMemory", "HistorySaveMemory", "Memory", WindowsMode.Memory, WindowsMode.PageFile),
		new WindowsModeEntry("HistoryCaptureRunningServices", "HistorySaveServices", "Server", WindowsMode.RunningServices),
		new WindowsModeEntry("HistoryCaptureGames", "HistorySaveGames", "GamepadVariant", WindowsMode.Games),
		new WindowsModeEntry("HistoryCaptureAutoruns", "HistorySaveAutoruns", "PlayBoxMultipleOutline", WindowsMode.Autoruns),
		new WindowsModeEntry("HistoryCaptureMyTweaks", "HistorySaveMyTweaks", "TuneVariant", WindowsMode.MyTweaks),
		new WindowsModeEntry("HistoryCaptureBackgroundActivity", "HistorySaveBackgroundActivity", "ApplicationCogOutline", WindowsMode.BackgroundActivity),
		new WindowsModeEntry("HistoryCaptureBiosSettings", "HistorySaveBios", "Memory", WindowsMode.BiosSettings)
	};

	internal static bool IsValidWindowsMode(WindowsMode windowsMode)
	{
		WindowsModeEntry windowsModeEntry = _list.FirstOrDefault((WindowsModeEntry windowsModeEnt2) => windowsModeEnt2.GetReadOnlyList().Contains(windowsMode));
		if (windowsModeEntry != null)
		{
			return RegistryStorageService.ReadString(windowsModeEntry.GetText(), "BoosterX").ResolveBoolean().GetValueOrDefault();
		}
		return true;
	}
}
