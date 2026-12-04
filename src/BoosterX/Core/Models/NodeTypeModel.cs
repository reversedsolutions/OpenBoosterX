using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;

namespace BoosterX.Core;

internal class NodeTypeModel : NodeTypeModel2
{
	private readonly XObject _nodeType;

	public virtual XmlNodeType NodeType => _nodeType?.NodeType ?? XmlNodeType.None;

	public virtual List<NodeTypeModel2> Items => XmlService7._list;

	public virtual List<NodeTypeModel2> Items2 => XmlService7._list;

	public virtual string Value
	{
		get
		{
			return null;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public virtual string Name2 => null;

	public virtual NodeTypeModel2 NodeTypeModel22 => null;

	public virtual string Name3 => null;

	public NodeTypeModel(XObject xObject)
	{
		_nodeType = xObject;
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

	public virtual NodeTypeModel2 ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{
		throw new InvalidOperationException();
	}

	NodeTypeModel2 NodeTypeModel2.ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{

		return this.ResolveNodeTypeModel2(nodeTypeModel2);
	}
}
