using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.PcBenchmark.Optimizationflow;

public sealed partial class PreoptimizationbenchmarkPage : Page
{
	private readonly PreoptimizationbenchmarkViewModel __value;

	private bool _isEnabled;

	public PreoptimizationbenchmarkPage()
	{
		InitializeComponent();
		__value = new PreoptimizationbenchmarkViewModel();
		base.DataContext = __value;
	}

	internal bool Validate()
	{
		return __value.IsNavigationBlocked;
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		if (!__value.IsNavigationBlocked)
		{
			BoosterX.Core.NavigationService.GetInstance().RunAction();
		}
	}

}
