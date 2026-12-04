using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;
using PIManagerX.Audio;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal static class HistoryHelper
{
	private enum Kind
	{

	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public SectionKeyModel SectionKeyModel;

		public bool IsEnabled;

		public List<SectionKeyModel> List;

		public List<SectionKeyModel> List2;
	}

	internal sealed class SubEntry
	{
		public Dictionary<CapturedAtModel, Dictionary<string, KindDto>> Cache;
	}

	internal sealed class SubEntry2
	{
		public Dictionary<CapturedAtModel, KindDto> Cache;
	}

	private static readonly (WindowsMode, string)[] _valueTupleArray = new(WindowsMode, string)[11]
	{
		(WindowsMode.Windows, "HistoryGroupWindows"),
		(WindowsMode.WindowsUpdates, "HistoryGroupWindowsUpdates"),
		(WindowsMode.Hardware, "HistoryGroupHardware"),
		(WindowsMode.Drivers, "HistoryGroupDrivers"),
		(WindowsMode.DeviceManagerMsi, "HistoryGroupDeviceManagerMsi"),
		(WindowsMode.Monitors, "HistoryGroupMonitors"),
		(WindowsMode.InstalledPrograms, "HistoryGroupPrograms"),
		(WindowsMode.RunningProcesses, "HistoryGroupProcesses"),
		(WindowsMode.Memory, "HistoryGroupMemory"),
		(WindowsMode.BackgroundActivity, "HistoryGroupBackgroundActivity"),
		(WindowsMode.Games, "HistoryGroupGames")
	};

	public static RowsModel2 ResolveRowsModel2(IEnumerable<CapturedAtModel> items)
	{
		List<CapturedAtModel> list = items.OrderBy((CapturedAtModel capturedAtMode31) => (!capturedAtMode31.IsCurrent) ? capturedAtMode31.CapturedAt : DateTime.MaxValue).Take(5).ToList();
		if (list.Count < 2)
		{
			throw new ArgumentException("At least two snapshot points are required.", "sourcePoints");
		}
		CapturedAtModel capturedAtModel = list.FirstOrDefault((CapturedAtModel capturedAtMode32) => capturedAtMode32.IsBaseline) ?? list[0];
		foreach (CapturedAtModel item2 in list)
		{
			item2.IsBaseline = item2 == capturedAtModel;
		}
		RowsModel2 rowsModel = new RowsModel2();
		rowsModel.SetList(list);
		RowsModel2 rowsModel2 = rowsModel;
		ApplyRowsModel2(rowsModel2, list);
		(WindowsMode, string)[] valueTupleArray = _valueTupleArray;
		for (int i = 0; i < valueTupleArray.Length; i++)
		{
			(WindowsMode, string) tuple = valueTupleArray[i];
			WindowsMode windowsMode = tuple.Item1;
			string item = tuple.Item2;
			string text = windowsMode.ToString();
			RowsModel2 rowsModel3 = rowsModel2;
			string text2 = text;
			string text3 = item;
			IReadOnlyList<CapturedAtModel> items2 = list;
			Func<CapturedAtModel, KindDto> selector = (CapturedAtModel capturedAtMode21) => (windowsMode != WindowsMode.Memory) ? ResolveKindDto4(capturedAtMode21, windowsMode) : ResolveKindDtoCapturedAtModel(capturedAtMode21);
			WindowsMode windowsMode2 = windowsMode;
			bool flag = ((windowsMode2 == WindowsMode.Drivers || windowsMode2 == WindowsMode.DeviceManagerMsi) ? true : false);
			AddEntry(rowsModel3, text2, text3, items2, selector, (Kind)0, !flag, (windowsMode == WindowsMode.BackgroundActivity) ? new Action<IReadOnlyList<KindDto>>(CleanupResources3) : null);
		}
		CleanupResourcesRowsModel2(rowsModel2, list);
		CleanupResources(rowsModel2, list);
		CleanupResources2(rowsModel2, list);
		return rowsModel2;
	}

	internal static List<SectionKeyModel> ResolveSectionKeyModel(IEnumerable<SectionKeyModel> items, bool flag)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.IsEnabled = flag;
		localClosure.List2 = new List<SectionKeyModel>();
		localClosure.SectionKeyModel = null;
		localClosure.List = new List<SectionKeyModel>();
		foreach (SectionKeyModel item in items ?? Enumerable.Empty<SectionKeyModel>())
		{
			if (item.IsHeader)
			{
				ResetState(ref localClosure);
				localClosure.SectionKeyModel = item;
			}
			else
			{
				localClosure.List.Add(item);
			}
		}
		ResetState(ref localClosure);
		return localClosure.List2;
	}

	internal static List<SectionKeyModel> ResolveSectionKeyModel2(IEnumerable<SectionKeyModel> items, int count)
	{
		if (count < 0)
		{
			return new List<SectionKeyModel>();
		}
		return (items ?? Enumerable.Empty<SectionKeyModel>()).Where((SectionKeyModel sectionKeyMode129) => !sectionKeyMode129.IsHeader && count < sectionKeyMode129.Values.Count && sectionKeyMode129.Values[count].GetDisplayValueKind2() == (DisplayValueKind2)1).ToList();
	}

	private static void ApplyRowsModel2(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		ApplyRowsModel23(rowsModel2, items);
		ApplyRowsModel24(rowsModel2, items, "BoosterX.Json", "HistoryGroupBoosterXOptimization", new AutorunsMode[1] { AutorunsMode.Json });
		AddEntry(rowsModel2, "BoosterX.MyTweaks", "HistoryGroupMyTweaks", items, (CapturedAtModel capturedAtMode34) => ResolveKindDto4(capturedAtMode34, WindowsMode.MyTweaks), (Kind)1, flag6: true, null);
		ApplyRowsModel24(rowsModel2, items, "BoosterX.Power", "powermgmtexp", new AutorunsMode[1] { AutorunsMode.Power });
		ApplyRowsModel27(rowsModel2, items);
		ApplyRowsModel25(rowsModel2, items);
		AddEntry(rowsModel2, "BoosterX.Features", "Features", items, (CapturedAtModel capturedAtMode35) => ResolveKindDto5(capturedAtMode35, (IReadOnlyCollection<AutorunsMode>)(object)new AutorunsMode[1] { AutorunsMode.Features }), (Kind)1, flag6: false, null);
		ApplyRowsModel24(rowsModel2, items, "BoosterX.Interrupts", "affinityexp", new AutorunsMode[1] { AutorunsMode.Affinity });
		ApplyRowsModel26(rowsModel2, items);
		ApplyRowsModel24(rowsModel2, items, "BoosterX.Devices", "Devices", new AutorunsMode[3]
		{
			AutorunsMode.DevicesMSI,
			AutorunsMode.DevicesDisabled,
			AutorunsMode.DevicesGroupDisabled
		});
		ApplyRowsModel22(rowsModel2, items);
	}

	private static void ApplyRowsModel22(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		if (!items.Select(ResolveKindDto6).ToList().All((KindDto kindDto36) => kindDto36.State == (State13)0 && kindDto36.Entries.Count == 0))
		{
			AddEntry(rowsModel2, "BoosterX.Audio", "AudioHistorySection", items, ResolveKindDto6, (Kind)0, flag6: true, null);
		}
	}

	private static void ApplyRowsModel23(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		if (!items.All((CapturedAtModel capturedAtMode37) => string.IsNullOrWhiteSpace(FormatText(capturedAtMode37))))
		{
			AddEntry(rowsModel2, "BoosterX.Version", "BoosterX", items, ResolveKindDto, (Kind)0, flag6: true, null);
		}
	}

	private static KindDto ResolveKindDto(CapturedAtModel capturedAtModel)
	{
		string value = FormatText(capturedAtModel);
		KindDto kindDto = new KindDto
		{
			Kind = WindowsMode.Windows,
			State = (string.IsNullOrWhiteSpace(value) ? ((State13)2) : ((State13)0))
		};
		if (!string.IsNullOrWhiteSpace(value))
		{
			kindDto.Entries.Add(new NameDto6
			{
				Id = "BoosterX.Version",
				Name = "AboutVersionLabel",
				Value = value
			});
		}
		return kindDto;
	}

	private static string FormatText(CapturedAtModel capturedAtModel)
	{
		string text;
		if (string.IsNullOrWhiteSpace(capturedAtModel.ProfileMeta?.Name))
		{
			SchemaVersionDto2 systemSnapshot = capturedAtModel.SystemSnapshot;
			if (systemSnapshot != null)
			{
				text = systemSnapshot.BoosterXVersion;
				if (text != null)
				{
					goto IL_0040;
				}
			}
			return string.Empty;
		}
		text = capturedAtModel.ProfileMeta.Name;
		goto IL_0040;
		IL_0040:
		return text;
	}

	private static void ApplyRowsModel24(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items, string text2, string text3, AutorunsMode[] autorunsModeArray)
	{
		if (items.Select((CapturedAtModel capturedAtMode17) => ResolveKindDto5(capturedAtMode17, (IReadOnlyCollection<AutorunsMode>)(object)autorunsModeArray)).ToList().All((KindDto kindDto38) => kindDto38.State == (State13)0 && kindDto38.Entries.Count == 0))
		{
			return;
		}
		Action<IReadOnlyList<KindDto>> callback = null;
		if (autorunsModeArray.Length == 1 && autorunsModeArray[0] == AutorunsMode.Json && items.Any((CapturedAtModel capturedAtMode39) => capturedAtMode39.IsCurrent))
		{
			callback = delegate(IReadOnlyList<KindDto> items18)
			{
				ApplyCapturedAtModel(items, items18);
			};
		}
		AddEntry(rowsModel2, text2, text3, items, (CapturedAtModel capturedAtMode19) => ResolveKindDto5(capturedAtMode19, (IReadOnlyCollection<AutorunsMode>)(object)autorunsModeArray), (Kind)1, flag6: true, callback);
	}

	private static void ApplyCapturedAtModel(IReadOnlyList<CapturedAtModel> items, IReadOnlyList<KindDto> items2)
	{
		int num = items.ToList().FindIndex((CapturedAtModel capturedAtMode40) => capturedAtMode40.IsCurrent);
		if (num < 0)
		{
			return;
		}
		KindDto kindDto = items2[num];
		if (kindDto != null)
		{
			int? num2 = kindDto.Entries?.Count;
			if ((num2.GetValueOrDefault() == 0) & num2.HasValue)
			{
				return;
			}
		}
		Dictionary<string, NameDto6> cache = items2[num].Entries.Where((NameDto6 nameDto641) => !string.IsNullOrWhiteSpace(nameDto641?.Id)).GroupBy((NameDto6 nameDto642) => nameDto642.Id, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, NameDto6> grouping43) => grouping43.Key, (IGrouping<string, NameDto6> grouping44) => grouping44.First(), StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < items2.Count; i++)
		{
			if (i == num || items2[i]?.Entries == null)
			{
				continue;
			}
			items2[i].Entries = items2[i].Entries.Where((NameDto6 nameDto6139) => !string.IsNullOrWhiteSpace(nameDto6139?.Id) && cache.ContainsKey(nameDto6139.Id)).GroupBy((NameDto6 nameDto645) => nameDto645.Id, StringComparer.OrdinalIgnoreCase).Select(delegate(IGrouping<string, NameDto6> grouping140)
			{
				NameDto6 nameDto6140 = cache[grouping140.Key];
				string text = FormatText17(nameDto6140.Fields ?? new Dictionary<string, string>(), "h", string.Empty);
				return grouping140.FirstOrDefault((NameDto6 nameDto6135) => string.Equals(FormatText17(nameDto6135.Fields ?? new Dictionary<string, string>(), "h", string.Empty), text, StringComparison.Ordinal)) ?? grouping140.First();
			})
				.ToList();
		}
	}

	private static void ApplyRowsModel25(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		string value;
		Dictionary<string, string> cache = items.SelectMany((CapturedAtModel capturedAtMode46) => ResolveKindDto4(capturedAtMode46, WindowsMode.Autoruns).Entries).Where((NameDto6 nameDto647) => nameDto647?.Fields != null && !string.IsNullOrWhiteSpace(nameDto647.Name) && nameDto647.Fields.TryGetValue("group", out value) && !string.IsNullOrWhiteSpace(value)).GroupBy((NameDto6 nameDto648) => CoreUtility2.NormalizeText(nameDto648.Name), StringComparer.OrdinalIgnoreCase)
			.Where((IGrouping<string, NameDto6> grouping49) => grouping49.Select((NameDto6 nameDto650) => nameDto650.Fields["group"]).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1)
			.ToDictionary((IGrouping<string, NameDto6> grouping51) => grouping51.Key, (IGrouping<string, NameDto6> grouping52) => grouping52.First().Fields["group"], StringComparer.OrdinalIgnoreCase);
		AddEntry(rowsModel2, "BoosterX.Autoruns", "autorunsexp", items, (CapturedAtModel capturedAtMode125) => ResolveKindDto8(capturedAtMode125, cache), (Kind)1, flag6: true, null);
	}

	private static void ApplyRowsModel26(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		AddEntry(rowsModel2, "BoosterX.Appx", "uwpappsexp", items, ResolveKindDto7, (Kind)1, flag6: true, null);
	}

	private static void ApplyRowsModel27(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		AddEntry(rowsModel2, "BoosterX.Services", "servicesexp", items, (CapturedAtModel capturedAtMode53) => ResolveKindDto9(capturedAtMode53, flag: false), (Kind)2, flag6: false, null);
	}

	private static void CleanupResources(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		string text2;
		string text3;
		foreach (string text in items.SelectMany(delegate(CapturedAtModel capturedAtMode54)
		{
			IEnumerable<TypeDto2> enumerable = capturedAtMode54.ProfileMeta?.Items;
			return enumerable ?? Enumerable.Empty<TypeDto2>();
		}).Where((TypeDto2 typeDto255) => typeDto255 != null && typeDto255.Type == AutorunsMode.NetworkAdapter && TryGetValueString(typeDto255.Name, out text2, out text3)).Select((TypeDto2 typeDto256) => ResolveValueTuple(typeDto256.Name).Item1)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.OrderBy((string value57) => value57, StringComparer.CurrentCultureIgnoreCase)
			.ToList())
		{
			AddEntry(rowsModel2, "BoosterX.Network:" + text, text, items, (CapturedAtModel capturedAtMode12) => ResolveKindDto10(capturedAtMode12, text), (Kind)0, flag6: false, null);
		}
	}

	private static void CleanupResourcesRowsModel2(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		SubEntry subEntry2 = new SubEntry();
		subEntry2.Cache = items.ToDictionary((CapturedAtModel capturedAtMode58) => capturedAtMode58, ResolveDictionary);
		using List<string>.Enumerator enumerator = subEntry2.Cache.Values.SelectMany((Dictionary<string, KindDto> map59) => map59.Keys).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy((string value60) => (!Matches(value60)) ? 1 : 0)
			.ThenBy((string value61) => value61, StringComparer.CurrentCultureIgnoreCase)
			.ToList()
			.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SubEntry subEntry = subEntry2;
			string text = enumerator.Current;
			AddEntry(rowsModel2, "BoosterX.Nvidia:" + text, "NVIDIA · " + FormatText23(Matches(text) ? "Base Profile" : text, "NVIDIA"), items, (CapturedAtModel capturedAtMode4) => (!subEntry.Cache[capturedAtMode4].TryGetValue(text, out var value62)) ? new KindDto
			{
				Kind = WindowsMode.Windows,
				State = ((capturedAtMode4.ProfileMeta == null) ? ((State13)2) : ((State13)0))
			} : value62, (Kind)0, flag6: false, null);
		}
	}

	private static bool Matches(string value)
	{
		if (!string.Equals(value, "Base Profile", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrWhiteSpace(value))
			{
				return value.IndexOf("_GLOBAL_DRIVER_PROFILE", StringComparison.OrdinalIgnoreCase) >= 0;
			}
			return false;
		}
		return true;
	}

	private static KindDto ResolveKindDtoCapturedAtModel(CapturedAtModel capturedAtModel)
	{
		KindDto kindDto = ResolveKindDto4(capturedAtModel, WindowsMode.Memory);
		KindDto kindDto2 = ResolveKindDto4(capturedAtModel, WindowsMode.PageFile);
		State13 state = ((kindDto.State == (State13)2 && kindDto2.State == (State13)2) ? ((State13)2) : ((kindDto.State == (State13)1 || kindDto2.State == (State13)1) ? ((State13)1) : ((State13)0)));
		return new KindDto
		{
			Kind = WindowsMode.Memory,
			State = state,
			Entries = kindDto.Entries.Concat(kindDto2.Entries).ToList()
		};
	}

	private static void CleanupResources2(RowsModel2 rowsModel2, IReadOnlyList<CapturedAtModel> items)
	{
		SubEntry2 subEntry3 = new SubEntry2();
		subEntry3.Cache = items.ToDictionary((CapturedAtModel capturedAtMode62) => capturedAtMode62, (CapturedAtModel capturedAtMode63) => ResolveKindDto4(capturedAtMode63, WindowsMode.BiosSettings));
		using List<string>.Enumerator enumerator = subEntry3.Cache.Values.SelectMany((KindDto kindDto64) => kindDto64.Entries).Select((NameDto6 nameDto665) => FormatText17(nameDto665.Fields ?? new Dictionary<string, string>(), "categoryRoot", "uncategorized")).Select((string value66) => (!string.IsNullOrWhiteSpace(value66)) ? value66 : "uncategorized")
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.OrderBy((string value67) => (!string.Equals(value67, "memory_dram", StringComparison.OrdinalIgnoreCase)) ? 1 : 0)
			.ThenBy((string value68) => value68, StringComparer.CurrentCultureIgnoreCase)
			.ToList()
			.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SubEntry2 subEntry2 = subEntry3;
			string text = enumerator.Current;
			List<KindDto> list = items.Select((CapturedAtModel capturedAtMode6) => ResolveKindDto2(subEntry2.Cache[capturedAtMode6], text)).ToList();
			CleanupResourcesKindDto(list);
			Dictionary<CapturedAtModel, KindDto> cache = items.Select((CapturedAtModel capturedAtMode23, int count23P1) => new
			{
				point = capturedAtMode23,
				section = list[count23P1]
			}).ToDictionary(input69 => input69.point, input70 => input70.section);
			string text2 = FormatText23("HistoryBiosCategory_" + text, NormalizeText2(text.Replace('_', ' ')));
			AddEntry(rowsModel2, "Bios:" + text, "BIOS · " + text2, items, (CapturedAtModel capturedAtMode24) => cache[capturedAtMode24], (Kind)0, flag6: false, null);
		}
	}

	private static KindDto ResolveKindDto2(KindDto kindDto, string text)
	{
		return new KindDto
		{
			Kind = WindowsMode.BiosSettings,
			State = kindDto.State,
			ErrorCode = kindDto.ErrorCode,
			Entries = kindDto.Entries.Where((NameDto6 nameDto628) => string.Equals(FormatText17(nameDto628.Fields ?? new Dictionary<string, string>(), "categoryRoot", "uncategorized"), text, StringComparison.OrdinalIgnoreCase)).Select(ResolveNameDto6).ToList()
		};
	}

	private static void CleanupResourcesKindDto(IReadOnlyList<KindDto> items)
	{
		HashSet<string> _set = items.SelectMany((KindDto kindDto71, int count71P1) => kindDto71.Entries.Select((NameDto6 nameDto6123) => new
		{
			StableId = nameDto6123.Id,
			Index = count71P1
		})).Where(input72 => !string.IsNullOrWhiteSpace(input72.StableId)).GroupBy(input73 => input73.StableId, StringComparer.OrdinalIgnoreCase)
			.Where(grouping74 => grouping74.Select(input75 => input75.Index).Distinct().Count() > 1)
			.Select(grouping76 => grouping76.Key)
			.ToHashSet(StringComparer.OrdinalIgnoreCase);
		foreach (var item in items.SelectMany((KindDto kindDto77, int count77P1) => kindDto77.Entries.Select((NameDto6 nameDto62) => new
		{
			Entry = nameDto62,
			Index = count77P1
		})).Where(input144 => !_set.Contains(input144.Entry.Id)).Select(input78 => new
		{
			Entry = input78.Entry,
			Index = input78.Index,
			Key = FormatText17(input78.Entry.Fields ?? new Dictionary<string, string>(), "fallbackKey", string.Empty)
		})
			.Where(input79 => !string.IsNullOrWhiteSpace(input79.Key))
			.GroupBy(input80 => input80.Key, StringComparer.OrdinalIgnoreCase))
		{
			if (item.GroupBy(input81 => input81.Index).Any(grouping82 => grouping82.Count() != 1))
			{
				continue;
			}
			foreach (var item2 in item)
			{
				item2.Entry.Id = "bios-fallback:" + item.Key;
			}
		}
	}

	private static void CleanupResources3(IReadOnlyList<KindDto> items)
	{
		foreach (var item in items.SelectMany((KindDto kindDto83, int count83P1) => kindDto83.Entries.Select((NameDto6 nameDto68) => new
		{
			Entry = nameDto68,
			Index = count83P1
		})).Select(input84 => new
		{
			Entry = input84.Entry,
			Index = input84.Index,
			Name = NormalizeText(input84.Entry.Name)
		}).Where(input85 => !string.IsNullOrWhiteSpace(input85.Name))
			.GroupBy(input86 => input86.Name, StringComparer.OrdinalIgnoreCase))
		{
			if (item.Select(input87 => input87.Index).Distinct().Count() < 2 || item.GroupBy(input88 => input88.Index).Any(grouping89 => grouping89.Count() != 1) || item.Select(input90 => input90.Entry.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() < 2)
			{
				continue;
			}
			foreach (var item2 in item)
			{
				item2.Entry.Id = "background-name:" + item.Key;
			}
		}
	}

	private static string NormalizeText(string value)
	{
		return Regex.Replace((value ?? string.Empty).Trim(), "\\s+", " ").ToLowerInvariant();
	}

	private static NameDto6 ResolveNameDto6(NameDto6 nameDto6)
	{
		return new NameDto6
		{
			Id = nameDto6.Id,
			Name = nameDto6.Name,
			Value = nameDto6.Value,
			Format = nameDto6.Format,
			Semantic = nameDto6.Semantic,
			Fields = ((nameDto6.Fields == null) ? null : new Dictionary<string, string>(nameDto6.Fields, StringComparer.OrdinalIgnoreCase))
		};
	}

	private static void AddEntry(RowsModel2 rowsModel2, string text, string text2, IReadOnlyList<CapturedAtModel> items, Func<CapturedAtModel, KindDto> selector, Kind kind, bool flag6, Action<IReadOnlyList<KindDto>> callback)
	{
		List<KindDto> list = items.Select(selector).ToList();
		if (callback != null)
		{
			list = list.Select(ResolveKindDto3).ToList();
			callback(list);
		}
		List<string> list2 = list.SelectMany(delegate(KindDto kindDto91)
		{
			IEnumerable<NameDto6> enumerable = kindDto91?.Entries;
			return enumerable ?? Enumerable.Empty<NameDto6>();
		}).Where((NameDto6 nameDto692) => !string.IsNullOrWhiteSpace(nameDto692.Id)).Select((NameDto6 nameDto693) => nameDto693.Id)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.OrderBy((string value120) => FormatTextKindDto(list, value120), StringComparer.CurrentCultureIgnoreCase)
			.ToList();
		if (list2.Count == 0)
		{
			return;
		}
		SectionKeyModel sectionKeyModel = new SectionKeyModel
		{
			SectionKey = text,
			Name = text2,
			Count = list2.Count,
			IsHeader = true,
			IsExpanded = flag6
		};
		rowsModel2.Rows.Add(sectionKeyModel);
		CapturedAtModel capturedAtModel = items.FirstOrDefault((CapturedAtModel capturedAtMode94) => capturedAtMode94.IsBaseline) ?? items[0];
		int index = 0;
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i] == capturedAtModel)
			{
				index = i;
				break;
			}
		}
		KindDto kindDto92 = list[index];
		int[] array = new int[items.Count];
		foreach (string text3 in list2)
		{
			SectionKeyModel sectionKeyModel2 = new SectionKeyModel
			{
				SectionKey = text,
				Name = FormatTextKindDto(list, text3),
				IconKey = FormatText20(list, text3, "iconKey")
			};
			NameDto6 nameDto694 = kindDto92?.Entries?.FirstOrDefault((NameDto6 nameDto614) => string.Equals(nameDto614.Id, text3, StringComparison.OrdinalIgnoreCase));
			for (int j = 0; j < list.Count; j++)
			{
				KindDto kindDto93 = list[j];
				NameDto6 nameDto695 = kindDto93?.Entries?.FirstOrDefault((NameDto6 nameDto615) => string.Equals(nameDto615.Id, text3, StringComparison.OrdinalIgnoreCase));
				DisplayValueModel displayValueModel = ResolveDisplayValueModel(kindDto93, nameDto695, kindDto92, nameDto694, items[j] == capturedAtModel, kind);
				sectionKeyModel2.Values.Add(displayValueModel);
				DisplayValueKind2 displayValueKind = displayValueModel.GetDisplayValueKind2();
				if ((uint)(displayValueKind - 1) <= 2u)
				{
					sectionKeyModel2.HasDifference = true;
					array[j]++;
					switch (displayValueModel.GetDisplayValueKind2())
					{
					case (DisplayValueKind2)1:
						rowsModel2.ChangedCount++;
						break;
					case (DisplayValueKind2)2:
					{
						int number = rowsModel2.GetNumber();
						rowsModel2.SetNumber(number + 1);
						break;
					}
					case (DisplayValueKind2)3:
					{
						int number = rowsModel2.GetNumber2();
						rowsModel2.SetNumberInt32(number + 1);
						break;
					}
					}
				}
			}
			rowsModel2.Rows.Add(sectionKeyModel2);
		}
		int[] array2 = array;
		for (int number = 0; number < array2.Length; number++)
		{
			int num = array2[number];
			sectionKeyModel.Values.Add(new DisplayValueModel
			{
				DisplayValue = ((num > 0) ? num.ToString(CultureInfo.CurrentCulture) : string.Empty)
			});
		}
		sectionKeyModel.HasDifference = rowsModel2.Rows.Any((SectionKeyModel sectionKeyMode121) => sectionKeyMode121.SectionKey == text && !sectionKeyMode121.IsHeader && sectionKeyMode121.HasDifference);
	}

	private static KindDto ResolveKindDto3(KindDto kindDto)
	{
		if (kindDto == null)
		{
			return null;
		}
		KindDto obj = new KindDto
		{
			Kind = kindDto.Kind,
			State = kindDto.State,
			ErrorCode = kindDto.ErrorCode
		};
		List<NameDto6> entries = kindDto.Entries;
		List<NameDto6> list;
		if (entries != null)
		{
			list = entries.Select(ResolveNameDto6).ToList();
			if (list != null)
			{
				goto IL_006a;
			}
		}
		list = new List<NameDto6>();
		goto IL_006a;
		IL_006a:
		obj.Entries = list;
		return obj;
	}

	private static DisplayValueModel ResolveDisplayValueModel(KindDto kindDto, NameDto6 nameDto6, KindDto kindDto2, NameDto6 nameDto62, bool flag4, Kind kind)
	{
		if (kindDto == null || kindDto.State == (State13)2)
		{
			DisplayValueModel displayValueModel = new DisplayValueModel();
			displayValueModel.DisplayValue = LocalizationService.GetString(string.Equals(kindDto?.ErrorCode, "disabled-by-user", StringComparison.OrdinalIgnoreCase) ? "HistoryCollectionDisabled" : "HistoryUnavailable");
			displayValueModel.SetDisplayValueKind2((DisplayValueKind2)4);
			return displayValueModel;
		}
		if (flag4)
		{
			DisplayValueModel displayValueModel2 = new DisplayValueModel();
			displayValueModel2.DisplayValue = FormatTextNameDto6(nameDto6, kind);
			displayValueModel2.ToolTip = FormatText12(nameDto6, kind);
			displayValueModel2.SetDisplayValueKind(nameDto6?.Semantic ?? ((DisplayValueKind)0));
			displayValueModel2.SetDisplayValueKind2((DisplayValueKind2)0);
			return displayValueModel2;
		}
		DisplayValueKind2 displayValueKind = ((kindDto2 == null || kindDto2.State == (State13)2) ? ((DisplayValueKind2)4) : ((nameDto62 == null && nameDto6 != null) ? ((DisplayValueKind2)2) : ((nameDto62 != null && nameDto6 == null) ? ((DisplayValueKind2)3) : ((nameDto62 != null && nameDto6 != null && !ContainsItem(nameDto62, nameDto6)) ? ((DisplayValueKind2)1) : ((DisplayValueKind2)0)))));
		DisplayValueModel displayValueModel3 = new DisplayValueModel();
		displayValueModel3.DisplayValue = FormatTextNameDto6(nameDto6, kind);
		displayValueModel3.ToolTip = FormatText12(nameDto6, kind);
		displayValueModel3.SetDisplayValueKind(nameDto6?.Semantic ?? ((DisplayValueKind)0));
		displayValueModel3.SetDisplayValueKind2(displayValueKind);
		return displayValueModel3;
	}

	private static bool ContainsItem(NameDto6 nameDto6, NameDto6 nameDto62)
	{
		if (!IsValidNameDto6(nameDto6) && !IsValidNameDto6(nameDto62))
		{
			if (!string.Equals(nameDto6.Format ?? string.Empty, nameDto62.Format ?? string.Empty, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (TryGetValue(nameDto6.Format, out var count) && ulong.TryParse(nameDto6.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && ulong.TryParse(nameDto62.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && ((result >= result2) ? (result - result2) : (result2 - result)) < count)
			{
				if (string.Equals(nameDto6.Format, "history.disk-space", StringComparison.OrdinalIgnoreCase))
				{
					return string.Equals(FormatText17(nameDto6.Fields ?? new Dictionary<string, string>(), "totalBytes", string.Empty), FormatText17(nameDto62.Fields ?? new Dictionary<string, string>(), "totalBytes", string.Empty), StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			if (!string.Equals(nameDto6.Value ?? string.Empty, nameDto62.Value ?? string.Empty, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (string.Equals(nameDto6.Format, "history.memory-timing-channel", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			Dictionary<string, string> dictionary = nameDto6.Fields ?? new Dictionary<string, string>();
			Dictionary<string, string> cache2 = nameDto62.Fields ?? new Dictionary<string, string>();
			if (dictionary.Count != cache2.Count)
			{
				return false;
			}
			string value2;
			return dictionary.All((KeyValuePair<string, string> keyValuePair142) => cache2.TryGetValue(keyValuePair142.Key, out value2) && string.Equals(keyValuePair142.Value ?? string.Empty, value2 ?? string.Empty, StringComparison.OrdinalIgnoreCase));
		}
		if (!string.Equals(nameDto6.Value ?? string.Empty, nameDto62.Value ?? string.Empty, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		Dictionary<string, string> dictionary2 = nameDto6.Fields ?? new Dictionary<string, string>();
		Dictionary<string, string> cache = nameDto62.Fields ?? new Dictionary<string, string>();
		bool num = dictionary2.ContainsKey("h") && dictionary2.ContainsKey("v");
		bool flag = cache.ContainsKey("h") && cache.ContainsKey("v");
		if (num && flag)
		{
			string value;
			if (dictionary2.Count == cache.Count)
			{
				return dictionary2.All((KeyValuePair<string, string> keyValuePair10) => cache.TryGetValue(keyValuePair10.Key, out value) && string.Equals(keyValuePair10.Value, value, StringComparison.Ordinal));
			}
			return false;
		}
		return true;
	}

	private static bool IsValidNameDto6(NameDto6 nameDto6)
	{
		if (nameDto6 == null)
		{
			return false;
		}
		return (nameDto6.Id?.StartsWith($"{AutorunsMode.Json}:", StringComparison.OrdinalIgnoreCase)).GetValueOrDefault();
	}

	private static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim();
		}
		return "—";
	}

	private static string FormatTextNameDto6(NameDto6 nameDto6, Kind kind)
	{
		string text = FormatText3(nameDto6);
		if (text != null)
		{
			return FormatTextString(text);
		}
		string text2 = FormatTextString(nameDto6?.Value);
		if (kind != 0 && !(text2 == "—"))
		{
			string text3 = text2.ToUpperInvariant();
			if (kind == (Kind)2)
			{
				return FormatText13(text2);
			}
			return text3 switch
			{
				"ON" => FormatText2("enabled", "Enabled"), 
				"OFF" => FormatText2("disabled", "Disabled"), 
				"BEST" => LocalizationService.GetString("bestest"), 
				"OPTIMAL" => LocalizationService.GetString("optimal"), 
				"ENABLED" => FormatText2("enabled", "Enabled"), 
				"DEFAULT" => LocalizationService.GetString("default"), 
				"DISABLED" => FormatText2("disabled", "Disabled"), 
				"UNAVAILABLE" => LocalizationService.GetString("HistoryUnavailable"), 
				_ => text2, 
			};
		}
		return text2;
	}

	private static string FormatText2(string value, string text)
	{
		string text2 = FormatText23(value, string.Empty);
		if (!string.Equals(text2, value, StringComparison.Ordinal))
		{
			return text2;
		}
		return text;
	}

	private static string FormatText3(NameDto6 nameDto6)
	{
		if (nameDto6 != null && !string.IsNullOrWhiteSpace(nameDto6.Format))
		{
			Dictionary<string, string> map = nameDto6.Fields ?? new Dictionary<string, string>();
			string text = FormatText17(map, "version", nameDto6.Value);
			int count = CalculateValue(map, "count", 1);
			return nameDto6.Format switch
			{
				"history.memory" => FormatText6(map, nameDto6.Value), 
				"history.hidden" => LocalizationService.GetString("HistoryHidden"), 
				"history.service" => FormatText18(new string[2]
				{
					FormatText14(FormatText17(map, "status", string.Empty)),
					FormatText13(FormatText17(map, "startType", nameDto6.Value))
				}), 
				"history.pagefile" => FormatText11(map), 
				"history.game-build" => FormatText19(LocalizationService.GetString("Build"), text), 
				"history.disk-space" => FormatText9(nameDto6.Value, FormatText17(map, "totalBytes", string.Empty)), 
				"history.memory-slots" => FormatText7(nameDto6.Value), 
				"history.game-version" => string.IsNullOrWhiteSpace(text) ? LocalizationService.GetString("Installed") : FormatText19(LocalizationService.GetString("Version"), text), 
				"history.memory-bytes" => FormatText8(nameDto6.Value), 
				"history.pagefile-mode" => FormatText10(nameDto6.Value), 
				"history.game-manifest" => FormatText19(LocalizationService.GetString("Manifest"), text), 
				"history.audio-endpoint" => FormatTextReadOnlyDictionary(map), 
				"history.running-service" => FormatText18(new string[2]
				{
					LocalizationService.GetString("Running"),
					FormatText13(FormatText17(map, "startType", nameDto6.Value))
				}), 
				"history.running-process" => FormatText15(LocalizationService.GetString("Running") + " ×" + count.ToString(CultureInfo.CurrentCulture), text), 
				"history.update-installed" => FormatText19(LocalizationService.GetString("Installed"), FormatText17(map, "installedOn", nameDto6.Value)), 
				"history.installed-program" => FormatText16(string.IsNullOrWhiteSpace(text) ? LocalizationService.GetString("Installed") : FormatText19(LocalizationService.GetString("Version"), text), count), 
				"history.background-activity" => string.Equals(nameDto6.Value, "ENABLED", StringComparison.OrdinalIgnoreCase) ? FormatText2("enabled", "Enabled") : FormatText2("disabled", "Disabled"), 
				"history.memory-timing-status" => LocalizationService.GetString(nameDto6.Value), 
				"history.memory-timing-channel" => string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("MemoryTimingsChannelFormat"), FormatText17(map, "controller", string.Empty), FormatText17(map, "channel", string.Empty)) + ": " + (string.IsNullOrEmpty(nameDto6.Value) ? LocalizationService.GetString("MemoryTimingsUnavailable") : nameDto6.Value), 
				_ => null, 
			};
		}
		return null;
	}

	private static string FormatTextReadOnlyDictionary(IReadOnlyDictionary<string, string> map)
	{
		string text = FormatText17(map, "state", string.Empty);
		string text2 = default(string);
		switch (text)
		{
		default:
			if (text == null)
			{
				UInt32Handler.RunAction();
			}
			else
			{
				text2 = text;
			}
			break;
		case "NotPresent":
			text2 = LocalizationService.GetString("AudioStateNotPresent");
			break;
		case "Unplugged":
			text2 = LocalizationService.GetString("AudioStateUnplugged");
			break;
		case "Disabled":
			text2 = LocalizationService.GetString("AudioStateDisabled");
			break;
		case "Active":
			text2 = LocalizationService.GetString("AudioStateActive");
			break;
		}
		string text3 = text2;
		string text4 = FormatText17(map, "volume", string.Empty);
		string text5 = (string.IsNullOrWhiteSpace(text4) ? string.Empty : (LocalizationService.GetString("AudioVolume") + ": " + text4 + "%"));
		string text6 = (string.Equals(FormatText17(map, "muted", string.Empty), bool.TrueString, StringComparison.OrdinalIgnoreCase) ? LocalizationService.GetString("AudioMute") : string.Empty);
		string text7 = FormatText17(map, "systemEffects", string.Empty);
		string text8 = (string.IsNullOrWhiteSpace(text7) ? string.Empty : (LocalizationService.GetString("AudioSystemEffects") + ": " + (string.Equals(text7, bool.TrueString, StringComparison.OrdinalIgnoreCase) ? LocalizationService.GetString("enabled") : LocalizationService.GetString("disabled"))));
		string text9 = FormatText5(FormatText17(map, "roles", string.Empty));
		string text10 = (string.IsNullOrWhiteSpace(text9) ? string.Empty : (LocalizationService.GetString("AudioDefaultRoles") + ": " + text9));
		return FormatText18(new string[6]
		{
			text3,
			text5,
			text6,
			FormatText4(map),
			text8,
			text10
		});
	}

	private static string FormatText4(IReadOnlyDictionary<string, string> map)
	{
		string s = FormatText17(map, "sampleRate", string.Empty);
		string text = FormatText17(map, "bits", string.Empty);
		string text2 = FormatText17(map, "channels", string.Empty);
		if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && !string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2))
		{
			return ((double)result / 1000.0).ToString("0.#", CultureInfo.CurrentCulture) + " kHz, " + text + "-bit, " + text2 + " ch, " + FormatText17(map, "formatType", "PCM");
		}
		return string.Empty;
	}

	private static string FormatText5(string value)
	{
		if (Enum.TryParse<AudioDefaultRole>(value, out var result) && result != 0)
		{
			List<string> list = new List<string>();
			if ((result & AudioDefaultRole.Console) != 0)
			{
				list.Add(LocalizationService.GetString("AudioRoleConsole"));
			}
			if ((result & AudioDefaultRole.Multimedia) != 0)
			{
				list.Add(LocalizationService.GetString("AudioRoleMultimedia"));
			}
			if ((result & AudioDefaultRole.Communications) != 0)
			{
				list.Add(LocalizationService.GetString("AudioRoleCommunications"));
			}
			return string.Join(", ", list);
		}
		return LocalizationService.GetString("AudioRoleNone");
	}

	private static string FormatText6(IReadOnlyDictionary<string, string> map, string text)
	{
		string text2 = FormatText17(map, "totalBytes", text);
		ulong result;
		string text3 = (ulong.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? FormatTextUInt64(result) : text2);
		int num = CalculateValue(map, "moduleCount", 0);
		string text4 = ((num > 0) ? (num.ToString(CultureInfo.CurrentCulture) + " " + LocalizationService.GetString("Modules")) : string.Empty);
		return FormatText18(new string[3]
		{
			text3,
			text4,
			FormatText17(map, "speeds", string.Empty)
		});
	}

	private static string FormatTextUInt64(ulong value)
	{
		double num = (double)value / 1024.0 / 1024.0 / 1024.0;
		if (!(num >= 1024.0))
		{
			return num.ToString("0.##", CultureInfo.CurrentCulture) + " GB";
		}
		return (num / 1024.0).ToString("0.##", CultureInfo.CurrentCulture) + " TB";
	}

	private static string FormatText7(string value)
	{
		return string.Join("; ", (value ?? string.Empty).Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(delegate(string value95)
		{
			string[] array = value95.Split('|');
			if (array.Length < 3)
			{
				return value95;
			}
			ulong result;
			string text = (ulong.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? FormatTextUInt64(result) : array[1]);
			string text2 = ((string.IsNullOrWhiteSpace(array[2]) || !(array[2] != "0")) ? string.Empty : (array[2] + " MHz"));
			return array[0] + ": " + FormatText18(new string[4]
			{
				text,
				text2,
				(array.Length > 3) ? array[3] : string.Empty,
				(array.Length > 4) ? array[4] : string.Empty
			});
		}));
	}

	private static string FormatText8(string value)
	{
		if (!ulong.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return value;
		}
		return ((double)result / 1024.0 / 1024.0 / 1024.0).ToString("0.0", CultureInfo.CurrentCulture) + " GB";
	}

	private static string FormatText9(string value, string text)
	{
		return FormatText18(new string[2]
		{
			LocalizationService.GetString("HistoryFree") + " " + FormatText8(value),
			LocalizationService.GetString("HistoryTotal") + " " + FormatText8(text)
		});
	}

	private static string FormatText10(string value)
	{
		return (value ?? string.Empty).Trim().ToUpperInvariant() switch
		{
			"DISABLED" => LocalizationService.GetString("disabled"), 
			"MANUAL" => LocalizationService.GetString("HistoryPageFileManual"), 
			"AUTO" => LocalizationService.GetString("HistoryPageFileAuto"), 
			_ => FormatTextString(value), 
		};
	}

	private static string FormatText11(IReadOnlyDictionary<string, string> map)
	{
		if (string.Equals(FormatText17(map, "automatic", string.Empty), bool.TrueString, StringComparison.OrdinalIgnoreCase))
		{
			return FormatText18(new string[2]
			{
				LocalizationService.GetString("HistoryPageFileAuto"),
				string.Equals(FormatText17(map, "exists", string.Empty), bool.TrueString, StringComparison.OrdinalIgnoreCase) ? LocalizationService.GetString("HistoryPageFileExists") : LocalizationService.GetString("HistoryPageFileMissing")
			});
		}
		return FormatText18(new string[3]
		{
			LocalizationService.GetString("HistoryPageFileMinimum") + " " + FormatText17(map, "minimumMiB", "0") + " MB",
			LocalizationService.GetString("HistoryPageFileMaximum") + " " + FormatText17(map, "maximumMiB", "0") + " MB",
			string.Equals(FormatText17(map, "exists", string.Empty), bool.TrueString, StringComparison.OrdinalIgnoreCase) ? LocalizationService.GetString("HistoryPageFileExists") : LocalizationService.GetString("HistoryPageFileMissing")
		});
	}

	private static string FormatText12(NameDto6 nameDto6, Kind kind)
	{
		if (nameDto6?.Format == "history.memory-timing-channel" && nameDto6.Fields != null)
		{
			return FormatTextNameDto6(nameDto6, kind) + Environment.NewLine + LocalizationService.GetString("MemoryTimingsSource") + ": " + FormatText17(nameDto6.Fields, "source", string.Empty) + Environment.NewLine + LocalizationService.GetString("MemoryTimingsCaptured") + ": " + FormatText17(nameDto6.Fields, "capturedUtc", string.Empty);
		}
		if (nameDto6?.Fields != null && nameDto6.Fields.TryGetValue("unclassifiedCount", out var value) && !string.IsNullOrWhiteSpace(value) && !(value == "0"))
		{
			return string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("HistoryUnclassifiedProcesses"), value);
		}
		return FormatTextNameDto6(nameDto6, kind);
	}

	private static bool TryGetValue(string value, out ulong count)
	{
		if (string.Equals(value, "history.memory-bytes", StringComparison.OrdinalIgnoreCase))
		{
			count = 268435456uL;
			return true;
		}
		if (string.Equals(value, "history.disk-space", StringComparison.OrdinalIgnoreCase))
		{
			count = 1073741824uL;
			return true;
		}
		count = 0uL;
		return false;
	}

	private static string FormatText13(string value)
	{
		return LocalizationService.GetString((value ?? string.Empty).Trim().ToUpperInvariant() switch
		{
			"0" => "Boot", 
			"1" => "System", 
			"2" => "Automatic", 
			"3" => "Manual", 
			"4" => "Disabled", 
			"BOOT" => "Boot", 
			"SYSTEM" => "System", 
			"MANUAL" => "Manual", 
			"DISABLED" => "Disabled", 
			"AUTOMATIC" => "Automatic", 
			_ => "Unknown", 
		});
	}

	private static string FormatText14(string value)
	{
		string text = (value ?? string.Empty).Trim().ToUpperInvariant();
		if (!(text == "RUNNING"))
		{
			if (!(text == "STOPPED"))
			{
				return string.Empty;
			}
			return LocalizationService.GetString("BackgroundActivityNotRunning");
		}
		return LocalizationService.GetString("Running");
	}

	private static string FormatText15(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			return FormatText18(new string[2]
			{
				value,
				LocalizationService.GetString("Version") + " " + text
			});
		}
		return value;
	}

	private static string FormatText16(string value, int count)
	{
		if (count <= 1)
		{
			return value;
		}
		return FormatText18(new string[2]
		{
			value,
			"×" + count.ToString(CultureInfo.CurrentCulture)
		});
	}

	private static int CalculateValue(IReadOnlyDictionary<string, string> map, string text, int count2)
	{
		if (map.TryGetValue(text, out var value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 0)
		{
			return result;
		}
		return count2;
	}

	private static string FormatText17(IReadOnlyDictionary<string, string> map, string text, string text2)
	{
		object obj;
		if (!map.TryGetValue(text, out var value))
		{
			obj = text2;
			if (obj == null)
			{
				return string.Empty;
			}
		}
		else
		{
			obj = value ?? string.Empty;
		}
		return (string)obj;
	}

	private static string FormatText18(string[] values)
	{
		return string.Join(" · ", values.Where((string value96) => !string.IsNullOrWhiteSpace(value96)));
	}

	private static string FormatText19(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			return value + " " + text;
		}
		return value;
	}

	private static string FormatTextKindDto(IEnumerable<KindDto> items, string text)
	{
		NameDto6 nameDto627 = items.SelectMany(delegate(KindDto kindDto97)
		{
			IEnumerable<NameDto6> enumerable = kindDto97?.Entries;
			return enumerable ?? Enumerable.Empty<NameDto6>();
		}).FirstOrDefault((NameDto6 nameDto626) => string.Equals(nameDto626.Id, text, StringComparison.OrdinalIgnoreCase));
		string text2;
		if (nameDto627 != null)
		{
			text2 = nameDto627.Name;
			if (text2 != null)
			{
				goto IL_0059;
			}
		}
		text2 = text;
		goto IL_0059;
		IL_0059:
		return text2;
	}

	private static string FormatText20(IEnumerable<KindDto> items, string text, string text2)
	{
		NameDto6 nameDto6132 = items.SelectMany(delegate(KindDto kindDto98)
		{
			IEnumerable<NameDto6> enumerable = kindDto98?.Entries;
			return enumerable ?? Enumerable.Empty<NameDto6>();
		}).FirstOrDefault((NameDto6 nameDto6131) => string.Equals(nameDto6131.Id, text, StringComparison.OrdinalIgnoreCase));
		string value = default(string);
		if (nameDto6132 == null || !(nameDto6132.Fields?.TryGetValue(text2, out value)).GetValueOrDefault())
		{
			return string.Empty;
		}
		return value;
	}

	private static KindDto ResolveKindDto4(CapturedAtModel capturedAtModel, WindowsMode windowsMode)
	{
		SchemaVersionDto2 systemSnapshot = capturedAtModel.SystemSnapshot;
		object obj;
		if (systemSnapshot != null)
		{
			List<KindDto> sections = systemSnapshot.Sections;
			if (sections != null)
			{
				obj = sections.FirstOrDefault((KindDto kindDto127) => kindDto127.Kind == windowsMode);
				if (obj != null)
				{
					goto IL_0053;
				}
			}
		}
		obj = new KindDto
		{
			Kind = windowsMode,
			State = (State13)2
		};
		goto IL_0053;
		IL_0053:
		return (KindDto)obj;
	}

	private static KindDto ResolveKindDto5(CapturedAtModel capturedAtModel, IReadOnlyCollection<AutorunsMode> items)
	{
		KindDto kindDto = new KindDto
		{
			Kind = WindowsMode.Windows,
			State = ((capturedAtModel.ProfileMeta == null) ? ((State13)2) : ((State13)0))
		};
		if (capturedAtModel.ProfileMeta?.Items != null)
		{
			foreach (TypeDto2 item in capturedAtModel.ProfileMeta.Items.Where((TypeDto2 typeDto2133) => typeDto2133 != null && items.Contains(typeDto2133.Type) && !string.IsNullOrWhiteSpace(typeDto2133.Name)).Where((TypeDto2 typeDto299) => typeDto299.Type != AutorunsMode.Affinity || !string.Equals(typeDto299.Name, "ThreadsCount", StringComparison.OrdinalIgnoreCase)).OrderBy((TypeDto2 typeDto2100) => typeDto2100.Type)
				.ThenBy((TypeDto2 typeDto2101) => typeDto2101.Name, StringComparer.CurrentCultureIgnoreCase))
			{
				string value = item.State ?? string.Empty;
				Dictionary<string, string> dictionary = null;
				if (item.Type == AutorunsMode.Power)
				{
					GuidModel2 guidModel = ResolveGuidModel2(value);
					if (!string.IsNullOrWhiteSpace(guidModel?.Name))
					{
						value = guidModel.Name;
					}
				}
				else
				{
					AutorunsMode type = item.Type;
					if (type - 7 <= AutorunsMode.Features)
					{
						value = ((bool.TryParse(value, out var result) && result) ? "ENABLED" : "DISABLED");
					}
					else if (item.Type == AutorunsMode.DevicesGroupDisabled)
					{
						value = ((bool.TryParse(value, out var result2) && result2) ? "DISABLED" : "ENABLED");
					}
					else if (item.Type == AutorunsMode.Json)
					{
						byte[] @byte = item.Byte;
						if (@byte != null && @byte.Length == 8)
						{
							byte[] byte2 = item.Byte2;
							if (byte2 != null && byte2.Length != 0)
							{
								dictionary = new Dictionary<string, string>
								{
									["h"] = Convert.ToBase64String(item.Byte),
									["v"] = Convert.ToBase64String(item.Byte2)
								};
								if (item.Name2 != null)
								{
									dictionary["c"] = item.Name2;
								}
							}
						}
					}
				}
				kindDto.Entries.Add(new NameDto6
				{
					Id = $"{item.Type}:{item.Name}",
					Name = item.Name,
					Value = value,
					Fields = dictionary,
					Format = ((item.Type == AutorunsMode.Json) ? "history.json-tweak" : null),
					Semantic = ResolveDisplayValueKind(value)
				});
			}
		}
		return kindDto;
	}

	private static KindDto ResolveKindDto6(CapturedAtModel capturedAtModel)
	{
		KindDto kindDto = new KindDto
		{
			Kind = WindowsMode.Windows,
			State = ((capturedAtModel.ProfileMeta == null) ? ((State13)2) : ((State13)0))
		};
		if (capturedAtModel.ProfileMeta?.Items == null)
		{
			return kindDto;
		}
		foreach (TypeDto2 item in capturedAtModel.ProfileMeta.Items.Where((TypeDto2 typeDto2102) => typeDto2102 != null && typeDto2102.Type == AutorunsMode.Audio).OrderBy((TypeDto2 typeDto2103) => typeDto2103.Name, StringComparer.OrdinalIgnoreCase))
		{
			try
			{
				EndpointIdModel endpointIdModel = JsonConvert.DeserializeObject<EndpointIdModel>(item.State ?? string.Empty);
				AudioFormatInfo deviceFormat;
				string value;
				List<NameDto6> entries;
				NameDto6 obj;
				Dictionary<string, string> obj2;
				string text2;
				bool? muted;
				if (endpointIdModel != null && !string.IsNullOrWhiteSpace(endpointIdModel.EndpointId ?? item.Name))
				{
					string text = endpointIdModel.EndpointId ?? item.Name;
					deviceFormat = endpointIdModel.DeviceFormat;
					value = ((deviceFormat == null) ? string.Empty : string.Join("|", deviceFormat.SampleRate.ToString(CultureInfo.InvariantCulture), deviceFormat.BitsPerSample.ToString(CultureInfo.InvariantCulture), deviceFormat.ValidBitsPerSample.ToString(CultureInfo.InvariantCulture), deviceFormat.Channels.ToString(CultureInfo.InvariantCulture), deviceFormat.ChannelMask.ToString(CultureInfo.InvariantCulture), deviceFormat.SubFormat.ToString("D")));
					entries = kindDto.Entries;
					obj = new NameDto6
					{
						Id = $"{AutorunsMode.Audio}:{text}",
						Name = (string.IsNullOrWhiteSpace(endpointIdModel.FriendlyName) ? text : endpointIdModel.FriendlyName),
						Value = text,
						Format = "history.audio-endpoint"
					};
					obj2 = new Dictionary<string, string>
					{
						["iconKey"] = ((endpointIdModel.Flow == AudioDataFlow.Capture) ? "Microphone" : "VolumeHigh"),
						["state"] = FormatTextAudioEndpointState(endpointIdModel.State),
						["roles"] = endpointIdModel.DefaultRoles.ToString(),
						["volume"] = (endpointIdModel.VolumeScalar.HasValue ? (endpointIdModel.VolumeScalar.Value * 100f).ToString("0.##", CultureInfo.InvariantCulture) : string.Empty)
					};
					muted = endpointIdModel.Muted;
					if (muted.HasValue)
					{
						text2 = muted.GetValueOrDefault().ToString();
						if (text2 != null)
						{
							goto IL_02c9;
						}
					}
					text2 = string.Empty;
					goto IL_02c9;
				}
				kindDto.State = (State13)1;
				goto end_IL_00a1;
				IL_02c9:
				obj2["muted"] = text2;
				muted = endpointIdModel.SystemEffectsEnabled;
				string text3;
				if (muted.HasValue)
				{
					text3 = muted.GetValueOrDefault().ToString();
					if (text3 != null)
					{
						goto IL_0301;
					}
				}
				text3 = string.Empty;
				goto IL_0301;
				IL_03a4:
				string text4;
				obj2["channels"] = (string)text4;
				obj2["formatType"] = ((deviceFormat?.SubFormat == new Guid("00000003-0000-0010-8000-00AA00389B71")) ? "Float" : "PCM");
				obj.Fields = obj2;
				entries.Add(obj);
				goto end_IL_00a1;
				IL_033c:
				string text5;
				obj2["sampleRate"] = (string)text5;
				obj2["bits"] = ((deviceFormat == null) ? string.Empty : ((deviceFormat.ValidBitsPerSample > 0) ? deviceFormat.ValidBitsPerSample : deviceFormat.BitsPerSample).ToString(CultureInfo.InvariantCulture));
				if (deviceFormat != null)
				{
					text4 = deviceFormat.Channels.ToString(CultureInfo.InvariantCulture);
					if (text4 != null)
					{
						goto IL_03a4;
					}
				}
				text4 = string.Empty;
				goto IL_03a4;
				IL_0301:
				obj2["systemEffects"] = text3;
				obj2["format"] = value;
				if (deviceFormat != null)
				{
					text5 = deviceFormat.SampleRate.ToString(CultureInfo.InvariantCulture);
					if (text5 != null)
					{
						goto IL_033c;
					}
				}
				text5 = string.Empty;
				goto IL_033c;
				end_IL_00a1:;
			}
			catch (BoosterXException3)
			{
				kindDto.State = (State13)1;
			}
		}
		return kindDto;
	}

	private static string FormatTextAudioEndpointState(AudioEndpointState audioEndpointState)
	{
		if ((audioEndpointState & AudioEndpointState.Active) != 0)
		{
			return "Active";
		}
		if ((audioEndpointState & AudioEndpointState.Disabled) != 0)
		{
			return "Disabled";
		}
		if ((audioEndpointState & AudioEndpointState.Unplugged) != 0)
		{
			return "Unplugged";
		}
		if ((audioEndpointState & AudioEndpointState.NotPresent) != 0)
		{
			return "NotPresent";
		}
		return audioEndpointState.ToString();
	}

	private static KindDto ResolveKindDto7(CapturedAtModel capturedAtModel)
	{
		KindDto kindDto = new KindDto
		{
			Kind = WindowsMode.InstalledPrograms,
			State = ((capturedAtModel.ProfileMeta == null) ? ((State13)2) : ((State13)0))
		};
		List<NameDto6> source = ResolveKindDto4(capturedAtModel, WindowsMode.InstalledPrograms).Entries.Where((NameDto6 nameDto6104) => string.Equals(FormatText17(nameDto6104.Fields ?? new Dictionary<string, string>(), "source", string.Empty), "UWP", StringComparison.OrdinalIgnoreCase)).ToList();
		IEnumerable<TypeDto2> enumerable = capturedAtModel.ProfileMeta?.Items;
		foreach (TypeDto2 item in enumerable ?? Enumerable.Empty<TypeDto2>())
		{
			string text;
			NameDto6 nameDto6138;
			List<NameDto6> entries;
			NameDto6 nameDto6139;
			string text2;
			if (item != null && item.Type == AutorunsMode.APPX)
			{
				text = item.State ?? string.Empty;
				nameDto6138 = source.FirstOrDefault((NameDto6 nameDto6137) => string.Equals(nameDto6137.Name, text, StringComparison.OrdinalIgnoreCase) || string.Equals(FormatText17(nameDto6137.Fields ?? new Dictionary<string, string>(), "packageName", string.Empty), text, StringComparison.OrdinalIgnoreCase));
				entries = kindDto.Entries;
				nameDto6139 = new NameDto6();
				if (nameDto6138 != null)
				{
					text2 = nameDto6138.Id;
					if (text2 != null)
					{
						goto IL_00fc;
					}
				}
				text2 = "appx:" + NormalizeTextString(text);
				goto IL_00fc;
			}
			if (item != null && item.Type == AutorunsMode.APPXCustom && !string.IsNullOrWhiteSpace(item.Name))
			{
				kindDto.Entries.Add(new NameDto6
				{
					Id = "appx-custom:" + NormalizeTextString(item.Name),
					Name = item.Name,
					Value = (item.State ?? string.Empty),
					Semantic = ResolveDisplayValueKind(item.State)
				});
			}
			continue;
			IL_0154:
			object dictionary;
			Dictionary<string, string> dictionary2;
			((Dictionary<string, string>)dictionary)["iconKey"] = FormatText17((IReadOnlyDictionary<string, string>)dictionary2, "iconKey", string.Empty);
			nameDto6139.Fields = (Dictionary<string, string>)dictionary;
			entries.Add(nameDto6139);
			continue;
			IL_00fc:
			nameDto6139.Id = text2;
			nameDto6139.Name = (string.IsNullOrWhiteSpace(nameDto6138?.Name) ? text : nameDto6138.Name);
			nameDto6139.Value = "ENABLED";
			dictionary = new Dictionary<string, string>();
			if (nameDto6138 != null)
			{
				dictionary2 = nameDto6138.Fields;
				if (dictionary2 != null)
				{
					goto IL_0154;
				}
			}
			dictionary2 = new Dictionary<string, string>();
			goto IL_0154;
		}
		return kindDto;
	}

	private static string NormalizeTextString(string value)
	{
		return Regex.Replace((value ?? string.Empty).Trim().ToLowerInvariant(), "[^a-z0-9._-]+", "-");
	}

	private static GuidModel2 ResolveGuidModel2(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value[0] == '{')
		{
			try
			{
				return JsonConvert.DeserializeObject<GuidModel2>(value);
			}
			catch (BoosterXException3 exception)
			{
				AppLogger.WarnString("[History] Failed to format power profile for comparison", exception);
				return null;
			}
		}
		return null;
	}

	private static KindDto ResolveKindDto8(CapturedAtModel capturedAtModel, IReadOnlyDictionary<string, string> map)
	{
		KindDto kindDto = ResolveKindDto4(capturedAtModel, WindowsMode.Autoruns);
		if (kindDto.State != (State13)2)
		{
			return new KindDto
			{
				Kind = kindDto.Kind,
				State = kindDto.State,
				ErrorCode = kindDto.ErrorCode,
				Entries = ResolveNameDto62(kindDto.Entries)
			};
		}
		KindDto kindDto2 = ResolveKindDto5(capturedAtModel, (IReadOnlyCollection<AutorunsMode>)(object)new AutorunsMode[1]);
		foreach (NameDto6 entry in kindDto2.Entries)
		{
			entry.Name = CoreUtility2.NormalizeText(entry.Name);
			map.TryGetValue(entry.Name, out var value);
			bool flag = string.Equals(value, "Task", StringComparison.OrdinalIgnoreCase);
			if (bool.TryParse(entry.Value, out var result))
			{
				bool flag2 = (flag ? (!result) : result);
				entry.Value = (flag2 ? "DISABLED" : "ENABLED");
			}
			entry.Id = CoreUtility2.FormatText(value, entry.Name);
			if (!string.IsNullOrWhiteSpace(value))
			{
				entry.Fields = new Dictionary<string, string> { ["group"] = value };
			}
		}
		kindDto2.Entries = ResolveNameDto62(kindDto2.Entries);
		return kindDto2;
	}

	private static List<NameDto6> ResolveNameDto62(IEnumerable<NameDto6> items)
	{
		return (items ?? Enumerable.Empty<NameDto6>()).Where((NameDto6 nameDto6105) => nameDto6105 != null).Select(delegate(NameDto6 nameDto6106)
		{
			Dictionary<string, string> dictionary = ((nameDto6106.Fields == null) ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) : new Dictionary<string, string>(nameDto6106.Fields, StringComparer.OrdinalIgnoreCase));
			string value = FormatText17(dictionary, "group", string.Empty);
			string text = CoreUtility2.NormalizeText(nameDto6106.Name);
			return new NameDto6
			{
				Id = CoreUtility2.FormatText(value, text),
				Name = text,
				Value = nameDto6106.Value,
				Fields = dictionary
			};
		}).Where((NameDto6 nameDto6107) => !string.IsNullOrWhiteSpace(nameDto6107.Name))
			.GroupBy((NameDto6 nameDto6108) => nameDto6108.Id, StringComparer.OrdinalIgnoreCase)
			.Select(delegate(IGrouping<string, NameDto6> grouping109)
			{
				List<NameDto6> list = grouping109.ToList();
				NameDto6 nameDto6112 = list[0];
				nameDto6112.Value = ((list.Select((NameDto6 nameDto6110) => nameDto6110.Value).Distinct(StringComparer.OrdinalIgnoreCase).Count() == 1) ? nameDto6112.Value : "MIXED");
				nameDto6112.Fields["count"] = list.Sum((NameDto6 nameDto6111) => CalculateValue(nameDto6111.Fields, "count", 1)).ToString(CultureInfo.InvariantCulture);
				return nameDto6112;
			})
			.ToList();
	}

	private static KindDto ResolveKindDto9(CapturedAtModel capturedAtModel, bool flag)
	{
		KindDto kindDto = ResolveKindDto5(capturedAtModel, (IReadOnlyCollection<AutorunsMode>)(object)new AutorunsMode[1] { AutorunsMode.Service });
		KindDto kindDto2 = ResolveKindDto4(capturedAtModel, WindowsMode.RunningServices);
		KindDto kindDto3 = new KindDto
		{
			Kind = WindowsMode.Windows,
			State = kindDto.State
		};
		Dictionary<string, NameDto6> dictionary = (kindDto2.Entries ?? new List<NameDto6>()).Where((NameDto6 nameDto6112) => !string.IsNullOrWhiteSpace(nameDto6112.Id)).GroupBy((NameDto6 nameDto6113) => FormatText21(nameDto6113.Id, nameDto6113.Name), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, NameDto6> grouping114) => grouping114.Key, (IGrouping<string, NameDto6> grouping115) => grouping115.First(), StringComparer.OrdinalIgnoreCase);
		foreach (NameDto6 item in kindDto.Entries.GroupBy((NameDto6 nameDto6116) => FormatText21(nameDto6116.Id, nameDto6116.Name), StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, NameDto6> grouping117) => grouping117.First()))
		{
			string text = FormatText21(item.Id, item.Name);
			dictionary.TryGetValue(text, out var value);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string> { ["startType"] = item.Value ?? string.Empty };
			if (flag)
			{
				dictionary2["status"] = ((value == null) ? "stopped" : "running");
			}
			kindDto3.Entries.Add(new NameDto6
			{
				Id = text,
				Name = FormatText22(string.IsNullOrWhiteSpace(value?.Name) ? item.Name : value.Name),
				Value = item.Value,
				Format = "history.service",
				Fields = dictionary2
			});
			dictionary.Remove(text);
		}
		foreach (NameDto6 value3 in dictionary.Values)
		{
			string value2 = FormatText17(value3.Fields ?? new Dictionary<string, string>(), "startType", value3.Value);
			Dictionary<string, string> dictionary3 = new Dictionary<string, string> { ["startType"] = value2 };
			if (flag)
			{
				dictionary3["status"] = "running";
			}
			kindDto3.Entries.Add(new NameDto6
			{
				Id = FormatText21(value3.Id, value3.Name),
				Name = FormatText22(value3.Name),
				Value = value2,
				Format = "history.service",
				Fields = dictionary3
			});
		}
		if (kindDto.State == (State13)2 && kindDto2.State != (State13)2)
		{
			kindDto3.State = kindDto2.State;
		}
		else if (kindDto.State == (State13)1 || kindDto2.State == (State13)1)
		{
			kindDto3.State = (State13)1;
		}
		kindDto3.Entries = kindDto3.Entries.OrderBy((NameDto6 nameDto6118) => nameDto6118.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
		return kindDto3;
	}

	private static string FormatText21(string value, string text)
	{
		string value2 = ((value == null || value.IndexOf(':') < 0) ? text : value.Substring(value.IndexOf(':') + 1));
		return "service:" + FormatText22(value2).ToLowerInvariant();
	}

	private static string FormatText22(string value)
	{
		string text = SvchostService.MatchPattern(value);
		string text2;
		if (text != null)
		{
			text2 = text.Trim();
			if (text2 != null)
			{
				goto IL_001b;
			}
		}
		text2 = string.Empty;
		goto IL_001b;
		IL_001b:
		return text2;
	}

	private static KindDto ResolveKindDto10(CapturedAtModel capturedAtModel, string text)
	{
		KindDto kindDto = new KindDto
		{
			Kind = WindowsMode.Windows,
			State = ((capturedAtModel.ProfileMeta == null) ? ((State13)2) : ((State13)0))
		};
		IEnumerable<TypeDto2> enumerable = capturedAtModel.ProfileMeta?.Items;
		foreach (TypeDto2 item in enumerable ?? Enumerable.Empty<TypeDto2>())
		{
			if (item != null && item.Type == AutorunsMode.NetworkAdapter && TryGetValueString(item.Name, out var text2, out var text3) && string.Equals(text2, text, StringComparison.OrdinalIgnoreCase))
			{
				kindDto.Entries.Add(new NameDto6
				{
					Id = "network-setting:" + text3,
					Name = NormalizeText2(text3),
					Value = (item.State ?? string.Empty),
					Fields = new Dictionary<string, string> { ["iconKey"] = text3 }
				});
			}
		}
		return kindDto;
	}

	private static bool TryGetValueString(string value, out string text, out string text2)
	{
		(text, text2) = ResolveValueTuple(value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return !string.IsNullOrWhiteSpace(text2);
		}
		return false;
	}

	private static (string, string) ResolveValueTuple(string value)
	{
		int num = value?.LastIndexOf('|') ?? (-1);
		if (num > 0 && num < value.Length - 1)
		{
			return (value.Substring(0, num).Trim(), value.Substring(num + 1).Trim());
		}
		return (string.Empty, string.Empty);
	}

	private static string NormalizeText2(string value)
	{
		string text = FormatText23(value, string.Empty);
		if (!string.Equals(text, value, StringComparison.Ordinal))
		{
			return text;
		}
		return Regex.Replace(Regex.Replace(value ?? string.Empty, "([A-Z]+)([A-Z][a-z])", "$1 $2"), "([a-z0-9])([A-Z])", "$1 $2");
	}

	private static string FormatText23(string value, string text)
	{
		string @string = LocalizationService.GetString(value);
		if (!string.IsNullOrWhiteSpace(@string))
		{
			return @string;
		}
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return text ?? string.Empty;
	}

	private static DisplayValueKind ResolveDisplayValueKind(string value)
	{
		string text = (value ?? string.Empty).Trim().ToUpperInvariant();
		if ((text == "BEST" || text == "OPTIMAL") ? true : false)
		{
			return (DisplayValueKind)1;
		}
		if ((text == "BAD" || text == "WORST") ? true : false)
		{
			return (DisplayValueKind)2;
		}
		return (DisplayValueKind)0;
	}

	private static Dictionary<string, KindDto> ResolveDictionary(CapturedAtModel capturedAtModel)
	{
		Dictionary<string, KindDto> dictionary = new Dictionary<string, KindDto>(StringComparer.OrdinalIgnoreCase);
		byte[] nvidiaProfile = capturedAtModel.NvidiaProfile;
		if (nvidiaProfile != null && nvidiaProfile.Length != 0)
		{
			try
			{
				MemoryStream memoryStream = new MemoryStream(ByteHelper3.ResolveByte2(nvidiaProfile.ResolveByte(2)));
				try
				{
					BinaryReader binaryReader = new BinaryReader(memoryStream);
					try
					{
						while (memoryStream.Position < memoryStream.Length)
						{
							string key = binaryReader.ReadString();
							int num = binaryReader.ReadInt32();
							for (int i = 0; i < num; i++)
							{
								binaryReader.ReadString();
							}
							int num2 = binaryReader.ReadInt32();
							if (!dictionary.TryGetValue(key, out var value))
							{
								value = (dictionary[key] = new KindDto
								{
									Kind = WindowsMode.Windows,
									State = (State13)0
								});
							}
							for (int j = 0; j < num2; j++)
							{
								string value2 = binaryReader.ReadString();
								uint num3 = binaryReader.ReadUInt32();
								string value3 = binaryReader.ReadString();
								binaryReader.ReadByte();
								value.Entries.Add(new NameDto6
								{
									Id = $"NVIDIA:{num3:X8}",
									Name = FormatText23(value2, $"0x{num3:X8}"),
									Value = value3
								});
							}
						}
					}
					finally
					{
						((IDisposable)binaryReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[History] Failed to parse NVIDIA snapshot for comparison", exception);
				foreach (KindDto value4 in dictionary.Values)
				{
					value4.State = (State13)1;
				}
			}
			return dictionary;
		}
		return dictionary;
	}

	internal static void ResetState(ref LocalClosure localClosure)
	{
		if (localClosure.SectionKeyModel == null)
		{
			return;
		}
		List<SectionKeyModel> list = (localClosure.IsEnabled ? localClosure.List.Where((SectionKeyModel sectionKeyMode33) => sectionKeyMode33.HasDifference).ToList() : localClosure.List.ToList());
		if (!localClosure.IsEnabled || list.Count > 0)
		{
			localClosure.List2.Add(localClosure.SectionKeyModel);
			if (localClosure.SectionKeyModel.IsExpanded)
			{
				localClosure.List2.AddRange(list);
			}
		}
		localClosure.List.Clear();
	}
}
