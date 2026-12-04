using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using LiveChartsCore.SkiaSharpView.WPF;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest.UserControls;

public sealed partial class InternetTestUc : UserControl
{












	private bool _isEnabled;

	public InternetTestUc()
	{
		InitializeComponent();
		RunAction();
	}

	private void RunAction()
	{
		if (AppSettings.Stored.GetShowInternetResultsInstantly().GetValueOrDefault())
		{
			AlwaysShowTB.IsChecked = true;
		}
		else
		{
			AlwaysShowTB.IsChecked = false;
		}
	}

	private void NameTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		TextBox textBox = sender as TextBox;
		if ((textBox != null || textBox.Text.Length >= 20) && !FileUtilsService.MatchPattern(e.Text))
		{
			e.Handled = true;
		}
	}

	private void AlwaysShowTB_Checked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetShowInternetResultsInstantly(true);
	}

	private void AlwaysShowTB_Unchecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetShowInternetResultsInstantly(false);
	}

}
