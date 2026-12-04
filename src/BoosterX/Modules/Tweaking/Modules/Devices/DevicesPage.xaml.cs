using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Devices;

public sealed partial class DevicesPage : Page
{


















	private bool _isEnabled;

	public DevicesPage()
	{
		InitializeComponent();
		RunAction();
		RunAction2();
		base.Loaded += OnRoutedEvent;
		TweakingModeControllerService.GetInstance().Subscribe(RunAction);
		RunActionBoolean(enabled: false);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
		RunAction2();
	}

	private void RunAction()
	{
		Visibility visibility = ((!TweakingModeControllerService.GetInstance().Validate()) ? Visibility.Collapsed : Visibility.Visible);
		UnnecessaryDevicesTipRoot.Visibility = visibility;
		UnnecessaryDevicesList.Visibility = visibility;
		DevicesTipRoot.Visibility = visibility;
		DevicesList.Visibility = visibility;
	}

	private void RunAction2()
	{
		MaxBtn.Visibility = ((!AppSettings.Stored.GetTweakerMode().GetValueOrDefault()) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void RunActionBoolean(bool enabled)
	{
		RefreshButton.IsEnabled = false;
		base.DataContext = null;
		base.DataContext = MsiSupportedDevicesModelHandler.ResolveMsiSupportedDevicesModel(enabled);
		RefreshButton.IsEnabled = true;
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		RunActionBoolean(enabled: true);
	}

	public async void OptimalBtn_Click(object sender, RoutedEventArgs e)
	{
		await MsiSupportedDevicesModelHandler.CleanupResourcesAsync();
	}

	private async void DefaultButton_Click(object sender, RoutedEventArgs e)
	{
		await MsiSupportedDevicesModelHandler.CleanupResourcesAsync3();
	}

	public async void MaxBtn_Click(object sender, RoutedEventArgs e)
	{
		await MsiSupportedDevicesModelHandler.CleanupResourcesAsync2();
	}

}
