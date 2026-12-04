using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class TypeModel4 : TypeModel5
{
	public static readonly TypeModel5 TypeModel5 = new TypeModel4(NumberMode.Null);

	public static readonly TypeModel5 TypeModel52 = new TypeModel4(NumberMode.Undefined);

	public override NumberMode Type { get; }

	private TypeModel4(NumberMode numberMode)
	{
		Type = numberMode;
	}
}
