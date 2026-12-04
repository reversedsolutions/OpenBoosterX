using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ReasonModel18
{
	private ExecutablePathModel _executablePathModel;

	private RawSchemaVersionDto _rawSchemaVersionDto;

	private AdapterIndexDto2 _adapterIndexDto2;

	public SupportedMode Status { get; set; }

	public string Reason { get; set; }

	public EngineVersionDto Version { get; set; }

	public ErrorSchemaVersionDto Error { get; set; }

	public bool IsSupported => Status == SupportedMode.Supported;

	public ExecutablePathModel GetExecutablePathModel()
	{
		return _executablePathModel;
	}

	public void SetExecutablePathModel(ExecutablePathModel executablePathModel)
	{
		_executablePathModel = executablePathModel;
	}

	public RawSchemaVersionDto GetRawSchemaVersionDto()
	{
		return _rawSchemaVersionDto;
	}

	public void SetRawSchemaVersionDto(RawSchemaVersionDto rawSchemaVersionDto)
	{
		_rawSchemaVersionDto = rawSchemaVersionDto;
	}

	public AdapterIndexDto2 GetAdapterIndexDto2()
	{
		return _adapterIndexDto2;
	}

	public void SetAdapterIndexDto2(AdapterIndexDto2 adapterIndexDto2)
	{
		_adapterIndexDto2 = adapterIndexDto2;
	}
}
