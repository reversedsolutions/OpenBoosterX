using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPmTableOffsetsHelper
{
	private sealed class SubEntry
	{
		private string _text;

		private uint _uInt32;

		private string _text2;

		private string _text3;

		private bool _flag;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public uint GetUInt32()
		{
			return _uInt32;
		}

		public void SetNumber(uint value)
		{
			_uInt32 = value;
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

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	private static readonly Dictionary<AmdPboControl, SubEntry> _cache;

	private static readonly HashSet<AmdPboControl> __set;

	static AmdPmTableOffsetsHelper()
	{
		Dictionary<AmdPboControl, SubEntry> dictionary = new Dictionary<AmdPboControl, SubEntry>();
		SubEntry subEntry = new SubEntry();
		subEntry.SetText(null);
		subEntry.SetNumber(86u);
		subEntry.SetTextString("PMTV00540104/0x6A8/PptLimit@0x08+PptObserved@0x0C");
		subEntry.SetText2("2B80DCC85300BF8BB32D5E95365F109B4ED21FA5807E87BA0137D5BE0820F12A");
		dictionary[AmdPboControl.Ppt] = subEntry;
		SubEntry subEntry2 = new SubEntry();
		subEntry2.SetText("76907e99d2354f3d90278a69b6fd832d");
		subEntry2.SetNumber(87u);
		subEntry2.SetTextString("PMTV00540104/0x6A8/TdcLimit@0x20");
		subEntry2.SetText2("2B80DCC85300BF8BB32D5E95365F109B4ED21FA5807E87BA0137D5BE0820F12A");
		dictionary[AmdPboControl.Tdc] = subEntry2;
		SubEntry subEntry3 = new SubEntry();
		subEntry3.SetText("453b681977e846b49e1a6c160f00bfbf");
		subEntry3.SetNumber(88u);
		subEntry3.SetTextString("PMTV00540104/0x6A8/EdcLimit@0xF4");
		subEntry3.SetText2("2B80DCC85300BF8BB32D5E95365F109B4ED21FA5807E87BA0137D5BE0820F12A");
		dictionary[AmdPboControl.Edc] = subEntry3;
		SubEntry subEntry4 = new SubEntry();
		subEntry4.SetText("e8f61562fc684691a80ba6f014f5368a");
		subEntry4.SetNumber(89u);
		subEntry4.SetTextString("PMTV00540104/0x6A8/ThermalLimit@0x28");
		subEntry4.SetText2("2B80DCC85300BF8BB32D5E95365F109B4ED21FA5807E87BA0137D5BE0820F12A");
		dictionary[AmdPboControl.ThermalLimit] = subEntry4;
		SubEntry subEntry5 = new SubEntry();
		subEntry5.SetText("2f5591e1-edc1-4c59-bf85-6e928771c4c0");
		subEntry5.SetNumber(7u);
		subEntry5.SetTextString("D5/FullVector/Matched");
		subEntry5.SetText2("B68682B8244931E8BEC5F7228AC933EB9F322ED58CDBEBBA136BEAAA82ED4DBB");
		subEntry5.SetFlag(enabled: true);
		dictionary[AmdPboControl.CurveOptimizerAllCore] = subEntry5;
		SubEntry subEntry6 = new SubEntry();
		subEntry6.SetText("41736f3c-7856-4fb7-8d58-ccbffbaedf66");
		subEntry6.SetNumber(6u);
		subEntry6.SetTextString("ProtectedReview/D5AfterValidation=Matched/ManualSessionVerified");
		subEntry6.SetText2("F8C658EB284914E628835CB0807B8E901F8F3F176322816F0CA886A9425797FC");
		subEntry6.SetFlag(enabled: true);
		dictionary[AmdPboControl.CurveOptimizerPerCore] = subEntry6;
		_cache = dictionary;
		__set = new HashSet<AmdPboControl>
		{
			AmdPboControl.Ppt,
			AmdPboControl.Tdc,
			AmdPboControl.Edc,
			AmdPboControl.ThermalLimit,
			AmdPboControl.Scalar,
			AmdPboControl.CurveOptimizerAllCore,
			AmdPboControl.CurveOptimizerPerCore
		};
	}

	internal static bool Matches(string value)
	{
		return string.Equals((value ?? string.Empty).Replace(" 8-Core Processor", string.Empty).Trim(), "AMD Ryzen 7 7800X3D", StringComparison.OrdinalIgnoreCase);
	}

	internal static string FormatText(NormalizedCoreIndexModelManager input)
	{
		return BoosterX.Core.CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(input);
	}

	internal static bool TryGetValue(AmdPboControl amdPboControl, out IdModel10 idModel10)
	{
		idModel10 = null;
		if (!_cache.TryGetValue(amdPboControl, out var value))
		{
			return false;
		}
		if (!AmdPboControlHandler._amdPboControlHandler.TryGetValue(amdPboControl, out var pptMode))
		{
			return false;
		}
		IdModel10 idModel11 = new IdModel10();
		idModel11.Id = "owner-reviewed-20260917/" + value.GetText();
		idModel11.SetText3("owner-reviewed-20260917-v1");
		idModel11.SetText5(value.GetText());
		idModel11.SetAmdPboControl(amdPboControl);
		idModel11.SetPptMode(pptMode);
		idModel11.SetCSummitCPUMode(CSummitCPUMode.CRaphaelCPU);
		idModel11.SetAm4V2Mode(Am4V2Mode.Am5V1);
		idModel11.SetInt32(25);
		idModel11.SetInt322(97);
		idModel11.SetInt323(2);
		idModel11.SetInt324(0);
		idModel11.SetUInt32(72614912u);
		idModel11.SetText("AMD Ryzen 7 7800X3D");
		idModel11.SetUInt322(value.GetUInt32());
		idModel11.SetTextString($"RSMU/0x{value.GetUInt32():X2}");
		idModel11.SetText2(value.GetText2());
		idModel11.SetText4(value.GetFlag() ? "0:0:0:0:G0:P0,G0:P1;1:0:1:1:G0:P2,G0:P3;2:0:2:2:G0:P4,G0:P5;3:0:3:3:G0:P6,G0:P7;4:0:4:4:G0:P8,G0:P9;5:0:5:5:G0:P10,G0:P11;6:0:6:6:G0:P12,G0:P13;7:0:7:7:G0:P14,G0:P15" : null);
		idModel11.SetFlag(enabled: true);
		idModel11.SetFlagBoolean(enabled: true);
		idModel11.SetFlag2(enabled: true);
		idModel11.SetText6(value.GetText3());
		idModel10 = idModel11;
		return true;
	}

	internal static bool IsValidIdModel10(IdModel10 idModel10)
	{
		if (idModel10 != null && _cache.TryGetValue(idModel10.GetAmdPboControl(), out var value))
		{
			if (idModel10.GetAmdPboControl() == idModel10.GetAmdPboControl() && idModel10.GetNullable6() == value.GetUInt32() && idModel10.GetText6() == value.GetText() && idModel10.GetText7() == value.GetText3() && idModel10.GetText5() == (value.GetFlag() ? "0:0:0:0:G0:P0,G0:P1;1:0:1:1:G0:P2,G0:P3;2:0:2:2:G0:P4,G0:P5;3:0:3:3:G0:P6,G0:P7;4:0:4:4:G0:P8,G0:P9;5:0:5:5:G0:P10,G0:P11;6:0:6:6:G0:P12,G0:P13;7:0:7:7:G0:P14,G0:P15" : null) && idModel10.GetText2() == $"RSMU/0x{value.GetUInt32():X2}" && idModel10.GetText3() == value.GetText2() && idModel10.GetFlag() && idModel10.GetFlag2())
			{
				return idModel10.GetFlag3();
			}
			return false;
		}
		return false;
	}

	internal static IReadOnlyList<AmdPboControl> GetAmdPboControl()
	{
		return _cache.Keys.ToArray();
	}

	internal static bool ContainsItem(AmdPboControl amdPboControl)
	{
		return __set.Contains(amdPboControl);
	}
}
