using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IYyyyMMddHHmmss
{
	Task<IReadOnlyList<DeviceIdModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken);

	Task<RequiresRebootModel> ResolveRequiresRebootModelAsync(IEnumerable<DesiredModeModel> items, CancellationToken cancellationToken);

	Task<RequiresRebootModel3> ResolveRequiresRebootModel3Async(IEnumerable<DesiredModeModel> items, CancellationToken cancellationToken);

	Task<RequiresRebootModel3> ResolveRequiresRebootModel3Async2(CancellationToken cancellationToken);
}
