using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class ValueModel7 : NodeTypeModel
{
	private XAttribute XAttribute => (XAttribute)GetValue();

	public override string Value
	{
		get
		{
			return XAttribute.Value;
		}
		set
		{
			XAttribute.Value = value ?? string.Empty;
		}
	}

	public override string Name2 => XAttribute.Name.LocalName;

	public override string Name3 => XAttribute.Name.NamespaceName;

	public override NodeTypeModel2 NodeTypeModel22
	{
		get
		{
			if (XAttribute.Parent == null)
			{
				return null;
			}
			return XmlService9.ResolveNodeTypeModel2XObject(XAttribute.Parent);
		}
	}

	public ValueModel7(XAttribute xAttribute)
		: base(xAttribute)
	{
	}
}
