using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using BoosterX.Core;

namespace BoosterX.Modules.Backup.Views;

public sealed partial class BackUpPage : Page
{
	private readonly HistoryService2 _historyService2;



	private bool _isEnabled;

	public BackUpPage()
	{
		InitializeComponent();
		_historyService2 = new HistoryService2();
		_historyService2.Subscribe(UpdateUi);
		base.DataContext = _historyService2;
		base.Loaded += OnRoutedEvent;
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		StartedOptimizationModel.RunAction3();
		if (!AppSettings.Stored.GetDoNotShowBackUpFirstPage().GetValueOrDefault())
		{
			BoosterXView.RunAction2();
		}
		await Dispatcher.Yield(DispatcherPriority.ContextIdle);
		await _historyService2.UpdateAsync3();
		await Dispatcher.Yield(DispatcherPriority.ContextIdle);
		BoosterXView.RunAction();
		WindowsView.RunAction();
	}

	private void OnChecked(object sender, RoutedEventArgs e)
	{
		if (BoosterXView != null && WindowsView != null)
		{
			BoosterXView.Visibility = Visibility.Visible;
			WindowsView.Visibility = Visibility.Collapsed;
		}
	}

	private async void OnChecked_2(object sender, RoutedEventArgs e)
	{
		if (BoosterXView != null && WindowsView != null && _historyService2 != null)
		{
			BoosterXView.Visibility = Visibility.Collapsed;
			WindowsView.Visibility = Visibility.Visible;
			await _historyService2.RefreshWindowsRestorePointsAsync();
			WindowsView.RunAction();
		}
	}

	private void UpdateUi(object sender, EventArgs e)
	{
		base.Dispatcher.Invoke(BoosterXView.RunAction3);
	}

}
