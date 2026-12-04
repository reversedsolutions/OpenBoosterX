using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using Material.Icons;

namespace BoosterX.Core;

internal sealed class GameReadyXService : ObservableViewModelBase
{
	private readonly IdModel2 _title;

	private readonly Func<Task> _selector;

	private bool _isEnabled;

	public string Title => LocalizationService.GetString(_title.GetText2());

	public string Description => string.Join(Environment.NewLine, _title.GetReadOnlyList().Select(FormatText));

	public string StatusText => LocalizationService.GetString(_title.GetText() ?? (_title.GetFlag3() ? "AttentionNeeded" : "AllGood"));

	public string ActionText => LocalizationService.GetString(_title.GetText5());

	public Brush StatusColor
	{
		get
		{
			if (!_title.Validate())
			{
				return VisualUtils.greenColor2;
			}
			return VisualUtils.yellowColor;
		}
	}

	public MaterialIconKind StatusIcon
	{
		get
		{
			if (!_title.Validate())
			{
				return MaterialIconKind.CheckCircleOutline;
			}
			return MaterialIconKind.AlertCircleOutline;
		}
	}

	public Visibility ActionVisibility
	{
		get
		{
			if (_title.GetFlag3() && _title.GetFunc() != null)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public RelayCommand FixCommand { get; }

	public GameReadyXService(IdModel2 idModel2, Func<Task> selector)
	{
		_title = idModel2;
		_selector = selector;
		FixCommand = new RelayCommand(ExecuteFix, CanExecuteFix);
	}

	private static string FormatText(CoreItem37 coreItem37)
	{
		string @string = LocalizationService.GetString(coreItem37.GetText());
		if (coreItem37.GetReadOnlyList().Count != 0)
		{
			return string.Format(CultureInfo.CurrentCulture, @string, coreItem37.GetReadOnlyList().ToArray());
		}
		return @string;
	}

	private async Task FixAsync()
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
			await _selector();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[GameReadyX] Registry fix '" + _title.Id + "' failed", exception);
		}
		finally
		{
			_isEnabled = false;
			CommandManager.InvalidateRequerySuggested();
		}
	}

	private async void ExecuteFix(object value)
	{
		await FixAsync();
	}

	private bool CanExecuteFix(object value)
	{
		if (!_isEnabled && _title.GetFlag3())
		{
			return _title.GetFunc() != null;
		}
		return false;
	}
}
