namespace BoosterX.Core;

internal sealed class ReasonModel11
{
	private AvailableMode _availableMode;

	private LowMode _lowMode;

	public string Id { get; set; }

	public string Name { get; set; }

	public string Reason { get; set; }

	public AvailableMode GetAvailableMode()
	{
		return _availableMode;
	}

	public void SetAvailableMode(AvailableMode availableMode)
	{
		_availableMode = availableMode;
	}

	public LowMode GetLowMode()
	{
		return _lowMode;
	}

	public void SetLowMode(LowMode lowMode)
	{
		_lowMode = lowMode;
	}
}
