using System;
using System.Xml.Serialization;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
[JsonObject]
internal sealed class SNIDto
{
	[XmlElement("SettingNameInfo")]
	[JsonProperty("SNI")]
	internal string SNI { get; set; } = string.Empty;


	[XmlElement("SettingID")]
	[JsonProperty("SID")]
	internal uint SID { get; set; }

	[XmlElement("SettingValue")]
	[JsonProperty("SV")]
	internal string SV { get; set; } = "0";


	[XmlElement("ValueType")]
	[JsonProperty("T")]
	internal NvidiaDrsResult NvidiaDrsResult { get; set; }
}
