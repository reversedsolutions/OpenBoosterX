namespace BoosterX.Core;

public sealed class IndexModel : ObservableViewModelBase
{
	private bool _isSelected;

	public int Index { get; }

	public int Core { get; }

	public int Thread { get; }

	public bool IsECore { get; }

	public bool ShowCoreType { get; }

	public string TopologyLabel { get; }

	public bool IsCcdTopology { get; }

	public string DisplayName => $"CPU {Thread}";

	public string DisplayLabelDetailed
	{
		get
		{
			if (ShowCoreType)
			{
				return string.Format("{0} {1} ({2} {3}, {4})", LocalizationService.GetString("Thread"), Thread, LocalizationService.GetString("Core"), Core, TopologyLabel);
			}
			return string.Format("{0} {1} ({2} {3})", LocalizationService.GetString("Thread"), Thread, LocalizationService.GetString("Core"), Core);
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			ValidateBoolean(value);
		}
	}

	public bool IsChosen
	{
		get
		{
			return _isSelected;
		}
		set
		{
			ValidateBoolean(value);
		}
	}

	public IndexModel(int value, bool flag, int count2, int count3, bool flag4, string text5, bool flag6)
	{
		Index = value;
		Core = count2;
		Thread = count3;
		IsECore = flag4;
		TopologyLabel = text5;
		IsCcdTopology = flag6;
		ShowCoreType = !string.IsNullOrWhiteSpace(text5);
		_isSelected = flag;
	}

	private bool ValidateBoolean(bool enabled)
	{
		if (_isSelected == enabled)
		{
			return false;
		}
		_isSelected = enabled;
		OnPropertyChanged("IsSelected");
		OnPropertyChanged("IsChosen");
		return true;
	}

	internal void RunActionBoolean(bool enabled)
	{
		_isSelected = enabled;
		OnPropertyChanged("IsSelected");
		OnPropertyChanged("IsChosen");
	}
}
