using System;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2;

internal sealed class ATRDto
{
	[JsonProperty("N")]
	public string Name { get; set; }

	[JsonProperty("D")]
	public DateTime Date { get; set; }

	[JsonProperty("AT")]
	public bool AT { get; set; }

	[JsonProperty("C")]
	public string ChoosenServer { get; set; } = "Frankfurt";


	[JsonProperty("T")]
	public string Name2 { get; set; } = "CS2";


	[JsonProperty("ATR")]
	public string ATickRate { get; set; } = "64";


	[JsonProperty("APS")]
	public string APacketSize { get; set; } = "200";


	[JsonProperty("IRP")]
	public bool IsRandomPacket { get; set; }

	[JsonProperty("MaxPS")]
	public string AMaxPacketSize { get; set; } = "200";


	[JsonProperty("MinPS")]
	public string AMinPacketSize { get; set; } = "200";


	[JsonProperty("ATT")]
	public string ATestTime { get; set; } = "10";


	[JsonProperty("ACZ")]
	public string AChunkSize { get; set; } = "1301";


	[JsonProperty("ISD")]
	public string ISD { get; set; } = "0 Mbps";


	[JsonProperty("ISU")]
	public string ISU { get; set; } = "0 Mbps";


	[JsonProperty("R")]
	public ULPDto ULPDto { get; set; } = new ULPDto();

}
