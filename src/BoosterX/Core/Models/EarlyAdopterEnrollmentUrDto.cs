using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class EarlyAdopterEnrollmentUrDto
{
	[JsonProperty("EarlyAdopterEnrollmentUrl")]
	public object EarlyAdopterEnrollmentUrl { get; set; }

	[JsonProperty("FulfillmentData")]
	public WuBundleIdDto FulfillmentData { get; set; }

	[JsonProperty("FulfillmentType")]
	public string FulfillmentType { get; set; }

	[JsonProperty("HasThirdPartyIAPs")]
	public bool HasThirdPartyIAPs { get; set; }

	[JsonProperty("LastUpdateDate")]
	public string LastUpdateDate { get; set; }

	[JsonProperty("HardwareProperties")]
	public MinimumHardwareDto HardwareProperties { get; set; }

	[JsonProperty("HardwareRequirements")]
	public List<object> HardwareRequirements { get; set; }

	[JsonProperty("HardwareWarningList")]
	public List<object> HardwareWarningList { get; set; }

	[JsonProperty("InstallationTerms")]
	public string InstallationTerms { get; set; }

	[JsonProperty("Packages")]
	public List<ApplicationsDto> Packages { get; set; }

	[JsonProperty("VersionString")]
	public string VersionString { get; set; }

	[JsonProperty("VisibleToB2BServiceIds")]
	public List<object> VisibleToB2BServiceIds { get; set; }

	[JsonProperty("XboxXPA")]
	public bool XboxXPA { get; set; }

	[JsonProperty("BundledSkus")]
	public List<object> BundledSkus { get; set; }

	[JsonProperty("IsRepurchasable")]
	public bool? IsRepurchasable { get; set; }

	[JsonProperty("SkuDisplayRank")]
	public long SkuDisplayRank { get; set; }

	[JsonProperty("DisplayPhysicalStoreInventory")]
	public object DisplayPhysicalStoreInventory { get; set; }

	[JsonProperty("AdditionalIdentifiers")]
	public List<object> AdditionalIdentifiers { get; set; }

	[JsonProperty("IsTrial")]
	public bool IsTrial { get; set; }

	[JsonProperty("IsPreOrder")]
	public bool IsPreOrder { get; set; }

	[JsonProperty("IsBundle")]
	public bool IsBundle { get; set; }
}
