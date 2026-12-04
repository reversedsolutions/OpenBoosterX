using System;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

public class AppXPackage
{
	public string ProductId { get; set; }

	public string Name { get; set; }

	public string PackageIdentityName { get; set; }

	public string PackageFamilyName { get; set; }

	public string Version { get; set; }

	public string Architecture { get; set; }

	public string Publisher { get; set; }

	public string Description { get; set; }

	public string IconUrl { get; set; }

	public double Size { get; set; }

	public double Price { get; set; }

	public double AverageRating { get; set; }

	public bool IsInstalled { get; set; }

	public ApplicationMode Type { get; set; }

	public string DownloadUrl { get; set; }

	public string ExpectedDigest { get; set; }

	public string DigestAlgorithm { get; set; }

	public long ExpectedSize { get; set; }

	public string LocalPath { get; set; }

	public string FileExtension { get; set; } = ".appx";


	public bool HasCatalogDetails { get; set; }

	public DateTime CatalogCheckedUtc { get; set; }

	public bool HasPackageMetadata { get; set; }

	public PackageApplicability Applicability { get; set; } = new PackageApplicability();


	public string FullName => (PackageIdentityName ?? Name) + "_" + Version + "_" + Architecture;

	public bool IsPaid => Price > 0.0;

	public bool IsLibrary
	{
		get
		{
			if (Type != ApplicationMode.Library)
			{
				return Type == ApplicationMode.Framework;
			}
			return true;
		}
	}
}
