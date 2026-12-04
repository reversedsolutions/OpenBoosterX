using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal interface IPcBenchmark3 : IPcBenchmark4
{
	Task<ProtocolVersionDto4> ResolveProtocolVersionDto4Async(string value, CancellationToken cancellationToken);

	Task<FilteredDto> ResolveFilteredDtoAsync(ScopeModel2 scopeModel2, CancellationToken cancellationToken);

	Task<ProtocolVersionDto> ResolveProtocolVersionDtoAsync(CandidateMode candidateMode, CancellationToken cancellationToken, string text2);

	Task<CustomFilteredDto> ResolveCustomFilteredDtoAsync(int value, int count, CandidateMode candidateMode, CancellationToken cancellationToken);

	Task<StatusDto> ResolveStatusDtoAsync(string value, ReasonDto reasonDto, CancellationToken cancellationToken);

	Task<SubmissionIdDto2> ResolveSubmissionIdDto2Async(string value, ConsentDto consentDto, CancellationToken cancellationToken);

	Task UpdateAsync(string value, NameDto3 nameDto3, CancellationToken cancellationToken);
}
