namespace BoosterX.Core;

internal sealed class KindModel3 : ObservableViewModelBase
{
	private string _content = string.Empty;

	private bool _isExpanded = true;

	private bool _isActive;

	public string Kind { get; }

	public string Content
	{
		get
		{
			return _content;
		}
		set
		{
			_content = value ?? string.Empty;
			OnPropertyChanged("Content");
		}
	}

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			_isExpanded = value;
			OnPropertyChanged("IsExpanded");
		}
	}

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
		set
		{
			_isActive = value;
			OnPropertyChanged("IsActive");
		}
	}

	internal KindModel3(string value)
	{
		Kind = value;
	}
}
