using System.Windows.Media;

namespace BoosterX.Core;

internal sealed class ProcessPathModel
{
	public string Name { get; }

	public string ProcessPath { get; }

	public ImageSource Icon { get; }

	public ProcessPathModel(string value, string text, ImageSource imageSource)
	{
		Name = value ?? string.Empty;
		ProcessPath = text ?? string.Empty;
		Icon = imageSource;
	}

	public override string ToString()
	{
		return Name;
	}
}
