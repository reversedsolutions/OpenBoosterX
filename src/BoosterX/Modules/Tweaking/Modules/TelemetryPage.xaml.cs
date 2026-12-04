using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules;

public sealed partial class TelemetryPage : Page
{






	private bool _isEnabled;

	public TelemetryPage()
	{
		InitializeComponent();
		PageHelper.ApplyPageAsync(this, RefreshButton, flag2: false);
	}

	private void RefreshButton_Click(object sender, RoutedEventArgs e)
	{
		PageHelper.ApplyPageAsync(this, RefreshButton, flag2: true);
	}

	public async void OptimalBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync2(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TelemetryPage] OptimalBtn_Click failed to apply optimal telemetry settings", exception);
		}
	}

	private async void DefaultButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync3(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TelemetryPage] DefaultButton_Click failed during telemetry default settings apply", exception);
		}
	}

}
