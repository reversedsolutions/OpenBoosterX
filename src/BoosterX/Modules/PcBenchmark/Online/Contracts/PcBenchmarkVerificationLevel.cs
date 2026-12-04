using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.PcBenchmark.Online.Contracts;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum PcBenchmarkVerificationLevel
{
	UnverifiedLocal,
	BundleValidated,
	ServerRecomputed,
	ServerChallengeRawAudit
}
