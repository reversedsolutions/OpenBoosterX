namespace BoosterX.Core;

internal sealed class ValueModel4
{
	public string Value { get; }

	public string Name { get; }

	internal ValueModel4(CoreItem2 coreItem2)
	{
		Value = coreItem2.GetText();
		Name = LocalizationService.GetString(coreItem2.GetText2());
	}
}
