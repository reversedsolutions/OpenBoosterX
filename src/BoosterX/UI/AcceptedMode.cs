using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum AcceptedMode
{
	Accepted,
	Rejected,
	PendingVerification,
	Duplicate,
	RateLimited,
	Failed
}
