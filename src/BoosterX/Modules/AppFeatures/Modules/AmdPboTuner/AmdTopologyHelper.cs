using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdTopologyHelper
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public Func<uint, uint> Factory;

		public Dictionary<int, (int, int)> Cache;

		internal uint CalculateValue(uint value2, ref ClosureScope_2_0 input12P1)
		{
			uint num = Factory(value2);
			input12P1.cache.Add(value2, num);
			return num;
		}

		internal bool IsValidKeyValuePair(KeyValuePair<uint, uint> keyValuePair3)
		{
			return Factory(keyValuePair3.Key) != keyValuePair3.Value;
		}

		internal NormalizedCoreIndexModel ResolveNormalizedCoreIndexModel(NormalizedCoreIndexModel normalizedCore4)
		{
			(int, int) value;
			bool flag = Cache.TryGetValue(normalizedCore4.NormalizedCoreIndex, out value);
			return new NormalizedCoreIndexModel
			{
				NormalizedCoreIndex = normalizedCore4.NormalizedCoreIndex,
				WindowsGroup = normalizedCore4.WindowsGroup,
				WindowsCoreIndex = normalizedCore4.WindowsCoreIndex,
				LogicalProcessors = normalizedCore4.LogicalProcessors,
				CcdIndex = (flag ? new int?(value.Item1) : normalizedCore4.CcdIndex),
				CcxIndex = (flag ? new int?(0) : null),
				CoreIndexWithinCcd = (flag ? new int?(value.Item2) : normalizedCore4.CoreIndexWithinCcd),
				SmuCoreSelector = (flag ? new int?(value.Item2) : null),
				SelectorEvidence = (flag ? FullCcdContiguousMode.ApicAndSmuFuse : FullCcdContiguousMode.None)
			};
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct ClosureScope_2_0
	{
		public Dictionary<uint, uint> cache;
	}

	internal static NormalizedCoreIndexModelManager ResolveNormalizedCoreIndexModelManager(NormalizedCoreIndexModelManager input, Func<uint, uint> selector)
	{
		return ResolveNormalizedCoreIndexModelManager2(input, CSummitCPUMode.CVermeerCPU, selector);
	}

	internal static bool IsValidCSummitCPUMode(CSummitCPUMode cSummitCPUMode)
	{
		if (cSummitCPUMode != CSummitCPUMode.CVermeerCPU && cSummitCPUMode != CSummitCPUMode.CRaphaelCPU && cSummitCPUMode != CSummitCPUMode.CGraniteCPU)
		{
			return false;
		}
		return true;
	}

	internal static NormalizedCoreIndexModelManager ResolveNormalizedCoreIndexModelManager2(NormalizedCoreIndexModelManager input, CSummitCPUMode cSummitCPUMode, Func<uint, uint> selector)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.Factory = selector;
		closure0.Cache = new Dictionary<int, (int, int)>();
		string text = null;
		try
		{
			if (!IsValidCSummitCPUMode(cSummitCPUMode))
			{
				throw new InvalidOperationException("SmuFuseLayoutUnknown");
			}
			if (input == null || !input.GetFlag() || input.GetReadOnlyList().Count == 0)
			{
				throw new InvalidOperationException("ApicMappingIncomplete");
			}
			uint num = ((cSummitCPUMode == CSummitCPUMode.CVermeerCPU) ? 381464u : 381884u);
			uint num2 = cSummitCPUMode switch
			{
				CSummitCPUMode.CRaphaelCPU => 805838032u, 
				CSummitCPUMode.CVermeerCPU => 805838232u, 
				_ => 810157020u, 
			};
			ClosureScope_2_0 input12P = default(ClosureScope_2_0);
			input12P.cache = new Dictionary<uint, uint>();
			uint num3 = closure0.CalculateValue(num, ref input12P);
			uint num4 = (num3 >> 22) & 3u;
			uint num5 = (num3 >> 30) | ((closure0.CalculateValue(num + 4, ref input12P) & 0x3F) << 2);
			uint num6 = num4 & ~num5;
			if (num6 == 0)
			{
				throw new InvalidOperationException("SmuCcdDomainUnknown");
			}
			Dictionary<int, uint> dictionary = new Dictionary<int, uint>();
			for (int i = 0; i < 2; i++)
			{
				if ((num6 & (uint)(1 << i)) != 0)
				{
					uint num7 = ~closure0.CalculateValue(num2 + (uint)(i * 33554432), ref input12P) & 0xFFu;
					if (num7 == 0)
					{
						throw new InvalidOperationException("EmptyFusedCcd");
					}
					dictionary.Add(i, num7);
				}
			}
			HashSet<(int, int)> hashSet = new HashSet<(int, int)>();
			foreach (NormalizedCoreIndexModel readOnly in input.GetReadOnlyList())
			{
				IReadOnlyList<GroupModel> logicalProcessors = readOnly.LogicalProcessors;
				if (logicalProcessors.Count != 0 && !logicalProcessors.Any(delegate(GroupModel groupModel7)
				{
					bool result;
					bool flag2;
					if (!(result = !groupModel7.ApicId.HasValue))
					{
						byte? apicSmtShift = groupModel7.ApicSmtShift;
						if (apicSmtShift.HasValue)
						{
							byte valueOrDefault = apicSmtShift.GetValueOrDefault();
							if ((uint)valueOrDefault <= 1u)
							{
								flag2 = true;
								goto IL_0038;
							}
						}
						flag2 = false;
						goto IL_0038;
					}
					goto IL_003d;
					IL_003d:
					return result;
					IL_0038:
					result = !flag2;
					goto IL_003d;
				}))
				{
					uint[] array = logicalProcessors.Select((GroupModel groupModel8) => groupModel8.ApicId.Value >> (int)groupModel8.ApicSmtShift.Value).Distinct().ToArray();
					if (array.Length == 1 && array[0] <= 15)
					{
						int num8 = ((dictionary.Count == 1) ? dictionary.Keys.Single() : ((int)(array[0] >> 3)));
						int num9 = (int)(array[0] & 7);
						if (dictionary.TryGetValue(num8, out var value) && (value & (uint)(1 << num9)) != 0 && hashSet.Add((num8, num9)))
						{
							closure0.Cache.Add(readOnly.NormalizedCoreIndex, (num8, num9));
							continue;
						}
						throw new InvalidOperationException("ApicFuseMapMismatch");
					}
					throw new InvalidOperationException("ApicCoreIdentityUnknown");
				}
				throw new InvalidOperationException("ApicCoreIdentityUnknown");
			}
			foreach (KeyValuePair<int, uint> item in dictionary)
			{
				for (int j = 0; j < 8; j++)
				{
					if ((item.Value & (uint)(1 << j)) != 0 && !hashSet.Contains((item.Key, j)))
					{
						throw new InvalidOperationException("IncompleteFusedCoreMap");
					}
				}
			}
			if (input12P.cache.Any((KeyValuePair<uint, uint> keyValuePair3) => closure0.Factory(keyValuePair3.Key) != keyValuePair3.Value))
			{
				throw new InvalidOperationException("FusedTopologyChanged");
			}
		}
		catch (Exception ex)
		{
			closure0.Cache.Clear();
			text = ex.Message;
			AppLogger.Warn($"[AmdTopology] class={cSummitCPUMode}; physical selectors unavailable: {text}");
		}
		NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = new NormalizedCoreIndexModelManager();
		normalizedCoreIndexModelManager.SetFlag(input?.GetFlag() ?? false);
		normalizedCoreIndexModelManager.SetTextString(input?.GetText2());
		normalizedCoreIndexModelManager.SetText2(text);
		object obj;
		if (input != null)
		{
			obj = input.GetReadOnlyList2();
			if (obj != null)
			{
				goto IL_038d;
			}
		}
		obj = Array.Empty<Int64Handler5>();
		goto IL_038d;
		IL_038d:
		normalizedCoreIndexModelManager.SetInt64Handler5((IReadOnlyList<Int64Handler5>)obj);
		normalizedCoreIndexModelManager.SetText(input?.GetText());
		object obj2;
		if (input != null)
		{
			obj2 = input.GetReadOnlyList();
			if (obj2 != null)
			{
				goto IL_03ba;
			}
		}
		obj2 = Array.Empty<NormalizedCoreIndexModel>();
		goto IL_03ba;
		IL_03ba:
		normalizedCoreIndexModelManager.SetNormalizedCoreIndexModel(((IEnumerable<NormalizedCoreIndexModel>)obj2).Select(delegate(NormalizedCoreIndexModel normalizedCore4)
		{
			(int, int) value2;
			bool flag = closure0.Cache.TryGetValue(normalizedCore4.NormalizedCoreIndex, out value2);
			return new NormalizedCoreIndexModel
			{
				NormalizedCoreIndex = normalizedCore4.NormalizedCoreIndex,
				WindowsGroup = normalizedCore4.WindowsGroup,
				WindowsCoreIndex = normalizedCore4.WindowsCoreIndex,
				LogicalProcessors = normalizedCore4.LogicalProcessors,
				CcdIndex = (flag ? new int?(value2.Item1) : normalizedCore4.CcdIndex),
				CcxIndex = (flag ? new int?(0) : null),
				CoreIndexWithinCcd = (flag ? new int?(value2.Item2) : normalizedCore4.CoreIndexWithinCcd),
				SmuCoreSelector = (flag ? new int?(value2.Item2) : null),
				SelectorEvidence = (flag ? FullCcdContiguousMode.ApicAndSmuFuse : FullCcdContiguousMode.None)
			};
		}).ToArray());
		return normalizedCoreIndexModelManager;
	}

	internal static NoActiveCoreInCcdService ResolveNoActiveCoreInCcdService(NormalizedCoreIndexModelManager input)
	{
		if (input?.GetReadOnlyList() != null && input.GetReadOnlyList().Count != 0)
		{
			List<UInt32Handler3> list = new List<UInt32Handler3>();
			List<int> list2 = new List<int>();
			foreach (NormalizedCoreIndexModel item in input.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore9) => normalizedCore9.NormalizedCoreIndex))
			{
				bool flag;
				if (!(flag = !item.CcdIndex.HasValue || !item.CoreIndexWithinCcd.HasValue))
				{
					int value = item.CoreIndexWithinCcd.Value;
					bool flag2 = ((value < 0 || value > 7) ? true : false);
					flag = flag2;
				}
				bool flag3;
				if (!(flag3 = flag))
				{
					int value = item.CcdIndex.Value;
					bool flag2 = ((value < 0 || value > 15) ? true : false);
					flag3 = flag2;
				}
				if (flag3)
				{
					list2.Add(item.NormalizedCoreIndex);
					continue;
				}
				UInt32Handler3 uInt32Handler313 = new UInt32Handler3();
				uInt32Handler313.SetNumber(item.NormalizedCoreIndex);
				uInt32Handler313.SetNumberInt32(item.CcdIndex.Value);
				uInt32Handler313.SetNumber2(item.CoreIndexWithinCcd.Value);
				list.Add(uInt32Handler313);
			}
			int number = list.Select((UInt32Handler3 uInt32Handler310) => uInt32Handler310.GetNumber2()).Distinct().Count();
			bool flag4 = list.Select((UInt32Handler3 uInt32Handler311) => uInt32Handler311.GetText()).Distinct().Count() != list.Count || list.Select((UInt32Handler3 uInt32Handler312) => uInt32Handler312.GetNumber()).Distinct().Count() != list.Count;
			NoActiveCoreInCcdService noActiveCoreInCcdService = new NoActiveCoreInCcdService();
			noActiveCoreInCcdService.SetUInt32Handler3(list);
			noActiveCoreInCcdService.SetNumber(number);
			noActiveCoreInCcdService.SetFlag(input.GetFlag() && input.GetText3() == null && list.Count > 0 && list2.Count == 0 && !flag4);
			noActiveCoreInCcdService.SetText((!input.GetFlag()) ? (input.GetText2() ?? "ApicMappingIncomplete") : ((input.GetText3() != null) ? input.GetText3() : ((list.Count == 0) ? "NoAddressableCore" : (flag4 ? "DuplicatePhysicalSelector" : ((list2.Count > 0) ? ("UnaddressableCores:" + string.Join(",", list2)) : null)))));
			return noActiveCoreInCcdService;
		}
		NoActiveCoreInCcdService noActiveCoreInCcdService2 = new NoActiveCoreInCcdService();
		noActiveCoreInCcdService2.SetFlag(enabled: false);
		noActiveCoreInCcdService2.SetText("TopologyEmpty");
		return noActiveCoreInCcdService2;
	}

	internal static bool TryGetValue(NormalizedCoreIndexModel normalizedCoreIndexModel, int count, out ControlModel controlModel, out string text3)
	{
		controlModel = null;
		if (normalizedCoreIndexModel == null)
		{
			text3 = "CoreMissing";
			return false;
		}
		if (normalizedCoreIndexModel.CcdIndex.HasValue && normalizedCoreIndexModel.CoreIndexWithinCcd.HasValue)
		{
			int value = normalizedCoreIndexModel.CoreIndexWithinCcd.Value;
			if ((value < 0 || value > 7) ? true : false)
			{
				text3 = "CoreIndexAboveCanonicalFieldWidth";
				return false;
			}
			value = normalizedCoreIndexModel.CcdIndex.Value;
			if ((value < 0 || value > 15) ? true : false)
			{
				text3 = "CcdIndexAboveCanonicalFieldWidth";
				return false;
			}
			controlModel = new ControlModel
			{
				Control = (MarginKind)1,
				Family = Zen3Mode.Zen4,
				NormalizedCoreIndex = normalizedCoreIndexModel.NormalizedCoreIndex,
				CcdIndex = normalizedCoreIndexModel.CcdIndex,
				CoreWithinCcd = normalizedCoreIndexModel.CoreIndexWithinCcd,
				SmuCoreSelector = normalizedCoreIndexModel.CoreIndexWithinCcd,
				Margin = count,
				Source = "CanonicalTopology"
			};
			text3 = null;
			return true;
		}
		text3 = "AmdPboProductBlockTopologyUnknown";
		return false;
	}

	internal static string FormatText(NormalizedCoreIndexModel normalizedCoreIndexModel)
	{
		if (normalizedCoreIndexModel != null && normalizedCoreIndexModel.CcdIndex.HasValue && normalizedCoreIndexModel.CoreIndexWithinCcd.HasValue)
		{
			return $"{normalizedCoreIndexModel.CcdIndex.Value}:{normalizedCoreIndexModel.CoreIndexWithinCcd.Value}";
		}
		return null;
	}

	internal static NormalizedCoreIndexModel ResolveNormalizedCoreIndexModel(NormalizedCoreIndexModelManager input, string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return input?.GetReadOnlyList().FirstOrDefault((NormalizedCoreIndexModel normalizedCore15) => string.Equals(FormatText(normalizedCore15), text, StringComparison.Ordinal));
		}
		return null;
	}

	internal static MarginModel2 ResolveMarginModel2(NormalizedCoreIndexModelManager input, int count, int count2)
	{
		NoActiveCoreInCcdService noActiveCoreInCcdService = ResolveNoActiveCoreInCcdService(input);
		List<UInt32Handler3> list = new List<UInt32Handler3>();
		List<string> list2 = new List<string>();
		foreach (UInt32Handler3 item in noActiveCoreInCcdService.CreateUInt32Handler3(count))
		{
			list.Add(item);
		}
		if (list.Count == 0)
		{
			list2.Add("NoActiveCoreInCcd");
		}
		object obj;
		if (input != null)
		{
			obj = input.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_006d;
			}
		}
		obj = Array.Empty<NormalizedCoreIndexModel>();
		goto IL_006d;
		IL_006d:
		foreach (NormalizedCoreIndexModel item2 in (IEnumerable<NormalizedCoreIndexModel>)obj)
		{
			if (item2.CcdIndex == count && !TryGetValue(item2, count2, out var _, out var text))
			{
				list2.Add($"Core{item2.NormalizedCoreIndex}:{text}");
			}
		}
		MarginModel2 marginModel = new MarginModel2();
		marginModel.SetNumber(count);
		marginModel.Margin = count2;
		marginModel.Targets = list;
		marginModel.SetFlag(enabled: false);
		marginModel.Reason = ((list2.Count == 0) ? null : string.Join(";", list2));
		return marginModel;
	}

	internal static bool IsValidReadOnlyCollection(IReadOnlyCollection<UInt32Handler3> items, IReadOnlyCollection<string> items2)
	{
		if (items != null && items2 != null)
		{
			HashSet<string> hashSet = items.Select((UInt32Handler3 uInt32Handler313) => uInt32Handler313.GetText()).ToHashSet(StringComparer.Ordinal);
			if (hashSet.Count == items2.Count)
			{
				return hashSet.SetEquals(items2);
			}
			return false;
		}
		return false;
	}
}
