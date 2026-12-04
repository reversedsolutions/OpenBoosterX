using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class AdditionalLicenseTermsDto
{
	[JsonProperty("AdditionalLicenseTerms")]
	public string AdditionalLicenseTerms { get; set; }

	[JsonProperty("Copyright")]
	public string Copyright { get; set; }

	[JsonProperty("CopyrightUri")]
	public string CopyrightUri { get; set; }

	[JsonProperty("PrivacyPolicy")]
	public string PrivacyPolicy { get; set; }

	[JsonProperty("PrivacyPolicyUri")]
	public string PrivacyPolicyUri { get; set; }

	[JsonProperty("Tou")]
	public string Tou { get; set; }

	[JsonProperty("TouUri")]
	public string TouUri { get; set; }
}
