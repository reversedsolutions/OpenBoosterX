using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum CandidateMode
{
	Candidate,
	Official
}
