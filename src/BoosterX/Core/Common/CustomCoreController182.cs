using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CustomCoreController182 : CoreController18
{
	public CustomCoreController182(bool enabled, bool flag)
	{
		SetFlag(enabled);
		SetFlag2(flag);
	}

	public CustomCoreController182(bool enabled, bool flag, bool flag2)
		: this(enabled, flag)
	{
		SetFlagBoolean(flag2);
	}

	public CustomCoreController182()
	{
	}

	protected override string FormatText(string value)
	{
		return StringUtils.FormatText7(value);
	}
}
