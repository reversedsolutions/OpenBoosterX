using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class AmdFirmwareSnapshotMissingHelper
{
	internal static ReasonModel23 ResolveReasonModel23(ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, CatalogIdModelManager catalogIdModelManager)
	{
		if (scalarModel2 == null)
		{
			return new ReasonModel23
			{
				State = InvalidMode.Invalid,
				Reason = "AmdFirmwareSnapshotMissing"
			};
		}
		if (catalogIdModel == null)
		{
			return new ReasonModel23
			{
				State = InvalidMode.Invalid,
				Reason = "AmdFirmwareMappingUnknown"
			};
		}
		List<KindModel8> list = new List<KindModel8>();
		foreach (GuidModel3 item in scalarModel2.CreateGuidModel3())
		{
			list.Add(ResolveKindModel8(item, catalogIdModel, string.Empty));
		}
		foreach (KeyValuePair<string, GuidModel3> item2 in scalarModel2.GetReadOnlyDictionary())
		{
			list.Add(ResolveKindModel8(item2.Value, catalogIdModel, item2.Key));
		}
		foreach (KeyValuePair<string, GuidModel3> item3 in scalarModel2.GetReadOnlyDictionary2())
		{
			list.Add(ResolveKindModel8(item3.Value, catalogIdModel, item3.Key));
		}
		bool flag = scalarModel2.GetVendorModel().Validate() && scalarModel2.GetToolNameModel().Validate() && !string.IsNullOrWhiteSpace(scalarModel2.GetProvider()) && !string.IsNullOrWhiteSpace(scalarModel2.GetText()) && !string.IsNullOrWhiteSpace(scalarModel2.GetText3()) && ((catalogIdModel.IsSyntheticFixture && catalogIdModel.MatchesVendorModel(scalarModel2.GetVendorModel(), scalarModel2.GetToolNameModel(), scalarModel2.GetProvider())) || (catalogIdModelManager != null && catalogIdModelManager.Validate2() && catalogIdModelManager.IsValidScalarModel2(scalarModel2, catalogIdModel))) && !list.Where((KindModel8 kindModel85) => catalogIdModel.CreateBoolean(kindModel85.GetPboModeMode()) || !string.IsNullOrEmpty(kindModel85.GetText4())).Any(delegate(KindModel8 kindModel83)
		{
			MissingMode state = kindModel83.State;
			return (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false) || kindModel83.GetModerateMode() != ModerateMode.Exact;
		});
		ReasonModel23 reasonModel = new ReasonModel23();
		reasonModel.State = ((!flag) ? InvalidMode.QualificationRequired : InvalidMode.Qualified);
		reasonModel.Reason = (flag ? "AmdFirmwareMappingQualified" : "AmdFirmwareMappingQualificationRequired");
		reasonModel.SetText(scalarModel2.GetProvider());
		reasonModel.SetVendorModel(scalarModel2.GetVendorModel());
		reasonModel.SetToolNameModel(scalarModel2.GetToolNameModel());
		reasonModel.SetTextString(scalarModel2.GetText());
		reasonModel.SetText2(scalarModel2.GetText3());
		reasonModel.SetText3(scalarModel2.GetCatalog());
		reasonModel.SetText4(scalarModel2.GetCatalogFp());
		reasonModel.SetProposedMode(catalogIdModel.EvidenceStatus);
		reasonModel.SetFlag(catalogIdModel.Matches(scalarModel2.GetVendorModel(), scalarModel2.GetToolNameModel(), scalarModel2.GetProvider()) || flag);
		reasonModel.SetFlagBoolean(enabled: true);
		reasonModel.SetKindModel8(list);
		return reasonModel;
	}

	private static KindModel8 ResolveKindModel8(GuidModel3 guidModel3, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, string text2)
	{
		FieldModel2 fieldModel = null;
		if (string.IsNullOrWhiteSpace(text2))
		{
			catalogIdModel.TryGetValuePboModeMode(guidModel3.GetPboModeMode(), out fieldModel);
		}
		else
		{
			catalogIdModel.TryGetValueString(text2, guidModel3.GetPboModeMode() switch
			{
				PboModeMode.CoPerCoreMagnitude => LegacySignedMarginMode.Magnitude, 
				PboModeMode.CoPerCoreSign => LegacySignedMarginMode.Sign, 
				_ => LegacySignedMarginMode.LegacySignedMargin, 
			}, out var coreKeyModel);
			if (coreKeyModel != null)
			{
				KindModel8 kindModel = new KindModel8();
				kindModel.SetText(guidModel3.GetText());
				kindModel.SetTextString(guidModel3.GetText2());
				kindModel.SetText2(guidModel3.GetText6());
				kindModel.SetPboModeMode(guidModel3.GetPboModeMode());
				kindModel.SetText3(text2);
				kindModel.Kind = ((guidModel3.GetPboModeMode() == PboModeMode.CoPerCoreMagnitude) ? EnumMode2.Integer : EnumMode2.Enum);
				kindModel.SetText4(coreKeyModel.Token);
				kindModel.SetText5(coreKeyModel.Variable);
				kindModel.Guid = coreKeyModel.Guid;
				kindModel.SetText6(coreKeyModel.Offset);
				kindModel.Width = coreKeyModel.Width;
				kindModel.State = guidModel3.State;
				kindModel.SetText7(guidModel3.GetText3());
				kindModel.SetScewinCurrentSelectionMode(guidModel3.GetScewinCurrentSelectionMode());
				kindModel.SetModerateMode(guidModel3.GetModerateMode());
				return kindModel;
			}
		}
		KindModel8 kindModel2 = new KindModel8();
		kindModel2.SetText(guidModel3.GetText());
		kindModel2.SetTextString(guidModel3.GetText2());
		kindModel2.SetText2(guidModel3.GetText6());
		kindModel2.SetPboModeMode(guidModel3.GetPboModeMode());
		kindModel2.SetText3(text2);
		kindModel2.Kind = fieldModel?.Kind ?? EnumMode2.Enum;
		kindModel2.SetText4(guidModel3.GetText8());
		kindModel2.SetText5(guidModel3.GetText7());
		kindModel2.Guid = guidModel3.Guid;
		kindModel2.SetText6(guidModel3.GetText9());
		kindModel2.Width = guidModel3.Width;
		kindModel2.State = guidModel3.State;
		kindModel2.SetText7(guidModel3.GetText3());
		kindModel2.SetScewinCurrentSelectionMode(guidModel3.GetScewinCurrentSelectionMode());
		kindModel2.SetModerateMode(guidModel3.GetModerateMode());
		return kindModel2;
	}
}
