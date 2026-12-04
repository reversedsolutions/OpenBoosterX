using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
[XmlRoot("Profile")]
[JsonObject]
internal sealed class SNIDtoManager
{
	[XmlElement("ProfileName")]
	[JsonProperty("P")]
	internal string Name { get; set; } = string.Empty;


	[XmlArray("Executeables")]
	[XmlArrayItem("string")]
	[JsonProperty("EX")]
	internal List<string> EX { get; set; } = new List<string>();


	[XmlArray("Settings")]
	[XmlArrayItem("ProfileSetting")]
	[JsonProperty("S")]
	internal List<SNIDto> Items { get; set; } = new List<SNIDto>();

}
