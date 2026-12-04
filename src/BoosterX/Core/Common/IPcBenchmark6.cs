using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IPcBenchmark6
{
	Task<IReadOnlyList<SubmissionIdDto>> ResolveReadOnlyListAsync(CancellationToken cancellationToken);

	Task UpdateAsync2(string value, CancellationToken cancellationToken);
}
