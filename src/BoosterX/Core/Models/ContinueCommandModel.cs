using System;

namespace BoosterX.Core;

internal sealed class ContinueCommandModel : ObservableViewModelBase
{
	private readonly Action _callback;

	private bool _isVisible;

	private bool _doNotShow;

	public RelayCommand ContinueCommand { get; }

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			SetProperty(ref _isVisible, value, "IsVisible", null, Array.Empty<string>());
		}
	}

	public bool DoNotShow
	{
		get
		{
			return _doNotShow;
		}
		set
		{
			if (SetProperty(ref _doNotShow, value, "DoNotShow", null, Array.Empty<string>()))
			{
				AppSettings.Stored.SetDoNotShowProcessXFirstPage(value);
			}
		}
	}

	public ContinueCommandModel(Action callback)
	{
		_callback = callback;
		ContinueCommand = new RelayCommand(ExecuteContinue);
		_doNotShow = AppSettings.Stored.GetDoNotShowProcessXFirstPage().GetValueOrDefault();
	}

	private void ExecuteContinue(object value)
	{
		AppSettings.Stored.SetDoNotShowProcessXFirstPage(_doNotShow);
		_callback?.Invoke();
	}
}
