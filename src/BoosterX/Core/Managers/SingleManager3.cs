namespace BoosterX.Core;

internal sealed class SingleManager3
{
	private float? _nullable;

	private float _single;

	private float _single2;

	private string _text;

	public float? GetNullable()
	{
		return _nullable;
	}

	public void SetSingle(float? value)
	{
		_nullable = value;
	}

	public float GetSingle()
	{
		return _single;
	}

	public void SetAmount(float value)
	{
		_single = value;
	}

	public float GetSingle2()
	{
		return _single2;
	}

	public void SetAmountSingle(float value)
	{
		_single2 = value;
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
