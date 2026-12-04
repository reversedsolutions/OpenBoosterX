using Material.Icons;

namespace BoosterX.Core;

internal sealed class TitleModel13
{
	private readonly DisplayNameOption _displayNameOption;

	public string Title { get; }

	public string Description { get; }

	public MaterialIconKind Icon { get; }

	public TitleModel13(DisplayNameOption displayNameOption, string text, string text2, MaterialIconKind materialIconKind)
	{
		_displayNameOption = displayNameOption;
		Title = text;
		Description = text2;
		Icon = materialIconKind;
	}

	public DisplayNameOption GetDisplayNameOption()
	{
		return _displayNameOption;
	}

	public override string ToString()
	{
		return Title;
	}
}
