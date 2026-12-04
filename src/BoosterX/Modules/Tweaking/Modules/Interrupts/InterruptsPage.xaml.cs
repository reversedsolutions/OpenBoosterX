using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules.Interrupts;

public sealed partial class InterruptsPage : Page
{
	private bool _isEnabled;









	private bool _isEnabled2;

	public InterruptsPage()
	{
		InitializeComponent();
		RunAction(enabled: false);
	}

	private void RunAction(bool enabled)
	{
		RefreshButton.IsEnabled = false;
		base.DataContext = null;
		base.DataContext = DeviceViewModelsModelHandler.ResolveDeviceViewModelsModel(enabled);
		RunAction2();
		RefreshButton.IsEnabled = true;
	}

	private async void RunAction2()
	{
		await DeviceViewModelsModelHandler.UpdateAsync2();
		try
		{
			(base.DataContext as DeviceViewModelsModel).DeviceViewModels[0].IsChecked = true;
		}
		catch
		{
		}
	}

	private async void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled)
		{
			_isEnabled = true;
			RunAction(enabled: true);
			await Task.Delay(2000);
			_isEnabled = false;
		}
	}

	private void OnMouseWheel(object sender, MouseWheelEventArgs e)
	{
		ScrollViewer scrollViewer = (ScrollViewer)sender;
		if (e.Delta < 0)
		{
			scrollViewer.LineRight();
		}
		else
		{
			scrollViewer.LineLeft();
		}
		e.Handled = true;
	}

	private async void DefaultButton_Click(object sender, RoutedEventArgs e)
	{
		await DeviceViewModelsModelHandler.CleanupResourcesAsync2();
	}

	public async void OptimalBtn_Click(object sender, RoutedEventArgs e)
	{
		await DeviceViewModelsModelHandler.CleanupResourcesAsync();
	}

}
