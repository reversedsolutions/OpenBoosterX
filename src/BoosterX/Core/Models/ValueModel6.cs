using BoosterX.UI;

namespace BoosterX.Core;

internal class ValueModel6 : TypeModel5
{
	public object Value { get; }

	public override NumberMode Type { get; }

	public ValueModel6(object value, NumberMode numberMode)
	{
		Value = value;
		Type = numberMode;
	}
}
