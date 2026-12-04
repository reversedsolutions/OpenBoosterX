using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class Msedgewebview2Helper
{
	internal sealed class PathItem
	{
		private readonly string _text;

		private readonly int _number;

		private readonly bool _flag;

		public string Path { get; }

		public PathItem(string value, int count, bool flag2)
		{
			Path = value;
			_text = FormatText2(value);
			_number = count;
			_flag = flag2;
		}

		public string GetText()
		{
			return _text;
		}

		public int GetNumber()
		{
			return _number;
		}

		public bool GetFlag()
		{
			return _flag;
		}
	}

	internal sealed class SubEntry
	{
		private readonly StableIdModel _stableIdModel;

		private readonly string _text;

		private readonly string _text2;

		private readonly HashSet<string> _hashSet;

		private readonly string[] __string;

		private readonly List<PathItem> _list = new List<PathItem>();

		public SubEntry(StableIdModel stableIdModel)
		{
			_stableIdModel = stableIdModel;
			_text = FormatTextString(stableIdModel.DisplayName);
			_text2 = FormatTextString(stableIdModel.Publisher);
			_hashSet = ResolveStringStableIdModel(stableIdModel);
			__string = ResolveString3(stableIdModel.Publisher, stableIdModel.DisplayName, stableIdModel.DisplayName).Concat(ResolveString3(stableIdModel.Publisher, stableIdModel.PackageName, stableIdModel.DisplayName)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
			AddEntry(WindowsPathHelper.FormatTextString(stableIdModel.InstallLocation), 3000000);
			AddEntry(FormatText3(stableIdModel.InstallLocation), 2500000);
			AddEntry(FormatText4(stableIdModel.DisplayIcon), 2000000);
			AddEntry(FormatText3(FormatText4(stableIdModel.DisplayIcon)), 2000000);
			AddEntry(FormatText4(stableIdModel.QuietUninstallString), 2000000);
			AddEntry(FormatText3(FormatText4(stableIdModel.QuietUninstallString)), 2000000);
			AddEntry(FormatText4(stableIdModel.UninstallString), 2000000);
			AddEntry(FormatText3(FormatText4(stableIdModel.UninstallString)), 2000000);
		}

		public StableIdModel GetStableIdModel()
		{
			return _stableIdModel;
		}

		public string GetText()
		{
			return _text;
		}

		public string GetText2()
		{
			return _text2;
		}

		public HashSet<string> GetHashSet()
		{
			return _hashSet;
		}

		public string[] GetString()
		{
			return __string;
		}

		public List<PathItem> GetList()
		{
			return _list;
		}

		private void AddEntry(string value, int count)
		{
			value = WindowsPathHelper.FormatTextString(value);
			if (!string.IsNullOrWhiteSpace(value) && !WindowsPathHelper.Validate2(value) && !GetList().Any((PathItem pathItem31) => string.Equals(pathItem31.Path, value, StringComparison.OrdinalIgnoreCase)))
			{
				GetList().Add(new PathItem(value, count, Matches2(value)));
			}
		}
	}

	internal sealed class SubEntry2
	{
		private readonly List<KindModel> _list = new List<KindModel>();

		private readonly HashSet<int> _hashSet = new HashSet<int>();

		private readonly HashSet<string> _hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private readonly HashSet<string> _hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		public List<KindModel> GetList()
		{
			return _list;
		}

		public HashSet<int> GetHashSet()
		{
			return _hashSet;
		}

		public HashSet<string> GetHashSet2()
		{
			return _hashSet2;
		}

		public HashSet<string> GetHashSet3()
		{
			return _hashSet3;
		}

		public bool CreateBoolean()
		{
			return GetList().Any(IsValidKindModel2);
		}

		public KindModel GetKindModel()
		{
			return GetList().FirstOrDefault((KindModel kindModel132) => kindModel132.Kind == ProcessMode.Process) ?? GetList().FirstOrDefault((KindModel kindModel133) => kindModel133.Kind == ProcessMode.Service) ?? ByteHelper.Compute(GetList());
		}

		public IEnumerable<string> GetString()
		{
			return GetList().Where(IsValidKindModel2).Select((KindModel kindModel134) => kindModel134.Path).Concat(GetList().Where(IsValidKindModel2).Select((KindModel kindModel135) => kindModel135.GetText4()))
				.Concat(GetList().Where((KindModel kindModel136) => kindModel136.GetKeyModel4() != null).Select((KindModel kindModel137) => kindModel137.GetKeyModel4().CleanLaunchPath))
				.Concat(GetHashSet2());
		}

		public IEnumerable<string> GetString2()
		{
			return GetList().Where(IsValidKindModel2).Select((KindModel kindModel138) => (kindModel138.Kind != ProcessMode.Service) ? kindModel138.Path : FormatTextKindModel(kindModel138));
		}

		public IEnumerable<string> GetString3()
		{
			return GetList().Where(IsValidKindModel2).Select((KindModel kindModel139) => kindModel139.GetText4());
		}

		public IEnumerable<string> GetString4()
		{
			return GetList().Where((KindModel kindModel140) => kindModel140.GetKeyModel4() != null).Select((KindModel kindModel141) => kindModel141.GetKeyModel4().CleanLaunchPath).Concat(GetList().Where((KindModel kindModel142) => kindModel142.GetKeyModel4() != null).Select((KindModel kindModel143) => kindModel143.GetKeyModel4().Runs));
		}

		public void AddEntry(KindModel kindModel, string text)
		{
			if (kindModel == null)
			{
				return;
			}
			if (!GetList().Any((KindModel kindModel145) => kindModel145.Kind == kindModel.Kind && kindModel145.ProcessId == kindModel.ProcessId && string.Equals(kindModel145.Path, kindModel.Path, StringComparison.OrdinalIgnoreCase) && string.Equals(kindModel145.Name, kindModel.Name, StringComparison.OrdinalIgnoreCase)))
			{
				GetList().Add(kindModel);
			}
			if (kindModel.ProcessId.HasValue)
			{
				GetHashSet().Add(kindModel.ProcessId.Value);
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				GetHashSet2().Add(text);
				string text2 = FormatText5(text);
				if (!string.IsNullOrWhiteSpace(text2))
				{
					GetHashSet3().Add(text2);
				}
			}
		}
	}

	internal sealed class SubEntry3
	{
		private string[] __string = Array.Empty<string>();

		private string[] _string2 = Array.Empty<string>();

		private string[] _string3 = Array.Empty<string>();

		private string[] _string4 = Array.Empty<string>();

		private string[] _string5 = Array.Empty<string>();

		private string[] _string6 = Array.Empty<string>();

		private string[] _string7 = Array.Empty<string>();

		public string[] GetString()
		{
			return __string;
		}

		public void SetString(string[] values)
		{
			__string = values;
		}

		public string[] GetString2()
		{
			return _string2;
		}

		public void SetString2(string[] values)
		{
			_string2 = values;
		}

		public string[] GetString3()
		{
			return _string3;
		}

		public void SetString3(string[] values)
		{
			_string3 = values;
		}

		public string[] GetString4()
		{
			return _string4;
		}

		public void SetString4(string[] values)
		{
			_string4 = values;
		}

		public string[] GetString5()
		{
			return _string5;
		}

		public void SetString5(string[] values)
		{
			_string5 = values;
		}

		public string[] GetString6()
		{
			return _string6;
		}

		public void SetString6(string[] values)
		{
			_string6 = values;
		}

		public string[] GetString7()
		{
			return _string7;
		}

		public void SetString7(string[] values)
		{
			_string7 = values;
		}
	}

	private static readonly string _name = WindowsPathHelper.FormatTextString(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles));

	private static readonly string _name2 = WindowsPathHelper.FormatTextString(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86));

	private static readonly string _name3 = WindowsPathHelper.FormatTextString(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"acc", "app", "apps", "bin", "client", "common", "experience", "helper", "helpers", "resources",
		"runtime", "service", "services", "support", "tools", "util", "utils", "x64", "x86"
	};

	private static readonly HashSet<string> __set2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"analytics", "application", "center", "client", "control", "data", "desktop", "driver", "helper", "intel",
		"manager", "microsoft", "network", "performance", "provider", "selection", "service", "smart", "software", "suite",
		"update", "updater", "windows"
	};

	public static List<StableIdModelManager> ResolveStableIdModelManager(IEnumerable<StableIdModel> items, IEnumerable<KindModel> items2, IEnumerable<ProcessIdModel2> items3)
	{
		List<SubEntry> list = ResolveSubEntry(items);
		List<SubEntry> items4 = list;
		list = list.Where((SubEntry subEntry38) => !Validate(subEntry38.GetStableIdModel().InstallLocation, flag: false) && !Validate(subEntry38.GetStableIdModel().DisplayIcon, flag: false)).ToList();
		List<KindModel> list2;
		if (items2 != null)
		{
			list2 = items2.Where((KindModel kindModel39) => kindModel39 != null).ToList();
			if (list2 != null)
			{
				goto IL_0088;
			}
		}
		list2 = new List<KindModel>();
		goto IL_0088;
		IL_00f3:
		List<ProcessIdModel2> list3;
		List<ProcessIdModel2> list4 = (List<ProcessIdModel2>)list3;
		Dictionary<int, List<ProcessIdModel2>> map = list4.GroupBy((ProcessIdModel2 processIdModel42) => processIdModel42.ProcessId).ToDictionary((IGrouping<int, ProcessIdModel2> grouping43) => grouping43.Key, (IGrouping<int, ProcessIdModel2> grouping44) => grouping44.ToList());
		List<KindModel> list5;
		List<SubEntry2> list6 = ResolveSubEntry2(list5.Where(IsValidKindModel2));
		CleanupResources2(list6);
		CleanupResourcesSubEntry2(list6, list5.Where((KindModel kindModel45) => !IsValidKindModel2(kindModel45)));
		CleanupResources3(list6);
		Dictionary<SubEntry2, StableIdModel> dictionary = list6.ToDictionary((SubEntry2 subEntry246) => subEntry246, (SubEntry2 subEntry229) => ResolveStableIdModelSubEntry(list, subEntry229.GetString2()) ?? ResolveStableIdModelSubEntry(list, subEntry229.GetString3()) ?? ResolveStableIdModelSubEntry(list, subEntry229.GetString4()));
		Dictionary<string, StableIdModelManager> dictionary2 = new Dictionary<string, StableIdModelManager>(StringComparer.OrdinalIgnoreCase);
		foreach (SubEntry2 item in list6.Where((SubEntry2 subEntry247) => subEntry247.CreateBoolean()))
		{
			StableIdModel stableIdModel = dictionary[item] ?? ResolveStableIdModel3(dictionary.Values, item) ?? ResolveStableIdModel2(list, item) ?? ResolveStableIdModelKindModel(item.GetKindModel());
			if (stableIdModel == null)
			{
				continue;
			}
			if (!dictionary2.TryGetValue(stableIdModel.StableId, out var value))
			{
				StableIdModelManager stableIdModelManager = new StableIdModelManager();
				stableIdModelManager.SetStableIdModel(stableIdModel);
				value = stableIdModelManager;
				dictionary2[stableIdModel.StableId] = value;
			}
			AddEntryStableIdModelManager(value, list, item, stableIdModel);
			foreach (KindModel item2 in item.GetList())
			{
				AddEntry2(value, item2);
				AddEntry4(value, item2.GetKeyModel4());
			}
			foreach (int item3 in item.GetHashSet())
			{
				foreach (ProcessIdModel2 item4 in ResolveProcessIdModel2(map, item3))
				{
					AddEntry3(value, item4);
				}
			}
		}
		List<KindModel> items5;
		CleanupResources(dictionary2, items4, items5, list4);
		AddEntry(dictionary2);
		return ResolveStableIdModelManager2(dictionary2.Values.Where((StableIdModelManager stableIdModelM48) => stableIdModelM48.CreateInt32() > 0));
		IL_0088:
		list5 = list2;
		items5 = list5.Where((KindModel kindModel40) => Validate(kindModel40.Path, flag: false)).ToList();
		list5.RemoveAll((KindModel kindModel41) => Validate(kindModel41.Path, flag: false));
		if (items3 != null)
		{
			list3 = items3.ToList();
			if (list3 != null)
			{
				goto IL_00f3;
			}
		}
		list3 = new List<ProcessIdModel2>();
		goto IL_00f3;
	}

	private static bool Validate(string value, bool flag)
	{
		if (Matches(value))
		{
			return false;
		}
		foreach (string item in GetString().Concat(new string[1] { Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) }))
		{
			if (!string.IsNullOrWhiteSpace(item) && (WindowsPathHelper.Matches(value, Path.Combine(item, "Microsoft", "Edge")) || (!flag && (WindowsPathHelper.Matches(value, Path.Combine(item, "Microsoft", "EdgeUpdate")) || WindowsPathHelper.Matches(value, Path.Combine(item, "Microsoft", "EdgeCore"))))))
			{
				return true;
			}
		}
		return false;
	}

	private static bool Matches(string value)
	{
		value = WindowsPathHelper.FormatText(value);
		if (value.IndexOf("\\EdgeWebView\\", StringComparison.OrdinalIgnoreCase) < 0 && !value.EndsWith("\\EdgeWebView", StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(Path.GetFileName(value), "msedgewebview2.exe", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static void CleanupResources(IDictionary<string, StableIdModelManager> map, IReadOnlyList<SubEntry> items, List<KindModel> items2, List<ProcessIdModel2> items3)
	{
		if (!items2.Any(IsValidKindModel2))
		{
			return;
		}
		List<StableIdModel> list = items.Select((SubEntry subEntry49) => subEntry49.GetStableIdModel()).Where((StableIdModel stableIdModel50) => !Matches(stableIdModel50.InstallLocation) && !Matches(stableIdModel50.DisplayIcon) && (stableIdModel50.DisplayName ?? string.Empty).IndexOf("WebView", StringComparison.OrdinalIgnoreCase) < 0 && (stableIdModel50.PackageName ?? string.Empty).IndexOf("WebView", StringComparison.OrdinalIgnoreCase) < 0 && (Validate(stableIdModel50.InstallLocation, flag: true) || Validate(stableIdModel50.DisplayIcon, flag: true))).ToList();
		StableIdModel stableIdModel53 = ByteHelper.Compute(list);
		KindModel kindModel55 = items2.FirstOrDefault((KindModel kindModel51) => Validate(kindModel51.Path, flag: true));
		string path;
		if (kindModel55 != null)
		{
			path = kindModel55.Path;
			if (path != null)
			{
				goto IL_00dd;
			}
		}
		path = items2.First(IsValidKindModel2).Path;
		goto IL_00dd;
		IL_00dd:
		string text = path;
		StableIdModelManager stableIdModelManager = new StableIdModelManager();
		stableIdModelManager.SetStableIdModel(new StableIdModel
		{
			StableId = "background:microsoft-edge",
			Source = RegistryMode.Portable,
			DisplayName = "Microsoft Edge",
			Publisher = "Microsoft Corporation",
			InstallLocation = ((!string.IsNullOrWhiteSpace(stableIdModel53?.InstallLocation)) ? stableIdModel53.InstallLocation : FormatText4(text)),
			DisplayIcon = ((!string.IsNullOrWhiteSpace(stableIdModel53?.DisplayIcon)) ? stableIdModel53.DisplayIcon : text)
		});
		StableIdModelManager stableIdModelManager2 = stableIdModelManager;
		stableIdModelManager2.GetList4().AddRange(list.Where((StableIdModel stableIdModel52) => stableIdModel52.IsUninstallable));
		foreach (KindModel item in items2)
		{
			AddEntry2(stableIdModelManager2, item);
			AddEntry4(stableIdModelManager2, item.GetKeyModel4());
		}
		HashSet<int> _set = new HashSet<int>(items2.Where((KindModel kindModel53) => kindModel53.ProcessId.HasValue).Select((KindModel kindModel54) => kindModel54.ProcessId.Value));
		foreach (ProcessIdModel2 item2 in items3.Where((ProcessIdModel2 processIdModel33) => _set.Contains(processIdModel33.ProcessId)))
		{
			AddEntry3(stableIdModelManager2, item2);
		}
		map[stableIdModelManager2.GetStableIdModel().StableId] = stableIdModelManager2;
	}

	private static void AddEntry(IDictionary<string, StableIdModelManager> map)
	{
		if (map == null || map.Count == 0)
		{
			return;
		}
		StableIdModelManager stableIdModelManager = map.Values.FirstOrDefault(TweakingModeHelper.IsValidStableIdModelManager3);
		if (stableIdModelManager == null)
		{
			return;
		}
		foreach (StableIdModelManager item in map.Values.Where((StableIdModelManager stableIdModelM149) => stableIdModelM149 != stableIdModelManager && TweakingModeHelper.IsValidStableIdModelManager4(stableIdModelM149)).ToList())
		{
			foreach (KindModel item2 in item.GetList())
			{
				AddEntry2(stableIdModelManager, item2);
			}
			foreach (ProcessIdModel2 item3 in item.GetList2())
			{
				AddEntry3(stableIdModelManager, item3);
			}
			foreach (KeyModel4 item4 in item.GetList3())
			{
				AddEntry4(stableIdModelManager, item4);
			}
			foreach (StableIdModel stableIdModel36 in item.GetList4())
			{
				if (!stableIdModelManager.GetList4().Any((StableIdModel stableIdModel35) => string.Equals(stableIdModel35.StableId, stableIdModel36.StableId, StringComparison.OrdinalIgnoreCase)))
				{
					stableIdModelManager.GetList4().Add(stableIdModel36);
				}
			}
			map.Remove(item.GetStableIdModel().StableId);
		}
	}

	private static void AddEntryStableIdModelManager(StableIdModelManager stableIdModelManager, IReadOnlyList<SubEntry> items, SubEntry2 subEntry2, StableIdModel stableIdModel)
	{
		List<StableIdModel> list = new List<StableIdModel> { stableIdModel };
		HashSet<string> _set = ResolveString(subEntry2);
		if (_set.Count > 0)
		{
			list.AddRange((items ?? Array.Empty<SubEntry>()).Where((SubEntry subEntry20) => subEntry20 != null && (subEntry20.GetStableIdModel()?.IsUninstallable).GetValueOrDefault() && subEntry20.GetHashSet().Overlaps(_set)).Select((SubEntry subEntry55) => subEntry55.GetStableIdModel()));
		}
		foreach (StableIdModel stableIdModel152 in list.Where((StableIdModel stableIdModel56) => stableIdModel56?.IsUninstallable ?? false).GroupBy((StableIdModel stableIdModel57) => stableIdModel57.StableId, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, StableIdModel> grouping58) => grouping58.First()))
		{
			if (!stableIdModelManager.GetList4().Any((StableIdModel stableIdModel151) => string.Equals(stableIdModel151.StableId, stableIdModel152.StableId, StringComparison.OrdinalIgnoreCase)))
			{
				stableIdModelManager.GetList4().Add(stableIdModel152);
			}
		}
	}

	public static List<StableIdModelManager> ResolveStableIdModelManager2(IEnumerable<StableIdModelManager> items)
	{
		return (items ?? Enumerable.Empty<StableIdModelManager>()).OrderByDescending((StableIdModelManager stableIdModelM59) => stableIdModelM59.CreateUInt64()).ThenByDescending((StableIdModelManager stableIdModelM60) => stableIdModelM60.CreateInt64()).ThenByDescending((StableIdModelManager stableIdModelM61) => stableIdModelM61.CalculateValue())
			.ThenByDescending((StableIdModelManager stableIdModelM62) => stableIdModelM62.CreateInt32())
			.ThenBy((StableIdModelManager stableIdModelM63) => stableIdModelM63.GetStableIdModel().DisplayName, StringComparer.CurrentCultureIgnoreCase)
			.ToList();
	}

	public static StableIdModel ResolveStableIdModel(IEnumerable<StableIdModel> items, KindModel kindModel)
	{
		string text = ((kindModel == null) ? string.Empty : WindowsPathHelper.FormatText(kindModel.Path));
		return ResolveStableIdModelSubEntry(ResolveSubEntry(items), new string[1] { text });
	}

	public static bool IsValidKindModel(KindModel kindModel)
	{
		if (kindModel == null)
		{
			return true;
		}
		if (string.IsNullOrWhiteSpace(kindModel.Path))
		{
			ProcessMode kind = kindModel.Kind;
			if ((uint)kind <= 2u)
			{
				return true;
			}
			return false;
		}
		return BackgroundProcessSafetyHelper.Matches(kindModel);
	}

	private static List<SubEntry2> ResolveSubEntry2(IEnumerable<KindModel> items)
	{
		List<SubEntry2> list = new List<SubEntry2>();
		Dictionary<int, SubEntry2> dictionary = new Dictionary<int, SubEntry2>();
		Dictionary<string, SubEntry2> dictionary2 = new Dictionary<string, SubEntry2>(StringComparer.OrdinalIgnoreCase);
		foreach (KindModel item in items.Where((KindModel kindModel64) => !IsValidKindModel(kindModel64)).OrderBy(CalculateValueKindModel))
		{
			string text = ((item.Kind == ProcessMode.Service) ? FormatTextKindModel(item) : WindowsPathHelper.FormatText(item.Path));
			SubEntry2 subEntry = null;
			if (!string.IsNullOrWhiteSpace(text) && dictionary2.TryGetValue(text, out var value))
			{
				subEntry = value;
			}
			if (item.Kind == ProcessMode.Process && item.ProcessId.HasValue && dictionary.TryGetValue(item.ProcessId.Value, out var value2))
			{
				subEntry = ((subEntry == null) ? value2 : ResolveSubEntry22(subEntry, value2, list, dictionary, dictionary2));
			}
			if (subEntry == null)
			{
				subEntry = new SubEntry2();
				list.Add(subEntry);
			}
			subEntry.AddEntry(item, text);
			if (item.Kind == ProcessMode.Process && item.ProcessId.HasValue)
			{
				dictionary[item.ProcessId.Value] = subEntry;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				dictionary2[text] = subEntry;
			}
		}
		return list;
	}

	private static SubEntry2 ResolveSubEntry22(SubEntry2 subEntry2, SubEntry2 subEntry22, ICollection<SubEntry2> items, IDictionary<int, SubEntry2> map, IDictionary<string, SubEntry2> map2)
	{
		if (subEntry2 == subEntry22)
		{
			return subEntry2;
		}
		foreach (KindModel item in subEntry22.GetList())
		{
			subEntry2.AddEntry(item, WindowsPathHelper.FormatText(item.Path));
		}
		items.Remove(subEntry22);
		foreach (int item2 in subEntry2.GetHashSet())
		{
			map[item2] = subEntry2;
		}
		foreach (string item3 in subEntry2.GetHashSet2())
		{
			map2[item3] = subEntry2;
		}
		return subEntry2;
	}

	private static void CleanupResourcesSubEntry2(IEnumerable<SubEntry2> items, IEnumerable<KindModel> items2)
	{
		List<SubEntry2> list = items.ToList();
		foreach (KindModel item in items2.Where((KindModel kindModel65) => !IsValidKindModel(kindModel65)))
		{
			string text = FormatTextKindModel(item);
			if (!string.IsNullOrWhiteSpace(text))
			{
				(list.FirstOrDefault((SubEntry2 subEntry216) => subEntry216.GetHashSet2().Contains(text)) ?? ResolveSubEntry23(list, text))?.AddEntry(item, text);
			}
		}
	}

	private static void CleanupResources2(List<SubEntry2> items)
	{
		Dictionary<int, SubEntry2> dictionary = items.SelectMany((SubEntry2 subEntry266) => subEntry266.GetHashSet().Select((int value159) => new
		{
			processId = value159,
			cluster = subEntry266
		})).GroupBy(input67 => input67.processId).ToDictionary(grouping68 => grouping68.Key, grouping69 => grouping69.First().cluster);
		Dictionary<string, SubEntry2> map = items.SelectMany((SubEntry2 subEntry270) => subEntry270.GetHashSet2().Select((string value153) => new
		{
			path = value153,
			cluster = subEntry270
		})).GroupBy(input71 => input71.path, StringComparer.OrdinalIgnoreCase).ToDictionary(grouping72 => grouping72.Key, grouping73 => grouping73.First().cluster, StringComparer.OrdinalIgnoreCase);
		foreach (SubEntry2 item in items.ToList())
		{
			foreach (KindModel item2 in item.GetList().Where((KindModel kindModel74) => kindModel74.Kind == ProcessMode.Process).ToList())
			{
				if (item2.GetNullable().HasValue && dictionary.TryGetValue(item2.GetNullable().Value, out var value160) && value160 != item && Matches(item2.Path) == value160.GetList().Any((KindModel kindModel75) => Matches(kindModel75.Path)))
				{
					ResolveSubEntry22(value160, item, items, dictionary, map);
					break;
				}
			}
		}
	}

	private static void CleanupResources3(List<SubEntry2> items)
	{
		if (items == null || items.Count < 2)
		{
			return;
		}
		Dictionary<int, SubEntry2> map = items.SelectMany((SubEntry2 subEntry276) => subEntry276.GetHashSet().Select((int value171) => new
		{
			processId = value171,
			cluster = subEntry276
		})).GroupBy(input77 => input77.processId).ToDictionary(grouping78 => grouping78.Key, grouping79 => grouping79.First().cluster);
		Dictionary<string, SubEntry2> map2 = items.SelectMany((SubEntry2 subEntry280) => subEntry280.GetHashSet2().Select((string value175) => new
		{
			path = value175,
			cluster = subEntry280
		})).GroupBy(input81 => input81.path, StringComparer.OrdinalIgnoreCase).ToDictionary(grouping82 => grouping82.Key, grouping83 => grouping83.First().cluster, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, SubEntry2> dictionary = new Dictionary<string, SubEntry2>(StringComparer.OrdinalIgnoreCase);
		foreach (SubEntry2 item in items.ToList())
		{
			string text = FormatText(item);
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (dictionary.TryGetValue(text, out var value176) && value176 != item)
				{
					ResolveSubEntry22(value176, item, items, map, map2);
				}
				else
				{
					dictionary[text] = item;
				}
			}
		}
	}

	private static string FormatText(SubEntry2 subEntry2)
	{
		List<KindModel> list = subEntry2?.GetList().Where(IsValidKindModel2).Where((KindModel kindModel84) => !string.IsNullOrWhiteSpace(kindModel84.GetText()) && !string.IsNullOrWhiteSpace(kindModel84.GetText2()))
			.ToList();
		if (list != null && list.Count != 0)
		{
			List<string> list2 = list.SelectMany((KindModel kindModel85) => ResolveString3(kindModel85.GetText(), kindModel85.GetText2(), kindModel85.Name)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			if (list2.Count == 1)
			{
				return "family:" + list2[0];
			}
			List<string> list3 = list.Select((KindModel kindModel86) => new
			{
				Company = FormatTextString(kindModel86.GetText()),
				Product = FormatTextString(kindModel86.GetText2())
			}).Where(input87 => input87.Company.Length >= 4 && input87.Product.Length >= 4).Select(input88 => input88.Company + "|" + input88.Product)
				.Distinct(StringComparer.Ordinal)
				.ToList();
			if (list3.Count == 1 && CreateBoolean(list))
			{
				return "metadata:" + list3[0];
			}
			return string.Empty;
		}
		return string.Empty;
	}

	private static bool CreateBoolean(IEnumerable<KindModel> items)
	{
		return items.All((KindModel kindModel89) => WindowsPathHelper.Validate2(kindModel89.Path) && !string.Equals(FormatTextString(kindModel89.GetText()), "microsoftcorporation", StringComparison.Ordinal) && !FormatTextString(kindModel89.GetText()).Contains("windows"));
	}

	private static string FormatTextKindModel(KindModel kindModel)
	{
		string value = kindModel?.GetKeyModel4()?.CleanLaunchPath;
		if (string.IsNullOrWhiteSpace(value))
		{
			value = kindModel?.Path;
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			value = kindModel?.GetKeyModel4()?.Runs;
		}
		return WindowsPathHelper.FormatText(value);
	}

	private static SubEntry2 ResolveSubEntry23(IEnumerable<SubEntry2> items, string text)
	{
		string text2 = FormatText5(text);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return null;
		}
		List<SubEntry2> list = items.Where((SubEntry2 subEntry212) => subEntry212.GetHashSet3().Contains(text2)).Take(2).ToList();
		if (list.Count != 1)
		{
			return null;
		}
		return list[0];
	}

	private static StableIdModel ResolveStableIdModelSubEntry(IReadOnlyList<SubEntry> items, IEnumerable<string> items2)
	{
		StableIdModel stableIdModel = null;
		int num = -1;
		bool flag = false;
		foreach (string item in items2 ?? Enumerable.Empty<string>())
		{
			string value = WindowsPathHelper.FormatText(item);
			if (string.IsNullOrWhiteSpace(value))
			{
				continue;
			}
			string value2 = FormatText2(value);
			foreach (SubEntry item2 in items)
			{
				if (item2?.GetStableIdModel() == null)
				{
					continue;
				}
				foreach (PathItem item3 in item2.GetList())
				{
					if (!item3.GetFlag() && !string.IsNullOrWhiteSpace(item3.GetText()) && Matches3(value2, item3.GetText()))
					{
						int num2 = item3.GetNumber() + item3.GetText().Length;
						if (num2 > num)
						{
							stableIdModel = item2.GetStableIdModel();
							num = num2;
							flag = false;
						}
						else if (num2 == num && stableIdModel != null && !string.Equals(stableIdModel.StableId, item2.GetStableIdModel().StableId, StringComparison.OrdinalIgnoreCase))
						{
							flag = true;
						}
					}
				}
			}
		}
		if (!flag)
		{
			return stableIdModel;
		}
		return null;
	}

	private static StableIdModel ResolveStableIdModel2(IReadOnlyList<SubEntry> items, SubEntry2 subEntry2)
	{
		if (subEntry2 == null)
		{
			return null;
		}
		SubEntry3 subEntry157 = ResolveSubEntry3(subEntry2);
		var list = (items ?? Array.Empty<SubEntry>()).Where((SubEntry subEntry155) => subEntry155?.GetStableIdModel() != null && (subEntry155.GetStableIdModel().IsUninstallable || subEntry155.GetString().Intersect(subEntry157.GetString4(), StringComparer.OrdinalIgnoreCase).Any())).Select((SubEntry subEntry156) => new
		{
			App = subEntry156.GetStableIdModel(),
			Score = CalculateValue(subEntry156, subEntry157)
		}).Where(input90 => input90.Score >= 8)
			.OrderByDescending(input91 => input91.Score)
			.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		int count = list[0].Score;
		List<StableIdModel> list2 = list.Where(input157 => input157.Score == count).Select(input92 => input92.App).GroupBy((StableIdModel stableIdModel93) => stableIdModel93.StableId, StringComparer.OrdinalIgnoreCase)
			.Select((IGrouping<string, StableIdModel> grouping94) => grouping94.First())
			.Take(2)
			.ToList();
		if (list2.Count != 1)
		{
			return null;
		}
		return list2[0];
	}

	private static StableIdModel ResolveStableIdModel3(IEnumerable<StableIdModel> items, SubEntry2 subEntry2)
	{
		HashSet<string> _set = ResolveString(subEntry2);
		if (_set.Count == 0)
		{
			return null;
		}
		List<StableIdModel> list = (items ?? Enumerable.Empty<StableIdModel>()).Where((StableIdModel stableIdModel95) => stableIdModel95 != null).GroupBy((StableIdModel stableIdModel96) => stableIdModel96.StableId, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, StableIdModel> grouping97) => grouping97.First())
			.Where((StableIdModel stableIdModel121) => ResolveStringStableIdModel(stableIdModel121).Overlaps(_set))
			.Take(2)
			.ToList();
		if (list.Count != 1)
		{
			return null;
		}
		return list[0];
	}

	private static HashSet<string> ResolveString(SubEntry2 subEntry2)
	{
		HashSet<string> hashSet = new HashSet<string>(subEntry2.GetList().SelectMany((KindModel kindModel98) => IsAlphanumeric(kindModel98.Name)).Where(ContainsItem), StringComparer.OrdinalIgnoreCase);
		HashSet<string> other = new HashSet<string>(subEntry2.GetString().Select(WindowsPathHelper.FormatText).Where((string value99) => !string.IsNullOrWhiteSpace(value99))
			.Select((string value100) => Path.GetFileName(Path.GetDirectoryName(value100)?.TrimEnd('\\')))
			.SelectMany(IsAlphanumeric)
			.Where(ContainsItem), StringComparer.OrdinalIgnoreCase);
		hashSet.IntersectWith(other);
		return hashSet;
	}

	private static HashSet<string> ResolveStringStableIdModel(StableIdModel stableIdModel)
	{
		return new HashSet<string>(IsAlphanumeric(stableIdModel?.DisplayName).Concat(IsAlphanumeric(stableIdModel?.Publisher)).Concat(IsAlphanumeric(stableIdModel?.PackageName)).Concat(IsAlphanumeric(stableIdModel?.InstallLocation))
			.Where(ContainsItem), StringComparer.OrdinalIgnoreCase);
	}

	private static IEnumerable<string> IsAlphanumeric(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return Enumerable.Empty<string>();
		}
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in value)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
			}
			else if (stringBuilder.Length > 0)
			{
				list.Add(stringBuilder.ToString());
				stringBuilder.Clear();
			}
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	private static bool ContainsItem(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Length >= 5)
		{
			return !__set2.Contains(value);
		}
		return false;
	}

	private static SubEntry3 ResolveSubEntry3(SubEntry2 subEntry2)
	{
		SubEntry3 subEntry3 = new SubEntry3();
		subEntry3.SetString(subEntry2.GetList().SelectMany((KindModel kindModel101) => new string[2]
		{
			kindModel101.Name,
			kindModel101.GetKeyModel4()?.Name
		}).Select(FormatTextString)
			.Where((string value102) => value102.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray());
		subEntry3.SetString2(subEntry2.GetList().Where(IsValidKindModel2).Select((KindModel kindModel103) => FormatTextString(kindModel103.GetText()))
			.Where((string value104) => value104.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray());
		subEntry3.SetString3(subEntry2.GetList().Where(IsValidKindModel2).Select((KindModel kindModel105) => FormatTextString(kindModel105.GetText2()))
			.Where((string value106) => value106.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray());
		subEntry3.SetString4(subEntry2.GetList().Where(IsValidKindModel2).SelectMany((KindModel kindModel107) => ResolveString3(kindModel107.GetText(), kindModel107.GetText2(), kindModel107.Name))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToArray());
		subEntry3.SetString5(subEntry2.GetString().Select(WindowsPathHelper.FormatText).Where((string value108) => !string.IsNullOrWhiteSpace(value108))
			.Select((string value109) => Path.GetDirectoryName(value109)?.TrimEnd('\\'))
			.Where((string value110) => !string.IsNullOrWhiteSpace(value110))
			.Select(Path.GetFileName)
			.Select(FormatTextString)
			.Where((string value111) => value111.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray());
		subEntry3.SetString6(subEntry2.GetString().Select(WindowsPathHelper.FormatText).Where((string value112) => !string.IsNullOrWhiteSpace(value112))
			.SelectMany(ResolveString2)
			.Select(FormatTextString)
			.Where((string value113) => value113.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray());
		subEntry3.SetString7(subEntry2.GetString().Select(WindowsPathHelper.FormatText).Where((string value114) => !string.IsNullOrWhiteSpace(value114))
			.Select(Path.GetFileNameWithoutExtension)
			.Select(FormatTextString)
			.Where((string value115) => value115.Length > 0)
			.Distinct(StringComparer.Ordinal)
			.ToArray());
		return subEntry3;
	}

	private static int CalculateValue(SubEntry subEntry, SubEntry3 subEntry3)
	{
		string[] source = subEntry.GetHashSet().Select(FormatTextString).Concat(new string[1] { subEntry.GetText() })
			.Where((string value116) => value116.Length >= 4)
			.Distinct(StringComparer.Ordinal)
			.ToArray();
		int num = source.SelectMany((string value22) => subEntry3.GetString().Select((string value18) => CalculateValue2(value22, value18, 5, 2))).DefaultIfEmpty(0).Max();
		int num2 = source.SelectMany((string value23) => subEntry3.GetString5().Select((string value147) => CalculateValue2(value23, value147, 5, 3))).DefaultIfEmpty(0).Max();
		int num3 = source.SelectMany((string value24) => subEntry3.GetString7().Select((string value173) => CalculateValue2(value24, value173, 5, 2))).DefaultIfEmpty(0).Max();
		int num4 = ((subEntry.GetText2().Length >= 4) ? subEntry3.GetString6().Select((string value25) => CalculateValue2(subEntry.GetText2(), value25, 5, 0)).DefaultIfEmpty(0)
			.Max() : 0);
		int num5 = ((subEntry.GetText2().Length >= 4) ? subEntry3.GetString2().Select((string value26) => CalculateValue2(subEntry.GetText2(), value26, 5, 0)).DefaultIfEmpty(0)
			.Max() : 0);
		int num6 = ((subEntry.GetText().Length >= 4) ? subEntry3.GetString3().Select((string value27) => CalculateValue2(subEntry.GetText(), value27, 6, 0)).DefaultIfEmpty(0)
			.Max() : 0);
		int num7 = (subEntry.GetString().Intersect(subEntry3.GetString4(), StringComparer.OrdinalIgnoreCase).Any() ? 6 : 0);
		if (num == 0 && num3 == 0 && num6 == 0 && num7 == 0)
		{
			return 0;
		}
		if (new int[7] { num, num2, num3, num4, num5, num6, num7 }.Count((int value117) => value117 > 0) < 2)
		{
			return 0;
		}
		return num + num2 + num3 + num4 + num5 + num6 + num7;
	}

	private static IEnumerable<string> ResolveString2(string value)
	{
		string text = Path.GetDirectoryName(value)?.TrimEnd('\\');
		for (int i = 0; i < 3; i++)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				break;
			}
			yield return Path.GetFileName(text);
			text = Path.GetDirectoryName(text)?.TrimEnd('\\');
		}
	}

	private static int CalculateValueString(string value, string text, int count2, int count3)
	{
		string text2 = FormatTextString(text);
		return CalculateValue2(value, text2, count2, count3);
	}

	private static int CalculateValue2(string value, string text, int count2, int count3)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0;
		}
		if (string.Equals(value, text, StringComparison.Ordinal))
		{
			return count2;
		}
		if (!text.StartsWith(value, StringComparison.Ordinal))
		{
			return 0;
		}
		return count3;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return new string(value.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
	}

	private static IEnumerable<string> ResolveString3(string value, string text, string text2)
	{
		string text3 = FormatTextString(value);
		string text4 = FormatTextString(text);
		string text5 = FormatTextString(text2);
		if (text3.Contains("intel") && text4.Contains("innovationplatformframework"))
		{
			yield return "intel:innovationplatformframework";
		}
		if (text3.Contains("intel") && (text4.Contains("thunderbolt") || text4.Contains("tbtp2pshortcut") || text5.Contains("thunderbolt") || text5.Contains("tbtp2pshortcut")))
		{
			yield return "intel:thunderbolt";
		}
		if (text3.Contains("vmware") && (text4.Contains("vmware") || text5.Contains("vmnetdhcp") || text5.Contains("vmwregistrationservice") || text5.Contains("vmwareusbarbitrator")))
		{
			yield return "vmware:workstation";
		}
		if (text3.Contains("adobe") && (text4.Contains("ccxprocess") || text4.Contains("creativecloud") || text5.Contains("ccxprocess") || text5.Contains("creativecloud")))
		{
			yield return "adobe:creativecloud";
		}
	}

	private static bool IsValidKindModel2(KindModel kindModel)
	{
		ProcessMode? processMode = kindModel?.Kind;
		if (processMode.HasValue)
		{
			ProcessMode valueOrDefault = processMode.GetValueOrDefault();
			if ((uint)valueOrDefault <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	private static int CalculateValueKindModel(KindModel kindModel)
	{
		return (kindModel == null || kindModel.Kind != ProcessMode.Process) ? 1 : 0;
	}

	private static bool MatchesString(string value)
	{
		value = WindowsPathHelper.FormatTextString(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		foreach (string item in GetString())
		{
			string text = WindowsPathHelper.FormatTextString(item);
			if (!string.IsNullOrWhiteSpace(text) && !string.Equals(value, text, StringComparison.OrdinalIgnoreCase) && value.StartsWith(text.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
			{
				string[] array = value.Substring(text.TrimEnd('\\').Length).Trim('\\').Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
				return array.Length == 1 && ValidateString(array[0]);
			}
		}
		return false;
	}

	private static bool ValidateString(string value)
	{
		switch (value?.Trim().ToLowerInvariant())
		{
		case "amd":
		case "asus":
		case "adobe":
		case "intel":
		case "apple":
		case "google":
		case "nvidia":
		case "microsoft":
		case "common files":
			return true;
		default:
			return false;
		}
	}

	private static bool Matches2(string value)
	{
		if (MatchesString(value))
		{
			return true;
		}
		value = WindowsPathHelper.FormatTextString(value);
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(_name3))
		{
			string text = _name3.TrimEnd('\\');
			if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (!value.StartsWith(text + "\\", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return value.Substring(text.Length).Trim('\\').Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries)
				.Length <= 1;
		}
		return false;
	}

	private static bool Matches3(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (!text.EndsWith("\\", StringComparison.Ordinal))
			{
				text += "\\";
			}
			return value.StartsWith(text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool Validate2(string value, string text)
	{
		value = FormatText2(value);
		text = FormatText2(text);
		return Matches3(value, text);
	}

	private static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = WindowsPathHelper.FormatTextString(value);
		if (!string.IsNullOrWhiteSpace(_name2) && value.StartsWith(_name2.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
		{
			return "%ProgramFiles%" + value.Substring(_name2.TrimEnd('\\').Length);
		}
		if (!string.IsNullOrWhiteSpace(_name) && value.StartsWith(_name.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase))
		{
			return "%ProgramFiles%" + value.Substring(_name.TrimEnd('\\').Length);
		}
		return value;
	}

	private static IEnumerable<string> GetString()
	{
		yield return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
		yield return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
	}

	private static string FormatText3(string value)
	{
		value = WindowsPathHelper.FormatTextString(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value;
		for (int i = 0; i < 4; i++)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				break;
			}
			if (!MatchesString(text))
			{
				string fileName = Path.GetFileName(text.TrimEnd('\\'));
				if (__set.Contains(fileName ?? string.Empty))
				{
					string directoryName = Path.GetDirectoryName(text.TrimEnd('\\'));
					if (!string.IsNullOrWhiteSpace(directoryName) && !string.Equals(directoryName, text, StringComparison.OrdinalIgnoreCase))
					{
						text = directoryName;
						continue;
					}
					return text;
				}
				return text;
			}
			return text;
		}
		return text;
	}

	private static string FormatText4(string value)
	{
		value = WindowsPathHelper.FormatText(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		try
		{
			return Path.GetDirectoryName(value) ?? string.Empty;
		}
		catch
		{
			return string.Empty;
		}
	}

	private static string FormatText5(string value)
	{
		string value2 = FormatText3(FormatText4(value));
		if (!string.IsNullOrWhiteSpace(value2) && !MatchesString(value2))
		{
			return FormatText2(value2);
		}
		return string.Empty;
	}

	private static List<SubEntry> ResolveSubEntry(IEnumerable<StableIdModel> items)
	{
		return (items ?? Enumerable.Empty<StableIdModel>()).Where((StableIdModel stableIdModel118) => stableIdModel118 != null && !WindowsPathHelper.ValidateString(stableIdModel118.InstallLocation)).Select((StableIdModel stableIdModel119) => new SubEntry(stableIdModel119)).ToList();
	}

	private static IEnumerable<ProcessIdModel2> ResolveProcessIdModel2(IReadOnlyDictionary<int, List<ProcessIdModel2>> map, int count)
	{
		if (!map.TryGetValue(count, out var value))
		{
			return Enumerable.Empty<ProcessIdModel2>();
		}
		return value;
	}

	private static void AddEntry2(StableIdModelManager stableIdModelManager, KindModel kindModel)
	{
		if (kindModel != null && !stableIdModelManager.GetList().Any((KindModel kindModel161) => kindModel161.Kind == kindModel.Kind && kindModel161.ProcessId == kindModel.ProcessId && string.Equals(kindModel161.Path, kindModel.Path, StringComparison.OrdinalIgnoreCase) && string.Equals(kindModel161.Name, kindModel.Name, StringComparison.OrdinalIgnoreCase)))
		{
			stableIdModelManager.GetList().Add(kindModel);
		}
	}

	private static void AddEntry3(StableIdModelManager stableIdModelManager, ProcessIdModel2 processIdModel2)
	{
		if (processIdModel2 != null && !stableIdModelManager.GetList2().Any((ProcessIdModel2 processIdModel14) => processIdModel14.GetText() == processIdModel2.GetText() && processIdModel14.GetNumber() == processIdModel2.GetNumber() && processIdModel14.ProcessId == processIdModel2.ProcessId && processIdModel14.GetNullable() == processIdModel2.GetNullable()))
		{
			stableIdModelManager.GetList2().Add(processIdModel2);
		}
	}

	private static void AddEntry4(StableIdModelManager stableIdModelManager, KeyModel4 keyModel4)
	{
		if (keyModel4 != null && !string.IsNullOrWhiteSpace(keyModel4.Key) && !stableIdModelManager.GetList3().Any((KeyModel4 keyModel42) => string.Equals(keyModel42.Key, keyModel4.Key, StringComparison.OrdinalIgnoreCase)))
		{
			stableIdModelManager.GetList3().Add(keyModel4);
		}
	}

	private static StableIdModel ResolveStableIdModelKindModel(KindModel kindModel)
	{
		string text = WindowsPathHelper.FormatText(kindModel?.Path);
		if (!string.IsNullOrWhiteSpace(text) && (!WindowsPathHelper.Validate2(text) || !BackgroundProcessSafetyHelper.ContainsItem(text, kindModel?.GetText())))
		{
			string text2 = FormatText4(text);
			string displayName = ((!string.IsNullOrWhiteSpace(kindModel?.GetText2())) ? kindModel.GetText2() : ((!string.IsNullOrWhiteSpace(kindModel?.Name)) ? kindModel.Name : Path.GetFileNameWithoutExtension(text)));
			return new StableIdModel
			{
				Source = RegistryMode.Portable,
				StableId = "portable:" + text.ToLowerInvariant(),
				DisplayName = displayName,
				InstallLocation = (text2 ?? string.Empty),
				DisplayIcon = text
			};
		}
		return null;
	}
}
