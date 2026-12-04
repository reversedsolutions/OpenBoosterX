using System.Runtime.CompilerServices;
using System.Xml;

namespace BoosterX.Core;

internal sealed class XmlService8 : NodeTypeModel4, NodeTypeModel2, IValueModel
{
	private readonly XmlElement _xmlElement;

	public XmlService8(XmlElement xmlElement)
		: base(xmlElement)
	{
		_xmlElement = xmlElement;
	}

	public void AddEntry(NodeTypeModel2 nodeTypeModel2)
	{
		NodeTypeModel4 nodeTypeModel3 = (NodeTypeModel4)nodeTypeModel2;
		_xmlElement.SetAttributeNode((XmlAttribute)nodeTypeModel3.GetValue());
	}

	void IValueModel.AddEntry(NodeTypeModel2 nodeTypeModel2)
	{

		this.AddEntry(nodeTypeModel2);
	}

	public string FormatText(string value)
	{
		return _xmlElement.GetPrefixOfNamespace(value);
	}

	string IValueModel.FormatText(string value)
	{

		return this.FormatText(value);
	}

	[SpecialName]
	public bool Validate()
	{
		return _xmlElement.IsEmpty;
	}

	bool IValueModel.Validate()
	{

		return this.Validate();
	}
}
