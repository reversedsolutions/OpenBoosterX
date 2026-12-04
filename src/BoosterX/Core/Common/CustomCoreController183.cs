using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomCoreController183 : CoreController18
{
	public CustomCoreController183(bool enabled, bool flag)
	{
		SetFlag(enabled);
		SetFlag2(flag);
	}

	public CustomCoreController183(bool enabled, bool flag, bool flag2)
		: this(enabled, flag)
	{
		SetFlagBoolean(flag2);
	}

	public CustomCoreController183()
	{
	}

	protected override string FormatText(string value)
	{
		return StringUtils.FormatText6(value);
	}
}
