using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ValueModel8 : XmlService9, NodeTypeModel2, IValueModel
{
	private List<NodeTypeModel2> _list;

	public override string Value
	{
		get
		{
			return GetXElement().Value;
		}
		set
		{
			GetXElement().Value = value ?? string.Empty;
		}
	}

	public override string Name2 => GetXElement().Name.LocalName;

	public override string Name3 => GetXElement().Name.NamespaceName;

	public override List<NodeTypeModel2> Items2
	{
		get
		{
			if (_list == null)
			{
				if (!GetXElement().HasAttributes && !ValidateString(Name3))
				{
					_list = XmlService7._list;
				}
				else
				{
					_list = new List<NodeTypeModel2>();
					foreach (XAttribute item in GetXElement().Attributes())
					{
						_list.Add(new ValueModel7(item));
					}
					string name = Name3;
					if (ValidateString(name))
					{
						_list.Insert(0, new ValueModel7(new XAttribute("xmlns", name)));
					}
				}
			}
			return _list;
		}
	}

	public ValueModel8(XElement xElement)
		: base(xElement)
	{
	}

	private XElement GetXElement()
	{
		return (XElement)GetValue();
	}

	public void AddEntry(NodeTypeModel2 nodeTypeModel2)
	{
		NodeTypeModel nodeTypeModel3 = (NodeTypeModel)nodeTypeModel2;
		GetXElement().Add(nodeTypeModel3.GetValue());
		_list = null;
	}

	void IValueModel.AddEntry(NodeTypeModel2 nodeTypeModel2)
	{

		this.AddEntry(nodeTypeModel2);
	}

	private bool ValidateString(string value)
	{
		if (!StringUtils.Validate(value) && value != NodeTypeModel22?.Name3 && StringUtils.Validate(FormatText(value)))
		{
			bool flag = false;
			if (GetXElement().HasAttributes)
			{
				foreach (XAttribute item in GetXElement().Attributes())
				{
					if (item.Name.LocalName == "xmlns" && StringUtils.Validate(item.Name.NamespaceName) && item.Value == value)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return true;
			}
		}
		return false;
	}

	public override NodeTypeModel2 ResolveNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{
		NodeTypeModel2 result = base.ResolveNodeTypeModel2(nodeTypeModel2);
		_list = null;
		return result;
	}

	public string FormatText(string value)
	{
		return GetXElement().GetPrefixOfNamespace(value);
	}

	string IValueModel.FormatText(string value)
	{

		return this.FormatText(value);
	}

	[SpecialName]
	public bool Validate()
	{
		return GetXElement().IsEmpty;
	}

	bool IValueModel.Validate()
	{

		return this.Validate();
	}
}
