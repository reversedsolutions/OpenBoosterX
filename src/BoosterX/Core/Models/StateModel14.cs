using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StateModel14
{
	private BuildIdDto _buildIdDto;

	private CoreController39 _coreController39;

	public NotSubmittedMode State { get; set; }

	public BuildIdDto GetBuildIdDto()
	{
		return _buildIdDto;
	}

	public void SetBuildIdDto(BuildIdDto buildIdDto)
	{
		_buildIdDto = buildIdDto;
	}

	public CoreController39 GetCoreController39()
	{
		return _coreController39;
	}

	public void SetCoreController39(CoreController39 coreController39)
	{
		_coreController39 = coreController39;
	}
}
