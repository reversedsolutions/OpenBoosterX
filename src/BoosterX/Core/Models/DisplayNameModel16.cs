namespace BoosterX.Core;

public sealed class DisplayNameModel16 : ObservableViewModelBase
{
	public string DisplayName { get; }

	public string RegistryValue { get; }

	public DisplayNameModel16(string value, string text)
	{
		DisplayName = value;
		RegistryValue = text;
	}
}
