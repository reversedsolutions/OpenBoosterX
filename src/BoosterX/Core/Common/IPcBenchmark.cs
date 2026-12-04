using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IPcBenchmark
{
	Task<ProtocolVersionDto2> ResolveProtocolVersionDto2Async(string value, CancellationToken cancellationToken);
}
