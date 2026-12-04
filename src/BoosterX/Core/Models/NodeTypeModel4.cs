using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;

namespace BoosterX.Core;

internal class NodeTypeModel4 : NodeTypeModel2
{
	private readonly XmlNode _nodeType;

	private List<NodeTypeModel2> _items;

	private List<NodeTypeModel2> _items2;

	public XmlNodeType NodeType => _nodeType.NodeType;

	public List<NodeTypeModel2> Items
	{
		get
		{
			if (_items == null)
			{
				if (!_nodeType.HasChildNodes)
				{
					_items = XmlService7._list;
				}
				else
				{
					_items = new List<NodeTypeModel2>(_nodeType.ChildNodes.Count);
					foreach (XmlNode childNode in _nodeType.ChildNodes)
					{
						_items.Add(ResolveNodeTypeModel2XmlNode(childNode));
					}
				}
			}
			return _items;
		}
	}

	public List<NodeTypeModel2> Items2
	{
		get
		{
			if (_items2 == null)
			{
				if (!Validate3())
				{
					_items2 = XmlService7._list;
				}
				else
				{
					_items2 = new List<NodeTypeModel2>(_nodeType.Attributes.Count);
					foreach (XmlAttribute attribute in _nodeType.Attributes)
					{
						_items2.Add(ResolveNodeTypeModel2XmlNode(attribute));
					}
				}
			}
			return _items2;
		}
	}

	public string Value
	{
		get
		{
			return _nodeType.Value;
		}
		set
		{
			_nodeType.Value = value;
		}
	}

	public virtual string Name2 => _nodeType.LocalName;

	public NodeTypeModel2 NodeTypeModel22
	{
		get
		{
			XmlNode xmlNode = ((_nodeType is XmlAttribute xmlAttribute) ? xmlAttribute.OwnerElement : _nodeType.ParentNode);
			if (xmlNode == null)
			{
				return null;
			}
			return ResolveNodeTypeModel2XmlNode(xmlNode);
		}
	}

	public string Name3 => _nodeType.NamespaceURI;

	public NodeTypeModel4(XmlNode xmlNode)
	{
		_nodeType = xmlNode;
	}

	[SpecialName]
	public object GetValue()
	{
		return _nodeType;
	}

	object NodeTypeModel2.GetValue()
	{

		return this.GetValue();
	}

	protected virtual bool Validate2()
	{
		return _nodeType.HasChildNodes;
	}

	internal static NodeTypeModel2 ResolveNodeTypeModel2XmlNode(XmlNode xmlNode)
	{
		return xmlNode.NodeType switch
		{
			XmlNodeType.XmlDeclaration => new VersionModel16((XmlDeclaration)xmlNode),
			XmlNodeType.DocumentType => new NameModel2((XmlDocumentType)xmlNode),
			XmlNodeType.Element => new XmlService8((XmlElement)xmlNode),
			_ => new NodeTypeModel4(xmlNode),
		};
	}

	private bool Validate3()
	{
		if (_nodeType is XmlElement xmlElement)
		{
			return xmlElement.HasAttributes;
		}
		XmlAttributeCollection attributes = _nodeType.Attributes;
		if (attributes == null)
		{
			return false;
		}
		return attributes.Count > 0;
	}

	public NodeTypeModel2 ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{
		NodeTypeModel4 nodeTypeModel3 = (NodeTypeModel4)nodeTypeModel2;
		_nodeType.AppendChild(nodeTypeModel3._nodeType);
		_items = null;
		_items2 = null;
		return nodeTypeModel2;
	}

	NodeTypeModel2 NodeTypeModel2.ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{

		return this.ResolveNodeTypeModel2(nodeTypeModel2);
	}
}
