using System.Windows.Controls;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.Cs2.Views;
using BoosterX.Modules.AppFeatures.Modules.Cs2.Views.AutoexecEditor;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2;

internal sealed class Cs2ViewModel : ObservableViewModelBase
{
	private Frame _frame;

	private RelayCommand _autoexecCommand;

	private RelayCommand _lauchOptionsCommand;

	private RelayCommand _backCommand;

	public RelayCommand AutoexecCommand => _autoexecCommand ?? (_autoexecCommand = new RelayCommand(ExecuteAutoexec));

	public RelayCommand LauchOptionsCommand => _lauchOptionsCommand ?? (_lauchOptionsCommand = new RelayCommand(ExecuteLauchOptions));

	public RelayCommand BackCommand => _backCommand ?? (_backCommand = new RelayCommand(delegate
	{
		NavigationService.GetInstance().Navigate<AppfeaturesPage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}));

	public Cs2ViewModel(Frame frame)
	{
		_frame = frame;
		AutoexecCommand.Execute(null);
	}

	private void Autoexec()
	{
		NavigationService.GetInstance().Navigate<CS2NotFound>(_frame, flag: false);
	}

	private void ExecuteAutoexec(object value)
	{
		if (!SteamService.Validate())
		{
			Autoexec();
		}
		NavigationService.GetInstance().Navigate<AutoexecEditor>(_frame, flag: false);
	}

	private void ExecuteLauchOptions(object value)
	{
		if (!SteamService.Validate())
		{
			Autoexec();
		}
		NavigationService.GetInstance().Navigate<CS2LaunchOptions>(_frame, flag: false);
	}
}
