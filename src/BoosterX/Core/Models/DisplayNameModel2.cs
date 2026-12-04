namespace BoosterX.Core;

internal sealed class DisplayNameModel2
{
	private readonly DisplayNameKind _displayNameKind;

	public string DisplayName { get; }

	internal DisplayNameModel2(DisplayNameKind displayNameKind, string text)
	{
		_displayNameKind = displayNameKind;
		DisplayName = text;
	}

	internal DisplayNameKind GetDisplayNameKind()
	{
		return _displayNameKind;
	}
}
