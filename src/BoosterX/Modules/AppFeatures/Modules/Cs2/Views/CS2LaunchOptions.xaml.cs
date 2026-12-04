using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.Cs2.Views;

public sealed partial class CS2LaunchOptions : Page
{
	private ProfilesModel _profilesModel = new ProfilesModel();




	private bool _isEnabled;

	public CS2LaunchOptions()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		base.DataContext = _profilesModel;
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		LaunchOptionsText.DataContext = _profilesModel.SelectedProfile;
		CSGOLaunchOptions.ItemsSource = null;
		CSGOLaunchOptions.ItemsSource = _profilesModel.SelectedProfile.CSGOLaunchOptionsVMs;
	}

}
