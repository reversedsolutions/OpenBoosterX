using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class AmdFirmwareCoModeRequiredHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel CatalogIdModel;

		public List<FieldModel> List;

		public ScalarModel2 ScalarModel2;
	}

	internal static StateModel13 ResolveStateModel13(ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, ScalarModel scalarModel, CatalogIdModelManager catalogIdModelManager)
	{
		LocalClosure localClosure = default(LocalClosure);
		localClosure.CatalogIdModel = catalogIdModel;
		localClosure.ScalarModel2 = scalarModel2;
		localClosure.List = new List<FieldModel>();
		try
		{
			foreach (FieldModel2 field in localClosure.CatalogIdModel.Fields)
			{
				ApplyGuidModel3(localClosure.ScalarModel2.ResolveGuidModel3(field.Field));
			}
			bool flag = scalarModel.GetNullable2().HasValue || scalarModel.GetNullable3().HasValue || scalarModel.GetNullable4().HasValue;
			bool flag2 = scalarModel.GetNullable7().HasValue || scalarModel.GetReadOnlyDictionary().Count > 0 || scalarModel.GetNullable6().HasValue;
			int num;
			if (!(flag || flag2) && !scalarModel.GetNullable5().HasValue && !scalarModel.Scalar.HasValue)
			{
				num = (scalarModel.BoostOverrideMhz.HasValue ? 1 : 0);
				if (num == 0)
				{
					goto IL_0139;
				}
			}
			else
			{
				num = 1;
			}
			if (scalarModel.GetNullable().HasValue && scalarModel.GetNullable().GetValueOrDefault() != MissingMode.Advanced)
			{
				throw new InvalidOperationException("AmdFirmwareDesiredValueUnmapped");
			}
			goto IL_0139;
			IL_0317:
			if (scalarModel.Scalar.HasValue)
			{
				long? scalar = scalarModel.Scalar;
				long num2 = 1L;
				if (!(scalar < 1L))
				{
					scalar = scalarModel.Scalar;
					num2 = 10L;
					if (!(scalar > 10L))
					{
						ApplyPboModeMode(PboModeMode.ScalarControl, "Manual", "01", MissingMode.Manual, ref localClosure);
						ApplyPboModeMode(PboModeMode.Scalar, scalarModel.Scalar + "X", (scalarModel.Scalar.Value * 100L).ToString("X", CultureInfo.InvariantCulture), MissingMode.Numeric, ref localClosure);
						goto IL_0403;
					}
				}
				throw new InvalidOperationException("AmdFirmwareDesiredValueOutOfRange");
			}
			goto IL_0403;
			IL_0139:
			if (num == 0 && scalarModel.GetNullable().GetValueOrDefault() != MissingMode.Advanced)
			{
				if (scalarModel.GetNullable().HasValue)
				{
					MissingMode value6 = scalarModel.GetNullable().Value;
					if ((uint)(value6 - 3) > 2u)
					{
						throw new InvalidOperationException("AmdFirmwareDesiredValueUnmapped");
					}
					ApplyPboModeMode(PboModeMode.PboMode, (value6 == MissingMode.Disabled) ? "Disable" : value6.ToString(), value6 switch
					{
						MissingMode.Disabled => "00", 
						MissingMode.Auto => "FF", 
						_ => "01", 
					}, value6, ref localClosure);
				}
			}
			else
			{
				ApplyPboModeMode(PboModeMode.PboMode, "Advanced", "02", MissingMode.Advanced, ref localClosure);
			}
			if (flag)
			{
				ApplyPboModeMode(PboModeMode.PboLimitsMode, "Manual", "02", MissingMode.Manual, ref localClosure);
			}
			ApplyPboModeMode2(PboModeMode.PptLimitWatts, scalarModel.GetNullable2(), 1000L, "W", ref localClosure);
			ApplyPboModeMode2(PboModeMode.TdcLimitAmps, scalarModel.GetNullable3(), 1000L, "A", ref localClosure);
			ApplyPboModeMode2(PboModeMode.EdcLimitAmps, scalarModel.GetNullable4(), 1000L, "A", ref localClosure);
			if (scalarModel.GetNullable5().HasValue)
			{
				long? scalar = scalarModel.GetNullable5();
				long num2 = 1L;
				if (!(scalar < 1L))
				{
					scalar = scalarModel.GetNullable5();
					num2 = 95L;
					if (!(scalar > 95L))
					{
						ApplyPboModeMode(PboModeMode.ThermalControl, "Manual", "01", MissingMode.Manual, ref localClosure);
						ApplyPboModeMode2(PboModeMode.ThermalLimitCelsius, scalarModel.GetNullable5(), 1L, "°C", ref localClosure);
						goto IL_0317;
					}
				}
				throw new InvalidOperationException("AmdFirmwareDesiredValueOutOfRange");
			}
			goto IL_0317;
			IL_0403:
			if (scalarModel.BoostOverrideMhz.HasValue)
			{
				long value7 = scalarModel.BoostOverrideMhz.Value;
				if (value7 < -1500L || value7 > 200L)
				{
					throw new InvalidOperationException("AmdFirmwareDesiredValueOutOfRange");
				}
				ApplyPboModeMode(PboModeMode.BoostOverrideControl, (value7 == 0L) ? "Disabled" : ((value7 > 0L) ? "Enabled (Positive)" : "Enabled (Negative)"), (value7 == 0L) ? "00" : ((value7 > 0L) ? "01" : "02"), (value7 == 0L) ? MissingMode.Disabled : ((value7 > 0L) ? MissingMode.Positive : MissingMode.Negative), ref localClosure);
				if (value7 != 0L)
				{
					ApplyPboModeMode2((value7 > 0L) ? PboModeMode.BoostPositiveMagnitude : PboModeMode.BoostNegativeMagnitude, Math.Abs(value7), 1L, "MHz", ref localClosure);
				}
			}
			if (flag2)
			{
				if (scalarModel.GetNullable7().HasValue && scalarModel.GetReadOnlyDictionary().Count > 0)
				{
					throw new InvalidOperationException("AmdFirmwareCoModeRequired");
				}
				DisabledMode2 disabledMode = (DisabledMode2)(((int?)scalarModel.GetNullable6()) ?? (scalarModel.GetNullable7().HasValue ? 3 : 4));
				if (disabledMode == DisabledMode2.PerCore && scalarModel.GetReadOnlyDictionary().Count == 0)
				{
					throw new InvalidOperationException("AmdFirmwareCoreTopologyMappingUnknown");
				}
				bool flag3;
				if (!(flag3 = (disabledMode == DisabledMode2.AllCore && scalarModel.GetReadOnlyDictionary().Count > 0) || (disabledMode == DisabledMode2.PerCore && scalarModel.GetNullable7().HasValue)))
				{
					bool flag4 = (uint)(disabledMode - 2) <= 2u;
					flag3 = !flag4;
				}
				if (flag3)
				{
					throw new InvalidOperationException("AmdFirmwareCoModeRequired");
				}
				ApplyPboModeMode(PboModeMode.CoMode, disabledMode switch
				{
					DisabledMode2.PerCore => "Per Core", 
					DisabledMode2.AllCore => "All Cores", 
					_ => "Disable", 
				}, disabledMode switch
				{
					DisabledMode2.PerCore => "02", 
					DisabledMode2.AllCore => "01", 
					_ => "00", 
				}, (disabledMode == DisabledMode2.Disabled) ? MissingMode.Disabled : MissingMode.Enabled, ref localClosure);
				if (scalarModel.GetNullable7().HasValue)
				{
					RunAction(null, scalarModel.GetNullable7().Value, ref localClosure);
				}
				if (scalarModel.GetReadOnlyDictionary().Count > 0)
				{
					if (!localClosure.CatalogIdModel.PerCoreFields.Select((CoreKeyModel coreKeyModel3) => coreKeyModel3.CoreKey).Distinct().OrderBy((string value4) => value4)
						.ToArray()
						.SequenceEqual(scalarModel.GetReadOnlyDictionary().Keys.OrderBy((string value5) => value5)))
					{
						throw new InvalidOperationException("AmdFirmwareCoreTopologyMappingUnknown");
					}
					foreach (KeyValuePair<string, int> item in scalarModel.GetReadOnlyDictionary().OrderBy((KeyValuePair<string, int> keyValuePair6) => keyValuePair6.Key))
					{
						RunAction(item.Key, item.Value, ref localClosure);
					}
				}
			}
		}
		catch (Exception ex) when (((ex is InvalidOperationException || ex is OverflowException || ex is FormatException) ? 1 : 0) != 0)
		{
			return StateModel13.Create((ex is InvalidOperationException) ? ex.Message : "AmdFirmwareDesiredValueOutOfRange", localClosure.ScalarModel2);
		}
		bool flag5 = catalogIdModelManager != null && catalogIdModelManager.Validate2() && catalogIdModelManager.IsValidScalarModel2(localClosure.ScalarModel2, localClosure.CatalogIdModel) && catalogIdModelManager.CreateBoolean(localClosure.List);
		StateModel13 stateModel = new StateModel13();
		stateModel.State = ((localClosure.List.Count == 0) ? ((State9)2) : (flag5 ? ((State9)1) : ((State9)0)));
		stateModel.SetText((localClosure.List.Count == 0) ? "AmdFirmwareNoChanges" : (flag5 ? string.Empty : (string.IsNullOrEmpty(catalogIdModelManager?.GetText5()) ? "AmdFirmwareMappingQualificationRequired" : catalogIdModelManager.GetText5())));
		stateModel.SetTextString(localClosure.CatalogIdModel.CatalogId);
		stateModel.SetText2(localClosure.CatalogIdModel.BuildText());
		stateModel.SetText3(localClosure.ScalarModel2.GetProvider());
		stateModel.SetVendorModel(localClosure.ScalarModel2.GetVendorModel());
		stateModel.SetToolNameModel(localClosure.ScalarModel2.GetToolNameModel());
		stateModel.SetText4(localClosure.ScalarModel2.GetText3());
		stateModel.SetFieldModel(localClosure.List.AsReadOnly());
		stateModel.SetString(ResolveString(localClosure.List));
		stateModel.SetCatalogIdModelManager(catalogIdModelManager);
		return stateModel;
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
			Width = coreKeyModel.Width
		};
	}

	internal static void ApplyGuidModel3(GuidModel3 guidModel3)
	{
		bool flag;
		if (!(flag = guidModel3 == null || guidModel3.GetModerateMode() != ModerateMode.Exact))
		{
			ScewinCurrentSelectionMode scewinCurrentSelectionMode = guidModel3.GetScewinCurrentSelectionMode();
			bool flag2 = ((scewinCurrentSelectionMode == ScewinCurrentSelectionMode.ScewinCurrentSelection || (uint)(scewinCurrentSelectionMode - 5) <= 1u) ? true : false);
			flag = !flag2;
		}
		bool flag3;
		if (!(flag3 = flag))
		{
			MissingMode state = guidModel3.State;
			bool flag2 = (((uint)state <= 2u || (uint)(state - 8) <= 1u) ? true : false);
			flag3 = flag2;
		}
		if (flag3)
		{
			throw new InvalidOperationException("AmdFirmwareCurrentValueUnknown");
		}
	}

	internal static long CreateInt64(string value)
	{
		if (!AmdFirmwareExportEmptyService.TryGetValue(value, out var count, out var _))
		{
			throw new InvalidOperationException("AmdFirmwareCurrentValueUnknown");
		}
		return count;
	}

	private static void AddEntry(List<FieldModel> items, FieldModel2 fieldModel2, GuidModel3 guidModel3, string text3, MissingMode missingMode, long? count5, string text6, string text7, long count8, string text9)
	{
		ApplyGuidModel3(guidModel3);
		if (!(guidModel3.GetText8() != fieldModel2.Token) && !(guidModel3.GetText7() != fieldModel2.Variable) && string.Equals(guidModel3.Guid, fieldModel2.Guid, StringComparison.OrdinalIgnoreCase) && !(guidModel3.GetText9() != fieldModel2.Offset) && !(guidModel3.Width != fieldModel2.Width))
		{
			if (!((text6 != null) ? Validate(guidModel3.GetText2(), text6) : (CreateInt64(guidModel3.GetText3()) == count5)))
			{
				MissingMode state = guidModel3.State;
				bool flag = (uint)(state - 15) <= 1u;
				string text10 = (flag ? guidModel3.State.ToString() : ((text6 != null) ? guidModel3.GetText3() : (((decimal)CreateInt64(guidModel3.GetText3()) / (decimal)count8).ToString(CultureInfo.InvariantCulture) + " " + text9)));
				string text11 = ((text6 != null) ? text3 : (((decimal)count5.Value / (decimal)count8).ToString(CultureInfo.InvariantCulture) + " " + text9));
				items.Add(new FieldModel
				{
					Field = fieldModel2.Field,
					CoreKey = (text7 ?? string.Empty),
					Kind = fieldModel2.Kind,
					Token = fieldModel2.Token,
					Variable = fieldModel2.Variable,
					Guid = fieldModel2.Guid,
					Offset = fieldModel2.Offset,
					Width = fieldModel2.Width,
					OldRaw = guidModel3.GetText3(),
					NewRaw = text3,
					OldState = guidModel3.State,
					NewState = missingMode,
					NewNumericValue = count5,
					NewOptionCode = text6,
					Preview = string.Format("{0}{1}: {2} → {3}", fieldModel2.Field, (text7 == null) ? string.Empty : (" " + text7), text10.Trim(), text11.Trim())
				});
			}
			return;
		}
		throw new InvalidOperationException("AmdFirmwareFieldIdentityMismatch");
	}

	internal static bool Validate(string value, string text)
	{
		if (long.TryParse(value?.Trim().Trim('[', ']'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result) && long.TryParse(text?.Trim().Trim('[', ']'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2))
		{
			return result == result2;
		}
		return false;
	}

	internal static IReadOnlyList<string> ResolveString(IEnumerable<FieldModel> items)
	{
		return items.Select((FieldModel fieldModel7) => fieldModel7.Preview ?? string.Format("{0}{1}: {2} → {3}", fieldModel7.Field, string.IsNullOrEmpty(fieldModel7.CoreKey) ? string.Empty : (" " + fieldModel7.CoreKey), fieldModel7.OldRaw, fieldModel7.NewRaw)).ToArray();
	}

	internal static FieldModel ResolveFieldModel(FieldModel fieldModel, GuidModel3 guidModel3, GuidModel3 guidModel32)
	{
		ApplyGuidModel3(guidModel3);
		List<FieldModel> list = new List<FieldModel>();
		bool flag;
		long? count = ((flag = fieldModel.Kind == EnumMode2.Enum) ? null : new long?(CreateInt64(guidModel3.GetText3())));
		string text = guidModel3.GetText4();
		bool flag2 = ((text == "mW" || text == "mA") ? true : false);
		long num = ((!flag2) ? 1 : 1000);
		AddEntry(list, new FieldModel2
		{
			Field = fieldModel.Field,
			Kind = fieldModel.Kind,
			Token = guidModel3.GetText8(),
			Variable = guidModel3.GetText7(),
			Guid = guidModel3.Guid,
			Offset = guidModel3.GetText9(),
			Width = guidModel3.Width
		}, guidModel32, flag ? guidModel3.GetText3() : count.Value.ToString(CultureInfo.InvariantCulture), guidModel3.State, count, flag ? guidModel3.GetText2() : null, string.IsNullOrEmpty(fieldModel.CoreKey) ? null : fieldModel.CoreKey, num, (num == 1000L) ? guidModel3.GetText4().Substring(1) : guidModel3.GetText4());
		return list.SingleOrDefault();
	}

	internal static bool Matches(FieldModel fieldModel, GuidModel3 guidModel3)
	{
		try
		{
			ApplyGuidModel3(guidModel3);
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(fieldModel.Variable) && (fieldModel.Variable != guidModel3.GetText7() || !string.Equals(fieldModel.Guid, guidModel3.Guid, StringComparison.OrdinalIgnoreCase) || fieldModel.Token != guidModel3.GetText8() || fieldModel.Offset != guidModel3.GetText9() || fieldModel.Width != guidModel3.Width))
		{
			return false;
		}
		if (fieldModel.Kind == EnumMode2.Enum)
		{
			if (fieldModel.NewOptionCode == null)
			{
				return string.Equals(guidModel3.GetText3().Trim(), fieldModel.NewRaw.Trim(), StringComparison.OrdinalIgnoreCase);
			}
			return Validate(guidModel3.GetText2(), fieldModel.NewOptionCode);
		}
		if (AmdFirmwareExportEmptyService.TryGetValue(guidModel3.GetText3(), out var count, out var text) && AmdFirmwareExportEmptyService.TryGetValue(fieldModel.NewRaw, out var count2, out text) && count == count2)
		{
			if (fieldModel.NewNumericValue.HasValue)
			{
				return count2 == fieldModel.NewNumericValue;
			}
			return true;
		}
		return false;
	}

	internal static void ApplyPboModeMode(PboModeMode pboModeMode, string text, string text2, MissingMode missingMode, ref LocalClosure localClosure)
	{
		if (!localClosure.CatalogIdModel.TryGetValuePboModeMode(pboModeMode, out var fieldModel))
		{
			throw new InvalidOperationException("AmdFirmwareFieldUnmapped");
		}
		AddEntry(localClosure.List, fieldModel, localClosure.ScalarModel2.ResolveGuidModel3(pboModeMode), text, missingMode, null, text2, null, 1L, string.Empty);
	}

	internal static void ApplyPboModeMode2(PboModeMode pboModeMode, long? count, long count2, string text3, ref LocalClosure localClosure)
	{
		if (count.HasValue)
		{
			if (!localClosure.CatalogIdModel.TryGetValuePboModeMode(pboModeMode, out var fieldModel))
			{
				throw new InvalidOperationException("AmdFirmwareFieldUnmapped");
			}
			long num = checked(count.Value * count2);
			long num2 = (1L << int.Parse(fieldModel.Width, NumberStyles.HexNumber, CultureInfo.InvariantCulture) * 8) - 1L;
			if (num < 0L || num > num2 || num == 4294967295L)
			{
				throw new InvalidOperationException("AmdFirmwareDesiredValueOutOfRange");
			}
			AddEntry(localClosure.List, fieldModel, localClosure.ScalarModel2.ResolveGuidModel3(pboModeMode), num.ToString(CultureInfo.InvariantCulture), (num == 0L) ? MissingMode.Zero : MissingMode.Numeric, num, null, null, count2, text3);
		}
	}

	internal static void RunAction(string value, int count, ref LocalClosure localClosure)
	{
		if (count >= -30 && count <= 30)
		{
			FieldModel2 fieldModel;
			FieldModel2 fieldModel2;
			GuidModel3 value2;
			GuidModel3 value3;
			if (value == null)
			{
				if (!localClosure.CatalogIdModel.TryGetValuePboModeMode(PboModeMode.CoAllCoreSign, out fieldModel) || !localClosure.CatalogIdModel.TryGetValuePboModeMode(PboModeMode.CoAllCoreMagnitude, out fieldModel2))
				{
					throw new InvalidOperationException("AmdFirmwareFieldUnmapped");
				}
				value2 = localClosure.ScalarModel2.GetGuidModel310();
				value3 = localClosure.ScalarModel2.GetGuidModel311();
			}
			else
			{
				if (!localClosure.CatalogIdModel.TryGetValueString(value, LegacySignedMarginMode.Sign, out var coreKeyModel) || !localClosure.CatalogIdModel.TryGetValueString(value, LegacySignedMarginMode.Magnitude, out var coreKeyModel2) || !localClosure.ScalarModel2.GetReadOnlyDictionary().TryGetValue(value, out value2) || !localClosure.ScalarModel2.GetReadOnlyDictionary2().TryGetValue(value, out value3))
				{
					throw new InvalidOperationException("AmdFirmwareCoreTopologyMappingUnknown");
				}
				fieldModel = ResolveFieldModel2(coreKeyModel, PboModeMode.CoPerCoreSign, EnumMode2.Enum);
				fieldModel2 = ResolveFieldModel2(coreKeyModel2, PboModeMode.CoPerCoreMagnitude, EnumMode2.Integer);
			}
			AddEntry(localClosure.List, fieldModel, value2, (count < 0) ? "Negative" : "Positive", (count < 0) ? MissingMode.Negative : MissingMode.Positive, null, (count < 0) ? "01" : "00", value, 1L, string.Empty);
			AddEntry(localClosure.List, fieldModel2, value3, Math.Abs(count).ToString(CultureInfo.InvariantCulture), (count == 0) ? MissingMode.Zero : MissingMode.Numeric, Math.Abs(count), null, value, 1L, "steps");
			return;
		}
		throw new InvalidOperationException("AmdFirmwareDesiredValueOutOfRange");
	}
}
