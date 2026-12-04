using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

public interface IBios2
{
	Task<string> FormatTextAsync(string value, CancellationToken cancellationToken);

	Task<IReadOnlyList<BackupPathModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken);
}
