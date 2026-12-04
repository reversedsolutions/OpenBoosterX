namespace BoosterX.Core;

internal sealed class DriverNameModel
{
	private string _text;

	private string _text2;

	private string _text3;

	public string Id { get; set; }

	public string Name { get; set; }

	public string Status { get; set; }

	public string DriverName { get; set; }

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
}
