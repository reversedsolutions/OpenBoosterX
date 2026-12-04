using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IReadOnlyListProvider2
{
	Task<IReadOnlyList<DeviceIdModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken);
}
