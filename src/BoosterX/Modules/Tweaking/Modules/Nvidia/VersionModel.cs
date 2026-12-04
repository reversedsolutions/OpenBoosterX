using System;
using BoosterX.Core;
using NvidiaX.NVIDIA.Native.NVAPI;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

public sealed class VersionModel : IComparable<VersionModel>
{
	private NVDRS_GPU_SUPPORT _nVDRS_GPU_SUPPORT;

	private bool _flag;

	private int _number;

	private string[] __string = Array.Empty<string>();

	private int _number2;

	public int Version { get; set; }

	public string ProfileName { get; set; }

	public VersionModel()
	{
	}

	public VersionModel(NVDRS_PROFILE nVDRS_PROFILE)
	{
		Version = (int)nVDRS_PROFILE.version;
		ProfileName = nVDRS_PROFILE.profileName;
		SetNVDRS_GPU_SUPPORT(nVDRS_PROFILE.gpuSupport);
		SetFlag(nVDRS_PROFILE.isPredefined == 1);
		SetNumber((int)nVDRS_PROFILE.numOfApps);
		SetNumberInt32((int)nVDRS_PROFILE.numOfSettings);
	}

	public NVDRS_GPU_SUPPORT GetNVDRS_GPU_SUPPORT()
	{
		return _nVDRS_GPU_SUPPORT;
	}

	public void SetNVDRS_GPU_SUPPORT(NVDRS_GPU_SUPPORT nVDRS_GPU_SUPPORT)
	{
		_nVDRS_GPU_SUPPORT = nVDRS_GPU_SUPPORT;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public string[] GetString()
	{
		return __string;
	}

	public void SetString(string[] values)
	{
		__string = values;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public override string ToString()
	{
		if (!ProfileName.Equals("base profile", StringComparison.OrdinalIgnoreCase))
		{
			return ProfileName;
		}
		return LocalizationService.GetString("GlobalProfile");
	}

	public int CompareTo(VersionModel versionModel)
	{
		if (!ProfileName.Equals("base profile", StringComparison.OrdinalIgnoreCase))
		{
			return ProfileName.CompareTo(versionModel.ProfileName);
		}
		return 0;
	}

	int IComparable<VersionModel>.CompareTo(VersionModel versionModel)
	{

		return this.CompareTo(versionModel);
	}
}
