using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.PcBenchmark.Views;

public sealed partial class PcBenchmarkLeaderboardView : UserControl
{



	private bool _isEnabled;

	public PcBenchmarkLeaderboardView()
	{
		InitializeComponent();
	}

	private void LeaderboardProfileToggle_Checked(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton toggleButton && toggleButton.Tag is ToggleButton toggleButton2)
		{
			toggleButton2.SetCurrentValue(ToggleButton.IsCheckedProperty, false);
		}
	}

	private void LeaderboardMetrics_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (sender is WrapPanel wrapPanel && e.NewSize.Width > 0.0)
		{
			int num = Math.Max(3, (int)Math.Floor(e.NewSize.Width / 170.0));
			wrapPanel.ItemWidth = Math.Min(200.0, Math.Floor(e.NewSize.Width / (double)num * 100.0) / 100.0);
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (!(e.NewSize.Width <= 0.0))
		{
			int num = ((!(e.NewSize.Width >= 1000.0)) ? 1 : 2);
			if (sender is WrapPanel wrapPanel)
			{
				wrapPanel.ItemWidth = Math.Floor(e.NewSize.Width / (double)num * 100.0) / 100.0;
			}
			else if (sender is UniformGrid uniformGrid)
			{
				uniformGrid.Columns = num;
			}
		}
	}

	private async void LeaderboardViewComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (base.DataContext is BoosterX.Core.PcBenchmarkService pcBenchmarkService && pcBenchmarkService.IsLeaderboardVisible && !pcBenchmarkService.IsBusy && (sender as ComboBox)?.SelectedItem is IconModel2 iconModel)
		{
			await pcBenchmarkService.ApplyIconModel2Async(iconModel);
		}
	}

	private async void LeaderboardDetailsToggle_Checked(object sender, RoutedEventArgs e)
	{
		if (base.DataContext is BoosterX.Core.PcBenchmarkService pcBenchmarkService && (sender as CheckBox)?.DataContext is BadgesModel badgesModel)
		{
			await pcBenchmarkService.ApplyBadgesModelAsync(badgesModel);
		}
	}

}
