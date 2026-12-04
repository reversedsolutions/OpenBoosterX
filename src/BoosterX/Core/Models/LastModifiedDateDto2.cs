using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class LastModifiedDateDto2
{
	[JsonProperty("LastModifiedDate")]
	public string LastModifiedDate { get; set; }

	[JsonProperty("LocalizedProperties")]
	public List<DeveloperNameDto> LocalizedProperties { get; set; }

	[JsonProperty("MarketProperties")]
	public List<OriginalReleaseDateDto2> MarketProperties { get; set; }

	[JsonProperty("ProductASchema")]
	public string ProductASchema { get; set; }

	[JsonProperty("ProductBSchema")]
	public string ProductBSchema { get; set; }

	[JsonProperty("Properties")]
	public AttributesDto Properties { get; set; }

	[JsonProperty("AlternateIds")]
	public List<IdTypeDto> AlternateIds { get; set; }

	[JsonProperty("DomainDataVersion")]
	public object DomainDataVersion { get; set; }

	[JsonProperty("IngestionSource")]
	public string IngestionSource { get; set; }

	[JsonProperty("IsMicrosoftProduct")]
	public bool IsMicrosoftProduct { get; set; }

	[JsonProperty("PreferredSkuId")]
	public string PreferredSkuId { get; set; }

	[JsonProperty("ProductType")]
	public string ProductType { get; set; }

	[JsonProperty("ValidationData")]
	public PassedValidationDto ValidationData { get; set; }

	[JsonProperty("SandboxId")]
	public string SandboxId { get; set; }

	[JsonProperty("IsSandboxedProduct")]
	public bool IsSandboxedProduct { get; set; }

	[JsonProperty("MerchandizingTags")]
	public List<object> MerchandizingTags { get; set; }

	[JsonProperty("PartD")]
	public string PartD { get; set; }

	[JsonProperty("ProductFamily")]
	public string ProductFamily { get; set; }

	[JsonProperty("SchemaVersion")]
	public string SchemaVersion { get; set; }

	[JsonProperty("ProductKind")]
	public string ProductKind { get; set; }

	[JsonProperty("DisplaySkuAvailabilities")]
	public List<SkuDto> DisplaySkuAvailabilities { get; set; }

	[JsonProperty("Height")]
	public long Height { get; set; }

	[JsonProperty("ImageType")]
	public string ImageType { get; set; }

	[JsonProperty("Width")]
	public long Width { get; set; }

	[JsonProperty("PlatformProperties")]
	public List<object> PlatformProperties { get; set; }

	[JsonProperty("Icon")]
	public string Icon { get; set; }

	[JsonProperty("ProductId")]
	public string ProductId { get; set; }

	[JsonProperty("Type")]
	public string Type { get; set; }

	[JsonProperty("Title")]
	public string Title { get; set; }

	[JsonProperty("BackgroundColor", NullValueHandling = (NullValueHandling)1)]
	public string BackgroundColor { get; set; }
}
