using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Backup.UserControls;

public sealed partial class BackupsUc : UserControl
{


	private bool _isEnabled;

	public BackupsUc()
	{
		InitializeComponent();
	}

	private void NameTB_GotFocus(object sender, RoutedEventArgs e)
	{
		(sender as TextBox)?.SelectAll();
	}

	private void NameTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (sender is TextBox && !FileUtilsService.MatchPattern(e.Text))
		{
			e.Handled = true;
		}
	}

}
