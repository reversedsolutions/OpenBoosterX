using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking;

internal sealed class WinUwpAppsModelsModel : ObservableViewModelBase
{
	private readonly AnimationOpacityModel2 _animationOpacity;

	private ObservableCollection<DebloatService> _winUwpAppsModels = new ObservableCollection<DebloatService>();

	private ObservableCollection<DebloatService> _nonRemovableWinUwpAppsModels = new ObservableCollection<DebloatService>();

	private ObservableCollection<NameBModel> _customDebloatList = new ObservableCollection<NameBModel>();

	public ObservableCollection<DebloatService> WinUwpAppsModels
	{
		get
		{
			return _winUwpAppsModels;
		}
		set
		{
			if (_winUwpAppsModels != null)
			{
				_winUwpAppsModels.CollectionChanged -= OnNotifyCollectionChanged;
			}
			_winUwpAppsModels = value ?? new ObservableCollection<DebloatService>();
			_winUwpAppsModels.CollectionChanged += OnNotifyCollectionChanged;
			OnPropertyChanged("WinUwpAppsModels");
		}
	}

	public ObservableCollection<DebloatService> NonRemovableWinUwpAppsModels
	{
		get
		{
			return _nonRemovableWinUwpAppsModels;
		}
		set
		{
			if (_nonRemovableWinUwpAppsModels != null)
			{
				_nonRemovableWinUwpAppsModels.CollectionChanged -= OnNotifyCollectionChanged;
			}
			_nonRemovableWinUwpAppsModels = value ?? new ObservableCollection<DebloatService>();
			_nonRemovableWinUwpAppsModels.CollectionChanged += OnNotifyCollectionChanged;
			OnPropertyChanged("NonRemovableWinUwpAppsModels");
		}
	}

	public ObservableCollection<NameBModel> CustomDebloatList
	{
		get
		{
			return _customDebloatList;
		}
		set
		{
			if (_customDebloatList != null)
			{
				_customDebloatList.CollectionChanged -= OnNotifyCollectionChanged;
			}
			_customDebloatList = value ?? new ObservableCollection<NameBModel>();
			_customDebloatList.CollectionChanged += OnNotifyCollectionChanged;
			OnPropertyChanged("CustomDebloatList");
		}
	}

	public double AnimationOpacity => _animationOpacity.AnimationOpacity;

	public Visibility AnimationVisibility => _animationOpacity.AnimationVisibility;

	public double MainOpacity => _animationOpacity.MainOpacity;

	public WinUwpAppsModelsModel()
	{
		_animationOpacity = new AnimationOpacityModel2(base.OnPropertyChanged);
		_winUwpAppsModels.CollectionChanged += OnNotifyCollectionChanged;
		_nonRemovableWinUwpAppsModels.CollectionChanged += OnNotifyCollectionChanged;
		_customDebloatList.CollectionChanged += OnNotifyCollectionChanged;
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("UpdateCollectionProperty");
	}

	internal void ResetState()
	{
		WinUwpAppsModels.Clear();
		NonRemovableWinUwpAppsModels.Clear();
	}

	public void RunAction2()
	{
		_animationOpacity.RunAction();
	}

	public void RunAction3()
	{
		_animationOpacity.RunAction2();
	}
}
