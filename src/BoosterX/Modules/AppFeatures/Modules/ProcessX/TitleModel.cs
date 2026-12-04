using System;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class TitleModel : ObservableViewModelBase
{
	private readonly Action _callback;

	private string _title = LocalizationService.GetString("ProcessX_Title");

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			SetProperty(ref _title, value, "Title", null, Array.Empty<string>());
		}
	}

	public RelayCommand BackCommand { get; }

	public TitleModel(Action callback = null)
	{
		_callback = callback;
		BackCommand = new RelayCommand(ExecuteBack);
	}

	private void ExecuteBack(object value)
	{
		if (_callback != null)
		{
			_callback();
		}
		else
		{
			NavigationService.GetInstance().Navigate<AppfeaturesPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}
}
