using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed partial class StoreXWelcomePage : Page
{


	private bool _isEnabled;

	public StoreXWelcomePage()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<StoreXPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowStoreXFirstPage(true);
	}

	private void OnUnchecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowStoreXFirstPage(false);
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
