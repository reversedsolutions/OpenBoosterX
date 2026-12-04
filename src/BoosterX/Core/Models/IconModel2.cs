using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class IconModel2
{
	private bool _flag;

	private bool _flag2;

	public string Name { get; set; }

	public MaterialIconKind Icon { get; set; }

	public GlobalMode? Scope { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}
}
