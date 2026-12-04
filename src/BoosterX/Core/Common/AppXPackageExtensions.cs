using System.Collections.Generic;
using System.Collections.ObjectModel;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public static class AppXPackageExtensions
{
	public static VersionModel19 ResolveVersionModel19(this AppXPackage appXPackage)
	{
		VersionModel19 versionModel = new VersionModel19();
		versionModel.SetText(appXPackage.ProductId);
		versionModel.Name = appXPackage.Name;
		versionModel.Version = appXPackage.Version;
		versionModel.SetTextString(appXPackage.Architecture);
		versionModel.IconUrl = appXPackage.IconUrl;
		versionModel.AverageRating = appXPackage.AverageRating.ToString("F1");
		versionModel.SetFlag(appXPackage.IsInstalled);
		versionModel.SetFlagBoolean(appXPackage.IsPaid);
		versionModel.Information = (appXPackage.IsInstalled ? "Installed" : ((appXPackage.Size > 0.0) ? $"{appXPackage.Size / 1024.0 / 1024.0:F2} MB" : string.Empty));
		return versionModel;
	}

	public static ObservableCollection<VersionModel19> ResolveVersionModel19AppXPackage(this IEnumerable<AppXPackage> items)
	{
		ObservableCollection<VersionModel19> observableCollection = new ObservableCollection<VersionModel19>();
		foreach (AppXPackage item in items)
		{
			observableCollection.Add(item.ResolveVersionModel19());
		}
		return observableCollection;
	}
}
