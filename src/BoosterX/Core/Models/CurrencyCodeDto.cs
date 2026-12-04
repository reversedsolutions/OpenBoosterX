using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class CurrencyCodeDto
{
	[JsonProperty("CurrencyCode")]
	public string CurrencyCode { get; set; }

	[JsonProperty("IsPIRequired")]
	public bool IsPIRequired { get; set; }

	[JsonProperty("ListPrice")]
	public long ListPrice { get; set; }

	[JsonProperty("MSRP")]
	public long MSRP { get; set; }

	[JsonProperty("TaxType")]
	public string TaxType { get; set; }

	[JsonProperty("WholesaleCurrencyCode")]
	public string WholesaleCurrencyCode { get; set; }
}
