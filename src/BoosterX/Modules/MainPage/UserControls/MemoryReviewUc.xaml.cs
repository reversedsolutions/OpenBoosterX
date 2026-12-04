using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using PIManagerX;

namespace BoosterX.Modules.MainPage.UserControls;

public sealed partial class MemoryReviewUc : UserControl
{
	public static float Amount;

	public static float Amount2;

	public static float Amount3;

	public static float Amount4;

	public static float Amount5;


















	private bool _isEnabled;

	public MemoryReviewUc()
	{
		InitializeComponent();
		SystemManagerService6.Subscribe(RunAction2);
		RunAction();
	}

	private async void RunAction()
	{
		try
		{
			Application.Current.MainWindow.StateChanged += OnStateChanged;
		}
		catch
		{
		}
		await Task.Delay(2000);
		RunAction2();
	}

	private void OnStateChanged(object sender, EventArgs e)
	{
		OnIsVisibleChanged(null, default(DependencyPropertyChangedEventArgs));
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		NavigationService.GetInstance().UpdateUi2().SettingsButton.IsChecked = true;
	}

	private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (AppSettings.Stored.GetShowRAMMetrics().GetValueOrDefault())
		{
			EnableGrid.Radius = 0.0;
			EnableGrid2.Opacity = 1.0;
			EnableGrid3.Opacity = 0.0;
			EnableGrid2.IsEnabled = true;
			EnableGrid3.Visibility = Visibility.Collapsed;
			if (base.IsVisible && AppSettings.Stored.GetShowRAMMetrics().GetValueOrDefault() && Application.Current.MainWindow.WindowState != WindowState.Minimized)
			{
				SystemManagerService6.RunAction2();
			}
			else
			{
				SystemManagerService6.CancelOperation();
			}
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

	private async void RunAction2()
	{
		await base.Dispatcher.InvokeAsync(AnimateLayout);
	}

	private async void MemCacheCleanButton_Click(object sender, RoutedEventArgs e)
	{
		VisualUtils.TextChange(CleaningTextBox, LocalizationService.GetString("Cleaning"));
		MemCacheCleanButton.IsEnabled = false;
		await Task.Run(delegate
		{
			SystemManagerService8.CleanupResources();
		});
		await Task.Delay(1000);
		MemCacheCleanButton.IsEnabled = true;
		VisualUtils.TextChange(CleaningTextBox, LocalizationService.GetString("Finished"));
		await Task.Delay(1000);
		VisualUtils.TextChange(CleaningTextBox, string.Empty);
	}

	private async void MemFullCleanButton_Click(object sender, RoutedEventArgs e)
	{
		VisualUtils.TextChange(CleaningTextBox, LocalizationService.GetString("Cleaning"));
		MemFullCleanButton.IsEnabled = false;
		await Task.Run(delegate
		{
			foreach (Process item in Process.GetProcesses().Where((Process process7) => process7 != null))
			{
				try
				{
					using (item)
					{
						if (!item.HasExited && PManagerX.EmptyWorkingSet(item.Handle) == 0)
						{
							throw new Win32Exception(Marshal.GetLastWin32Error());
						}
					}
				}
				catch
				{
				}
			}
		});
		await Task.Delay(2000);
		MemFullCleanButton.IsEnabled = true;
		VisualUtils.TextChange(CleaningTextBox, LocalizationService.GetString("Finished"));
		await Task.Delay(1000);
		VisualUtils.TextChange(CleaningTextBox, string.Empty);
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		double width = e.NewSize.Width;
		if (!(width < 41.0))
		{
			double width2 = width - 40.0;
			VisualBorder.Width = width2;
			VisualRectangle.Rect = new Rect(0.0, 0.0, width2, 10.0);
			if (width < 200.0)
			{
				ButtonsSP.HorizontalAlignment = HorizontalAlignment.Center;
				InfoFieldsGrid.BeginAnimation(UIElement.OpacityProperty, null);
				InfoFieldsGrid.Opacity = 0.0;
				InfoFieldsGrid.Visibility = Visibility.Collapsed;
			}
			else
			{
				ButtonsSP.HorizontalAlignment = HorizontalAlignment.Right;
				InfoFieldsGrid.BeginAnimation(UIElement.OpacityProperty, null);
				InfoFieldsGrid.Visibility = Visibility.Visible;
				InfoFieldsGrid.Opacity = 1.0;
			}
		}
	}

	private void AnimateLayout()
	{
		TotalSizeTextBlock.Text = SystemManagerService6.Amount5.FormatText() + " MB";
		InUseSizeTextBlock.Text = SystemManagerService6.Amount.FormatText() + " MB";
		CachedSizeTextBlock.Text = SystemManagerService6.Amount2.FormatText() + " MB";
		AvailableSizeTextBlock.Text = SystemManagerService6.Amount3.FormatText() + " MB";
		FreeSizeTextBlock.Text = SystemManagerService6.Amount4.FormatText() + " MB";
		VisualUtils.ChangeValueAnim(InUseBorder, TimeSpan.FromSeconds(0.5), FrameworkElement.WidthProperty, (double)(SystemManagerService6.Amount / SystemManagerService6.Amount5) * VisualBorder.ActualWidth);
		VisualUtils.ChangeValueAnim(CachedValueBorder, TimeSpan.FromSeconds(0.5), FrameworkElement.WidthProperty, (double)((SystemManagerService6.Amount + SystemManagerService6.Amount2) / SystemManagerService6.Amount5) * VisualBorder.ActualWidth);
	}
}
