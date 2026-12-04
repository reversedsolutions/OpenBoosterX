using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IPcBenchmark5
{
	Task<AllowedDto> CreateAllowedDtoAsync(string value, CancellationToken cancellationToken);
}
