using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class NodeTypeModel3 : NodeTypeModel, NodeTypeModel2, VersionModel21
{
	internal XDeclaration XDeclaration { get; }

	public override XmlNodeType NodeType => XmlNodeType.XmlDeclaration;

	public string Version => XDeclaration.Version;

	public NodeTypeModel3(XDeclaration xDeclaration)
		: base(null)
	{
		XDeclaration = xDeclaration;
	}

	[SpecialName]
	public string GetText4()
	{
		return XDeclaration.Encoding;
	}

	string VersionModel21.GetText4()
	{

		return this.GetText4();
	}

	[SpecialName]
	public void RunAction(string value)
	{
		XDeclaration.Encoding = value;
	}

	void VersionModel21.RunAction(string value)
	{

		this.RunAction(value);
	}

	[SpecialName]
	public string GetText5()
	{
		return XDeclaration.Standalone;
	}

	string VersionModel21.GetText5()
	{

		return this.GetText5();
	}

	[SpecialName]
	public void RunAction2(string value)
	{
		XDeclaration.Standalone = value;
	}

	void VersionModel21.RunAction2(string value)
	{

		this.RunAction2(value);
	}
}
