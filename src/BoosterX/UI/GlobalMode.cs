using System.Runtime.Serialization;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum GlobalMode
{
	Global,
	SameCpu,
	SameGpu,
	SameCpuAndGpu,
	Similar,
	[EnumMember(Value = "GlobalCpu")]
	GlobalCpu,
	[EnumMember(Value = "GlobalGpu")]
	GlobalGpu
}
