using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules;

public sealed partial class TasksPage : Page
{








	private bool _isEnabled;

	public TasksPage()
	{
		InitializeComponent();
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: false);
	}

	private void UpdateButton_Click(object sender, RoutedEventArgs e)
	{
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: true);
	}

	public async void DisableAllButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync2(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TasksPage] DisableAllButton_Click failed during scheduled tasks apply", exception);
		}
	}

	private async void EnableAllButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync3(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TasksPage] EnableAllButton_Click failed during scheduled tasks default apply", exception);
		}
	}

	public async void OptimalButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync4(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[TasksPage] OptimalButton_Click failed during scheduled tasks optimal apply", exception);
		}
	}

}
