using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ClassificationVersionDto
{
	[JsonProperty("classification_version")]
	public string ClassificationVersion { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("invalid")]
	public bool Invalid { get; set; }

	[JsonProperty("diagnostic_run")]
	public bool DiagnosticRun { get; set; }

	[JsonProperty("debugger")]
	public bool Debugger { get; set; }

	[JsonProperty("remote_session")]
	public bool RemoteSession { get; set; }

	[JsonProperty("on_battery")]
	public bool OnBattery { get; set; }

	[JsonProperty("battery_saver")]
	public bool BatterySaver { get; set; }

	[JsonProperty("hypervisor")]
	public bool Hypervisor { get; set; }

	[JsonProperty("display_diagnostic_complete")]
	public bool DisplayDiagnosticComplete { get; set; }

	[JsonProperty("threshold_profile")]
	public BackgroundCpuWarningPercDto ThresholdProfile { get; set; }

	[JsonProperty("etw_critical_losses")]
	public long EtwCriticalLosses { get; set; }
}
