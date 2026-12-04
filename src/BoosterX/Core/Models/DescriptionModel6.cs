using System.Globalization;

namespace BoosterX.Core;

internal sealed class DescriptionModel6
{
	public string Id { get; }

	public string Name { get; }

	public string Description { get; }

	public string Value { get; }

	public string DefaultValue { get; }

	public bool IsDefault { get; }

	internal DescriptionModel6(NameModel8 nameModel8)
	{
		Id = nameModel8.GetText();
		Name = nameModel8.Name;
		Description = nameModel8.GetText2();
		Value = nameModel8.GetSingle().ToString("0.###", CultureInfo.CurrentCulture);
		DefaultValue = nameModel8.GetSingle2().ToString("0.###", CultureInfo.CurrentCulture);
		IsDefault = nameModel8.GetFlag();
	}
}
