using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.RemoteRepairContract;
using BoosterX.UI;
using DiskDetector;
using DiskDetector.Models;
using Microsoft.Win32;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX;

internal static class GameReadyXHelper
{
	internal static readonly Version _version = new Version(14, 37, 0, 0);

	internal static readonly Version _version2 = new Version(9, 29, 952, 3111);

	private static readonly Version _version3 = new Version(31, 0, 12029, 10015);

	private static readonly Version _version4 = new Version(31, 0, 14001, 45012);

	private static readonly Version[] _versionArray = new Version[4]
	{
		new Version(30, 0, 100, 9894),
		new Version(30, 0, 100, 9922),
		new Version(30, 0, 100, 9955),
		new Version(30, 0, 100, 9976)
	};

	private static readonly string[] _entries = new string[8] { "D3DX9_43.dll", "D3DX10_43.dll", "D3DX11_43.dll", "D3DCompiler_43.dll", "XAudio2_7.dll", "XInput1_3.dll", "XACTEngine3_7.dll", "X3DAudio1_7.dll" };

	private static readonly string[] _entries2 = new string[2] { "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall", "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall" };

	private static readonly RegistryView[] _registryViewArray = new RegistryView[2]
	{
		RegistryView.Registry64,
		RegistryView.Registry32
	};

	private static readonly string[] _entries3 = new string[2] { "Microsoft Visual C++ 2015-2022 Redistributable (x64)", "Microsoft Visual C++ 2022 X64" };

	private static readonly string[] _entries4 = new string[2] { "Microsoft Visual C++ 2015-2022 Redistributable (x86)", "Microsoft Visual C++ 2022 X86" };

	internal static ChecksModel GetChecksModel()
	{
		List<IdModel2> list = new List<IdModel2>();
		list.Add(GetIdModel22());
		list.Add(GetIdModel23());
		list.Add(GetIdModel24());
		list.Add(GetIdModel25());
		list.AddRange(GetIdModel2());
		return new ChecksModel(list);
	}

	internal static IReadOnlyList<IdModel2> GetIdModel2()
	{
		return new IdModel2[3]
		{
			ReadRegistryValue(),
			ReadRegistryValue2(),
			ReadRegistryValue3()
		}.Concat(CreateIdModel2()).ToArray();
	}

	private static IEnumerable<IdModel2> CreateIdModel2()
	{
		RepairRule[] array = RepairCatalogHelper.ResolveRepairRule("BoosterX.Resources.Data.GameReadyX.registry-checks.json");
		foreach (RepairRule repairRule in array)
		{
			RepairCatalogResult repairCatalogResult = RepairCatalogHelper.ResolveRepairCatalogResult(repairRule);
			if (repairCatalogResult != (RepairCatalogResult)2)
			{
				IdModel2 idModel = new IdModel2("remote:" + repairRule.Id, repairRule.Name, repairRule.Description, repairCatalogResult == (RepairCatalogResult)1, (repairCatalogResult == (RepairCatalogResult)1) ? ((Func<Task>)async delegate
				{
					await RepairCatalogHelper.RunSynchronizedAsync("BoosterX.Resources.Data.GameReadyX.registry-checks.json", repairRule);
				}) : null);
				idModel.SetText(RepairCatalogHelper.FormatText(repairCatalogResult));
				idModel.SetFlag(repairCatalogResult == (RepairCatalogResult)3);
				idModel.SetFlagBoolean(repairCatalogResult == (RepairCatalogResult)4);
				yield return idModel;
			}
		}
	}

