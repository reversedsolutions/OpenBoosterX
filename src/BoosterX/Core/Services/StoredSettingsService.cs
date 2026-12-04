using System;
using Microsoft.Win32;

namespace BoosterX.Core;

internal sealed class StoredSettingsService : RegistryStorageService
{
	public double? Top
	{
		get
		{
			return RegistryStorageService.ReadValue("Top", 0.0, "BoosterX");
		}
		set
		{
			RegistryStorageService.WriteValue("Top", value, "BoosterX");
		}
	}

	public double? Left
	{
		get
		{
			return RegistryStorageService.ReadValue("Left", 0.0, "BoosterX");
		}
		set
		{
			RegistryStorageService.WriteValue("Left", value, "BoosterX");
		}
	}

	public double? Height
	{
		get
		{
			return RegistryStorageService.ReadValue("Height", 0.0, "BoosterX");
		}
		set
		{
			RegistryStorageService.WriteValue("Height", value, "BoosterX");
		}
	}

	public double? Width
	{
		get
		{
			return RegistryStorageService.ReadValue("Width", 0.0, "BoosterX");
		}
		set
		{
			RegistryStorageService.WriteValue("Width", value, "BoosterX");
		}
	}

	public string Key
	{
		get
		{
			return RegistryStorageService.ReadString("Key", "BoosterX");
		}
		set
		{
			RegistryStorageService.WriteString("Key", value.ToString(), "BoosterX");
		}
	}

	public string Guid
	{
		get
		{
			return RegistryStorageService.ReadString("Guid", "BoosterX");
		}
		set
		{
			RegistryStorageService.WriteString("Guid", value.ToString(), "BoosterX");
		}
	}

	public string GetPinCode()
	{
		return RegistryStorageService.ReadValue<string>("PinCode", null, "BoosterX");
	}

	public void SetPinCode(string value)
	{
		RegistryStorageService.WriteValue("PinCode", value, "BoosterX");
	}

	public string GetGMXInstallLocation()
	{
		return RegistryStorageService.ReadString("GMXInstallLocation", "BoosterX");
	}

	public void SetGMXInstallLocation(string value)
	{
		RegistryStorageService.WriteString("GMXInstallLocation", value.ToString(), "BoosterX");
	}

	public string GetLastOpenedApp()
	{
		return RegistryStorageService.ReadString("LastOpenedApp", "BoosterX");
	}

	public void SetLastOpenedApp(string value)
	{
		RegistryStorageService.WriteString("LastOpenedApp", value.ToString(), "BoosterX");
	}

	public string GetInternetChoosenServer()
	{
		return RegistryStorageService.ReadString("InternetChoosenServer", "BoosterX");
	}

	public void SetInternetChoosenServer(string value)
	{
		RegistryStorageService.WriteString("InternetChoosenServer", value.ToString(), "BoosterX");
	}

	public string GetLastLaunchLocation()
	{
		return RegistryStorageService.ReadString("LastLaunchLocation", "BoosterX") ?? ReadRegistryValue(RegistryHive.LocalMachine, "LastLaunchLocation", "BoosterX");
	}

	public void SetLastLaunchLocation(string value)
	{
		string text = value?.ToString();
		RegistryStorageService.WriteString("LastLaunchLocation", text, "BoosterX");
		WriteRegistryValue("LastLaunchLocation", text, "BoosterX");
	}

	public string GetLastLaunchID()
	{
		return ReadRegistryValue(RegistryHive.LocalMachine, "LastLaunchID", "BoosterX");
	}

	public void SetLastLaunchID(string value)
	{
		string text = value?.ToString();
		WriteRegistryValue("LastLaunchID", text, "BoosterX");
	}

	public string GetRunningArgs()
	{
		return ReadRegistryValue(RegistryHive.LocalMachine, "RunningArgs", "BoosterX");
	}

	public void SetRunningArgs(string value)
	{
		string text = value?.ToString();
		WriteRegistryValue("RunningArgs", text, "BoosterX");
	}

