using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

public sealed partial class AmdPboWelcomePage : Page
{

	private bool _isEnabled;

	public AmdPboWelcomePage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowAmdPboFirstPage(DoNotShowCheckBox.IsChecked.GetValueOrDefault());
		BoosterX.Core.NavigationService.GetInstance().Navigate<AmdPboTunerPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		DoNotShowCheckBox.IsChecked = AppSettings.Stored.GetDoNotShowAmdPboFirstPage().GetValueOrDefault();
	}
}
