using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BoosterX.Modules.Tweaking.Modules.CleanUp.UserControls;

public sealed partial class CleanUpUc : UserControl
{



	private bool _isEnabled;

	public CleanUpUc()
	{
		InitializeComponent();
	}

	private void NameCheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		if (ShowPathDetailsButton != null)
		{
			ShowPathDetailsButton.IsChecked = false;
		}
	}

}
