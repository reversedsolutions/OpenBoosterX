using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class NoCpuSetRecordsHelper
{
	internal sealed class SubEntry
	{
		public bool IsEnabled;
	}

	private static readonly TimeSpan _duration = TimeSpan.FromSeconds(5.0);

	internal static ReadOnlyDictionaryManager ResolveReadOnlyDictionaryManager(IEnumerable<IdModel3> items)
	{
		SubEntry subEntry2 = new SubEntry();
		IdModel3[] array = (items ?? throw new ArgumentNullException("cpuSets")).OrderBy((IdModel3 idModel38) => idModel38.GetUInt16()).ThenBy((IdModel3 idModel39) => idModel39.GetByte()).ToArray();
		if (array.Length == 0)
		{
			return CreateReadOnlyDictionaryManager("NoCpuSetRecords");
		}
		subEntry2.IsEnabled = array.All((IdModel3 idModel310) => idModel310.GetUInt16() == 0) && array.GroupBy((IdModel3 idModel311) => (idModel311.GetUInt16(), idModel311.GetByte2())).All((IGrouping<(ushort, byte), IdModel3> grouping12) => grouping12.Count() == 1);
		Dictionary<int, SourceModel> dictionary = new Dictionary<int, SourceModel>();
		IdModel3[] array2 = array;
		int num = 0;
		IdModel3 idModel312;
		while (true)
		{
			object arg;
			object arg2;
			object obj;
			if (num < array2.Length)
			{
				SubEntry subEntry = subEntry2;
				idModel312 = array2[num];
				SourceModel sourceModel = null;
				Exception exception = null;
				Thread thread = new Thread((ThreadStart)delegate
				{
					try
					{
						using (CpuPerformanceStackService3.Create(idModel312.GetUInt16(), idModel312.GetByte()))
						{
							SystemManagerService5 systemManagerService = new SystemManagerService5();
							try
							{
								SourceModel sourceModel2 = ResolveSourceModel(systemManagerService.CreateUInt32Data, subEntry.IsEnabled);
								SourceModel sourceModel3 = ResolveSourceModel(systemManagerService.CreateUInt32Data, subEntry.IsEnabled);
								if (!IsValidSourceModel(sourceModel2, sourceModel3))
								{
									throw new InvalidOperationException("Repeated CPUID topology discovery changed on a pinned thread.");
								}
								SourceModel sourceModel4 = new SourceModel();
								sourceModel4.SetUInt16(idModel312.GetUInt16());
								sourceModel4.SetByte(idModel312.GetByte());
								sourceModel4.SetNumber(sourceModel2.GetUInt32());
								sourceModel4.Source = sourceModel2.Source;
								sourceModel4.SetByte2(sourceModel2.GetByte2());
								sourceModel4.SetByte3(sourceModel2.GetNullable());
								sourceModel4.SetFlag(enabled: true);
								sourceModel = sourceModel4;
							}
							finally
							{
								((IDisposable)systemManagerService).Dispose();
							}
						}
					}
					catch (Exception ex2)
					{
						exception = ex2;
					}
				});
				thread.IsBackground = true;
				thread.Name = $"BoosterX APIC discovery G{idModel312.GetUInt16()}:P{idModel312.GetByte()}";
				thread.Start();
				if (!thread.Join(_duration))
				{
					break;
				}
				if (exception == null && sourceModel != null)
				{
					dictionary[checked(idModel312.GetUInt16() * 64 + idModel312.GetByte())] = sourceModel;
					num++;
					continue;
				}
				arg = idModel312.GetUInt16();
				arg2 = idModel312.GetByte();
				Exception ex = exception;
				if (ex != null)
				{
					obj = ex.GetType().Name;
					if (obj != null)
					{
						goto IL_0237;
					}
				}
				obj = "NoEvidence";
				goto IL_0237;
			}
			string text = FormatText(array, dictionary);
			if (text != null)
			{
				return CreateReadOnlyDictionaryManager(text);
			}
			ReadOnlyDictionaryManager readOnlyDictionaryManager = new ReadOnlyDictionaryManager();
			readOnlyDictionaryManager.SetFlag(enabled: true);
			readOnlyDictionaryManager.SetReadOnlyDictionary(dictionary);
			return readOnlyDictionaryManager;
			IL_0237:
			return CreateReadOnlyDictionaryManager($"G{arg}:P{arg2}:{obj}");
		}
		return CreateReadOnlyDictionaryManager($"G{idModel312.GetUInt16()}:P{idModel312.GetByte()}:Timeout");
	}

	internal static SourceModel ResolveSourceModel(Func<uint, uint, UInt32Data> selector, bool flag)
	{
		if (selector == null)
		{
			throw new ArgumentNullException("execute");
		}
		UInt32Data uInt32Data = selector(0u, 0u);
		uint uInt = uInt32Data.GetUInt32();
		if (uInt >= 31 && TryGetValue(selector, 31u, CpuidLeaf1FMode.CpuidLeaf1F, out var sourceModel))
		{
			return sourceModel;
		}
		if (uInt >= 11 && TryGetValue(selector, 11u, CpuidLeaf1FMode.CpuidLeaf0B, out var sourceModel2))
		{
			return sourceModel2;
		}
		UInt32Data uInt32Data2 = selector(1u, 0u);
		bool num = uInt32Data.GetUInt322() == 1752462657 && uInt32Data.GetUInt324() == 1769238117 && uInt32Data.GetUInt323() == 1145913699;
		uint num2 = (uInt32Data2.GetUInt32() >> 8) & 0xFu;
		if (num2 == 15)
		{
			num2 += (uInt32Data2.GetUInt32() >> 20) & 0xFF;
		}
		if (num && num2 >= 23 && (uInt32Data2.GetUInt324() & 0x200u) != 0 && selector(2147483648u, 0u).GetUInt32() >= 2147483678u && (selector(2147483649u, 0u).GetUInt323() & 0x400000u) != 0)
		{
			UInt32Data uInt32Data3 = selector(2147483678u, 0u);
			uint num3 = ((uInt32Data3.GetUInt322() >> 8) & 0xFF) + 1;
			if (num3 - 1 > 1)
			{
				throw new InvalidOperationException("AmdSmtWidthUnsupported");
			}
			byte b = ((num3 == 2) ? ((byte)1) : ((byte)0));
			uint uInt2 = selector(2147483656u, 0u).GetUInt323();
			byte b2 = (byte)((uInt2 >> 12) & 0xFu);
			if (b2 == 0)
			{
				while ((uint)(1 << (int)b2) < (uInt2 & 0xFF) + 1)
				{
					b2++;
				}
			}
			if (b2 < b)
			{
				throw new InvalidOperationException("AmdTopologyShiftsInvalid");
			}
			SourceModel sourceModel3 = new SourceModel();
			sourceModel3.SetNumber(uInt32Data3.GetUInt32());
			sourceModel3.Source = CpuidLeaf1FMode.CpuidLeaf8000001E;
			sourceModel3.SetByte2(b);
			sourceModel3.SetByte3(b2);
			return sourceModel3;
		}
		if (!flag || (uInt32Data2.GetUInt324() & 0x200) == 0)
		{
			throw new InvalidOperationException("No unambiguous CPUID APIC topology leaf is available.");
		}
		SourceModel sourceModel4 = new SourceModel();
		sourceModel4.SetNumber(uInt32Data2.GetUInt322() >> 24);
		sourceModel4.Source = CpuidLeaf1FMode.LegacyLeaf1;
		sourceModel4.SetByte2(0);
		sourceModel4.SetByte3(null);
		return sourceModel4;
	}

	internal static string FormatText(IEnumerable<IdModel3> items, IReadOnlyDictionary<int, SourceModel> map)
	{
		IdModel3[] array = items.ToArray();
		checked
		{
			if (array.Select((IdModel3 idModel313) => idModel313.GetUInt16() * 64 + idModel313.GetByte()).Distinct().Count() != array.Length)
			{
				return "DuplicateWindowsLogicalProcessor";
			}
			if (map != null && map.Count == array.Length)
			{
				if (map.Values.Any((SourceModel sourceModel14) => !sourceModel14.GetFlag()))
				{
					return "RepeatedReadNotVerified";
				}
				if (map.Values.Select((SourceModel sourceModel15) => sourceModel15.GetUInt32()).Distinct().Count() != array.Length)
				{
					return "DuplicateApicId";
				}
				if (array.Any((IdModel3 idModel34) => !map.TryGetValue(idModel34.GetUInt16() * 64 + idModel34.GetByte(), out var value) || value.GetUInt16() != idModel34.GetUInt16() || value.GetByte() != idModel34.GetByte()))
				{
					return "WindowsProcessorEvidenceMismatch";
				}
				if (map.Values.Select((SourceModel sourceModel16) => sourceModel16.GetByte2()).Distinct().Count() == 1 && map.Values.Select((SourceModel sourceModel17) => sourceModel17.GetNullable()).Distinct().Count() == 1)
				{
					foreach (IGrouping<(ushort, byte), IdModel3> item in array.GroupBy((IdModel3 idModel318) => (idModel318.GetUInt16(), idModel318.GetByte2())))
					{
						SourceModel[] array2 = item.Select((IdModel3 idModel35) => map[idModel35.GetUInt16() * 64 + idModel35.GetByte()]).ToArray();
						if (array2.Select((SourceModel sourceModel19) => sourceModel19.GetByte2()).Distinct().Count() == 1 && array2.Select((SourceModel sourceModel20) => sourceModel20.GetNullable()).Distinct().Count() == 1)
						{
							byte byteValue = array2[0].GetByte2();
							if (array2.Select((SourceModel sourceModel22) => sourceModel22.GetUInt32() >> unchecked((int)byteValue)).Distinct().Count() != 1)
							{
								return "SmtSiblingPrefixMismatch";
							}
							continue;
						}
						return "InconsistentTopologyShifts";
					}
					return null;
				}
				return "InconsistentTopologyShifts";
			}
			return "IncompleteApicEvidence";
		}
	}

	private static bool TryGetValue(Func<uint, uint, UInt32Data> selector, uint count, CpuidLeaf1FMode cpuidLeaf1FMode, out SourceModel sourceModel)
	{
		uint? num = null;
		byte? b = null;
		byte? @byte = null;
		for (uint num2 = 0u; num2 < 8; num2++)
		{
			UInt32Data uInt32Data = selector(count, num2);
			if ((uInt32Data.GetUInt322() & 0xFFFF) == 0)
			{
				break;
			}
			if (!num.HasValue || num.Value == uInt32Data.GetUInt324())
			{
				num = uInt32Data.GetUInt324();
				switch ((uInt32Data.GetUInt323() >> 8) & 0xFF)
				{
				case 1u:
					b = (byte)(uInt32Data.GetUInt32() & 0x1Fu);
					break;
				case 2u:
					@byte = (byte)(uInt32Data.GetUInt32() & 0x1Fu);
					break;
				}
				continue;
			}
			sourceModel = null;
			return false;
		}
		if (num.HasValue && b.HasValue && @byte.HasValue && @byte.Value >= b.Value)
		{
			SourceModel sourceModel2 = new SourceModel();
			sourceModel2.SetNumber(num.Value);
			sourceModel2.Source = cpuidLeaf1FMode;
			sourceModel2.SetByte2(b.Value);
			sourceModel2.SetByte3(@byte);
			sourceModel = sourceModel2;
			return true;
		}
		sourceModel = null;
		return false;
	}

	private static bool IsValidSourceModel(SourceModel sourceModel, SourceModel sourceModel2)
	{
		if (sourceModel.GetUInt32() == sourceModel2.GetUInt32() && sourceModel.Source == sourceModel2.Source && sourceModel.GetByte2() == sourceModel2.GetByte2())
		{
			return sourceModel.GetNullable() == sourceModel2.GetNullable();
		}
		return false;
	}

	private static ReadOnlyDictionaryManager CreateReadOnlyDictionaryManager(string value)
	{
		ReadOnlyDictionaryManager readOnlyDictionaryManager = new ReadOnlyDictionaryManager();
		readOnlyDictionaryManager.SetText(value);
		return readOnlyDictionaryManager;
	}
}
