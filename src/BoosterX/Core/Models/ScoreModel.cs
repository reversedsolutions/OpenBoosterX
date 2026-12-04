namespace BoosterX.Core;

internal sealed class ScoreModel
{
	private CountModel _countModel;

	private CountModel _countModel2;

	private CountModel _countModel3;

	private CountModel _countModel4;

	public double? Score { get; set; }

	public CountModel GetCountModel()
	{
		return _countModel;
	}

	public void SetCountModel(CountModel countModel)
	{
		_countModel = countModel;
	}

	public CountModel GetCountModel2()
	{
		return _countModel2;
	}

	public void SetCountModel2(CountModel countModel)
	{
		_countModel2 = countModel;
	}

	public CountModel GetCountModel3()
	{
		return _countModel3;
	}

	public void SetCountModel3(CountModel countModel)
	{
		_countModel3 = countModel;
	}

	public CountModel GetCountModel4()
	{
		return _countModel4;
	}

	public void SetCountModel4(CountModel countModel)
	{
		_countModel4 = countModel;
	}
}
