using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonObject]
internal sealed class ExeNameDto
{
	[JsonProperty("ExeName", Order = 0)]
	public string ExeName { get; set; } = string.Empty;


	[JsonProperty("ProcessPath", Order = 1)]
	public string ProcessPath { get; set; } = string.Empty;


	[JsonProperty("CloseProcess", Order = 2)]
	public bool CloseProcess { get; set; }

	[JsonProperty("ChangePriority", Order = 3)]
	public bool ChangePriority { get; set; }

	[JsonProperty("CpuPriority", Order = 4)]
	public string CpuPriority { get; set; } = string.Empty;


	[JsonProperty("IoPriority", Order = 5)]
	public string IoPriority { get; set; } = string.Empty;


	[JsonProperty("PagePriority", Order = 6)]
	public string PagePriority { get; set; } = string.Empty;


	[JsonProperty("ChangeAffinity", Order = 7)]
	public bool ChangeAffinity { get; set; }

	[JsonProperty("AffinityPreset", Order = 8)]
	public string AffinityPreset { get; set; } = string.Empty;


	[JsonProperty("StartProcess", Order = 9)]
	public bool StartProcess { get; set; }

	[JsonProperty("UseManualInput", Order = 10)]
	public bool UseManualInput { get; set; }

	[JsonProperty("ActionKind", Order = 11)]
	public string ActionKind { get; set; } = string.Empty;


	[JsonProperty("TimeoutSeconds", Order = 12)]
	public int TimeoutSeconds { get; set; }

	[JsonProperty("EfficiencyMode", Order = 13)]
	public bool EfficiencyMode { get; set; }

	[JsonProperty("AffinityMask", Order = 14)]
	public string AffinityMask { get; set; } = string.Empty;


	[JsonProperty("StartMinimized", Order = 15)]
	public bool StartMinimized { get; set; }

	[JsonProperty("StartArguments", Order = 16)]
	public string StartArguments { get; set; } = string.Empty;

}
