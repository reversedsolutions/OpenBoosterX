using System;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ModeModel : ObservableViewModelBase
{
	private bool _isEnabled;

	public MsiXMode Mode { get; }

	public string DisplayName { get; }

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			SetProperty(ref _isEnabled, value, "IsEnabled", null, Array.Empty<string>());
		}
	}

	public ModeModel(MsiXMode msiXMode, string text, bool flag2)
	{
		Mode = msiXMode;
		DisplayName = text;
		_isEnabled = flag2;
	}
}
