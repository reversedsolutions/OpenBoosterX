using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.Ifeo;

public sealed partial class IFEOFirstPage : Page
{


	private bool _isEnabled;

	public IFEOFirstPage()
	{
		InitializeComponent();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<IfeoPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowIFEOFirstPage(true);
	}

	private void OnUnchecked(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowIFEOFirstPage(false);
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

}
