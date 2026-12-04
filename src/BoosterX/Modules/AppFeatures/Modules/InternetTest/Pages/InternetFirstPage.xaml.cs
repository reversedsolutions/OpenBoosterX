using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest.Pages;

public sealed partial class InternetFirstPage : Page
{

	private bool _isEnabled;

	public InternetFirstPage()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<InternetTestOriginal>(BoosterX.Core.NavigationService.GetInstance().GetFrame2(), flag: false);
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowInternetTFirstPage(true);
	}

	private void OnUnchecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowInternetTFirstPage(false);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<InternetTestMethods>(BoosterX.Core.NavigationService.GetInstance().GetFrame2(), flag: false);
	}

}
