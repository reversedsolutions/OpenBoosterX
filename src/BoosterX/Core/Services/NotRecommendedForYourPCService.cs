using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class NotRecommendedForYourPCService
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct LocalClosure
	{
		public List<string> List;
	}

	private static NotRecommendedForYourPCService __value;

	public static NotRecommendedForYourPCService GetInstance()
	{
		return __value ?? (__value = new NotRecommendedForYourPCService());
	}

	public MaterialIconKind ResolveMaterialIconKind(string value)
	{
		MaterialIconKind result = MaterialIconKind.Abacus;
		try
		{
			if (value != null && value != string.Empty && value != "CHANGE")
			{
				string text = string.Empty;
				value.Split('-').ToList().ForEach(delegate(string value6)
				{
					text += StringExtensions.FormatText2(value6);
				});
				if (BoosterX.Core.DictionaryHelper<MaterialIconKind>.TryGetValue(text, out var item))
				{
					result = item;
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Failed to parse icon: " + value, exception);
		}
		return result;
	}

	public string FormatText(List<string> items)
	{
		if (!AppSettings.Stored.GetShowHiddenTweaks().GetValueOrDefault())
		{
			return string.Empty;
		}
		if (items != null && items.Count != 0)
		{
			LocalClosure localClosure = default(LocalClosure);
			localClosure.List = new List<string>();
			if (items.Contains("W11") && BackEndService.IsEnabled4)
			{
				AddEntry(LocalizationService.GetString("W11Warn"), ref localClosure);
			}
			if (items.Contains("W10") && BackEndService.IsEnabled5)
			{
				AddEntry(LocalizationService.GetString("W10Warn"), ref localClosure);
			}
			if (items.Contains("LAPTOP") && BackEndService.IsEnabled6)
			{
				AddEntry(LocalizationService.GetString("LAPTOPWarn"), ref localClosure);
			}
			if (items.Contains("PC") && !BackEndService.IsEnabled6)
			{
				AddEntry(LocalizationService.GetString("PCWarn"), ref localClosure);
			}
			if (items.Contains("AMD") && !BackEndService.IsEnabled8)
			{
				AddEntry(LocalizationService.GetString("AMDWarn"), ref localClosure);
			}
			if (items.Contains("HAGS") && !BackEndService.IsEnabled7)
			{
				AddEntry(LocalizationService.GetString("HAGSWarn"), ref localClosure);
			}
			if (items.Contains("22H2+") && BackEndService.IsEnabled12)
			{
				AddEntry(LocalizationService.GetString("22H2PlusWarn"), ref localClosure);
			}
			if (items.Contains("21H2-") && !BackEndService.IsEnabled12)
			{
				AddEntry(LocalizationService.GetString("22H2MinusWarn"), ref localClosure);
			}
			if (items.Contains("ONLYNVIDIA") && !BackEndService.IsEnabled19)
			{
				AddEntry(LocalizationService.GetString("ONLYNVIDIAWarn2"), ref localClosure);
			}
			if (items.Contains("ONLYINTELORNVIDIA") && BackEndService.IsEnabled9)
			{
				AddEntry(LocalizationService.GetString("ONLYINTELORNVIDIAWarn"), ref localClosure);
			}
			if (items.Contains("INTELK") && BackEndService.IsEnabled10)
			{
				AddEntry(LocalizationService.GetString("INTELKWarn"), ref localClosure);
			}
			if (items.Contains("HDD") && !BackEndService.IsEnabled11)
			{
				AddEntry(LocalizationService.GetString("HDDWarn"), ref localClosure);
			}
			if (items.Contains("UCPD") && !BackEndService.IsEnabled13)
			{
				AddEntry(LocalizationService.GetString("UCPDWarn"), ref localClosure);
			}
			if (items.Contains("MELTDOWN") && !BackEndService.IsEnabled14)
			{
				AddEntry(LocalizationService.GetString("MELTDOWNWarn"), ref localClosure);
			}
			if (items.Contains("DOWNFALL") && !BackEndService.IsEnabled16)
			{
				AddEntry(LocalizationService.GetString("DOWNFALLWarn"), ref localClosure);
			}
			if ((items.Contains("SPECTREONBEST") || items.Contains("SPECTREOFFBEST")) && !BackEndService.IsEnabled15)
			{
				AddEntry(LocalizationService.GetString("SPECTREWarn"), ref localClosure);
			}
			if (items.Contains("SPECTREONBEST") && !BackEndService.IsEnabled17)
			{
				AddEntry(LocalizationService.GetString("SPECTREONBESTWarn"), ref localClosure);
			}
			if (items.Contains("SPECTREOFFBEST") && BackEndService.IsEnabled17)
			{
				AddEntry(LocalizationService.GetString("SPECTREOFFBESTWarn"), ref localClosure);
			}
			if (items.Contains("ADVANCEDUSER") && (!AppSettings.Stored.GetAdvancedUserTweaks().GetValueOrDefault() || !LicenseStateStore.IsProActive()))
			{
				AddEntry(LocalizationService.GetString("ADVANCEDUSERWarn"), ref localClosure);
			}
			if (items.Contains("CHECKVISUALSTUDIO") && !TweakCheckerService.ContainsItemString(new List<string> { "CHECKVISUALSTUDIO" }))
			{
				AddEntry(LocalizationService.GetString("CHECKVISUALSTUDIOWarn"), ref localClosure);
			}
			if (items.Contains("CHECKONEDRIVE") && !TweakCheckerService.ContainsItemString(new List<string> { "CHECKONEDRIVE" }))
			{
				AddEntry(LocalizationService.GetString("CHECKONEDRIVEWarn"), ref localClosure);
			}
			if (items.Contains("OLD"))
			{
				AddEntry(LocalizationService.GetString("OLDWarn"), ref localClosure);
			}
			if (items.Contains("VBS"))
			{
				AddEntry(LocalizationService.GetString("VBSWarn"), ref localClosure);
			}
			if (items.Contains("WFPCHECKFAIL"))
			{
				AddEntry(LocalizationService.GetString("WFPCHECKFAILWarn"), ref localClosure);
			}
			string text = items.FirstOrDefault((string value3) => value3.StartsWith("WINBUILD_"));
			if (text != null && int.TryParse(text.Split('_').Last(), out var result))
			{
				uint num = WmiQueryHelper7.ReadRegistryValue();
				if (num < result)
				{
					AddEntry(LocalizationService.GetString("WINBUILDWarnMin").Replace("{0}", result.ToString()).Replace("{1}", num.ToString()), ref localClosure);
				}
			}
			string text2 = items.FirstOrDefault((string value4) => value4.StartsWith("WINBUILDMAX_"));
			if (text2 != null && int.TryParse(text2.Split('_').Last(), out var result2))
			{
				uint num2 = WmiQueryHelper7.ReadRegistryValue();
				if (num2 > result2)
				{
					AddEntry(LocalizationService.GetString("WINBUILDWarnMax").Replace("{0}", result2.ToString()).Replace("{1}", num2.ToString()), ref localClosure);
				}
			}
			if (!ByteHelper.CreateBoolean(localClosure.List))
			{
				localClosure.List.Add(LocalizationService.GetString("NotRecommendedForYourPC"));
			}
			return string.Join("\n\n", localClosure.List);
		}
		return string.Empty;
	}

	internal ObservableCollection<NameRawModel> ResolveNameRawModel(List<ValueTypesDto> items)
	{
		ObservableCollection<NameRawModel> observableCollection = new ObservableCollection<NameRawModel>();
		foreach (NameRawModel item in items.Select(ResolveNameRawModel2))
		{
			observableCollection.Add(item);
		}
		return observableCollection;
	}

	public MaterialIconKind ResolveMaterialIconKindString(string value)
	{
		return value switch
		{
			"SecurityAlert" => MaterialIconKind.ShieldAlert, 
			"CPUTemperatureAlert" => MaterialIconKind.ThermometerAlert, 
			"GPUTemperatureAlert" => MaterialIconKind.ThermometerAlert, 
			_ => MaterialIconKind.AlertBox, 
		};
	}

	private NameRawModel ResolveNameRawModelValueTypesDto(ValueTypesDto valueTypesDto)
	{
		return new NameRawModel
		{
			NameRaw = ((!valueTypesDto.ValueName.IsNullOrEmptyOrLiteralNull()) ? valueTypesDto.ValueName : FormatTextValueTypesDto(valueTypesDto)),
			Foreground = ResolveSolidColorBrush(valueTypesDto)
		};
	}

	private SolidColorBrush ResolveSolidColorBrush(ValueTypesDto valueTypesDto)
	{
		if (valueTypesDto.IsEnabled4)
		{
			return VisualUtils.mainColor;
		}
		if (valueTypesDto.ContainsItem2())
		{
			return VisualUtils.mainColor2;
		}
		return VisualUtils.redColor;
	}

	private string FormatTextValueTypesDto(ValueTypesDto valueTypesDto)
	{
		if (valueTypesDto.IsEnabled4)
		{
			return "bestest";
		}
		if (valueTypesDto.ContainsItem2())
		{
			return "optimal";
		}
		return "default";
	}

	internal static void AddEntry(string value, ref LocalClosure localClosure)
	{
		if (!localClosure.List.Contains(value))
		{
			localClosure.List.Add(value);
		}
	}

	private NameRawModel ResolveNameRawModel2(ValueTypesDto valueTypesDto)
	{
		return ResolveNameRawModelValueTypesDto(valueTypesDto);
	}
}
