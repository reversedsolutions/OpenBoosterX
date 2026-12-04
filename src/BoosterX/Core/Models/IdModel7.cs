namespace BoosterX.Core;

internal sealed class IdModel7
{
	private CountModel _countModel;

	public string Id { get; set; }

	public CountModel GetCountModel()
	{
		return _countModel;
	}

	public void SetCountModel(CountModel countModel)
	{
		_countModel = countModel;
	}
}
