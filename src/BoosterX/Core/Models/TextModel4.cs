using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class TextModel4 : NodeTypeModel
{
	private XComment Text => (XComment)GetValue();

	public override string Value
	{
		get
		{
			return Text.Value;
		}
		set
		{
			Text.Value = value ?? string.Empty;
		}
	}

	public override NodeTypeModel2 NodeTypeModel22
	{
		get
		{
			if (Text.Parent == null)
			{
				return null;
			}
			return XmlService9.ResolveNodeTypeModel2XObject(Text.Parent);
		}
	}

	public TextModel4(XComment xComment)
		: base(xComment)
	{
	}
}
