namespace BoosterX.Core;

internal sealed class IdModel6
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
