using System.Collections.Generic;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.Core;

public struct ProfilesRecord
{
	private readonly BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel _versionModel;

	public List<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> Profiles { get; }

	public ProfilesRecord(List<BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel> items, BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel versionModel)
	{
		Profiles = items;
		_versionModel = versionModel;
	}

	public readonly BoosterX.Modules.Tweaking.Modules.Nvidia.VersionModel GetVersionModel()
	{
		return _versionModel;
	}
}
