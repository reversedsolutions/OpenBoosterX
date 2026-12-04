namespace BoosterX.Core;

public sealed class OptCurrentModel : ObservableViewModelBase
{
	private string _optCurrent;

	private bool _isFinished;

	public string OptCurrent
	{
		get
		{
			return _optCurrent;
		}
		set
		{
			_optCurrent = value;
			OnPropertyChanged("OptCurrent");
		}
	}

	public bool IsFinished
	{
		get
		{
			return _isFinished;
		}
		set
		{
			_isFinished = value;
			OnPropertyChanged("IsFinished");
		}
	}
}
