using WinABFeature.NativeEnums;

namespace WinABFeature;

public sealed class FeatureSetOptions
{
	public FeatureStoreScope StoreScope { get; set; }

	public RTL_FEATURE_CONFIGURATION_PRIORITY Priority { get; set; } = RTL_FEATURE_CONFIGURATION_PRIORITY.User;


	public RTL_FEATURE_ENABLED_STATE_OPTIONS EnabledStateOptions { get; set; }

	public uint Variant { get; set; }

	public RTL_FEATURE_VARIANT_PAYLOAD_KIND VariantPayloadKind { get; set; }

	public uint VariantPayload { get; set; }
}
