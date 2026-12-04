using System.Windows;

namespace BoosterX.Core;

public sealed class StatusTextModel
{
	public string StatusText { get; set; }

	public object StatusColor { get; set; }

	public double StatusOpacity { get; set; }

	public string InstallStatusText { get; set; }

	public object InstallStatusColor { get; set; }

	public double InstallStatusOpacity { get; set; }

	public double ProgressValue { get; set; }

	public string ProgressText { get; set; }

	public double ProgressOpacity { get; set; }

	public Visibility ProgressVisibility { get; set; } = Visibility.Collapsed;

}