	public int? GetILTCount()
	{
		return RegistryStorageService.ReadValue("ILTCount", 0, "BoosterX");
	}

	public void SetILTCount(int? value)
	{
		RegistryStorageService.WriteValue("ILTCount", value, "BoosterX");
	}

	public int? GetDefDisabledVer()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("DefDisabledVer", "BoosterX"));
	}

	public void SetDefDisabledVer(int? value)
	{
		RegistryStorageService.WriteString("DefDisabledVer", value.ToString(), "BoosterX");
	}

	public int? GetSSDisabledVer()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("SSDisabledVer", "BoosterX"));
	}

	public void SetSSDisabledVer(int? value)
	{
		RegistryStorageService.WriteString("SSDisabledVer", value.ToString(), "BoosterX");
	}

	public int? GetInternetChoosenTickrate()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetChoosenTickrate", "BoosterX"));
	}

	public void SetInternetChoosenTickrate(int? value)
	{
		RegistryStorageService.WriteString("InternetChoosenTickrate", value.ToString(), "BoosterX");
	}

	public int? GetInternetATickRate()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetATickRate", "BoosterX"));
	}

	public void SetInternetATickRate(int? value)
	{
		RegistryStorageService.WriteString("InternetATickRate", value.ToString(), "BoosterX");
	}

	public int? GetInternetAPacketSize()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetAPacketSize", "BoosterX"));
	}

	public void SetInternetAPacketSize(int? value)
	{
		RegistryStorageService.WriteString("InternetAPacketSize", value.ToString(), "BoosterX");
	}

	public int? GetInternetAMinPacketSize()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetAMinPacketSize", "BoosterX"));
	}

	public void SetInternetAMinPacketSize(int? value)
	{
		RegistryStorageService.WriteString("InternetAMinPacketSize", value.ToString(), "BoosterX");
	}

	public int? GetInternetAMaxPacketSize()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetAMaxPacketSize", "BoosterX"));
	}

	public void SetInternetAMaxPacketSize(int? value)
	{
		RegistryStorageService.WriteString("InternetAMaxPacketSize", value.ToString(), "BoosterX");
	}

	public int? GetInternetAChunkSize()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetAChunkSize", "BoosterX"));
	}

	public void SetInternetAChunkSize(int? value)
	{
		RegistryStorageService.WriteString("InternetAChunkSize", value.ToString(), "BoosterX");
	}

	public int? GetInternetATestTime()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetATestTime", "BoosterX"));
	}

	public void SetInternetATestTime(int? value)
	{
		RegistryStorageService.WriteString("InternetATestTime", value.ToString(), "BoosterX");
	}

	public bool? GetInternetAIsRandomPacket()
	{
		return RegistryStorageService.ReadValue<bool?>("InternetAIsRandomPacket", null, "BoosterX");
	}

	public void SetInternetAIsRandomPacket(bool? enabled)
	{
		RegistryStorageService.WriteValue("InternetAIsRandomPacket", enabled, "BoosterX");
	}

	public bool? GetInternetABufferbloat()
	{
		return RegistryStorageService.ReadString("InternetABufferbloat", "BoosterX").ResolveBoolean();
	}

	public void SetInternetABufferbloat(bool? enabled)
	{
		RegistryStorageService.WriteString("InternetABufferbloat", enabled.ToString(), "BoosterX");
	}

	public bool? GetForceEnableDrivers()
	{
		return RegistryStorageService.ReadString("ForceEnableDrivers", "BoosterX").ResolveBoolean();
	}

	public void SetForceEnableDrivers(bool? enabled)
	{
		RegistryStorageService.WriteString("ForceEnableDrivers", enabled.ToString(), "BoosterX");
	}

	public bool? GetInternetAIsAdvancedTest()
	{
		return RegistryStorageService.ReadString("InternetAIsAdvancedTest", "BoosterX").ResolveBoolean();
	}

	public void SetInternetAIsAdvancedTest(bool? enabled)
	{
		RegistryStorageService.WriteString("InternetAIsAdvancedTest", enabled.ToString(), "BoosterX");
	}

	public int? GetInternetCustomTickrate()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("InternetCustomTickrate", "BoosterX"));
	}

	public void SetInternetCustomTickrate(int? value)
	{
		RegistryStorageService.WriteString("InternetCustomTickrate", value.ToString(), "BoosterX");
	}

	public int? GetPxPos()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("PxPos", "BoosterX"));
	}

	public void SetPxPos(int? value)
	{
		RegistryStorageService.WriteString("PxPos", value.ToString(), "BoosterX");
	}

	public int? GetPyPos()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("PyPos", "BoosterX"));
	}

	public void SetPyPos(int? value)
	{
		RegistryStorageService.WriteString("PyPos", value.ToString(), "BoosterX");
	}

	public int? GetILTChoosenArea()
	{
		return Convert.ToInt32(RegistryStorageService.ReadString("ILTChoosenArea", "BoosterX"));
	}

	public void SetILTChoosenArea(int? value)
	{
		RegistryStorageService.WriteString("ILTChoosenArea", value.ToString(), "BoosterX");
	}

	public bool? GetIsMaximized()
	{
		return RegistryStorageService.ReadString("IsMaximized", "BoosterX").ResolveBoolean();
	}

	public void SetIsMaximized(bool? enabled)
	{
		RegistryStorageService.WriteString("IsMaximized", enabled.ToString(), "BoosterX");
	}

	public bool? GetIsPasswordProtected()
	{
		return RegistryStorageService.ReadString("IsPasswordProtected", "BoosterX").ResolveBoolean();
	}

	public void SetIsPasswordProtected(bool? enabled)
	{
		RegistryStorageService.WriteString("IsPasswordProtected", enabled.ToString(), "BoosterX");
	}

	public bool? GetICanReadAndBeCareful()
	{
		return RegistryStorageService.ReadString("ICanReadAndBeCareful", "BoosterX").ResolveBoolean();
	}

	public void SetICanReadAndBeCareful(bool? enabled)
	{
		RegistryStorageService.WriteString("ICanReadAndBeCareful", enabled.ToString(), "BoosterX");
	}

	public bool? GetFullTweakingMode()
	{
		return RegistryStorageService.ReadString("FullTweakingMode", "BoosterX").ResolveBoolean();
	}

	public void SetFullTweakingMode(bool? enabled)
	{
		RegistryStorageService.WriteString("FullTweakingMode", enabled.ToString(), "BoosterX");
	}

	public bool? GetAlwaysShowFullDescription()
	{
		return RegistryStorageService.ReadString("AlwaysShowFullDescription", "BoosterX").ResolveBoolean();
	}

	public void SetAlwaysShowFullDescription(bool? enabled)
	{
		RegistryStorageService.WriteString("AlwaysShowFullDescription", enabled.ToString(), "BoosterX");
	}

	public bool? GetTweakerMode()
	{
		return RegistryStorageService.ReadString("TweakerMode", "BoosterX").ResolveBoolean();
	}

	public void SetTweakerMode(bool? enabled)
	{
		RegistryStorageService.WriteString("TweakerMode", enabled.ToString(), "BoosterX");
	}

	public bool? GetAITermsAccepted()
	{
		return RegistryStorageService.ReadString("AITermsAccepted", "BoosterX").ResolveBoolean();
	}

	public void SetAITermsAccepted(bool? enabled)
	{
		RegistryStorageService.WriteString("AITermsAccepted", enabled.ToString(), "BoosterX");
	}

	public bool? GetInstantTweaksApply()
	{
		return RegistryStorageService.ReadString("InstantTweaksApply", "BoosterX").ResolveBoolean();
	}

	public void SetInstantTweaksApply(bool? enabled)
	{
		RegistryStorageService.WriteString("InstantTweaksApply", enabled.ToString(), "BoosterX");
	}

	public bool? GetDisableAV1()
	{
		return RegistryStorageService.ReadString("DisableAV1", "BoosterX").ResolveBoolean();
	}

	public void SetDisableAV1(bool? enabled)
	{
		RegistryStorageService.WriteString("DisableAV1", enabled.ToString(), "BoosterX");
	}

	public bool? GetHideManualServices()
	{
		return RegistryStorageService.ReadString("HideManualServices", "BoosterX").ResolveBoolean();
	}

	public void SetHideManualServices(bool? enabled)
	{
		RegistryStorageService.WriteString("HideManualServices", enabled.ToString(), "BoosterX");
	}

	public bool GetHideUnavailableAudioEndpoints()
	{
		return RegistryStorageService.ReadValue("HideUnavailableAudioEndpoints", item2: true, "BoosterX");
	}

	public void SetHideUnavailableAudioEndpoints(bool enabled)
	{
		RegistryStorageService.WriteValue("HideUnavailableAudioEndpoints", enabled, "BoosterX");
	}

	public bool? GetDisableAV2()
	{
		return RegistryStorageService.ReadString("DisableAV2", "BoosterX").ResolveBoolean();
	}

	public void SetDisableAV2(bool? enabled)
	{
		RegistryStorageService.WriteString("DisableAV2", enabled.ToString(), "BoosterX");
	}

	public bool? GetIsAIonGEN()
	{
		return RegistryStorageService.ReadString("IsAIonGEN", "BoosterX").ResolveBoolean();
	}

	public void SetIsAIonGEN(bool? enabled)
	{
		RegistryStorageService.WriteString("IsAIonGEN", enabled.ToString(), "BoosterX");
	}

	public bool? GetTweaXPRO()
	{
		return RegistryStorageService.ReadString("TweaXPRO", "BoosterX").ResolveBoolean();
	}

	public void SetTweaXPRO(bool? enabled)
	{
		RegistryStorageService.WriteString("TweaXPRO", enabled.ToString(), "BoosterX");
	}

	public double? GetTweaXModel()
	{
		return Convert.ToDouble(RegistryStorageService.ReadString("TweaXModel", "BoosterX"));
	}

	public void SetTweaXModel(double? value)
	{
		RegistryStorageService.WriteString("TweaXModel", value.ToString(), "BoosterX");
	}

	public bool? GetSlowPCMode()
	{
		return RegistryStorageService.ReadString("SlowPCMode", "BoosterX").ResolveBoolean();
	}

	public void SetSlowPCMode(bool? enabled)
	{
		RegistryStorageService.WriteString("SlowPCMode", enabled.ToString(), "BoosterX");
	}

	public string GetTweaXModelId()
	{
		return RegistryStorageService.ReadString("TweaXModelId", "BoosterX");
	}

	public void SetTweaXModelId(string value)
	{
		RegistryStorageService.WriteString("TweaXModelId", value ?? string.Empty, "BoosterX");
	}

	public string GetTweaXReasoningEffort()
	{
		return RegistryStorageService.ReadString("TweaXReasoningEffort", "BoosterX");
	}

	public void SetTweaXReasoningEffort(string value)
	{
		RegistryStorageService.WriteString("TweaXReasoningEffort", value ?? string.Empty, "BoosterX");
	}

	public bool? GetShowOptimizationProfiles()
	{
		return RegistryStorageService.ReadString("ShowOptimizationProfiles", "BoosterX").ResolveBoolean();
	}

	public void SetShowOptimizationProfiles(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowOptimizationProfiles", enabled.ToString(), "BoosterX");
	}

	public bool? GetOptimizationProfilesExpanded()
	{
		return RegistryStorageService.ReadString("OptimizationProfilesExpanded", "BoosterX").ResolveBoolean();
	}

	public void SetOptimizationProfilesExpanded(bool? enabled)
	{
		RegistryStorageService.WriteString("OptimizationProfilesExpanded", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureWindows()
	{
		return RegistryStorageService.ReadString("HistoryCaptureWindows", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureWindows(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureWindows", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureWindowsUpdates()
	{
		return RegistryStorageService.ReadString("HistoryCaptureWindowsUpdates", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureWindowsUpdates(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureWindowsUpdates", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureHardware()
	{
		return RegistryStorageService.ReadString("HistoryCaptureHardware", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureHardware(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureHardware", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureDrivers()
	{
		return RegistryStorageService.ReadString("HistoryCaptureDrivers", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureDrivers(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureDrivers", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureDeviceManagerMsi()
	{
		return RegistryStorageService.ReadString("HistoryCaptureDeviceManagerMsi", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureDeviceManagerMsi(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureDeviceManagerMsi", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureMonitors()
	{
		return RegistryStorageService.ReadString("HistoryCaptureMonitors", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureMonitors(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureMonitors", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureInstalledPrograms()
	{
		return RegistryStorageService.ReadString("HistoryCaptureInstalledPrograms", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureInstalledPrograms(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureInstalledPrograms", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureRunningProcesses()
	{
		return RegistryStorageService.ReadString("HistoryCaptureRunningProcesses", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureRunningProcesses(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureRunningProcesses", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureMemory()
	{
		return RegistryStorageService.ReadString("HistoryCaptureMemory", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureMemory(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureMemory", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureRunningServices()
	{
		return RegistryStorageService.ReadString("HistoryCaptureRunningServices", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureRunningServices(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureRunningServices", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureGames()
	{
		return RegistryStorageService.ReadString("HistoryCaptureGames", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureGames(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureGames", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureAutoruns()
	{
		return RegistryStorageService.ReadString("HistoryCaptureAutoruns", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureAutoruns(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureAutoruns", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureMyTweaks()
	{
		return RegistryStorageService.ReadString("HistoryCaptureMyTweaks", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureMyTweaks(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureMyTweaks", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureBackgroundActivity()
	{
		return RegistryStorageService.ReadString("HistoryCaptureBackgroundActivity", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureBackgroundActivity(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureBackgroundActivity", enabled.ToString(), "BoosterX");
	}

	public bool? GetHistoryCaptureBiosSettings()
	{
		return RegistryStorageService.ReadString("HistoryCaptureBiosSettings", "BoosterX").ResolveBoolean();
	}

	public void SetHistoryCaptureBiosSettings(bool? enabled)
	{
		RegistryStorageService.WriteString("HistoryCaptureBiosSettings", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowAffinityPage()
	{
		return RegistryStorageService.ReadString("ShowAffinityPage", "BoosterX").ResolveBoolean();
	}

	public void SetShowAffinityPage(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowAffinityPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowMetrics()
	{
		return RegistryStorageService.ReadString("ShowMetrics", "BoosterX").ResolveBoolean();
	}

	public void SetShowMetrics(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowMetrics", enabled.ToString(), "BoosterX");
	}

	public bool? GetAutoUpdate()
	{
		return RegistryStorageService.ReadString("AutoUpdate", "BoosterX").ResolveBoolean();
	}

	public void SetAutoUpdate(bool? enabled)
	{
		RegistryStorageService.WriteString("AutoUpdate", enabled.ToString(), "BoosterX");
	}

	public bool? GetDoNotShowPcBenchmarkFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowPcBenchmarkFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowPcBenchmarkFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowPcBenchmarkFirstPage", enabled.ToString(), "BoosterX");
	}

	public string GetPcBenchmarkCustomOnly()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomOnly", "all", "BoosterX");
	}

	public void SetPcBenchmarkCustomOnly(string value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomOnly", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomTransition()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomTransition", 500, "BoosterX");
	}

	public void SetPcBenchmarkCustomTransition(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomTransition", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomWarmup()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomWarmup", 15000, "BoosterX");
	}

	public void SetPcBenchmarkCustomWarmup(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomWarmup", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomCpu()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomCpu", 20000, "BoosterX");
	}

	public void SetPcBenchmarkCustomCpu(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomCpu", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomGpu()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomGpu", 30000, "BoosterX");
	}

	public void SetPcBenchmarkCustomGpu(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomGpu", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomCombined()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomCombined", 30000, "BoosterX");
	}

	public void SetPcBenchmarkCustomCombined(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomCombined", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomCalibration()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomCalibration", 10000, "BoosterX");
	}

	public void SetPcBenchmarkCustomCalibration(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomCalibration", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomLatencyWarmup()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomLatencyWarmup", 2000, "BoosterX");
	}

	public void SetPcBenchmarkCustomLatencyWarmup(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomLatencyWarmup", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomLatencyBaseline()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomLatencyBaseline", 5000, "BoosterX");
	}

	public void SetPcBenchmarkCustomLatencyBaseline(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomLatencyBaseline", value, "BoosterX");
	}

	public int GetPcBenchmarkCustomLatencyLoaded()
	{
		return RegistryStorageService.ReadValue("PcBenchmarkCustomLatencyLoaded", 20000, "BoosterX");
	}

	public void SetPcBenchmarkCustomLatencyLoaded(int value)
	{
		RegistryStorageService.WriteValue("PcBenchmarkCustomLatencyLoaded", value, "BoosterX");
	}

	public string GetPreOptimizationBenchmarkState()
	{
		return RegistryStorageService.ReadString("PreOptimizationBenchmarkState", "BoosterX");
	}

	public void SetPreOptimizationBenchmarkState(string value)
	{
		RegistryStorageService.WriteString("PreOptimizationBenchmarkState", value, "BoosterX");
	}

	public string GetPreOptimizationBenchmarkRunId()
	{
		return RegistryStorageService.ReadString("PreOptimizationBenchmarkRunId", "BoosterX");
	}

	public void SetPreOptimizationBenchmarkRunId(string value)
	{
		RegistryStorageService.WriteString("PreOptimizationBenchmarkRunId", value, "BoosterX");
	}

	public string GetWelcomeTodoComparisonOfferUtc()
	{
		return RegistryStorageService.ReadString("WelcomeTodoComparisonOfferUtc", "BoosterX");
	}

	public void SetWelcomeTodoComparisonOfferUtc(string value)
	{
		RegistryStorageService.WriteString("WelcomeTodoComparisonOfferUtc", value, "BoosterX");
	}

	public string GetWelcomeTodoComparisonBaselineRunId()
	{
		return RegistryStorageService.ReadString("WelcomeTodoComparisonBaselineRunId", "BoosterX");
	}

	public void SetWelcomeTodoComparisonBaselineRunId(string value)
	{
		RegistryStorageService.WriteString("WelcomeTodoComparisonBaselineRunId", value, "BoosterX");
	}

	public string GetWelcomeTodoComparisonAfterRunId()
	{
		return RegistryStorageService.ReadString("WelcomeTodoComparisonAfterRunId", "BoosterX");
	}

	public void SetWelcomeTodoComparisonAfterRunId(string value)
	{
		RegistryStorageService.WriteString("WelcomeTodoComparisonAfterRunId", value, "BoosterX");
	}

	public bool? GetDoNotShowIFEOFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowIFEOFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowIFEOFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowIFEOFirstPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetDoNotShowInternetTFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowInternetTFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowInternetTFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowInternetTFirstPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowInternetResultsInstantly()
	{
		return RegistryStorageService.ReadString("ShowInternetResultsInstantly", "BoosterX").ResolveBoolean();
	}

	public void SetShowInternetResultsInstantly(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowInternetResultsInstantly", enabled.ToString(), "BoosterX");
	}

	public bool? GetDoNotShowAmdPboFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowAmdPboFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowAmdPboFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowAmdPboFirstPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetDoNotShowStoreXFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowStoreXFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowStoreXFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowStoreXFirstPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetDoNotShowProcessXFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowProcessXFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowProcessXFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowProcessXFirstPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetDoNotShowBackUpFirstPage()
	{
		return RegistryStorageService.ReadString("DoNotShowBackUpFirstPage", "BoosterX").ResolveBoolean();
	}

	public void SetDoNotShowBackUpFirstPage(bool? enabled)
	{
		RegistryStorageService.WriteString("DoNotShowBackUpFirstPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoStartedOptimization()
	{
		return RegistryStorageService.ReadString("WelcomeTodoStartedOptimization", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoStartedOptimization(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoStartedOptimization", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoAppliedOptimization()
	{
		return RegistryStorageService.ReadString("WelcomeTodoAppliedOptimization", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoAppliedOptimization(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoAppliedOptimization", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoVisitedBackUp()
	{
		return RegistryStorageService.ReadString("WelcomeTodoVisitedBackUp", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoVisitedBackUp(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoVisitedBackUp", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoVisitedApps()
	{
		return RegistryStorageService.ReadString("WelcomeTodoVisitedApps", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoVisitedApps(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoVisitedApps", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoFinished()
	{
		return RegistryStorageService.ReadString("WelcomeTodoFinished", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoFinished(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoFinished", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoSkipped()
	{
		return RegistryStorageService.ReadString("WelcomeTodoSkipped", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoSkipped(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoSkipped", enabled.ToString(), "BoosterX");
	}

	public bool? GetWelcomeTodoShowFirstSteps()
	{
		return RegistryStorageService.ReadString("WelcomeTodoShowFirstSteps", "BoosterX").ResolveBoolean();
	}

	public void SetWelcomeTodoShowFirstSteps(bool? enabled)
	{
		RegistryStorageService.WriteString("WelcomeTodoShowFirstSteps", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowRAMMetrics()
	{
		return RegistryStorageService.ReadString("ShowRAMMetrics", "BoosterX").ResolveBoolean();
	}

	public void SetShowRAMMetrics(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowRAMMetrics", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowDISKMetrics()
	{
		return RegistryStorageService.ReadString("ShowDISKMetrics", "BoosterX").ResolveBoolean();
	}

	public void SetShowDISKMetrics(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowDISKMetrics", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowServicesPage()
	{
		return RegistryStorageService.ReadString("ShowServicesPage", "BoosterX").ResolveBoolean();
	}

	public void SetShowServicesPage(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowServicesPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowDiscordRPC()
	{
		return RegistryStorageService.ReadString("ShowDiscordRPC", "BoosterX").ResolveBoolean();
	}

	public void SetShowDiscordRPC(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowDiscordRPC", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowServicesManagerPage()
	{
		return RegistryStorageService.ReadString("ShowServicesManagerPage", "BoosterX").ResolveBoolean();
	}

	public void SetShowServicesManagerPage(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowServicesManagerPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowIFEOPage()
	{
		return RegistryStorageService.ReadString("ShowIFEOPage", "BoosterX").ResolveBoolean();
	}

	public void SetShowIFEOPage(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowIFEOPage", enabled.ToString(), "BoosterX");
	}

	public bool? GetRestoreCreated()
	{
		return RegistryStorageService.ReadString("RestoreCreated", "BoosterX").ResolveBoolean();
	}

	public void SetRestoreCreated(bool? enabled)
	{
		RegistryStorageService.WriteString("RestoreCreated", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowErrors()
	{
		return RegistryStorageService.ReadString("ShowErrors", "BoosterX").ResolveBoolean();
	}

	public void SetShowErrors(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowErrors", enabled.ToString(), "BoosterX");
	}

	public bool? GetWriteErrors()
	{
		return RegistryStorageService.ReadString("WriteErrors", "BoosterX").ResolveBoolean();
	}

	public void SetWriteErrors(bool? enabled)
	{
		RegistryStorageService.WriteString("WriteErrors", enabled.ToString(), "BoosterX");
	}

	public bool? GetWriteLogs()
	{
		return RegistryStorageService.ReadString("WriteLogs", "BoosterX").ResolveBoolean();
	}

	public void SetWriteLogs(bool? enabled)
	{
		RegistryStorageService.WriteString("WriteLogs", enabled.ToString(), "BoosterX");
	}

	public bool? GetIsNvidiaHardMode()
	{
		return RegistryStorageService.ReadString("IsNvidiaHardMode", "BoosterX").ResolveBoolean();
	}

	public void SetIsNvidiaHardMode(bool? enabled)
	{
		RegistryStorageService.WriteString("IsNvidiaHardMode", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowExperimentalTweaks()
	{
		return RegistryStorageService.ReadString("ShowExperimentalTweaks", "BoosterX").ResolveBoolean();
	}

	public void SetShowExperimentalTweaks(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowExperimentalTweaks", enabled.ToString(), "BoosterX");
	}

	public bool? GetAdvancedUserTweaks()
	{
		return RegistryStorageService.ReadString("AdvancedUserTweaks", "BoosterX").ResolveBoolean();
	}

	public void SetAdvancedUserTweaks(bool? enabled)
	{
		RegistryStorageService.WriteString("AdvancedUserTweaks", enabled.ToString(), "BoosterX");
	}

	public bool? GetShowHiddenTweaks()
	{
		return RegistryStorageService.ReadString("ShowHiddenTweaks", "BoosterX").ResolveBoolean();
	}

	public void SetShowHiddenTweaks(bool? enabled)
	{
		RegistryStorageService.WriteString("ShowHiddenTweaks", enabled.ToString(), "BoosterX");
	}

	public bool? GetEULAAccepted()
	{
		return RegistryStorageService.ReadString("EULAAccepted", "BoosterX").ResolveBoolean();
	}

	public void SetEULAAccepted(bool? enabled)
	{
		RegistryStorageService.WriteString("EULAAccepted", enabled.ToString(), "BoosterX");
	}

	public string GetPCoresThreads()
	{
		return RegistryStorageService.ReadString("PCoresThreads", "BoosterX");
	}

	public void SetPCoresThreads(string value)
	{
		RegistryStorageService.WriteString("PCoresThreads", value.ToString(), "BoosterX");
	}

	public string GetTotalThreads()
	{
		return RegistryStorageService.ReadString("TotalThreads", "BoosterX");
	}

	public void SetTotalThreads(string value)
	{
		RegistryStorageService.WriteString("TotalThreads", value.ToString(), "BoosterX");
	}

	public string GetLanguage()
	{
		return RegistryStorageService.ReadString("Language", "BoosterX");
	}

	public void SetLanguage(string value)
	{
		RegistryStorageService.WriteString("Language", value.ToString(), "BoosterX");
	}

	public string GetLastUsersCount()
	{
		return RegistryStorageService.ReadString("LastUsersCount", "BoosterX");
	}

	public void SetLastUsersCount(string value)
	{
		RegistryStorageService.WriteString("LastUsersCount", value.ToString(), "BoosterX");
	}

	public string GetNewVersionLink()
	{
		return RegistryStorageService.ReadString("NewVersionLink", "BoosterX");
	}

	public void SetNewVersionLink(string value)
	{
		RegistryStorageService.WriteString("NewVersionLink", value.ToString(), "BoosterX");
	}

	private static string ReadRegistryValue(RegistryHive hive, string text, string text2)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\" + text2, writable: false);
			return registryKey2?.GetValue(text)?.ToString();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"[StoredSettings] Failed to read '{hive}\\{text2}\\{text}'.", exception);
			return null;
		}
	}

	private static void WriteRegistryValue(string value, string text, string text2)
	{
		try
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE", writable: true) ?? registryKey.CreateSubKey("SOFTWARE");
			object obj;
			if (registryKey2 != null)
			{
				obj = registryKey2.OpenSubKey(text2, writable: true);
				if (obj != null)
				{
					goto IL_004d;
				}
			}
			obj = registryKey2?.CreateSubKey(text2);
			goto IL_004d;
			IL_004d:
			using RegistryKey registryKey3 = (RegistryKey)obj;
			if (registryKey3 != null)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					registryKey3.DeleteValue(value, throwOnMissingValue: false);
				}
				else
				{
					registryKey3.SetValue(value, text, RegistryValueKind.String);
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString($"[StoredSettings] Failed to write '{RegistryHive.LocalMachine}\\{text2}\\{value}'.", exception);
		}
	}
}
