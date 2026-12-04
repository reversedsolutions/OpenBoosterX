using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class XmlService6 : XmlService9, NodeTypeModel2, IXml
{
	public IValueModel IValueModel
	{
		get
		{
			if (GetXDocument().Root == null)
			{
				return null;
			}
			return new ValueModel8(GetXDocument().Root);
		}
	}

	public override List<NodeTypeModel2> Items
	{
		get
		{
			List<NodeTypeModel2> items = base.Items;
			if (GetXDocument().Declaration != null && (items.Count == 0 || items[0].NodeType != XmlNodeType.XmlDeclaration))
			{
				items.Insert(0, new NodeTypeModel3(GetXDocument().Declaration));
			}
			return items;
		}
	}

	public XmlService6(XDocument xDocument)
		: base(xDocument)
	{
	}

	private XDocument GetXDocument()
	{
		return (XDocument)GetValue();
	}

	[SpecialName]
	protected internal override bool Validate2()
	{
		if (base.Validate2())
		{
			return true;
		}
		return GetXDocument().Declaration != null;
	}

	public NodeTypeModel2 CreateNodeTypeModel2(string value)
	{
		return new NodeTypeModel(new XComment(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel2(string value)
	{

		return this.CreateNodeTypeModel2(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel22(string value)
	{
		return new NodeTypeModel(new XText(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel22(string value)
	{

		return this.CreateNodeTypeModel22(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel23(string value)
	{
		return new NodeTypeModel(new XCData(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel23(string value)
	{

		return this.CreateNodeTypeModel23(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel24(string value)
	{
		return new NodeTypeModel(new XText(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel24(string value)
	{

		return this.CreateNodeTypeModel24(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel25(string value)
	{
		return new NodeTypeModel(new XText(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel25(string value)
	{

		return this.CreateNodeTypeModel25(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel26(string value, string text, string text2)
	{
		return new NodeTypeModel3(new XDeclaration(value, text, text2));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel26(string value, string text, string text2)
	{

		return this.CreateNodeTypeModel26(value, text, text2);
	}

	public NodeTypeModel2 CreateNodeTypeModel27(string value, string text, string text2, string text3)
	{
		return new NameModel(new XDocumentType(value, text, text2, text3));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel27(string value, string text, string text2, string text3)
	{

		return this.CreateNodeTypeModel27(value, text, text2, text3);
	}

	public NodeTypeModel2 CreateNodeTypeModel28(string value, string text)
	{
		return new ValueModel9(new XProcessingInstruction(value, text));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel28(string value, string text)
	{

		return this.CreateNodeTypeModel28(value, text);
	}

	public IValueModel CreateIValueModel(string value)
	{
		return new ValueModel8(new XElement(value));
	}

	IValueModel IXml.CreateIValueModel(string value)
	{

		return this.CreateIValueModel(value);
	}

	public IValueModel CreateIValueModel2(string value, string text)
	{
		return new ValueModel8(new XElement(XName.Get(ArgumentOutOfRangeExceptionHelper.FormatText2(value), text)));
	}

	IValueModel IXml.CreateIValueModel2(string value, string text)
	{

		return this.CreateIValueModel2(value, text);
	}

	public NodeTypeModel2 CreateNodeTypeModel29(string value, string text)
	{
		return new ValueModel7(new XAttribute(value, text));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel29(string value, string text)
	{

		return this.CreateNodeTypeModel29(value, text);
	}

	public NodeTypeModel2 CreateNodeTypeModel210(string value, string text, string text2)
	{
		return new ValueModel7(new XAttribute(XName.Get(ArgumentOutOfRangeExceptionHelper.FormatText2(value), text), text2));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel210(string value, string text, string text2)
	{

		return this.CreateNodeTypeModel210(value, text, text2);
	}

	public override NodeTypeModel2 ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{
		if (nodeTypeModel2 is NodeTypeModel3 nodeTypeModel3)
		{
			GetXDocument().Declaration = nodeTypeModel3.XDeclaration;
			return nodeTypeModel3;
		}
		return base.ResolveNodeTypeModel2(nodeTypeModel2);
	}
}
