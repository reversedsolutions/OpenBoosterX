using System.Xml.Linq;

namespace BoosterX.Core;

internal sealed class ValueModel9 : NodeTypeModel
{
	private XProcessingInstruction XProcessingInstruction => (XProcessingInstruction)GetValue();

	public override string Value
	{
		get
		{
			return XProcessingInstruction.Data;
		}
		set
		{
			XProcessingInstruction.Data = value ?? string.Empty;
		}
	}

	public override string Name2 => XProcessingInstruction.Target;

	public ValueModel9(XProcessingInstruction xProcessingInstruction)
		: base(xProcessingInstruction)
	{
	}
}
