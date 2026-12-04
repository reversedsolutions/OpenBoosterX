using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace BoosterX.UI;

[Serializable]
[XmlRoot("ArrayOfProfile")]
internal sealed class SNIDtoManagerEntry
{
	[XmlElement("Profile")]
	internal List<SNIDtoManager> Items { get; set; } = new List<SNIDtoManager>();

}
