using System.Collections.ObjectModel;

namespace BoosterX.Core;

internal sealed class TitleModel7 : ObservableViewModelBase
{
	public string Title { get; set; } = string.Empty;


	public ObservableCollection<TextModel5> Items { get; } = new ObservableCollection<TextModel5>();

}
