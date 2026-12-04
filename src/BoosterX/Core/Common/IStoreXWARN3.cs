using System;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public interface IStoreXWARN3
{
	Task<string> FormatTextAsync(AppXPackage appXPackage, IProgress<double> progress, CancellationToken cancellationToken);
}
