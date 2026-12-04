using System.Windows.Media;

namespace BoosterX.Core;

public sealed class NameRawModel : ObservableViewModelBase
{
	public string Name2;

	public string NameRaw { get; set; }

	public string Name => Name2;

	public SolidColorBrush Foreground { get; set; }

	public void RunAction2()
	{
		Name2 = LocalizationService.GetString(NameRaw);
		OnPropertyChanged("Name");
	}
}
