using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdCpuCodenameHelper
{
	internal sealed class NameItem
	{
		private CSummitCPUMode _cSummitCPUMode;

		private int? _nullable;

		private bool _flag;

		private bool _flag2;

		private bool _flag3;

		private bool _flag4 = true;

		public string Name { get; set; }

		public string Reason { get; set; }

		public CSummitCPUMode GetCSummitCPUMode()
		{
			return _cSummitCPUMode;
		}

		public void SetCSummitCPUMode(CSummitCPUMode cSummitCPUMode)
		{
			_cSummitCPUMode = cSummitCPUMode;
		}

		public int? GetNullable()
		{
			return _nullable;
		}

		public void SetInt32(int? value)
		{
			_nullable = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public bool GetFlag4()
		{
			return _flag4;
		}

		public void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}
	}

	private static readonly NameItem[] _nameItemArray;

	static AmdCpuCodenameHelper()
	{
		NameItem[] array = new NameItem[15];
		NameItem nameItem = new NameItem();
		nameItem.Name = "Renoir (AM4)";
		nameItem.SetCSummitCPUMode(CSummitCPUMode.CRenoirCPU);
		nameItem.SetInt32(2);
		nameItem.SetFlag(enabled: true);
		nameItem.Reason = "311 initializer 790C0: 0x82 bit1. Getter 7B390 rejects FP6; only AM4 is admitted, with AOD scalar bounds.";
		array[0] = nameItem;
		NameItem nameItem2 = new NameItem();
		nameItem2.Name = "Matisse (AM4)";
		nameItem2.SetCSummitCPUMode(CSummitCPUMode.CMatisseCPU);
		nameItem2.SetInt32(2);
		nameItem2.SetFlag(enabled: true);
		nameItem2.Reason = "Exact 311 commands, class/version PM fields and independent scalar getter; scalar uses fresh 0x6F bit1.";
		array[1] = nameItem2;
		NameItem nameItem3 = new NameItem();
		nameItem3.Name = "Castle Peak";
		nameItem3.SetCSummitCPUMode(CSummitCPUMode.CCatslePeakCPU);
		nameItem3.SetInt32(7);
		nameItem3.SetFlag(enabled: true);
		nameItem3.Reason = "Exact 311 commands, fresh 0x6F bit1, class/version PM readback and current AOD scalar domain.";
		array[2] = nameItem3;
		NameItem nameItem4 = new NameItem();
		nameItem4.Name = "Vermeer (AM4)";
		nameItem4.SetCSummitCPUMode(CSummitCPUMode.CVermeerCPU);
		nameItem4.SetInt32(2);
		nameItem4.SetFlag(enabled: true);
		nameItem4.Reason = "Exact Vermeer contracts; fresh RSMU 0x6F bit1 gate, per-control bounds and independent readback.";
		array[3] = nameItem4;
		NameItem nameItem5 = new NameItem();
		nameItem5.Name = "Cezanne";
		nameItem5.SetCSummitCPUMode(CSummitCPUMode.CCezanneCPU);
		nameItem5.SetFlag(enabled: true);
		nameItem5.Reason = "Exact class contracts and the current 0x82 bit1 gate.";
		array[4] = nameItem5;
		NameItem nameItem6 = new NameItem();
		nameItem6.Name = "Rembrandt";
		nameItem6.SetCSummitCPUMode(CSummitCPUMode.CRembrandtCPU);
		nameItem6.SetFlag(enabled: true);
		nameItem6.Reason = "Exact class contracts and the current 0x82 bit2 gate.";
		array[5] = nameItem6;
		NameItem nameItem7 = new NameItem();
		nameItem7.Name = "Phoenix";
		nameItem7.SetCSummitCPUMode(CSummitCPUMode.CPhoenixCPU);
		nameItem7.SetFlag(enabled: true);
		nameItem7.Reason = "Exact class contracts, current 0x82 bit2 gate and validated AOD bounds.";
		array[6] = nameItem7;
		NameItem nameItem8 = new NameItem();
		nameItem8.Name = "Strix Point";
		nameItem8.SetCSummitCPUMode(CSummitCPUMode.CStrixCPU);
		nameItem8.SetInt32(1);
		nameItem8.SetFlag(enabled: true);
		nameItem8.Reason = "Scalar only: 0x82 bit2, current AOD range intersected with 1..4 and independent 0x0F getter.";
		array[7] = nameItem8;
		NameItem nameItem9 = new NameItem();
		nameItem9.Name = "Raphael AM5 (package 0, non-X3D and X3D)";
		nameItem9.SetCSummitCPUMode(CSummitCPUMode.CRaphaelCPU);
		nameItem9.SetInt32(0);
		nameItem9.SetFlag(enabled: true);
		nameItem9.SetFlagBoolean(enabled: false);
		nameItem9.Reason = "Same device class as the anchor, same opcode map, same PM table version. X3D differs only in the capability gates, which the handshake reads.";
		array[8] = nameItem9;
		NameItem nameItem10 = new NameItem();
		nameItem10.Name = "Dragon Range (FL1, package 1)";
		nameItem10.SetCSummitCPUMode(CSummitCPUMode.CRaphaelCPU);
		nameItem10.SetInt32(1);
		nameItem10.SetFlag(enabled: true);
		nameItem10.SetFlagBoolean(enabled: true);
		nameItem10.Reason = "Same device class CRaphaelCPU and the same opcode map; the FL1 slow-limit re-issue is a package-specific exception that must be read, not assumed.";
		array[9] = nameItem10;
		NameItem nameItem11 = new NameItem();
		nameItem11.Name = "Granite Ridge (AM5, package 0)";
		nameItem11.SetCSummitCPUMode(CSummitCPUMode.CGraniteCPU);
		nameItem11.SetInt32(0);
		nameItem11.SetFlag(enabled: true);
		nameItem11.SetFlagBoolean(enabled: true);
		nameItem11.Reason = "Every production opcode is slot-for-slot identical to Raphael, but it is a different class with a different PM table version, so one representative read-only handshake is required.";
		array[10] = nameItem11;
		NameItem nameItem12 = new NameItem();
		nameItem12.Name = "Fire Range (FL1, package 1)";
		nameItem12.SetCSummitCPUMode(CSummitCPUMode.CGraniteCPU);
		nameItem12.SetInt32(1);
		nameItem12.SetFlag(enabled: true);
		nameItem12.SetFlagBoolean(enabled: true);
		nameItem12.Reason = "Resolves to CGraniteCPU, NOT to Shimada Peak. Same protocol family as Granite Ridge with the FL1 package exception.";
		array[11] = nameItem12;
		NameItem nameItem13 = new NameItem();
		nameItem13.Name = "Storm Peak (HEDT, package 8)";
		nameItem13.SetCSummitCPUMode(CSummitCPUMode.CStormPeakCPU);
		nameItem13.SetInt32(8);
		nameItem13.SetFlag(enabled: true);
		nameItem13.SetFlagBoolean(enabled: true);
		nameItem13.Reason = "Exact StormPeak contracts: CO_CORE uses bit1; CO_ALL and scalar use bit2, with current AOD bounds and physical topology.";
		array[12] = nameItem13;
		NameItem nameItem14 = new NameItem();
		nameItem14.Name = "Shimada Peak (package 7)";
		nameItem14.SetCSummitCPUMode(CSummitCPUMode.CShimadaPeakCPU);
		nameItem14.SetInt32(7);
		nameItem14.SetFlag(enabled: false);
		nameItem14.SetFlagBoolean(enabled: true);
		nameItem14.SetFlag3(enabled: false);
		nameItem14.Reason = "ProtocolKnown but PlatformSupported=false: the upstream platform predicate rejects the class in every build. Fire Range and Shimada Peak must never be grouped.";
		array[13] = nameItem14;
		NameItem nameItem15 = new NameItem();
		nameItem15.Name = "Previous Zen generations";
		nameItem15.SetCSummitCPUMode(CSummitCPUMode.Unknown);
		nameItem15.SetInt32(null);
		nameItem15.SetFlag(enabled: false);
		nameItem15.SetFlagBoolean(enabled: true);
		nameItem15.Reason = "DANGEROUS COLLISION: opcode numbers are not globally meaningful. RSMU_G2 0x58 is the PBO scalar on Zen2/Zen3 desktop and EDC on Zen4/5.";
		array[14] = nameItem15;
		_nameItemArray = array;
	}

	internal static NameItem ResolveNameItem(CSummitCPUMode cSummitCPUMode, int? count)
	{
		NameItem nameItem = null;
		NameItem[] nameItemArray = _nameItemArray;
		int num = 0;
		NameItem nameItem2;
		while (true)
		{
			if (num < nameItemArray.Length)
			{
				nameItem2 = nameItemArray[num];
				if (nameItem2.GetCSummitCPUMode() == cSummitCPUMode)
				{
					if (nameItem2.GetNullable() == count)
					{
						break;
					}
					if (nameItem == null)
					{
						nameItem = nameItem2;
					}
				}
				num++;
				continue;
			}
			return nameItem ?? _nameItemArray[_nameItemArray.Length - 1];
		}
		return nameItem2;
	}

	internal static bool TryGetValue(CSummitCPUMode cSummitCPUMode, int? count, ReasonModel14 reasonModel14, out string text3)
	{
		NameItem nameItem = ResolveNameItem(cSummitCPUMode, count);
		if (cSummitCPUMode == CSummitCPUMode.CRenoirCPU && count.GetValueOrDefault() != 2)
		{
			text3 = "AmdPboTransferPlatformRejected";
			return false;
		}
		if (!nameItem.GetFlag4())
		{
			text3 = "AmdPboTransferPlatformRejected";
			return false;
		}
		if (!nameItem.GetFlag())
		{
			text3 = "AmdPboTransferProtocolNotReusable";
			return false;
		}
		if (reasonModel14 != null && reasonModel14.Status != 0)
		{
			if (!reasonModel14.Validate())
			{
				text3 = reasonModel14.GetText() ?? "AmdPboTransferHandshakeFailed";
				return false;
			}
			text3 = null;
			return true;
		}
		text3 = "AmdPboTransferHandshakeNotEvaluated";
		return false;
	}

	internal static bool IsValidNameItem(NameItem nameItem, ReasonModel14 reasonModel14)
	{
		if (nameItem != null && nameItem.GetFlag2())
		{
			return reasonModel14?.Validate() ?? false;
		}
		return true;
	}
}
