using System;

namespace BoosterX.Core;

public sealed class DisplayNameModel12 : ObservableViewModelBase
{
	private string _displayName;

	public int Value { get; }

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			SetProperty(ref _displayName, value, "DisplayName", null, Array.Empty<string>());
		}
	}

	public DisplayNameModel12(int value, string text)
	{
		Value = value;
		_displayName = text;
	}
}
