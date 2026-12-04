namespace BoosterX.Core;

internal sealed class NameModel11
{
	private readonly string _text;

	public string Name { get; }

	internal NameModel11(CoreItem13 coreItem13)
	{
		_text = coreItem13.GetText();
		Name = LocalizationService.GetString(coreItem13.GetText2());
	}

	internal string GetText()
	{
		return _text;
	}
}
