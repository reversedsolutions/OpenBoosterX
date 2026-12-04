namespace BoosterX.Core;

internal sealed class DisplayNameModel6
{
	private readonly bool _flag;

	public string DisplayName { get; }

	internal DisplayNameModel6(bool enabled, string text)
	{
		_flag = enabled;
		DisplayName = text;
	}

	internal bool GetFlag()
	{
		return _flag;
	}
}
