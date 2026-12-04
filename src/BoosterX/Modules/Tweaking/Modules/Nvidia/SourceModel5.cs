using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class SourceModel5 : SourceModel4
{
	private readonly UserfriendlyNameDtoEntry _userfriendlyNameDtoEntry;

	private readonly CustomSettingsMode _source;

	public CustomSettingsMode Source => _source;

	public SourceModel5(UserfriendlyNameDtoEntry userfriendlyNameDtoEntry, CustomSettingsMode customSettingsMode = CustomSettingsMode.CustomSettings)
	{
		_userfriendlyNameDtoEntry = userfriendlyNameDtoEntry;
		_source = customSettingsMode;
	}

	public NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPE(uint value)
	{
		return ResolveNVDRS_SETTING_TYPEString(_userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa6) => userfriendlyNa6.SettingId.Equals(value))?.FallbackType);
	}

	NVDRS_SETTING_TYPE? SourceModel4.ResolveNVDRS_SETTING_TYPE(uint value)
	{

		return this.ResolveNVDRS_SETTING_TYPE(value);
	}

	private NVDRS_SETTING_TYPE? ResolveNVDRS_SETTING_TYPEString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return value.ToLowerInvariant() switch
		{
			"qword" => NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE,
			"binary" => NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE,
			"string" => NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE,
			"dword" => NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE,
			_ => throw new ArgumentOutOfRangeException(value),
		};
	}

	public string FormatText(uint value)
	{
		return _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa10) => userfriendlyNa10.SettingId.Equals(value))?.UserfriendlyName;
	}

	string SourceModel4.FormatText(uint value)
	{

		return this.FormatText(value);
	}

	public uint? ResolveUInt32(uint value)
	{
		return _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa17) => userfriendlyNa17.SettingId.Equals(value))?.DefaultValue;
	}

	uint? SourceModel4.ResolveUInt32(uint value)
	{

		return this.ResolveUInt32(value);
	}

	public ulong? ResolveUInt64(uint value)
	{
		return _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa15) => userfriendlyNa15.SettingId.Equals(value))?.DefaultQwordValue;
	}

	ulong? SourceModel4.ResolveUInt64(uint value)
	{

		return this.ResolveUInt64(value);
	}

	public string FormatText4(uint value)
	{
		return null;
	}

	string SourceModel4.FormatText4(uint value)
	{

		return this.FormatText4(value);
	}

	public List<BoosterX.Core.ValueModel2<string>> ResolveValueModel2(uint value)
	{
		return null;
	}

	List<BoosterX.Core.ValueModel2<string>> SourceModel4.ResolveValueModel2(uint value)
	{

		return this.ResolveValueModel2(value);
	}

	public List<BoosterX.Core.ValueModel2<uint>> ResolveValueModel22(uint value)
	{
		UserfriendlyNameDto2 userfriendlyNameDto = _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa8) => userfriendlyNa8.SettingId.Equals(value));
		if (userfriendlyNameDto?.SettingValues != null)
		{
			int count = 0;
			return userfriendlyNameDto.SettingValues.Select(delegate(UserfriendlyNameDto userfriendlyNa19)
			{
				BoosterX.Core.ValueModel2<uint> valueModel = new BoosterX.Core.ValueModel2<uint>(Source);
				valueModel.SetNumber(count++);
				valueModel.Value = userfriendlyNa19.SettingValue;
				valueModel.SetText((_source == CustomSettingsMode.CustomSettings) ? userfriendlyNa19.UserfriendlyName : (UInt32Handler4.FormatText(userfriendlyNa19.SettingValue) + " " + userfriendlyNa19.UserfriendlyName));
				return valueModel;
			}).ToList();
		}
		return null;
	}

	List<BoosterX.Core.ValueModel2<uint>> SourceModel4.ResolveValueModel22(uint value)
	{

		return this.ResolveValueModel22(value);
	}

	public List<BoosterX.Core.ValueModel2<ulong>> ResolveValueModel23(uint value)
	{
		UserfriendlyNameDto2 userfriendlyNameDto = _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa27) => userfriendlyNa27.SettingId.Equals(value));
		if (userfriendlyNameDto?.SettingValues != null)
		{
			int count = 0;
			return userfriendlyNameDto.SettingValues.Select(delegate(UserfriendlyNameDto userfriendlyNa21)
			{
				BoosterX.Core.ValueModel2<ulong> valueModel = new BoosterX.Core.ValueModel2<ulong>(Source);
				valueModel.SetNumber(count++);
				valueModel.Value = userfriendlyNa21.QwordSettingValue;
				valueModel.SetText(userfriendlyNa21.UserfriendlyName);
				return valueModel;
			}).ToList();
		}
		return null;
	}

	List<BoosterX.Core.ValueModel2<ulong>> SourceModel4.ResolveValueModel23(uint value)
	{

		return this.ResolveValueModel23(value);
	}

	public List<uint> GetUInt32()
	{
		return _userfriendlyNameDtoEntry.List.Select((UserfriendlyNameDto2 userfriendlyNa13) => userfriendlyNa13.SettingId).ToList();
	}

	List<uint> SourceModel4.GetUInt32()
	{

		return this.GetUInt32();
	}

	public string FormatText2(uint value)
	{
		UserfriendlyNameDto2 userfriendlyNameDto = _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa2) => userfriendlyNa2.SettingId.Equals(value));
		if (userfriendlyNameDto != null && !string.IsNullOrWhiteSpace(userfriendlyNameDto.GroupName))
		{
			return userfriendlyNameDto.GroupName;
		}
		return null;
	}

	string SourceModel4.FormatText2(uint value)
	{

		return this.FormatText2(value);
	}

	public string FormatText3(uint value)
	{
		return _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa4) => userfriendlyNa4.SettingId.Equals(value))?.AlternateNames;
	}

	string SourceModel4.FormatText3(uint value)
	{

		return this.FormatText3(value);
	}

	public byte[] ResolveByte(uint value)
	{
		return null;
	}

	byte[] SourceModel4.ResolveByte(uint value)
	{

		return this.ResolveByte(value);
	}

	public List<BoosterX.Core.ValueModel2<byte[]>> ResolveValueModel24(uint value)
	{
		return null;
	}

	List<BoosterX.Core.ValueModel2<byte[]>> SourceModel4.ResolveValueModel24(uint value)
	{

		return this.ResolveValueModel24(value);
	}

	public bool IsValidUInt32(uint value)
	{
		UserfriendlyNameDto2 userfriendlyNameDto = _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa23) => userfriendlyNa23.SettingId.Equals(value));
		float single = DrsSettingsServiceBaseService.GetSingle();
		if (single > 0f)
		{
			if (single > 425.31f && (value & 0xFF000000u) == 1879048192)
			{
				return true;
			}
			if (userfriendlyNameDto != null && userfriendlyNameDto.MinRequiredDriverVersion > 0f && userfriendlyNameDto.MinRequiredDriverVersion > single)
			{
				return true;
			}
			if (userfriendlyNameDto != null && userfriendlyNameDto.MaxRequiredDriverVersion > 0f && userfriendlyNameDto.MaxRequiredDriverVersion < single)
			{
				return true;
			}
		}
		return userfriendlyNameDto?.Hidden ?? false;
	}

	public string FormatTextUInt32(uint value)
	{
		return _userfriendlyNameDtoEntry.List.FirstOrDefault((UserfriendlyNameDto2 userfriendlyNa25) => userfriendlyNa25.SettingId.Equals(value))?.Description;
	}
}
