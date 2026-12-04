using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures;

public sealed partial class AppfeaturesPage : Page
{

	private bool _isEnabled;

	public AppfeaturesPage()
	{
		InitializeComponent();
		base.DataContext = InternetTestService.GetAppFeatureVMsItem();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		StartedOptimizationModel.RunAction4();
		InternetTestService.RunAction2();
	}

}
