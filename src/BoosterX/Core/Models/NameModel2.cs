using System.Runtime.CompilerServices;
using System.Xml;

namespace BoosterX.Core;

internal sealed class NameModel2 : NodeTypeModel4, NodeTypeModel2, NameModel5
{
	private readonly XmlDocumentType _xmlDocumentType;

	public string Name => _xmlDocumentType.Name;

	public override string Name2 => "DOCTYPE";

	public NameModel2(XmlDocumentType xmlDocumentType)
		: base(xmlDocumentType)
	{
		_xmlDocumentType = xmlDocumentType;
	}

	[SpecialName]
	public string GetText()
	{
		return _xmlDocumentType.SystemId;
	}

	string NameModel5.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public string GetText2()
	{
		return _xmlDocumentType.PublicId;
	}

	string NameModel5.GetText2()
	{

		return this.GetText2();
	}

	[SpecialName]
	public string GetText3()
	{
		return _xmlDocumentType.InternalSubset;
	}

	string NameModel5.GetText3()
	{

		return this.GetText3();
	}
}
