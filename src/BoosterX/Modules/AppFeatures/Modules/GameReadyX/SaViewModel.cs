using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.DirectXChecker;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.MonitorChecker;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.PagefileChecker;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.RegistryChecker;
using BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.VisualCppChecker;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX;

internal sealed class SaViewModel : ObservableViewModelBase
{
	private Visibility _statusGoodVisibility = Visibility.Collapsed;

	private Visibility _statusAttentionVisibility = Visibility.Collapsed;

	private RelayCommand _goBackCommand;

	private bool _isEnabled;

	private RelayCommand _updateCommand;

	public ObservableCollection<UserControl> Checkers { get; } = new ObservableCollection<UserControl>();


	public Visibility StatusGoodVisibility
	{
		get
		{
			return _statusGoodVisibility;
		}
		set
		{
			_statusGoodVisibility = value;
			OnPropertyChanged("StatusGoodVisibility");
		}
	}

	public Visibility StatusAttentionVisibility
	{
		get
		{
			return _statusAttentionVisibility;
		}
		set
		{
			_statusAttentionVisibility = value;
			OnPropertyChanged("StatusAttentionVisibility");
		}
	}

	public RelayCommand GoBackCommand => _goBackCommand ?? (_goBackCommand = new RelayCommand(delegate
	{
		NavigationService.GetInstance().Navigate<AppfeaturesPage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}));

	public RelayCommand UpdateCommand => _updateCommand ?? (_updateCommand = new RelayCommand(ExecuteUpdate));

	public SaViewModel()
	{
		Update();
	}

	private void Update()
	{
		Checkers.Add(new VisualCppCheckerUc());
		Checkers.Add(new DirectXCheckerUc());
		Checkers.Add(new PagefileCheckerUc());
		Checkers.Add(new MonitorCheckerUc());
		Checkers.Add(new RegistryCheckerUc());
		for (int i = 1; i < Checkers.Count; i++)
		{
			Checkers[i].Margin = new Thickness(0.0, 20.0, 0.0, 0.0);
		}
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		try
		{
			ChecksModel checksModel = await Task.Run(() => GameReadyXHelper.GetChecksModel());
			StatusAttentionVisibility = ((!checksModel.GetFlag()) ? Visibility.Collapsed : Visibility.Visible);
			StatusGoodVisibility = (checksModel.GetFlag() ? Visibility.Collapsed : Visibility.Visible);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameReadyX] Shared analysis failed", exception);
			StatusAttentionVisibility = Visibility.Collapsed;
			StatusGoodVisibility = Visibility.Collapsed;
		}
	}

	private async void ExecuteUpdate(object value)
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			Checkers.Clear();
			Update();
			await Task.Delay(3000);
			_isEnabled = false;
		}
	}
}
