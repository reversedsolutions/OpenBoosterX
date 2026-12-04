using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Effects;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using Microsoft.Expression.Shapes;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class DiskReviewAndCleanTrash : UserControl
{












	private bool _isEnabled;

	public DiskReviewAndCleanTrash()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.DataContext = DiskVMService.List;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		if (AppSettings.Stored.GetShowDISKMetrics().GetValueOrDefault())
		{
			EnableGrid.Radius = 0.0;
			EnableGrid2.Opacity = 1.0;
			EnableGrid3.Opacity = 0.0;
			EnableGrid2.IsEnabled = true;
			EnableGrid3.Visibility = Visibility.Collapsed;
			await DiskVMService.UpdateAsync();
			base.DataContext = DiskVMService.List;
			DisksCombo.SelectedIndex = ((DiskVMService.List.Count <= 0) ? (-1) : 0);
		}
		else
		{
			EnableGrid.Radius = 15.0;
			EnableGrid2.Opacity = 0.3;
			EnableGrid3.Opacity = 1.0;
			EnableGrid2.IsEnabled = false;
			EnableGrid3.Visibility = Visibility.Visible;
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		NavigationService.GetInstance().UpdateUi2().SettingsButton.IsChecked = true;
	}

	private void DisksCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (DisksCombo.SelectedIndex < 0)
		{
			return;
		}
		try
		{
			RunAction(DisksCombo.SelectedIndex);
		}
		catch
		{
		}
	}

	private async void RunAction(int value)
	{
		await DiskVMService.UpdateAsyncInt32(value);
		base.Dispatcher.Invoke(delegate
		{
			VisualUtils.TextChange(TotalSizeTextBlock, $"{DiskVMService.List[value].GetAmount():0.## GB}");
			VisualUtils.TextChange(AvailableSizeTextBlock, $"{DiskVMService.List[value].GetAmount2():0.## GB}");
			VisualUtils.TextChange(PercentageUsedTextBlock, (100.0 - DiskVMService.List[value].GetAmount2() / DiskVMService.List[value].GetAmount() * 100.0).ToString().Replace('.', ',').Split(',')[0] + "%");
			if (value == 0)
			{
				VisualUtils.TextChange(TrashSizeTextBlock, $"{DiskVMService.List[value].GetAmount3():0.## GB}");
				VisualUtils.ChangeValueAnim(progressPathTrash, TimeSpan.FromSeconds(0.2), Arc.EndAngleProperty, DiskVMService.List[value].GetAmount2() / DiskVMService.List[value].GetAmount() * 100.0 * 3.6);
			}
			else
			{
				VisualUtils.TextChange(TrashSizeTextBlock, $"{0:0.## GB}");
				VisualUtils.TextChange(AvailableSizeTextBlock, "0 GB");
				VisualUtils.ChangeValueAnim(progressPathTrash, TimeSpan.FromSeconds(0.2), Arc.EndAngleProperty, 0.0);
			}
			VisualUtils.ChangeValueAnim(progressPathAvailable, TimeSpan.FromSeconds(0.2), Arc.EndAngleProperty, DiskVMService.List[value].GetAmount2() / DiskVMService.List[value].GetAmount() * 100.0 * 3.6);
			VisualUtils.ChangeValueAnim(progressPathAvailable, TimeSpan.FromSeconds(0.2), Arc.EndAngleProperty, DiskVMService.List[value].GetAmount2() / DiskVMService.List[value].GetAmount() * 100.0 * 3.6);
		});
	}

	private async void TrashCleanButton_Click(object sender, RoutedEventArgs e)
	{
		TrashCleanButton.IsEnabled = false;
		await Task.Run(() => SystemManagerService8.UpdateAsync());
		await Task.Delay(1000);
		TrashCleanButton.IsEnabled = true;
		RunAction(DisksCombo.SelectedIndex);
	}

}
