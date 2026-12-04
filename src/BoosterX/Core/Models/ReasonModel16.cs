namespace BoosterX.Core;

internal sealed class ReasonModel16
{
	private bool _flag;

	public string Reason { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
