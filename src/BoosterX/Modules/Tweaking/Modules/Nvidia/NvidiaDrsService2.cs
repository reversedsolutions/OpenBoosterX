using System;
using BoosterX.UI;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class NvidiaDrsService2
{
	internal static bool Matches(NVDRS_SETTING nVDRS_SETTING, SNIDto sNIDto)
	{
		SNIDto sNIDto2 = ResolveSNIDto(nVDRS_SETTING);
		return sNIDto.SV.Equals(sNIDto2.SV);
	}

	internal static SNIDto ResolveSNIDto(NVDRS_SETTING nVDRS_SETTING)
	{
		return new SNIDto
		{
			SID = nVDRS_SETTING.settingId,
			SNI = nVDRS_SETTING.settingName,
			SV = FormatText(nVDRS_SETTING),
			NvidiaDrsResult = ResolveNvidiaDrsResult(nVDRS_SETTING.settingType)
		};
	}

	private static string FormatText(NVDRS_SETTING nVDRS_SETTING)
	{
		NVDRS_SETTING_UNION nVDRS_SETTING_UNION = nVDRS_SETTING.currentValue;
		if (nVDRS_SETTING.isCurrentPredefined == 1)
		{
			nVDRS_SETTING_UNION = nVDRS_SETTING.predefinedValue;
		}
		return nVDRS_SETTING.settingType switch
		{
			NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE => nVDRS_SETTING_UNION.dwordValue.ToString(), 
			NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE => Convert.ToBase64String(nVDRS_SETTING_UNION.binaryValue), 
			NVDRS_SETTING_TYPE.NVDRS_STRING_TYPE => nVDRS_SETTING_UNION.ansiStringValue, 
			NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE => nVDRS_SETTING_UNION.stringValue, 
			NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE => nVDRS_SETTING_UNION.qwordValue.ToString(), 
			_ => throw new Exception("invalid setting type"), 
		};
	}

	private static NvidiaDrsResult ResolveNvidiaDrsResult(NVDRS_SETTING_TYPE nVDRS_SETTING_TYPE)
	{
		return nVDRS_SETTING_TYPE switch
		{
			NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE => (NvidiaDrsResult)3, 
			NVDRS_SETTING_TYPE.NVDRS_STRING_TYPE => (NvidiaDrsResult)1, 
			NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE => (NvidiaDrsResult)2, 
			NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE => (NvidiaDrsResult)4, 
			_ => (NvidiaDrsResult)0, 
		};
	}

	internal static NVDRS_SETTING ResolveNVDRS_SETTING(SNIDto sNIDto)
	{
		NVDRS_SETTING result = default(NVDRS_SETTING);
		result.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		result.settingId = sNIDto.SID;
		result.settingType = ResolveNVDRS_SETTING_TYPE(sNIDto.NvidiaDrsResult);
		result.settingLocation = NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION;
		result.currentValue = ResolveNVDRS_SETTING_UNION(sNIDto.NvidiaDrsResult, sNIDto.SV);
		return result;
	}

	private static NVDRS_SETTING_UNION ResolveNVDRS_SETTING_UNION(NvidiaDrsResult nvidiaDrsResult, string text)
	{
		NVDRS_SETTING_UNION result = default(NVDRS_SETTING_UNION);
		switch (nvidiaDrsResult)
		{
		default:
			throw new Exception("invalid value type");
		case (NvidiaDrsResult)0:
			result.dwordValue = uint.Parse(text);
			break;
		case (NvidiaDrsResult)1:
			result.ansiStringValue = text;
			break;
		case (NvidiaDrsResult)2:
			result.stringValue = text;
			break;
		case (NvidiaDrsResult)3:
			result.binaryValue = Convert.FromBase64String(text);
			break;
		case (NvidiaDrsResult)4:
			result.qwordValue = ulong.Parse(text);
			break;
		}
		return result;
	}

	private static NVDRS_SETTING_TYPE ResolveNVDRS_SETTING_TYPE(NvidiaDrsResult nvidiaDrsResult)
	{
		return nvidiaDrsResult switch
		{
			(NvidiaDrsResult)1 => NVDRS_SETTING_TYPE.NVDRS_STRING_TYPE, 
			(NvidiaDrsResult)2 => NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE, 
			(NvidiaDrsResult)3 => NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE, 
			(NvidiaDrsResult)4 => NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE, 
			_ => NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE, 
		};
	}
}
