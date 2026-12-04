using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BoosterX.Core;

internal sealed class SuggestedFixesService2 : ObservableViewModelBase
{
	private bool _issuesVisibility;

	public ObservableCollection<SuggestedFixesService> Issues { get; } = new ObservableCollection<SuggestedFixesService>();


	public RelayCommand RefreshCommand { get; }

	public RelayCommand HideCommand { get; }

	public int IssueCount => Issues.Count;

	public Visibility IssuesVisibility
	{
		get
		{
			if (!_issuesVisibility)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility CompletionVisibility
	{
		get
		{
			if (!_issuesVisibility)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public SuggestedFixesService2()
	{
		RefreshCommand = new RelayCommand(RunAction2, (object value5) => !SuggestedFixesHelper.Validate() && !SuggestedFixesHelper.Validate3());
		HideCommand = new RelayCommand(delegate
		{
			SuggestedFixesHelper.RunAction2();
		});
	}

	public void ResetState(IssuesRecord issuesRecord)
	{
		_issuesVisibility = issuesRecord.GetFlag();
		Issues.Clear();
		foreach (TitleModel11 issue in issuesRecord.Issues)
		{
			Issues.Add(new SuggestedFixesService(issue));
		}
		RunActionString(new string[3] { "IssueCount", "IssuesVisibility", "CompletionVisibility" });
		CommandManager.InvalidateRequerySuggested();
	}

	private async Task UpdateAsync3()
	{
		try
		{
			await SuggestedFixesHelper.UpdateAsync();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SuggestedFixes] Manual refresh failed", exception);
		}
	}

	private async void RunAction2(object value)
	{
		await UpdateAsync3();
	}
}
