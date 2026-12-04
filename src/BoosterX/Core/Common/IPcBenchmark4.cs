using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IPcBenchmark4
{
	bool CanExecute();

	Task<ProtocolVersionDto3> ResolveProtocolVersionDto3Async(BuildIdDto buildIdDto, CancellationToken cancellationToken);
}
