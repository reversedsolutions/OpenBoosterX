using System;

namespace BoosterX.Core;

internal sealed class CanSetStateModel : ObservableViewModelBase
{
	private readonly Action _callback;

	private bool _isEnabled;

	private readonly Guid _guid;

	private readonly bool _flag;

	public string Name { get; }

	public bool CanSetState => false;

	public bool CanSetStateForAssociatedStream { get; }

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetProperty(ref _isEnabled, value, "IsEnabled", _callback, Array.Empty<string>());
		}
	}

	internal CanSetStateModel(Guid id, string text, bool flag2, bool flag3, Action callback)
	{
		_guid = id;
		Name = text;
		CanSetStateForAssociatedStream = flag2;
		_isEnabled = flag3;
		_flag = flag3;
		_callback = callback;
	}

	internal Guid GetGuid()
	{
		return _guid;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal void RunActionBoolean(bool enabled)
	{
		_isEnabled = enabled;
		OnPropertyChanged("IsEnabled");
	}
}
