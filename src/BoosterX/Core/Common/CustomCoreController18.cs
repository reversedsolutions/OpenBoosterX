using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomCoreController18 : CoreController18
{
	public CustomCoreController18(bool enabled, bool flag)
	{
		SetFlag(enabled);
		SetFlag2(flag);
	}

	public CustomCoreController18(bool enabled, bool flag, bool flag2)
		: this(enabled, flag)
	{
		SetFlagBoolean(flag2);
	}

	public CustomCoreController18()
	{
	}

	protected override string FormatText(string value)
	{
		return StringUtils.FormatText5(value);
	}
}
