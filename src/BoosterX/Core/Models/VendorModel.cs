using System;

namespace BoosterX.Core;

internal sealed class VendorModel
{
	public string Vendor { get; set; } = string.Empty;


	public string Manufacturer { get; set; } = string.Empty;


	public string Product { get; set; } = string.Empty;


	public string Version { get; set; } = string.Empty;


	public string BiosVersion { get; set; } = string.Empty;


	public string BiosReleaseDate { get; set; } = string.Empty;


	internal static VendorModel GetInstance()
	{
		return new VendorModel();
	}

	internal bool Validate()
	{
		if (!string.IsNullOrWhiteSpace(Vendor) && !string.IsNullOrWhiteSpace(Manufacturer) && !string.IsNullOrWhiteSpace(Product))
		{
			return !string.IsNullOrWhiteSpace(BiosVersion);
		}
		return false;
	}

	internal bool Matches(VendorModel vendorModel)
	{
		if (vendorModel == null)
		{
			return false;
		}
		if (string.Equals(Vendor, vendorModel.Vendor, StringComparison.OrdinalIgnoreCase) && string.Equals(Manufacturer, vendorModel.Manufacturer, StringComparison.OrdinalIgnoreCase) && string.Equals(Product, vendorModel.Product, StringComparison.OrdinalIgnoreCase) && string.Equals(Version, vendorModel.Version, StringComparison.OrdinalIgnoreCase) && string.Equals(BiosVersion, vendorModel.BiosVersion, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(BiosReleaseDate, vendorModel.BiosReleaseDate, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal string GetBoard()
	{
		return string.Join("|", Vendor ?? string.Empty, Manufacturer ?? string.Empty, Product ?? string.Empty, Version ?? string.Empty, BiosVersion ?? string.Empty, BiosReleaseDate ?? string.Empty);
	}
}
