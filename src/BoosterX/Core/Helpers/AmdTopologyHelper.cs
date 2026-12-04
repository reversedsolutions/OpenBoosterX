using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;
using PIManagerX;

namespace BoosterX.Core;

internal static class AmdTopologyHelper
{
	internal sealed class SubEntry
	{
		private int _number;

		private ushort _uInt16;

		private byte __byte;

		private int? _nullable;

		private int? _nullable2;

		private int? _nullable3;

		private FullCcdContiguousMode _fullCcdContiguousMode;

		private IReadOnlyList<GroupModel> _readOnlyList;

		internal int GetNumber()
		{
			return _number;
		}

		internal void SetNumber(int value)
		{
			_number = value;
		}

		internal ushort GetUInt16()
		{
			return _uInt16;
		}

		internal void SetUInt16(ushort value)
		{
			_uInt16 = value;
		}

		internal byte GetByte()
		{
			return __byte;
		}

		internal void SetByte(byte data)
		{
			__byte = data;
		}

		internal int? GetNullable()
		{
			return _nullable;
		}

		internal void SetInt32(int? value)
		{
			_nullable = value;
		}

		internal int? GetNullable2()
		{
			return _nullable2;
		}

		internal void SetNullable(int? value)
		{
			_nullable2 = value;
		}

		internal int? GetNullable3()
		{
			return _nullable3;
		}

		internal void SetNullableInt32(int? value)
		{
			_nullable3 = value;
		}

		internal FullCcdContiguousMode GetFullCcdContiguousMode()
		{
			return _fullCcdContiguousMode;
		}

		internal void SetFullCcdContiguousMode(FullCcdContiguousMode fullCcdContiguousMode)
		{
			_fullCcdContiguousMode = fullCcdContiguousMode;
		}

		internal IReadOnlyList<GroupModel> GetReadOnlyList()
		{
			return _readOnlyList;
		}

		internal void SetGroupModel(IReadOnlyList<GroupModel> items)
		{
			_readOnlyList = items;
		}
	}

