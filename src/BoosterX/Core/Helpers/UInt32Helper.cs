using System.Collections.Generic;

namespace BoosterX.Core;

internal static class UInt32Helper
{
	private static readonly UInt32Manager4[] _uInt32Manager4Array;

	static UInt32Helper()
	{
		UInt32Manager4[] array = new UInt32Manager4[1];
		UInt32Manager4 uInt32Manager = new UInt32Manager4();
		uInt32Manager.SetNumber(5505284u);
		uInt32Manager.SetNumberInt32(80);
		uInt32Manager.SetText("TDC observed");
		uInt32Manager.SetPptLimitMode(PptLimitMode.PackagePower);
		uInt32Manager.SetTextString("W");
		uInt32Manager.SetText2("The reference converter copies +0x50 into the view slot the 'CPU Power / VDDCR CPU Power' gauge reads, and the gauge unit is W. The canonical database records this as a reclassification rather than a deletion.");
		uInt32Manager.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "TDC hardware write qualification: setter 0x57 plus the direct +0x20 limit readback.", "TDC observed current is the +0x24 companion of the +0x20 limit and is unaffected.", "The historical read-only sessions that measured +0x50 remain valid observations of package power." }));
		array[0] = uInt32Manager;
		_uInt32Manager4Array = array;
	}

	internal static IReadOnlyList<UInt32Manager4> GetUInt32Manager4()
	{
		return _uInt32Manager4Array;
	}

	internal static bool TryGetValue(uint value, int count, out UInt32Manager4 uInt32Manager4)
	{
		UInt32Manager4[] uInt32Manager4Array = _uInt32Manager4Array;
		int num = 0;
		UInt32Manager4 uInt32Manager5;
		while (true)
		{
			if (num < uInt32Manager4Array.Length)
			{
				uInt32Manager5 = uInt32Manager4Array[num];
				if (uInt32Manager5.GetUInt32() == value && uInt32Manager5.GetNumber() == count)
				{
					break;
				}
				num++;
				continue;
			}
			uInt32Manager4 = null;
			return false;
		}
		uInt32Manager4 = uInt32Manager5;
		return true;
	}

	internal static bool TryGetValueUInt32(uint value, int count, out PptLimitMode pptLimitMode)
	{
		pptLimitMode = PptLimitMode.PptLimit;
		if (CryptoHelper6.TryGetValue(value, out var versionModel))
		{
			foreach (PptLimitModeManager value2 in versionModel.GetReadOnlyDictionary().Values)
			{
				if (!value2.GetNullable().HasValue && value2.GetNumber() == count)
				{
					pptLimitMode = value2.GetPptLimitMode();
					return true;
				}
			}
		}
		if (TryGetValue(value, count, out var uInt32Manager))
		{
			pptLimitMode = uInt32Manager.GetPptLimitMode();
			return true;
		}
		return false;
	}

	internal static string FormatText(uint value, int count)
	{
		if (!TryGetValue(value, count, out var uInt32Manager))
		{
			return $"PMTV 0x{value:X8}/0x{count:X}; noReclassification";
		}
		return $"{uInt32Manager.GetText4()}; retired='{uInt32Manager.GetText()}'; canonical={uInt32Manager.GetPptLimitMode()} ({uInt32Manager.GetText2()}); migration={uInt32Manager.GetText5()}";
	}
}
