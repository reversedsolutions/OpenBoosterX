namespace BoosterX.Core;

internal sealed class CoreModel4
{
	private int? _nullable;

	public int Core { get; set; }

	public int Thread { get; set; }

	public bool IsECore { get; set; }

	public string TopologyLabel { get; set; }

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}
}
