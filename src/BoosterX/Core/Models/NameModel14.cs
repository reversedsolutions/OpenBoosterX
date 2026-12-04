using System.Xml.Serialization;

namespace BoosterX.Core;

[XmlRoot(ElementName = "Identity", Namespace = "http://schemas.microsoft.com/appx/manifest/foundation/windows10")]
internal sealed class NameModel14
{
	[XmlAttribute(AttributeName = "Name", Namespace = "")]
	public string Name { get; set; }
}
