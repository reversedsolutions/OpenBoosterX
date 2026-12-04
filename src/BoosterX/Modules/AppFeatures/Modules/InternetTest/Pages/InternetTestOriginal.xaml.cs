using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Modules.AppFeatures.Modules.InternetTest.UserControls;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest.Pages;

public sealed partial class InternetTestOriginal : Page
{
	private InternetTestOriginalViewModel __value;







	private bool _isEnabled;

	public InternetTestOriginal()
	{
		InitializeComponent();
		base.DataContext = (__value = new InternetTestOriginalViewModel(this));
		TestPageButton.IsChecked = true;
	}

	private void RunAction()
	{
		TestPage.Opacity = 0.0;
		TestPage.Visibility = Visibility.Collapsed;
		ComparePage.Opacity = 0.0;
		ComparePage.Visibility = Visibility.Collapsed;
	}

	private void TestPageButton_Checked(object sender, RoutedEventArgs e)
	{
	}

	private void ComparePageButton_Checked(object sender, RoutedEventArgs e)
	{
	}

}
