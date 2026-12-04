using System.Collections.ObjectModel;

namespace BoosterX.Core;

public sealed class ShowDisplayNameModel : ObservableViewModelBase
{
	private bool _showDisplayName;

	private ObservableCollection<WinServiceWrapperViewModelService> _singleServiceInfoViews = new ObservableCollection<WinServiceWrapperViewModelService>();

	public bool ShowDisplayName
	{
		get
		{
			return _showDisplayName;
		}
		set
		{
			if (value != _showDisplayName)
			{
				_showDisplayName = value;
				OnPropertyChanged("ShowDisplayName");
			}
		}
	}

	public ObservableCollection<WinServiceWrapperViewModelService> SingleServiceInfoViews
	{
		get
		{
			return _singleServiceInfoViews;
		}
		set
		{
			if (!object.Equals(value, _singleServiceInfoViews))
			{
				_singleServiceInfoViews = value;
				OnPropertyChanged("SingleServiceInfoViews");
			}
		}
	}
}
