namespace BoosterX.Core;

internal sealed class BeforeModel2
{
	private string _text;

	private double? _nullable;

	private double? _nullable2;

	private BeforeKind _beforeKind;

	private BeforeKind2 _beforeKind2;

	public double? Before { get; set; }

	public double? After { get; set; }

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetDouble(double? value)
	{
		_nullable = value;
	}

	public double? GetNullable2()
	{
		return _nullable2;
	}

	public void SetDouble2(double? value)
	{
		_nullable2 = value;
	}

	public BeforeKind GetBeforeKind()
	{
		return _beforeKind;
	}

	public void SetBeforeKind(BeforeKind beforeKind)
	{
		_beforeKind = beforeKind;
	}

	public BeforeKind2 GetBeforeKind2()
	{
		return _beforeKind2;
	}

	public void SetBeforeKind2(BeforeKind2 beforeKind2)
	{
		_beforeKind2 = beforeKind2;
	}
}
