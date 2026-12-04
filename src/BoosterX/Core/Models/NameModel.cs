using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class NameModel : NodeTypeModel, NodeTypeModel2, NameModel5
{
	private readonly XDocumentType _xDocumentType;

	public string Name => _xDocumentType.Name;

	public override string Name2 => "DOCTYPE";

	public NameModel(XDocumentType xDocumentType)
		: base(xDocumentType)
	{
		_xDocumentType = xDocumentType;
	}

	[SpecialName]
	public string GetText()
	{
		return _xDocumentType.SystemId;
	}

	string NameModel5.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public string GetText2()
	{
		return _xDocumentType.PublicId;
	}

	string NameModel5.GetText2()
	{

		return this.GetText2();
	}

	[SpecialName]
	public string GetText3()
	{
		return _xDocumentType.InternalSubset;
	}

	string NameModel5.GetText3()
	{

		return this.GetText3();
	}
}
