using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.Bios;

namespace BoosterX.Core;

internal sealed class ExportTextModel
{
	private sealed class ExportHashItem
	{
		public string ExportHash { get; set; }

		public string CatalogFingerprint { get; set; }

		public string InterpretationFingerprint { get; set; }

		public List<FieldModel> TouchedFields { get; set; }
	}

	public string ExportText { get; set; }

	public string ExportHash { get; set; }

	public VendorModel Board { get; set; }

	public ToolNameModel Tool { get; set; }

	public string ProviderId { get; set; }

	public string CatalogFingerprint { get; set; }

	public string InterpretationFingerprint { get; set; }

	public List<FieldModel> TouchedFields { get; set; } = new List<FieldModel>();


	internal static void RunAction(string value, ReasonModel19 reasonModel19, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel)
	{
		if (!File.Exists(value))
		{
			ExportTextModel exportTextModel = new ExportTextModel
			{
				ExportText = reasonModel19.GetText(),
				ExportHash = CryptoHelper12.ComputeHash(reasonModel19.GetText()),
				Board = reasonModel19.GetVendorModel(),
				Tool = reasonModel19.GetToolNameModel(),
				ProviderId = reasonModel19.GetText4(),
				CatalogFingerprint = catalogIdModel.BuildText(),
				InterpretationFingerprint = catalogIdModel.FormatText(enabled: true)
			};
			EnsureDirectory(value, exportTextModel);
		}
	}

