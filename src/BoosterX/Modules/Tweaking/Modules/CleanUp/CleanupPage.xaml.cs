using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Tweaking.Modules.CleanUp;

public sealed partial class CleanupPage : Page
{
	private string _text = "All";

	private bool _isEnabled = true;





























	private bool _isEnabled2;

	public CleanupPage()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
		RunActionBoolean(enabled: false);
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
		AnimationOpacityModelHandler.RunAction();
	}

	private void RunAction()
	{
		MaximumButton.Visibility = ((!AppSettings.Stored.GetTweakerMode().GetValueOrDefault()) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		AnimationOpacityModelHandler.CancelOperation();
	}

	private void UpdateUi()
	{
		base.Dispatcher.Invoke(RunAction2);
	}

	private async void RunActionBoolean(bool enabled)
	{
		await VisualUtils.GoDark(MainScrollViewver);
		try
		{
			RefreshButton.IsEnabled = false;
			base.DataContext = null;
			base.DataContext = AnimationOpacityModelHandler.ResolveAnimationOpacityModel(enabled);
			await AnimationOpacityModelHandler.UpdateAsync();
			RunActionString(_text);
			UpdateUi();
		}
		finally
		{
			RefreshButton.IsEnabled = true;
			await VisualUtils.GoVisible(MainScrollViewver);
		}
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		RunActionBoolean(enabled: true);
	}

	private async void MaximumButton_Click(object sender, RoutedEventArgs e)
	{
		await AnimationOpacityModelHandler.CleanupResourcesAsync2();
	}

	private async void OnChecked(object sender, RoutedEventArgs e)
	{
		if (_isEnabled)
		{
			_isEnabled = false;
			return;
		}
		await VisualUtils.GoDark(MainScrollViewver);
		_text = ((sender as RadioButton)?.Tag as string) ?? "All";
		RunActionString(_text);
		await VisualUtils.GoVisible(MainScrollViewver);
	}

	private void RunActionString(string value)
	{
		StackPanel registryKeysStackPanel = RegistryKeysStackPanel;
		bool flag = ((value == "All" || value == "CleanUpHeaderPrivacy") ? true : false);
		registryKeysStackPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		registryKeysStackPanel = FilesStackPanel;
		switch (value)
		{
		default:
			flag = false;
			break;
		case "All":
		case "CleanUpHeaderWindows":
		case "CleanUpHeaderGraphics":
		case "CleanUpHeaderBrowsers":
		case "CleanUpHeaderDevelopment":
			flag = true;
			break;
		}
		registryKeysStackPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		registryKeysStackPanel = AppsStackPanel;
		flag = ((value == "All" || value == "CleanUpHeaderApplications") ? true : false);
		registryKeysStackPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		registryKeysStackPanel = DevicesStackPanel;
		flag = ((value == "All" || value == "CleanUpHeaderDevices") ? true : false);
		registryKeysStackPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (base.DataContext is AnimationOpacityModel animationOpacityModel)
		{
			animationOpacityModel.RunActionString(value);
		}
	}

	private void RunAction2()
	{
		CleanUWP.Visibility = ((AppsItems.Items.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		CleanDevices.Visibility = ((DevicesItems.Items.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
	}
}
