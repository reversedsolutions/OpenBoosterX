using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum NotSubmittedMode
{
	NotSubmitted,
	Preparing,
	Ready,
	Uploading,
	Submitted,
	Rejected,
	NeedsVerification,
	Failed
}
