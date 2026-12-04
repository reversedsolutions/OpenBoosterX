namespace BoosterX.Core;

public sealed class DisplayNameModel15
{
	private readonly DisplayNameModel5 _displayNameModel5;

	public string DisplayName => GetDisplayNameModel5().DisplayName;

	public DisplayNameModel15(DisplayNameModel5 displayNameModel5)
	{
		_displayNameModel5 = displayNameModel5;
	}

	public DisplayNameModel5 GetDisplayNameModel5()
	{
		return _displayNameModel5;
	}

	public override string ToString()
	{
		return DisplayName;
	}
}
