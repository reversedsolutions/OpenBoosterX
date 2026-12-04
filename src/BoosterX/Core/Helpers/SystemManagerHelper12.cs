using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper12
{
	internal sealed class SubEntry
	{
		private readonly string _text;

		private readonly string _text2;

		private readonly TitleKind _titleKind;

		private readonly TitleKind2 _titleKind2;

		public Guid Id { get; }

		public SubEntry(string value, string text, string text2, TitleKind titleKind, TitleKind2 titleKind2)
		{
			_text = value;
			_text2 = text;
			Id = new Guid(text2);
			_titleKind = titleKind;
			_titleKind2 = titleKind2;
		}

		public string GetText()
		{
			return _text;
		}

		public string GetText2()
		{
			return _text2;
		}

		public TitleKind GetTitleKind()
		{
			return _titleKind;
		}

		public TitleKind2 GetTitleKind2()
		{
			return _titleKind2;
		}
	}

	internal static readonly Guid _id = new Guid("54533251-82be-4824-96c1-47b60b740d00");

	private static readonly Guid _id2 = new Guid("fea3413e-7e05-4911-9a71-700331f1c294");

	private static readonly Guid _id3 = new Guid("245d8541-3943-4422-b025-13a784f679b7");

	internal static readonly Guid _id4 = new Guid("a1841308-3541-4fab-bc81-f71556f20b4a");

	internal static readonly Guid _id5 = new Guid("8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");

	internal static readonly Guid _id6 = new Guid("381b4222-f694-41f0-9685-ff5bb260df2e");

	private static readonly IReadOnlyDictionary<Guid, SubEntry> _readOnlyDictionary = new SubEntry[15]
	{
		new SubEntry("ppm.minimum-state", "CpuStackMinimumProcessorState", "893dee8e-2bef-41e0-89c6-b55d0929964c", (TitleKind)1, (TitleKind2)17),
		new SubEntry("ppm.maximum-state", "CpuStackMaximumProcessorState", "bc5038f7-23e0-4960-96da-33abaf5935ec", (TitleKind)1, (TitleKind2)17),
		new SubEntry("ppm.boost-mode", "CpuStackBoostMode", "be337238-0d82-4146-a960-4f3749d470c7", (TitleKind)0, (TitleKind2)17),
		new SubEntry("ppm.boost-policy", "CpuStackBoostPolicy", "45bcc044-d885-43e2-8605-ee0ec6e96b59", (TitleKind)1, (TitleKind2)17),
		new SubEntry("ppm.autonomous-mode", "CpuStackAutonomousMode", "8baa4a8a-14c6-4451-8e8b-14bdbd197537", (TitleKind)0, (TitleKind2)1),
		new SubEntry("ppm.epp.class0", "CpuStackEppClass0", "36687f9e-e3a5-4dbf-b1dc-15eb381c6863", (TitleKind)0, (TitleKind2)1),
		new SubEntry("ppm.epp.class1", "CpuStackEppClass1", "36687f9e-e3a5-4dbf-b1dc-15eb381c6864", (TitleKind)0, (TitleKind2)1),
		new SubEntry("ppm.epp.class2", "CpuStackEppClass2", "36687f9e-e3a5-4dbf-b1dc-15eb381c6865", (TitleKind)0, (TitleKind2)1),
		new SubEntry("ppm.autonomous-window", "CpuStackAutonomousWindow", "cfeda3d0-7697-4566-a922-a9086cd49dfa", (TitleKind)2, (TitleKind2)1),
		new SubEntry("ppm.parking-min", "CpuStackCoreParkingMinimum", "0cc5b647-c1df-4637-891a-dec35c318583", (TitleKind)1, (TitleKind2)4),
		new SubEntry("ppm.parking-max", "CpuStackCoreParkingMaximum", "ea062031-0e34-4ff1-9b6d-eb1059334028", (TitleKind)1, (TitleKind2)4),
		new SubEntry("ppm.heterogeneous-policy", "CpuStackHeterogeneousPolicy", "7f2f5cfa-f10c-4823-b5e1-e93ae85f46b5", (TitleKind)0, (TitleKind2)8),
		new SubEntry("ppm.thread-policy", "CpuStackThreadSchedulingPolicy", "93b8b6dc-0698-4d1c-9ee4-0644e900c85d", (TitleKind)0, (TitleKind2)8),
		new SubEntry("ppm.short-thread-policy", "CpuStackShortThreadSchedulingPolicy", "bae08b81-2d5e-4688-ad6a-13243356654b", (TitleKind)0, (TitleKind2)8),
		new SubEntry("ppm.short-thread-threshold", "CpuStackShortThreadRuntimeThreshold", "d92998c2-6a48-49ca-85d4-8cceec294570", (TitleKind)2, (TitleKind2)8)
	}.ToDictionary((SubEntry subEntry11) => subEntry11.Id);

	public static GuidManager4 GetGuidManager4()
	{
		return ResolveGuidManager4(PPowerManager.GetActiveSchemeId());
	}

	internal static GuidManager4 ResolveGuidManager4(Guid id)
	{
		string schemeFriendlyName = PPowerManager.GetSchemeFriendlyName(id);
		Guid id2;
		bool flag = TryGetValue4(id, flag: true, out id2);
		Guid id3;
		bool flag2 = TryGetValue4(id, flag: false, out id3);
		List<TitleModel> list = new List<TitleModel>();
		using (IEnumerator<Guid> enumerator = CreateGuid(id).GetEnumerator())
		{
			Guid current;
			SubEntry value;
			bool flag3;
			uint count;
			bool flag4;
			uint count2;
			uint count3;
			uint count4;
			bool flag5;
			bool flag6;
			TitleModel titleModel;
			string text;
			for (; enumerator.MoveNext(); titleModel.SetText(text), titleModel.Title = ((value == null) ? LocalizedText.Create("CpuStackAdvancedSettingGuidFormat", new object[1] { current.ToString("D") }) : LocalizedText.Create(value.GetText2(), Array.Empty<object>())), titleModel.SetFlag(value != null), titleModel.SetTitleKind(value?.GetTitleKind() ?? ((TitleKind)0)), titleModel.SetTitleKind2(value?.GetTitleKind2() ?? ((TitleKind2)0)), titleModel.SetUInt32(flag3 ? new uint?(count) : null), titleModel.SetUInt322(flag4 ? new uint?(count2) : null), titleModel.SetUInt323(flag5 ? new uint?(count3) : null), titleModel.SetUInt324(flag6 ? new uint?(count4) : null), titleModel.SetBoolean(ResolveBooleanUInt32(0u, current)), titleModel.SetBoolean2(ResolveBooleanUInt32(1u, current)), list.Add(titleModel))
			{
				current = enumerator.Current;
				_readOnlyDictionary.TryGetValue(current, out value);
				flag3 = TryGetValueGuid(id, current, flag2: true, out count);
				flag4 = TryGetValueGuid(id, current, flag2: false, out count2);
				count3 = 0u;
				count4 = 0u;
				flag5 = flag && TryGetValue5(id2, current, flag2: true, out count3);
				flag6 = flag2 && TryGetValue5(id3, current, flag2: false, out count4);
				titleModel = new TitleModel
				{
					Id = current
				};
				if (value != null)
				{
					text = value.GetText();
					if (text != null)
					{
						continue;
					}
				}
				text = "ppm.advanced." + current.ToString("D");
			}
		}
		GuidManager4 guidManager = new GuidManager4();
		guidManager.SetGuid(id);
		guidManager.SetText(schemeFriendlyName);
		guidManager.SetGuid2(flag ? new Guid?(id2) : null);
		guidManager.SetGuid3(flag2 ? new Guid?(id3) : null);
		guidManager.SetTitleModel(list);
		return guidManager;
	}

	public static bool TryGetValue(out Guid id)
	{
		try
		{
			id = PPowerManager.GetActiveSchemeId();
			return id != Guid.Empty;
		}
		catch (Exception)
		{
			id = Guid.Empty;
			return false;
		}
	}

	public static LocalizedText ResolveLocalizedText(Guid? id)
	{
		if (id == _id4)
		{
			return LocalizedText.Create("CpuStackPersonalityPowerSaver", Array.Empty<object>());
		}
		if (id == _id5)
		{
			return LocalizedText.Create("CpuStackPersonalityHighPerformance", Array.Empty<object>());
		}
		if (id == _id6)
		{
			return LocalizedText.Create("CpuStackPersonalityBalanced", Array.Empty<object>());
		}
		return LocalizedText.Create("CpuStackUnknown", Array.Empty<object>());
	}

	public static string FormatText(uint? value, TitleKind titleKind)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return titleKind switch
		{
			(TitleKind)2 => value.Value.ToString(CultureInfo.InvariantCulture) + " µs", 
			(TitleKind)1 => value.Value.ToString(CultureInfo.InvariantCulture) + "%", 
			_ => value.Value.ToString(CultureInfo.InvariantCulture), 
		};
	}

	private static IEnumerable<Guid> CreateGuid(Guid id)
	{
		Guid subgroupGuid = _id;
		uint num = 0u;
		while (true)
		{
			Guid buffer = Guid.Empty;
			uint bufferSize = (uint)Marshal.SizeOf<Guid>();
			uint num2 = BoosterXWin32.PowerEnumerate(IntPtr.Zero, ref id, ref subgroupGuid, 18u, num, ref buffer, ref bufferSize);
			switch (num2)
			{
			case 259u:
				yield break;
			default:
				throw new Win32Exception((int)num2);
			case 0u:
				yield return buffer;
				num++;
				break;
			}
		}
	}

	internal static bool TryGetValueGuid(Guid id, Guid id2, bool flag2, out uint count3)
	{
		Guid SubGroupOfPowerSettingsGuid = _id;
		return (flag2 ? PPowerManager.PowerReadACValueIndex(IntPtr.Zero, ref id, ref SubGroupOfPowerSettingsGuid, ref id2, out count3) : PPowerManager.PowerReadDCValueIndex(IntPtr.Zero, ref id, ref SubGroupOfPowerSettingsGuid, ref id2, out count3)) == 0;
	}

	internal static bool TryGetValue2(Guid id, Guid id2, bool flag2, uint count3, out string text4)
	{
		Guid subgroupGuid = _id;
		uint num = (flag2 ? BoosterXWin32.PowerWriteACValueIndex(IntPtr.Zero, ref id, ref subgroupGuid, ref id2, count3) : BoosterXWin32.PowerWriteDCValueIndex(IntPtr.Zero, ref id, ref subgroupGuid, ref id2, count3));
		text4 = ((num == 0) ? null : string.Format("PowerWrite{0}ValueIndex вернул {1}.", flag2 ? "AC" : "DC", num));
		return num == 0;
	}

	internal static bool TryGetValue3(Guid id, out uint count, out uint count2, out string text3)
	{
		Guid subgroupGuid = _id;
		uint num = BoosterXWin32.PowerReadValueMin(IntPtr.Zero, ref subgroupGuid, ref id, out count);
		uint num2 = BoosterXWin32.PowerReadValueMax(IntPtr.Zero, ref subgroupGuid, ref id, out count2);
		text3 = ((num != 0 || num2 != 0) ? $"PowerReadValueMin/Max вернул {num}/{num2}." : null);
		if (text3 == null)
		{
			return count <= count2;
		}
		return false;
	}

	internal static bool? ResolveBoolean(Guid id, bool flag)
	{
		return ResolveBooleanUInt32((!flag) ? 1u : 0u, id);
	}

	private static bool TryGetValue4(Guid id, bool flag, out Guid id2)
	{
		Guid SubGroupOfPowerSettingsGuid = _id2;
		Guid PowerSettingGuid = _id3;
		uint AcValueIndex;
		uint num = ((!flag) ? PPowerManager.PowerReadDCValueIndex(IntPtr.Zero, ref id, ref SubGroupOfPowerSettingsGuid, ref PowerSettingGuid, out AcValueIndex) : PPowerManager.PowerReadACValueIndex(IntPtr.Zero, ref id, ref SubGroupOfPowerSettingsGuid, ref PowerSettingGuid, out AcValueIndex));
		id2 = AcValueIndex switch
		{
			0u => _id4, 
			1u => _id5, 
			2u => _id6, 
			_ => Guid.Empty, 
		};
		if (num == 0)
		{
			return id2 != Guid.Empty;
		}
		return false;
	}

	private static bool TryGetValue5(Guid id, Guid id2, bool flag2, out uint count3)
	{
		Guid subgroupGuid = _id;
		return (flag2 ? BoosterXWin32.PowerReadACDefaultIndex(IntPtr.Zero, ref id, ref subgroupGuid, ref id2, out count3) : BoosterXWin32.PowerReadDCDefaultIndex(IntPtr.Zero, ref id, ref subgroupGuid, ref id2, out count3)) == 0;
	}

	private static bool? ResolveBooleanUInt32(uint value, Guid id)
	{
		return BoosterXWin32.PowerSettingAccessCheck(value, ref id) switch
		{
			1260u => true, 
			0u => false, 
			_ => null, 
		};
	}
}
