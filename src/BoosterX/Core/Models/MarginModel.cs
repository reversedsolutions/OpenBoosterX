namespace BoosterX.Core;

internal sealed class MarginModel
{
	private Zen3Mode _zen3Mode;

	private MarginKind _marginKind;

	private int? _nullable;

	private int? _nullable2;

	private int? _nullable3;

	public int Margin { get; set; }

	public Zen3Mode GetZen3Mode()
	{
		return _zen3Mode;
	}

	public void SetZen3Mode(Zen3Mode zen3Mode)
	{
		_zen3Mode = zen3Mode;
	}

	public MarginKind GetMarginKind()
	{
		return _marginKind;
	}

	public void SetMarginKind(MarginKind marginKind)
	{
		_marginKind = marginKind;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt322(int? value)
	{
		_nullable2 = value;
	}

	public int? GetNullable3()
	{
		return _nullable3;
	}

	public void SetInt323(int? value)
	{
		_nullable3 = value;
	}
}
