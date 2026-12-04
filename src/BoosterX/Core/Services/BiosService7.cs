using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class BiosService7
{
	private sealed class SubEntry
	{
		private List<string> _list = new List<string>();

		private HashSet<string> _hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public List<string> GetList()
		{
			return _list;
		}

		public void SetList(List<string> items)
		{
			_list = items;
		}

		public HashSet<string> GetHashSet()
		{
			return _hashSet;
		}

		public void SetHashSet(HashSet<string> set)
		{
			_hashSet = set;
		}
	}

	private sealed class SubEntry2
	{
		private readonly Dictionary<string, HashSet<string>> _dictionary = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, HashSet<string>> _dictionary2 = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, HashSet<string>> _dictionary3 = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

		public Dictionary<string, HashSet<string>> GetDictionary()
		{
			return _dictionary;
		}

		public Dictionary<string, HashSet<string>> GetDictionary2()
		{
			return _dictionary2;
		}

		public Dictionary<string, HashSet<string>> GetDictionary3()
		{
			return _dictionary3;
		}

		public bool Validate()
		{
			if (GetDictionary().Count <= 0 && GetDictionary2().Count <= 0)
			{
				return GetDictionary3().Count > 0;
			}
			return true;
		}
	}

	internal sealed class SubEntry3
	{
		private string _text = string.Empty;

		private int _number;

		private List<string> _list = new List<string>();

		private List<string> _list2 = new List<string>();

		private List<string> _list3 = new List<string>();

		private List<string> _list4 = new List<string>();

		private List<string> _list5 = new List<string>();

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public List<string> GetList()
		{
			return _list;
		}

		public void SetList(List<string> items)
		{
			_list = items;
		}

		public List<string> GetList2()
		{
			return _list2;
		}

		public void SetListString(List<string> items)
		{
			_list2 = items;
		}

		public List<string> GetList3()
		{
			return _list3;
		}

		public void SetList2(List<string> items)
		{
			_list3 = items;
		}

		public List<string> GetList4()
		{
			return _list4;
		}

		public void SetList3(List<string> items)
		{
			_list4 = items;
		}

		public List<string> GetList5()
		{
			return _list5;
		}

		public void SetList4(List<string> items)
		{
			_list5 = items;
		}

		public bool Validate()
		{
			if (GetList().Count <= 0 && GetList2().Count <= 0 && GetList3().Count <= 0 && GetList4().Count <= 0)
			{
				return GetList5().Count > 0;
			}
			return true;
		}

		public int CalculateValue(string value, string text, string text2, string text3)
		{
			return Math.Max(Math.Max(Math.Max(Math.Max(Math.Max(0, CalculateValueString(value, GetList())), CalculateValueString(value, GetList2())), CalculateValueString(text, GetList3())), CalculateValueString(text2, GetList4())), CalculateValueString(text3, GetList5()));
		}

		private static int CalculateValueString(string value, IEnumerable<string> items)
		{
			if (!string.IsNullOrWhiteSpace(value) && items != null)
			{
				int num = 0;
				{
					foreach (string item in items)
					{
						if (ContainsItem(value, item))
						{
							num = Math.Max(num, BiosService7.CalculateValue(item));
						}
					}
					return num;
				}
			}
			return 0;
		}
	}

	internal sealed class SettingsItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private int _number;

		private string _text4 = string.Empty;

		private MatchStageKind _matchStageKind = (MatchStageKind)2;

		private string _text5 = string.Empty;

		private double _amount;

		public List<KeyModel18> Settings { get; } = new List<KeyModel18>();


		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return _text3;
		}

		public void SetText2(string value)
		{
			_text3 = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public string GetText4()
		{
			return _text4;
		}

		public void SetText3(string value)
		{
			_text4 = value;
		}

		public MatchStageKind GetMatchStageKind()
		{
			return _matchStageKind;
		}

		public void SetMatchStageKind(MatchStageKind matchStageKind)
		{
			_matchStageKind = matchStageKind;
		}

		public string GetText5()
		{
			return _text5;
		}

		public void SetText4(string value)
		{
			_text5 = value;
		}

		public double GetAmount()
		{
			return _amount;
		}

		public void SetAmount(double value)
		{
			_amount = value;
		}
	}

	internal sealed class TitleItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private int _number;

		private int _number2;

		private bool _flag;

		private TitleModel12 _titleModel12;

		public string Id { get; set; } = string.Empty;


		public string Title { get; set; } = string.Empty;


		public List<TitleItem> Children { get; } = new List<TitleItem>();


		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt32(int value)
		{
			_number2 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public TitleModel12 GetTitleModel12()
		{
			return _titleModel12;
		}

		public void SetTitleModel12(TitleModel12 titleModel12)
		{
			_titleModel12 = titleModel12;
		}
	}

	internal sealed class SubEntry4
	{
		private string _text = string.Empty;

		private List<string> _list = new List<string>();

		private HashSet<string> _hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private int _number;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public List<string> GetList()
		{
			return _list;
		}

		public void SetList(List<string> items)
		{
			_list = items;
		}

		public HashSet<string> GetHashSet()
		{
			return _hashSet;
		}

		public void SetHashSet(HashSet<string> set)
		{
			_hashSet = set;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}
	}

	internal struct Entry
	{
		private string _text;

		private string _text2;

		private MatchStageKind _matchStageKind;

		private double _amount;

		public static Entry GetInstance()
		{
			return default(Entry);
		}

		public readonly string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public readonly string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public readonly MatchStageKind GetMatchStageKind()
		{
			return _matchStageKind;
		}

		public void SetMatchStageKind(MatchStageKind matchStageKind)
		{
			_matchStageKind = matchStageKind;
		}

		public readonly double GetAmount()
		{
			return _amount;
		}

		public void SetAmount(double value)
		{
			_amount = value;
		}

		public static Entry Create(string value)
		{
			Entry result = default(Entry);
			result.SetText(value ?? string.Empty);
			result.SetTextString(value ?? string.Empty);
			result.SetMatchStageKind((MatchStageKind)2);
			result.SetAmount(0.0);
			return result;
		}
	}

	private static readonly string[] _entries = new string[5] { " configuration", " settings", " options", " menu", " setup" };

	private static readonly IReadOnlyDictionary<string, string> _readOnlyDictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["cpu_performance"] = "Chip",
		["frequency_ratios"] = "TuneVariant",
		["power_limits"] = "Power",
		["pstates_idle"] = "Timelapse",
		["cache_prefetch"] = "RocketLaunchOutline",
		["ras_watchdog"] = "Warning",
		["cpu_feature_controls"] = "Controller",
		["overclocking"] = "RocketLaunchOutline",
		["memory_dram"] = "Memory",
		["profiles"] = "Set",
		["timings"] = "Timelapse",
		["primary_timings"] = "Timelapse",
		["secondary_tertiary"] = "TableColumnPlusAfter",
		["refresh_windows"] = "Reload",
		["training"] = "Build",
		["drive_strength_odt"] = "TuneVariant",
		["fabric_topology"] = "TableColumnPlusAfter",
		["memory_voltage"] = "Power",
		["power_thermal"] = "Power",
		["fans_cooling"] = "Refresh",
		["ac_power_recovery"] = "Reload",
		["thermal_limits"] = "Warning",
		["voltage_rails"] = "Power",
		["telemetry_sensors"] = "ChartBoxPlusOutline",
		["boot_storage"] = "FolderFileOutline",
		["boot_options"] = "FolderOutline",
		["sata_raid"] = "FolderFileOutline",
		["nvme"] = "FolderFileOutline",
		["pcie_graphics"] = "Image",
		["pcie_links"] = "TableColumnPlusAfter",
		["signal_tuning"] = "TuneVariant",
		["link_topology"] = "TableColumnPlusAfter",
		["resource_allocation"] = "Set",
		["graphics_core"] = "Image",
		["usb4_tbt_graphics"] = "Ethernet",
		["security_tpm_secureboot"] = "ShieldLockOpenOutline",
		["virtualization"] = "Cloud",
		["integrated_peripherals"] = "Ethernet",
		["usb_io"] = "Ethernet",
		["network_audio"] = "Internet",
		["wireless_sar"] = "Internet",
		["manageability_amt_asf"] = "CogPlayOutline",
		["legacy_io_display"] = "TableColumnPlusAfter",
		["thunderbolt"] = "RocketLaunchOutline",
		["camera_sensor_io"] = "Image",
		["platform_chipset_acpi"] = "Build",
		["acpi_power_states"] = "Power",
		["amd_cbs_io_tuning"] = "TuneVariant",
		["chipset_debug"] = "Build",
		["memory_topology_hash"] = "TableColumnPlusAfter",
		["vendor_platform_debug"] = "Build",
		["memory_reliability_ecc"] = "Secure",
		["advanced_debug_vendor"] = "Build",
		["oem_vendor"] = "CogSync",
		["control_logic_gpio"] = "TableColumnPlusAfter",
		["rgb_ui_vendor"] = "Brush",
		["misc"] = "Set",
		["uncategorized"] = "Warning",
		["other"] = "Set"
	};

	private static readonly IReadOnlyDictionary<string, string> _readOnlyDictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		["__category__/cpu_performance/other"] = "Chip",
		["__category__/memory_dram/other"] = "Memory",
		["__category__/memory_dram/timings"] = "TableColumnPlusAfter",
		["__category__/memory_dram/timings/primary_timings"] = "Timelapse",
		["__category__/memory_dram/timings/secondary_tertiary"] = "TableColumnPlusAfter",
		["__category__/memory_dram/timings/refresh_windows"] = "Reload",
		["__category__/memory_dram/timings/other"] = "Memory",
		["__category__/power_thermal/other"] = "Power",
		["__category__/power_thermal/fans_cooling"] = "Refresh",
		["__category__/power_thermal/ac_power_recovery"] = "Reload",
		["__category__/power_thermal/thermal_limits"] = "Warning",
		["__category__/power_thermal/voltage_rails"] = "Power",
		["__category__/power_thermal/telemetry_sensors"] = "ChartBoxPlusOutline",
		["__category__/boot_storage/other"] = "FolderOutline",
		["__category__/boot_storage/boot_options"] = "FolderOutline",
		["__category__/boot_storage/sata_raid"] = "FolderFileOutline",
		["__category__/boot_storage/nvme"] = "FolderFileOutline",
		["__category__/pcie_graphics/other"] = "Image",
		["__category__/pcie_graphics/pcie_links"] = "TableColumnPlusAfter",
		["__category__/pcie_graphics/signal_tuning"] = "TuneVariant",
		["__category__/pcie_graphics/link_topology"] = "TableColumnPlusAfter",
		["__category__/pcie_graphics/resource_allocation"] = "Set",
		["__category__/pcie_graphics/graphics_core"] = "Image",
		["__category__/pcie_graphics/usb4_tbt_graphics"] = "Ethernet",
		["__category__/integrated_peripherals/other"] = "Ethernet",
		["__category__/integrated_peripherals/usb_io"] = "Ethernet",
		["__category__/integrated_peripherals/network_audio"] = "Internet",
		["__category__/integrated_peripherals/wireless_sar"] = "Internet",
		["__category__/integrated_peripherals/manageability_amt_asf"] = "CogPlayOutline",
		["__category__/integrated_peripherals/legacy_io_display"] = "TableColumnPlusAfter",
		["__category__/integrated_peripherals/thunderbolt"] = "RocketLaunchOutline",
		["__category__/integrated_peripherals/camera_sensor_io"] = "Image",
		["__category__/platform_chipset_acpi/other"] = "Build",
		["__category__/platform_chipset_acpi/acpi_power_states"] = "Power",
		["__category__/platform_chipset_acpi/amd_cbs_io_tuning"] = "TuneVariant",
		["__category__/platform_chipset_acpi/chipset_debug"] = "Build",
		["__category__/platform_chipset_acpi/memory_topology_hash"] = "TableColumnPlusAfter",
		["__category__/platform_chipset_acpi/vendor_platform_debug"] = "Build",
		["__category__/platform_chipset_acpi/memory_reliability_ecc"] = "Secure",
		["__category__/advanced_debug_vendor/other"] = "Build",
		["__category__/advanced_debug_vendor/oem_vendor"] = "CogSync",
		["__category__/advanced_debug_vendor/control_logic_gpio"] = "TableColumnPlusAfter",
		["__category__/advanced_debug_vendor/rgb_ui_vendor"] = "Brush",
		["__category__/advanced_debug_vendor/misc"] = "Set"
	};

	private static readonly Regex _regex = new Regex("[-_/\\\\()\\[\\]{}:;,]+", RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("\\s+", RegexOptions.Compiled);

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"auto", "on", "off", "enabled", "disabled", "yes", "no", "n/a", "na", "function",
		"value", "default", "mode", "option"
	};

	private readonly VersionModel13 _versionModel13;

	private readonly VersionModel _versionModel;

	public BiosService7(VersionModel13 versionModel13 = null, VersionModel versionModel = null)
	{
		_versionModel13 = versionModel13 ?? GetVersionModel13();
		_versionModel = versionModel ?? GetVersionModel();
	}

	public ParentIdModelManager ResolveParentIdModelManager(IReadOnlyList<KeyModel18> items)
	{
		ParentIdModelManager parentIdModelManager = new ParentIdModelManager();
		if (items != null && items.Count != 0)
		{
			int count;
			List<SettingsItem> list = TryResolve(items, out count);
			if (list.Count == 0)
			{
				return parentIdModelManager;
			}
			List<TitleModel12> list2 = ResolveTitleModel12(_versionModel13);
			if (list2.Count == 0)
			{
				list2 = ResolveTitleModel12(new VersionModel13());
			}
			Dictionary<string, TitleItem> dictionary = new Dictionary<string, TitleItem>(StringComparer.OrdinalIgnoreCase);
			List<TitleItem> list3 = ResolveTitleItem(list2, dictionary);
			if (list3.Count == 0)
			{
				return parentIdModelManager;
			}
			ParentIdModel parentIdModel = new ParentIdModel
			{
				Id = "__all__",
				ParentId = string.Empty,
				Title = FormatText("all_settings", "All settings"),
				FullPath = "__all__",
				Icon = "TuneVariant",
				Level = 0,
				NodeType = "All",
				SettingsCount = count,
				IsExpanded = false
			};
			parentIdModelManager.GetList().Add(parentIdModel);
			parentIdModelManager.GetDictionary()[parentIdModel.FullPath] = parentIdModel;
			parentIdModelManager.GetDictionary2()[parentIdModel.FullPath] = new List<string>();
			Dictionary<string, ParentIdModel> dictionary2 = new Dictionary<string, ParentIdModel>(StringComparer.OrdinalIgnoreCase);
			foreach (TitleItem item2 in list3)
			{
				ParentIdModel item = ResolveParentIdModel(item2, 0, parentIdModelManager, dictionary2);
				parentIdModelManager.GetList().Add(item);
			}
			string text = FormatTextReadOnlyDictionary(dictionary);
			SubEntry2 subEntry = ResolveSubEntry2(_versionModel, dictionary);
			IReadOnlyList<SubEntry3> items2 = ResolveSubEntry3(dictionary.Values);
			IReadOnlyList<SubEntry4> readOnlyList = ResolveSubEntry4(dictionary.Values, dictionary);
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			Dictionary<string, SettingsItem> dictionary3 = new Dictionary<string, SettingsItem>(StringComparer.OrdinalIgnoreCase);
			foreach (SettingsItem item3 in list)
			{
				Entry entry = ResolveEntry(item3, subEntry, readOnlyList, text);
				if (string.IsNullOrWhiteSpace(entry.GetText()) || !dictionary2.ContainsKey(entry.GetText()))
				{
					if (!dictionary2.ContainsKey(text))
					{
						continue;
					}
					entry = Entry.Create(text);
				}
				item3.SetText3(entry.GetText());
				item3.SetMatchStageKind(entry.GetMatchStageKind());
				item3.SetAmount(entry.GetAmount());
				item3.SetText4(entry.GetText2());
				foreach (KeyModel18 setting in item3.Settings)
				{
					Entry entry2 = ResolveEntryKeyModel18(setting, item3, subEntry, items2, readOnlyList, entry);
					if (string.IsNullOrWhiteSpace(entry2.GetText()) || !dictionary2.ContainsKey(entry2.GetText()))
					{
						entry2 = entry;
					}
					setting.CategoryNodePath = entry2.GetText();
					setting.MatchStage = entry2.GetMatchStageKind();
					setting.MatchConfidence = entry2.GetAmount();
					setting.MatchedCategoryNodePath = entry2.GetText2();
					switch (entry2.GetMatchStageKind())
					{
					default:
						num3++;
						break;
					case (MatchStageKind)1:
						num2++;
						break;
					case (MatchStageKind)0:
						num++;
						break;
					}
					string text3 = (setting.CategoryPath = FormatText6(entry2.GetText(), item3.GetText()));
					if (!dictionary3.TryGetValue(text3, out var value))
					{
						SettingsItem settingsItem27 = new SettingsItem();
						settingsItem27.SetText(text3);
						settingsItem27.SetTextString(item3.GetText2());
						settingsItem27.SetText2(item3.GetText3());
						settingsItem27.SetText3(entry2.GetText());
						settingsItem27.SetMatchStageKind(entry2.GetMatchStageKind());
						settingsItem27.SetAmount(entry2.GetAmount());
						settingsItem27.SetText4(entry2.GetText2());
						value = (dictionary3[text3] = settingsItem27);
					}
					value.Settings.Add(setting);
					value.SetNumber(value.Settings.Count);
				}
			}
			foreach (SettingsItem item4 in dictionary3.Values.OrderBy((SettingsItem settingsItem24) => settingsItem24.GetText3(), StringComparer.OrdinalIgnoreCase).ThenBy((SettingsItem settingsItem25) => settingsItem25.GetText2(), StringComparer.OrdinalIgnoreCase).ThenBy((SettingsItem settingsItem26) => settingsItem26.GetText4(), StringComparer.OrdinalIgnoreCase))
			{
				if (!dictionary2.TryGetValue(item4.GetText4(), out var value2))
				{
					continue;
				}
				ParentIdModel parentIdModel2 = new ParentIdModel
				{
					Id = item4.GetText(),
					ParentId = item4.GetText4(),
					Title = item4.GetText3(),
					FullPath = item4.GetText(),
					Icon = FormatText2(item4.GetText4(), item4.GetText3(), item4.GetText2()),
					Level = value2.Level + 1,
					NodeType = "Form",
					SettingsCount = item4.GetNumber(),
					IsExpanded = false
				};
				value2.Children.Add(parentIdModel2);
				parentIdModelManager.GetDictionary()[parentIdModel2.FullPath] = parentIdModel2;
				string text4 = item4.GetText2() + "/" + item4.GetText3();
				parentIdModelManager.GetDictionary3()[item4.GetText()] = item4.GetText4();
				parentIdModelManager.GetDictionary5()[item4.GetText()] = item4.GetText4();
				AddEntry2(parentIdModelManager.GetDictionary2(), parentIdModel2.FullPath, text4);
				AddEntry2(parentIdModelManager.GetDictionary2(), "__all__", text4);
				string text5 = item4.GetText4();
				while (!string.IsNullOrWhiteSpace(text5))
				{
					AddEntry2(parentIdModelManager.GetDictionary2(), text5, text4);
					AddEntry2(parentIdModelManager.GetDictionary4(), text5, item4.GetText());
					if (!dictionary.TryGetValue(text5, out var value3) || string.IsNullOrWhiteSpace(value3.GetText2()))
					{
						break;
					}
					text5 = value3.GetText2();
				}
			}
			foreach (TitleItem item5 in list3)
			{
				if (dictionary2.TryGetValue(item5.GetText(), out var value4))
				{
					ResetState(value4, dictionary);
					CalculateValueParentIdModel(value4);
				}
			}
			ApplyParentIdModel(parentIdModelManager.GetList(), parentIdModelManager);
			parentIdModelManager.SetNumber(num);
			parentIdModelManager.SetNumberInt32(num2);
			parentIdModelManager.SetNumber2(num3);
			CleanupResourcesInt32(count, list, num, num2, num3);
			return parentIdModelManager;
		}
		return parentIdModelManager;
	}

	private static List<SettingsItem> TryResolve(IReadOnlyList<KeyModel18> items, out int count)
	{
		count = 0;
		Dictionary<string, SettingsItem> dictionary = new Dictionary<string, SettingsItem>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyModel18 item in items.OrderBy((KeyModel18 keyModel1827) => keyModel1827.OrderIndex))
		{
			if (item != null)
			{
				string text = FormatText11(item.FormSetTitle, "Setup");
				string text2 = FormatText11(item.FormTitle, "Ungrouped");
				string text3 = text + "/" + text2;
				item.FormSetTitle = text;
				item.FormTitle = text2;
				item.CategoryPath = text3;
				if (!dictionary.TryGetValue(text3, out var value))
				{
					SettingsItem settingsItem30 = new SettingsItem();
					settingsItem30.SetText(text3);
					settingsItem30.SetTextString(text);
					settingsItem30.SetText2(text2);
					value = (dictionary[text3] = settingsItem30);
				}
				value.Settings.Add(item);
				value.SetNumber(value.Settings.Count);
				count++;
			}
		}
		return dictionary.Values.OrderBy((SettingsItem settingsItem28) => settingsItem28.GetText3(), StringComparer.OrdinalIgnoreCase).ThenBy((SettingsItem settingsItem29) => settingsItem29.GetText2(), StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static List<TitleItem> ResolveTitleItem(IReadOnlyList<TitleModel12> items, IDictionary<string, TitleItem> map)
	{
		List<TitleItem> list = new List<TitleItem>();
		if (items != null && items.Count != 0)
		{
			HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (TitleModel12 item in items)
			{
				TitleItem titleItem32 = ResolveTitleItemTitleModel12(item, string.Empty, set, map);
				if (titleItem32 != null)
				{
					list.Add(titleItem32);
				}
			}
			return list.OrderBy((TitleItem titleItem30) => titleItem30.GetNumber()).ThenBy((TitleItem titleItem31) => titleItem31.Title, StringComparer.OrdinalIgnoreCase).ToList();
		}
		return list;
	}

	private static TitleItem ResolveTitleItemTitleModel12(TitleModel12 titleModel12, string text, ISet<string> set, IDictionary<string, TitleItem> map)
	{
		if (titleModel12 != null && !string.IsNullOrWhiteSpace(titleModel12.Id))
		{
			string text2 = (string.IsNullOrWhiteSpace(text) ? ("__category__/" + titleModel12.Id) : (text + "/" + titleModel12.Id));
			if (!set.Add(text2))
			{
				AppLogger.Warn("[BIOS] Duplicate BIOS category node path '" + text2 + "' detected. Skipping.");
				return null;
			}
			TitleItem titleItem = new TitleItem();
			titleItem.Id = titleModel12.Id;
			titleItem.Title = titleModel12.Title;
			titleItem.SetText(text2);
			titleItem.SetTextString(text);
			titleItem.SetNumber(titleModel12.Order);
			titleItem.SetNumberInt32(titleModel12.Weight);
			titleItem.SetFlag(titleModel12.IsFallback);
			titleItem.SetTitleModel12(titleModel12);
			TitleItem titleItem2 = titleItem;
			map[titleItem2.GetText()] = titleItem2;
			{
				foreach (TitleModel12 item in titleModel12.Children.OrderBy((TitleModel12 titleModel1232) => titleModel1232.Order).ThenBy((TitleModel12 titleModel1233) => titleModel1233.Title, StringComparer.OrdinalIgnoreCase))
				{
					TitleItem titleItem3 = ResolveTitleItemTitleModel12(item, titleItem2.GetText(), set, map);
					if (titleItem3 != null)
					{
						titleItem2.Children.Add(titleItem3);
					}
				}
				return titleItem2;
			}
		}
		return null;
	}

	private static ParentIdModel ResolveParentIdModel(TitleItem titleItem, int count, ParentIdModelManager parentIdModelManager, IDictionary<string, ParentIdModel> map)
	{
		ParentIdModel parentIdModel = new ParentIdModel
		{
			Id = titleItem.Id,
			ParentId = titleItem.GetText2(),
			Title = FormatText(titleItem.Id, titleItem.Title),
			FullPath = titleItem.GetText(),
			Icon = FormatTextString(titleItem.Id, titleItem.Title, titleItem.GetText()),
			Level = count,
			NodeType = "CustomGroup",
			IsExpanded = (count <= 1),
			SettingsCount = 0
		};
		parentIdModelManager.GetDictionary()[parentIdModel.FullPath] = parentIdModel;
		map[parentIdModel.FullPath] = parentIdModel;
		parentIdModelManager.GetDictionary2()[parentIdModel.FullPath] = new List<string>();
		parentIdModelManager.GetDictionary4()[parentIdModel.FullPath] = new List<string>();
		foreach (TitleItem child in titleItem.Children)
		{
			parentIdModel.Children.Add(ResolveParentIdModel(child, count + 1, parentIdModelManager, map));
		}
		return parentIdModel;
	}

	private static string FormatText(string value, string text)
	{
		string text2 = "BiosCategory_" + value;
		string @string = LocalizationService.GetString(text2);
		if (!string.IsNullOrWhiteSpace(@string) && !string.Equals(@string, text2, StringComparison.OrdinalIgnoreCase))
		{
			return @string;
		}
		return text;
	}

	private static string FormatTextString(string value, string text, string text2)
	{
		string text3 = FormatText5(text2);
		if (!string.IsNullOrWhiteSpace(text3) && _readOnlyDictionary2.TryGetValue(text3, out var value2) && !string.IsNullOrWhiteSpace(value2))
		{
			return value2;
		}
		if (string.Equals(value, "other", StringComparison.OrdinalIgnoreCase))
		{
			string text4 = FormatText4(text3);
			if (!string.IsNullOrWhiteSpace(text4))
			{
				return text4;
			}
		}
		if (!string.IsNullOrWhiteSpace(value) && _readOnlyDictionary.TryGetValue(value.Trim(), out var value3) && !string.IsNullOrWhiteSpace(value3))
		{
			return value3;
		}
		string value4 = (value ?? string.Empty) + " " + (text ?? string.Empty) + " " + (text2 ?? string.Empty);
		if (Validate(value4, new string[1] { "uncategorized" }))
		{
			return "Warning";
		}
		if (Validate(value4, new string[10] { "cpu", "processor", "clock", "ratio", "pstate", "cstate", "overclock", "cache", "watchdog", "performance" }))
		{
			return "Chip";
		}
		if (Validate(value4, new string[10] { "memory", "dram", "ddr", "timing", "odt", "ecc", "fabric", "xmp", "profile", "training" }))
		{
			return "Memory";
		}
		if (Validate(value4, new string[11]
		{
			"power", "thermal", "fan", "voltage", "sensor", "acpi", "wake", "tdp", "edc", "tdc",
			"ppt"
		}))
		{
			return "Power";
		}
		if (Validate(value4, new string[5] { "boot", "storage", "sata", "raid", "nvme" }))
		{
			return "FolderFileOutline";
		}
		if (Validate(value4, new string[6] { "pcie", "pci", "graphics", "display", "video", "tcss" }))
		{
			return "Image";
		}
		if (Validate(value4, new string[5] { "security", "tpm", "secure", "password", "trust" }))
		{
			return "ShieldLockOpenOutline";
		}
		if (Validate(value4, new string[6] { "virtualization", "iommu", "svm", "vt-d", "vtx", "vmx" }))
		{
			return "Cloud";
		}
		if (Validate(value4, new string[10] { "usb", "thunderbolt", "network", "wireless", "audio", "peripheral", "ethernet", "amt", "asf", "camera" }))
		{
			return "Ethernet";
		}
		if (Validate(value4, new string[9] { "chipset", "platform", "vendor", "oem", "debug", "gpio", "rgb", "misc", "control logic" }))
		{
			return "Build";
		}
		if (Validate(value4, new string[1] { "other" }))
		{
			return "Set";
		}
		return "CogSync";
	}

	private static string FormatText2(string value, string text, string text2)
	{
		string text3 = FormatText3(text, text2);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		string value2 = value ?? string.Empty;
		if (Validate(value2, new string[1] { "cpu_performance" }))
		{
			return "Chip";
		}
		if (Validate(value2, new string[1] { "memory_dram" }))
		{
			return "Memory";
		}
		if (Validate(value2, new string[1] { "power_thermal" }))
		{
			return "Power";
		}
		if (Validate(value2, new string[1] { "boot_storage" }))
		{
			return "FolderOutline";
		}
		if (Validate(value2, new string[1] { "pcie_graphics" }))
		{
			return "Image";
		}
		if (Validate(value2, new string[1] { "security_tpm_secureboot" }))
		{
			return "ShieldLockOpenOutline";
		}
		if (Validate(value2, new string[1] { "virtualization" }))
		{
			return "Cloud";
		}
		if (Validate(value2, new string[1] { "integrated_peripherals" }))
		{
			return "Ethernet";
		}
		if (Validate(value2, new string[2] { "platform_chipset_acpi", "advanced_debug_vendor" }))
		{
			return "Build";
		}
		string value3 = (text ?? string.Empty) + " " + (text2 ?? string.Empty);
		if (Validate(value3, new string[2] { "cpu", "performance" }))
		{
			return "Chip";
		}
		if (Validate(value3, new string[3] { "memory", "dram", "timing" }))
		{
			return "Memory";
		}
		if (Validate(value3, new string[4] { "power", "thermal", "fan", "voltage" }))
		{
			return "Power";
		}
		if (Validate(value3, new string[5] { "boot", "storage", "nvme", "sata", "raid" }))
		{
			return "FolderOutline";
		}
		return "ListBox";
	}

	private static string FormatText3(string value, string text)
	{
		string text2 = NormalizeText(value);
		string value2 = (NormalizeText(text) + " " + text2).Trim();
		if (string.IsNullOrWhiteSpace(value2))
		{
			return string.Empty;
		}
		if (Validate(value2, new string[6] { "ai tweaker", "extreme tweaker", "oc tweaker", "m i t", "amd overclocking", "overclocking" }))
		{
			return "TuneVariant";
		}
		if (Validate(value2, new string[3] { "cpu", "processor", "performance" }))
		{
			return "Chip";
		}
		if (Validate(value2, new string[4] { "memory", "dram", "timing", "ram" }))
		{
			return "Memory";
		}
		if (Validate(value2, new string[5] { "power", "voltage", "thermal", "fan", "cooling" }))
		{
			return "Power";
		}
		if (Validate(value2, new string[4] { "boot", "csm", "secure boot", "uefi" }))
		{
			return "FolderOutline";
		}
		if (Validate(value2, new string[6] { "nvme", "sata", "raid", "storage", "hdd", "ssd" }))
		{
			return "FolderFileOutline";
		}
		if (Validate(value2, new string[7] { "pcie", "pci express", "graphics", "peg", "igpu", "display", "video" }))
		{
			return "Image";
		}
		if (Validate(value2, new string[4] { "security", "tpm", "trusted computing", "password" }))
		{
			return "ShieldLockOpenOutline";
		}
		if (Validate(value2, new string[5] { "virtualization", "svm", "iommu", "vt d", "vt x" }))
		{
			return "Cloud";
		}
		if (Validate(value2, new string[9] { "usb", "network", "lan", "audio", "peripheral", "thunderbolt", "wireless", "wifi", "bluetooth" }))
		{
			return "Ethernet";
		}
		if (Validate(value2, new string[8] { "advanced", "chipset", "acpi", "debug", "oem", "vendor", "amd cbs", "amd pbs" }))
		{
			return "Build";
		}
		if (Validate(value2, new string[4] { "tools", "utility", "q flash", "flash" }))
		{
			return "CogSync";
		}
		return string.Empty;
	}

	private static string FormatText4(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		if (Validate(value, new string[1] { "/cpu_performance/" }))
		{
			return "Chip";
		}
		if (Validate(value, new string[1] { "/memory_dram/" }))
		{
			return "Memory";
		}
		if (Validate(value, new string[1] { "/power_thermal/" }))
		{
			return "Power";
		}
		if (Validate(value, new string[1] { "/boot_storage/" }))
		{
			return "FolderOutline";
		}
		if (Validate(value, new string[1] { "/pcie_graphics/" }))
		{
			return "Image";
		}
		if (Validate(value, new string[1] { "/integrated_peripherals/" }))
		{
			return "Ethernet";
		}
		if (Validate(value, new string[2] { "/platform_chipset_acpi/", "/advanced_debug_vendor/" }))
		{
			return "Build";
		}
		return string.Empty;
	}

	private static string FormatText5(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return value.Trim().Replace('\\', '/');
	}

	private static string FormatText6(string value, string text)
	{
		string text2 = FormatText5(value);
		string text3 = FormatText5(text);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return text3;
		}
		if (string.IsNullOrWhiteSpace(text3))
		{
			return text2;
		}
		return text2 + "/__form__/" + text3;
	}

	private static bool Validate(string value, string[] values)
	{
		if (!string.IsNullOrWhiteSpace(value) && values != null && values.Length != 0)
		{
			int num = 0;
			while (true)
			{
				if (num < values.Length)
				{
					string value2 = values[num];
					if (!string.IsNullOrWhiteSpace(value2) && value.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private Entry ResolveEntry(SettingsItem settingsItem, SubEntry2 subEntry2, IReadOnlyList<SubEntry4> items, string text3)
	{
		if (TryGetValue(settingsItem, subEntry2, out var text4, out var amount))
		{
			Entry result = default(Entry);
			result.SetText(text4);
			result.SetTextString(text4);
			result.SetMatchStageKind((MatchStageKind)0);
			result.SetAmount(amount);
			return result;
		}
		Entry result2 = ResolveEntrySettingsItem(settingsItem, items);
		if (!string.IsNullOrWhiteSpace(result2.GetText()))
		{
			return result2;
		}
		return Entry.Create(text3);
	}

	private bool TryGetValue(SettingsItem settingsItem, SubEntry2 subEntry2, out string text2, out double amount3)
	{
		text2 = string.Empty;
		amount3 = 0.0;
		if (settingsItem != null && subEntry2 != null && subEntry2.Validate())
		{
			Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in settingsItem.Settings.Select((KeyModel18 keyModel1834) => NormalizeText(keyModel1834.StableId)).Where((string value35) => !string.IsNullOrWhiteSpace(value35)).Distinct(StringComparer.OrdinalIgnoreCase))
			{
				CleanupResources(dictionary, subEntry2.GetDictionary(), item, 5.0);
			}
			List<string> list = settingsItem.Settings.Select((KeyModel18 keyModel1836) => NormalizeText(keyModel1836.DisplayName)).Where((string value37) => !string.IsNullOrWhiteSpace(value37)).Distinct(StringComparer.OrdinalIgnoreCase)
				.ToList();
			list.Add(NormalizeText(settingsItem.GetText3()));
			list.Add(NormalizeText(settingsItem.GetText2()));
			foreach (string item2 in list.Where((string value38) => !string.IsNullOrWhiteSpace(value38)).Distinct(StringComparer.OrdinalIgnoreCase))
			{
				CleanupResources(dictionary, subEntry2.GetDictionary2(), item2, 2.5);
			}
			foreach (string item3 in ResolveString(settingsItem).Distinct(StringComparer.OrdinalIgnoreCase))
			{
				CleanupResources(dictionary, subEntry2.GetDictionary3(), item3, 3.0);
			}
			if (dictionary.Count == 0)
			{
				return false;
			}
			KeyValuePair<string, double> keyValuePair41 = dictionary.OrderByDescending((KeyValuePair<string, double> keyValuePair39) => keyValuePair39.Value).ThenBy((KeyValuePair<string, double> keyValuePair40) => keyValuePair40.Key, StringComparer.OrdinalIgnoreCase).First();
			if (keyValuePair41.Value <= 0.0)
			{
				return false;
			}
			text2 = keyValuePair41.Key;
			amount3 = Math.Min(1.0, keyValuePair41.Value / 12.0);
			return true;
		}
		return false;
	}

	private static Entry ResolveEntryKeyModel18(KeyModel18 keyModel18, SettingsItem settingsItem, SubEntry2 subEntry2, IReadOnlyList<SubEntry3> items, IReadOnlyList<SubEntry4> items2, Entry entry)
	{
		if (keyModel18 != null && settingsItem != null)
		{
			Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			CleanupResources(dictionary, subEntry2?.GetDictionary(), keyModel18.StableId, 5.0);
			Entry result;
			if (dictionary.Count > 0)
			{
				KeyValuePair<string, double> keyValuePair45 = dictionary.OrderByDescending((KeyValuePair<string, double> keyValuePair41) => keyValuePair41.Value).ThenBy((KeyValuePair<string, double> keyValuePair42) => keyValuePair42.Key, StringComparer.OrdinalIgnoreCase).First();
				result = default(Entry);
				result.SetText(keyValuePair45.Key);
				result.SetTextString(keyValuePair45.Key);
				result.SetMatchStageKind((MatchStageKind)0);
				result.SetAmount(Math.Min(1.0, keyValuePair45.Value / 12.0));
				return result;
			}
			Dictionary<string, double> dictionary2 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
			CleanupResources(dictionary2, subEntry2.GetDictionary2(), keyModel18.DisplayName, 2.5);
			string text = NormalizeText(keyModel18.DisplayName);
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = NormalizeText(settingsItem.GetText3());
				if (!string.IsNullOrWhiteSpace(text2))
				{
					CleanupResources(dictionary2, subEntry2.GetDictionary3(), text2 + "::" + text, 3.0);
				}
				string text3 = NormalizeText(settingsItem.GetText2());
				if (!string.IsNullOrWhiteSpace(text3))
				{
					CleanupResources(dictionary2, subEntry2.GetDictionary3(), text3 + "::" + text, 3.0);
				}
			}
			if (dictionary2.Count == 0)
			{
				Entry result2 = ResolveEntry2(keyModel18, settingsItem, items);
				if (!string.IsNullOrWhiteSpace(result2.GetText()))
				{
					return result2;
				}
				return ResolveEntry3(keyModel18, settingsItem, items2, entry);
			}
			KeyValuePair<string, double> keyValuePair46 = dictionary2.OrderByDescending((KeyValuePair<string, double> keyValuePair43) => keyValuePair43.Value).ThenBy((KeyValuePair<string, double> keyValuePair44) => keyValuePair44.Key, StringComparer.OrdinalIgnoreCase).First();
			if (keyValuePair46.Value <= 0.0)
			{
				return ResolveEntry3(keyModel18, settingsItem, items2, entry);
			}
			result = default(Entry);
			result.SetText(keyValuePair46.Key);
			result.SetTextString(keyValuePair46.Key);
			result.SetMatchStageKind((MatchStageKind)0);
			result.SetAmount(Math.Min(1.0, keyValuePair46.Value / 12.0));
			return result;
		}
		return entry;
	}

	private static Entry ResolveEntry2(KeyModel18 keyModel18, SettingsItem settingsItem, IReadOnlyList<SubEntry3> items)
	{
		if (keyModel18 != null && items != null && items.Count != 0)
		{
			string value = NormalizeText(keyModel18.DisplayName);
			string text = NormalizeText(keyModel18.Token);
			string text2 = NormalizeText(keyModel18.StableId);
			string text3 = NormalizeText(settingsItem?.GetText2());
			SubEntry3 subEntry = null;
			int num = 0;
			foreach (SubEntry3 item in items)
			{
				int num2 = item.CalculateValue(value, text, text2, text3);
				if (num2 > 0 && (subEntry == null || num2 > num || (num2 == num && item.GetNumber() < subEntry.GetNumber())))
				{
					subEntry = item;
					num = num2;
				}
			}
			if (subEntry == null)
			{
				return Entry.GetInstance();
			}
			Entry result = default(Entry);
			result.SetText(subEntry.GetText());
			result.SetTextString(subEntry.GetText());
			result.SetMatchStageKind((MatchStageKind)1);
			result.SetAmount(0.9);
			return result;
		}
		return Entry.GetInstance();
	}

	private static Entry ResolveEntry3(KeyModel18 keyModel18, SettingsItem settingsItem, IReadOnlyList<SubEntry4> items, Entry entry)
	{
		if (keyModel18 != null && settingsItem != null && items != null && items.Count != 0)
		{
			SettingsItem settingsItem2 = new SettingsItem();
			settingsItem2.SetText(settingsItem.GetText());
			settingsItem2.SetTextString(settingsItem.GetText2());
			settingsItem2.SetText2(settingsItem.GetText3());
			settingsItem2.Settings.Add(keyModel18);
			settingsItem2.SetNumber(1);
			Entry result = ResolveEntrySettingsItem(settingsItem2, items);
			if (!string.IsNullOrWhiteSpace(result.GetText()))
			{
				return result;
			}
			return entry;
		}
		return entry;
	}

	private static void CleanupResources(IDictionary<string, double> map, IReadOnlyDictionary<string, HashSet<string>> map2, string text2, double amount3)
	{
		if (map2 == null || string.IsNullOrWhiteSpace(text2) || !(amount3 > 0.0))
		{
			return;
		}
		string text3 = NormalizeText(text2);
		if (string.IsNullOrWhiteSpace(text3) || !map2.TryGetValue(text3, out var value) || value == null || value.Count == 0)
		{
			return;
		}
		foreach (string item in value)
		{
			if (map.TryGetValue(item, out var value2))
			{
				map[item] = value2 + amount3;
			}
			else
			{
				map[item] = amount3;
			}
		}
	}

	private static IEnumerable<string> ResolveString(SettingsItem settingsItem)
	{
		if (settingsItem == null)
		{
			yield break;
		}
		string text = NormalizeText(settingsItem.GetText2());
		string text2 = NormalizeText(settingsItem.GetText3());
		foreach (KeyModel18 setting in settingsItem.Settings)
		{
			string text3 = NormalizeText(setting.DisplayName);
			if (!string.IsNullOrWhiteSpace(text3))
			{
				if (!string.IsNullOrWhiteSpace(text2))
				{
					yield return text2 + "::" + text3;
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					yield return text + "::" + text3;
				}
			}
		}
	}

	private static Entry ResolveEntrySettingsItem(SettingsItem settingsItem, IReadOnlyList<SubEntry4> items)
	{
		if (settingsItem != null && items != null && items.Count != 0)
		{
			SubEntry subEntry = ResolveSubEntry(settingsItem);
			if (subEntry.GetHashSet().Count == 0 && subEntry.GetList().Count == 0)
			{
				return Entry.GetInstance();
			}
			SubEntry4 subEntry2 = null;
			double num = 0.0;
			foreach (SubEntry4 item in items)
			{
				double num2 = CalculateValueSubEntry(subEntry, item);
				if (!(num2 <= 0.0) && (subEntry2 == null || num2 > num || (Math.Abs(num2 - num) < 1E-06 && item.GetNumber() < subEntry2.GetNumber())))
				{
					subEntry2 = item;
					num = num2;
				}
			}
			if (subEntry2 != null && num >= 0.62)
			{
				Entry result = default(Entry);
				result.SetText(subEntry2.GetText());
				result.SetTextString(subEntry2.GetText());
				result.SetMatchStageKind((MatchStageKind)1);
				result.SetAmount(Math.Min(1.0, num));
				return result;
			}
			return Entry.GetInstance();
		}
		return Entry.GetInstance();
	}

	private static SubEntry ResolveSubEntry(SettingsItem settingsItem)
	{
		List<string> list = new List<string>();
		AddEntry(list, settingsItem.GetText3());
		AddEntry(list, settingsItem.GetText2());
		AddEntry(list, settingsItem.GetText2() + " " + settingsItem.GetText3());
		foreach (KeyModel18 setting in settingsItem.Settings)
		{
			AddEntry(list, setting.DisplayName);
			AddEntry(list, setting.Token);
			AddEntry(list, setting.StableId);
		}
		List<string> list2 = list.Where((string value45) => !string.IsNullOrWhiteSpace(value45)).Select(NormalizeText).Where((string value46) => !string.IsNullOrWhiteSpace(value46))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.Take(40)
			.ToList();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in list2)
		{
			foreach (string item2 in ResolveString3(item))
			{
				hashSet.Add(item2);
			}
		}
		SubEntry subEntry = new SubEntry();
		subEntry.SetList(list2);
		subEntry.SetHashSet(hashSet);
		return subEntry;
	}

	private static IReadOnlyList<SubEntry4> ResolveSubEntry4(IEnumerable<TitleItem> items, IReadOnlyDictionary<string, TitleItem> map)
	{
		List<SubEntry4> list = new List<SubEntry4>();
		if (items == null)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (TitleItem item in items)
		{
			if (item == null || item.Children.Count != 0 || item.GetFlag() || string.Equals(item.Id, "uncategorized", StringComparison.OrdinalIgnoreCase) || !hashSet.Add(item.GetText()))
			{
				continue;
			}
			List<string> list2 = new List<string>();
			AddEntry(list2, item.Title);
			AddEntry(list2, item.Id);
			string text = item.GetText();
			TitleItem value49;
			while (!string.IsNullOrWhiteSpace(text) && map.TryGetValue(text, out value49))
			{
				AddEntry(list2, value49.Title);
				AddEntry(list2, value49.Id);
				text = value49.GetText2();
			}
			if (item.GetTitleModel12()?.Match != null)
			{
				foreach (string alias in item.GetTitleModel12().Match.Aliases)
				{
					AddEntry(list2, alias);
				}
				foreach (string pattern in item.GetTitleModel12().Match.Patterns)
				{
					AddEntry(list2, pattern?.Replace('*', ' '));
				}
				foreach (string tokenPattern in item.GetTitleModel12().Match.TokenPatterns)
				{
					AddEntry(list2, tokenPattern?.Replace('*', ' '));
				}
				foreach (string stableIdPattern in item.GetTitleModel12().Match.StableIdPatterns)
				{
					AddEntry(list2, stableIdPattern?.Replace('*', ' '));
				}
				foreach (string formSetPattern in item.GetTitleModel12().Match.FormSetPatterns)
				{
					AddEntry(list2, formSetPattern?.Replace('*', ' '));
				}
			}
			List<string> list3 = list2.Where((string value47) => !string.IsNullOrWhiteSpace(value47)).Select(NormalizeText).Where((string value48) => !string.IsNullOrWhiteSpace(value48))
				.Distinct(StringComparer.OrdinalIgnoreCase)
				.Take(50)
				.ToList();
			if (list3.Count == 0)
			{
				continue;
			}
			HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item2 in list3)
			{
				foreach (string item3 in ResolveString3(item2))
				{
					hashSet2.Add(item3);
				}
			}
			if (hashSet2.Count != 0)
			{
				SubEntry4 subEntry451 = new SubEntry4();
				subEntry451.SetText(item.GetText());
				subEntry451.SetList(list3);
				subEntry451.SetHashSet(hashSet2);
				subEntry451.SetNumber(item.GetNumber());
				list.Add(subEntry451);
			}
		}
		return list.OrderBy((SubEntry4 subEntry449) => subEntry449.GetNumber()).ThenBy((SubEntry4 subEntry450) => subEntry450.GetText(), StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static IReadOnlyList<SubEntry3> ResolveSubEntry3(IEnumerable<TitleItem> items)
	{
		List<SubEntry3> list = new List<SubEntry3>();
		if (items == null)
		{
			return list;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (TitleItem item in items)
		{
			if (item == null || item.Children.Count != 0 || item.GetFlag() || string.Equals(item.Id, "uncategorized", StringComparison.OrdinalIgnoreCase) || !hashSet.Add(item.GetText()))
			{
				continue;
			}
			AliasesModel aliasesModel = item.GetTitleModel12()?.Match;
			if (aliasesModel != null)
			{
				SubEntry3 subEntry353 = new SubEntry3();
				subEntry353.SetText(item.GetText());
				subEntry353.SetNumber(item.GetNumber());
				subEntry353.SetList(ResolveString2(aliasesModel.Aliases));
				subEntry353.SetListString(ResolveString2(aliasesModel.Patterns));
				subEntry353.SetList2(ResolveString2(aliasesModel.TokenPatterns));
				subEntry353.SetList3(ResolveString2(aliasesModel.StableIdPatterns));
				subEntry353.SetList4(ResolveString2(aliasesModel.FormSetPatterns));
				SubEntry3 subEntry354 = subEntry353;
				if (subEntry354.Validate())
				{
					list.Add(subEntry354);
				}
			}
		}
		return list.OrderBy((SubEntry3 subEntry351) => subEntry351.GetNumber()).ThenBy((SubEntry3 subEntry352) => subEntry352.GetText(), StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static List<string> ResolveString2(IEnumerable<string> items)
	{
		List<string> list;
		if (items != null)
		{
			list = items.Select(NormalizeText).Where((string value53) => !string.IsNullOrWhiteSpace(value53)).Distinct(StringComparer.OrdinalIgnoreCase)
				.ToList();
			if (list != null)
			{
				goto IL_0063;
			}
		}
		list = new List<string>();
		goto IL_0063;
		IL_0063:
		return list;
	}

	private static bool ContainsItem(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			if (!text.Contains("*"))
			{
				return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
			}
			bool flag = text.StartsWith("*", StringComparison.Ordinal);
			bool flag2 = text.EndsWith("*", StringComparison.Ordinal);
			string[] array = text.Split(new char[1] { '*' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				return true;
			}
			int startIndex = 0;
			int num = 0;
			while (true)
			{
				if (num < array.Length)
				{
					string text2 = array[num];
					int num2 = value.IndexOf(text2, startIndex, StringComparison.OrdinalIgnoreCase);
					if (num2 >= 0)
					{
						if (num == 0 && !flag && num2 != 0)
						{
							break;
						}
						startIndex = num2 + text2.Length;
						num++;
						continue;
					}
					return false;
				}
				if (!flag2)
				{
					return value.EndsWith(array[array.Length - 1], StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static int CalculateValue(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Replace("*", string.Empty).Trim().Length;
		}
		return 0;
	}

	private static double CalculateValueSubEntry(SubEntry subEntry, SubEntry4 subEntry4)
	{
		if (subEntry != null && subEntry4 != null && subEntry.GetList().Count != 0 && subEntry4.GetList().Count != 0)
		{
			double num = CalculateValueReadOnlyCollection(subEntry.GetHashSet(), subEntry4.GetHashSet());
			double num2 = CalculateValueString(subEntry.GetList(), subEntry4.GetList());
			if (num < 0.15 && num2 < 0.72)
			{
				return 0.0;
			}
			double num3 = num * 0.6 + num2 * 0.4;
			if (num >= 0.5 && num2 >= 0.8)
			{
				num3 += 0.08;
			}
			return Math.Min(1.0, num3);
		}
		return 0.0;
	}

	private static double CalculateValueReadOnlyCollection(IReadOnlyCollection<string> items, IReadOnlyCollection<string> items2)
	{
		if (items != null && items2 != null && items.Count != 0 && items2.Count != 0)
		{
			int num = items.Count((string value83) => items2.Contains(value83));
			if (num <= 0)
			{
				return 0.0;
			}
			int num2 = items.Count + items2.Count - num;
			if (num2 > 0)
			{
				return (double)num / (double)num2;
			}
			return 0.0;
		}
		return 0.0;
	}

	private static double CalculateValueString(IReadOnlyList<string> items, IReadOnlyList<string> items2)
	{
		if (items != null && items2 != null && items.Count != 0 && items2.Count != 0)
		{
			double num = 0.0;
			{
				foreach (string item in items)
				{
					foreach (string item2 in items2)
					{
						double num2 = CalculateValue2(item, item2);
						if (num2 > num)
						{
							num = num2;
						}
					}
				}
				return num;
			}
		}
		return 0.0;
	}

	private static double CalculateValue2(string value, string text)
	{
		if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
		{
			return 1.0;
		}
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			string text2 = value.Trim().ToLowerInvariant();
			string text3 = text.Trim().ToLowerInvariant();
			int length = text2.Length;
			int length2 = text3.Length;
			if (length != 0 && length2 != 0)
			{
				int num = Math.Max(length, length2) / 2 - 1;
				if (num < 0)
				{
					num = 0;
				}
				bool[] array = new bool[length];
				bool[] array2 = new bool[length2];
				int num2 = 0;
				for (int i = 0; i < length; i++)
				{
					int num3 = Math.Max(0, i - num);
					int num4 = Math.Min(i + num + 1, length2);
					for (int j = num3; j < num4; j++)
					{
						if (!array2[j] && text2[i] == text3[j])
						{
							array[i] = true;
							array2[j] = true;
							num2++;
							break;
						}
					}
				}
				if (num2 == 0)
				{
					return 0.0;
				}
				int num5 = 0;
				int k = 0;
				for (int l = 0; l < length; l++)
				{
					if (array[l])
					{
						for (; k < length2 && !array2[k]; k++)
						{
						}
						if (k < length2 && text2[l] != text3[k])
						{
							num5++;
						}
						k++;
					}
				}
				double num6 = (double)num5 / 2.0;
				double num7 = ((double)num2 / (double)length + (double)num2 / (double)length2 + ((double)num2 - num6) / (double)num2) / 3.0;
				int m = 0;
				for (int num8 = Math.Min(4, Math.Min(length, length2)); m < num8 && text2[m] == text3[m]; m++)
				{
				}
				return num7 + (double)m * 0.1 * (1.0 - num7);
			}
			return 0.0;
		}
		return 0.0;
	}

	private static IEnumerable<string> ResolveString3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			yield break;
		}
		string[] array = value.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length >= 2)
			{
				yield return text;
			}
		}
	}

	private static void AddEntry(ICollection<string> items, string text)
	{
		if (items != null && !string.IsNullOrWhiteSpace(text))
		{
			items.Add(text);
		}
	}

	private static string FormatTextReadOnlyDictionary(IReadOnlyDictionary<string, TitleItem> map)
	{
		string text2;
		if (map != null && map.Count != 0)
		{
			string text = "__category__/uncategorized";
			if (map.ContainsKey(text))
			{
				return text;
			}
			TitleItem titleItem58 = map.Values.FirstOrDefault((TitleItem titleItem54) => string.Equals(titleItem54.Id, "uncategorized", StringComparison.OrdinalIgnoreCase));
			if (titleItem58 != null)
			{
				return titleItem58.GetText();
			}
			TitleItem titleItem59 = map.Values.Where((TitleItem titleItem55) => titleItem55.GetFlag()).OrderBy((TitleItem titleItem56) => titleItem56.GetNumber()).ThenBy((TitleItem titleItem57) => titleItem57.GetText(), StringComparer.OrdinalIgnoreCase)
				.FirstOrDefault();
			if (titleItem59 != null)
			{
				text2 = titleItem59.GetText();
				if (text2 != null)
				{
					goto IL_00e5;
				}
			}
			text2 = text;
			goto IL_00e5;
		}
		return "__category__/uncategorized";
		IL_00e5:
		return text2;
	}

	private static SubEntry2 ResolveSubEntry2(VersionModel versionModel, IReadOnlyDictionary<string, TitleItem> map)
	{
		SubEntry2 subEntry = new SubEntry2();
		if (versionModel?.Entries != null && versionModel.Entries.Count != 0 && map != null && map.Count != 0)
		{
			foreach (CategoryNodePathModel entry in versionModel.Entries)
			{
				if (entry != null)
				{
					string text = FormatText7(entry.CategoryNodePath, map);
					if (!string.IsNullOrWhiteSpace(text))
					{
						IEnumerable<string> stableIds = entry.StableIds;
						foreach (string item in stableIds ?? Enumerable.Empty<string>())
						{
							AddEntryDictionary(subEntry.GetDictionary(), item, text);
						}
						stableIds = entry.NormalizedNames;
						foreach (string item2 in stableIds ?? Enumerable.Empty<string>())
						{
							if (!ContainsItemString(item2))
							{
								AddEntryDictionary(subEntry.GetDictionary2(), item2, text);
							}
						}
						stableIds = entry.NormalizedNameWithForm;
						foreach (string item3 in stableIds ?? Enumerable.Empty<string>())
						{
							AddEntryDictionary(subEntry.GetDictionary3(), item3, text);
						}
					}
				}
			}
			return subEntry;
		}
		return subEntry;
	}

	private static void AddEntryDictionary(IDictionary<string, HashSet<string>> map, string text, string text2)
	{
		if (map == null || string.IsNullOrWhiteSpace(text2))
		{
			return;
		}
		string text3 = NormalizeText(text);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			if (!map.TryGetValue(text3, out var value))
			{
				value = (map[text3] = new HashSet<string>(StringComparer.OrdinalIgnoreCase));
			}
			value.Add(text2);
		}
	}

	private static bool ContainsItemString(string value)
	{
		string text = NormalizeText(value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return __set.Contains(text);
		}
		return true;
	}

	private static string FormatText7(string value, IReadOnlyDictionary<string, TitleItem> map)
	{
		if (!string.IsNullOrWhiteSpace(value) && map != null && map.Count != 0)
		{
			string text = value.Trim().Replace('\\', '/');
			if (text.StartsWith("__category__/", StringComparison.OrdinalIgnoreCase))
			{
				if (!map.ContainsKey(text))
				{
					return string.Empty;
				}
				return text;
			}
			string text2 = "__category__/" + text.TrimStart('/');
			if (!map.ContainsKey(text2))
			{
				return string.Empty;
			}
			return text2;
		}
		return string.Empty;
	}

	private static void ResetState(ParentIdModel parentIdModel, IReadOnlyDictionary<string, TitleItem> map)
	{
		foreach (ParentIdModel item in parentIdModel.Children.Where((ParentIdModel parentIdModel58) => string.Equals(parentIdModel58.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase)))
		{
			ResetState(item, map);
		}
		TitleItem value;
		List<ParentIdModel> list = parentIdModel.Children.Where((ParentIdModel parentIdModel59) => string.Equals(parentIdModel59.NodeType, "CustomGroup", StringComparison.OrdinalIgnoreCase)).OrderBy((ParentIdModel parentIdModel21) => (!map.TryGetValue(parentIdModel21.FullPath, out value)) ? int.MaxValue : value.GetNumber()).ThenBy((ParentIdModel parentIdModel60) => parentIdModel60.Title, StringComparer.OrdinalIgnoreCase)
			.ToList();
		List<ParentIdModel> list2 = parentIdModel.Children.Where((ParentIdModel parentIdModel61) => string.Equals(parentIdModel61.NodeType, "Form", StringComparison.OrdinalIgnoreCase)).OrderBy((ParentIdModel parentIdModel62) => parentIdModel62.Title, StringComparer.OrdinalIgnoreCase).ToList();
		parentIdModel.Children.Clear();
		foreach (ParentIdModel item2 in list)
		{
			parentIdModel.Children.Add(item2);
		}
		foreach (ParentIdModel item3 in list2)
		{
			parentIdModel.Children.Add(item3);
		}
	}

	private static int CalculateValueParentIdModel(ParentIdModel parentIdModel)
	{
		if (string.Equals(parentIdModel.NodeType, "Form", StringComparison.OrdinalIgnoreCase))
		{
			return parentIdModel.SettingsCount;
		}
		int num = 0;
		foreach (ParentIdModel child in parentIdModel.Children)
		{
			num += CalculateValueParentIdModel(child);
		}
		parentIdModel.SettingsCount = num;
		return num;
	}

	private static void ApplyParentIdModel(IList<ParentIdModel> items, ParentIdModelManager parentIdModelManager)
	{
		if (items == null || items.Count == 0 || parentIdModelManager == null)
		{
			return;
		}
		for (int num = items.Count - 1; num >= 0; num--)
		{
			ParentIdModel parentIdModel = items[num];
			if (!Matches(parentIdModel, parentIdModelManager))
			{
				items.RemoveAt(num);
				RemoveEntry(parentIdModel, parentIdModelManager);
			}
		}
	}

	private static bool Matches(ParentIdModel parentIdModel, ParentIdModelManager parentIdModelManager)
	{
		if (parentIdModel == null)
		{
			return false;
		}
		if (string.Equals(parentIdModel.NodeType, "All", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (string.Equals(parentIdModel.NodeType, "Form", StringComparison.OrdinalIgnoreCase))
		{
			return parentIdModel.SettingsCount > 0;
		}
		for (int num = parentIdModel.Children.Count - 1; num >= 0; num--)
		{
			ParentIdModel parentIdModel2 = parentIdModel.Children[num];
			if (!Matches(parentIdModel2, parentIdModelManager))
			{
				parentIdModel.Children.RemoveAt(num);
				RemoveEntry(parentIdModel2, parentIdModelManager);
			}
		}
		if (parentIdModel.SettingsCount <= 0)
		{
			return parentIdModel.Children.Count > 0;
		}
		return true;
	}

	private static void RemoveEntry(ParentIdModel parentIdModel, ParentIdModelManager parentIdModelManager)
	{
		if (parentIdModel == null || parentIdModelManager == null)
		{
			return;
		}
		parentIdModelManager.GetDictionary()?.Remove(parentIdModel.FullPath);
		parentIdModelManager.GetDictionary2()?.Remove(parentIdModel.FullPath);
		parentIdModelManager.GetDictionary4()?.Remove(parentIdModel.FullPath);
		if (string.Equals(parentIdModel.NodeType, "Form", StringComparison.OrdinalIgnoreCase))
		{
			parentIdModelManager.GetDictionary3()?.Remove(parentIdModel.FullPath);
			parentIdModelManager.GetDictionary5()?.Remove(parentIdModel.FullPath);
		}
		foreach (ParentIdModel child in parentIdModel.Children)
		{
			RemoveEntry(child, parentIdModelManager);
		}
	}

	private static void AddEntry2(IDictionary<string, List<string>> map, string text, string text2)
	{
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			if (!map.TryGetValue(text, out var value3))
			{
				value3 = (map[text] = new List<string>());
			}
			if (!value3.Any((string value2) => string.Equals(value2, text2, StringComparison.OrdinalIgnoreCase)))
			{
				value3.Add(text2);
			}
		}
	}

	private static List<TitleModel12> ResolveTitleModel12(VersionModel13 versionModel13)
	{
		List<TitleModel12> obj = ((versionModel13?.Root == null || versionModel13.Root.Count <= 0) ? new List<TitleModel12>() : ResolveTitleModel122(versionModel13.Root));
		AddEntryCollection(obj);
		AddEntry3(obj);
		return obj.OrderBy((TitleModel12 titleModel1263) => titleModel1263.Order).ThenBy((TitleModel12 titleModel1264) => titleModel1264.Title, StringComparer.OrdinalIgnoreCase).ToList();
	}

	private static List<TitleModel12> ResolveTitleModel122(IReadOnlyList<TitleModel12> items)
	{
		List<TitleModel12> list = new List<TitleModel12>();
		if (items != null && items.Count != 0)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int num = 0;
			foreach (TitleModel12 item in items)
			{
				string text = FormatText8(item?.Id);
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				if (!hashSet.Add(text))
				{
					AppLogger.Warn("[BIOS] Duplicate BIOS category tree node id '" + text + "' in the same level. Skipping duplicate.");
					continue;
				}
				num++;
				string text2 = (string.IsNullOrWhiteSpace(item?.Title) ? text : item.Title.Trim());
				TitleModel12 titleModel1267 = new TitleModel12
				{
					Id = text,
					Title = text2,
					Order = ((item == null || item.Order != 0) ? item.Order : (num * 100)),
					Weight = ((item == null || item.Weight <= 0) ? 100 : item.Weight),
					IsFallback = ((item != null && item.IsFallback) || string.Equals(text, "other", StringComparison.OrdinalIgnoreCase)),
					Match = ResolveAliasesModel(item?.Match, text, text2),
					Children = ResolveTitleModel122(item?.Children)
				};
				if (titleModel1267.Children.Count > 0)
				{
					AddEntry3(titleModel1267.Children);
				}
				list.Add(titleModel1267);
			}
			return list.OrderBy((TitleModel12 titleModel1265) => titleModel1265.Order).ThenBy((TitleModel12 titleModel1266) => titleModel1266.Title, StringComparer.OrdinalIgnoreCase).ToList();
		}
		return list;
	}

	private static AliasesModel ResolveAliasesModel(AliasesModel aliasesModel, string text, string text2)
	{
		List<string> list = new List<string> { text, text2 };
		if (aliasesModel?.Aliases != null && aliasesModel.Aliases.Count > 0)
		{
			list.AddRange(aliasesModel.Aliases);
		}
		AliasesModel obj = new AliasesModel
		{
			Aliases = list.Select(FormatText9).Where((string value67) => !string.IsNullOrWhiteSpace(value67)).Distinct(StringComparer.OrdinalIgnoreCase)
				.ToList()
		};
		List<string> list2;
		if (aliasesModel != null)
		{
			List<string> patterns = aliasesModel.Patterns;
			if (patterns != null)
			{
				list2 = patterns.Select(FormatText9).Where((string value68) => !string.IsNullOrWhiteSpace(value68)).Distinct(StringComparer.OrdinalIgnoreCase)
					.ToList();
				if (list2 != null)
				{
					goto IL_010b;
				}
			}
		}
		list2 = new List<string>();
		goto IL_010b;
		IL_01f5:
		List<string> list3;
		obj.StableIdPatterns = (List<string>)list3;
		List<string> list4;
		if (aliasesModel != null)
		{
			List<string> formSetPatterns = aliasesModel.FormSetPatterns;
			if (formSetPatterns != null)
			{
				list4 = formSetPatterns.Select(FormatText9).Where((string value71) => !string.IsNullOrWhiteSpace(value71)).Distinct(StringComparer.OrdinalIgnoreCase)
					.ToList();
				if (list4 != null)
				{
					goto IL_026a;
				}
			}
		}
		list4 = new List<string>();
		goto IL_026a;
		IL_0180:
		List<string> list5;
		obj.TokenPatterns = (List<string>)list5;
		if (aliasesModel != null)
		{
			List<string> stableIdPatterns = aliasesModel.StableIdPatterns;
			if (stableIdPatterns != null)
			{
				list3 = stableIdPatterns.Select(FormatText9).Where((string value70) => !string.IsNullOrWhiteSpace(value70)).Distinct(StringComparer.OrdinalIgnoreCase)
					.ToList();
				if (list3 != null)
				{
					goto IL_01f5;
				}
			}
		}
		list3 = new List<string>();
		goto IL_01f5;
		IL_026a:
		obj.FormSetPatterns = list4;
		return obj;
		IL_010b:
		obj.Patterns = list2;
		if (aliasesModel != null)
		{
			List<string> tokenPatterns = aliasesModel.TokenPatterns;
			if (tokenPatterns != null)
			{
				list5 = tokenPatterns.Select(FormatText9).Where((string value69) => !string.IsNullOrWhiteSpace(value69)).Distinct(StringComparer.OrdinalIgnoreCase)
					.ToList();
				if (list5 != null)
				{
					goto IL_0180;
				}
			}
		}
		list5 = new List<string>();
		goto IL_0180;
	}

	private static void AddEntryCollection(ICollection<TitleModel12> items)
	{
		if (items == null)
		{
			return;
		}
		TitleModel12 titleModel1273 = items.FirstOrDefault((TitleModel12 titleModel1272) => string.Equals(titleModel1272.Id, "uncategorized", StringComparison.OrdinalIgnoreCase));
		if (titleModel1273 != null)
		{
			if (string.IsNullOrWhiteSpace(titleModel1273.Title))
			{
				titleModel1273.Title = "Uncategorized";
			}
			if (titleModel1273.Order == 0)
			{
				titleModel1273.Order = 2147483645;
			}
			if (titleModel1273.Weight <= 0)
			{
				titleModel1273.Weight = 1;
			}
			titleModel1273.IsFallback = false;
			TitleModel12 titleModel1274 = titleModel1273;
			AliasesModel aliasesModel2;
			if (titleModel1274.Match == null)
			{
				aliasesModel2 = (titleModel1274.Match = new AliasesModel());
			}
			aliasesModel2 = titleModel1273.Match;
			if (aliasesModel2.Aliases == null)
			{
				aliasesModel2.Aliases = new List<string>();
			}
			if (titleModel1273.Match.Aliases.All((string value73) => !string.Equals(value73, "Uncategorized", StringComparison.OrdinalIgnoreCase)))
			{
				titleModel1273.Match.Aliases.Add("Uncategorized");
			}
		}
		else
		{
			items.Add(new TitleModel12
			{
				Id = "uncategorized",
				Title = "Uncategorized",
				Order = 2147483645,
				Weight = 1,
				IsFallback = false,
				Match = new AliasesModel
				{
					Aliases = new List<string> { "uncategorized", "Uncategorized" }
				}
			});
		}
	}

	private static void AddEntry3(ICollection<TitleModel12> items)
	{
		if (items == null)
		{
			return;
		}
		TitleModel12 titleModel1275 = items.FirstOrDefault((TitleModel12 titleModel1274) => titleModel1274.IsFallback || string.Equals(titleModel1274.Id, "other", StringComparison.OrdinalIgnoreCase));
		if (titleModel1275 != null)
		{
			titleModel1275.IsFallback = true;
			if (string.IsNullOrWhiteSpace(titleModel1275.Title))
			{
				titleModel1275.Title = "Other";
			}
			if (titleModel1275.Order == 0)
			{
				titleModel1275.Order = 2147483646;
			}
		}
		else
		{
			items.Add(new TitleModel12
			{
				Id = "other",
				Title = "Other",
				Order = 2147483646,
				Weight = 1,
				IsFallback = true,
				Match = new AliasesModel
				{
					Aliases = new List<string> { "other", "Other" }
				}
			});
		}
	}

	private static VersionModel13 GetVersionModel13()
	{
		try
		{
			string value = CoreItem45.FormatText("BoosterX.Resources.Embedded.Bios.category-tree.v2.json");
			if (!string.IsNullOrWhiteSpace(value))
			{
				VersionModel13 versionModel = JsonConvert.DeserializeObject<VersionModel13>(value);
				if (versionModel?.Root != null && versionModel.Root.Count > 0)
				{
					return versionModel;
				}
				AppLogger.Warn("[BIOS] Embedded BIOS category-tree.v2.json is empty or invalid.");
			}
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to load BIOS category-tree.v2.json: " + ex.Message);
		}
		AppLogger.Warn("[BIOS] BIOS category configuration is missing. Falling back to default tree.");
		return new VersionModel13();
	}

	private static VersionModel GetVersionModel()
	{
		try
		{
			string value = CoreItem45.FormatText("BoosterX.Resources.Embedded.Bios.category-exact.v2.json");
			if (!string.IsNullOrWhiteSpace(value))
			{
				VersionModel versionModel = JsonConvert.DeserializeObject<VersionModel>(value);
				if (versionModel?.Entries != null)
				{
					return versionModel;
				}
			}
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to load BIOS category-exact.v2.json: " + ex.Message);
		}
		return new VersionModel();
	}

	private static void CleanupResourcesInt32(int value, IReadOnlyList<SettingsItem> items, int count2, int count3, int count4)
	{
		AppLogger.Info($"[BIOS] Category grouping summary: total={value}, exact={count2}, similarity={count3}, uncategorized={count4}.");
		if (count4 <= 0)
		{
			return;
		}
		foreach (var item in items.Where((SettingsItem settingsItem75) => settingsItem75.GetMatchStageKind() == (MatchStageKind)2 || ValidateString(settingsItem75.GetText4())).GroupBy((SettingsItem settingsItem76) => settingsItem76.GetText3(), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, SettingsItem> grouping77) => new
		{
			FormTitle = grouping77.Key,
			Count = grouping77.Sum((SettingsItem settingsItem78) => settingsItem78.GetNumber())
		})
			.OrderByDescending(input79 => input79.Count)
			.ThenBy(input80 => input80.FormTitle, StringComparer.OrdinalIgnoreCase)
			.Take(30))
		{
			AppLogger.Info($"[BIOS] Uncategorized form candidate: '{item.FormTitle}' ({item.Count})");
		}
	}

	private static bool ValidateString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return value.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries).Any((string value81) => string.Equals(value81, "uncategorized", StringComparison.OrdinalIgnoreCase));
	}

	private static string FormatText8(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim().ToLowerInvariant();
		}
		return string.Empty;
	}

	private static string FormatText9(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim();
		}
		return string.Empty;
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string input = value.Trim().ToLowerInvariant();
		input = _regex.Replace(input, " ");
		input = _regex2.Replace(input, " ").Trim();
		input = FormatText10(input);
		if (!string.IsNullOrWhiteSpace(input))
		{
			return input;
		}
		return string.Empty;
	}

	private static string FormatText10(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		string text = value;
		bool flag = true;
		while (flag)
		{
			flag = false;
			string[] entries = _entries;
			foreach (string text2 in entries)
			{
				if (text.EndsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - text2.Length).TrimEnd();
					flag = true;
					break;
				}
			}
		}
		return text;
	}

	private static string FormatText11(string value, string text)
	{
		string text2 = value?.Trim();
		if (string.IsNullOrWhiteSpace(text2))
		{
			return text;
		}
		if (string.Equals(text2, "Extra options", StringComparison.OrdinalIgnoreCase))
		{
			return "Extra options";
		}
		return text2;
	}
}
