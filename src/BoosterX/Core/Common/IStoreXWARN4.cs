using System;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public interface IStoreXWARN4
{
	Task<MessageModel> ResolveMessageModelAsync(AppXPackage appXPackage, IProgress<double> progress, CancellationToken cancellationToken);

	void WriteRegistryValue();

	void WriteRegistryValue2();
}
