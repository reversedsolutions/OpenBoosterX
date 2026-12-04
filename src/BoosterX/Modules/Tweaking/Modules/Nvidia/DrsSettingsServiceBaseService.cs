using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public abstract class DrsSettingsServiceBaseService
{
	protected internal SourceModelManager _sourceModelManager;

	protected internal NvidiaDrsService3 _nvidiaDrsService3;

	public readonly float Amount;

	private static float _amount;

	public DrsSettingsServiceBaseService(SourceModelManager sourceModelManager, NvidiaDrsService3 nvidiaDrsService3 = null)
	{
		_sourceModelManager = sourceModelManager;
		_nvidiaDrsService3 = nvidiaDrsService3;
		Amount = GetSingle2();
		SetSingle(Amount);
	}

	public static float GetSingle()
	{
		return _amount;
	}

	private static void SetSingle(float value)
	{
		_amount = value;
	}

	private float GetSingle2()
	{
		float result = 0f;
		uint pDriverVersion = 0u;
		StringBuilder szBuildBranchString = new StringBuilder(64);
		if (NVAPIDrsWrapper.SYS_GetDriverAndBranchVersion(ref pDriverVersion, szBuildBranchString) == NVAPI_STATUS.NVAPI_OK)
		{
			try
			{
				result = (float)pDriverVersion / 100f;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[DrsSettingsServiceBase] Failed to parse NVIDIA driver version internally", exception);
			}
		}
		return result;
	}

	protected internal void ApplyIntPtr(Action<IntPtr> callback, bool flag, bool flag2)
	{
		BoosterX.Core.NvidiaDrsService.Compute(delegate(IntPtr handle2)
		{
			callback(handle2);
			return true;
		}, flag, flag2);
	}

	protected T Compute<T>(Func<IntPtr, T> selector, bool flag)
	{
		return BoosterX.Core.NvidiaDrsService.Compute(selector, flag, flag2: false);
	}

	protected internal IntPtr ResolveIntPtr(IntPtr handle, string text)
	{
		IntPtr phProfile = IntPtr.Zero;
		if (string.IsNullOrEmpty(text))
		{
			NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_GetCurrentGlobalProfile(handle, ref phProfile);
			if (phProfile == IntPtr.Zero)
			{
				throw new NvidiaException("DRS_GetCurrentGlobalProfile", NVAPI_STATUS.NVAPI_PROFILE_NOT_FOUND);
			}
			if (nVAPI_STATUS != 0)
			{
				throw new NvidiaException("DRS_GetCurrentGlobalProfile", nVAPI_STATUS);
			}
		}
		else
		{
			NVAPI_STATUS nVAPI_STATUS2 = NVAPIDrsWrapper.DRS_FindProfileByName(handle, new StringBuilder(text), ref phProfile);
			switch (nVAPI_STATUS2)
			{
			case NVAPI_STATUS.NVAPI_PROFILE_NOT_FOUND:
				return IntPtr.Zero;
			default:
				throw new NvidiaException("DRS_FindProfileByName", nVAPI_STATUS2);
			case NVAPI_STATUS.NVAPI_OK:
				break;
			}
		}
		return phProfile;
	}

	protected internal IntPtr ResolveIntPtr2(IntPtr handle, string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentNullException("text");
		}
		IntPtr phProfile = IntPtr.Zero;
		NVDRS_PROFILE nVDRS_PROFILE = default(NVDRS_PROFILE);
		nVDRS_PROFILE.version = NVAPIDrsWrapper.NVDRS_PROFILE_VER;
		nVDRS_PROFILE.profileName = text;
		NVDRS_PROFILE pProfileInfo = nVDRS_PROFILE;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_CreateProfile(handle, ref pProfileInfo, ref phProfile);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_CreateProfile", nVAPI_STATUS);
		}
		return phProfile;
	}

	protected internal NVDRS_PROFILE ResolveNVDRS_PROFILE(IntPtr handle, IntPtr handle2)
	{
		NVDRS_PROFILE nVDRS_PROFILE = default(NVDRS_PROFILE);
		nVDRS_PROFILE.version = NVAPIDrsWrapper.NVDRS_PROFILE_VER;
		NVDRS_PROFILE pProfileInfo = nVDRS_PROFILE;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_GetProfileInfo(handle, handle2, ref pProfileInfo);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_GetProfileInfo", nVAPI_STATUS);
		}
		return pProfileInfo;
	}

	protected internal void ApplyIntPtr2(IntPtr handle, IntPtr handle2, NVDRS_SETTING nVDRS_SETTING)
	{
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SetSetting(handle, handle2, ref nVDRS_SETTING);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SetSetting", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr3(IntPtr handle, IntPtr handle2, uint count2, uint count3)
	{
		NVDRS_SETTING nVDRS_SETTING = default(NVDRS_SETTING);
		nVDRS_SETTING.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		nVDRS_SETTING.settingId = count2;
		nVDRS_SETTING.settingType = NVDRS_SETTING_TYPE.NVDRS_DWORD_TYPE;
		nVDRS_SETTING.settingLocation = NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION;
		nVDRS_SETTING.currentValue = new NVDRS_SETTING_UNION
		{
			dwordValue = count3
		};
		NVDRS_SETTING pSetting = nVDRS_SETTING;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SetSetting(handle, handle2, ref pSetting);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SetSetting", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr4(IntPtr handle, IntPtr handle2, uint count2, string text3)
	{
		NVDRS_SETTING nVDRS_SETTING = default(NVDRS_SETTING);
		nVDRS_SETTING.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		nVDRS_SETTING.settingId = count2;
		nVDRS_SETTING.settingType = NVDRS_SETTING_TYPE.NVDRS_WSTRING_TYPE;
		nVDRS_SETTING.settingLocation = NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION;
		nVDRS_SETTING.currentValue = new NVDRS_SETTING_UNION
		{
			stringValue = text3
		};
		NVDRS_SETTING pSetting = nVDRS_SETTING;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SetSetting(handle, handle2, ref pSetting);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SetSetting", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr5(IntPtr handle, IntPtr handle2, uint count2, ulong count3)
	{
		NVDRS_SETTING nVDRS_SETTING = default(NVDRS_SETTING);
		nVDRS_SETTING.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		nVDRS_SETTING.settingId = count2;
		nVDRS_SETTING.settingType = NVDRS_SETTING_TYPE.NVDRS_QWORD_TYPE;
		nVDRS_SETTING.settingLocation = NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION;
		nVDRS_SETTING.currentValue = new NVDRS_SETTING_UNION
		{
			qwordValue = count3
		};
		NVDRS_SETTING pSetting = nVDRS_SETTING;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SetSetting(handle, handle2, ref pSetting);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SetSetting", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr6(IntPtr handle, IntPtr handle2, uint count2, byte[] bytes)
	{
		NVDRS_SETTING nVDRS_SETTING = default(NVDRS_SETTING);
		nVDRS_SETTING.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		nVDRS_SETTING.settingId = count2;
		nVDRS_SETTING.settingType = NVDRS_SETTING_TYPE.NVDRS_BINARY_TYPE;
		nVDRS_SETTING.settingLocation = NVDRS_SETTING_LOCATION.NVDRS_CURRENT_PROFILE_LOCATION;
		nVDRS_SETTING.currentValue = new NVDRS_SETTING_UNION
		{
			binaryValue = bytes
		};
		NVDRS_SETTING pSetting = nVDRS_SETTING;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SetSetting(handle, handle2, ref pSetting);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SetSetting", nVAPI_STATUS);
		}
	}

	protected internal NVDRS_SETTING? ResolveNVDRS_SETTING(IntPtr handle, IntPtr handle2, uint count2)
	{
		NVDRS_SETTING nVDRS_SETTING = default(NVDRS_SETTING);
		nVDRS_SETTING.version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		NVDRS_SETTING pSetting = nVDRS_SETTING;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_GetSetting(handle, handle2, count2, ref pSetting);
		switch (nVAPI_STATUS)
		{
		case NVAPI_STATUS.NVAPI_SETTING_NOT_FOUND:
			return null;
		default:
			throw new NvidiaException("DRS_GetSetting", nVAPI_STATUS);
		case NVAPI_STATUS.NVAPI_OK:
			if (_nvidiaDrsService3 != null)
			{
				NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle, handle2);
				_nvidiaDrsService3.RunAction(nVDRS_PROFILE.profileName, ref pSetting);
			}
			return pSetting;
		}
	}

	protected internal uint? ResolveUInt32(IntPtr handle, IntPtr handle2, uint count2)
	{
		NVDRS_SETTING? nVDRS_SETTING = ResolveNVDRS_SETTING(handle, handle2, count2);
		if (!nVDRS_SETTING.HasValue)
		{
			return null;
		}
		return nVDRS_SETTING.Value.currentValue.dwordValue;
	}

	protected internal void ApplyIntPtr7(IntPtr handle, IntPtr handle2, string text2)
	{
		NVDRS_APPLICATION_V4 nVDRS_APPLICATION_V = default(NVDRS_APPLICATION_V4);
		nVDRS_APPLICATION_V.version = NVAPIDrsWrapper.NVDRS_APPLICATION_VER_V4;
		nVDRS_APPLICATION_V.appName = text2;
		NVDRS_APPLICATION_V4 pApplication = nVDRS_APPLICATION_V;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_CreateApplication(handle, handle2, ref pApplication);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_CreateApplication", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr8(IntPtr handle, IntPtr handle2, NVDRS_APPLICATION_V4 nVDRS_APPLICATION_V4)
	{
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_DeleteApplicationEx(handle, handle2, ref nVDRS_APPLICATION_V4);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_DeleteApplication", nVAPI_STATUS);
		}
	}

	protected internal List<IntPtr> ResolveIntPtr3(IntPtr handle)
	{
		List<IntPtr> list = new List<IntPtr>();
		IntPtr phProfile = IntPtr.Zero;
		uint num = 0u;
		while (true)
		{
			NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_EnumProfiles(handle, num, ref phProfile);
			if (nVAPI_STATUS == NVAPI_STATUS.NVAPI_OK)
			{
				list.Add(phProfile);
			}
			num++;
			switch (nVAPI_STATUS)
			{
			case NVAPI_STATUS.NVAPI_OK:
				break;
			default:
				throw new NvidiaException("DRS_EnumProfiles", nVAPI_STATUS);
			case NVAPI_STATUS.NVAPI_END_ENUMERATION:
				return list;
			}
		}
	}

	protected internal List<NVDRS_SETTING> ResolveNVDRS_SETTINGIntPtr(IntPtr handle, IntPtr handle2)
	{
		uint settingsCount = 512u;
		NVDRS_SETTING[] settings = new NVDRS_SETTING[512];
		settings[0].version = NVAPIDrsWrapper.NVDRS_SETTING_VER;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_EnumSettings(handle, handle2, 0u, ref settingsCount, ref settings);
		switch (nVAPI_STATUS)
		{
		case NVAPI_STATUS.NVAPI_END_ENUMERATION:
			return new List<NVDRS_SETTING>();
		default:
			throw new NvidiaException("DRS_EnumSettings", nVAPI_STATUS);
		case NVAPI_STATUS.NVAPI_OK:
			if (_nvidiaDrsService3 != null)
			{
				NVDRS_PROFILE nVDRS_PROFILE = ResolveNVDRS_PROFILE(handle, handle2);
				for (int i = 0; i < settingsCount; i++)
				{
					_nvidiaDrsService3.RunAction(nVDRS_PROFILE.profileName, ref settings[i]);
				}
			}
			return settings.ToList();
		}
	}

	protected internal List<NVDRS_APPLICATION_V4> ResolveNVDRS_APPLICATION_V4(IntPtr handle, IntPtr handle2)
	{
		uint appCount = 512u;
		NVDRS_APPLICATION_V4[] apps = new NVDRS_APPLICATION_V4[512];
		apps[0].version = NVAPIDrsWrapper.NVDRS_APPLICATION_VER_V4;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_EnumApplications(handle, handle2, 0u, ref appCount, ref apps);
		return nVAPI_STATUS switch
		{
			NVAPI_STATUS.NVAPI_END_ENUMERATION => new List<NVDRS_APPLICATION_V4>(), 
			NVAPI_STATUS.NVAPI_OK => apps.ToList(), 
			_ => throw new NvidiaException("DRS_EnumApplications", nVAPI_STATUS), 
		};
	}

	protected internal IntPtr ResolveIntPtr4(IntPtr handle, string text)
	{
		IntPtr phProfile = IntPtr.Zero;
		NVDRS_APPLICATION_V4 nVDRS_APPLICATION_V = default(NVDRS_APPLICATION_V4);
		nVDRS_APPLICATION_V.version = NVAPIDrsWrapper.NVDRS_APPLICATION_VER_V4;
		NVDRS_APPLICATION_V4 pApplication = nVDRS_APPLICATION_V;
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_FindApplicationByName(handle, new StringBuilder(text), ref phProfile, ref pApplication);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_FindApplicationByName", nVAPI_STATUS);
		}
		return phProfile;
	}

	protected internal void ApplyIntPtr9(IntPtr handle)
	{
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SaveSettings(handle);
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SaveSettings", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr10(IntPtr handle, string text)
	{
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_LoadSettingsFromFileEx(handle, new StringBuilder(text));
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_LoadSettingsFromFileEx", nVAPI_STATUS);
		}
	}

	protected internal void ApplyIntPtr11(IntPtr handle, string text)
	{
		NVAPI_STATUS nVAPI_STATUS = NVAPIDrsWrapper.DRS_SaveSettingsToFileEx(handle, new StringBuilder(text));
		if (nVAPI_STATUS != 0)
		{
			throw new NvidiaException("DRS_SaveSettingsToFileEx", nVAPI_STATUS);
		}
	}
}
