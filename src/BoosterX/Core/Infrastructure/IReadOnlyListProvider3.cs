using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

public interface IReadOnlyListProvider3
{
	Task<IReadOnlyList<ExecutableNameModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken);

	Task<ExecutableNameModel> ResolveExecutableNameModelAsync(string value, bool flag, CancellationToken cancellationToken);

	Task ApplyExecutableNameModelAsync(ExecutableNameModel executableNameModel, CancellationToken cancellationToken);

	Task UpdateAsync(string value, bool flag, CancellationToken cancellationToken);

	Task<ExecutableNameModel> ResolveExecutableNameModelAsync2(ExecutableNameModel executableNameModel, string text, bool flag2, CancellationToken cancellationToken);
}
