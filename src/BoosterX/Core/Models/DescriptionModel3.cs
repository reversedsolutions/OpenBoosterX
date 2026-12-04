using BoosterX.Modules.PcBenchmark.Domain;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class DescriptionModel3
{
	private OnlyModel _onlyModel;

	public string Name { get; set; }

	public string Description { get; set; }

	public MaterialIconKind Icon { get; set; }

	public PcBenchmarkExecutionProfileKind Kind { get; set; }

	public OnlyModel GetOnlyModel()
	{
		return _onlyModel;
	}

	public void SetOnlyModel(OnlyModel onlyModel)
	{
		_onlyModel = onlyModel;
	}

	public bool Validate()
	{
		return GetOnlyModel() == null;
	}
}
