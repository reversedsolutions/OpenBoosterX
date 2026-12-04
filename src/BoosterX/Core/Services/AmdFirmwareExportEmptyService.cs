using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class AmdFirmwareExportEmptyService
{
	internal sealed class SubEntry
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private bool _flag;

		internal string GetText()
		{
			return _text;
		}

		internal void SetText(string value)
		{
			_text = value;
		}

		internal string GetText2()
		{
			return _text2;
		}

		internal void SetTextString(string value)
		{
			_text2 = value;
		}

		internal bool GetFlag()
		{
			return _flag;
		}

		internal void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	internal sealed class SubEntry2
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private string _text4 = string.Empty;

		private string _text5 = string.Empty;

		private bool _flag;

		private string _text6 = string.Empty;

		private bool _flag2;

		private string _text7 = string.Empty;

		private string _text8 = string.Empty;

		private readonly List<SubEntry> _list = new List<SubEntry>();

		private int _number;

		internal string GetText()
		{
			return _text;
		}

		internal void SetText(string value)
		{
			_text = value;
		}

		internal string GetText2()
		{
			return _text2;
		}

		internal void SetTextString(string value)
		{
			_text2 = value;
		}

		internal string GetText3()
		{
			return _text3;
		}

		internal void SetText2(string value)
		{
			_text3 = value;
		}

		internal string GetText4()
		{
			return _text4;
		}

		internal void SetText3(string value)
		{
			_text4 = value;
		}

		internal string GetText5()
		{
			return _text5;
		}

		internal void SetText4(string value)
		{
			_text5 = value;
		}

		internal bool GetFlag()
		{
			return _flag;
		}

		internal void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		internal string GetText6()
		{
			return _text6;
		}

		internal void SetText5(string value)
		{
			_text6 = value;
		}

		internal bool GetFlag2()
		{
			return _flag2;
		}

		internal void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		internal string GetText7()
		{
			return _text7;
		}

		internal void SetText6(string value)
		{
			_text7 = value;
		}

		internal string GetText8()
		{
			return _text8;
		}

		internal void SetText7(string value)
		{
			_text8 = value;
		}

		internal List<SubEntry> GetList()
		{
			return _list;
		}

		internal int GetNumber()
		{
			return _number;
		}

		internal void SetNumber(int value)
		{
			_number = value;
		}

		internal int CalculateValue(IReadOnlyList<string> items)
		{
			int i;
			for (i = GetNumber(); i + 1 < items.Count && !Validate(items[i + 1]); i++)
			{
			}
			return i;
		}
	}

	private static readonly Regex _regex = new Regex("^\\s*(?:Options?\\s*=\\s*)?(?<selected>\\*)?\\[(?<code>[^\\]]+)\\]\\s*(?<label>.+?)\\s*(?://.*)?$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex _regex2 = new Regex("\\{[^}]*\\}", RegexOptions.Compiled);

	private static readonly Regex _regex3 = new Regex("//\\s*AMISCE Utility\\.\\s*Ver\\s*(?<version>[0-9A-Za-z._-]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex4 = new Regex("HIICrc32\\s*=\\s*(?<crc>[0-9A-Fa-f]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly PboModeMode[] _pboModeModeArray = new PboModeMode[17]
	{
		PboModeMode.PboMode,
		PboModeMode.PboLimitsMode,
		PboModeMode.PptLimitWatts,
		PboModeMode.TdcLimitAmps,
		PboModeMode.EdcLimitAmps,
		PboModeMode.ThermalLimitCelsius,
		PboModeMode.Scalar,
		PboModeMode.BoostOverrideMhz,
		PboModeMode.CoMode,
		PboModeMode.CoAllCoreSign,
		PboModeMode.CoAllCoreMagnitude,
		PboModeMode.CoUnit,
		PboModeMode.ScalarControl,
		PboModeMode.BoostOverrideControl,
		PboModeMode.BoostPositiveMagnitude,
		PboModeMode.BoostNegativeMagnitude,
		PboModeMode.ThermalControl
	};

	internal ReasonModel10 MatchPattern(string value, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, VendorModel vendorModel, ToolNameModel toolNameModel, string text4)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return ReasonModel10.Create("AmdFirmwareExportEmpty");
		}
		if (catalogIdModel == null)
		{
			catalogIdModel = BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel.GetInstance();
		}
		if ((catalogIdModel.EvidenceStatus == ProposedMode.ReadbackReviewed || catalogIdModel.CodecId == "AodSetupRpl-owner-4.20-v1") && !catalogIdModel.Matches(vendorModel, toolNameModel, text4))
		{
			return ReasonModel10.Create("AmdFirmwareMappingIdentityMismatch");
		}
		List<SubEntry2> list = MatchPattern3(value.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'));
		if (list.Count == 0)
		{
			return ReasonModel10.Create("AmdFirmwareExportMalformed");
		}
		ToolNameModel toolNameModel2 = toolNameModel ?? MatchPatternString(value) ?? catalogIdModel.TargetTool ?? ToolNameModel.GetInstance();
		Match match = _regex4.Match(value);
		string text5 = ((match == null || !match.Success) ? string.Empty : match.Groups["crc"].Value);
		List<DetailModel> list2 = new List<DetailModel>();
		Dictionary<PboModeMode, GuidModel3> dictionary = new Dictionary<PboModeMode, GuidModel3>();
		PboModeMode[] pboModeModeArray = _pboModeModeArray;
		foreach (PboModeMode pboModeMode in pboModeModeArray)
		{
			if (pboModeMode < PboModeMode.ScalarControl || catalogIdModel.CreateBoolean(pboModeMode))
			{
				dictionary[pboModeMode] = ResolveGuidModel3PboModeMode(pboModeMode, catalogIdModel, list, list2);
			}
		}
		if (catalogIdModel.CodecId == "AodSetupRpl-owner-4.20-v1")
		{
			pboModeModeArray = new PboModeMode[3]
			{
				PboModeMode.PptLimitWatts,
				PboModeMode.TdcLimitAmps,
				PboModeMode.EdcLimitAmps
			};
			foreach (PboModeMode key in pboModeModeArray)
			{
				if (dictionary[key].GetNullable() == 4294967295L)
				{
					dictionary[key] = ResolveGuidModel3(dictionary[key], MissingMode.Sentinel, "FirmwareSentinelUnresolved");
				}
			}
			ApplyDictionary(dictionary, PboModeMode.ThermalLimitCelsius, PboModeMode.ThermalControl, MissingMode.Manual);
			ApplyDictionary(dictionary, PboModeMode.Scalar, PboModeMode.ScalarControl, MissingMode.Manual);
			ApplyDictionary(dictionary, PboModeMode.BoostPositiveMagnitude, PboModeMode.BoostOverrideControl, MissingMode.Positive);
			ApplyDictionary(dictionary, PboModeMode.BoostNegativeMagnitude, PboModeMode.BoostOverrideControl, MissingMode.Negative);
		}
		GuidModel3 guidModel = dictionary[PboModeMode.PboMode];
		GuidModel3 guidModel2 = dictionary[PboModeMode.PboLimitsMode];
		GuidModel3 guidModel3 = ResolveGuidModel37(dictionary[PboModeMode.PptLimitWatts], catalogIdModel, PboModeMode.PptLimitWatts, dictionary, list2);
		GuidModel3 guidModel4 = ResolveGuidModel37(dictionary[PboModeMode.TdcLimitAmps], catalogIdModel, PboModeMode.TdcLimitAmps, dictionary, list2);
		GuidModel3 guidModel5 = ResolveGuidModel37(dictionary[PboModeMode.EdcLimitAmps], catalogIdModel, PboModeMode.EdcLimitAmps, dictionary, list2);
		GuidModel3 guidModel6 = dictionary[PboModeMode.CoMode];
		GuidModel3 guidModel7 = ResolveGuidModel37(dictionary[PboModeMode.CoAllCoreSign], catalogIdModel, PboModeMode.CoAllCoreSign, dictionary, list2);
		GuidModel3 guidModel8 = ResolveGuidModel37(dictionary[PboModeMode.CoAllCoreMagnitude], catalogIdModel, PboModeMode.CoAllCoreMagnitude, dictionary, list2);
		GuidModel3 guidModel9 = dictionary[PboModeMode.CoUnit];
		string text6 = FormatTextGuidModel3(guidModel9, catalogIdModel, PboModeMode.CoAllCoreMargin);
		StateModel11 stateModel = ResolveStateModel11(catalogIdModel, list, guidModel6, guidModel7, guidModel8, text6, list2);
		Dictionary<string, GuidModel3> dictionary2 = new Dictionary<string, GuidModel3>(StringComparer.Ordinal);
		Dictionary<string, GuidModel3> dictionary3 = new Dictionary<string, GuidModel3>(StringComparer.Ordinal);
		Dictionary<string, StateModel11> readOnlyDictionary = ResolveDictionary(catalogIdModel, list, guidModel6, dictionary2, dictionary3, text6, list2);
		ScalarModel2 scalarModel = new ScalarModel2();
		scalarModel.SetText("2");
		scalarModel.SetVendorModel(vendorModel ?? catalogIdModel.TargetBoard ?? VendorModel.GetInstance());
		scalarModel.SetToolNameModel(toolNameModel2);
		scalarModel.SetTextString(CryptoHelper12.ComputeHash(value));
		scalarModel.SetText2(text5);
		scalarModel.SetText3(catalogIdModel.CatalogId);
		scalarModel.SetText4(catalogIdModel.BuildText());
		scalarModel.SetText5((!string.IsNullOrWhiteSpace(text4)) ? text4 : (catalogIdModel.IsSyntheticFixture ? catalogIdModel.ProviderId : string.Empty));
		scalarModel.SetFlag(catalogIdModel.IsSyntheticFixture);
		scalarModel.SetGuidModel3(guidModel);
		scalarModel.SetGuidModel32(guidModel2);
		scalarModel.SetGuidModel33(guidModel3);
		scalarModel.SetGuidModel34(guidModel4);
		scalarModel.SetGuidModel35(guidModel5);
		scalarModel.SetGuidModel36(dictionary[PboModeMode.ThermalLimitCelsius]);
		scalarModel.Scalar = dictionary[PboModeMode.Scalar];
		scalarModel.SetGuidModel37(dictionary[PboModeMode.BoostOverrideMhz]);
		scalarModel.SetGuidModel38(guidModel6);
		scalarModel.SetGuidModel39(guidModel9);
		scalarModel.SetGuidModel310(guidModel7);
		scalarModel.SetGuidModel311(guidModel8);
		scalarModel.SetStateModel11(stateModel);
		scalarModel.SetReadOnlyDictionary(dictionary2);
		scalarModel.SetReadOnlyDictionary2(dictionary3);
		scalarModel.SetReadOnlyDictionary3(readOnlyDictionary);
		scalarModel.SetReadOnlyDictionary4(dictionary.Where((KeyValuePair<PboModeMode, GuidModel3> keyValuePair13) => keyValuePair13.Key >= PboModeMode.ScalarControl).ToDictionary((KeyValuePair<PboModeMode, GuidModel3> keyValuePair14) => keyValuePair14.Key, (KeyValuePair<PboModeMode, GuidModel3> keyValuePair15) => keyValuePair15.Value));
		scalarModel.SetDetailModel(list2);
		ScalarModel2 scalarModel2 = scalarModel;
		scalarModel2.SetText6(CryptoHelper12.ComputeHash(CryptoHelper12.FormatTextScalarModel2(scalarModel2)));
		ReasonModel10 reasonModel = new ReasonModel10();
		reasonModel.SetFlag(enabled: true);
		reasonModel.Reason = "amdscewin-parser-v2";
		reasonModel.SetScalarModel2(scalarModel2);
		return reasonModel;
	}

	private static void ApplyDictionary(Dictionary<PboModeMode, GuidModel3> map, PboModeMode pboModeMode, PboModeMode pboModeMode2, MissingMode missingMode)
	{
		GuidModel3 guidModel = map[pboModeMode];
		MissingMode state = guidModel.State;
		bool flag = (uint)(state - 6) <= 1u;
		if (flag && map[pboModeMode2].State != missingMode)
		{
			GuidModel3 guidModel2 = guidModel;
			state = map[pboModeMode2].State;
			flag = (uint)state <= 2u;
			map[pboModeMode] = ResolveGuidModel3(guidModel2, flag ? MissingMode.DependencyUnresolved : MissingMode.InactiveByMode, pboModeMode2.ToString() + "=" + map[pboModeMode2].GetText3());
		}
	}

	private static GuidModel3 ResolveGuidModel3(GuidModel3 guidModel3, MissingMode missingMode, string text2)
	{
		GuidModel3 guidModel4 = new GuidModel3();
		guidModel4.SetPboModeMode(guidModel3.GetPboModeMode());
		guidModel4.State = missingMode;
		guidModel4.SetText2(guidModel3.GetText3());
		guidModel4.SetInt64(null);
		guidModel4.SetText3(guidModel3.GetText4());
		guidModel4.SetText(guidModel3.GetText());
		guidModel4.SetTextString(guidModel3.GetText2());
		guidModel4.SetScewinCurrentSelectionMode(guidModel3.GetScewinCurrentSelectionMode());
		guidModel4.SetModerateMode(guidModel3.GetModerateMode());
		guidModel4.SetText5(text2);
		guidModel4.SetText6(guidModel3.GetText7());
		guidModel4.Guid = guidModel3.Guid;
		guidModel4.SetText7(guidModel3.GetText8());
		guidModel4.SetText8(guidModel3.GetText9());
		guidModel4.Width = guidModel3.Width;
		guidModel4.SetText4(guidModel3.GetText5());
		guidModel4.SetFlag(guidModel3.GetFlag());
		return guidModel4;
	}

	private static ToolNameModel MatchPatternString(string value)
	{
		Match match = _regex3.Match(value);
		if (!match.Success)
		{
			return null;
		}
		return new ToolNameModel
		{
			ToolName = "AMISCE Utility",
			Version = match.Groups["version"].Value
		};
	}

	internal static string MatchPattern2(string value, IReadOnlyList<FieldModel> items)
	{
		if (items != null && items.Count != 0)
		{
			string[] array = value.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
			List<SubEntry2> list = MatchPattern3(array);
			if (list.Count == 0)
			{
				throw new InvalidOperationException("Export contains no settings.");
			}
			List<string> list2 = array.Take(list[0].GetNumber()).Where((string value16) => !value16.TrimStart().StartsWith("// Variable", StringComparison.OrdinalIgnoreCase) && !value16.TrimStart().StartsWith("// GUID", StringComparison.OrdinalIgnoreCase)).ToList();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (FieldModel fieldModel in items)
			{
				if (!new string[5] { fieldModel.Token, fieldModel.Variable, fieldModel.Guid, fieldModel.Offset, fieldModel.Width }.Any(string.IsNullOrWhiteSpace))
				{
					List<SubEntry2> list3 = ResolveSubEntry2(list, fieldModel.Token, string.Empty, fieldModel.Variable, fieldModel.Guid, fieldModel.Offset, fieldModel.Width);
					if (list3.Count == 1 && hashSet.Add(list3[0].GetNumber()))
					{
						SubEntry2 subEntry7 = list3[0];
						GuidModel3 guidModel = ResolveGuidModel34(fieldModel.Field, fieldModel.Kind, subEntry7, new List<DetailModel>());
						bool num;
						if (fieldModel.Kind != 0)
						{
							if (!TryGetValue(guidModel.GetText3(), out var count, out var text) || !TryGetValue(fieldModel.OldRaw, out var count2, out text))
							{
								goto IL_04a8;
							}
							num = count == count2;
						}
						else
						{
							num = string.Equals(FormatText5(guidModel.GetText3()), FormatText5(fieldModel.OldRaw), StringComparison.OrdinalIgnoreCase);
						}
						if (num)
						{
							if (fieldModel.Kind == EnumMode2.Enum || !fieldModel.NewNumericValue.HasValue || AmdFirmwareCoModeRequiredHelper.CreateInt64(fieldModel.NewRaw) == fieldModel.NewNumericValue)
							{
								SubEntry subEntry8 = null;
								if (subEntry7.GetList().Count > 0)
								{
									List<SubEntry> list4 = subEntry7.GetList().Where(delegate(SubEntry subEntry6)
									{
										if (fieldModel.NewOptionCode == null)
										{
											if (!string.Equals(FormatText5(subEntry6.GetText2()), FormatText5(fieldModel.NewRaw), StringComparison.OrdinalIgnoreCase))
											{
												return string.Equals(FormatText5(subEntry6.GetText()), FormatText5(fieldModel.NewRaw), StringComparison.OrdinalIgnoreCase);
											}
											return true;
										}
										return AmdFirmwareCoModeRequiredHelper.Validate(subEntry6.GetText(), fieldModel.NewOptionCode) && string.Equals(subEntry6.GetText2(), fieldModel.NewRaw, StringComparison.OrdinalIgnoreCase);
									}).ToList();
									if (list4.Count != 1)
									{
										throw new InvalidOperationException("Firmware option is not unique.");
									}
									subEntry8 = list4[0];
								}
								else if (!subEntry7.GetFlag())
								{
									throw new InvalidOperationException("Firmware value field missing.");
								}
								list2.Add("// GUID = " + subEntry7.GetText8());
								list2.Add("// Variable = " + subEntry7.GetText7());
								for (int i = subEntry7.GetNumber(); i <= subEntry7.CalculateValue(array); i++)
								{
									string text2 = array[i];
									Match match = _regex.Match(text2);
									if (match.Success)
									{
										bool flag = string.Equals(match.Groups["code"].Value.Trim(), subEntry8.GetText(), StringComparison.OrdinalIgnoreCase);
										list2.Add((text2.TrimStart().StartsWith("Options", StringComparison.OrdinalIgnoreCase) ? "Options = " : "          ") + (flag ? "*" : string.Empty) + "[" + match.Groups["code"].Value + "]" + match.Groups["label"].Value);
										continue;
									}
									string text3;
									if (text2.TrimStart().StartsWith("Value", StringComparison.OrdinalIgnoreCase))
									{
										if (subEntry8 != null)
										{
											text3 = subEntry8.GetText();
											if (text3 != null)
											{
												goto IL_0446;
											}
										}
										text3 = "<" + AmdFirmwareCoModeRequiredHelper.CreateInt64(fieldModel.NewRaw).ToString(CultureInfo.InvariantCulture) + ">";
										goto IL_0446;
									}
									list2.Add(text2);
									continue;
									IL_0446:
									list2.Add("Value = " + text3);
								}
								list2.Add(string.Empty);
								continue;
							}
							throw new InvalidOperationException("Firmware encoded value disagrees with the typed patch.");
						}
						goto IL_04a8;
					}
					throw new InvalidOperationException("Ambiguous or duplicate firmware patch.");
				}
				throw new InvalidOperationException("Exact firmware field identity is incomplete.");
				IL_04a8:
				throw new InvalidOperationException("Firmware source value changed.");
			}
			return string.Join(Environment.NewLine, list2);
		}
		throw new InvalidOperationException("No firmware patches selected.");
	}

	private static List<SubEntry2> MatchPattern3(IReadOnlyList<string> items)
	{
		List<SubEntry2> list = new List<SubEntry2>();
		string text = string.Empty;
		string text2 = string.Empty;
		for (int i = 0; i < items.Count; i++)
		{
			string text3 = items[i].TrimStart();
			if (text3.StartsWith("// Variable", StringComparison.OrdinalIgnoreCase))
			{
				text = FormatTextString(items[i], flag: true);
			}
			else if (text3.StartsWith("// GUID", StringComparison.OrdinalIgnoreCase))
			{
				text2 = FormatTextString(items[i], flag: true);
			}
			else
			{
				if (!text3.StartsWith("Setup Question", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				SubEntry2 subEntry = new SubEntry2();
				subEntry.SetNumber(i);
				subEntry.SetText6(text);
				subEntry.SetText7(text2);
				subEntry.SetText(NormalizeText(FormatTextString(items[i], flag: false)));
				SubEntry2 subEntry2 = subEntry;
				for (int j = i; j < items.Count && (j <= i || !Validate(items[j])); j++)
				{
					string text4 = items[j];
					string text5 = text4.Trim();
					if (text5.StartsWith("Token", StringComparison.OrdinalIgnoreCase))
					{
						subEntry2.SetTextString(FormatTextString(text4, flag: true));
					}
					else if (text5.StartsWith("Offset", StringComparison.OrdinalIgnoreCase))
					{
						subEntry2.SetText2(FormatTextString(text4, flag: true));
					}
					else if (text5.StartsWith("Width", StringComparison.OrdinalIgnoreCase))
					{
						subEntry2.SetText3(FormatTextString(text4, flag: true));
					}
					else if (text5.StartsWith("Value", StringComparison.OrdinalIgnoreCase))
					{
						subEntry2.SetText4(FormatTextString(text4, flag: true));
						subEntry2.SetFlag(enabled: true);
					}
					else if (text5.StartsWith("BIOS Default", StringComparison.OrdinalIgnoreCase))
					{
						subEntry2.SetText5(FormatTextString(text4, flag: true));
						subEntry2.SetFlagBoolean(enabled: true);
					}
					Match match = _regex.Match(text4);
					if (match.Success)
					{
						List<SubEntry> list2 = subEntry2.GetList();
						SubEntry subEntry3 = new SubEntry();
						subEntry3.SetText(match.Groups["code"].Value.Trim());
						subEntry3.SetTextString(match.Groups["label"].Value.Trim());
						subEntry3.SetFlag(match.Groups["selected"].Success);
						list2.Add(subEntry3);
					}
				}
				list.Add(subEntry2);
				i = subEntry2.CalculateValue(items);
			}
		}
		return list;
	}

	private static GuidModel3 ResolveGuidModel3PboModeMode(PboModeMode pboModeMode, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, IReadOnlyList<SubEntry2> items, List<DetailModel> items2)
	{
		IReadOnlyList<FieldModel2> readOnlyList = catalogIdModel.CreateFieldModel2(pboModeMode);
		if (readOnlyList.Count == 0)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldUnmapped", pboModeMode, string.Empty, catalogIdModel.CatalogId));
			GuidModel3 guidModel = new GuidModel3();
			guidModel.SetPboModeMode(pboModeMode);
			guidModel.State = MissingMode.Unknown;
			guidModel.SetText5("AmdFirmwareFieldUnmapped");
			return guidModel;
		}
		List<GuidModel3> list = new List<GuidModel3>(readOnlyList.Count);
		foreach (FieldModel2 item in readOnlyList)
		{
			list.Add(ResolveGuidModel33(pboModeMode, item.Kind, item.Token, item.DisplayName, item.Variable, item.Guid, item.Offset, item.Width, item.Unit, catalogIdModel, items, items2));
		}
		return ResolveGuidModel32(pboModeMode, list, items2);
	}

	private static GuidModel3 ResolveGuidModel32(PboModeMode pboModeMode, IReadOnlyList<GuidModel3> items, List<DetailModel> items2)
	{
		List<GuidModel3> list = items.Where((GuidModel3 guidModel317) => IsValidMissingMode(guidModel317.State)).ToList();
		if (list.Count == 1)
		{
			return list[0];
		}
		if (list.Count > 1)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldAmbiguous", pboModeMode, string.Empty, "MultipleMappingVariants"));
			GuidModel3 guidModel321 = new GuidModel3();
			guidModel321.SetPboModeMode(pboModeMode);
			guidModel321.State = MissingMode.Ambiguous;
			guidModel321.SetText5("AmdFirmwareFieldAmbiguous");
			guidModel321.SetString(list.Select((GuidModel3 guidModel318) => FormatText7(guidModel318.GetText8(), string.Empty, guidModel318.GetText7(), guidModel318.GetText9(), guidModel318.Width)).ToList());
			return guidModel321;
		}
		GuidModel3 guidModel322 = items.FirstOrDefault((GuidModel3 guidModel319) => guidModel319.State == MissingMode.Ambiguous);
		if (guidModel322 != null)
		{
			return guidModel322;
		}
		GuidModel3 guidModel323 = items.FirstOrDefault((GuidModel3 guidModel320) => guidModel320.State == MissingMode.Unknown);
		if (guidModel323 != null)
		{
			return guidModel323;
		}
		return items[0];
	}

	private static GuidModel3 ResolveGuidModel33(PboModeMode pboModeMode, EnumMode2 enumMode2, string text2, string text3, string text4, string text5, string text6, string text7, string text8, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, IReadOnlyList<SubEntry2> items, List<DetailModel> items2)
	{
		if (string.IsNullOrWhiteSpace(text2) && string.IsNullOrWhiteSpace(text3))
		{
			items2.Add(ResolveDetailModel("AmdFirmwareMappingIncomplete", pboModeMode, string.Empty, catalogIdModel.CatalogId));
			GuidModel3 guidModel = new GuidModel3();
			guidModel.SetPboModeMode(pboModeMode);
			guidModel.State = MissingMode.Unknown;
			guidModel.SetText5("AmdFirmwareMappingIncomplete");
			return guidModel;
		}
		List<SubEntry2> list = ResolveSubEntry2(items, text2, text3, text4, text5, text6, text7);
		if (list.Count == 0)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldMissing", pboModeMode, string.Empty, FormatText7(text2, text3, text4, text6, text7)));
			GuidModel3 guidModel2 = new GuidModel3();
			guidModel2.SetPboModeMode(pboModeMode);
			guidModel2.State = MissingMode.Missing;
			guidModel2.SetText5("AmdFirmwareFieldMissing");
			return guidModel2;
		}
		if (list.Count > 1)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldAmbiguous", pboModeMode, string.Empty, FormatText7(text2, text3, text4, text6, text7)));
			GuidModel3 guidModel3 = new GuidModel3();
			guidModel3.SetPboModeMode(pboModeMode);
			guidModel3.State = MissingMode.Ambiguous;
			guidModel3.SetText5("AmdFirmwareFieldAmbiguous");
			guidModel3.SetString(ResolveString(list));
			return guidModel3;
		}
		SubEntry2 subEntry24 = list[0];
		GuidModel3 guidModel4 = ResolveGuidModel34(pboModeMode, enumMode2, subEntry24, items2);
		GuidModel3 guidModel5 = new GuidModel3();
		guidModel5.SetText(subEntry24.GetText());
		guidModel5.SetTextString(subEntry24.GetList().Any((SubEntry subEntry21) => subEntry21.GetFlag()) ? string.Join(",", subEntry24.GetList().Where((SubEntry subEntry22) => subEntry22.GetFlag()).Select((SubEntry subEntry23) => subEntry23.GetText())) : subEntry24.GetText5());
		guidModel5.SetPboModeMode(guidModel4.GetPboModeMode());
		guidModel5.State = guidModel4.State;
		guidModel5.SetText2(guidModel4.GetText3());
		guidModel5.SetInt64(guidModel4.GetNullable());
		guidModel5.SetText3(text8 ?? string.Empty);
		guidModel5.SetScewinCurrentSelectionMode(IsValidMissingMode(guidModel4.State) ? ResolveScewinCurrentSelectionMode(catalogIdModel) : ScewinCurrentSelectionMode.None);
		guidModel5.SetModerateMode(string.IsNullOrWhiteSpace(text2) ? ModerateMode.Moderate : ModerateMode.Exact);
		guidModel5.SetText4(subEntry24.GetText6());
		guidModel5.SetFlag(subEntry24.GetFlag2());
		guidModel5.SetString(guidModel4.GetReadOnlyList());
		guidModel5.SetText5(guidModel4.GetText6());
		guidModel5.SetDisabledMode2(guidModel4.GetDisabledMode2());
		guidModel5.SetZeroMode(guidModel4.GetZeroMode());
		guidModel5.SetText6(subEntry24.GetText7());
		guidModel5.Guid = subEntry24.GetText8();
		guidModel5.SetText7(subEntry24.GetText2());
		guidModel5.SetText8(subEntry24.GetText3());
		guidModel5.Width = subEntry24.GetText4();
		return guidModel5;
	}

	private static GuidModel3 ResolveGuidModel34(PboModeMode pboModeMode, EnumMode2 enumMode2, SubEntry2 subEntry2, List<DetailModel> items)
	{
		List<SubEntry> list = subEntry2.GetList().Where((SubEntry subEntry24) => subEntry24.GetFlag()).ToList();
		if (list.Count > 1)
		{
			items.Add(ResolveDetailModel("AmdFirmwareCurrentSelectionConflict", pboModeMode, string.Empty, "MultipleSelectedOptions"));
			GuidModel3 guidModel = new GuidModel3();
			guidModel.SetPboModeMode(pboModeMode);
			guidModel.State = MissingMode.Ambiguous;
			guidModel.SetText5("AmdFirmwareCurrentSelectionConflict");
			guidModel.SetString(list.Select((SubEntry subEntry25) => subEntry25.GetText2()).ToList());
			return guidModel;
		}
		string text = ((list.Count == 1) ? list[0].GetText2() : (subEntry2.GetFlag() ? subEntry2.GetText5() : string.Empty));
		GuidModel3 guidModel2;
		if (list.Count == 1 && subEntry2.GetFlag())
		{
			string text2 = subEntry2.GetText5();
			bool flag = string.Equals(FormatText5(text2), FormatText5(list[0].GetText2()), StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(FormatText5(text2), FormatText5(list[0].GetText()), StringComparison.OrdinalIgnoreCase);
			if (!string.IsNullOrWhiteSpace(text2) && !flag && !flag2)
			{
				items.Add(ResolveDetailModel("AmdFirmwareCurrentSelectionConflict", pboModeMode, string.Empty, text2));
				guidModel2 = new GuidModel3();
				guidModel2.SetPboModeMode(pboModeMode);
				guidModel2.State = MissingMode.Ambiguous;
				guidModel2.SetText5("AmdFirmwareCurrentSelectionConflict");
				guidModel2.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[2]
				{
					list[0].GetText2(),
					text2
				}));
				return guidModel2;
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			items.Add(ResolveDetailModel("AmdFirmwareFieldValueEmpty", pboModeMode, string.Empty, FormatText7(subEntry2.GetText2(), subEntry2.GetText(), subEntry2.GetText7(), subEntry2.GetText3(), subEntry2.GetText4())));
			GuidModel3 guidModel3 = new GuidModel3();
			guidModel3.SetPboModeMode(pboModeMode);
			guidModel3.State = MissingMode.Missing;
			guidModel3.SetText5("AmdFirmwareFieldValueEmpty");
			return guidModel3;
		}
		switch (enumMode2)
		{
		default:
		{
			GuidModel3 guidModel4 = new GuidModel3();
			guidModel4.SetPboModeMode(pboModeMode);
			guidModel4.State = MissingMode.Unknown;
			guidModel4.SetText2(text);
			guidModel2 = guidModel4;
			break;
		}
		case EnumMode2.Enum:
			guidModel2 = ResolveGuidModel35(pboModeMode, text);
			break;
		case EnumMode2.Integer:
			guidModel2 = ResolveGuidModel36(pboModeMode, text);
			break;
		case EnumMode2.SignedMargin:
			guidModel2 = ResolveGuidModel36(pboModeMode, text);
			break;
		}
		GuidModel3 guidModel5 = guidModel2;
		GuidModel3 guidModel6 = new GuidModel3();
		guidModel6.SetPboModeMode(guidModel5.GetPboModeMode());
		guidModel6.State = guidModel5.State;
		guidModel6.SetText2(text);
		guidModel6.SetInt64(guidModel5.GetNullable());
		guidModel6.SetDisabledMode2(guidModel5.GetDisabledMode2());
		guidModel6.SetZeroMode(guidModel5.GetZeroMode());
		guidModel6.SetString(guidModel5.GetReadOnlyList());
		guidModel6.SetText5(guidModel5.GetText6());
		return guidModel6;
	}

	private static GuidModel3 ResolveGuidModel35(PboModeMode pboModeMode, string text)
	{
		string text2 = FormatText4(text);
		if (pboModeMode == PboModeMode.Scalar && text2.EndsWith("X", StringComparison.Ordinal) && int.TryParse(text2.Substring(0, text2.Length - 1), out var result) && result >= 1 && result <= 10)
		{
			GuidModel3 guidModel = new GuidModel3();
			guidModel.SetPboModeMode(pboModeMode);
			guidModel.State = MissingMode.Numeric;
			guidModel.SetInt64(result);
			return guidModel;
		}
		DisabledMode2 disabledMode = DisabledMode2.Unknown;
		ZeroMode zeroMode = ZeroMode.Unknown;
		MissingMode missingMode;
		switch (text2)
		{
		case "AUTO":
			missingMode = MissingMode.Auto;
			disabledMode = DisabledMode2.Auto;
			break;
		case "MANUAL":
			missingMode = MissingMode.Manual;
			break;
		case "ENABLE":
		case "ENABLED":
			missingMode = MissingMode.Enabled;
			break;
		case "PERCCD":
		case "PER-CCD":
		case "PER CCD":
			missingMode = ((pboModeMode != PboModeMode.CoMode) ? MissingMode.Unknown : MissingMode.Enabled);
			disabledMode = ((pboModeMode == PboModeMode.CoMode) ? DisabledMode2.PerCcd : DisabledMode2.Unknown);
			break;
		case "ENABLED (NEGATIVE)":
		case "NEGATIVE":
			missingMode = MissingMode.Negative;
			zeroMode = ZeroMode.Negative;
			break;
		case "ADVANCED":
			missingMode = MissingMode.Advanced;
			break;
		case "ENABLED (POSITIVE)":
		case "POSITIVE":
			missingMode = MissingMode.Positive;
			zeroMode = ZeroMode.Positive;
			break;
		case "DISABLE":
		case "DISABLED":
			missingMode = MissingMode.Disabled;
			disabledMode = DisabledMode2.Disabled;
			break;
		case "PERCORE":
		case "PER CORE":
		case "PER-CORE":
		case "PER CORES":
			missingMode = ((pboModeMode != PboModeMode.CoMode) ? MissingMode.Unknown : MissingMode.Enabled);
			disabledMode = ((pboModeMode == PboModeMode.CoMode) ? DisabledMode2.PerCore : DisabledMode2.Unknown);
			break;
		case "ALLCORE":
		case "ALL CORE":
		case "ALL-CORE":
		case "ALLCORES":
		case "ALL CORES":
		case "ALL-CORES":
			missingMode = ((pboModeMode != PboModeMode.CoMode) ? MissingMode.Unknown : MissingMode.Enabled);
			disabledMode = ((pboModeMode == PboModeMode.CoMode) ? DisabledMode2.AllCore : DisabledMode2.Unknown);
			break;
		case "MOTHERBOARD":
			missingMode = MissingMode.Motherboard;
			break;
		default:
		{
			if (TryGetValue(text, out var count, out var text3))
			{
				GuidModel3 guidModel2 = new GuidModel3();
				guidModel2.SetPboModeMode(pboModeMode);
				guidModel2.State = ((count == 0L) ? MissingMode.Zero : MissingMode.Numeric);
				guidModel2.SetInt64(count);
				guidModel2.SetText5((text3.Length > 0) ? text3 : "AmdFirmwareEnumNumericRaw");
				return guidModel2;
			}
			missingMode = MissingMode.Unknown;
			break;
		}
		}
		GuidModel3 guidModel3 = new GuidModel3();
		guidModel3.SetPboModeMode(pboModeMode);
		guidModel3.State = missingMode;
		guidModel3.SetDisabledMode2(disabledMode);
		guidModel3.SetZeroMode(zeroMode);
		guidModel3.SetText5((missingMode == MissingMode.Unknown) ? "AmdFirmwareEnumUnknown" : string.Empty);
		return guidModel3;
	}

	private static GuidModel3 ResolveGuidModel36(PboModeMode pboModeMode, string text)
	{
		bool flag;
		switch (FormatText4(text))
		{
		case "AUTO":
		{
			GuidModel3 guidModel = new GuidModel3();
			guidModel.SetPboModeMode(pboModeMode);
			guidModel.State = MissingMode.Auto;
			return guidModel;
		}
		default:
			flag = false;
			break;
		case "DISABLED":
		case "DISABLE":
			flag = true;
			break;
		}
		if (flag)
		{
			GuidModel3 guidModel2 = new GuidModel3();
			guidModel2.SetPboModeMode(pboModeMode);
			guidModel2.State = MissingMode.Disabled;
			return guidModel2;
		}
		if (!TryGetValue(text, out var count, out var text2))
		{
			GuidModel3 guidModel3 = new GuidModel3();
			guidModel3.SetPboModeMode(pboModeMode);
			guidModel3.State = MissingMode.Unknown;
			guidModel3.SetText5("AmdFirmwareNumericUnparseable");
			return guidModel3;
		}
		GuidModel3 guidModel4 = new GuidModel3();
		guidModel4.SetPboModeMode(pboModeMode);
		guidModel4.State = ((count == 0L) ? MissingMode.Zero : MissingMode.Numeric);
		guidModel4.SetInt64(count);
		guidModel4.SetText5(text2);
		return guidModel4;
	}

	internal static bool TryGetValue(string value, out long count, out string text2)
	{
		count = 0L;
		text2 = string.Empty;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text3 = value.Trim();
		bool flag = false;
		if (text3.Length >= 2 && text3[0] == '<' && text3[text3.Length - 1] == '>')
		{
			text3 = text3.Substring(1, text3.Length - 2).Trim();
		}
		else if (text3.Length >= 2 && text3[0] == '[' && text3[text3.Length - 1] == ']')
		{
			text3 = text3.Substring(1, text3.Length - 2).Trim();
			flag = true;
		}
		if (text3.Length == 0)
		{
			return false;
		}
		bool num = (flag ? long.TryParse(text3, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count) : long.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out count));
		if (num && flag)
		{
			text2 = "AmdFirmwareValueHexEncoded";
		}
		return num;
	}

	private static GuidModel3 ResolveGuidModel37(GuidModel3 guidModel3, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, PboModeMode pboModeMode, IReadOnlyDictionary<PboModeMode, GuidModel3> map, List<DetailModel> items)
	{
		if (guidModel3 != null && catalogIdModel.TryGetValue(pboModeMode, out var pboLimitsVisibleMode, out var pboModeMode2))
		{
			MissingMode state = guidModel3.State;
			if ((state == MissingMode.Missing || state == MissingMode.Ambiguous) ? true : false)
			{
				return guidModel3;
			}
			if (!map.TryGetValue(pboModeMode2, out var value))
			{
				items.Add(ResolveDetailModel("AmdFirmwareDependencyUnresolved", pboModeMode, string.Empty, pboModeMode2.ToString()));
				return ResolveGuidModel38(guidModel3, MissingMode.DependencyUnresolved, "AmdFirmwareDependencyUnresolved");
			}
			(bool, bool) tuple = ResolveValueTuple(pboLimitsVisibleMode, value);
			var (flag, _) = tuple;
			if (tuple.Item2)
			{
				return guidModel3;
			}
			string text = (flag ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved");
			items.Add(ResolveDetailModel(text, pboModeMode, string.Empty, pboModeMode2.ToString()));
			return ResolveGuidModel38(guidModel3, flag ? MissingMode.InactiveByMode : MissingMode.DependencyUnresolved, text);
		}
		return guidModel3;
	}

	private static (bool, bool) ResolveValueTuple(PboLimitsVisibleMode pboLimitsVisibleMode, GuidModel3 guidModel3)
	{
		switch (pboLimitsVisibleMode)
		{
		default:
			return (true, true);
		case PboLimitsVisibleMode.PboLimitsVisible:
		{
			MissingMode state2 = guidModel3.State;
			bool item3 = (((uint)(state2 - 3) <= 2u || state2 == MissingMode.Advanced) ? true : false);
			bool item2 = item3;
			MissingMode state = guidModel3.State;
			bool item = ((state == MissingMode.Enabled || state == MissingMode.Advanced) ? true : false);
			return (item2, item);
		}
		case PboLimitsVisibleMode.CoMarginsVisible:
		{
			DisabledMode2 disabledMode = guidModel3.GetDisabledMode2();
			bool item = (uint)(disabledMode - 2) <= 3u;
			bool item2 = item;
			DisabledMode2 disabledMode2 = guidModel3.GetDisabledMode2();
			bool item3 = (uint)(disabledMode2 - 3) <= 1u;
			return (item2, item3);
		}
		case PboLimitsVisibleMode.CoPerCoreVisible:
		{
			DisabledMode2 disabledMode2 = guidModel3.GetDisabledMode2();
			bool item3 = (uint)(disabledMode2 - 2) <= 3u;
			return (item3, guidModel3.GetDisabledMode2() == DisabledMode2.PerCore);
		}
		case PboLimitsVisibleMode.PboLimitsManual:
		{
			MissingMode state = guidModel3.State;
			bool item = (((uint)(state - 3) <= 1u || (uint)(state - 11) <= 1u) ? true : false);
			return (item, guidModel3.State == MissingMode.Manual);
		}
		}
	}

	private static GuidModel3 ResolveGuidModel38(GuidModel3 guidModel3, MissingMode missingMode, string text2)
	{
		GuidModel3 guidModel4 = new GuidModel3();
		guidModel4.SetPboModeMode(guidModel3.GetPboModeMode());
		guidModel4.SetText(guidModel3.GetText());
		guidModel4.SetTextString(guidModel3.GetText2());
		guidModel4.State = missingMode;
		guidModel4.SetText2(guidModel3.GetText3());
		guidModel4.SetInt64(guidModel3.GetNullable());
		guidModel4.SetText3(guidModel3.GetText4());
		guidModel4.SetScewinCurrentSelectionMode(guidModel3.GetScewinCurrentSelectionMode());
		guidModel4.SetModerateMode(guidModel3.GetModerateMode());
		guidModel4.SetDisabledMode2(guidModel3.GetDisabledMode2());
		guidModel4.SetZeroMode(guidModel3.GetZeroMode());
		guidModel4.SetText6(guidModel3.GetText7());
		guidModel4.Guid = guidModel3.Guid;
		guidModel4.SetText7(guidModel3.GetText8());
		guidModel4.SetText8(guidModel3.GetText9());
		guidModel4.Width = guidModel3.Width;
		guidModel4.SetText5(text2);
		return guidModel4;
	}

	private static StateModel11 ResolveStateModel11(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, IReadOnlyList<SubEntry2> items, GuidModel3 guidModel3, GuidModel3 guidModel32, GuidModel3 guidModel33, string text5, List<DetailModel> items2)
	{
		bool flag = catalogIdModel.CreateBoolean(PboModeMode.CoAllCoreSign);
		bool flag2 = catalogIdModel.CreateBoolean(PboModeMode.CoAllCoreMagnitude);
		if (flag || flag2)
		{
			if (flag && flag2)
			{
				return ResolveStateModel11PboModeMode(PboModeMode.CoAllCoreMargin, "all", guidModel32, guidModel33, PboLimitsVisibleMode.CoMarginsVisible, guidModel3, catalogIdModel, items2);
			}
			items2.Add(ResolveDetailModel("AmdFirmwareCoSplitIncomplete", PboModeMode.CoAllCoreMargin, "all", catalogIdModel.CatalogId));
			StateModel11 stateModel = new StateModel11();
			stateModel.SetPboModeMode(PboModeMode.CoAllCoreMargin);
			stateModel.State = MissingMode.Unknown;
			stateModel.SetText3("AmdFirmwareCoSplitIncomplete");
			return stateModel;
		}
		if (!catalogIdModel.TryGetValuePboModeMode(PboModeMode.CoAllCoreMargin, out var fieldModel))
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldUnmapped", PboModeMode.CoAllCoreMargin, "all", catalogIdModel.CatalogId));
			StateModel11 stateModel2 = new StateModel11();
			stateModel2.SetPboModeMode(PboModeMode.CoAllCoreMargin);
			stateModel2.SetText("all");
			stateModel2.State = MissingMode.Unknown;
			stateModel2.SetText3("AmdFirmwareFieldUnmapped");
			return stateModel2;
		}
		List<SubEntry2> items3 = ResolveSubEntry2(items, fieldModel.Token, fieldModel.DisplayName, fieldModel.Variable, fieldModel.Guid, fieldModel.Offset, fieldModel.Width);
		StateModel11 stateModel3 = ResolveStateModel113(PboModeMode.CoAllCoreMargin, "all", fieldModel.Token, fieldModel.DisplayName, items3, text5, catalogIdModel, items2);
		MissingMode state = stateModel3.State;
		if ((state == MissingMode.Missing || state == MissingMode.Ambiguous) ? true : false)
		{
			return stateModel3;
		}
		(bool, bool) tuple = ResolveValueTuple(fieldModel.Dependency, guidModel3);
		var (flag3, _) = tuple;
		if (tuple.Item2)
		{
			return stateModel3;
		}
		items2.Add(ResolveDetailModel(flag3 ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved", PboModeMode.CoAllCoreMargin, "all", PboModeMode.CoMode.ToString()));
		StateModel11 stateModel4 = new StateModel11();
		stateModel4.SetPboModeMode(stateModel3.GetPboModeMode());
		stateModel4.SetText(stateModel3.GetText());
		stateModel4.State = (flag3 ? MissingMode.InactiveByMode : MissingMode.DependencyUnresolved);
		stateModel4.SetZeroMode(stateModel3.GetZeroMode());
		stateModel4.SetInt32(stateModel3.GetNullable());
		stateModel4.SetInt322(stateModel3.GetNullable2());
		stateModel4.SetTextString(stateModel3.GetText2());
		stateModel4.SetText2(stateModel3.GetText3());
		stateModel4.SetScewinCurrentSelectionMode(stateModel3.GetScewinCurrentSelectionMode());
		stateModel4.SetModerateMode(stateModel3.GetModerateMode());
		stateModel4.SetMissingMode(stateModel3.GetMissingMode());
		stateModel4.SetMissingMode2(stateModel3.GetMissingMode2());
		stateModel4.SetText4(stateModel3.GetText5());
		stateModel4.SetText5(stateModel3.GetText6());
		stateModel4.SetText3(flag3 ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved");
		return stateModel4;
	}

	private static Dictionary<string, StateModel11> ResolveDictionary(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, IReadOnlyList<SubEntry2> items, GuidModel3 guidModel3, Dictionary<string, GuidModel3> map, Dictionary<string, GuidModel3> map2, string text5, List<DetailModel> items2)
	{
		Dictionary<string, StateModel11> dictionary = new Dictionary<string, StateModel11>(StringComparer.Ordinal);
		foreach (CoreKeyModel perCoreField in catalogIdModel.PerCoreFields)
		{
			if (perCoreField.Kind == LegacySignedMarginMode.LegacySignedMargin)
			{
				List<SubEntry2> items3 = ResolveSubEntry2(items, perCoreField.Token, perCoreField.DisplayName, perCoreField.Variable, perCoreField.Guid, perCoreField.Offset, perCoreField.Width);
				StateModel11 stateModel = ResolveStateModel113(PboModeMode.CoPerCoreMargin, perCoreField.CoreKey, perCoreField.Token, perCoreField.DisplayName, items3, string.IsNullOrWhiteSpace(text5) ? perCoreField.Unit : text5, catalogIdModel, items2);
				dictionary[perCoreField.CoreKey] = ResolveStateModel112(stateModel, guidModel3, perCoreField.CoreKey, items2);
			}
			else
			{
				GuidModel3 guidModel4 = ResolveGuidModel33((perCoreField.Kind == LegacySignedMarginMode.Sign) ? PboModeMode.CoPerCoreSign : PboModeMode.CoPerCoreMagnitude, (perCoreField.Kind != LegacySignedMarginMode.Sign) ? EnumMode2.SignedMargin : EnumMode2.Enum, perCoreField.Token, perCoreField.DisplayName, perCoreField.Variable, perCoreField.Guid, perCoreField.Offset, perCoreField.Width, perCoreField.Unit, catalogIdModel, items, items2);
				ApplyDictionary2((perCoreField.Kind == LegacySignedMarginMode.Sign) ? map : map2, perCoreField.CoreKey, guidModel4);
			}
		}
		foreach (KindModel4 item in catalogIdModel.PerCoreSeries)
		{
			for (int i = 0; i < item.CoreCount; i++)
			{
				string text6 = "core" + i.ToString(CultureInfo.InvariantCulture);
				CoreKeyModel coreKeyModel = new CoreKeyModel
				{
					CoreKey = text6,
					Kind = item.Kind,
					Token = (item.BaseToken + i * item.TokenStride).ToString("X", CultureInfo.InvariantCulture),
					Variable = item.Variable,
					Guid = item.Guid,
					Offset = (item.BaseOffset + i * item.OffsetStride).ToString("X", CultureInfo.InvariantCulture),
					Width = item.Width,
					Unit = item.Unit
				};
				GuidModel3 guidModel5 = ResolveGuidModel33((item.Kind == LegacySignedMarginMode.Sign) ? PboModeMode.CoPerCoreSign : PboModeMode.CoPerCoreMagnitude, (item.Kind != LegacySignedMarginMode.Sign) ? EnumMode2.SignedMargin : EnumMode2.Enum, coreKeyModel.Token, string.Empty, coreKeyModel.Variable, coreKeyModel.Guid, coreKeyModel.Offset, coreKeyModel.Width, coreKeyModel.Unit, catalogIdModel, items, items2);
				ApplyDictionary2((item.Kind == LegacySignedMarginMode.Sign) ? map : map2, text6, guidModel5);
			}
		}
		foreach (string item2 in map.Keys.Concat(map2.Keys).Distinct(StringComparer.Ordinal))
		{
			map.TryGetValue(item2, out var value);
			map2.TryGetValue(item2, out var value2);
			if (value != null || value2 != null)
			{
				GuidModel3 guidModel6 = value;
				if (guidModel6 == null)
				{
					guidModel6 = new GuidModel3();
					guidModel6.SetPboModeMode(PboModeMode.CoPerCoreSign);
				}
				GuidModel3 guidModel7 = value2;
				if (guidModel7 == null)
				{
					guidModel7 = new GuidModel3();
					guidModel7.SetPboModeMode(PboModeMode.CoPerCoreMagnitude);
				}
				dictionary[item2] = ResolveStateModel11PboModeMode(PboModeMode.CoPerCoreMargin, item2, guidModel6, guidModel7, PboLimitsVisibleMode.CoPerCoreVisible, guidModel3, catalogIdModel, items2);
			}
		}
		return dictionary;
	}

	private static void ApplyDictionary2(Dictionary<string, GuidModel3> map, string text, GuidModel3 guidModel3)
	{
		if (!map.TryGetValue(text, out var value))
		{
			map[text] = guidModel3;
		}
		else if (!IsValidMissingMode(value.State))
		{
			if (IsValidMissingMode(guidModel3.State))
			{
				map[text] = guidModel3;
			}
		}
		else if (IsValidMissingMode(guidModel3.State))
		{
			GuidModel3 guidModel4 = new GuidModel3();
			guidModel4.SetPboModeMode(guidModel3.GetPboModeMode());
			guidModel4.State = MissingMode.Ambiguous;
			guidModel4.SetText5("AmdFirmwareFieldAmbiguous");
			guidModel4.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[2]
			{
				value.GetText3(),
				guidModel3.GetText3()
			}));
			map[text] = guidModel4;
		}
	}

	private static StateModel11 ResolveStateModel11PboModeMode(PboModeMode pboModeMode, string text, GuidModel3 guidModel3, GuidModel3 guidModel32, PboLimitsVisibleMode pboLimitsVisibleMode, GuidModel3 guidModel33, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, List<DetailModel> items)
	{
		MissingMode state = guidModel3.State;
		bool flag = (uint)(state - 13) <= 1u;
		bool flag2 = flag;
		state = guidModel32.State;
		flag = (uint)(state - 6) <= 1u;
		bool flag3 = flag && guidModel32.GetNullable().HasValue;
		(bool, bool) tuple = ResolveValueTuple(pboLimitsVisibleMode, guidModel33);
		var (flag4, _) = tuple;
		if (!tuple.Item2 && (flag2 || flag3))
		{
			items.Add(ResolveDetailModel(flag4 ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved", pboModeMode, text, PboModeMode.CoMode.ToString()));
			StateModel11 stateModel = new StateModel11();
			stateModel.SetPboModeMode(pboModeMode);
			stateModel.SetText(text);
			stateModel.State = (flag4 ? MissingMode.InactiveByMode : MissingMode.DependencyUnresolved);
			stateModel.SetZeroMode(guidModel3.GetZeroMode());
			stateModel.SetInt32(null);
			stateModel.SetInt322((int?)((!flag3) ? null : guidModel32.GetNullable()));
			stateModel.SetTextString(FormatText(guidModel3, guidModel32));
			stateModel.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
			stateModel.SetModerateMode(ModerateMode.Exact);
			stateModel.SetMissingMode(guidModel3.State);
			stateModel.SetMissingMode2(guidModel32.State);
			stateModel.SetText4(guidModel3.GetText3());
			stateModel.SetText5(guidModel32.GetText3());
			stateModel.SetText6(guidModel3.GetText8());
			stateModel.SetText7(guidModel32.GetText8());
			stateModel.SetText3(flag4 ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved");
			return stateModel;
		}
		if (flag2 && flag3)
		{
			long value = guidModel32.GetNullable().Value;
			if (value > 2147483647L)
			{
				StateModel11 stateModel2 = new StateModel11();
				stateModel2.SetPboModeMode(pboModeMode);
				stateModel2.SetText(text);
				stateModel2.State = MissingMode.Unknown;
				stateModel2.SetTextString(FormatText(guidModel3, guidModel32));
				stateModel2.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
				stateModel2.SetMissingMode(guidModel3.State);
				stateModel2.SetMissingMode2(guidModel32.State);
				stateModel2.SetText4(guidModel3.GetText3());
				stateModel2.SetText5(guidModel32.GetText3());
				stateModel2.SetText3("AmdFirmwareMagnitudeOutOfRange");
				return stateModel2;
			}
			long num = ((guidModel3.State == MissingMode.Negative) ? (-value) : value);
			StateModel11 stateModel3 = new StateModel11();
			stateModel3.SetPboModeMode(pboModeMode);
			stateModel3.SetText(text);
			stateModel3.State = ((num == 0L) ? MissingMode.Zero : MissingMode.Numeric);
			stateModel3.SetZeroMode((num == 0L) ? ZeroMode.Zero : ((guidModel3.State == MissingMode.Negative) ? ZeroMode.Negative : ZeroMode.Positive));
			stateModel3.SetInt32((int)num);
			stateModel3.SetInt322((int)value);
			stateModel3.SetTextString(FormatText(guidModel3, guidModel32));
			stateModel3.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
			stateModel3.SetModerateMode(ModerateMode.Exact);
			stateModel3.SetMissingMode(guidModel3.State);
			stateModel3.SetMissingMode2(guidModel32.State);
			stateModel3.SetText4(guidModel3.GetText3());
			stateModel3.SetText5(guidModel32.GetText3());
			stateModel3.SetText6(guidModel3.GetText8());
			stateModel3.SetText7(guidModel32.GetText8());
			return stateModel3;
		}
		if (!(flag = flag2 || flag3))
		{
			state = guidModel3.State;
			bool flag5 = (uint)(state - 1) <= 1u;
			flag = flag5;
		}
		bool flag6;
		if (!(flag6 = flag))
		{
			state = guidModel32.State;
			bool flag5 = (uint)(state - 1) <= 1u;
			flag6 = flag5;
		}
		bool flag7 = flag6;
		StateModel11 stateModel4 = new StateModel11();
		stateModel4.SetPboModeMode(pboModeMode);
		stateModel4.SetText(text);
		stateModel4.State = (flag7 ? MissingMode.Unknown : MissingMode.Missing);
		stateModel4.SetZeroMode(guidModel3.GetZeroMode());
		stateModel4.SetInt32(null);
		stateModel4.SetInt322((int?)((!flag3) ? null : guidModel32.GetNullable()));
		stateModel4.SetTextString(FormatText(guidModel3, guidModel32));
		stateModel4.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
		stateModel4.SetMissingMode(guidModel3.State);
		stateModel4.SetMissingMode2(guidModel32.State);
		stateModel4.SetText4(guidModel3.GetText3());
		stateModel4.SetText5(guidModel32.GetText3());
		stateModel4.SetText6(guidModel3.GetText8());
		stateModel4.SetText7(guidModel32.GetText8());
		stateModel4.SetText3(flag2 ? "AmdFirmwareCoMagnitudeMissing" : "AmdFirmwareCoSignMissing");
		return stateModel4;
	}

	private static string FormatText(GuidModel3 guidModel3, GuidModel3 guidModel32)
	{
		return guidModel3.GetText3() + "|" + guidModel32.GetText3();
	}

	private static StateModel11 ResolveStateModel112(StateModel11 stateModel11, GuidModel3 guidModel3, string text2, List<DetailModel> items)
	{
		MissingMode state = stateModel11.State;
		if ((state == MissingMode.Missing || state == MissingMode.Ambiguous) ? true : false)
		{
			return stateModel11;
		}
		(bool, bool) tuple = ResolveValueTuple(PboLimitsVisibleMode.CoPerCoreVisible, guidModel3);
		var (flag, _) = tuple;
		if (tuple.Item2)
		{
			return stateModel11;
		}
		items.Add(ResolveDetailModel(flag ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved", PboModeMode.CoPerCoreMargin, text2, PboModeMode.CoMode.ToString()));
		StateModel11 stateModel12 = new StateModel11();
		stateModel12.SetPboModeMode(stateModel11.GetPboModeMode());
		stateModel12.SetText(stateModel11.GetText());
		stateModel12.State = (flag ? MissingMode.InactiveByMode : MissingMode.DependencyUnresolved);
		stateModel12.SetZeroMode(stateModel11.GetZeroMode());
		stateModel12.SetInt32(stateModel11.GetNullable());
		stateModel12.SetInt322(stateModel11.GetNullable2());
		stateModel12.SetTextString(stateModel11.GetText2());
		stateModel12.SetText2(stateModel11.GetText3());
		stateModel12.SetScewinCurrentSelectionMode(stateModel11.GetScewinCurrentSelectionMode());
		stateModel12.SetModerateMode(stateModel11.GetModerateMode());
		stateModel12.SetText3(flag ? "AmdFirmwareFieldNotVisible" : "AmdFirmwareDependencyUnresolved");
		return stateModel12;
	}

	private static StateModel11 ResolveStateModel113(PboModeMode pboModeMode, string text, string text2, string text3, IReadOnlyList<SubEntry2> items, string text5, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, List<DetailModel> items2)
	{
		if (string.IsNullOrWhiteSpace(text2) && string.IsNullOrWhiteSpace(text3))
		{
			items2.Add(ResolveDetailModel("AmdFirmwareMappingIncomplete", pboModeMode, text, string.Empty));
			StateModel11 stateModel = new StateModel11();
			stateModel.SetPboModeMode(pboModeMode);
			stateModel.SetText(text);
			stateModel.State = MissingMode.Unknown;
			stateModel.SetText3("AmdFirmwareMappingIncomplete");
			return stateModel;
		}
		if (items.Count == 0)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldMissing", pboModeMode, text, FormatText7(text2, text3, string.Empty, string.Empty, string.Empty)));
			StateModel11 stateModel2 = new StateModel11();
			stateModel2.SetPboModeMode(pboModeMode);
			stateModel2.SetText(text);
			stateModel2.State = MissingMode.Missing;
			stateModel2.SetText3("AmdFirmwareFieldMissing");
			return stateModel2;
		}
		if (items.Count > 1)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldAmbiguous", pboModeMode, text, FormatText7(text2, text3, string.Empty, string.Empty, string.Empty)));
			StateModel11 stateModel3 = new StateModel11();
			stateModel3.SetPboModeMode(pboModeMode);
			stateModel3.SetText(text);
			stateModel3.State = MissingMode.Ambiguous;
			stateModel3.SetText3("AmdFirmwareFieldAmbiguous");
			stateModel3.SetString(ResolveString(items));
			return stateModel3;
		}
		SubEntry2 subEntry28 = items[0];
		List<SubEntry> list = subEntry28.GetList().Where((SubEntry subEntry26) => subEntry26.GetFlag()).ToList();
		if (list.Count > 1)
		{
			items2.Add(ResolveDetailModel("AmdFirmwareCurrentSelectionConflict", pboModeMode, text, "MultipleSelectedOptions"));
			StateModel11 stateModel4 = new StateModel11();
			stateModel4.SetPboModeMode(pboModeMode);
			stateModel4.SetText(text);
			stateModel4.State = MissingMode.Ambiguous;
			stateModel4.SetText3("AmdFirmwareCurrentSelectionConflict");
			stateModel4.SetString(list.Select((SubEntry subEntry27) => subEntry27.GetText2()).ToList());
			return stateModel4;
		}
		if (list.Count == 1 && subEntry28.GetFlag())
		{
			bool flag = string.Equals(FormatText5(subEntry28.GetText5()), FormatText5(list[0].GetText2()), StringComparison.OrdinalIgnoreCase);
			bool flag2 = string.Equals(FormatText5(subEntry28.GetText5()), FormatText5(list[0].GetText()), StringComparison.OrdinalIgnoreCase);
			if (!string.IsNullOrWhiteSpace(subEntry28.GetText5()) && !flag && !flag2)
			{
				items2.Add(ResolveDetailModel("AmdFirmwareCurrentSelectionConflict", pboModeMode, text, subEntry28.GetText5()));
				StateModel11 stateModel5 = new StateModel11();
				stateModel5.SetPboModeMode(pboModeMode);
				stateModel5.SetText(text);
				stateModel5.State = MissingMode.Ambiguous;
				stateModel5.SetText3("AmdFirmwareCurrentSelectionConflict");
				stateModel5.SetString(new BoosterX.Core.ArrayReadOnlyList<string>(new string[2]
				{
					list[0].GetText2(),
					subEntry28.GetText5()
				}));
				return stateModel5;
			}
		}
		string text6 = ((list.Count == 1) ? list[0].GetText2() : (subEntry28.GetFlag() ? subEntry28.GetText5() : string.Empty));
		if (string.IsNullOrWhiteSpace(text6))
		{
			items2.Add(ResolveDetailModel("AmdFirmwareFieldValueEmpty", pboModeMode, text, FormatText7(text2, text3, string.Empty, string.Empty, string.Empty)));
			StateModel11 stateModel6 = new StateModel11();
			stateModel6.SetPboModeMode(pboModeMode);
			stateModel6.SetText(text);
			stateModel6.State = MissingMode.Missing;
			stateModel6.SetText3("AmdFirmwareFieldValueEmpty");
			return stateModel6;
		}
		if (!TryGetValue(text6, out var count, out var text7))
		{
			items2.Add(ResolveDetailModel("AmdFirmwareNumericUnparseable", pboModeMode, text, text6));
			StateModel11 stateModel7 = new StateModel11();
			stateModel7.SetPboModeMode(pboModeMode);
			stateModel7.SetText(text);
			stateModel7.State = MissingMode.Unknown;
			stateModel7.SetText3("AmdFirmwareNumericUnparseable");
			stateModel7.SetTextString(text6);
			stateModel7.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
			stateModel7.SetModerateMode(ModerateMode.Exact);
			return stateModel7;
		}
		if (count >= -2147483648L && count <= 2147483647L)
		{
			int num = (int)count;
			ZeroMode zeroMode = ((num < 0) ? ZeroMode.Negative : ((num <= 0) ? ZeroMode.Zero : ZeroMode.Positive));
			StateModel11 stateModel8 = new StateModel11();
			stateModel8.SetPboModeMode(pboModeMode);
			stateModel8.SetText(text);
			stateModel8.State = ((num == 0) ? MissingMode.Zero : MissingMode.Numeric);
			stateModel8.SetZeroMode(zeroMode);
			stateModel8.SetInt32(num);
			stateModel8.SetInt322(Math.Abs(num));
			stateModel8.SetTextString(text6);
			stateModel8.SetText2(text5 ?? string.Empty);
			stateModel8.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
			stateModel8.SetModerateMode(ModerateMode.Exact);
			stateModel8.SetText3(text7);
			return stateModel8;
		}
		StateModel11 stateModel9 = new StateModel11();
		stateModel9.SetPboModeMode(pboModeMode);
		stateModel9.SetText(text);
		stateModel9.State = MissingMode.Unknown;
		stateModel9.SetText3("AmdFirmwareMagnitudeOutOfRange");
		stateModel9.SetTextString(text6);
		stateModel9.SetScewinCurrentSelectionMode(ResolveScewinCurrentSelectionMode(catalogIdModel));
		return stateModel9;
	}

	internal static List<SubEntry2> ResolveSubEntry2(IReadOnlyList<SubEntry2> items, string text, string text2, string text3, string text4, string text5, string text6)
	{
		IEnumerable<SubEntry2> source;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string text7 = FormatText3(text);
			source = items.Where((SubEntry2 subEntry22) => string.Equals(FormatText3(subEntry22.GetText2()), text7, StringComparison.OrdinalIgnoreCase));
		}
		else
		{
			if (string.IsNullOrWhiteSpace(text2))
			{
				return new List<SubEntry2>();
			}
			string text8 = FormatText4(text2);
			source = items.Where((SubEntry2 subEntry210) => string.Equals(FormatText4(subEntry210.GetText()), text8, StringComparison.OrdinalIgnoreCase));
		}
		if (!string.IsNullOrWhiteSpace(text3))
		{
			source = source.Where((SubEntry2 subEntry230) => string.Equals(subEntry230.GetText7()?.Trim(), text3.Trim(), StringComparison.OrdinalIgnoreCase));
		}
		if (!string.IsNullOrWhiteSpace(text4))
		{
			source = source.Where((SubEntry2 subEntry231) => string.Equals(subEntry231.GetText8()?.Trim(), text4.Trim(), StringComparison.OrdinalIgnoreCase));
		}
		if (!string.IsNullOrWhiteSpace(text5))
		{
			string text9 = FormatText6(text5);
			source = source.Where((SubEntry2 subEntry28) => string.Equals(FormatText6(subEntry28.GetText3()), text9, StringComparison.OrdinalIgnoreCase));
		}
		if (!string.IsNullOrWhiteSpace(text6))
		{
			string text10 = FormatText6(text6);
			source = source.Where((SubEntry2 subEntry24) => string.Equals(FormatText6(subEntry24.GetText4()), text10, StringComparison.OrdinalIgnoreCase));
		}
		return source.ToList();
	}

	private static string FormatTextString(string value, bool flag)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		int num = value.IndexOf('=');
		if (num >= 0 && num != value.Length - 1)
		{
			string text = value.Substring(num + 1);
			if (flag)
			{
				text = FormatText2(text);
			}
			return text.Trim();
		}
		return string.Empty;
	}

	private static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		int num = value.IndexOf("//", StringComparison.Ordinal);
		return ((num >= 0) ? value.Substring(0, num) : value).Trim();
	}

	private static string FormatText3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
	}

	private static string FormatText4(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string[] value2 = value.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
		return string.Join(" ", value2).ToUpperInvariant();
	}

	private static string FormatText5(string value)
	{
		return FormatText4(FormatText2(value));
	}

	private static string FormatText6(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		return text.Trim().ToUpperInvariant();
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return _regex2.Replace(value, " ").Trim();
	}

	private static bool IsValidMissingMode(MissingMode missingMode)
	{
		if ((uint)(missingMode - 3) > 4u && (uint)(missingMode - 10) > 4u)
		{
			return false;
		}
		return true;
	}

	private static string FormatTextGuidModel3(GuidModel3 guidModel3, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, PboModeMode pboModeMode)
	{
		bool flag;
		if (flag = !string.IsNullOrWhiteSpace(guidModel3.GetText3()))
		{
			MissingMode state = guidModel3.State;
			bool flag2 = ((state == MissingMode.Unknown || (uint)(state - 6) <= 1u) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return guidModel3.GetText3();
		}
		if (catalogIdModel.TryGetValuePboModeMode(pboModeMode, out var fieldModel) && !string.IsNullOrWhiteSpace(fieldModel.Unit))
		{
			return fieldModel.Unit;
		}
		return string.Empty;
	}

	private static ScewinCurrentSelectionMode ResolveScewinCurrentSelectionMode(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel)
	{
		if (catalogIdModel.IsSyntheticFixture)
		{
			return ScewinCurrentSelectionMode.SyntheticFixture;
		}
		ProposedMode evidenceStatus = catalogIdModel.EvidenceStatus;
		if ((uint)(evidenceStatus - 1) <= 1u)
		{
			return ScewinCurrentSelectionMode.RecordedScewinExport;
		}
		return ScewinCurrentSelectionMode.ScewinCurrentSelection;
	}

	private static string FormatTextFieldModel2(FieldModel2 fieldModel2)
	{
		return FormatText7(fieldModel2.Token, fieldModel2.DisplayName, fieldModel2.Variable, fieldModel2.Offset, fieldModel2.Width);
	}

	private static string FormatText7(string value, string text, string text2, string text3, string text4)
	{
		return "V:" + (text2 ?? string.Empty) + "|T:" + (value ?? string.Empty) + "|O:" + (text3 ?? string.Empty) + "|W:" + (text4 ?? string.Empty) + "|D:" + (text ?? string.Empty);
	}

	private static List<string> ResolveString(IReadOnlyList<SubEntry2> items)
	{
		return items.Take(8).Select((SubEntry2 subEntry228) => "V:" + subEntry228.GetText7() + "|T:" + subEntry228.GetText2() + "|O:" + subEntry228.GetText3() + "|W:" + subEntry228.GetText4() + "|D:" + subEntry228.GetText()).ToList();
	}

	private static DetailModel ResolveDetailModel(string value, PboModeMode pboModeMode, string text2, string text3)
	{
		DetailModel detailModel = new DetailModel();
		detailModel.SetText(value);
		detailModel.SetPboModeMode(pboModeMode);
		detailModel.SetTextString(text2 ?? string.Empty);
		detailModel.Detail = text3 ?? string.Empty;
		return detailModel;
	}

	private static bool Validate(string value)
	{
		if (!value.TrimStart().StartsWith("Setup Question", StringComparison.OrdinalIgnoreCase) && !value.TrimStart().StartsWith("// Variable", StringComparison.OrdinalIgnoreCase))
		{
			return value.TrimStart().StartsWith("// GUID", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
