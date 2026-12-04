using System.ComponentModel;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class ProcessXViewModel : ObservableViewModelBase
{
	public TitleModel Header { get; }

	public ProcessesModel Main { get; }

	public ContinueCommandModel Install { get; }

	public ProcessXViewModel()
	{
		Header = new TitleModel(NavigateToAppfeaturesPage);
		Main = new ProcessesModel();
		Main.PropertyChanged += OnPropertyChanged;
		Install = new ContinueCommandModel(RunAction2);
		Install.IsVisible = !AppSettings.Stored.GetDoNotShowProcessXFirstPage().GetValueOrDefault();
		Main.IsVisible = !Install.IsVisible;
		RunAction3();
	}

	private void RunAction2()
	{
		Install.IsVisible = false;
		Main.IsVisible = true;
	}

	private void NavigateToAppfeaturesPage()
	{
		if (Main.IsAddProcessVisible)
		{
			Main.IsAddProcessVisible = false;
			RunAction3();
		}
		else if (Main.IsVisible && !AppSettings.Stored.GetDoNotShowProcessXFirstPage().GetValueOrDefault())
		{
			Main.IsVisible = false;
			Install.IsVisible = true;
		}
		else
		{
			NavigationService.GetInstance().Navigate<AppfeaturesPage>(NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsAddProcessVisible")
		{
			RunAction3();
		}
	}

	private void RunAction3()
	{
		Header.Title = (Main.IsAddProcessVisible ? LocalizationService.GetString("ProcessX_AddProcessTitle") : LocalizationService.GetString("ProcessX_Title"));
	}
}
