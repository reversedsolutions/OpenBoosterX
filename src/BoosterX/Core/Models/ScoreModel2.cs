namespace BoosterX.Core;

internal sealed class ScoreModel2
{
	private CountModelManager3 _countModelManager3;

	public double? Score { get; set; }

	public CountModelManager3 Cpu { get; set; }

	public CountModelManager3Manager Gpu { get; set; }

	public CountModelManager3 GetCountModelManager3()
	{
		return _countModelManager3;
	}

	public void SetCountModelManager3(CountModelManager3 countModelManager3)
	{
		_countModelManager3 = countModelManager3;
	}
}
