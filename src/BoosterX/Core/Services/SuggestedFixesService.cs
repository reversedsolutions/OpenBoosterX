using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class SuggestedFixesService : ObservableViewModelBase
{
	private readonly TitleModel11 _title;

	private bool _isEnabled;

	public string Title => _title.Title;

	public string Description => _title.Description;

	public MaterialIconKind Icon => _title.Icon;

	public string ActionText => _title.ActionText;

	public Visibility ActionVisibility
	{
		get
		{
			if (_title.GetFunc() != null)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public RelayCommand ActionCommand { get; }

	public SuggestedFixesService(TitleModel11 titleModel11)
	{
		_title = titleModel11;
		ActionCommand = new RelayCommand(ExecuteAction, CanExecuteAction);
	}

	private async Task ActionAsync()
	{
		if (_isEnabled || _title.GetFunc() == null)
		{
			return;
		}
		_isEnabled = true;
		CommandManager.InvalidateRequerySuggested();
		try
		{
			await _title.GetFunc()();
			if (_title.GetFlag())
			{
				SuggestedFixesHelper.RunActionString(_title.Id);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SuggestedFixes] Action for issue '" + _title.Id + "' failed", exception);
		}
		finally
		{
			_isEnabled = false;
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private async void ExecuteAction(object value)
	{
		await ActionAsync();
	}

	private bool CanExecuteAction(object value)
	{
		if (!_isEnabled)
		{
			return _title.GetFunc() != null;
		}
		return false;
	}
}
