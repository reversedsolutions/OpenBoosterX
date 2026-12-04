namespace BoosterX.Core;

internal sealed class DisplayVersionModel
{
	private string _text;

	private string _text2;

	private string _text3;

	private bool? _nullable;

	private bool? _nullable2;

	public string DisplayVersion { get; set; }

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

	public bool? GetNullable()
	{
		return _nullable;
	}

	public void SetBoolean(bool? enabled)
	{
		_nullable = enabled;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetBoolean2(bool? enabled)
	{
		_nullable2 = enabled;
	}
}
