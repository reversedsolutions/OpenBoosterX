using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IPcBenchmark2
{
	Task<HttpResponseMessage> ResolveHttpResponseMessageAsync(HttpMethod httpMethod, string text, string text2, BoosterXOptionKind9Manager boosterXOptionKind9Manager, CancellationToken cancellationToken);
}
