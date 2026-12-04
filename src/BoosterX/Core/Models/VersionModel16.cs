using System.Runtime.CompilerServices;
using System.Xml;

namespace BoosterX.Core;

internal sealed class VersionModel16 : NodeTypeModel4, NodeTypeModel2, VersionModel21
{
	private readonly XmlDeclaration _version;

	public string Version => _version.Version;

	public VersionModel16(XmlDeclaration xmlDeclaration)
		: base(xmlDeclaration)
	{
		_version = xmlDeclaration;
	}

	[SpecialName]
	public string GetText4()
	{
		return _version.Encoding;
	}

	string VersionModel21.GetText4()
	{

		return this.GetText4();
	}

	[SpecialName]
	public void RunAction(string value)
	{
		_version.Encoding = value;
	}

	void VersionModel21.RunAction(string value)
	{

		this.RunAction(value);
	}

	[SpecialName]
	public string GetText5()
	{
		return _version.Standalone;
	}

	string VersionModel21.GetText5()
	{

		return this.GetText5();
	}

	[SpecialName]
	public void RunAction2(string value)
	{
		_version.Standalone = value;
	}

	void VersionModel21.RunAction2(string value)
	{

		this.RunAction2(value);
	}
}
