using System.Collections.Generic;
using System.Xml.Linq;

namespace BoosterX.Core;

internal class XmlService9 : NodeTypeModel
{
	private List<NodeTypeModel2> _list;

	public override NodeTypeModel2 NodeTypeModel22
	{
		get
		{
			if (GetXContainer().Parent == null)
			{
				return null;
			}
			return ResolveNodeTypeModel2XObject(GetXContainer().Parent);
		}
	}

	public override List<NodeTypeModel2> Items
	{
		get
		{
			if (_list == null)
			{
				if (!Validate2())
				{
					_list = XmlService7._list;
				}
				else
				{
					_list = new List<NodeTypeModel2>();
					foreach (XNode item in GetXContainer().Nodes())
					{
						_list.Add(ResolveNodeTypeModel2XObject(item));
					}
				}
			}
			return _list;
		}
	}

	public XmlService9(XContainer xContainer)
		: base(xContainer)
	{
	}

	private XContainer GetXContainer()
	{
		return (XContainer)GetValue();
	}

	protected internal virtual bool Validate2()
	{
		return GetXContainer().LastNode != null;
	}

	internal static NodeTypeModel2 ResolveNodeTypeModel2XObject(XObject xObject)
	{
		if (xObject is XDocument xDocument)
		{
			return new XmlService6(xDocument);
		}
		if (xObject is XElement xElement)
		{
			return new ValueModel8(xElement);
		}
		if (xObject is XContainer xContainer)
		{
			return new XmlService9(xContainer);
		}
		if (xObject is XProcessingInstruction xProcessingInstruction)
		{
			return new ValueModel9(xProcessingInstruction);
		}
		if (xObject is XText xText)
		{
			return new TextModel3(xText);
		}
		if (xObject is XComment xComment)
		{
			return new TextModel4(xComment);
		}
		if (xObject is XAttribute xAttribute)
		{
			return new ValueModel7(xAttribute);
		}
		if (xObject is XDocumentType xDocumentType)
		{
			return new NameModel(xDocumentType);
		}
		return new NodeTypeModel(xObject);
	}

	public override NodeTypeModel2 ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{
		GetXContainer().Add(nodeTypeModel2.GetValue());
		_list = null;
		return nodeTypeModel2;
	}
}
