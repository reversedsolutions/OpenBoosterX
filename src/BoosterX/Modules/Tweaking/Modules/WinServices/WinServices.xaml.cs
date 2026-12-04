using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.UserControls.Loading;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules.WinServices;

public sealed partial class WinServices : Page
{







	private bool _isEnabled;

	public WinServices()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		RunAction(enabled: false);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		MaximumButton.Visibility = ((!AppSettings.Stored.GetTweakerMode().GetValueOrDefault()) ? Visibility.Collapsed : Visibility.Visible);
	}

	public async void RunAction(bool enabled)
	{
		RefreshButton.IsEnabled = false;
		await VisualUtils.GoDarkCollapsed(ServicesItemForHiding);
		VisualUtils.GoVisibleVisNoWait(AnimationGif);
		base.DataContext = null;
		base.DataContext = WinServicesTotalControllerService.ResolveGroupServicesModel(enabled);
		await WinServicesTotalControllerService.UpdateAsync();
		await VisualUtils.GoDarkCollapsed(AnimationGif);
		VisualUtils.GoVisibleVisNoWait(ServicesItemForHiding);
		RefreshButton.IsEnabled = true;
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		RunAction(enabled: true);
	}

	private async void RevertButton_Click(object sender, RoutedEventArgs e)
	{
		await WinServicesTotalControllerService.CleanupResourcesAsync2();
	}

	public async void OptimalButton_Click(object sender, RoutedEventArgs e)
	{
		await WinServicesTotalControllerService.CleanupResourcesAsync();
	}

	public async void MaximumButton_Click(object sender, RoutedEventArgs e)
	{
		await WinServicesTotalControllerService.CleanupResourcesAsyncRoutedEventArgs(e);
	}

}
