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

namespace BoosterX.Modules.Tweaking.Modules.Winfeatures;

public sealed partial class FeaturesPage : Page
{












	private bool _isEnabled;

	public FeaturesPage()
	{
		InitializeComponent();
		RunActionBoolean(enabled: false);
		RunAction();
	}

	private void RunAction()
	{
		if (TweakCheckerService.ReadRegistryValue2() == "BEST")
		{
			VisualUtils.GoVisibleVisNoWait(UpdatesGrid);
		}
	}

	private async void RunActionBoolean(bool enabled)
	{
		UpdateButton.IsEnabled = false;
		await VisualUtils.GoDarkCollapsed(ItemsForHiding);
		VisualUtils.GoVisibleVisNoWait(AnimationGif);
		base.DataContext = null;
		base.DataContext = await BackupService3.RunSynchronizedAsync(enabled);
		await BackupService3.UpdateAsync();
		RunAction2();
		await VisualUtils.GoDarkCollapsed(AnimationGif);
		VisualUtils.GoVisibleVisNoWait(ItemsForHiding);
		UpdateButton.IsEnabled = true;
	}

	private async void RunAction2()
	{
		if ((base.DataContext as WinFeaturesService).Exception != null)
		{
			ErrorText.Text = LocalizationService.GetString(WinFeaturesService2.Validate() ? "FeaturesServicingBusy" : "DISMLOADERROR");
			await VisualUtils.GoDarkCollapsed(UpdatesGrid);
			await VisualUtils.GoDarkCollapsed(AnimationGif);
			VisualUtils.GoVisibleVisNoWait(ErrorGrid);
		}
	}

	private void UpdateButton_Click(object sender, RoutedEventArgs e)
	{
		RunActionBoolean(enabled: true);
	}

	public async void DisableAllButton_Click(object sender, RoutedEventArgs e)
	{
		await BackupService3.CleanupResourcesAsync2();
	}

	private async void EnableAllButton_Click(object sender, RoutedEventArgs e)
	{
		await BackupService3.CleanupResourcesAsync();
	}

	public async void OptimalButton_Click(object sender, RoutedEventArgs e)
	{
		await BackupService3.CleanupResourcesAsync3();
	}

}
