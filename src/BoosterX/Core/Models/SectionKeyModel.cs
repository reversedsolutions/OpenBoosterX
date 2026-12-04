using System.Collections.ObjectModel;

namespace BoosterX.Core;

internal sealed class SectionKeyModel : ObservableViewModelBase
{
	private bool _isExpanded = true;

	public string SectionKey { get; set; } = string.Empty;


	public string Name { get; set; } = string.Empty;


	public string IconKey { get; set; } = string.Empty;


	public int Count { get; set; }

	public bool IsHeader { get; set; }

	public bool HasDifference { get; set; }

	public ObservableCollection<DisplayValueModel> Values { get; } = new ObservableCollection<DisplayValueModel>();


	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			if (_isExpanded != value)
			{
				_isExpanded = value;
				OnPropertyChanged("IsExpanded");
			}
		}
	}
}
