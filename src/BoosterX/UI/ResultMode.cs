using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum ResultMode
{
	Result,
	ProtocolManifest,
	RunManifest,
	RawSamples,
	EngineLog,
	Other
}
