using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace BoosterX.Core;

internal static class CryptoHelper6
{
	private static readonly VersionModel6[] _versionModel6Array = new VersionModel6[46]
	{
		ResolveVersionModel6(3672069u, 2288u),
		ResolveVersionModel6(2951171u, 2196u),
		ResolveVersionModel6(2951427u, 1428u),
		ResolveVersionModel6(3672068u, 2212u),
		ResolveVersionModel6(3672324u, 1444u),
		ResolveVersionModel6(3672325u, 1488u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CMatisseCPU, 2361346u, 2016u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CMatisseCPU, 2361347u, 2020u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CMatisseCPU, 2361602u, 1300u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CMatisseCPU, 2361603u, 1304u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CCatslePeakCPU, 2361091u, 2020u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CCatslePeakCPU, 2361347u, 2020u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CCatslePeakCPU, 2359299u, 6316u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CCatslePeakCPU, 2360579u, 3452u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CCatslePeakCPU, 2360835u, 2736u),
		ResolveVersionModel6CSummitCPUMode(CSummitCPUMode.CCatslePeakCPU, 2361603u, 1304u),
		ResolveVersionModel6UInt32(6029314u, 7740u, 324, 344),
		ResolveVersionModel6UInt32(6029315u, 7752u, 332, 352),
		ResolveVersionModel6UInt32(6029570u, 6676u, 324, 344),
		ResolveVersionModel6UInt32(6029571u, 6688u, 332, 352),
		ResolveVersionModel6UInt32(6029826u, 5612u, 324, 344),
		ResolveVersionModel6UInt32(6029827u, 5624u, 332, 352),
		ResolveVersionModel6UInt32(6030082u, 3484u, 324, 344),
		ResolveVersionModel6UInt32(6030083u, 3496u, 332, 352),
		ResolveVersionModel6UInt32(6030338u, 2420u, 324, 344),
		ResolveVersionModel6UInt32(6030339u, 2432u, 332, 352),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505024u, 2088u, 0, 8, 168, 16, 40, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505025u, 2092u, 0, 8, 168, 16, 40, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505280u, 1560u, 0, 8, 168, 16, 40, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505281u, 1564u, 0, 8, 168, 16, 40, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505026u, 2172u, 8, 32, 220, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505027u, 2204u, 8, 32, 220, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505028u, 2236u, 8, 32, 244, 40, 80, 2376u),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505029u, 2248u, 8, 32, 244, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505282u, 1644u, 8, 32, 220, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505283u, 1676u, 8, 32, 220, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505285u, 1716u, 8, 32, 244, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505288u, 1724u, 8, 32, 248, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CRaphaelCPU, 5505544u, 2256u, 8, 32, 248, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CGraniteCPU, 6426881u, 1828u, 8, 32, 252, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CGraniteCPU, 6426882u, 1828u, 8, 32, 252, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CGraniteCPU, 6423045u, 2452u, 8, 32, 252, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CGraniteCPU, 6427137u, 2452u, 8, 32, 252, 40, 80, null),
		ResolveVersionModel62(CSummitCPUMode.CGraniteCPU, 6427138u, 2452u, 8, 32, 252, 40, 80, null),
		ResolveVersionModel63(5505284u, 1704u, 2384u, (State2)0, new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(CSummitCPUMode.CRaphaelCPU), new BoosterX.Core.ArrayReadOnlyList<PptLimitModeManager>(new PptLimitModeManager[9]
		{
			ResolvePptLimitModeManager(PptLimitMode.PptLimit, 8, "W", "Reference converter + owner PM captures", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.PptObserved, 12, "W", "Owner read-only PM captures (30.78 / 31.71 / 42.68 W)", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcLimit, 32, "A", "Owner TDC write 195 -> 28 A; direct limit readback matched", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcObserved, 36, "A", "Reference converter pair of the 0x20 limit; owner PM captures", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.ThermalLimit, 40, "C", "Owner thermal write 89 -> 84 C; direct limit readback matched", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.Tctl, 44, "C", "Reference converter; one field copied into two view slots", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.PackagePower, 80, "W", "Reference converter view+0x84 'CPU Power / VDDCR CPU Power'; supersedes the retired 'TDC observed at 0x50' note", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.EdcLimit, 244, "A", "Owner EDC write 260 -> 221 A; direct limit readback matched", (CryptoOption)4, null),
			ResolvePptLimitModeManager(PptLimitMode.EdcObserved, 248, "A", "Reference converter pair of the 0xF4 limit; live values 24.5 / 32.0 / 43.5 A", (CryptoOption)1, null)
		}), "Canonical PMTV 0x00540104 span 0x6A8. Every limit/observed field decodes as float32; the stale 'undefined4' typing is superseded. The historical host length 0x950 is unqualified raw memory: bytes 0x6A8..0x94F carry no production semantics. Offsets 0x0FC/0x100/0x1A4/0x294/0x1EC remain unresolved and are deliberately absent."),
		ResolveVersionModel63(6422789u, 1828u, null, (State2)1, new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(CSummitCPUMode.CGraniteCPU), new BoosterX.Core.ArrayReadOnlyList<PptLimitModeManager>(new PptLimitModeManager[7]
		{
			ResolvePptLimitModeManager(PptLimitMode.PptLimit, 8, "W", "Independent third-party 9800X3D sweep", (CryptoOption)2, null),
			ResolvePptLimitModeManager(PptLimitMode.PptObserved, 12, "W", "Independent third-party 9800X3D sweep 28 -> 128 W under a 162 W limit", (CryptoOption)2, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcLimit, 32, "A", "Independent third-party 9800X3D sweep", (CryptoOption)2, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcObserved, 36, "A", "Independent third-party 9800X3D sweep 9 -> 87 A under a 120 A limit", (CryptoOption)2, null),
			ResolvePptLimitModeManager(PptLimitMode.ThermalLimit, 40, "C", "Independent third-party 9800X3D sweep", (CryptoOption)2, null),
			ResolvePptLimitModeManager(PptLimitMode.Tctl, 44, "C", "Independent third-party 9800X3D sweep", (CryptoOption)2, null),
			ResolvePptLimitModeManager(PptLimitMode.EdcLimit, 252, "A", "Independent third-party 9800X3D stock EDC 180 A", (CryptoOption)2, null)
		}), "Canonical PMTV 0x00620105 span 0x724 (CGraniteCPU). The EDC limit offset differs from 0x540104 and no EDC observed field was found, so 0x100 is explicitly NOT the EDC observed field. No Raphael offset may be carried across.")
	};

	internal static bool TryGetValue(uint value, out VersionModel6 versionModel6)
	{
		VersionModel6[] array = _versionModel6Array.Where((VersionModel6 versionModel62) => versionModel62.Version == value).Take(2).ToArray();
		versionModel6 = ((array.Length == 1) ? array[0] : null);
		return versionModel6 != null;
	}

	internal static bool TryGetValueCSummitCPUMode(CSummitCPUMode cSummitCPUMode, uint count, out VersionModel6 versionModel6)
	{
		versionModel6 = _versionModel6Array.SingleOrDefault((VersionModel6 versionModel64) => versionModel64.Version == count && versionModel64.GetReadOnlyList().Contains(cSummitCPUMode));
		return versionModel6 != null;
	}

	internal static uint? ResolveUInt32(CSummitCPUMode cSummitCPUMode)
	{
		uint? result = null;
		VersionModel6[] versionModel6Array = _versionModel6Array;
		int num = 0;
		while (true)
		{
			if (num < versionModel6Array.Length)
			{
				VersionModel6 versionModel = versionModel6Array[num];
				if (versionModel.GetReadOnlyList().Contains(cSummitCPUMode))
				{
					if (result.HasValue)
					{
						break;
					}
					result = versionModel.Version;
				}
				num++;
				continue;
			}
			return result;
		}
		return null;
	}

	private static VersionModel6 ResolveVersionModel6(uint value, uint count)
	{
		return ResolveVersionModel63(value, count, null, (State2)1, new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(CSummitCPUMode.CVermeerCPU), new BoosterX.Core.ArrayReadOnlyList<PptLimitModeManager>(new PptLimitModeManager[6]
		{
			ResolvePptLimitModeManager(PptLimitMode.PptLimit, 0, "W", "311 view+0x00 -> PPT limit", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.PptObserved, 4, "W", "311 view+0x04 -> PPT current", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcLimit, 8, "A", "311 view+0x0C -> TDC CPU limit", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcObserved, 12, "A", "311 view+0x10 -> TDC CPU current", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.EdcLimit, 32, "A", "311 view+0x30 -> EDC CPU limit", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.PackagePower, 96, "W", "311 view+0x84 -> CPU Power", (CryptoOption)1, null)
		}), "device.dll 3.1.1.5502 1ee7b321627ac633f2e5c2e2c07fd1f7f8292bcd828f0eecc321ff9368d8b5bf; pm_vermeer_transforms.json exact version branch + pm_named_consumers.json 311 F52F0/F25A0. Only unconditional raw transfers are exposed. EDC observed is overwritten by an aggregate formula and is omitted. No cached CPU-object limit or Main selected-mode tuple is treated as firmware readback.");
	}

	private static VersionModel6 ResolveVersionModel6CSummitCPUMode(CSummitCPUMode cSummitCPUMode, uint count, uint count2)
	{
		List<PptLimitModeManager> list = new List<PptLimitModeManager>
		{
			ResolvePptLimitModeManager(PptLimitMode.PptLimit, 0, "W", "311 view+0x00 -> PPT limit", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.PptObserved, 4, "W", "311 view+0x04 -> PPT current", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcLimit, 8, "A", "311 view+0x0C -> TDC CPU limit", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcObserved, 12, "A", "311 view+0x10 -> TDC CPU current", (CryptoOption)1, null)
		};
		if (cSummitCPUMode == CSummitCPUMode.CCatslePeakCPU)
		{
			list.Add(ResolvePptLimitModeManager(PptLimitMode.EdcLimit, 32, "A", "311 Castle view+0x30 -> EDC CPU limit", (CryptoOption)1, null));
			list.Add(ResolvePptLimitModeManager(PptLimitMode.PackagePower, 96, "W", "311 Castle view+0x84 -> CPU Power", (CryptoOption)1, null));
		}
		else
		{
			list.Add(ResolvePptLimitModeManager(PptLimitMode.EdcLimit, 32, "A", "Matisse raw+0x20 -> legacy view+0x18 in all four 311 branches; independent 0x240903 EDC_LIMIT (float[8])", (CryptoOption)2, null));
		}
		return ResolveVersionModel63(count, count2, null, (State2)1, new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(cSummitCPUMode), list, "device.dll 3.1.1.5502 1ee7b321627ac633f2e5c2e2c07fd1f7f8292bcd828f0eecc321ff9368d8b5bf; pm_matisse_transforms.json / pm_castle_transforms.json exact class/version branch and reader overwrites. Only unconditional, semantically joined fields are exposed. Matisse EDC is corroborated by https://github.com/leogx9r/ryzen_smu/blob/master/userspace/monitor_cpu.c (0x240903); its legacy view+0x18 must not use the newer view+0x30 consumer. Package power is not inferred. Castle EDC observed is omitted.");
	}

	private static VersionModel6 ResolveVersionModel62(CSummitCPUMode cSummitCPUMode, uint count, uint count2, int count3, int count4, int count5, int count6, int count7, uint? count8)
	{
		return ResolveVersionModel63(count, count2, count8, (State2)1, new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(cSummitCPUMode), new BoosterX.Core.ArrayReadOnlyList<PptLimitModeManager>(new PptLimitModeManager[8]
		{
			ResolvePptLimitModeManager(PptLimitMode.PptLimit, count3, "W", "311 exact class/version view+0x00", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.PptObserved, count3 + 4, "W", "311 exact class/version view+0x04", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcLimit, count4, "A", "311 exact class/version view+0x0C", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcObserved, count4 + 4, "A", "311 exact class/version view+0x10", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.EdcLimit, count5, "A", "311 exact class/version view+0x30", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.ThermalLimit, count6, "C", "311 exact class/version view+0x54", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.Tctl, count6 + 4, "C", "311 exact class/version view+0x58", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.PackagePower, count7, "W", "311 exact class/version view+0x84", (CryptoOption)1, null)
		}), "device.dll 3.1.1.5502 1ee7b321627ac633f2e5c2e2c07fd1f7f8292bcd828f0eecc321ff9368d8b5bf; pm_raphael_transforms.json / pm_granite_transforms.json + pm_consumer_bindings.json. All listed pairs are direct transfers in the exact version branch; EDC observed is not inferred. Historical host length, if present, is not the canonical readable span.");
	}

	private static VersionModel6 ResolveVersionModel6UInt32(uint value, uint count, int count2, int count3)
	{
		return ResolveVersionModel63(value, count, null, (State2)1, new BoosterX.Core.SingleItemReadOnlyList<CSummitCPUMode>(CSummitCPUMode.CStormPeakCPU), new BoosterX.Core.ArrayReadOnlyList<PptLimitModeManager>(new PptLimitModeManager[6]
		{
			ResolvePptLimitModeManager(PptLimitMode.PptLimit, 0, "W", "311 StormPeak view+0x00", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.PptObserved, 4, "W", "311 StormPeak view+0x04", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.TdcLimit, 8, "A", "311 StormPeak view+0x0C = max(raw8,raw10)", (CryptoOption)1, 16),
			ResolvePptLimitModeManager(PptLimitMode.TdcObserved, 12, "A", "311 StormPeak view+0x10", (CryptoOption)1, null),
			ResolvePptLimitModeManager(PptLimitMode.EdcLimit, count2, "A", "311 StormPeak view+0x30, exact-version pair maximum", (CryptoOption)1, count3),
			ResolvePptLimitModeManager(PptLimitMode.PackagePower, 96, "W", "311 StormPeak view+0x84", (CryptoOption)1, null)
		}), "device.dll 3.1.1.5502 1ee7b321627ac633f2e5c2e2c07fd1f7f8292bcd828f0eecc321ff9368d8b5bf; pm_peak_transforms.json + pm_consumer_bindings.json. TDC/EDC use the finite-input MAXSS semantics, not one arbitrarily selected rail. Malformed inputs are unavailable. Version 02/03 EDC pairs differ.");
	}

	internal static bool IsValidUInt32(uint value, CSummitCPUMode cSummitCPUMode)
	{
		VersionModel6 versionModel;
		return TryGetValueCSummitCPUMode(cSummitCPUMode, value, out versionModel);
	}

	private static VersionModel6 ResolveVersionModel63(uint value, uint count, uint? count2, State2 state2, IReadOnlyList<CSummitCPUMode> items, IEnumerable<PptLimitModeManager> items2, string text6)
	{
		VersionModel6 versionModel = new VersionModel6();
		versionModel.Version = value;
		versionModel.SetNumber(count);
		versionModel.SetUInt32(count2);
		versionModel.State = state2;
		versionModel.SetCSummitCPUMode(items);
		versionModel.SetReadOnlyDictionary(items2.ToDictionary((PptLimitModeManager pptLimitModeMa7) => pptLimitModeMa7.GetPptLimitMode()));
		versionModel.SetText(text6);
		return versionModel;
	}

	private static PptLimitModeManager ResolvePptLimitModeManager(PptLimitMode pptLimitMode, int count, string text2, string text3, CryptoOption cryptoOption, int? count5)
	{
		PptLimitModeManager pptLimitModeManager = new PptLimitModeManager();
		pptLimitModeManager.SetPptLimitMode(pptLimitMode);
		pptLimitModeManager.SetNumber(count);
		pptLimitModeManager.SetInt32(count5);
		pptLimitModeManager.SetBoosterXOptionKind23((BoosterXOptionKind23)0);
		pptLimitModeManager.SetText(text2);
		pptLimitModeManager.SetTextString(text3);
		pptLimitModeManager.SetCryptoOption(cryptoOption);
		return pptLimitModeManager;
	}

	internal static bool ComputeHash(VersionModel6 versionModel6, long[] int64Array, out ValuesModel3 valuesModel3)
	{
		valuesModel3 = null;
		if (versionModel6 != null && int64Array != null && int64Array.Length == ((long)versionModel6.GetUInt32() + 8L - 1L) / 8L)
		{
			byte[] array = new byte[checked((int)versionModel6.GetUInt32())];
			Buffer.BlockCopy(int64Array, 0, array, 0, array.Length);
			if (array.All((byte data8) => data8 == 0))
			{
				return false;
			}
			Dictionary<PptLimitMode, float?> dictionary = new Dictionary<PptLimitMode, float?>();
			foreach (PptLimitModeManager value in versionModel6.GetReadOnlyDictionary().Values)
			{
				if (value.GetNumber() >= 0 && value.GetNumber() <= array.Length - 4)
				{
					float num = BitConverter.ToSingle(array, value.GetNumber());
					int? nullable = value.GetNullable();
					if (nullable.HasValue)
					{
						int valueOrDefault = nullable.GetValueOrDefault();
						if (valueOrDefault < 0 || valueOrDefault > array.Length - 4)
						{
							return false;
						}
						float num2 = BitConverter.ToSingle(array, valueOrDefault);
						num = ((float.IsNaN(num) || float.IsInfinity(num) || float.IsNaN(num2) || float.IsInfinity(num2)) ? float.NaN : Math.Max(num, num2));
					}
					dictionary[value.GetPptLimitMode()] = ((float.IsNaN(num) || float.IsInfinity(num)) ? null : new float?(num));
					continue;
				}
				return false;
			}
			using SHA256 sHA = SHA256.Create();
			ValuesModel3 valuesModel4 = new ValuesModel3();
			valuesModel4.SetVersionModel6(versionModel6);
			valuesModel4.Values = dictionary;
			valuesModel4.SetByte(array);
			valuesModel4.SetText(BitConverter.ToString(sHA.ComputeHash(array)).Replace("-", string.Empty));
			valuesModel3 = valuesModel4;
			return true;
		}
		return false;
	}
}
