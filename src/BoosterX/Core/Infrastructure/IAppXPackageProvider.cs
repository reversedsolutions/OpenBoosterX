using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public interface IAppXPackageProvider
{
	AppXPackage ResolveAppXPackage(string value);

	void ApplyAppXPackage(AppXPackage appXPackage);

	void ResetState();

	bool ContainsItem(string value);
}
