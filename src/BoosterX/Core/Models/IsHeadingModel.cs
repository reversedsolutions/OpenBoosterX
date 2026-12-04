namespace BoosterX.Core;

internal sealed class IsHeadingModel
{
	public string Name { get; }

	public string Value { get; }

	public bool IsHeading { get; }

	public string Key { get; }

	internal IsHeadingModel(string value)
	{
		int num = value.IndexOf(':');
		IsHeading = num < 0;
		Name = (IsHeading ? value : value.Substring(0, num).Trim());
		Value = (IsHeading ? string.Empty : value.Substring(num + 1).Trim());
	}

	internal IsHeadingModel(string value, string text, string text2)
	{
		Key = value;
		Name = text;
		Value = text2;
	}
}
