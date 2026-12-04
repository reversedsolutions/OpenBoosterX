using System.Collections.Generic;
using System.Xml;

namespace BoosterX.Core;

internal interface NodeTypeModel2
{
	XmlNodeType NodeType { get; }

	List<NodeTypeModel2> Items { get; }

	List<NodeTypeModel2> Items2 { get; }

	string Value { get; set; }

	string Name2 { get; }

	NodeTypeModel2 NodeTypeModel22 { get; }

	string Name3 { get; }

	NodeTypeModel2 ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2);

	object GetValue();
}
