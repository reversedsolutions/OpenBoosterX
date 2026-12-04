using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum ImpossibleScoreMode
{
	ImpossibleScore,
	WrongHardware,
	Duplicate,
	OffensiveIdentity,
	Other
}
