using WinABFeature.NativeEnums;

namespace WinABFeature;

public sealed class FeatureResetOptions
{
	public FeatureStoreScope StoreScope { get; set; }

	public RTL_FEATURE_CONFIGURATION_PRIORITY? Priority { get; set; }
}
