using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.InternetTest.Pages;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest;

public sealed partial class InternetTestPage : Page
{


	private bool _isEnabled;

	public InternetTestPage()
	{
		InitializeComponent();
		BoosterX.Core.NavigationService.GetInstance().SetFrame2(InternetFrame);
		if (AppSettings.Stored.GetDoNotShowInternetTFirstPage().GetValueOrDefault())
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<InternetTestOriginal>(BoosterX.Core.NavigationService.GetInstance().GetFrame2(), flag: false);
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<InternetFirstPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame2(), flag: false);
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		if (InternetFrame.Content.GetType() == typeof(InternetTestOriginal) && !AppSettings.Stored.GetDoNotShowInternetTFirstPage().GetValueOrDefault())
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<InternetFirstPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame2(), flag: false);
		}
		else if (InternetFrame.Content.GetType() == typeof(InternetTestMethods))
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<InternetFirstPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame2(), flag: false);
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

}
