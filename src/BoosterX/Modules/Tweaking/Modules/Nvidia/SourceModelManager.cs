using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class SourceModelManager
{
	private static readonly Regex _regex = new Regex("^\\s*\\d+\\s*-\\s*", RegexOptions.Compiled);

	private SourceModel4 _sourceModel4;

	private SourceModel4 _sourceModel42;

	private SourceModel4 _sourceModel43;

	private SourceModel4 _sourceModel44;

	public SourceModel4 SourceModel4;

	private readonly UserfriendlyNameDtoEntry _userfriendlyNameDtoEntry;

	private readonly UserfriendlyNameDtoEntry _userfriendlyNameDtoEntry2;

	private List<BoosterX.Core.SourceModelManager> _list = new List<BoosterX.Core.SourceModelManager>();

	private Dictionary<uint, DescriptionModel> _cache = new Dictionary<uint, DescriptionModel>();

	public SourceModelManager(UserfriendlyNameDtoEntry userfriendlyNameDtoEntry, UserfriendlyNameDtoEntry userfriendlyNameDtoEntry2 = null)
	{
		_userfriendlyNameDtoEntry = userfriendlyNameDtoEntry;
		_userfriendlyNameDtoEntry2 = userfriendlyNameDtoEntry2;
		AddEntry(enabled: true);
	}

	public void AddEntry(bool enabled)
	{
		_cache = new Dictionary<uint, DescriptionModel>();
		_list = new List<BoosterX.Core.SourceModelManager>();
		_sourceModel42 = new SourceModel5(_userfriendlyNameDtoEntry);
		List<BoosterX.Core.SourceModelManager> list = _list;
		BoosterX.Core.SourceModelManager sourceModelManager = new BoosterX.Core.SourceModelManager();
		sourceModelManager.SetUInt32(1u);
		sourceModelManager.SetUInt322(3u);
		sourceModelManager.SetSourceModel4(_sourceModel42);
		list.Add(sourceModelManager);
		if (!enabled)
		{
			SourceModel4 = new SourceModel2();
			List<BoosterX.Core.SourceModelManager> list2 = _list;
			BoosterX.Core.SourceModelManager sourceModelManager2 = new BoosterX.Core.SourceModelManager();
			sourceModelManager2.SetUInt32(5u);
			sourceModelManager2.SetUInt322(1u);
			sourceModelManager2.SetSourceModel4(SourceModel4);
			list2.Add(sourceModelManager2);
			_sourceModel4 = new SourceModel3();
			List<BoosterX.Core.SourceModelManager> list3 = _list;
			BoosterX.Core.SourceModelManager sourceModelManager3 = new BoosterX.Core.SourceModelManager();
			sourceModelManager3.SetUInt32(2u);
			sourceModelManager3.SetUInt322(5u);
			sourceModelManager3.SetSourceModel4(_sourceModel4);
			list3.Add(sourceModelManager3);
			if (UserfriendlyNameDtoEntryHandler.NvidiaDrsService != null)
			{
				_sourceModel43 = new SourceModel(UserfriendlyNameDtoEntryHandler.NvidiaDrsService.List);
				List<BoosterX.Core.SourceModelManager> list4 = _list;
				BoosterX.Core.SourceModelManager sourceModelManager4 = new BoosterX.Core.SourceModelManager();
				sourceModelManager4.SetUInt32(3u);
				sourceModelManager4.SetUInt322(2u);
				sourceModelManager4.SetSourceModel4(_sourceModel43);
				list4.Add(sourceModelManager4);
			}
			if (_userfriendlyNameDtoEntry2 != null)
			{
				_sourceModel44 = new SourceModel5(_userfriendlyNameDtoEntry2, CustomSettingsMode.ReferenceSettings);
				List<BoosterX.Core.SourceModelManager> list5 = _list;
				BoosterX.Core.SourceModelManager sourceModelManager5 = new BoosterX.Core.SourceModelManager();
				sourceModelManager5.SetUInt32(4u);
				sourceModelManager5.SetUInt322(4u);
				sourceModelManager5.SetSourceModel4(_sourceModel44);
				list5.Add(sourceModelManager5);
			}
		}
	}

	private NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPE(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan8) => sourceModelMan8.GetUInt322()))
		{
			NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE = item.GetSourceModel4().ResolveNVDRS_SETTING_TYPE(value);
			if (nVDRS_SETTING_TYPE.HasValue)
			{
				return nVDRS_SETTING_TYPE.Value;
			}
		}
		return NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE;
	}

	private string FormatText(uint value)
	{
		string result = null;
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan9) => sourceModelMan9.GetSourceModel4().Source))
		{
			string text = item.GetSourceModel4().FormatText(value);
			if (!string.IsNullOrEmpty(text))
			{
				if (!text.StartsWith("0x"))
				{
					return text;
				}
				result = text;
			}
		}
		return result;
	}

	private string FormatTextUInt32(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan10) => sourceModelMan10.GetSourceModel4().Source))
		{
			string text = item.GetSourceModel4().FormatText2(value);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	private string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return _regex.Replace(value.Trim(), string.Empty);
	}

	private string FormatText2(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan11) => sourceModelMan11.GetSourceModel4().Source))
		{
			string text = item.GetSourceModel4().FormatText3(value);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	private uint CalculateValue(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan12) => sourceModelMan12.GetSourceModel4().Source))
		{
			uint? num = item.GetSourceModel4().ResolveUInt32(value);
			if (num.HasValue)
			{
				return num.Value;
			}
		}
		return 0u;
	}

	private ulong CalculateValueUInt32(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan13) => sourceModelMan13.GetSourceModel4().Source))
		{
			ulong? num = item.GetSourceModel4().ResolveUInt64(value);
			if (num.HasValue)
			{
				return num.Value;
			}
		}
		return 0uL;
	}

	private string FormatText3(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan14) => sourceModelMan14.GetSourceModel4().Source))
		{
			string text = item.GetSourceModel4().FormatText4(value);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	private byte[] ResolveByte(uint value)
	{
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan15) => sourceModelMan15.GetSourceModel4().Source))
		{
			byte[] array = item.GetSourceModel4().ResolveByte(value);
			if (array != null)
			{
				return array;
			}
		}
		return null;
	}

	private List<BoosterX.Core.ValueModel2<T>> ResolveValueModel2<T>(List<BoosterX.Core.ValueModel2<T>> items, List<BoosterX.Core.ValueModel2<T>> items2)
	{
		if (items2 == null)
		{
			return items;
		}
		if (items2.Count > 0 && items2.First().CustomSettingsMode == CustomSettingsMode.ScannedSettings)
		{
			items.AddRange(items2);
		}
		else
		{
			List<T> list = items.Where((BoosterX.Core.ValueModel2<T> valueModel23) => valueModel23.CustomSettingsMode != CustomSettingsMode.ScannedSettings).Select((BoosterX.Core.ValueModel2<T> valueModel24) => valueModel24.Value).ToList();
			List<BoosterX.Core.ValueModel2<T>> collection = items2.Where((BoosterX.Core.ValueModel2<T> valueModel232) => !list.Contains(valueModel232.Value)).ToList();
			items.AddRange(collection);
			foreach (BoosterX.Core.ValueModel2<T> valueModel237 in items)
			{
				BoosterX.Core.ValueModel2<T> valueModel238 = items2.FirstOrDefault((BoosterX.Core.ValueModel2<T> valueModel236) => valueModel236.Value.Equals(valueModel237.Value) && valueModel237.CustomSettingsMode != CustomSettingsMode.ScannedSettings);
				if (valueModel238 != null && valueModel238.GetText() != null)
				{
					valueModel237.SetText(valueModel238.GetText());
					valueModel237.CustomSettingsMode = valueModel238.CustomSettingsMode;
					valueModel237.SetNumber(valueModel238.GetNumber());
				}
			}
		}
		BoosterX.Core.ValueModel2<T> valueModel239 = ByteHelper.Compute(items);
		if (valueModel239 != null && valueModel239 is IComparable)
		{
			return items.OrderBy((BoosterX.Core.ValueModel2<T> valueModel25) => valueModel25.Value).ToList();
		}
		return items.ToList();
	}

	private List<BoosterX.Core.ValueModel2<byte[]>> ResolveValueModel2UInt32(uint value)
	{
		List<BoosterX.Core.ValueModel2<byte[]>> list = new List<BoosterX.Core.ValueModel2<byte[]>>();
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderByDescending((BoosterX.Core.SourceModelManager sourceModelMan16) => sourceModelMan16.GetUInt32()))
		{
			list = ResolveValueModel2(list, item.GetSourceModel4().ResolveValueModel24(value));
		}
		return list;
	}

	private List<BoosterX.Core.ValueModel2<string>> ResolveValueModel22(uint value)
	{
		List<BoosterX.Core.ValueModel2<string>> list = new List<BoosterX.Core.ValueModel2<string>>();
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderByDescending((BoosterX.Core.SourceModelManager sourceModelMan17) => sourceModelMan17.GetUInt32()))
		{
			list = ResolveValueModel2(list, item.GetSourceModel4().ResolveValueModel2(value));
		}
		return list;
	}

	private List<BoosterX.Core.ValueModel2<uint>> ResolveValueModel23(uint value)
	{
		List<BoosterX.Core.ValueModel2<uint>> list = new List<BoosterX.Core.ValueModel2<uint>>();
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderByDescending((BoosterX.Core.SourceModelManager sourceModelMan18) => sourceModelMan18.GetUInt32()))
		{
			list = ResolveValueModel2(list, item.GetSourceModel4().ResolveValueModel22(value));
		}
		if (list != null)
		{
			list = list.Where((BoosterX.Core.ValueModel2<uint> valueModel219) => !valueModel219.GetText().EndsWith("_NUM") && !valueModel219.GetText().EndsWith("_MASK") && (!valueModel219.GetText().EndsWith("_MIN") || valueModel219.GetText().Equals("PREFERRED_PSTATE_PREFER_MIN")) && (!valueModel219.GetText().EndsWith("_MAX") || valueModel219.GetText().Equals("PREFERRED_PSTATE_PREFER_MAX"))).GroupBy((BoosterX.Core.ValueModel2<uint> valueModel220) => valueModel220.GetText()).Select((IGrouping<string, BoosterX.Core.ValueModel2<uint>> grouping21) => grouping21.First((BoosterX.Core.ValueModel2<uint> valueModel234) => valueModel234.GetText() == grouping21.Key))
				.OrderBy((BoosterX.Core.ValueModel2<uint> valueModel222) => valueModel222.CustomSettingsMode)
				.ThenBy((BoosterX.Core.ValueModel2<uint> valueModel223) => valueModel223.GetNumber())
				.ThenBy((BoosterX.Core.ValueModel2<uint> valueModel224) => valueModel224.GetText())
				.ToList();
		}
		return list;
	}

	private List<BoosterX.Core.ValueModel2<ulong>> ResolveValueModel24(uint value)
	{
		List<BoosterX.Core.ValueModel2<ulong>> list = new List<BoosterX.Core.ValueModel2<ulong>>();
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderByDescending((BoosterX.Core.SourceModelManager sourceModelMan25) => sourceModelMan25.GetUInt32()))
		{
			list = ResolveValueModel2(list, item.GetSourceModel4().ResolveValueModel23(value));
		}
		return list;
	}

	public List<uint> ResolveUInt32(NVIDIAPageVMOption nVIDIAPageVMOption)
	{
		List<uint> list = new List<uint>();
		CustomSettingsMode[] source = ResolveCustomSettingsMode(nVIDIAPageVMOption);
		foreach (BoosterX.Core.SourceModelManager item in _list.OrderBy((BoosterX.Core.SourceModelManager sourceModelMan26) => sourceModelMan26.GetSourceModel4().Source))
		{
			if (source.Contains(item.GetSourceModel4().Source))
			{
				list.AddRange(item.GetSourceModel4().GetUInt32());
			}
		}
		return list.Distinct().ToList();
	}

	private CustomSettingsMode[] ResolveCustomSettingsMode(NVIDIAPageVMOption nVIDIAPageVMOption)
	{
		return nVIDIAPageVMOption switch
		{
			(NVIDIAPageVMOption)2 => new CustomSettingsMode[1] { CustomSettingsMode.CustomSettings }, 
			(NVIDIAPageVMOption)1 => new CustomSettingsMode[5]
			{
				CustomSettingsMode.ConstantSettings,
				CustomSettingsMode.ScannedSettings,
				CustomSettingsMode.CustomSettings,
				CustomSettingsMode.DriverSettings,
				CustomSettingsMode.ReferenceSettings
			}, 
			_ => new CustomSettingsMode[2]
			{
				CustomSettingsMode.CustomSettings,
				CustomSettingsMode.DriverSettings
			}, 
		};
	}

	private CustomSettingsMode[] ResolveCustomSettingsModeNVIDIAPageVMOption(NVIDIAPageVMOption nVIDIAPageVMOption)
	{
		if (nVIDIAPageVMOption != (NVIDIAPageVMOption)2)
		{
			return new CustomSettingsMode[5]
			{
				CustomSettingsMode.ConstantSettings,
				CustomSettingsMode.ScannedSettings,
				CustomSettingsMode.CustomSettings,
				CustomSettingsMode.DriverSettings,
				CustomSettingsMode.ReferenceSettings
			};
		}
		return new CustomSettingsMode[2]
		{
			CustomSettingsMode.CustomSettings,
			CustomSettingsMode.ScannedSettings
		};
	}

	private DescriptionModel ResolveDescriptionModel(uint value)
	{
		NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE = ResolveNVDRS_SETTING_TYPE(value);
		string text = FormatText(value);
		string text2 = FormatTextUInt32(value);
		if (text2 == null)
		{
			text2 = FormatText4(value, text);
		}
		text2 = NormalizeText(text2);
		DescriptionModel descriptionModel = new DescriptionModel();
		descriptionModel.SetNullable(nVDRS_SETTING_TYPE);
		descriptionModel.SetText2(text);
		descriptionModel.SetText(text2);
		descriptionModel.SetTextString(FormatText2(value));
		descriptionModel.SetFlag(ContainsItem(value));
		descriptionModel.SetFlagBoolean(IsValidUInt32(value));
		descriptionModel.Description = FormatText5(value);
		NVDRS_SETTING_TYPE? nVDRS_SETTING_TYPE2 = nVDRS_SETTING_TYPE;
		descriptionModel.SetUInt32(((nVDRS_SETTING_TYPE2.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE) & nVDRS_SETTING_TYPE2.HasValue) ? CalculateValue(value) : 0u);
		descriptionModel.SetUInt64((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE) ? CalculateValueUInt32(value) : 0uL);
		descriptionModel.SetText3((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE) ? FormatText3(value) : null);
		descriptionModel.SetByte((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE) ? ResolveByte(value) : null);
		nVDRS_SETTING_TYPE2 = nVDRS_SETTING_TYPE;
		descriptionModel.SetListValueModel2(((nVDRS_SETTING_TYPE2.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE) & nVDRS_SETTING_TYPE2.HasValue) ? ResolveValueModel23(value) : null);
		descriptionModel.SetList2((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE) ? ResolveValueModel24(value) : null);
		descriptionModel.SetList((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE) ? ResolveValueModel22(value) : null);
		descriptionModel.SetList3((nVDRS_SETTING_TYPE.GetValueOrDefault() == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE) ? ResolveValueModel2UInt32(value) : null);
		return descriptionModel;
	}

	private DescriptionModel ResolveDescriptionModelUInt32(uint value, DescriptionModel descriptionModel, NVIDIAPageVMOption nVIDIAPageVMOption)
	{
		DescriptionModel descriptionModel2 = new DescriptionModel();
		descriptionModel2.SetUInt32(descriptionModel.GetUInt32());
		descriptionModel2.SetUInt64(descriptionModel.GetUInt64());
		descriptionModel2.SetText3(descriptionModel.GetText4());
		descriptionModel2.SetByte(descriptionModel.GetByte());
		descriptionModel2.SetText2(descriptionModel.GetText3());
		descriptionModel2.SetNullable(descriptionModel.GetNullable());
		descriptionModel2.SetText(descriptionModel.GetText());
		descriptionModel2.SetTextString(descriptionModel.GetText2());
		descriptionModel2.SetFlag(descriptionModel.GetFlag());
		descriptionModel2.SetFlagBoolean(descriptionModel.GetFlag2());
		descriptionModel2.Description = descriptionModel.Description;
		DescriptionModel descriptionModel3 = descriptionModel2;
		if (string.IsNullOrEmpty(descriptionModel3.GetText3()))
		{
			descriptionModel3.SetText2($"0x{value:X8}");
		}
		CustomSettingsMode[] customSettingsModeArray = ResolveCustomSettingsModeNVIDIAPageVMOption(nVIDIAPageVMOption);
		if (descriptionModel.GetList2() != null)
		{
			descriptionModel3.SetListValueModel2(descriptionModel.GetList2().Where((BoosterX.Core.ValueModel2<uint> valueModel238) => customSettingsModeArray.Contains(valueModel238.CustomSettingsMode)).ToList());
		}
		if (descriptionModel.GetList3() != null)
		{
			descriptionModel3.SetList2(descriptionModel.GetList3().Where((BoosterX.Core.ValueModel2<ulong> valueModel239) => customSettingsModeArray.Contains(valueModel239.CustomSettingsMode)).ToList());
		}
		if (descriptionModel.GetList() != null)
		{
			descriptionModel3.SetList(descriptionModel.GetList().Where((BoosterX.Core.ValueModel2<string> valueModel240) => customSettingsModeArray.Contains(valueModel240.CustomSettingsMode)).ToList());
		}
		if (descriptionModel.GetList4() != null)
		{
			descriptionModel3.SetList3(descriptionModel.GetList4().Where((BoosterX.Core.ValueModel2<byte[]> valueModel241) => customSettingsModeArray.Contains(valueModel241.CustomSettingsMode)).ToList());
		}
		return descriptionModel3;
	}

	public DescriptionModel ResolveDescriptionModel2(uint value, NVIDIAPageVMOption nVIDIAPageVMOption)
	{
		if (_cache.ContainsKey(value))
		{
			return ResolveDescriptionModelUInt32(value, _cache[value], nVIDIAPageVMOption);
		}
		DescriptionModel descriptionModel = ResolveDescriptionModel(value);
		_cache.Add(value, descriptionModel);
		return ResolveDescriptionModelUInt32(value, descriptionModel, nVIDIAPageVMOption);
	}

	private string FormatText4(uint value, string text)
	{
		if (text == null)
		{
			return null;
		}
		if (text.ToUpper().Contains("SLI"))
		{
			return "SLI";
		}
		if (text.ToUpper().Contains("STEREO"))
		{
			return "Stereo";
		}
		if (text.StartsWith("0x"))
		{
			return "Unknown";
		}
		return "Other";
	}

	private bool ContainsItem(uint value)
	{
		return _list.FirstOrDefault((BoosterX.Core.SourceModelManager sourceModelMan27) => sourceModelMan27.GetSourceModel4().Source == CustomSettingsMode.DriverSettings)?.GetSourceModel4().GetUInt32().Contains(value) ?? false;
	}

	private bool IsValidUInt32(uint value)
	{
		BoosterX.Core.SourceModelManager sourceModelManager = _list.FirstOrDefault((BoosterX.Core.SourceModelManager sourceModelMan28) => sourceModelMan28.GetSourceModel4().Source == CustomSettingsMode.CustomSettings);
		if (sourceModelManager != null)
		{
			return ((SourceModel5)sourceModelManager.GetSourceModel4()).IsValidUInt32(value);
		}
		return false;
	}

	private string FormatText5(uint value)
	{
		BoosterX.Core.SourceModelManager sourceModelManager = _list.FirstOrDefault((BoosterX.Core.SourceModelManager sourceModelMan29) => sourceModelMan29.GetSourceModel4().Source == CustomSettingsMode.CustomSettings);
		string text = ((sourceModelManager != null) ? (((SourceModel5)sourceModelManager.GetSourceModel4()).FormatTextUInt32(value) ?? string.Empty) : string.Empty);
		BoosterX.Core.SourceModelManager sourceModelManager2 = _list.FirstOrDefault((BoosterX.Core.SourceModelManager sourceModelMan30) => sourceModelMan30.GetSourceModel4().Source == CustomSettingsMode.ReferenceSettings);
		string result = ((sourceModelManager2 != null) ? (((SourceModel5)sourceModelManager2.GetSourceModel4()).FormatTextUInt32(value) ?? string.Empty) : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			return result;
		}
		return text;
	}
}
