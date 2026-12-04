namespace BoosterX.Core;

internal sealed class CoreModel3 : ObservableViewModelBase
{
	private AffinityModelModel _affinityModelModel;

	public int Core2;

	public int Thread2;

	public bool IsECore2;

	public bool ShowCoreType2;

	public bool IsChosen2;

	public int Core
	{
		get
		{
			return Core2;
		}
		set
		{
			Core2 = value;
			OnPropertyChanged("Core");
		}
	}

	public int Thread
	{
		get
		{
			return Thread2;
		}
		set
		{
			Thread2 = value;
			OnPropertyChanged("Thread");
		}
	}

	public bool IsECore
	{
		get
		{
			return IsECore2;
		}
		set
		{
			IsECore2 = value;
			OnPropertyChanged("IsECore");
		}
	}

	public bool ShowCoreType
	{
		get
		{
			return ShowCoreType2;
		}
		set
		{
			ShowCoreType2 = value;
			OnPropertyChanged("ShowCoreType");
		}
	}

	public string TopologyLabel { get; set; }

	public bool IsCcdTopology { get; set; }

	public bool IsChosen
	{
		get
		{
			return IsChosen2;
		}
		set
		{
			IsChosen2 = value;
			_affinityModelModel?.CleanupResources();
			OnPropertyChanged("IsChosen");
		}
	}

	public CoreModel3(AffinityModelModel affinityModelModel = null)
	{
		_affinityModelModel = affinityModelModel;
	}
}
