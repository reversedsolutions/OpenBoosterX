using System.Collections.Generic;
using System.Text;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class SourceModel2 : SourceModel4
{
	private readonly Dictionary<uint, DescriptionModel> _cache = new Dictionary<uint, DescriptionModel>();

	private readonly List<uint> _list;

	private readonly HashSet<uint> __set = new HashSet<uint>();

	public CustomSettingsMode Source => CustomSettingsMode.DriverSettings;

	public SourceModel2()
	{
		_list = CreateUInt32();
	}

	private List<uint> CreateUInt32()
	{
		List<uint> settingIds = new List<uint>();
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_EnumAvailableSettingIds(out settingIds, 512u);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_EnumAvailableSettingIds", nVAPI_STATUS);
		}
		return settingIds;
	}

	private DescriptionModel ResolveDescriptionModel(uint value)
	{
		if ((value & 0xFFFFF000u) == 281530368)
		{
			return null;
		}
		NVDRS_SETTING_VALUES nVDRS_SETTING_VALUES = default(NVDRS_SETTING_VALUES);
		nVDRS_SETTING_VALUES.version = NVAPIDrsWrapper.NVDRS_SETTING_VALUES_VER;
		NVDRS_SETTING_VALUES settingValues = nVDRS_SETTING_VALUES;
		uint pMaxNumValues = 255u;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_EnumAvailableSettingValues(value, ref pMaxNumValues, ref settingValues);
		switch (nVAPI_STATUS)
		{
		case NVAPI_STATUS.NVAPI_SETTING_NOT_FOUND:
			return null;
		default:
			throw new NvidiaException("DRS_EnumAvailableSettingValues", nVAPI_STATUS);
		case NVAPI_STATUS.NVAPI_OK:
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			nVAPI_STATUS = NVAPIDrsWrapper.DRS_GetSettingNameFromId(value, stringBuilder);
			if (nVAPI_STATUS != 0)
			{
				throw new NvidiaException("DRS_GetSettingNameFromId", nVAPI_STATUS);
			}
			string text = stringBuilder.ToString();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = UInt32Handler4.FormatText(value);
			}
			DescriptionModel descriptionModel = new DescriptionModel();
			descriptionModel.SetNullable(settingValues.settingType);
			descriptionModel.SetText2(text);
			DescriptionModel descriptionModel2 = descriptionModel;
			if (settingValues.numSettingValues != 0)
			{
				__set.Add(value);
			}
			if (settingValues.settingType == NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE)
			{
				descriptionModel2.SetUInt32(settingValues.defaultValue.dwordValue);
				descriptionModel2.SetListValueModel2(new List<BoosterX.Core.ValueModel2<uint>>());
				for (int i = 0; i < settingValues.numSettingValues; i++)
				{
					List<BoosterX.Core.ValueModel2<uint>> list = descriptionModel2.GetList2();
					BoosterX.Core.ValueModel2<uint> valueModel = new BoosterX.Core.ValueModel2<uint>(Source);
					valueModel.Value = settingValues.settingValues[i].dwordValue;
					valueModel.SetText(UInt32Handler4.FormatText(settingValues.settingValues[i].dwordValue));
					list.Add(valueModel);
				}
			}
			if (settingValues.settingType == NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE)
			{
				descriptionModel2.SetUInt64(settingValues.defaultValue.qwordValue);
				descriptionModel2.SetList2(new List<BoosterX.Core.ValueModel2<ulong>>());
				for (int j = 0; j < settingValues.numSettingValues; j++)
				{
					List<BoosterX.Core.ValueModel2<ulong>> list2 = descriptionModel2.GetList3();
					BoosterX.Core.ValueModel2<ulong> valueModel2 = new BoosterX.Core.ValueModel2<ulong>(Source);
					valueModel2.Value = settingValues.settingValues[j].qwordValue;
					valueModel2.SetText(UInt32Handler4.FormatTextUInt64(settingValues.settingValues[j].qwordValue));
					list2.Add(valueModel2);
				}
			}
			if (settingValues.settingType == NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE)
			{
				descriptionModel2.SetText3(settingValues.defaultValue.stringValue);
				descriptionModel2.SetList(new List<BoosterX.Core.ValueModel2<string>>());
				for (int k = 0; k < settingValues.numSettingValues; k++)
				{
					string stringValue = settingValues.settingValues[k].stringValue;
					if (stringValue != null)
					{
						List<BoosterX.Core.ValueModel2<string>> list3 = descriptionModel2.GetList();
						BoosterX.Core.ValueModel2<string> valueModel3 = new BoosterX.Core.ValueModel2<string>(Source);
						valueModel3.Value = stringValue;
						valueModel3.SetText(stringValue);
						list3.Add(valueModel3);
					}
				}
			}
			if (settingValues.settingType == NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE)
			{
				descriptionModel2.SetByte(settingValues.defaultValue.binaryValue);
				descriptionModel2.SetList3(new List<BoosterX.Core.ValueModel2<byte[]>>());
				for (int l = 0; l < settingValues.numSettingValues; l++)
				{
					byte[] binaryValue = settingValues.settingValues[l].binaryValue;
					if (binaryValue != null)
					{
						List<BoosterX.Core.ValueModel2<byte[]>> list4 = descriptionModel2.GetList4();
						BoosterX.Core.ValueModel2<byte[]> valueModel4 = new BoosterX.Core.ValueModel2<byte[]>(Source);
						valueModel4.Value = binaryValue;
						valueModel4.SetText(UInt32Handler4.FormatTextByte(binaryValue));
						list4.Add(valueModel4);
					}
				}
			}
			return descriptionModel2;
		}
		}
	}

	private DescriptionModel ResolveDescriptionModelUInt32(uint value)
	{
		if (_cache.ContainsKey(value))
		{
			return _cache[value];
		}
		DescriptionModel descriptionModel = ResolveDescriptionModel(value);
		if (descriptionModel != null)
		{
			_cache.Add(value, descriptionModel);
			return descriptionModel;
		}
		return null;
	}

	public string FormatText(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetText3();
	}

	string SourceModel4.FormatText(uint value)
	{

		return this.FormatText(value);
	}

	public uint? ResolveUInt32(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetUInt32();
	}

	uint? SourceModel4.ResolveUInt32(uint value)
	{

		return this.ResolveUInt32(value);
	}

	public ulong? ResolveUInt64(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetUInt64();
	}

	ulong? SourceModel4.ResolveUInt64(uint value)
	{

		return this.ResolveUInt64(value);
	}

	public string FormatText4(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetText4();
	}

	string SourceModel4.FormatText4(uint value)
	{

		return this.FormatText4(value);
	}

	public List<BoosterX.Core.ValueModel2<string>> ResolveValueModel2(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetList();
	}

	List<BoosterX.Core.ValueModel2<string>> SourceModel4.ResolveValueModel2(uint value)
	{

		return this.ResolveValueModel2(value);
	}

	public List<BoosterX.Core.ValueModel2<uint>> ResolveValueModel22(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetList2();
	}

	List<BoosterX.Core.ValueModel2<uint>> SourceModel4.ResolveValueModel22(uint value)
	{

		return this.ResolveValueModel22(value);
	}

	public List<BoosterX.Core.ValueModel2<ulong>> ResolveValueModel23(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetList3();
	}

	List<BoosterX.Core.ValueModel2<ulong>> SourceModel4.ResolveValueModel23(uint value)
	{

		return this.ResolveValueModel23(value);
	}

	public List<uint> GetUInt32()
	{
		return _list;
	}

	List<uint> SourceModel4.GetUInt32()
	{

		return this.GetUInt32();
	}

	public NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPE(uint value)
	{
		DescriptionModel descriptionModel = ResolveDescriptionModelUInt32(value);
		if (descriptionModel != null && __set.Contains(value))
		{
			return descriptionModel.GetNullable();
		}
		return null;
	}

	NVDRS_SETTING_TYPE? SourceModel4.ResolveNVDRS_SETTING_TYPE(uint value)
	{

		return this.ResolveNVDRS_SETTING_TYPE(value);
	}

	public string FormatText2(uint value)
	{
		return null;
	}

	string SourceModel4.FormatText2(uint value)
	{

		return this.FormatText2(value);
	}

	public string FormatText3(uint value)
	{
		return null;
	}

	string SourceModel4.FormatText3(uint value)
	{

		return this.FormatText3(value);
	}

	public byte[] ResolveByte(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetByte();
	}

	byte[] SourceModel4.ResolveByte(uint value)
	{

		return this.ResolveByte(value);
	}

	public List<BoosterX.Core.ValueModel2<byte[]>> ResolveValueModel24(uint value)
	{
		return ResolveDescriptionModelUInt32(value)?.GetList4();
	}

	List<BoosterX.Core.ValueModel2<byte[]>> SourceModel4.ResolveValueModel24(uint value)
	{

		return this.ResolveValueModel24(value);
	}
}