	internal static NormalizedCoreIndexModelManager GetNormalizedCoreIndexModelManager()
	{
		if (SystemManagerHelper9.TryGetValue(out var items, out var text) && items.Count != 0)
		{
			ReadOnlyDictionaryManager readOnlyDictionaryManager = NoCpuSetRecordsHelper.ResolveReadOnlyDictionaryManager(items);
			IReadOnlyList<Int64Handler5> items2 = Array.Empty<Int64Handler5>();
			string text2 = null;
			try
			{
				items2 = GetInt64Handler5();
			}
			catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException || ex is OverflowException) ? 1 : 0) != 0)
			{
				text2 = ex.Message;
				AppLogger.WarnString("[AmdTopology] Cache topology unavailable", ex);
			}
			NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = ResolveNormalizedCoreIndexModelManager(items, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List.ToArray(), null, readOnlyDictionaryManager.GetFlag() ? readOnlyDictionaryManager.GetReadOnlyDictionary() : null, readOnlyDictionaryManager.GetText(), items2, text2);
			ErrorModel2 errorModel = CpuPerformanceStackHelper4.GetErrorModel2();
			CSummitCPUMode cSummitCPUMode = PackageTypeNotInClassTableHelper.ResolveReasonModel21(errorModel.GetNullable(), errorModel.GetNullable2(), errorModel.GetNullable4()).GetCSummitCPUMode();
			if (!(errorModel.GetText() != "AuthenticAMD") && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.AmdTopologyHelper.IsValidCSummitCPUMode(cSummitCPUMode))
			{
				AmdFamily17 amdFamily17 = null;
				Mutex mutex = null;
				bool isEnabled = false;
				try
				{
					return BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.AmdTopologyHelper.ResolveNormalizedCoreIndexModelManager2(normalizedCoreIndexModelManager, cSummitCPUMode, delegate(uint value36)
					{
						if (!isEnabled)
						{
							mutex = new Mutex(initiallyOwned: false, "Global\\Access_PCI");
							try
							{
								isEnabled = mutex.WaitOne(1000);
							}
							catch (AbandonedMutexException)
							{
								isEnabled = true;
							}
							if (!isEnabled)
							{
								throw new TimeoutException("PciBusBusy");
							}
						}
						return (amdFamily17 ?? (amdFamily17 = new AmdFamily17())).ReadSmn(value36);
					});
				}
				finally
				{
					try
					{
						if (isEnabled)
						{
							mutex.ReleaseMutex();
						}
					}
					finally
					{
						mutex?.Dispose();
						amdFamily17?.Close();
					}
				}
			}
			return normalizedCoreIndexModelManager;
		}
		throw new InvalidOperationException("Windows CPU Set topology is unavailable: " + (text ?? "no records") + ".");
	}

	internal static NormalizedCoreIndexModelManager ResolveNormalizedCoreIndexModelManager(IEnumerable<IdModel3> items, IEnumerable<CoreModel4> items2, IReadOnlyDictionary<int, uint> map, IReadOnlyDictionary<int, SourceModel> map2, string text4, IReadOnlyList<Int64Handler5> items3, string text6)
	{
		if (items == null)
		{
			throw new ArgumentNullException("cpuSets");
		}
		IdModel3[] array = items.OrderBy((IdModel3 idModel39) => idModel39.GetUInt16()).ThenBy((IdModel3 idModel310) => idModel310.GetByte2()).ThenBy((IdModel3 idModel311) => idModel311.GetByte())
			.ToArray();
		if (array.Length == 0)
		{
			throw new InvalidOperationException("Windows CPU Set topology contains no processors.");
		}
		Dictionary<int, int?> cache = (items2 ?? Array.Empty<CoreModel4>()).GroupBy((CoreModel4 coreModel412) => coreModel412.Thread).ToDictionary((IGrouping<int, CoreModel4> grouping13) => grouping13.Key, (IGrouping<int, CoreModel4> grouping14) => grouping14.Select((CoreModel4 coreModel415) => coreModel415.GetNullable()).FirstOrDefault((int? value16) => value16.HasValue));
		bool isEnabled = cache.Values.Any((int? value17) => value17.HasValue);
		List<SubEntry> source = array.GroupBy((IdModel3 idModel318) => (idModel318.GetUInt16(), idModel318.GetByte2())).Select(delegate(IGrouping<(ushort, byte), IdModel3> grouping2, int count2P1)
		{
			GroupModel[] array4 = grouping2.Select(delegate(IdModel3 idModel33)
			{
				int key = checked(idModel33.GetUInt16() * 64 + idModel33.GetByte());
				SourceModel value22;
				SourceModel sourceModel = ((map2 == null || !map2.TryGetValue(key, out value22)) ? null : value22);
				uint value23;
				return new GroupModel
				{
					Group = idModel33.GetUInt16(),
					Index = idModel33.GetByte(),
					ApicId = ((sourceModel != null) ? new uint?(sourceModel.GetUInt32()) : ((map == null || !map.TryGetValue(key, out value23)) ? null : new uint?(value23))),
					ApicSource = ((sourceModel != null) ? new CpuidLeaf1FMode?(sourceModel.Source) : ((map == null || !map.ContainsKey(key)) ? null : new CpuidLeaf1FMode?(CpuidLeaf1FMode.ProvidedByTest))),
					ApicSmtShift = sourceModel?.GetByte2(),
					ApicCoreShift = sourceModel?.GetNullable(),
					EfficiencyClass = idModel33.GetByte3()
				};
			}).ToArray();
			int? value21;
			int[] array5 = array4.Select((GroupModel groupModel4) => (!cache.TryGetValue(groupModel4.FlattenedIndex, out value21)) ? null : value21).Where((int? value19) => value19.HasValue).Select((int? value20) => value20.Value)
				.Distinct()
				.ToArray();
			SubEntry subEntry29 = new SubEntry();
			subEntry29.SetNumber(count2P1);
			subEntry29.SetUInt16(grouping2.Key.Item1);
			subEntry29.SetByte(grouping2.Key.Item2);
			subEntry29.SetInt32((array5.Length == 1) ? new int?(array5[0]) : (isEnabled ? null : new int?(0)));
			subEntry29.SetGroupModel(array4);
			return subEntry29;
		}).ToList();
		foreach (IGrouping<int, SubEntry> item in source.Where((SubEntry subEntry21) => subEntry21.GetNullable().HasValue).GroupBy((SubEntry subEntry22) => subEntry22.GetNullable().Value))
		{
			SubEntry[] array2 = item.OrderBy((SubEntry subEntry23) => subEntry23.GetUInt16()).ThenBy((SubEntry subEntry24) => subEntry24.GetByte()).ToArray();
			bool flag = IsValidSubEntry(array2);
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].SetNullable(i);
				array2[i].SetNullableInt32(flag ? new int?(i) : null);
				array2[i].SetFullCcdContiguousMode(flag ? FullCcdContiguousMode.FullCcdContiguous : FullCcdContiguousMode.None);
			}
		}
		uint[] array3 = source.SelectMany((SubEntry subEntry25) => subEntry25.GetReadOnlyList()).Where((GroupModel groupModel26) => groupModel26.ApicId.HasValue).Select((GroupModel groupModel27) => groupModel27.ApicId.Value)
			.ToArray();
		bool flag2 = array3.Length == array.Length && array3.Distinct().Count() == array.Length;
		NormalizedCoreIndexModelManager normalizedCoreIndexModelManager = new NormalizedCoreIndexModelManager();
		normalizedCoreIndexModelManager.SetInt64Handler5(items3 ?? Array.Empty<Int64Handler5>());
		normalizedCoreIndexModelManager.SetText(text6);
		normalizedCoreIndexModelManager.SetFlag(flag2);
		normalizedCoreIndexModelManager.SetTextString(text4 ?? ((array3.Length == 0 || flag2) ? null : "IncompleteOrDuplicateApicMap"));
		normalizedCoreIndexModelManager.SetNormalizedCoreIndexModel(source.Select((SubEntry subEntry28) => new NormalizedCoreIndexModel
		{
			NormalizedCoreIndex = subEntry28.GetNumber(),
			WindowsGroup = subEntry28.GetUInt16(),
			WindowsCoreIndex = subEntry28.GetByte(),
			CcdIndex = subEntry28.GetNullable(),
			CcxIndex = (subEntry28.GetNullable3().HasValue ? new int?(0) : null),
			CoreIndexWithinCcd = subEntry28.GetNullable2(),
			SmuCoreSelector = subEntry28.GetNullable3(),
			SelectorEvidence = subEntry28.GetFullCcdContiguousMode(),
			LogicalProcessors = subEntry28.GetReadOnlyList()
		}).ToArray());
		return normalizedCoreIndexModelManager;
	}

	private static IReadOnlyList<Int64Handler5> GetInt64Handler5()
	{
		if (IntPtr.Size != 8)
		{
			throw new InvalidOperationException("CacheTopologyRequires64BitProcess");
		}
		int returnedLength = 0;
		if (!BoosterXWin32.GetLogicalProcessorInformationEx(2, IntPtr.Zero, ref returnedLength) && Marshal.GetLastWin32Error() == 122 && returnedLength > 0 && returnedLength <= 16777216)
		{
			int num = returnedLength;
			IntPtr intPtr = Marshal.AllocHGlobal(num);
			try
			{
				if (!BoosterXWin32.GetLogicalProcessorInformationEx(2, intPtr, ref returnedLength))
				{
					throw new Win32Exception(Marshal.GetLastWin32Error());
				}
				if (returnedLength <= 0 || returnedLength > num)
				{
					throw new InvalidOperationException("InvalidCacheTopologyLength");
				}
				byte[] array = new byte[returnedLength];
				Marshal.Copy(intPtr, array, 0, returnedLength);
				return ResolveInt64Handler5(array);
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		throw new Win32Exception(Marshal.GetLastWin32Error());
	}

	internal static IReadOnlyList<Int64Handler5> ResolveInt64Handler5(byte[] bytes)
	{
		List<Int64Handler5> list = new List<Int64Handler5>();
		if (bytes != null && bytes.Length != 0)
		{
			int num = 0;
			while (true)
			{
				if (num < bytes.Length)
				{
					if (bytes.Length - num >= 8)
					{
						int num2 = BitConverter.ToInt32(bytes, num);
						uint num3 = BitConverter.ToUInt32(bytes, num + 4);
						if (num3 >= 56 && num3 <= bytes.Length - num && num2 == 2)
						{
							int num4 = Math.Max(1, (int)BitConverter.ToUInt16(bytes, num + 38));
							if (40L + num4 * 16L <= num3)
							{
								int num5 = BitConverter.ToInt32(bytes, num + 16);
								int num6 = bytes[num + 8];
								uint num7 = BitConverter.ToUInt32(bytes, num + 12);
								List<int> list2 = new List<int>();
								for (int i = 0; i < num4; i++)
								{
									int num8 = num + 40 + i * 16;
									ulong num9 = BitConverter.ToUInt64(bytes, num8);
									int num10 = BitConverter.ToUInt16(bytes, num8 + 8);
									for (int j = 0; j < 64; j++)
									{
										if ((num9 & (ulong)(1L << j)) != 0L)
										{
											list2.Add(checked(num10 * 64 + j));
										}
									}
								}
								if ((num5 == 0 || num5 == 2) ? true : false)
								{
									bool flag = ((num6 < 1 || num6 > 3) ? true : false);
									if (flag || num7 == 0 || list2.Count == 0 || list2.Distinct().Count() != list2.Count)
									{
										throw new InvalidOperationException("CacheTopologyInvalidDataCache");
									}
									Int64Handler5 int64Handler = new Int64Handler5();
									int64Handler.SetNumber(num6);
									int64Handler.SetNumberInt64(num7);
									int64Handler.SetInt32(list2.ToArray());
									list.Add(int64Handler);
								}
								num += (int)num3;
								continue;
							}
							throw new InvalidOperationException("CacheTopologyInvalidGroups");
						}
						throw new InvalidOperationException("CacheTopologyInvalidRecord");
					}
					throw new InvalidOperationException("CacheTopologyTruncated");
				}
				if (list.Count != 0)
				{
					break;
				}
				throw new InvalidOperationException("DataCacheTopologyUnavailable");
			}
			return list;
		}
		throw new InvalidOperationException("CacheTopologyEmpty");
	}

	internal static IReadOnlyList<GroupModel> ResolveGroupModel(NormalizedCoreIndexModelManager input, KindModel7 kindModel7)
	{
		if (input == null)
		{
			throw new ArgumentNullException("topology");
		}
		if (kindModel7 == null)
		{
			throw new ArgumentNullException("target");
		}
		if (kindModel7.Kind == WholeCpuMode.WholeCpu)
		{
			if (kindModel7.ThreadMode != 0)
			{
				return input.CreateGroupModel();
			}
			return input.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore29) => normalizedCore29.LogicalProcessors.First()).ToArray();
		}
		NormalizedCoreIndexModel normalizedCoreIndexModel = input.GetReadOnlyList().FirstOrDefault((NormalizedCoreIndexModel normalizedCore34) => normalizedCore34.NormalizedCoreIndex == kindModel7.PhysicalCoreIndex);
		if (normalizedCoreIndexModel == null)
		{
			throw new ArgumentOutOfRangeException("target", "The selected physical core is not present in the topology.");
		}
		if (kindModel7.ThreadMode != 0)
		{
			return normalizedCoreIndexModel.LogicalProcessors;
		}
		return normalizedCoreIndexModel.LogicalProcessors.Take(1).ToArray();
	}

	private static bool IsValidSubEntry(IReadOnlyList<SubEntry> items)
	{
		if (items.Count == 8 && items.Select((SubEntry subEntry30) => subEntry30.GetUInt16()).Distinct().Count() == 1)
		{
			uint[] values = new uint[items.Count];
			int num = 0;
			while (true)
			{
				if (num < items.Count)
				{
					GroupModel[] array = items[num].GetReadOnlyList().ToArray();
					if (array.Length == 0 || array.Any((GroupModel groupModel31) => !groupModel31.ApicId.HasValue || !groupModel31.ApicSmtShift.HasValue))
					{
						break;
					}
					uint[] array2 = array.Select((GroupModel groupModel32) => groupModel32.ApicId.Value >> (int)groupModel32.ApicSmtShift.Value).Distinct().ToArray();
					if (array2.Length == 1)
					{
						values[num] = array2[0];
						num++;
						continue;
					}
					return false;
				}
				return values.SequenceEqual(Enumerable.Range(0, values.Length).Select((int value6) => values[0] + (uint)value6));
			}
			return false;
		}
		return false;
	}
}
