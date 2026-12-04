using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules.WinServices.UserControls;

public sealed partial class Threestatecheckbox : UserControl
{
	private bool _isEnabled;



	private bool _isEnabled2;

	public Threestatecheckbox()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		if (Blocked.Foreground != VisualUtils.redColor || _isEnabled)
		{
			ChBx.IsChecked = true;
		}
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		ChBx.IsChecked = false;
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.LeftShift || e.Key == Key.RightShift)
		{
			_isEnabled = true;
		}
	}

	private void OnKeyUp(object sender, KeyEventArgs e)
	{
		_isEnabled = false;
	}

	private void OnClick_3(object sender, RoutedEventArgs e)
	{
		if (Blocked.Foreground != VisualUtils.redColor || _isEnabled)
		{
			ChBx.IsChecked = !ChBx.IsChecked.GetValueOrDefault();
		}
	}

}
