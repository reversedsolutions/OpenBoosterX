using System.Diagnostics;
using System.Windows;

namespace BoosterX.Core;

internal sealed class StyleModel2 : ObservableViewModelBase
{
	private readonly StyleModel _style;

	public Style Style => LocalizationService.GetStyle(_style.Style);

	public string Content => LocalizationService.GetString(_style.Name);

	public RelayCommand Command
	{
		get
		{
			if (_style.Type == 0)
			{
				return new RelayCommand(ExecuteCommand);
			}
			if (_style.Type == 1)
			{
				return new RelayCommand(delegate
				{
				});
			}
			return new RelayCommand(delegate
			{
			});
		}
	}

	public StyleModel2(StyleModel styleModel)
	{
		_style = styleModel;
	}

	private void ExecuteCommand(object value)
	{
		Process.Start(_style.Content);
	}
}
