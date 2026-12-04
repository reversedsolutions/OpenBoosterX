namespace BoosterX.Core;

public sealed class CityModel
{
	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private int _number;

	private string _text3;

	private double? _nullable;

	private double? _nullable2;

	public string City { get; set; } = string.Empty;


	public bool IsActive { get; set; }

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

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(double? value)
	{
		_nullable = value;
	}

	public double? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableDouble(double? value)
	{
		_nullable2 = value;
	}
}
