namespace BoosterX.Core;

internal sealed class SummaryModel
{
	private TransitionModelManager _transitionModelManager;

	private ScoreModel2 _scoreModel2;

	private CountModelManager3 _countModelManager3;

	private ScoreModel _scoreModel;

	private VersionModel3 _versionModel3;

	private ScoreModel3 _scoreModel3;

	private DebuggerModel _debuggerModel;

	private OperatingSystemModel _operatingSystemModel;

	private SchemaVersionDto _schemaVersionDto;

	private BaselineModel2 _baselineModel2;

	private CpuModel3 _cpuModel3;

	private string _text;

	public RunIdModel Summary { get; set; }

	public CountModelManager3 Cpu { get; set; }

	public CountModelManager3Manager Gpu { get; set; }

	public CountModelManager Display { get; set; }

	public CpuModel3 Score { get; set; }

	public TransitionModelManager GetTransitionModelManager()
	{
		return _transitionModelManager;
	}

	public void SetTransitionModelManager(TransitionModelManager transitionModelManager)
	{
		_transitionModelManager = transitionModelManager;
	}

	public ScoreModel2 GetScoreModel2()
	{
		return _scoreModel2;
	}

	public void SetScoreModel2(ScoreModel2 scoreModel2)
	{
		_scoreModel2 = scoreModel2;
	}

	public CountModelManager3 GetCountModelManager3()
	{
		return _countModelManager3;
	}

	public void SetCountModelManager3(CountModelManager3 countModelManager3)
	{
		_countModelManager3 = countModelManager3;
	}

	public ScoreModel GetScoreModel()
	{
		return _scoreModel;
	}

	public void SetScoreModel(ScoreModel scoreModel)
	{
		_scoreModel = scoreModel;
	}

	public VersionModel3 GetVersionModel3()
	{
		return _versionModel3;
	}

	public void SetVersionModel3(VersionModel3 versionModel3)
	{
		_versionModel3 = versionModel3;
	}

	public ScoreModel3 GetScoreModel3()
	{
		return _scoreModel3;
	}

	public void SetScoreModel3(ScoreModel3 scoreModel3)
	{
		_scoreModel3 = scoreModel3;
	}

	public DebuggerModel GetDebuggerModel()
	{
		return _debuggerModel;
	}

	public void SetDebuggerModel(DebuggerModel debuggerModel)
	{
		_debuggerModel = debuggerModel;
	}

	public OperatingSystemModel GetOperatingSystemModel()
	{
		return _operatingSystemModel;
	}

	public void SetOperatingSystemModel(OperatingSystemModel operatingSystemModel)
	{
		_operatingSystemModel = operatingSystemModel;
	}

	public SchemaVersionDto GetSchemaVersionDto()
	{
		return _schemaVersionDto;
	}

	public void SetSchemaVersionDto(SchemaVersionDto schemaVersionDto)
	{
		_schemaVersionDto = schemaVersionDto;
	}

	public BaselineModel2 GetBaselineModel2()
	{
		return _baselineModel2;
	}

	public void SetBaselineModel2(BaselineModel2 baselineModel2)
	{
		_baselineModel2 = baselineModel2;
	}

	public CpuModel3 GetCpuModel3()
	{
		return _cpuModel3;
	}

	public void SetCpuModel3(CpuModel3 cpuModel3)
	{
		_cpuModel3 = cpuModel3;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
