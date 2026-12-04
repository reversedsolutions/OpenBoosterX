using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.AppFeatures.Modules.GameModeX.UserControls;

public sealed partial class GmxGamesUc : RadioButton
{
	private bool _isEnabled;

	private bool _isEnabled2;

	public GmxGamesUc()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			_isEnabled = false;
			e.Handled = true;
		}
		else if (base.IsChecked.GetValueOrDefault())
		{
			base.IsChecked = false;
		}
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		_isEnabled = true;
	}

}
