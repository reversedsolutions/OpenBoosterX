using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonConverter(typeof(CoreController18JsonConverter))]
internal enum HighBackgroundCpuMode
{
	HighBackgroundCpu,
	FocusLost,
	DisplayChanged,
	DebuggerAttached,
	RemoteSession,
	OnBattery,
	BatterySaver,
	CollectionIssue
}
