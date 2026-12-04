using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class AmdFirmwareSnapshotMissingService
{
	internal StateModel13 ResolveStateModel13(ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, ScalarModel scalarModel, CatalogIdModelManager catalogIdModelManager)
	{
		if (scalarModel2 == null)
		{
			return StateModel13.Create("AmdFirmwareSnapshotMissing", null);
		}
		if (catalogIdModel != null && catalogIdModel.Validate())
		{
			if (scalarModel != null && scalarModel.Validate())
			{
				if (!scalarModel2.GetVendorModel().Validate())
				{
					return StateModel13.Create("AmdFirmwareBoardIdentityUnknown", scalarModel2);
				}
				if (!scalarModel2.GetToolNameModel().Validate())
				{
					return StateModel13.Create("AmdFirmwareToolIdentityUnknown", scalarModel2);
				}
				if (catalogIdModel.CodecId == "AodSetupRpl-owner-4.20-v1" && catalogIdModel.Matches(scalarModel2.GetVendorModel(), scalarModel2.GetToolNameModel(), scalarModel2.GetProvider()))
				{
					return AmdFirmwareCoModeRequiredHelper.ResolveStateModel13(scalarModel2, catalogIdModel, scalarModel, catalogIdModelManager);
				}
				if (!catalogIdModel.MatchesVendorModel(scalarModel2.GetVendorModel(), scalarModel2.GetToolNameModel(), scalarModel2.GetProvider()))
				{
					return StateModel13.Create("AmdFirmwareMappingIdentityMismatch", scalarModel2);
				}
				List<FieldModel> list = new List<FieldModel>();
				if (scalarModel.GetNullable().HasValue)
				{
					string text = FormatText(list, scalarModel2, catalogIdModel, PboModeMode.PboMode, scalarModel2.GetGuidModel3(), scalarModel.GetNullable().Value, string.Empty, null);
					if (text != null)
					{
						return StateModel13.Create(text, scalarModel2);
					}
				}
				string text2 = FormatText2(list, scalarModel2, catalogIdModel, PboModeMode.PptLimitWatts, scalarModel2.GetGuidModel33(), scalarModel.GetNullable2());
				if (text2 == null)
				{
					text2 = FormatText2(list, scalarModel2, catalogIdModel, PboModeMode.TdcLimitAmps, scalarModel2.GetGuidModel34(), scalarModel.GetNullable3());
				}
				if (text2 == null)
				{
					text2 = FormatText2(list, scalarModel2, catalogIdModel, PboModeMode.EdcLimitAmps, scalarModel2.GetGuidModel35(), scalarModel.GetNullable4());
				}
				if (text2 == null)
				{
					text2 = FormatText2(list, scalarModel2, catalogIdModel, PboModeMode.ThermalLimitCelsius, scalarModel2.GetGuidModel36(), scalarModel.GetNullable5());
				}
				if (text2 == null)
				{
					text2 = FormatText2(list, scalarModel2, catalogIdModel, PboModeMode.Scalar, scalarModel2.Scalar, scalarModel.Scalar);
				}
				if (text2 == null)
				{
					text2 = FormatText2(list, scalarModel2, catalogIdModel, PboModeMode.BoostOverrideMhz, scalarModel2.GetGuidModel37(), scalarModel.BoostOverrideMhz);
				}
				if (text2 != null)
				{
					return StateModel13.Create(text2, scalarModel2);
				}
				if (scalarModel.GetNullable6().HasValue)
				{
					string text3 = FormatTextFieldModel(list, catalogIdModel, scalarModel2.GetGuidModel38(), scalarModel.GetNullable6().Value);
					if (text3 != null)
					{
						return StateModel13.Create(text3, scalarModel2);
					}
				}
				DisabledMode2 disabledMode = scalarModel.GetNullable6() ?? scalarModel2.GetGuidModel38().GetDisabledMode2();
				if ((scalarModel.GetNullable7().HasValue || scalarModel.GetReadOnlyDictionary().Count > 0) && (uint)(disabledMode - 3) > 1u)
				{
					return StateModel13.Create("AmdFirmwareCoModeRequired", scalarModel2);
				}
				if (scalarModel.GetNullable7().HasValue)
				{
					if (disabledMode != DisabledMode2.AllCore)
					{
						return StateModel13.Create("AmdFirmwareCoAllCoreModeRequired", scalarModel2);
					}
					string text4 = FormatText3(list, scalarModel2, catalogIdModel, scalarModel.GetNullable7().Value);
					if (text4 != null)
					{
						return StateModel13.Create(text4, scalarModel2);
					}
				}
				if (scalarModel.GetReadOnlyDictionary().Count > 0)
				{
					if (disabledMode != DisabledMode2.PerCore)
					{
						return StateModel13.Create("AmdFirmwareCoPerCoreModeRequired", scalarModel2);
					}
					foreach (KeyValuePair<string, int> item in scalarModel.GetReadOnlyDictionary())
					{
						string text5 = FormatText4(list, scalarModel2, catalogIdModel, item.Key, item.Value);
						if (text5 != null)
						{
							return StateModel13.Create(text5, scalarModel2);
						}
					}
				}
				StateModel13 stateModel = new StateModel13();
				stateModel.State = ((list.Count != 0) ? ((State9)1) : ((State9)2));
				stateModel.SetText((list.Count == 0) ? "AmdFirmwareNoChanges" : string.Empty);
				stateModel.SetTextString(catalogIdModel.CatalogId);
				stateModel.SetText2(catalogIdModel.BuildText());
				stateModel.SetText3(scalarModel2.GetProvider());
				stateModel.SetVendorModel(scalarModel2.GetVendorModel());
				stateModel.SetToolNameModel(scalarModel2.GetToolNameModel());
				stateModel.SetText4(scalarModel2.GetText3());
				stateModel.SetFieldModel(list);
				stateModel.SetString(ResolveString(list));
				return stateModel;
			}
			return StateModel13.Create("AmdFirmwareNoChanges", scalarModel2);
		}
		return StateModel13.Create("AmdFirmwareMappingUnknown", scalarModel2);
	}

	private static string FormatText(List<FieldModel> items, ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, PboModeMode pboModeMode, GuidModel3 guidModel3, MissingMode missingMode, string text6, DisabledMode2? disabledMode2)
	{
		if (!catalogIdModel.TryGetValuePboModeMode(pboModeMode, out var fieldModel))
		{
			return "AmdFirmwareFieldUnmapped";
		}
		bool flag;
		if (!(flag = !IsValidGuidModel32(guidModel3)))
		{
			MissingMode state = guidModel3.State;
			bool flag2 = (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		if (disabledMode2.HasValue ? (disabledMode2.Value == guidModel3.GetDisabledMode2()) : (missingMode == guidModel3.State))
		{
			return null;
		}
		if (fieldModel.OptionRawByState != null && fieldModel.OptionRawByState.TryGetValue(missingMode, out var value) && !string.IsNullOrWhiteSpace(value))
		{
			items.Add(new FieldModel
			{
				Field = pboModeMode,
				CoreKey = text6,
				Kind = EnumMode2.Enum,
				Token = fieldModel.Token,
				Variable = fieldModel.Variable,
				Guid = fieldModel.Guid,
				Offset = fieldModel.Offset,
				Width = fieldModel.Width,
				OldRaw = guidModel3.GetText3(),
				NewRaw = value,
				OldState = guidModel3.State,
				NewState = missingMode
			});
			return null;
		}
		return "AmdFirmwareDesiredValueUnmapped";
	}

	private static string FormatTextFieldModel(List<FieldModel> items, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, GuidModel3 guidModel3, DisabledMode2 disabledMode2)
	{
		if (!catalogIdModel.TryGetValuePboModeMode(PboModeMode.CoMode, out var fieldModel))
		{
			return "AmdFirmwareFieldUnmapped";
		}
		bool flag;
		if (!(flag = !IsValidGuidModel32(guidModel3)))
		{
			MissingMode state = guidModel3.State;
			bool flag2 = (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		if (guidModel3.GetDisabledMode2() == disabledMode2)
		{
			return null;
		}
		if (fieldModel.CoModeRawByMode != null && fieldModel.CoModeRawByMode.TryGetValue(disabledMode2, out var value) && !string.IsNullOrWhiteSpace(value))
		{
			MissingMode newState = disabledMode2 switch
			{
				DisabledMode2.Disabled => MissingMode.Disabled, 
				DisabledMode2.Auto => MissingMode.Auto, 
				_ => MissingMode.Enabled, 
			};
			items.Add(new FieldModel
			{
				Field = PboModeMode.CoMode,
				Kind = EnumMode2.Enum,
				Token = fieldModel.Token,
				Variable = fieldModel.Variable,
				Guid = fieldModel.Guid,
				Offset = fieldModel.Offset,
				Width = fieldModel.Width,
				OldRaw = guidModel3.GetText3(),
				NewRaw = value,
				OldState = guidModel3.State,
				NewState = newState
			});
			return null;
		}
		return "AmdFirmwareDesiredValueUnmapped";
	}

	private static string FormatText2(List<FieldModel> items, ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, PboModeMode pboModeMode, GuidModel3 guidModel3, long? count5)
	{
		if (!count5.HasValue)
		{
			return null;
		}
		if (!catalogIdModel.TryGetValuePboModeMode(pboModeMode, out var fieldModel))
		{
			return "AmdFirmwareFieldUnmapped";
		}
		if (fieldModel.Kind != EnumMode2.Integer)
		{
			return "AmdFirmwareMappingIncomplete";
		}
		if (!IsValidInt64(fieldModel.MinimumValue, fieldModel.MaximumValue, count5.Value))
		{
			return "AmdFirmwareDesiredValueOutOfRange";
		}
		MissingMode state;
		bool flag;
		if (!(flag = !IsValidGuidModel32(guidModel3)))
		{
			state = guidModel3.State;
			bool flag2 = (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		state = guidModel3.State;
		flag = (uint)(state - 6) <= 1u;
		if (flag && guidModel3.GetNullable() == count5.Value)
		{
			return null;
		}
		items.Add(new FieldModel
		{
			Field = pboModeMode,
			Kind = fieldModel.Kind,
			Token = fieldModel.Token,
			Variable = fieldModel.Variable,
			Guid = fieldModel.Guid,
			Offset = fieldModel.Offset,
			Width = fieldModel.Width,
			OldRaw = guidModel3.GetText3(),
			NewRaw = count5.Value.ToString(CultureInfo.InvariantCulture),
			OldState = guidModel3.State,
			NewState = ((count5.Value == 0L) ? MissingMode.Zero : MissingMode.Numeric),
			NewNumericValue = count5.Value
		});
		return null;
	}

	private static string FormatText3(List<FieldModel> items, ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, int count3)
	{
		if (!catalogIdModel.TryGetValuePboModeMode(PboModeMode.CoAllCoreMargin, out var fieldModel))
		{
			return FormatText5(items, scalarModel2, catalogIdModel, null, count3);
		}
		if (!IsValidInt64(fieldModel.MinimumValue, fieldModel.MaximumValue, count3))
		{
			return "AmdFirmwareDesiredValueOutOfRange";
		}
		StateModel11 stateModel = scalarModel2.GetStateModel11();
		if (!IsValidStateModel11(stateModel))
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		if (stateModel.GetNullable() == count3)
		{
			return null;
		}
		items.Add(new FieldModel
		{
			Field = PboModeMode.CoAllCoreMargin,
			Kind = EnumMode2.SignedMargin,
			Token = fieldModel.Token,
			Variable = fieldModel.Variable,
			Guid = fieldModel.Guid,
			Offset = fieldModel.Offset,
			Width = fieldModel.Width,
			OldRaw = stateModel.GetText2(),
			NewRaw = count3.ToString(CultureInfo.InvariantCulture),
			OldState = stateModel.State,
			NewState = ((count3 == 0) ? MissingMode.Zero : MissingMode.Numeric),
			NewSignedMargin = count3
		});
		return null;
	}

	private static string FormatText4(List<FieldModel> items, ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, string text3, int count4)
	{
		if (!catalogIdModel.TryGetValueString(text3, LegacySignedMarginMode.LegacySignedMargin, out var coreKeyModel))
		{
			return FormatText5(items, scalarModel2, catalogIdModel, text3, count4);
		}
		if (!IsValidInt64(coreKeyModel.MinimumValue, coreKeyModel.MaximumValue, count4))
		{
			return "AmdFirmwareDesiredValueOutOfRange";
		}
		if (!scalarModel2.GetReadOnlyDictionary3().TryGetValue(text3, out var value))
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		if (!IsValidStateModel11(value))
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		if (value.GetNullable() == count4)
		{
			return null;
		}
		items.Add(new FieldModel
		{
			Field = PboModeMode.CoPerCoreMargin,
			CoreKey = text3,
			Kind = EnumMode2.SignedMargin,
			Token = coreKeyModel.Token,
			Variable = coreKeyModel.Variable,
			Guid = coreKeyModel.Guid,
			Offset = coreKeyModel.Offset,
			Width = coreKeyModel.Width,
			OldRaw = value.GetText2(),
			NewRaw = count4.ToString(CultureInfo.InvariantCulture),
			OldState = value.State,
			NewState = ((count4 == 0) ? MissingMode.Zero : MissingMode.Numeric),
			NewSignedMargin = count4
		});
		return null;
	}

	private static string FormatText5(List<FieldModel> items, ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, string text3, int count4)
	{
		FieldModel2 fieldModel;
		FieldModel2 fieldModel2;
		GuidModel3 value;
		GuidModel3 value2;
		if (text3 == null)
		{
			if (!catalogIdModel.TryGetValuePboModeMode(PboModeMode.CoAllCoreSign, out fieldModel) || !catalogIdModel.TryGetValuePboModeMode(PboModeMode.CoAllCoreMagnitude, out fieldModel2))
			{
				return "AmdFirmwareFieldUnmapped";
			}
			value = scalarModel2.GetGuidModel310();
			value2 = scalarModel2.GetGuidModel311();
		}
		else
		{
			if (!catalogIdModel.TryGetValueString(text3, LegacySignedMarginMode.Sign, out var coreKeyModel) || !catalogIdModel.TryGetValueString(text3, LegacySignedMarginMode.Magnitude, out var coreKeyModel2) || !scalarModel2.GetReadOnlyDictionary().TryGetValue(text3, out value) || !scalarModel2.GetReadOnlyDictionary2().TryGetValue(text3, out value2))
			{
				return "AmdFirmwareFieldUnmapped";
			}
			fieldModel = ResolveFieldModel2(coreKeyModel, PboModeMode.CoPerCoreSign, EnumMode2.Enum);
			fieldModel2 = ResolveFieldModel2(coreKeyModel2, PboModeMode.CoPerCoreMagnitude, EnumMode2.Integer);
		}
		MissingMode state = value.State;
		bool flag = (uint)(state - 13) <= 1u;
		bool flag2;
		if (!(flag2 = !flag || !IsValidGuidModel3(value) || !IsValidGuidModel3(value2) || !value2.GetNullable().HasValue))
		{
			MissingMode state2 = value2.State;
			bool flag3 = (uint)(state2 - 6) <= 1u;
			flag2 = !flag3;
		}
		if (flag2)
		{
			return "AmdFirmwareCurrentValueUnknown";
		}
		long num = Math.Abs((long)count4);
		if (!IsValidInt64(fieldModel2.MinimumValue, fieldModel2.MaximumValue, num))
		{
			return "AmdFirmwareDesiredValueOutOfRange";
		}
		MissingMode missingMode = ((count4 < 0) ? MissingMode.Negative : MissingMode.Positive);
		if (value.State != missingMode)
		{
			if (!fieldModel.OptionRawByState.TryGetValue(missingMode, out var value3))
			{
				return "AmdFirmwareDesiredValueUnmapped";
			}
			items.Add(ResolveFieldModel(fieldModel, value, value3, missingMode, text3));
		}
		if (value2.GetNullable() != num)
		{
			items.Add(ResolveFieldModel(fieldModel2, value2, num.ToString(CultureInfo.InvariantCulture), (num == 0L) ? MissingMode.Zero : MissingMode.Numeric, text3));
		}
		return null;
	}

	private static FieldModel2 ResolveFieldModel2(CoreKeyModel coreKeyModel, PboModeMode pboModeMode, EnumMode2 enumMode2)
	{
		return new FieldModel2
		{
			Field = pboModeMode,
			Kind = enumMode2,
			Token = coreKeyModel.Token,
			Variable = coreKeyModel.Variable,
			Guid = coreKeyModel.Guid,
			Offset = coreKeyModel.Offset,
			Width = coreKeyModel.Width,
			MinimumValue = coreKeyModel.MinimumValue,
			MaximumValue = coreKeyModel.MaximumValue,
			OptionRawByState = coreKeyModel.OptionRawByState
		};
	}

	private static FieldModel ResolveFieldModel(FieldModel2 fieldModel2, GuidModel3 guidModel3, string text2, MissingMode missingMode, string text4)
	{
		return new FieldModel
		{
			Field = fieldModel2.Field,
			Kind = fieldModel2.Kind,
			CoreKey = (text4 ?? string.Empty),
			Token = fieldModel2.Token,
			Variable = fieldModel2.Variable,
			Guid = fieldModel2.Guid,
			Offset = fieldModel2.Offset,
			Width = fieldModel2.Width,
			OldRaw = guidModel3.GetText3(),
			NewRaw = text2,
			OldState = guidModel3.State,
			NewState = missingMode
		};
	}

	private static bool IsValidStateModel11(StateModel11 stateModel11)
	{
		bool flag;
		if (flag = stateModel11 != null)
		{
			MissingMode state = stateModel11.State;
			bool flag2 = (uint)(state - 6) <= 1u;
			flag = flag2;
		}
		bool result;
		if (result = flag && stateModel11.GetNullable().HasValue && stateModel11.GetModerateMode() == ModerateMode.Exact)
		{
			ScewinCurrentSelectionMode scewinCurrentSelectionMode = stateModel11.GetScewinCurrentSelectionMode();
			bool flag2 = ((scewinCurrentSelectionMode == ScewinCurrentSelectionMode.ScewinCurrentSelection || (uint)(scewinCurrentSelectionMode - 5) <= 1u) ? true : false);
			result = flag2;
		}
		return result;
	}

	private static bool IsValidGuidModel3(GuidModel3 guidModel3)
	{
		bool result;
		if (result = guidModel3 != null && guidModel3.GetModerateMode() == ModerateMode.Exact)
		{
			ScewinCurrentSelectionMode scewinCurrentSelectionMode = guidModel3.GetScewinCurrentSelectionMode();
			bool flag = ((scewinCurrentSelectionMode == ScewinCurrentSelectionMode.ScewinCurrentSelection || (uint)(scewinCurrentSelectionMode - 5) <= 1u) ? true : false);
			result = flag;
		}
		return result;
	}

	private static bool IsValidGuidModel32(GuidModel3 guidModel3)
	{
		if (IsValidGuidModel3(guidModel3))
		{
			return guidModel3.Validate();
		}
		return false;
	}

	private static bool IsValidInt64(long? value, long? count, long count2)
	{
		if (value.HasValue && count2 < value.Value)
		{
			return false;
		}
		if (count.HasValue)
		{
			return count2 <= count.Value;
		}
		return true;
	}

	private static List<string> ResolveString(IEnumerable<FieldModel> items)
	{
		return items.Select((FieldModel fieldModel3) => $"field={fieldModel3.Field};core={fieldModel3.CoreKey};token={fieldModel3.Token};old={fieldModel3.OldRaw};new={fieldModel3.NewRaw};state={fieldModel3.OldState}->{fieldModel3.NewState}").ToList();
	}
}
