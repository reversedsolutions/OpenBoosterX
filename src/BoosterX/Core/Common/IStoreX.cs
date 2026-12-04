using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public interface IStoreX
{
	Task<ErrorMessageModel6> ResolveErrorMessageModel6Async(IReadOnlyList<AppXPackage> items, IProgress<StatusMessageModel> progress, CancellationToken cancellationToken, bool flag3);

	Task UpdateAsync();

	Task ApplyProgressAsync(IProgress<StatusMessageModel> progress);

	bool Validate();
}
