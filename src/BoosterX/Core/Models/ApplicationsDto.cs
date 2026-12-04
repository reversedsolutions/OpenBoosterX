using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ApplicationsDto
{
	[JsonProperty("Applications")]
	public List<ApplicationIdDto2> Applications { get; set; }

	[JsonProperty("Architectures")]
	public List<string> Architectures { get; set; }

	[JsonProperty("Capabilities")]
	public List<string> Capabilities { get; set; }

	[JsonProperty("DeviceCapabilities")]
	public List<object> DeviceCapabilities { get; set; }

	[JsonProperty("ExperienceIds")]
	public List<object> ExperienceIds { get; set; }

	[JsonProperty("FrameworkDependencies")]
	public List<object> FrameworkDependencies { get; set; }

	[JsonProperty("HardwareDependencies")]
	public List<object> HardwareDependencies { get; set; }

	[JsonProperty("HardwareRequirements")]
	public List<object> HardwareRequirements { get; set; }

	[JsonProperty("Hash")]
	public string Hash { get; set; }

	[JsonProperty("HashAlgorithm")]
	public string HashAlgorithm { get; set; }

	[JsonProperty("IsStreamingApp")]
	public bool IsStreamingApp { get; set; }

	[JsonProperty("Languages")]
	public List<string> Languages { get; set; }

	[JsonProperty("MaxDownloadSizeInBytes")]
	public long MaxDownloadSizeInBytes { get; set; }

	[JsonProperty("MaxInstallSizeInBytes")]
	public string MaxInstallSizeInBytes { get; set; }

	[JsonProperty("PackageFormat")]
	public string PackageFormat { get; set; }

	[JsonProperty("PackageFamilyName")]
	public string PackageFamilyName { get; set; }

	[JsonProperty("MainPackageFamilyNameForDlc")]
	public object MainPackageFamilyNameForDlc { get; set; }

	[JsonProperty("PackageFullName")]
	public string PackageFullName { get; set; }

	[JsonProperty("PackageId")]
	public string PackageId { get; set; }

	[JsonProperty("ContentId")]
	public string ContentId { get; set; }

	[JsonProperty("KeyId")]
	public string KeyId { get; set; }

	[JsonProperty("PackageRank")]
	public long PackageRank { get; set; }

	[JsonProperty("PackageUri")]
	public string PackageUri { get; set; }

	[JsonProperty("PlatformDependencies")]
	public List<MaxTestedDto> PlatformDependencies { get; set; }

	[JsonProperty("PlatformDependencyXmlBlob")]
	public string PlatformDependencyXmlBlob { get; set; }

	[JsonProperty("ResourceId")]
	public string ResourceId { get; set; }

	[JsonProperty("Version")]
	public string Version { get; set; }

	[JsonProperty("PackageDownloadUris")]
	public List<UriDto> PackageDownloadUris { get; set; }

	[JsonProperty("DriverDependencies")]
	public List<object> DriverDependencies { get; set; }

	[JsonProperty("FulfillmentData")]
	public WuBundleIdDto FulfillmentData { get; set; }
}
