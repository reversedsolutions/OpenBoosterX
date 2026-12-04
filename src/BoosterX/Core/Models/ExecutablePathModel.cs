namespace BoosterX.Core;

internal sealed class ExecutablePathModel
{
	private string _text;

	private string _text2;

	private string _text3;

	private BuildIdDto2 _buildIdDto2;

	private ManifestVersionDto _manifestVersionDto;

	public string ExecutablePath { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public BuildIdDto2 GetBuildIdDto2()
	{
		return _buildIdDto2;
	}

	public void SetBuildIdDto2(BuildIdDto2 buildIdDto2)
	{
		_buildIdDto2 = buildIdDto2;
	}

	public ManifestVersionDto GetManifestVersionDto()
	{
		return _manifestVersionDto;
	}

	public void SetManifestVersionDto(ManifestVersionDto manifestVersionDto)
	{
		_manifestVersionDto = manifestVersionDto;
	}
}
