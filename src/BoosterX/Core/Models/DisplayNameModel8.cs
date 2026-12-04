using System.Xml.Serialization;

namespace BoosterX.Core;

[XmlRoot(ElementName = "Properties", Namespace = "http://schemas.microsoft.com/appx/manifest/foundation/windows10")]
internal sealed class DisplayNameModel8
{
	[XmlElement(ElementName = "DisplayName", Namespace = "http://schemas.microsoft.com/appx/manifest/foundation/windows10")]
	public string DisplayName { get; set; }
}
