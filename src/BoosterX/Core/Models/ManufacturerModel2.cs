namespace BoosterX.Core;

public sealed class ManufacturerModel2
{
	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private bool _flag;

	private bool _flag2;

	public string Id { get; set; }

	public string Name { get; set; }

	public string Manufacturer { get; set; }

	public string DriverName { get; set; }

	public string Status { get; set; }

	public ManufacturerModel2()
	{
		Id = string.Empty;
		Name = string.Empty;
		SetText(string.Empty);
		SetTextString(string.Empty);
		Manufacturer = string.Empty;
		DriverName = string.Empty;
		Status = string.Empty;
		SetText2(string.Empty);
		SetText3(string.Empty);
	}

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

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}
}
