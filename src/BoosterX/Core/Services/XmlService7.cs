using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Linq;
using BoosterX.Internal.Json;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class XmlService7 : JsonConverter3
{
	internal static readonly List<NodeTypeModel2> _list = new List<NodeTypeModel2>();

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	public string Name { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public override void WriteJson(TopModel topModel, object target, JsonSerializer jsonSerializer)
	{
		if (target == null)
		{
			topModel.RunAction2();
			return;
		}
		NodeTypeModel2 nodeTypeModel = ResolveNodeTypeModel2(target);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		AddEntry(nodeTypeModel, xmlNamespaceManager);
		if (!GetFlag2())
		{
			topModel.RunAction10();
		}
		CleanupResources(topModel, nodeTypeModel, xmlNamespaceManager, !GetFlag2());
		if (!GetFlag2())
		{
			topModel.RunAction11();
		}
	}

	private NodeTypeModel2 ResolveNodeTypeModel2(object value)
	{
		if (value is XObject xObject)
		{
			return XmlService9.ResolveNodeTypeModel2XObject(xObject);
		}
		if (!(value is XmlNode xmlNode))
		{
			throw new ArgumentException("Value must be an XML object.", "value");
		}
		return NodeTypeModel4.ResolveNodeTypeModel2XmlNode(xmlNode);
	}

	private void AddEntry(NodeTypeModel2 nodeTypeModel2, XmlNamespaceManager xmlNamespaceManager)
	{
		List<NodeTypeModel2> list = null;
		NodeTypeModel2 nodeTypeModel3 = nodeTypeModel2;
		while ((nodeTypeModel3 = nodeTypeModel3.NodeTypeModel22) != null)
		{
			if (nodeTypeModel3.NodeType == XmlNodeType.Element)
			{
				if (list == null)
				{
					list = new List<NodeTypeModel2>();
				}
				list.Add(nodeTypeModel3);
			}
		}
		if (list == null)
		{
			return;
		}
		list.Reverse();
		foreach (NodeTypeModel2 item in list)
		{
			xmlNamespaceManager.PushScope();
			foreach (NodeTypeModel2 item2 in item.Items2)
			{
				if (item2.Name3 == "http://www.w3.org/2000/xmlns/" && item2.Name2 != "xmlns")
				{
					xmlNamespaceManager.AddNamespace(item2.Name2, item2.Value);
				}
			}
		}
	}

	private string FormatText(NodeTypeModel2 nodeTypeModel2, XmlNamespaceManager xmlNamespaceManager)
	{
		string text = ((nodeTypeModel2.Name3 == null || (nodeTypeModel2.Name2 == "xmlns" && nodeTypeModel2.Name3 == "http://www.w3.org/2000/xmlns/")) ? null : xmlNamespaceManager.LookupPrefix(nodeTypeModel2.Name3));
		if (!StringUtils.Validate(text))
		{
			return text + ":" + XmlConvert.DecodeName(nodeTypeModel2.Name2);
		}
		return XmlConvert.DecodeName(nodeTypeModel2.Name2);
	}

	private string FormatTextNodeTypeModel2(NodeTypeModel2 nodeTypeModel2, XmlNamespaceManager xmlNamespaceManager)
	{
		switch (nodeTypeModel2.NodeType)
		{
		case XmlNodeType.Element:
			if (nodeTypeModel2.Name3 == "http://james.newtonking.com/projects/json")
			{
				return "$" + nodeTypeModel2.Name2;
			}
			return FormatText(nodeTypeModel2, xmlNamespaceManager);
		case XmlNodeType.Attribute:
			if (nodeTypeModel2.Name3 == "http://james.newtonking.com/projects/json")
			{
				return "$" + nodeTypeModel2.Name2;
			}
			return "@" + FormatText(nodeTypeModel2, xmlNamespaceManager);
		case XmlNodeType.Text:
			return "#text";
		case XmlNodeType.CDATA:
			return "#cdata-section";
		case XmlNodeType.ProcessingInstruction:
			return "?" + FormatText(nodeTypeModel2, xmlNamespaceManager);
		case XmlNodeType.Comment:
			return "#comment";
		case XmlNodeType.DocumentType:
			return "!" + FormatText(nodeTypeModel2, xmlNamespaceManager);
		case XmlNodeType.Whitespace:
			return "#whitespace";
		case XmlNodeType.SignificantWhitespace:
			return "#significant-whitespace";
		default:
			throw new PathModel3("Unexpected XmlNodeType when getting node name: " + nodeTypeModel2.NodeType);
		case XmlNodeType.XmlDeclaration:
			return "?xml";
		}
	}

	private bool IsValidNodeTypeModel2(NodeTypeModel2 nodeTypeModel2)
	{
		foreach (NodeTypeModel2 item in nodeTypeModel2.Items2)
		{
			if (item.Name2 == "Array" && item.Name3 == "http://james.newtonking.com/projects/json")
			{
				return XmlConvert.ToBoolean(item.Value);
			}
		}
		return false;
	}

	private void AddEntryTopModel(TopModel topModel, NodeTypeModel2 nodeTypeModel2, XmlNamespaceManager xmlNamespaceManager, bool flag3)
	{
		switch (nodeTypeModel2.Items.Count)
		{
		case 1:
		{
			string text = FormatTextNodeTypeModel2(nodeTypeModel2.Items[0], xmlNamespaceManager);
			ApplyTopModel(topModel, xmlNamespaceManager, flag3, nodeTypeModel2.Items, text);
			return;
		}
		case 0:
			return;
		}
		Dictionary<string, object> dictionary = null;
		string text2 = null;
		for (int i = 0; i < nodeTypeModel2.Items.Count; i++)
		{
			NodeTypeModel2 nodeTypeModel3 = nodeTypeModel2.Items[i];
			string text3 = FormatTextNodeTypeModel2(nodeTypeModel3, xmlNamespaceManager);
			object value;
			if (dictionary == null)
			{
				if (text2 == null)
				{
					text2 = text3;
					continue;
				}
				if (text3 == text2)
				{
					continue;
				}
				dictionary = new Dictionary<string, object>();
				if (i > 1)
				{
					List<NodeTypeModel2> list = new List<NodeTypeModel2>(i);
					for (int j = 0; j < i; j++)
					{
						list.Add(nodeTypeModel2.Items[j]);
					}
					dictionary.Add(text2, list);
				}
				else
				{
					dictionary.Add(text2, nodeTypeModel2.Items[0]);
				}
				dictionary.Add(text3, nodeTypeModel3);
			}
			else if (!dictionary.TryGetValue(text3, out value))
			{
				dictionary.Add(text3, nodeTypeModel3);
			}
			else
			{
				List<NodeTypeModel2> list2 = value as List<NodeTypeModel2>;
				if (list2 == null)
				{
					list2 = (List<NodeTypeModel2>)(dictionary[text3] = new List<NodeTypeModel2> { (NodeTypeModel2)value });
				}
				list2.Add(nodeTypeModel3);
			}
		}
		if (dictionary == null)
		{
			ApplyTopModel(topModel, xmlNamespaceManager, flag3, nodeTypeModel2.Items, text2);
			return;
		}
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			if (item.Value is List<NodeTypeModel2> items)
			{
				ApplyTopModel(topModel, xmlNamespaceManager, flag3, items, item.Key);
			}
			else
			{
				ApplyTopModel2(topModel, xmlNamespaceManager, flag3, (NodeTypeModel2)item.Value, item.Key);
			}
		}
	}

	private void ApplyTopModel(TopModel topModel, XmlNamespaceManager xmlNamespaceManager, bool flag2, List<NodeTypeModel2> items, string text4)
	{
		if (items.Count == 1 && !IsValidNodeTypeModel2(items[0]))
		{
			CleanupResources(topModel, items[0], xmlNamespaceManager, flag2);
			return;
		}
		if (flag2)
		{
			topModel.RemoveEntry(text4);
		}
		topModel.RunAction5();
		for (int i = 0; i < items.Count; i++)
		{
			CleanupResources(topModel, items[i], xmlNamespaceManager, flag3: false);
		}
		topModel.RunAction6();
	}

	private void ApplyTopModel2(TopModel topModel, XmlNamespaceManager xmlNamespaceManager, bool flag2, NodeTypeModel2 nodeTypeModel2, string text4)
	{
		if (!IsValidNodeTypeModel2(nodeTypeModel2))
		{
			CleanupResources(topModel, nodeTypeModel2, xmlNamespaceManager, flag2);
			return;
		}
		if (flag2)
		{
			topModel.RemoveEntry(text4);
		}
		topModel.RunAction5();
		CleanupResources(topModel, nodeTypeModel2, xmlNamespaceManager, flag3: false);
		topModel.RunAction6();
	}

	private void CleanupResources(TopModel topModel, NodeTypeModel2 nodeTypeModel2, XmlNamespaceManager xmlNamespaceManager, bool flag3)
	{
		switch (nodeTypeModel2.NodeType)
		{
		case XmlNodeType.Element:
			if (IsValidNodeTypeModel2(nodeTypeModel2) && IsValidNodeTypeModel22(nodeTypeModel2) && nodeTypeModel2.Items.Count > 0)
			{
				AddEntryTopModel(topModel, nodeTypeModel2, xmlNamespaceManager, flag3: false);
				break;
			}
			xmlNamespaceManager.PushScope();
			foreach (NodeTypeModel2 item in nodeTypeModel2.Items2)
			{
				if (item.Name3 == "http://www.w3.org/2000/xmlns/")
				{
					string prefix = ((item.Name2 != "xmlns") ? XmlConvert.DecodeName(item.Name2) : string.Empty);
					string value = item.Value;
					if (value == null)
					{
						throw new PathModel3("Namespace attribute must have a value.");
					}
					xmlNamespaceManager.AddNamespace(prefix, value);
				}
			}
			if (flag3)
			{
				topModel.RemoveEntry(FormatTextNodeTypeModel2(nodeTypeModel2, xmlNamespaceManager));
			}
			if (!IsValidNodeTypeModel23(nodeTypeModel2.Items2) && nodeTypeModel2.Items.Count == 1 && nodeTypeModel2.Items[0].NodeType == XmlNodeType.Text)
			{
				topModel.ApplyDateTime(nodeTypeModel2.Items[0].Value);
			}
			else if (nodeTypeModel2.Items.Count == 0 && nodeTypeModel2.Items2.Count == 0)
			{
				if (((IValueModel)nodeTypeModel2).Validate())
				{
					topModel.RunAction2();
				}
				else
				{
					topModel.ApplyDateTime(string.Empty);
				}
			}
			else
			{
				topModel.RunAction10();
				for (int i = 0; i < nodeTypeModel2.Items2.Count; i++)
				{
					CleanupResources(topModel, nodeTypeModel2.Items2[i], xmlNamespaceManager, flag3: true);
				}
				AddEntryTopModel(topModel, nodeTypeModel2, xmlNamespaceManager, flag3: true);
				topModel.RunAction11();
			}
			xmlNamespaceManager.PopScope();
			break;
		case XmlNodeType.Comment:
			if (flag3)
			{
				topModel.RunAction4(nodeTypeModel2.Value);
			}
			break;
		case XmlNodeType.DocumentType:
		{
			NameModel5 nameModel = (NameModel5)nodeTypeModel2;
			topModel.RemoveEntry(FormatTextNodeTypeModel2(nodeTypeModel2, xmlNamespaceManager));
			topModel.RunAction10();
			if (!StringUtils.Validate(nameModel.Name))
			{
				topModel.RemoveEntry("@name");
				topModel.ApplyDateTime(nameModel.Name);
			}
			if (!StringUtils.Validate(nameModel.GetText2()))
			{
				topModel.RemoveEntry("@public");
				topModel.ApplyDateTime(nameModel.GetText2());
			}
			if (!StringUtils.Validate(nameModel.GetText()))
			{
				topModel.RemoveEntry("@system");
				topModel.ApplyDateTime(nameModel.GetText());
			}
			if (!StringUtils.Validate(nameModel.GetText3()))
			{
				topModel.RemoveEntry("@internalSubset");
				topModel.ApplyDateTime(nameModel.GetText3());
			}
			topModel.RunAction11();
			break;
		}
		case XmlNodeType.Document:
		case XmlNodeType.DocumentFragment:
			AddEntryTopModel(topModel, nodeTypeModel2, xmlNamespaceManager, flag3);
			break;
		case XmlNodeType.Attribute:
		case XmlNodeType.Text:
		case XmlNodeType.CDATA:
		case XmlNodeType.ProcessingInstruction:
		case XmlNodeType.Whitespace:
		case XmlNodeType.SignificantWhitespace:
			if ((!(nodeTypeModel2.Name3 == "http://www.w3.org/2000/xmlns/") || !(nodeTypeModel2.Value == "http://james.newtonking.com/projects/json")) && (!(nodeTypeModel2.Name3 == "http://james.newtonking.com/projects/json") || !(nodeTypeModel2.Name2 == "Array")))
			{
				if (flag3)
				{
					topModel.RemoveEntry(FormatTextNodeTypeModel2(nodeTypeModel2, xmlNamespaceManager));
				}
				topModel.ApplyDateTime(nodeTypeModel2.Value);
			}
			break;
		default:
			throw new PathModel3("Unexpected XmlNodeType when serializing nodes: " + nodeTypeModel2.NodeType);
		case XmlNodeType.XmlDeclaration:
		{
			VersionModel21 versionModel = (VersionModel21)nodeTypeModel2;
			topModel.RemoveEntry(FormatTextNodeTypeModel2(nodeTypeModel2, xmlNamespaceManager));
			topModel.RunAction10();
			if (!StringUtils.Validate(versionModel.Version))
			{
				topModel.RemoveEntry("@version");
				topModel.ApplyDateTime(versionModel.Version);
			}
			if (!StringUtils.Validate(versionModel.GetText4()))
			{
				topModel.RemoveEntry("@encoding");
				topModel.ApplyDateTime(versionModel.GetText4());
			}
			if (!StringUtils.Validate(versionModel.GetText5()))
			{
				topModel.RemoveEntry("@standalone");
				topModel.ApplyDateTime(versionModel.GetText5());
			}
			topModel.RunAction11();
			break;
		}
		}
	}

	private static bool IsValidNodeTypeModel22(NodeTypeModel2 nodeTypeModel2)
	{
		foreach (NodeTypeModel2 item in nodeTypeModel2.Items)
		{
			if (item.Name2 != nodeTypeModel2.Name2)
			{
				return false;
			}
		}
		return true;
	}

	public override object ReadJson(JsonTextReader jsonTextReader, Type type, object obj2, JsonSerializer jsonSerializer)
	{
		switch (jsonTextReader.GetJsonToken())
		{
		case JsonToken.Null:
			return null;
		default:
			throw PathModel3.Create(jsonTextReader, "XmlNodeConverter can only convert JSON that begins with an object.");
		case JsonToken.StartObject:
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
			IXml xml = null;
			NodeTypeModel2 nodeTypeModel = null;
			if (typeof(XObject).IsAssignableFrom(type))
			{
				if (type != typeof(XContainer) && type != typeof(XDocument) && type != typeof(XElement) && type != typeof(XNode) && type != typeof(XObject))
				{
					throw PathModel3.Create(jsonTextReader, "XmlNodeConverter only supports deserializing XDocument, XElement, XContainer, XNode or XObject.");
				}
				xml = new XmlService6(new XDocument());
				nodeTypeModel = xml;
			}
			if (typeof(XmlNode).IsAssignableFrom(type))
			{
				if (type != typeof(XmlDocument) && type != typeof(XmlElement) && type != typeof(XmlNode))
				{
					throw PathModel3.Create(jsonTextReader, "XmlNodeConverter only supports deserializing XmlDocument, XmlElement or XmlNode.");
				}
				xml = new XmlService(new XmlDocument
				{
					XmlResolver = null
				});
				nodeTypeModel = xml;
			}
			if (xml != null && nodeTypeModel != null)
			{
				if (!StringUtils.Validate(Name))
				{
					ApplyJsonTextReader2(jsonTextReader, xml, nodeTypeModel, Name, xmlNamespaceManager);
				}
				else
				{
					jsonTextReader.RunAction9();
					CleanupResources3(jsonTextReader, xml, xmlNamespaceManager, nodeTypeModel);
				}
				if (type == typeof(XElement))
				{
					XElement obj3 = (XElement)xml.IValueModel.GetValue();
					obj3.Remove();
					return obj3;
				}
				if (type == typeof(XmlElement))
				{
					return xml.IValueModel.GetValue();
				}
				return xml.GetValue();
			}
			throw PathModel3.Create(jsonTextReader, "Unexpected type when converting XML: " + type);
		}
		}
	}

	private void ApplyJsonTextReader(JsonTextReader jsonTextReader, IXml xml, XmlNamespaceManager xmlNamespaceManager, string text3, NodeTypeModel2 nodeTypeModel2)
	{
		if (!GetFlag3())
		{
			switch (text3)
			{
			case "#significant-whitespace":
				nodeTypeModel2.ResolveNodeTypeModel2(xml.CreateNodeTypeModel25(FormatTextJsonTextReader(jsonTextReader)));
				return;
			case "#whitespace":
				nodeTypeModel2.ResolveNodeTypeModel2(xml.CreateNodeTypeModel24(FormatTextJsonTextReader(jsonTextReader)));
				return;
			case "#cdata-section":
				nodeTypeModel2.ResolveNodeTypeModel2(xml.CreateNodeTypeModel23(FormatTextJsonTextReader(jsonTextReader)));
				return;
			case "#text":
				nodeTypeModel2.ResolveNodeTypeModel2(xml.CreateNodeTypeModel22(FormatTextJsonTextReader(jsonTextReader)));
				return;
			}
			if (!StringUtils.Validate(text3) && text3[0] == '?')
			{
				ApplyJsonTextReader4(jsonTextReader, xml, nodeTypeModel2, text3);
				return;
			}
			if (string.Equals(text3, "!DOCTYPE", StringComparison.OrdinalIgnoreCase))
			{
				ApplyJsonTextReader5(jsonTextReader, xml, nodeTypeModel2);
				return;
			}
		}
		if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
		{
			CleanupResources2(jsonTextReader, xml, text3, nodeTypeModel2, xmlNamespaceManager);
		}
		else
		{
			ApplyJsonTextReader2(jsonTextReader, xml, nodeTypeModel2, text3, xmlNamespaceManager);
		}
	}

	private void ApplyJsonTextReader2(JsonTextReader jsonTextReader, IXml xml, NodeTypeModel2 nodeTypeModel2, string text3, XmlNamespaceManager xmlNamespaceManager)
	{
		if (StringUtils.Validate(text3))
		{
			throw PathModel3.Create(jsonTextReader, "XmlNodeConverter cannot convert JSON with an empty property name to XML.");
		}
		Dictionary<string, string> map = null;
		string text4 = null;
		if (!GetFlag3())
		{
			map = (IsValidJsonTextReader(jsonTextReader) ? ResolveDictionary(jsonTextReader, xmlNamespaceManager) : null);
			text4 = ArgumentOutOfRangeExceptionHelper.FormatTextString(text3);
			if (text3.ValidateString('@'))
			{
				string text5 = text3.Substring(1);
				string text6 = ArgumentOutOfRangeExceptionHelper.FormatTextString(text5);
				ApplyJsonTextReader3(jsonTextReader, xml, nodeTypeModel2, text3, text5, xmlNamespaceManager, text6);
				return;
			}
			if (text3.ValidateString('$'))
			{
				switch (text3)
				{
				case "$id":
				case "$ref":
				case "$type":
				case "$value":
				{
					string text7 = text3.Substring(1);
					string text8 = xmlNamespaceManager.LookupPrefix("http://james.newtonking.com/projects/json");
					ApplyJsonTextReader3(jsonTextReader, xml, nodeTypeModel2, text3, text7, xmlNamespaceManager, text8);
					return;
				}
				case "$values":
					text3 = text3.Substring(1);
					text4 = xmlNamespaceManager.LookupPrefix("http://james.newtonking.com/projects/json");
					CleanupResourcesJsonTextReader(jsonTextReader, xml, nodeTypeModel2, text3, xmlNamespaceManager, text4, map);
					return;
				}
			}
		}
		else if (IsValidJsonTextReader(jsonTextReader))
		{
			jsonTextReader.RunAction9();
		}
		CleanupResourcesJsonTextReader(jsonTextReader, xml, nodeTypeModel2, text3, xmlNamespaceManager, text4, map);
	}

	private void CleanupResourcesJsonTextReader(JsonTextReader jsonTextReader, IXml xml, NodeTypeModel2 nodeTypeModel2, string text3, XmlNamespaceManager xmlNamespaceManager, string text5, Dictionary<string, string> map)
	{
		IValueModel valueModel = ResolveIValueModel(text3, xml, text5, xmlNamespaceManager);
		nodeTypeModel2.ResolveNodeTypeModel2(valueModel);
		if (map != null)
		{
			foreach (KeyValuePair<string, string> item in map)
			{
				string value = XmlConvert.EncodeName(item.Key);
				string text6 = ArgumentOutOfRangeExceptionHelper.FormatTextString(item.Key);
				NodeTypeModel2 nodeTypeModel3 = ((!StringUtils.Validate(text6)) ? xml.CreateNodeTypeModel210(value, xmlNamespaceManager.LookupNamespace(text6) ?? string.Empty, item.Value) : xml.CreateNodeTypeModel29(value, item.Value));
				valueModel.AddEntry(nodeTypeModel3);
			}
		}
		switch (jsonTextReader.GetJsonToken())
		{
		case JsonToken.EndObject:
			xmlNamespaceManager.RemoveNamespace(string.Empty, xmlNamespaceManager.DefaultNamespace);
			break;
		default:
			xmlNamespaceManager.PushScope();
			CleanupResources3(jsonTextReader, xml, xmlNamespaceManager, valueModel);
			xmlNamespaceManager.PopScope();
			xmlNamespaceManager.RemoveNamespace(string.Empty, xmlNamespaceManager.DefaultNamespace);
			break;
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Date:
		case JsonToken.Bytes:
		{
			string text7 = FormatTextJsonTextReader(jsonTextReader);
			if (text7 != null)
			{
				valueModel.ResolveNodeTypeModel2(xml.CreateNodeTypeModel22(text7));
			}
			break;
		}
		case JsonToken.Null:
			break;
		}
	}

	private static void ApplyJsonTextReader3(JsonTextReader jsonTextReader, IXml xml, NodeTypeModel2 nodeTypeModel2, string text3, string text4, XmlNamespaceManager xmlNamespaceManager, string text6)
	{
		if (nodeTypeModel2.NodeType == XmlNodeType.Document)
		{
			throw PathModel3.Create(jsonTextReader, "JSON root object has property '{0}' that will be converted to an attribute. A root object cannot have any attribute properties. Consider specifying a DeserializeRootElementName.".FormatText(CultureInfo.InvariantCulture, text3));
		}
		string value = XmlConvert.EncodeName(text4);
		string text7 = FormatTextJsonTextReader(jsonTextReader);
		NodeTypeModel2 nodeTypeModel3 = ((!StringUtils.Validate(text6)) ? xml.CreateNodeTypeModel210(value, xmlNamespaceManager.LookupNamespace(text6), text7) : xml.CreateNodeTypeModel29(value, text7));
		((IValueModel)nodeTypeModel2).AddEntry(nodeTypeModel3);
	}

	private static string FormatTextJsonTextReader(JsonTextReader jsonTextReader)
	{
		switch (jsonTextReader.GetJsonToken())
		{
		case JsonToken.Integer:
			if (jsonTextReader.Value is BigInteger bigInteger)
			{
				return bigInteger.ToString(CultureInfo.InvariantCulture);
			}
			return XmlConvert.ToString(Convert.ToInt64(jsonTextReader.Value, CultureInfo.InvariantCulture));
		case JsonToken.Float:
			if (jsonTextReader.Value is decimal num)
			{
				return XmlConvert.ToString(num);
			}
			if (jsonTextReader.Value is float num2)
			{
				return XmlConvert.ToString(num2);
			}
			return XmlConvert.ToString(Convert.ToDouble(jsonTextReader.Value, CultureInfo.InvariantCulture));
		case JsonToken.String:
			return jsonTextReader.Value?.ToString();
		case JsonToken.Boolean:
			return XmlConvert.ToString(Convert.ToBoolean(jsonTextReader.Value, CultureInfo.InvariantCulture));
		case JsonToken.Null:
			return null;
		default:
			throw PathModel3.Create(jsonTextReader, "Cannot get an XML string value from token type '{0}'.".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		case JsonToken.Date:
		{
			if (jsonTextReader.Value is DateTimeOffset dateTimeOffset)
			{
				return XmlConvert.ToString(dateTimeOffset);
			}
			DateTime dateTime = Convert.ToDateTime(jsonTextReader.Value, CultureInfo.InvariantCulture);
			return XmlConvert.ToString(dateTime, DateTimeExtensions2.ResolveXmlDateTimeSerializationMode(dateTime.Kind));
		}
		case JsonToken.Bytes:
			return Convert.ToBase64String((byte[])jsonTextReader.Value);
		}
	}

	private void CleanupResources2(JsonTextReader jsonTextReader, IXml xml, string text2, NodeTypeModel2 nodeTypeModel2, XmlNamespaceManager xmlNamespaceManager)
	{
		string text3 = (GetFlag3() ? XmlConvert.EncodeLocalName(text2) : XmlConvert.EncodeName(text2));
		string text4 = ArgumentOutOfRangeExceptionHelper.FormatTextString(text3);
		IValueModel valueModel = ResolveIValueModel(text2, xml, text4, xmlNamespaceManager);
		nodeTypeModel2.ResolveNodeTypeModel2(valueModel);
		int num = 0;
		while (jsonTextReader.Validate() && jsonTextReader.GetJsonToken() != JsonToken.EndArray)
		{
			ApplyJsonTextReader(jsonTextReader, xml, xmlNamespaceManager, text2, valueModel);
			num++;
		}
		if (GetFlag())
		{
			ApplyIValueModel(valueModel, xml);
		}
		if (num != 1 || !GetFlag())
		{
			return;
		}
		foreach (NodeTypeModel2 item in valueModel.Items)
		{
			if (item is IValueModel valueModel2 && valueModel2.Name2 == text3)
			{
				ApplyIValueModel(valueModel2, xml);
				break;
			}
		}
	}

	private void ApplyIValueModel(IValueModel valueModel, IXml xml)
	{
		if (valueModel.Items2.Find((NodeTypeModel2 nodeTypeModel23) => nodeTypeModel23.Name2 == "Array" && nodeTypeModel23.Name3 == "http://james.newtonking.com/projects/json") == null)
		{
			valueModel.AddEntry(xml.CreateNodeTypeModel210("json:Array", "http://james.newtonking.com/projects/json", "true"));
			if (valueModel is ValueModel8 && valueModel.FormatText("http://james.newtonking.com/projects/json") == null)
			{
				valueModel.AddEntry(xml.CreateNodeTypeModel210("xmlns:json", "http://www.w3.org/2000/xmlns/", "http://james.newtonking.com/projects/json"));
			}
		}
	}

	private bool IsValidJsonTextReader(JsonTextReader jsonTextReader)
	{
		switch (jsonTextReader.GetJsonToken())
		{
		default:
			return true;
		case JsonToken.StartConstructor:
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Null:
		case JsonToken.Date:
		case JsonToken.Bytes:
			return false;
		}
	}

	private Dictionary<string, string> ResolveDictionary(JsonTextReader jsonTextReader, XmlNamespaceManager xmlNamespaceManager)
	{
		Dictionary<string, string> dictionary = null;
		bool flag = false;
		while (!flag && jsonTextReader.Validate())
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.Comment:
			case JsonToken.EndObject:
				flag = true;
				break;
			case JsonToken.PropertyName:
			{
				string text = jsonTextReader.Value.ToString();
				if (!StringUtils.Validate(text))
				{
					switch (text[0])
					{
					case '@':
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, string>();
						}
						text = text.Substring(1);
						jsonTextReader.RunAction9();
						string value = FormatTextJsonTextReader(jsonTextReader);
						dictionary.Add(text, value);
						if (TryGetValue(text, out var text3))
						{
							xmlNamespaceManager.AddNamespace(text3, value);
						}
						break;
					}
					default:
						flag = true;
						break;
					case '$':
						switch (text)
						{
						default:
							flag = true;
							break;
						case "$values":
						case "$id":
						case "$ref":
						case "$type":
						case "$value":
						{
							string text2 = xmlNamespaceManager.LookupPrefix("http://james.newtonking.com/projects/json");
							if (text2 == null)
							{
								if (dictionary == null)
								{
									dictionary = new Dictionary<string, string>();
								}
								int? num = null;
								int? num2;
								while (true)
								{
									num2 = num;
									if (xmlNamespaceManager.LookupNamespace("json" + num2) == null)
									{
										break;
									}
									num = num.GetValueOrDefault() + 1;
								}
								num2 = num;
								text2 = "json" + num2;
								dictionary.Add("xmlns:" + text2, "http://james.newtonking.com/projects/json");
								xmlNamespaceManager.AddNamespace(text2, "http://james.newtonking.com/projects/json");
							}
							if (text == "$values")
							{
								flag = true;
								break;
							}
							text = text.Substring(1);
							jsonTextReader.RunAction9();
							if (JsonTokenHelper.IsValidJsonToken3(jsonTextReader.GetJsonToken()))
							{
								if (dictionary == null)
								{
									dictionary = new Dictionary<string, string>();
								}
								string value = jsonTextReader.Value?.ToString();
								dictionary.Add(text2 + ":" + text, value);
								break;
							}
							throw PathModel3.Create(jsonTextReader, "Unexpected JsonToken: " + jsonTextReader.GetJsonToken());
						}
						}
						break;
					}
				}
				else
				{
					flag = true;
				}
				break;
			}
			default:
				throw PathModel3.Create(jsonTextReader, "Unexpected JsonToken: " + jsonTextReader.GetJsonToken());
			}
		}
		return dictionary;
	}

	private void ApplyJsonTextReader4(JsonTextReader jsonTextReader, IXml xml, NodeTypeModel2 nodeTypeModel2, string text3)
	{
		if (text3 == "?xml")
		{
			string text4 = null;
			string text5 = null;
			string text6 = null;
			while (jsonTextReader.Validate() && jsonTextReader.GetJsonToken() != JsonToken.EndObject)
			{
				switch (jsonTextReader.Value?.ToString())
				{
				case "@standalone":
					jsonTextReader.RunAction9();
					text6 = FormatTextJsonTextReader(jsonTextReader);
					break;
				case "@encoding":
					jsonTextReader.RunAction9();
					text5 = FormatTextJsonTextReader(jsonTextReader);
					break;
				case "@version":
					jsonTextReader.RunAction9();
					text4 = FormatTextJsonTextReader(jsonTextReader);
					break;
				default:
					throw PathModel3.Create(jsonTextReader, "Unexpected property name encountered while deserializing XmlDeclaration: " + jsonTextReader.Value);
				}
			}
			if (text4 == null)
			{
				throw PathModel3.Create(jsonTextReader, "Version not specified for XML declaration.");
			}
			NodeTypeModel2 nodeTypeModel3 = xml.CreateNodeTypeModel26(text4, text5, text6);
			nodeTypeModel2.ResolveNodeTypeModel2(nodeTypeModel3);
		}
		else
		{
			NodeTypeModel2 nodeTypeModel4 = xml.CreateNodeTypeModel28(text3.Substring(1), FormatTextJsonTextReader(jsonTextReader));
			nodeTypeModel2.ResolveNodeTypeModel2(nodeTypeModel4);
		}
	}

	private void ApplyJsonTextReader5(JsonTextReader jsonTextReader, IXml xml, NodeTypeModel2 nodeTypeModel2)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		while (jsonTextReader.Validate() && jsonTextReader.GetJsonToken() != JsonToken.EndObject)
		{
			switch (jsonTextReader.Value?.ToString())
			{
			case "@internalSubset":
				jsonTextReader.RunAction9();
				text4 = FormatTextJsonTextReader(jsonTextReader);
				break;
			case "@system":
				jsonTextReader.RunAction9();
				text3 = FormatTextJsonTextReader(jsonTextReader);
				break;
			case "@public":
				jsonTextReader.RunAction9();
				text2 = FormatTextJsonTextReader(jsonTextReader);
				break;
			case "@name":
				jsonTextReader.RunAction9();
				text = FormatTextJsonTextReader(jsonTextReader);
				break;
			default:
				throw PathModel3.Create(jsonTextReader, "Unexpected property name encountered while deserializing XmlDeclaration: " + jsonTextReader.Value);
			}
		}
		if (text == null)
		{
			throw PathModel3.Create(jsonTextReader, "Name not specified for XML document type.");
		}
		NodeTypeModel2 nodeTypeModel3 = xml.CreateNodeTypeModel27(text, text2, text3, text4);
		nodeTypeModel2.ResolveNodeTypeModel2(nodeTypeModel3);
	}

	private IValueModel ResolveIValueModel(string value, IXml xml, string text2, XmlNamespaceManager xmlNamespaceManager)
	{
		string value2 = (GetFlag3() ? XmlConvert.EncodeLocalName(value) : XmlConvert.EncodeName(value));
		string text3 = (StringUtils.Validate(text2) ? xmlNamespaceManager.DefaultNamespace : xmlNamespaceManager.LookupNamespace(text2));
		if (StringUtils.Validate(text3))
		{
			return xml.CreateIValueModel(value2);
		}
		return xml.CreateIValueModel2(value2, text3);
	}

	private void CleanupResources3(JsonTextReader jsonTextReader, IXml xml, XmlNamespaceManager xmlNamespaceManager, NodeTypeModel2 nodeTypeModel2)
	{
		do
		{
			switch (jsonTextReader.GetJsonToken())
			{
			case JsonToken.Comment:
				nodeTypeModel2.ResolveNodeTypeModel2(xml.CreateNodeTypeModel2((string)jsonTextReader.Value));
				break;
			case JsonToken.PropertyName:
				if (nodeTypeModel2.NodeType != XmlNodeType.Document || xml.IValueModel == null)
				{
					string text2 = jsonTextReader.Value.ToString();
					jsonTextReader.RunAction9();
					if (jsonTextReader.GetJsonToken() == JsonToken.StartArray)
					{
						int num = 0;
						while (jsonTextReader.Validate() && jsonTextReader.GetJsonToken() != JsonToken.EndArray)
						{
							ApplyJsonTextReader(jsonTextReader, xml, xmlNamespaceManager, text2, nodeTypeModel2);
							num++;
						}
						if (num != 1 || !GetFlag())
						{
							break;
						}
						ArgumentOutOfRangeExceptionHelper.TryResolve(GetFlag3() ? XmlConvert.EncodeLocalName(text2) : XmlConvert.EncodeName(text2), out var text3, out var text4);
						string text5 = (StringUtils.Validate(text3) ? xmlNamespaceManager.DefaultNamespace : xmlNamespaceManager.LookupNamespace(text3));
						foreach (NodeTypeModel2 item in nodeTypeModel2.Items)
						{
							if (item is IValueModel valueModel && valueModel.Name2 == text4 && valueModel.Name3 == text5)
							{
								ApplyIValueModel(valueModel, xml);
								break;
							}
						}
					}
					else
					{
						ApplyJsonTextReader(jsonTextReader, xml, xmlNamespaceManager, text2, nodeTypeModel2);
					}
					break;
				}
				throw PathModel3.Create(jsonTextReader, "JSON root object has multiple properties. The root object must have a single property in order to create a valid XML document. Consider specifying a DeserializeRootElementName.");
			case JsonToken.StartConstructor:
			{
				string text = jsonTextReader.Value.ToString();
				while (jsonTextReader.Validate() && jsonTextReader.GetJsonToken() != JsonToken.EndConstructor)
				{
					ApplyJsonTextReader(jsonTextReader, xml, xmlNamespaceManager, text, nodeTypeModel2);
				}
				break;
			}
			default:
				throw PathModel3.Create(jsonTextReader, "Unexpected JsonToken when deserializing node: " + jsonTextReader.GetJsonToken());
			case JsonToken.EndObject:
			case JsonToken.EndArray:
				return;
			}
		}
		while (jsonTextReader.Validate());
	}

	private bool TryGetValue(string value, out string text)
	{
		if (value.StartsWith("xmlns", StringComparison.Ordinal))
		{
			if (value.Length == 5)
			{
				text = string.Empty;
				return true;
			}
			if (value[5] == ':')
			{
				text = value.Substring(6, value.Length - 6);
				return true;
			}
		}
		text = null;
		return false;
	}

	private bool IsValidNodeTypeModel23(List<NodeTypeModel2> items)
	{
		foreach (NodeTypeModel2 item in items)
		{
			if (!(item.Name3 == "http://james.newtonking.com/projects/json") && (!(item.Name3 == "http://www.w3.org/2000/xmlns/") || !(item.Value == "http://james.newtonking.com/projects/json")))
			{
				return true;
			}
		}
		return false;
	}

	public override bool CanConvert(Type type)
	{
		if (type.IsValidType12("System.Xml.Linq.XObject"))
		{
			return IsValidType(type);
		}
		if (type.IsValidType12("System.Xml.XmlNode"))
		{
			return IsValidType2(type);
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool IsValidType(Type type)
	{
		return typeof(XObject).IsAssignableFrom(type);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool IsValidType2(Type type)
	{
		return typeof(XmlNode).IsAssignableFrom(type);
	}
}
