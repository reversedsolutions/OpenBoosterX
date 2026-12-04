using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class TextModel3 : NodeTypeModel
{
	private XText Text => (XText)GetValue();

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

	public TextModel3(XText xText)
		: base(xText)
	{
	}
}
