using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.TrustedRun;

public sealed partial class TrustedRunPage : Page
{




	private bool _isEnabled;

	public TrustedRunPage()
	{
		InitializeComponent();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.Dispatcher.Invoke(delegate
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		});
	}

	private void ChooseFileButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "All files (*.*)|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("ChooseFile")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			SystemManagerService4.RunAction(openFileDialog.FileName);
		}
	}

	private void OnDrop(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			SystemManagerService4.RunAction(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
		}
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text == LocalizationService.GetString("TrustedCmdText"))
		{
			lll.Text = string.Empty;
		}
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (lll.Text.IsNullOrEmptyOrLiteralNull())
		{
			lll.Text = LocalizationService.GetString("TrustedCmdText");
		}
	}

	private void lll_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && !lll.Text.IsNullOrEmptyOrLiteralNull())
		{
			SystemManagerService4.RunAction(lll.Text);
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		if (!lll.Text.IsNullOrEmptyOrLiteralNull())
		{
			SystemManagerService4.RunAction(lll.Text);
		}
	}

}
