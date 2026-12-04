using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public interface IStoreXWARN
{
	Task<PackagesModel2> ResolvePackagesModel2Async(string value, CoreController28 coreController28, CancellationToken cancellationToken);

	Task<PackagesModel2> ResolvePackagesModel2Async2(string value, int count, CancellationToken cancellationToken);

	Task<AppXPackage> ResolveAppXPackageAsync(string value, CancellationToken cancellationToken);

	Task<AppXPackage> ResolveAppXPackageAsync2(string value, CancellationToken cancellationToken);

	Task<AppXPackage> ResolveAppXPackageAsync3(string value, CancellationToken cancellationToken);

	Task<IReadOnlyList<AppXPackage>> ResolveReadOnlyListAsync(string value, CancellationToken cancellationToken);
}
