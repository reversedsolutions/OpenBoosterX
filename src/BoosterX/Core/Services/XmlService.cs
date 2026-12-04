using System.Xml;

namespace BoosterX.Core;

internal sealed class XmlService : NodeTypeModel4, NodeTypeModel2, IXml
{
	private readonly XmlDocument _iValueModel;

	public IValueModel IValueModel
	{
		get
		{
			if (_iValueModel.DocumentElement == null)
			{
				return null;
			}
			return new XmlService8(_iValueModel.DocumentElement);
		}
	}

	public XmlService(XmlDocument xmlDocument)
		: base(xmlDocument)
	{
		_iValueModel = xmlDocument;
	}

	public NodeTypeModel2 CreateNodeTypeModel2(string value)
	{
		return new NodeTypeModel4(_iValueModel.CreateComment(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel2(string value)
	{

		return this.CreateNodeTypeModel2(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel22(string value)
	{
		return new NodeTypeModel4(_iValueModel.CreateTextNode(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel22(string value)
	{

		return this.CreateNodeTypeModel22(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel23(string value)
	{
		return new NodeTypeModel4(_iValueModel.CreateCDataSection(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel23(string value)
	{

		return this.CreateNodeTypeModel23(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel24(string value)
	{
		return new NodeTypeModel4(_iValueModel.CreateWhitespace(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel24(string value)
	{

		return this.CreateNodeTypeModel24(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel25(string value)
	{
		return new NodeTypeModel4(_iValueModel.CreateSignificantWhitespace(value));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel25(string value)
	{

		return this.CreateNodeTypeModel25(value);
	}

	public NodeTypeModel2 CreateNodeTypeModel26(string value, string text, string text2)
	{
		return new VersionModel16(_iValueModel.CreateXmlDeclaration(value, text, text2));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel26(string value, string text, string text2)
	{

		return this.CreateNodeTypeModel26(value, text, text2);
	}

	public NodeTypeModel2 CreateNodeTypeModel27(string value, string text, string text2, string text3)
	{
		return new NameModel2(_iValueModel.CreateDocumentType(value, text, text2, null));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel27(string value, string text, string text2, string text3)
	{

		return this.CreateNodeTypeModel27(value, text, text2, text3);
	}

	public NodeTypeModel2 CreateNodeTypeModel28(string value, string text)
	{
		return new NodeTypeModel4(_iValueModel.CreateProcessingInstruction(value, text));
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel28(string value, string text)
	{

		return this.CreateNodeTypeModel28(value, text);
	}

	public IValueModel CreateIValueModel(string value)
	{
		return new XmlService8(_iValueModel.CreateElement(value));
	}

	IValueModel IXml.CreateIValueModel(string value)
	{

		return this.CreateIValueModel(value);
	}

	public IValueModel CreateIValueModel2(string value, string text)
	{
		return new XmlService8(_iValueModel.CreateElement(value, text));
	}

	IValueModel IXml.CreateIValueModel2(string value, string text)
	{

		return this.CreateIValueModel2(value, text);
	}

	public NodeTypeModel2 CreateNodeTypeModel29(string value, string text)
	{
		return new NodeTypeModel4(_iValueModel.CreateAttribute(value))
		{
			Value = text
		};
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel29(string value, string text)
	{

		return this.CreateNodeTypeModel29(value, text);
	}

	public NodeTypeModel2 CreateNodeTypeModel210(string value, string text, string text2)
	{
		return new NodeTypeModel4(_iValueModel.CreateAttribute(value, text))
		{
			Value = text2
		};
	}

	NodeTypeModel2 IXml.CreateNodeTypeModel210(string value, string text, string text2)
	{

		return this.CreateNodeTypeModel210(value, text, text2);
	}
}
