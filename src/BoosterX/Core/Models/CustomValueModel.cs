using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CustomValueModel : ValueModel6
{
	public static readonly CustomValueModel CustomValueModel2 = new CustomValueModel(enabled: false);

	public static readonly CustomValueModel CustomValueModel3 = new CustomValueModel(enabled: true);

	private CustomValueModel(bool enabled)
		: base(enabled, NumberMode.Boolean)
	{
	}
}
