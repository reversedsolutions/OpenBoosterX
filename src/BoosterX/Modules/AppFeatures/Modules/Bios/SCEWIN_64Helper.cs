using System;
using System.Collections.Generic;
using BoosterX.Core;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

internal static class SCEWIN_64Helper
{
	internal static CatalogIdModel GetCatalogIdModel()
	{
		CatalogIdModel catalogIdModel = new CatalogIdModel();
		catalogIdModel.CatalogId = "amisce-5.05.01.0002-recorded-readback-v1";
		catalogIdModel.IsSyntheticFixture = false;
		catalogIdModel.EvidenceStatus = ProposedMode.ReviewPending;
		catalogIdModel.EvidenceSource = "recorded SCEWIN/AMISCE setup-script exports, sanitized aggregate";
		catalogIdModel.EvidenceSampleCount = 89;
		catalogIdModel.TargetBoard = VendorModel.GetInstance();
		catalogIdModel.TargetTool = new ToolNameModel
		{
			ToolName = "AMISCE Utility",
			Version = "5.05.01.0002"
		};
		catalogIdModel.Fields = new BoosterX.Core.ArrayReadOnlyList<FieldModel2>(new FieldModel2[49]
		{
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "FD", "AmdSetup", "3a997502-647a-4c82-998e-52ef9486a247", "156", "01", 20, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "E5", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "8E", "01", 10, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "95", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9A", "01", 8, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "97", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9A", "01", 7, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "01", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "8E", "01", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "65", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "8E", "01", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboMode, EnumMode2.Enum, "BF", "VARSTORE_OCMR_SETTINGS_NAME", "c05fba7d-7a92-49e0-bcee-233b14dca803", "3A", "01", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboLimitsMode, EnumMode2.Enum, "E6", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "8F", "01", 10, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboLimitsMode, EnumMode2.Enum, "96", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9B", "01", 8, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboLimitsMode, EnumMode2.Enum, "98", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9B", "01", 7, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboLimitsMode, EnumMode2.Enum, "02", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "8F", "01", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboLimitsMode, EnumMode2.Enum, "66", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "8F", "01", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PboLimitsMode, EnumMode2.Enum, "97", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9B", "01", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.PptLimitWatts, EnumMode2.Integer, "E7", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "90", "04", 10, "W", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.PptLimitWatts, EnumMode2.Integer, "67", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "90", "04", 6, "W", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.PptLimitWatts, EnumMode2.Integer, "03", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "90", "04", 6, "W", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.PptLimitWatts, EnumMode2.Integer, "6B", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "A4", "04", 3, "W", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.PptLimitWatts, EnumMode2.Integer, "2B32", "Setup", "ec87d643-eba4-4bb5-a1e5-3f3e36b20da9", "686", "04", 2, "W", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.PptLimitWatts, EnumMode2.Integer, "2A76", "Setup", "ec87d643-eba4-4bb5-a1e5-3f3e36b20da9", "534", "04", 2, "W", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.TdcLimitAmps, EnumMode2.Integer, "E8", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "94", "04", 10, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.TdcLimitAmps, EnumMode2.Integer, "04", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "94", "04", 6, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.TdcLimitAmps, EnumMode2.Integer, "68", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "94", "04", 6, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.TdcLimitAmps, EnumMode2.Integer, "6C", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "A8", "04", 3, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.TdcLimitAmps, EnumMode2.Integer, "2A77", "Setup", "ec87d643-eba4-4bb5-a1e5-3f3e36b20da9", "538", "04", 2, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.TdcLimitAmps, EnumMode2.Integer, "2BB6", "Setup", "ec87d643-eba4-4bb5-a1e5-3f3e36b20da9", "76A", "04", 2, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.EdcLimitAmps, EnumMode2.Integer, "E9", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9C", "04", 10, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.EdcLimitAmps, EnumMode2.Integer, "05", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9C", "04", 6, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.EdcLimitAmps, EnumMode2.Integer, "69", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "9C", "04", 6, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.EdcLimitAmps, EnumMode2.Integer, "6D", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B0", "04", 3, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.EdcLimitAmps, EnumMode2.Integer, "2BB8", "Setup", "ec87d643-eba4-4bb5-a1e5-3f3e36b20da9", "772", "04", 2, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.EdcLimitAmps, EnumMode2.Integer, "2A78", "Setup", "ec87d643-eba4-4bb5-a1e5-3f3e36b20da9", "53C", "04", 2, "A", GetPboLimitsVisibleMode()),
			ResolveFieldModel2PboModeMode(PboModeMode.CoMode, EnumMode2.Enum, "21", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "170", "01", 16, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoMode, EnumMode2.Enum, "A7", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B6", "01", 8, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoMode, EnumMode2.Enum, "A9", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B6", "01", 7, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoMode, EnumMode2.Enum, "49", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "170", "01", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoMode, EnumMode2.Enum, "A8", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B6", "01", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoMode, EnumMode2.Enum, "CB", "VARSTORE_OCMR_SETTINGS_NAME", "c05fba7d-7a92-49e0-bcee-233b14dca803", "68", "01", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreSign, EnumMode2.Enum, "22", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "171", "01", 16, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreSign, EnumMode2.Enum, "A8", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B7", "01", 8, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreSign, EnumMode2.Enum, "AA", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B7", "01", 7, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreSign, EnumMode2.Enum, "4A", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "171", "01", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreSign, EnumMode2.Enum, "CC", "VARSTORE_OCMR_SETTINGS_NAME", "c05fba7d-7a92-49e0-bcee-233b14dca803", "69", "01", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreSign, EnumMode2.Enum, "A9", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B7", "01", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreMagnitude, EnumMode2.SignedMargin, "23", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "172", "02", 16, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreMagnitude, EnumMode2.SignedMargin, "A9", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B8", "02", 8, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreMagnitude, EnumMode2.SignedMargin, "AB", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B8", "02", 7, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreMagnitude, EnumMode2.SignedMargin, "4B", "AOD_SETUP", "5ed15dc0-edef-4161-9151-6014c4cc630c", "172", "02", 6, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreMagnitude, EnumMode2.SignedMargin, "CD", "VARSTORE_OCMR_SETTINGS_NAME", "c05fba7d-7a92-49e0-bcee-233b14dca803", "6A", "02", 4, string.Empty, PboLimitsVisibleMode.None),
			ResolveFieldModel2PboModeMode(PboModeMode.CoAllCoreMagnitude, EnumMode2.SignedMargin, "AA", "AodSetupRpl", "5ed15dc0-edef-4161-9151-6014c4cc630c", "B8", "02", 4, string.Empty, PboLimitsVisibleMode.None)
		});
		catalogIdModel.PerCoreFields = Array.Empty<CoreKeyModel>();
		catalogIdModel.PerCoreSeries = new BoosterX.Core.ArrayReadOnlyList<KindModel4>(new KindModel4[6]
		{
			new KindModel4
			{
				Kind = LegacySignedMarginMode.Sign,
				Variable = "AodSetupRpl",
				Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
				DisplayFormat = "Core {n} Curve Optimizer Sign",
				BaseToken = 186L,
				BaseOffset = 186L,
				TokenStride = 1L,
				OffsetStride = 1L,
				CoreCount = 16,
				Width = "01",
				SampleCount = 15,
				OptionLabels = new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "Positive", "Negative" })
			},
			new KindModel4
			{
				Kind = LegacySignedMarginMode.Magnitude,
				Variable = "AodSetupRpl",
				Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
				DisplayFormat = "Core {n} Curve Optimizer Magnitude",
				BaseToken = 250L,
				BaseOffset = 250L,
				TokenStride = 2L,
				OffsetStride = 2L,
				CoreCount = 16,
				Width = "02",
				SampleCount = 15
			},
			new KindModel4
			{
				Kind = LegacySignedMarginMode.Sign,
				Variable = "AOD_SETUP",
				Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
				DisplayFormat = "Core {n} Curve Optimizer Sign",
				BaseToken = 373L,
				BaseOffset = 372L,
				TokenStride = 1L,
				OffsetStride = 1L,
				CoreCount = 16,
				Width = "01",
				SampleCount = 10,
				OptionLabels = new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "Positive", "Negative" })
			},
			new KindModel4
			{
				Kind = LegacySignedMarginMode.Sign,
				Variable = "AOD_SETUP",
				Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
				DisplayFormat = "Core {n} Curve Optimizer Sign",
				BaseToken = 36L,
				BaseOffset = 372L,
				TokenStride = 2L,
				OffsetStride = 1L,
				CoreCount = 16,
				Width = "01",
				SampleCount = 10,
				OptionLabels = new BoosterX.Core.ArrayReadOnlyList<string>(new string[2] { "Positive", "Negative" })
			},
			new KindModel4
			{
				Kind = LegacySignedMarginMode.Magnitude,
				Variable = "AOD_SETUP",
				Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
				DisplayFormat = "Core {n} Curve Optimizer Magnitude",
				BaseToken = 437L,
				BaseOffset = 436L,
				TokenStride = 2L,
				OffsetStride = 2L,
				CoreCount = 16,
				Width = "02",
				SampleCount = 10
			},
			new KindModel4
			{
				Kind = LegacySignedMarginMode.Magnitude,
				Variable = "AOD_SETUP",
				Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
				DisplayFormat = "Core {n} Curve Optimizer Magnitude",
				BaseToken = 37L,
				BaseOffset = 436L,
				TokenStride = 2L,
				OffsetStride = 2L,
				CoreCount = 16,
				Width = "02",
				SampleCount = 10
			}
		});
		return catalogIdModel;
	}

	internal static CatalogIdModel GetCatalogIdModel2()
	{
		List<FieldModel2> fields = new List<FieldModel2>
		{
			ResolveFieldModel2(PboModeMode.PboMode, "95", "9A", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.PboLimitsMode, "96", "9B", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.PptLimitWatts, "97", "9C", "04", flag4: false, "mW"),
			ResolveFieldModel2(PboModeMode.TdcLimitAmps, "98", "A0", "04", flag4: false, "mA"),
			ResolveFieldModel2(PboModeMode.EdcLimitAmps, "99", "A4", "04", flag4: false, "mA"),
			ResolveFieldModel2(PboModeMode.ScalarControl, "9A", "A8", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.Scalar, "9B", "A9", "04", flag4: true, "x"),
			ResolveFieldModel2(PboModeMode.BoostOverrideControl, "9C", "AD", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.BoostOverrideMhz, "9C", "AD", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.BoostPositiveMagnitude, "9D", "AE", "01", flag4: false, "MHz"),
			ResolveFieldModel2(PboModeMode.BoostNegativeMagnitude, "9E", "AF", "02", flag4: false, "MHz"),
			ResolveFieldModel2(PboModeMode.ThermalControl, "9F", "B1", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.ThermalLimitCelsius, "A0", "B2", "01", flag4: false, "C"),
			ResolveFieldModel2(PboModeMode.CoMode, "A7", "B6", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.CoAllCoreSign, "A8", "B7", "01", flag4: true, string.Empty),
			ResolveFieldModel2(PboModeMode.CoAllCoreMagnitude, "A9", "B8", "02", flag4: false, "steps")
		};
		string[] array = new string[8] { "20BA", "20BB", "20BC", "20BD", "20BE", "20BF", "20C0", "20C1" };
		string[] array2 = new string[8] { "BA", "BB", "BC", "BD", "BE", "BF", "C0", "C1" };
		string[] array3 = new string[8] { "20FA", "20FC", "20FE", "2100", "2102", "2104", "2106", "2108" };
		string[] array4 = new string[8] { "FA", "FC", "FE", "100", "102", "104", "106", "108" };
		List<CoreKeyModel> list = new List<CoreKeyModel>();
		for (int i = 0; i < 8; i++)
		{
			list.Add(ResolveCoreKeyModel(i, array[i], array2[i], flag3: true));
			list.Add(ResolveCoreKeyModel(i, array3[i], array4[i], flag3: false));
		}
		return new CatalogIdModel
		{
			CatalogId = "ASRock-B850-Riptide-WiFi-4.20-owner-readback-v1",
			CodecId = "AodSetupRpl-owner-4.20-v1",
			EvidenceStatus = ProposedMode.ReadbackReviewed,
			EvidenceSource = "Owner nvram.txt / 20260917_093919_e65c75d3e97447c4aab97a3710d11796",
			EvidenceSampleCount = 1,
			TargetBoard = new VendorModel
			{
				Vendor = "American Megatrends International, LLC.",
				Manufacturer = "ASRock",
				Product = "B850 Riptide WiFi",
				Version = "Default string",
				BiosVersion = "4.20",
				BiosReleaseDate = "2026-04-16"
			},
			TargetTool = new ToolNameModel
			{
				ToolName = "SCEWIN_64.exe",
				Version = string.Empty,
				Sha256 = "2d78e7bb62fcab44c54fe853f51e8836ada45ea374027423bcb6d7a5db46502b"
			},
			Fields = fields,
			PerCoreFields = list
		};
	}

	private static FieldModel2 ResolveFieldModel2(PboModeMode pboModeMode, string text, string text2, string text3, bool flag4, string text5)
	{
		return new FieldModel2
		{
			Field = pboModeMode,
			Token = text,
			Offset = text2,
			Width = text3,
			Variable = "AodSetupRpl",
			Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
			Kind = ((!flag4) ? EnumMode2.Integer : EnumMode2.Enum),
			Unit = text5,
			SampleCount = 1
		};
	}

	private static CoreKeyModel ResolveCoreKeyModel(int value, string text, string text2, bool flag3)
	{
		return new CoreKeyModel
		{
			CoreKey = "0:" + value,
			RuntimeCoreKey = "0:" + value,
			Token = text,
			Offset = text2,
			Width = (flag3 ? "01" : "02"),
			Variable = "AodSetupRpl",
			Guid = "5ed15dc0-edef-4161-9151-6014c4cc630c",
			Kind = (flag3 ? LegacySignedMarginMode.Sign : LegacySignedMarginMode.Magnitude),
			Unit = "steps",
			SampleCount = 1
		};
	}

	private static PboLimitsVisibleMode GetPboLimitsVisibleMode()
	{
		return PboLimitsVisibleMode.PboLimitsManual;
	}

	private static FieldModel2 ResolveFieldModel2PboModeMode(PboModeMode pboModeMode, EnumMode2 enumMode2, string text2, string text3, string text4, string text5, string text6, int count7, string text8, PboLimitsVisibleMode pboLimitsVisibleMode)
	{
		return new FieldModel2
		{
			Field = pboModeMode,
			Kind = enumMode2,
			Token = text2,
			Variable = text3,
			Guid = text4,
			Offset = text5,
			Width = text6,
			Unit = text8,
			Dependency = pboLimitsVisibleMode,
			DependsOnField = ((pboLimitsVisibleMode == PboLimitsVisibleMode.PboLimitsManual) ? PboModeMode.PboLimitsMode : PboModeMode.Unknown),
			SampleCount = count7
		};
	}
}
