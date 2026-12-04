using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX.UserControls;

public sealed partial class ProcessXAddProcessOverlay : UserControl
{

	private bool _isEnabled;

	public ProcessXAddProcessOverlay()
	{
		InitializeComponent();
	}

	private void ManualExeTextBox_GotFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.Text = string.Empty;
		}
	}

	private void ManualExeTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (sender is TextBox textBox && string.IsNullOrWhiteSpace(textBox.Text))
		{
			textBox.Text = LocalizationService.GetString("ManualExePlaceholder");
		}
	}

}