	internal static List<CoreController3> GetCoreController3()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
		string text = Environment.GetFolderPath(Environment.SpecialFolder.System);
		if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
		{
			string text2 = Path.Combine(folderPath, "Sysnative");
			if (Directory.Exists(text2))
			{
				text = text2;
			}
		}
		List<CoreController3> list = new List<CoreController3>();
		if (Environment.Is64BitOperatingSystem)
		{
			list.Add(new CoreController3("x64", "VisualCppArchX64", text, _entries, "https://download.microsoft.com/download/8/4/a/84a35bf1-dafe-4ae8-82af-ad2ae20b6b14/directx_Jun2010_redist.exe"));
			string text3 = Path.Combine(folderPath, "SysWOW64");
			if (Directory.Exists(text3))
			{
				list.Add(new CoreController3("x86", "VisualCppArchX86", text3, _entries, "https://download.microsoft.com/download/8/4/a/84a35bf1-dafe-4ae8-82af-ad2ae20b6b14/directx_Jun2010_redist.exe"));
			}
		}
		else
		{
			list.Add(new CoreController3("x86", "VisualCppArchX86", text, _entries, "https://download.microsoft.com/download/8/4/a/84a35bf1-dafe-4ae8-82af-ad2ae20b6b14/directx_Jun2010_redist.exe"));
		}
		return list;
	}

	internal static Dictionary<string, Version> GetDictionary()
	{
		Dictionary<string, Version> dictionary = new Dictionary<string, Version>(StringComparer.OrdinalIgnoreCase);
		foreach (CoreController3 item in GetCoreController3())
		{
			Version version = ResolveVersion(item);
			if (version != null)
			{
				dictionary[item.GetText()] = version;
			}
		}
		return dictionary;
	}

	internal static List<CoreItem29> CreateCoreItem29()
	{
		return new List<CoreItem29>
		{
			new CoreItem29("x64", "VisualCppArchX64", "https://aka.ms/vs/17/release/vc_redist.x64.exe"),
			new CoreItem29("x86", "VisualCppArchX86", "https://aka.ms/vs/17/release/vc_redist.x86.exe")
		};
	}

	internal static Dictionary<string, Version> GetDictionary2()
	{
		Dictionary<string, Version> dictionary = new Dictionary<string, Version>(StringComparer.OrdinalIgnoreCase);
		foreach (CoreItem29 item in CreateCoreItem29())
		{
			Version version = ReadRegistryValueString(item.GetText());
			if (version != null)
			{
				dictionary[item.GetText()] = version;
			}
		}
		return dictionary;
	}

	internal static HealthyModeEntry ResolveHealthyModeEntry(WmiQueryHelper8.DisksItem disksItem)
	{
		HealthyModeEntry healthyModeEntry = new HealthyModeEntry();
		bool flag = disksItem?.GetList() == null || disksItem.Disks == null || !disksItem.GetNullable().HasValue || !(disksItem.GetNullable2() >= 0L) || !(disksItem.GetNullable3() > 0L);
		if (disksItem == null)
		{
			healthyModeEntry.SetHealthyMode(HealthyMode.Unknown);
			healthyModeEntry.GetList().Add(new CoreItem37("PageFileDiagnosticUnavailable"));
			return healthyModeEntry;
		}
		List<WmiQueryHelper8.PathItem> list = disksItem.GetList();
		if (list != null && list.Count == 0)
		{
			healthyModeEntry.SetHealthyMode(HealthyMode.Problem);
			healthyModeEntry.GetList().Add(new CoreItem37("PageFileDiagnosticMissing"));
		}
		else
		{
			List<WmiQueryHelper8.PathItem> list2 = disksItem.GetList();
			if (list2 != null && list2.Any((WmiQueryHelper8.PathItem pathItem9) => pathItem9.GetFlag()))
			{
				healthyModeEntry.SetHealthyMode(HealthyMode.Problem);
				healthyModeEntry.GetList().Add(new CoreItem37("PageFileDiagnosticTemporary"));
			}
		}
		if (disksItem.GetNullable2() >= 0L && disksItem.GetNullable3() > 0L && (double)disksItem.GetNullable2().Value / (double)disksItem.GetNullable3().Value >= 0.9)
		{
			if (!healthyModeEntry.Validate())
			{
				healthyModeEntry.SetHealthyMode(HealthyMode.Notice);
			}
			healthyModeEntry.GetList().Add(new CoreItem37("PageFileDiagnosticPressure"));
		}
		if (disksItem.GetList() != null && disksItem.Disks != null)
		{
			foreach (string text in disksItem.GetList().Select((WmiQueryHelper8.PathItem pathItem10) => Path.GetPathRoot(pathItem10.Path)?.TrimEnd('\\')).Distinct(StringComparer.OrdinalIgnoreCase))
			{
				WmiQueryHelper8.NameItem nameItem38 = disksItem.Disks.FirstOrDefault((WmiQueryHelper8.NameItem nameItem37) => string.Equals(nameItem37.Name, text, StringComparison.OrdinalIgnoreCase));
				if (nameItem38 != null && nameItem38.GetNumber2() > 0L && nameItem38.GetNumber() >= 0L)
				{
					if ((double)nameItem38.GetNumber() < (double)nameItem38.GetNumber2() * 0.1)
					{
						healthyModeEntry.GetHashSet().Add(nameItem38.Name);
						if (!healthyModeEntry.Validate())
						{
							healthyModeEntry.SetHealthyMode(HealthyMode.Notice);
						}
					}
				}
				else
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			if (!healthyModeEntry.Validate())
			{
				healthyModeEntry.SetHealthyMode(HealthyMode.Unknown);
			}
			healthyModeEntry.GetList().Add(new CoreItem37("PageFileDiagnosticUnavailable"));
		}
		if (healthyModeEntry.GetList().Count == 0)
		{
			healthyModeEntry.GetList().Add(new CoreItem37("PageFileDiagnosticNormal"));
		}
		return healthyModeEntry;
	}

	internal static HardwareType ResolveHardwareType(string value)
	{
		try
		{
			return Detector.DetectDrive(value).HardwareType;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[GameReadyX] Failed to detect disk type for '" + value + "'", exception);
			return HardwareType.Unknown;
		}
	}

	internal static bool IsValidMonitorModel(PManagerX.MonitorModel monitorModel)
	{
		if (monitorModel != null)
		{
			if (monitorModel.Width >= monitorModel.MaxWidth && monitorModel.Height >= monitorModel.MaxHeight)
			{
				return monitorModel.CurrentRefreshRate < monitorModel.MaxRefreshRate;
			}
			return true;
		}
		return false;
	}

	internal static bool Validate(object value)
	{
		if (int.TryParse(value?.ToString(), out var result))
		{
			return result == 4;
		}
		return false;
	}

	internal static bool Validate2(object value)
	{
		if (int.TryParse(value?.ToString(), out var result))
		{
			return result == 1;
		}
		return false;
	}

	internal static RecommendationModel ResolveRecommendationModel(object value, IEnumerable<NameModel17> items, uint count2)
	{
		NameModel17[] array = (items ?? Enumerable.Empty<NameModel17>()).Where((NameModel17 nameModel1711) => nameModel1711 != null).ToArray();
		RecommendationKind recommendationKind = ((value != null) ? (Validate3(value) ? ((RecommendationKind)1) : ((RecommendationKind)2)) : ((RecommendationKind)0));
		List<GameReadyXOption> list = ResolveGameReadyXOption(array, count2);
		bool flag = list.Contains((GameReadyXOption)2);
		Version version;
		bool flag2 = count2 != 0 && array.Length != 0 && array.All((NameModel17 nameModel1712) => ValidateString(nameModel1712.GetText()) && TryGetValueString(nameModel1712.GetText2(), out version));
		return new RecommendationModel(disableMode: (recommendationKind == (RecommendationKind)2) ? DisableMode.Unavailable : (flag ? ((recommendationKind != (RecommendationKind)1) ? DisableMode.Disable : DisableMode.None) : ((list.Count > 0) ? DisableMode.Unavailable : (flag2 ? ((recommendationKind == (RecommendationKind)1) ? DisableMode.RestoreWindowsDefault : DisableMode.None) : DisableMode.Unavailable))), recommendationKind: recommendationKind, text: value?.ToString(), items: array, count3: count2, items2: list);
	}

	private static IdModel2 GetIdModel22()
	{
		Dictionary<string, Version> cache = GetDictionary2();
		Version value;
		bool flag = CreateCoreItem29().Any((CoreItem29 coreItem296) => !cache.TryGetValue(coreItem296.GetText(), out value) || value.CompareTo(_version) < 0);
		return new IdModel2("visual-cpp", "SuggestedFixesGameReadyXVisualCppTitle", "SuggestedFixesGameReadyXVisualCppDescription", flag, null, flag5: true);
	}

	private static IdModel2 GetIdModel23()
	{
		List<CoreController3> coreController32 = GetCoreController3();
		Dictionary<string, Version> cache = GetDictionary();
		Version value;
		bool flag = coreController32.Any((CoreController3 coreController31) => !cache.TryGetValue(coreController31.GetText(), out value) || value.CompareTo(_version2) < 0);
		return new IdModel2("directx", "SuggestedFixesGameReadyXDirectXTitle", "SuggestedFixesGameReadyXDirectXDescription", flag, null, flag5: true);
	}

	private static IdModel2 GetIdModel24()
	{
		return ResolveIdModel2(ResolveHealthyModeEntry(WmiQueryHelper8.QueryWmi()));
	}

	internal static IdModel2 ResolveIdModel2(HealthyModeEntry healthyModeEntry)
	{
		return new IdModel2("pagefile", "SuggestedFixesGameReadyXPageFileTitle", healthyModeEntry.GetList()[0].GetText(), healthyModeEntry.Validate(), null, healthyModeEntry.Validate(), healthyModeEntry.GetList(), null, null, "PageFileDiagnosticDetails");
	}

	private static IdModel2 GetIdModel25()
	{
		bool flag = PManagerX.GetMonitors()?.Any(IsValidMonitorModel) ?? false;
		return new IdModel2("monitor", "SuggestedFixesGameReadyXMonitorTitle", "SuggestedFixesGameReadyXMonitorDescription", flag, null, flag5: true);
	}

	private static IdModel2 ReadRegistryValue()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\bam");
		return new IdModel2("bam-disabled", "SuggestedFixesBamTitle", "SuggestedFixesBamDescription", Validate(registryKey?.GetValue("Start")), () => Task.Run(delegate
		{
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\bam", writable: true);
			if (registryKey2 == null)
			{
				throw new InvalidOperationException("Unable to open HKLM\\SYSTEM\\CurrentControlSet\\Services\\bam for writing.");
			}
			registryKey2.SetValue("Start", 1, RegistryValueKind.DWord);
		}));
	}

	private static IdModel2 ReadRegistryValue2()
	{
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\PowerThrottling");
		return new IdModel2("power-throttling", "SuggestedFixesPowerThrottlingTitle", "SuggestedFixesPowerThrottlingDescription", Validate2(registryKey?.GetValue("PowerThrottlingOff")), () => Task.Run(delegate
		{
			using RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\Power\\PowerThrottling", writable: true);
			if (registryKey2 == null)
			{
				throw new InvalidOperationException("Unable to open HKLM\\SYSTEM\\CurrentControlSet\\Control\\Power\\PowerThrottling for writing.");
			}
			registryKey2.DeleteValue("PowerThrottlingOff", throwOnMissingValue: false);
		}));
	}

	private static IdModel2 ReadRegistryValue3()
	{
		object value;
		using (RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
		{
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\Dwm", writable: false);
			value = registryKey2?.GetValue("OverlayTestMode");
		}
		return ResolveIdModel2RecommendationModel(ResolveRecommendationModel(value, QueryWmi(), WmiQueryHelper7.ReadRegistryValue()));
	}

	internal static IdModel2 ResolveIdModel2RecommendationModel(RecommendationModel recommendationModel)
	{
		IReadOnlyList<CoreItem37> readOnlyList = ResolveCoreItem37(recommendationModel);
		bool flag = recommendationModel.Recommendation != DisableMode.None;
		Func<Task> selector = null;
		string text = null;
		CoreItem37 coreItem = null;
		string text2 = null;
		if (recommendationModel.Recommendation == DisableMode.Disable)
		{
			selector = () => UpdateAsync(enabled: true);
			text = "SuggestedFixesMpoDisableTitle";
			coreItem = new CoreItem37("SuggestedFixesMpoDisableDescription");
			text2 = "SuggestedFixesMpoDisableAction";
		}
		else if (recommendationModel.Recommendation == DisableMode.RestoreWindowsDefault)
		{
			selector = () => UpdateAsync(enabled: false);
			text = "SuggestedFixesMpoRestoreTitle";
			coreItem = new CoreItem37("SuggestedFixesMpoRestoreDescription");
			text2 = "SuggestedFixesMpoRestoreAction";
		}
		return new IdModel2("mpo", "GameReadyXMpoTitle", readOnlyList[0].GetText(), flag, selector, flag5: false, readOnlyList, text, coreItem, text2);
	}

	private static IReadOnlyList<CoreItem37> ResolveCoreItem37(RecommendationModel recommendationModel)
	{
		List<CoreItem37> list = new List<CoreItem37>();
		switch (recommendationModel.GetRecommendationKind())
		{
		default:
			list.Add(new CoreItem37("GameReadyXMpoStateCustomFormat", recommendationModel.GetText() ?? "?"));
			break;
		case (RecommendationKind)1:
			list.Add(new CoreItem37("GameReadyXMpoStateDisabled"));
			break;
		case (RecommendationKind)0:
			list.Add(new CoreItem37("GameReadyXMpoStateDefault"));
			break;
		}
		list.Add(new CoreItem37("GameReadyXMpoGpuFormat", (recommendationModel.GetReadOnlyList().Count == 0) ? "N/A" : string.Join("; ", recommendationModel.GetReadOnlyList().Select((NameModel17 nameModel1719) => nameModel1719.Name))));
		list.Add(new CoreItem37("GameReadyXMpoDriverFormat", (recommendationModel.GetReadOnlyList().Count == 0) ? "N/A" : string.Join("; ", recommendationModel.GetReadOnlyList().Select((NameModel17 nameModel1720) => nameModel1720.Name + ": " + nameModel1720.GetText2()))));
		list.Add(new CoreItem37("GameReadyXMpoWindowsBuildFormat", (recommendationModel.GetUInt32() == 0) ? "N/A" : recommendationModel.GetUInt32().ToString()));
		if (recommendationModel.GetReadOnlyList2().Count == 0)
		{
			list.Add(new CoreItem37("GameReadyXMpoIssuesNone"));
		}
		else
		{
			foreach (GameReadyXOption item in recommendationModel.GetReadOnlyList2())
			{
				list.Add(new CoreItem37(FormatTextGameReadyXOption(item)));
			}
		}
		list.Add(new CoreItem37(FormatTextDisableMode(recommendationModel.Recommendation)));
		list.Add(new CoreItem37(FormatText2(recommendationModel.Recommendation)));
		list.Add(new CoreItem37(FormatTextRecommendationModel(recommendationModel)));
		return list;
	}

	private static IReadOnlyList<NameModel17> QueryWmi()
	{
		List<NameModel17> list = new List<NameModel17>();
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Name, AdapterCompatibility, PNPDeviceID, DriverVersion FROM Win32_VideoController");
			try
			{
				foreach (ManagementObject item in managementObjectSearcher.Get())
				{
					string text = item["Name"]?.ToString()?.Trim();
					if (!string.IsNullOrWhiteSpace(text))
					{
						list.Add(new NameModel17(text, FormatText(item["AdapterCompatibility"]?.ToString(), item["PNPDeviceID"]?.ToString(), text), item["DriverVersion"]?.ToString()?.Trim()));
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[GameReadyX] Failed to read GPU information for MPO diagnostics", exception);
		}
		return list;
	}

	private static List<GameReadyXOption> ResolveGameReadyXOption(IEnumerable<NameModel17> items, uint count)
	{
		List<GameReadyXOption> list = new List<GameReadyXOption>();
		foreach (NameModel17 item in items)
		{
			if (TryGetValueString(item.GetText2(), out var version))
			{
				Version version2;
				if (item.GetText() == "Intel" && count >= 22000 && _versionArray.Contains(version) && !list.Contains((GameReadyXOption)0))
				{
					list.Add((GameReadyXOption)0);
				}
				else if (item.GetText() == "AMD" && version.CompareTo(_version3) >= 0 && version.CompareTo(_version4) < 0 && !list.Contains((GameReadyXOption)1))
				{
					list.Add((GameReadyXOption)1);
				}
				else if (item.GetText() == "NVIDIA" && count >= 22000 && TryGetValue(version, out version2) && version2 == new Version(461, 9) && !list.Contains((GameReadyXOption)2))
				{
					list.Add((GameReadyXOption)2);
				}
			}
		}
		return list;
	}

	private static Task UpdateAsync(bool enabled)
	{
		return Task.Run(delegate
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\Dwm", writable: true);
			if (registryKey2 == null)
			{
				throw new InvalidOperationException("Unable to open HKLM\\SOFTWARE\\Microsoft\\Windows\\Dwm for writing.");
			}
			if (enabled)
			{
				registryKey2.SetValue("OverlayTestMode", 5, RegistryValueKind.DWord);
			}
			else
			{
				registryKey2.DeleteValue("OverlayTestMode", throwOnMissingValue: false);
			}
		});
	}

	private static bool Validate3(object value)
	{
		if (value is int num)
		{
			return num == 5;
		}
		return false;
	}

	private static bool ValidateString(string value)
	{
		if (!(value == "Intel") && !(value == "AMD"))
		{
			return value == "NVIDIA";
		}
		return true;
	}

	private static string FormatText(string value, string text, string text2)
	{
		string text3 = value + " " + text + " " + text2;
		if (text3.IndexOf("VEN_10DE", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("NVIDIA", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (text3.IndexOf("VEN_1002", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("AMD", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("ATI", StringComparison.OrdinalIgnoreCase) < 0)
			{
				if (text3.IndexOf("VEN_8086", StringComparison.OrdinalIgnoreCase) < 0 && text3.IndexOf("Intel", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return string.Empty;
				}
				return "Intel";
			}
			return "AMD";
		}
		return "NVIDIA";
	}

	private static bool TryGetValue(Version version, out Version version2)
	{
		version2 = null;
		if (!(version == null) && version.Build >= 0 && version.Revision >= 0)
		{
			string text = version.Build.ToString();
			string text2 = version.Revision.ToString("D4");
			if (text.Length != 0 && text2.Length == 4)
			{
				string text3 = text[text.Length - 1] + text2;
				if (int.TryParse(text3.Substring(0, 3), out var result) && int.TryParse(text3.Substring(3, 2), out var result2))
				{
					return (version2 = new Version(result, result2)) != null;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static string FormatTextGameReadyXOption(GameReadyXOption gameReadyXOption)
	{
		return gameReadyXOption switch
		{
			(GameReadyXOption)0 => "GameReadyXMpoIssueIntelLegacy",
			(GameReadyXOption)1 => "GameReadyXMpoIssueAmd22112",
			(GameReadyXOption)2 => "GameReadyXMpoIssueNvidia46109",
			_ => "GameReadyXMpoIssuesNone",
		};
	}

	private static string FormatTextDisableMode(DisableMode disableMode)
	{
		return disableMode switch
		{
			DisableMode.Disable => "GameReadyXMpoAssessmentDisable",
			DisableMode.RestoreWindowsDefault => "GameReadyXMpoAssessmentRestore",
			DisableMode.Unavailable => "GameReadyXMpoAssessmentUnavailable",
			_ => "GameReadyXMpoAssessmentNoChange",
		};
	}

	private static string FormatText2(DisableMode disableMode)
	{
		return disableMode switch
		{
			DisableMode.Unavailable => "GameReadyXMpoRecommendedUnavailable",
			DisableMode.Disable => "GameReadyXMpoRecommendedDisabled",
			_ => "GameReadyXMpoRecommendedDefault",
		};
	}

	private static string FormatTextRecommendationModel(RecommendationModel recommendationModel)
	{
		if (recommendationModel.GetRecommendationKind() == (RecommendationKind)2)
		{
			return "GameReadyXMpoReasonCustom";
		}
		if (recommendationModel.Recommendation == DisableMode.Unavailable)
		{
			return "GameReadyXMpoReasonMissingData";
		}
		if (recommendationModel.GetReadOnlyList2().Contains((GameReadyXOption)2))
		{
			return "GameReadyXMpoReasonKnownWorkaround";
		}
		if (recommendationModel.GetReadOnlyList2().Count > 0)
		{
			return "GameReadyXMpoReasonDriverUpdate";
		}
		if (recommendationModel.Recommendation == DisableMode.RestoreWindowsDefault)
		{
			return "GameReadyXMpoReasonRestoreDefault";
		}
		return "GameReadyXMpoReasonNoChange";
	}

	private static Version ResolveVersion(CoreController3 coreController3)
	{
		if (!string.IsNullOrWhiteSpace(coreController3.GetText3()) && Directory.Exists(coreController3.GetText3()))
		{
			string[] @string = coreController3.GetString();
			int num = 0;
			while (true)
			{
				if (num < @string.Length)
				{
					string path = @string[num];
					if (!File.Exists(Path.Combine(coreController3.GetText3(), path)))
					{
						break;
					}
					num++;
					continue;
				}
				string text = Path.Combine(coreController3.GetText3(), "D3DCompiler_43.dll");
				if (!File.Exists(text))
				{
					return null;
				}
				if (!TryGetValueString(FileVersionInfo.GetVersionInfo(text).FileVersion, out var version))
				{
					return null;
				}
				return version;
			}
			return null;
		}
		return null;
	}

	private static bool TryGetValueString(string value, out Version version)
	{
		version = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return Version.TryParse(new string(value.TakeWhile((char ch21) => char.IsDigit(ch21) || ch21 == '.').ToArray()), out version);
	}

	private static Version ReadRegistryValueString(string value)
	{
		string[] source = (value.Equals("x64", StringComparison.OrdinalIgnoreCase) ? _entries3 : _entries4);
		List<Version> list = new List<Version>();
		RegistryView[] registryViewArray = _registryViewArray;
		foreach (RegistryView view in registryViewArray)
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
			string[] entries = _entries2;
			foreach (string name in entries)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
				if (registryKey2 == null)
				{
					continue;
				}
				string[] subKeyNames = registryKey2.GetSubKeyNames();
				foreach (string name2 in subKeyNames)
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(name2);
					if (registryKey3 == null)
					{
						continue;
					}
					string text = registryKey3.GetValue("DisplayName") as string;
					if (!string.IsNullOrWhiteSpace(text) && source.Any((string value35) => text.Contains(value35)))
					{
						string text2 = registryKey3.GetValue("DisplayVersion") as string;
						if (!string.IsNullOrWhiteSpace(text2) && Version.TryParse(text2.Split(' ')[0], out var result))
						{
							list.Add(result);
						}
					}
				}
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list.Max();
	}
}
