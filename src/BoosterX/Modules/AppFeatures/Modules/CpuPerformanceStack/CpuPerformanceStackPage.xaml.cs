using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.CpuPerformanceStack;

public sealed partial class CpuPerformanceStackPage : Page
{
	private readonly CpuPerformanceStackViewModel __value;





	private bool _isEnabled;

	public CpuPerformanceStackPage()
	{
		InitializeComponent();
		base.DataContext = (__value = new CpuPerformanceStackViewModel());
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		await __value.RefreshAsync();
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		__value.RunAction2();
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().UpdateUi2().SettingsButton.IsChecked = true;
	}

}
