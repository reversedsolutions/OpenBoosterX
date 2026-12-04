using System.Xml.Serialization;

namespace BoosterX.Core;

[XmlRoot(ElementName = "Package", Namespace = "http://schemas.microsoft.com/appx/manifest/foundation/windows10")]
internal sealed class NameModelEntry
{
	[XmlElement(ElementName = "Identity", Namespace = "http://schemas.microsoft.com/appx/manifest/foundation/windows10")]
	public NameModel14 NameModel14 { get; set; }

	[XmlElement(ElementName = "Properties", Namespace = "http://schemas.microsoft.com/appx/manifest/foundation/windows10")]
	public DisplayNameModel8 DisplayNameModel8 { get; set; }
}
