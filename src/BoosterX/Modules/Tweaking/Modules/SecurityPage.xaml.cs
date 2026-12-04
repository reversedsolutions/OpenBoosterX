using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Tweaking.Modules;

public sealed partial class SecurityPage : Page
{







	private bool _isEnabled;

	public SecurityPage()
	{
		InitializeComponent();
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: false);
	}

	private void UpdateButton_Click(object sender, RoutedEventArgs e)
	{
		PageHelper.ApplyPageAsync(this, UpdateButton, flag2: true);
	}

	public async void MaxBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync2(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SecurityPage] DisableAllButton_Click failed during security tweaks apply", exception);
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
			AppLogger.Error("[SecurityPage] EnableAllButton_Click failed during security tweaks default apply", exception);
		}
	}

	public async void OptimalBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			await PageHelper.ApplyPageAsync4(this);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[SecurityPage] OptimalButton_Click failed during security tweaks optimal apply", exception);
		}
	}

}