	private static void EnsureDirectory(string value, ExportTextModel exportTextModel)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(value));
		FileStream fileStream = new FileStream(value, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.FormatText13(exportTextModel, (JsonSerializerResult3)1));
			fileStream.Write(bytes, 0, bytes.Length);
			fileStream.Flush(flushToDisk: true);
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	internal static void AddEntry(string value, ScalarModel2 scalarModel2, string text2, StateModel13 stateModel13)
	{
		ExportTextModel exportTextModel = (File.Exists(value) ? ReadFile(value) : new ExportTextModel
		{
			ExportText = text2,
			ExportHash = CryptoHelper12.ComputeHash(text2),
			Board = scalarModel2.GetVendorModel(),
			Tool = scalarModel2.GetToolNameModel(),
			ProviderId = scalarModel2.GetProvider(),
			CatalogFingerprint = stateModel13.GetText3()
		});
		if (exportTextModel != null && !(exportTextModel.ExportHash != CryptoHelper12.ComputeHash(exportTextModel.ExportText)) && exportTextModel.Board.Matches(scalarModel2.GetVendorModel()) && exportTextModel.Tool.Matches(scalarModel2.GetToolNameModel()) && !(exportTextModel.CatalogFingerprint != stateModel13.GetText3()) && !(exportTextModel.ProviderId != scalarModel2.GetProvider()))
		{
			foreach (FieldModel fieldModel3 in stateModel13.GetReadOnlyList())
			{
				if (!exportTextModel.TouchedFields.Any((FieldModel fieldModel2) => fieldModel2.Field == fieldModel3.Field && fieldModel2.CoreKey == fieldModel3.CoreKey))
				{
					exportTextModel.TouchedFields.Add(fieldModel3);
				}
			}
			if (!File.Exists(value))
			{
				EnsureDirectory(value, exportTextModel);
			}
			RunActionString(value, exportTextModel);
			return;
		}
		throw new InvalidDataException("Original BIOS settings do not match the current platform.");
	}

	internal static StateModel13 ResolveStateModel13(string value, ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, CatalogIdModelManager catalogIdModelManager)
	{
		ExportTextModel exportTextModel = ReadFile(value);
		if (scalarModel2 != null && exportTextModel != null && !(exportTextModel.ExportHash != CryptoHelper12.ComputeHash(exportTextModel.ExportText)) && exportTextModel.Board.Matches(scalarModel2.GetVendorModel()) && exportTextModel.Tool.Matches(scalarModel2.GetToolNameModel()) && !(exportTextModel.ProviderId != scalarModel2.GetProvider()) && !(exportTextModel.CatalogFingerprint != catalogIdModel.BuildText()) && (catalogIdModel.MatchesVendorModel(scalarModel2.GetVendorModel(), scalarModel2.GetToolNameModel(), scalarModel2.GetProvider()) || (catalogIdModelManager != null && catalogIdModelManager.Validate2() && catalogIdModelManager.IsValidScalarModel2(scalarModel2, catalogIdModel))))
		{
			ReasonModel10 reasonModel = new AmdFirmwareExportEmptyService().MatchPattern(exportTextModel.ExportText, catalogIdModel, exportTextModel.Board, exportTextModel.Tool, exportTextModel.ProviderId);
			if (!reasonModel.GetFlag())
			{
				return StateModel13.Create("AmdFirmwareBackupRequired", scalarModel2);
			}
			List<FieldModel> list = new List<FieldModel>();
			foreach (FieldModel touchedField in exportTextModel.TouchedFields)
			{
				GuidModel3 guidModel = ResolveGuidModel3(reasonModel.GetScalarModel2(), touchedField);
				GuidModel3 guidModel2 = ResolveGuidModel3(scalarModel2, touchedField);
				bool flag;
				if (!(flag = guidModel == null || guidModel2 == null || guidModel.GetModerateMode() != ModerateMode.Exact || guidModel2.GetModerateMode() != ModerateMode.Exact))
				{
					MissingMode state = guidModel.State;
					bool flag2 = (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false);
					flag = flag2;
				}
				bool flag3;
				if (!(flag3 = flag))
				{
					MissingMode state = guidModel2.State;
					bool flag2 = (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false);
					flag3 = flag2;
				}
				if (!flag3 && !string.IsNullOrWhiteSpace(guidModel.GetText3()) && !string.IsNullOrWhiteSpace(guidModel2.GetText3()) && !(guidModel.GetText8() != guidModel2.GetText8()) && !(guidModel.GetText7() != guidModel2.GetText7()) && !(guidModel.Guid != guidModel2.Guid) && !(guidModel.GetText9() != guidModel2.GetText9()) && !(guidModel.Width != guidModel2.Width))
				{
					FieldModel fieldModel = AmdFirmwareCoModeRequiredHelper.ResolveFieldModel(touchedField, guidModel, guidModel2);
					if (fieldModel != null)
					{
						list.Add(fieldModel);
					}
					continue;
				}
				return StateModel13.Create("AmdFirmwareCurrentValueUnknown", scalarModel2);
			}
			StateModel13 stateModel = new StateModel13();
			stateModel.State = ((list.Count == 0) ? ((State9)2) : ((catalogIdModelManager == null || catalogIdModelManager.CreateBoolean(list)) ? ((State9)1) : ((State9)0)));
			stateModel.SetText((list.Count == 0) ? "AmdFirmwareNoChanges" : ((catalogIdModelManager == null || catalogIdModelManager.CreateBoolean(list)) ? null : "AmdFirmwareMappingQualificationRequired"));
			stateModel.SetFieldModel(list);
			stateModel.SetTextString(catalogIdModel.CatalogId);
			stateModel.SetText2(catalogIdModel.BuildText());
			stateModel.SetText3(scalarModel2.GetProvider());
			stateModel.SetVendorModel(scalarModel2.GetVendorModel());
			stateModel.SetToolNameModel(scalarModel2.GetToolNameModel());
			stateModel.SetText4(scalarModel2.GetText3());
			stateModel.SetString(AmdFirmwareCoModeRequiredHelper.ResolveString(list));
			stateModel.SetCatalogIdModelManager(catalogIdModelManager);
			return stateModel;
		}
		return StateModel13.Create("AmdFirmwareMappingIdentityMismatch", scalarModel2);
	}

	private static ExportTextModel ReadFile(string value)
	{
		ExportTextModel exportTextModel = JsonConvert.DeserializeObject<ExportTextModel>(File.ReadAllText(value));
		if (File.Exists(value + ".interpretation.json"))
		{
			ExportHashItem exportHashItem = JsonConvert.DeserializeObject<ExportHashItem>(File.ReadAllText(value + ".interpretation.json"));
			if (exportTextModel == null || exportHashItem == null || exportHashItem.ExportHash != exportTextModel.ExportHash)
			{
				throw new InvalidDataException("Original export interpretation is corrupt.");
			}
			exportTextModel.CatalogFingerprint = exportHashItem.CatalogFingerprint;
			exportTextModel.InterpretationFingerprint = exportHashItem.InterpretationFingerprint;
			exportTextModel.TouchedFields = exportHashItem.TouchedFields ?? throw new InvalidDataException("Touched fields missing.");
		}
		return exportTextModel;
	}

	private static void RunActionString(string value, ExportTextModel exportTextModel)
	{
		AmdJournalHelper.DeletePath(value + ".interpretation.json", JsonConvert.FormatText13(new ExportHashItem
		{
			ExportHash = exportTextModel.ExportHash,
			CatalogFingerprint = exportTextModel.CatalogFingerprint,
			InterpretationFingerprint = exportTextModel.InterpretationFingerprint,
			TouchedFields = exportTextModel.TouchedFields
		}, (JsonSerializerResult3)1), null);
	}

	internal static void RunAction2(string value, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel2)
	{
		ExportTextModel exportTextModel = ReadFile(value);
		bool flag = string.IsNullOrEmpty(catalogIdModel.CodecId) && catalogIdModel2.CodecId == "AodSetupRpl-owner-4.20-v1" && catalogIdModel2.FormatText(enabled: true) == SCEWIN_64Helper.GetCatalogIdModel2().FormatText(enabled: true) && catalogIdModel.FormatText(enabled: false) == catalogIdModel2.FormatText(enabled: false);
		if (exportTextModel == null || exportTextModel.ExportHash != CryptoHelper12.ComputeHash(exportTextModel.ExportText) || exportTextModel.CatalogFingerprint != catalogIdModel.BuildText() || !exportTextModel.Board.Matches(catalogIdModel.TargetBoard) || !exportTextModel.Board.Matches(catalogIdModel2.TargetBoard) || !exportTextModel.Tool.Matches(catalogIdModel.TargetTool) || !exportTextModel.Tool.Matches(catalogIdModel2.TargetTool) || exportTextModel.ProviderId != catalogIdModel.ProviderId || exportTextModel.ProviderId != catalogIdModel2.ProviderId || (!flag && catalogIdModel.FormatText(enabled: true) != catalogIdModel2.FormatText(enabled: true)))
		{
			throw new InvalidDataException("Original BIOS interpretation requires separate review.");
		}
		exportTextModel.CatalogFingerprint = catalogIdModel2.BuildText();
		exportTextModel.InterpretationFingerprint = catalogIdModel2.FormatText(enabled: true);
		RunActionString(value, exportTextModel);
	}

	private static GuidModel3 ResolveGuidModel3(ScalarModel2 scalarModel2, FieldModel fieldModel)
	{
		PboModeMode field = fieldModel.Field;
		if ((field == PboModeMode.CoAllCoreMargin || field == PboModeMode.CoPerCoreMargin) ? true : false)
		{
			return null;
		}
		if (fieldModel.Field == PboModeMode.CoPerCoreSign)
		{
			if (!scalarModel2.GetReadOnlyDictionary().TryGetValue(fieldModel.CoreKey, out var value))
			{
				return null;
			}
			return value;
		}
		if (fieldModel.Field == PboModeMode.CoPerCoreMagnitude)
		{
			if (!scalarModel2.GetReadOnlyDictionary2().TryGetValue(fieldModel.CoreKey, out var value2))
			{
				return null;
			}
			return value2;
		}
		return scalarModel2.ResolveGuidModel3(fieldModel.Field);
	}
}
