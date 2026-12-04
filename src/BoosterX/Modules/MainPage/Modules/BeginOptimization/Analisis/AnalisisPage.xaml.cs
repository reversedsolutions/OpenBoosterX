using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization.Analisis;

public sealed partial class AnalisisPage : Page
{



	private bool _isEnabled;

	public AnalisisPage()
	{
		InitializeComponent();
		base.DataContext = new AnalisisViewModel(this);
		base.Loaded += OnRoutedEvent;
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<MainPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void ContinueButton_Click(object sender, RoutedEventArgs e)
	{
		BoosterX.Core.NavigationService.GetInstance().Navigate<BeginOptimization>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		(base.DataContext as AnalisisViewModel)?.RunAction2();
	}
}
