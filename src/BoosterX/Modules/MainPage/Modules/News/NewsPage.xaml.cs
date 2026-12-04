using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.MainWindow;

namespace BoosterX.Modules.MainPage.Modules.News;

public sealed partial class NewsPage : Page
{

	private bool _isEnabled;

	public NewsPage()
	{
		InitializeComponent();
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Modules.MainWindow.MainWindow mainWindow = BoosterX.Core.NavigationService.GetInstance().UpdateUi2();
		if (mainWindow != null && !mainWindow.HomeButton.IsChecked.GetValueOrDefault())
		{
			mainWindow.HomeButton.IsChecked = true;
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<MainPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

}
