namespace BoosterX.Core;

internal sealed class CountModelManager
{
	private bool _flag;

	private string _text;

	private CountModel _countModel;

	private CountModel _countModel2;

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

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
}
