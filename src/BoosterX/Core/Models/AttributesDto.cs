using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class AttributesDto
{
	[JsonProperty("Attributes")]
	public List<object> Attributes { get; set; }

	[JsonProperty("CanInstallToSDCard")]
	public bool CanInstallToSDCard { get; set; }

	[JsonProperty("Category")]
	public string Category { get; set; }

	[JsonProperty("SubCategory")]
	public string SubCategory { get; set; }

	[JsonProperty("Categories")]
	public object Categories { get; set; }

	[JsonProperty("Extensions")]
	public object Extensions { get; set; }

	[JsonProperty("IsAccessible")]
	public bool IsAccessible { get; set; }

	[JsonProperty("IsLineOfBusinessApp")]
	public bool IsLineOfBusinessApp { get; set; }

	[JsonProperty("IsPublishedToLegacyWindowsPhoneStore")]
	public bool IsPublishedToLegacyWindowsPhoneStore { get; set; }

	[JsonProperty("IsPublishedToLegacyWindowsStore")]
	public bool IsPublishedToLegacyWindowsStore { get; set; }

	[JsonProperty("IsSettingsApp")]
	public bool IsSettingsApp { get; set; }

	[JsonProperty("PackageFamilyName")]
	public string PackageFamilyName { get; set; }

	[JsonProperty("PackageIdentityName")]
	public string PackageIdentityName { get; set; }

	[JsonProperty("PublisherCertificateName")]
	public string PublisherCertificateName { get; set; }

	[JsonProperty("PublisherId")]
	public string PublisherId { get; set; }

	[JsonProperty("XboxLiveTier")]
	public object XboxLiveTier { get; set; }

	[JsonProperty("XboxXPA")]
	public object XboxXPA { get; set; }

	[JsonProperty("OwnershipType")]
	public object OwnershipType { get; set; }

	[JsonProperty("PdpBackgroundColor")]
	public string PdpBackgroundColor { get; set; }

	[JsonProperty("HasAddOns")]
	public bool? HasAddOns { get; set; }

	[JsonProperty("RevisionId")]
	public string RevisionId { get; set; }

	[JsonProperty("ProductGroupId")]
	public string ProductGroupId { get; set; }

	[JsonProperty("ProductGroupName")]
	public string ProductGroupName { get; set; }
}
